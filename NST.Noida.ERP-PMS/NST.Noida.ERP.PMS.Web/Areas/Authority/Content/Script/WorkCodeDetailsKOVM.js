var workCodeModal = function () {
    var self = this;
    self.TranWork_pro_ProjectId = ko.observable();
    self.TranWork_Id = ko.observable();
    self.TranWork_WorkCodeId = ko.observable('');
    self.TranWork_WorkCodeDesc = ko.observable('');
    self.TransWork_AccountCode = ko.observable('');
    self.TranWork_IsDeleted = ko.observable(false);
}

var workCodeModalNew = function () {
    var self = this;
    self.TranWork_pro_ProjectId = ko.observable();
    self.TranWork_Id = ko.observable();
    self.TranWork_WorkCodeId = ko.observable('');
    self.TranWork_WorkCodeDesc = ko.observable('');
    self.TransWork_AccountCode = ko.observable('');
    self.TranWork_IsDeleted = ko.observable(false);
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);
}

var WorkCodeDetailsKOVM = function () {
    var self = this;
    self.projectID = ko.observable();
    self.pro_Tran_WorkCode = ko.observableArray();
    self.pro_Tran_WorkCode.push(new workCodeModal(90));

    self.pro_tran_WorkCode_Deleted = ko.observableArray([]);
    self.Is_DraftFlag = ko.observable(false);

    self.workCodeDetailsVM = ko.observable(new workCodeModalNew());

    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);
    self.ApprovedFlag = ko.observable(false);
    self.Remark = ko.observable('');

    //Bind PIMS Users DropDown
    //self.getPimsUsersData = function () {
    //    //APIURL
    //    // var userName = self.UserName();
    //    $.ajax({
    //        type: "Get",
    //        dataType: "Json",
    //        //url: 'http://localhost:8081/api/ManageApplications/GetAllUser?UserName=' + userName, 
    //        url: APIUrl + 'General/GetPIMSUsers',
    //        //url: PMISAPIurl+'ManageApplications/GetAllUser?UserName=' + userName, 
    //        success: function (response) {
    //            ko.mapping.fromJS(response, {}, workCodeDetailsKOVM.pimsUsers);
    //        }
    //    });
    //}
    //self.getPimsUsersData();
    self.getPimsUsersData = function (userid, _appId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetApproversListByApplicationId?logedInUserId=' + userid + '&applicationId=' + _appId,
            success: function (response) {
                ko.mapping.fromJS(response, {}, workCodeDetailsKOVM.pimsUsers);
            }
        });
    }
    if (LoggedIn_userId != null && _appid != null) {
        self.getPimsUsersData(LoggedIn_userId, _appid);
    }
    self.btnApprovedWorkCode = function () {
        workCodeDetailsKOVM.ApprovedFlag(true);
        //workCodeDetailsKOVM.Remark('');
    }

    self.btnRejectWorkCode = function () {
        workCodeDetailsKOVM.ApprovedFlag(false);
        //workCodeDetailsKOVM.Remark('');
    }

    self.addWorkCode = function () {
        self.pro_Tran_WorkCode.push(new workCodeModal());
    }

    self.removeWorkCode = function (row) {
        row.TranWork_IsDeleted(true);
        self.pro_Tran_WorkCode.remove(row);
        self.pro_tran_WorkCode_Deleted.push(row);
    }

    self.SaveAsDraft = function () {
        $("#loader").show();
        workCodeDetailsKOVM.Is_DraftFlag(true);
        SaveData();
    }

    self.Submit = function () {
        $("#loader").show();
        workCodeDetailsKOVM.Is_DraftFlag(false);
        SaveData();
        $('#SelectWorkCodeApproverPopUp').modal('hide');
        window.location.href = "/Project/Project/ManageProjects";
    }

    self.SubmitByAdmin = function () {
        $("#loader").show();
        workCodeDetailsKOVM.Is_DraftFlag(false);
        SaveData();
        EnabledControlsProjectCommon();
    }
    self.btnCancel = function () {
        //history.back(-1);
        window.location.href = "/Project/Project/ManageProjects";
    }
    function SaveData() {
        if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
            var flag = false;
            //workCodeDetailsKOVM.pro_Tran_WorkCode
            $.each(self.pro_Tran_WorkCode(), function (index, val) {
                self.workCodeDetailsVM().TranWork_pro_ProjectId(self.projectID());
                self.workCodeDetailsVM().TabMenuId(WorkcodeDetails);
                //self.workCodeDetailsVM().ApprovedBy(self.pimsUserId());
                self.workCodeDetailsVM().Is_Draft(self.Is_DraftFlag());

                if (self.workCodeDetailsVM().Is_Draft() == false) {
                    if (self.workCodeDetailsVM().ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                        self.workCodeDetailsVM().ApprovedBy(self.pimsUserId);

                    }
                    else {
                        self.workCodeDetailsVM().ApprovedFlag(true);
                    }
                }
                else {
                    self.workCodeDetailsVM().ApprovedFlag(null);
                    self.workCodeDetailsVM().ApprovedBy(null);
                }

                self.workCodeDetailsVM().TranWork_WorkCodeId(val.TranWork_WorkCodeId());
                self.workCodeDetailsVM().TranWork_WorkCodeDesc(val.TranWork_WorkCodeDesc());
                self.workCodeDetailsVM().TransWork_AccountCode(val.TransWork_AccountCode());
                self.workCodeDetailsVM().TranWork_IsDeleted(val.TranWork_IsDeleted());
                self.workCodeDetailsVM().TranWork_Id(val.TranWork_Id());
                //val.TabMenuId(WorkcodeDetails);
            });


            if ($("#WorkCodeDetailsForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                var dataVal = self.workCodeDetailsVM();
                if (!flag && workCodeDetailsKOVM.workCodeDetailsVM() != null) {
                    $.ajax({
                        url: APIUrl + "project/AddWorkCodeDetails",
                        type: "post",
                        data: ko.toJSON(dataVal),
                        contentType: "application/json",
                        beforeSend: function () {
                            $("#loader").show();
                        },
                        complete: function () {
                            $("#loader").hide();
                        },
                        success: function (data) {
                            if (data > 0) {
                                if (self.projectID() != undefined && self.projectID() != 0 && self.projectID() != "" && self.projectID() != null) {
                                    projectVM.GetDataForButton(self.projectID());
                                }
                                workCodeDetailsKOVM.workCodeDetailsVM().TranWork_WorkCodeId(data);
                                // hide on 21 jan 
                                workCodeDetailsKOVM.pro_Tran_WorkCode()[0].TranWork_WorkCodeId(data);

                                alertify.success("Work code details saved successfully"); //Data saved successfully
                                $("#loader").hide();
                                //EnableDisableSumbitButton(self.projectID());
                                //self.AfterSaveFlag(true);
                            }
                        },
                        error: function (jqXHR, textStatus, errorThrown) {
                            alertify.error("Failure in saving Work Code Details");
                            $("#loader").hide();
                        }
                    });
                }
                else {
                    alertify.error("The Input fields are blank.");
                    $("#loader").hide();
                }
            }
            else {
                $("#WorkCodeDetailsForm").validationEngine();
                $("#loader").hide();
            }

        }
        else {
            alertify.error("Create a project to proceed.");
            $("#loader").hide();
        }

    }

    self.saveWorkCodeRemark = function () {
        $("loader").show();
        SaveWorkCodeRemark();
        //window.location.href = "/Project/Project/ManageProjects";
    }

    function SaveWorkCodeRemark() {
        if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
            if ($("#WorkCodeDetailsForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                //self.pro_Tran_WorkCode().TranWork_pro_ProjectId(self.projectID());
                //workCodeDetailsKOVM.pro_Tran_WorkCode().ApprovedBy(self.pimsUserId());
                //workCodeDetailsKOVM.pro_Tran_WorkCode().TabMenuId(NITRates);
                var ApprovedBy = self.pimsUserId();
                var pro_ProjectId = self.projectID();
                var TabMenuId = WorkcodeDetails;
                var Remark = self.Remark();
                var ApprovedFlag = self.ApprovedFlag();

                var dataVal = workCodeDetailsKOVM.pro_Tran_WorkCode();
                $.ajax({
                    url: APIUrl + "Project/AddUpdateProjectRemark",
                    type: "post",
                    //data: ko.toJSON(dataVal),
                    data: "{ ApprovedBy: '" + ApprovedBy + "',pro_ProjectId:'" + pro_ProjectId + "',TabMenuId:'" + TabMenuId + "',Remark:'" + Remark + "',ApprovedFlag:'" + ApprovedFlag + "' }",
                    contentType: "application/json",
                    beforeSend: function () {
                        $('#loader').show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (data) {
                        if (data > 0) {
                            alertify.success("Data saved successfully");
                            $("#loader").hide();
                            EnableDisableSumbitButton(data);
                            $('#ApprovedPopUpWorkCode').modal('toggle');
                            window.location.href = "/Project/Project/ManageProjects";
                        }

                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Failure in saving");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#WorkCodeDetailsForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Problem in Data Loading.");
            $("#loader").hide();
        }
    }

    //ko.computed(function () {
    //    return ko.toJSON(self.pro_Tran_WorkCode());
    //}).subscribe(function () {
    //    $("#btnWorkCodeSave").removeAttr("disabled");
    //    $("#btnWorkCodeSubmit").attr("disabled", "disabled");
    //});

    ko.computed(function () {
        return ko.toJSON(self.pro_Tran_WorkCode());
    }).subscribe(function () {
        //$("#btnWorkCodeSave").removeAttr("disabled");
        //$("#btnWorkCodeSubmit").attr("disabled", "disabled");
        self.AfterSaveFlag(false);
    });
}