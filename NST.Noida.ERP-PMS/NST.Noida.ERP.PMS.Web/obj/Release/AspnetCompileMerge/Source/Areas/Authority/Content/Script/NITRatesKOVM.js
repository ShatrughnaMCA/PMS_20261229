var NITRatesModal = function () {
    var self = this;
    self.pro_ProjectId = ko.observable();
    self.pro_Nit_Approval_Date = ko.observable();
    self.pro_JustificationRate = ko.observable(0);
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);
    self.TenderAmount = ko.observable();

    self.pro_Nit_Rate = ko.observable(0);
    self.BOQAmount = ko.observable(0);
    self.CessRate = ko.observable(0);
    self.pro_VendorName = ko.observable();

    self.pro_Nit_Amount = ko.pureComputed({

        read: function () {
            //var val = ((parseFloat(self.BOQAmount()) * (parseFloat(self.CessRate()) / 100)) + parseFloat(self.BOQAmount()));
            var val = (parseFloat(self.CessRate()) + parseFloat(self.BOQAmount()));
            if (isNaN(val))
                val = 0;
            return val.toFixed(2);
        },
        write: function (value) {
        },
        owner: this
    });

    self.pro_Nit_BelowAbove = ko.pureComputed({
        read: function () {
            var val = (((parseFloat(self.TenderAmount()) - parseFloat(self.pro_Nit_Amount())) / parseFloat(self.pro_Nit_Amount())) * 100);
            if (isNaN(val) || !isFinite(val)) // 21 Jan 2020 // || self.CessRate() == undefined || self.CessRate() == "" || val == Infinity)
                val = 0;
            return val.toFixed(2);
        },
        write: function (value) {
        },
        owner: this
    });

    self.pro_Justification_Amount = ko.observable();

    self.pro_Justification_BelowAbove = ko.pureComputed({

        read: function () {
            var val = (((parseFloat(self.TenderAmount()) - parseFloat(self.pro_Justification_Amount())) / parseFloat(self.pro_Justification_Amount())) * 100);
            if (isNaN(val) || !isFinite(val))
                val = 0;
            return val.toFixed(2);
        },
        write: function (value) {
        },
        owner: this
    });


}

var NITRatesKOVM = function () {
    var self = this;
    self.projectID = ko.observable();
    self.NITRateData = ko.observable(new NITRatesModal());
    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);

    self.IsContractorVisible = ko.observable(false);

    self.pro_Tran_NIT = ko.observableArray([]);   // keshav on 27 March 2019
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
    //            ko.mapping.fromJS(response, {}, nITRatesKOVM.pimsUsers);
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
                ko.mapping.fromJS(response, {}, self.pimsUsers);
            }
        });
    }
    if (LoggedIn_userId != null && _appid != null) {
        self.getPimsUsersData(LoggedIn_userId, _appid);
    }
    self.btnApprovedNITRates = function () {
        nITRatesKOVM.NITRateData().ApprovedFlag(true);
        nITRatesKOVM.NITRateData().Remark('');
    }

    self.btnRejectNITRates = function () {
        nITRatesKOVM.NITRateData().ApprovedFlag(false);
        nITRatesKOVM.NITRateData().Remark('');
    }

    self.SaveAsDraft = function () {
        $("#loader").show();
        nITRatesKOVM.NITRateData().Is_Draft(true);
        SaveData();
    }

    self.Submit = function () {
        $("#loader").show();
        nITRatesKOVM.NITRateData().Is_Draft(false);
        if ($(".ApproverListApprove").validationEngine("validate", { validateNonVisibleFields: false })) {
            SaveData();
            $('#SelectNITRatesApproverPopUp').modal('hide');
            window.location.href = "/Project/Project/ManageProjects";
        }
        else {
            $(".ApproverListApprove").validationEngine({});
            $("#loader").hide();
        }
    }

    self.saveNITRateRemark = function () {
        $("loader").show();
        SaveNITRateRemark();
        //window.location.href = "/Project/Project/ManageProjects";
    }


    self.SubmitByAdmin = function () {
        $("#loader").show();
        self.NITRateData().Is_Draft(false);
        SaveData();
        EnabledControlsProjectCommon();

    }

    self.btnCancel = function () {
        //history.back(-1);
        window.location.href = "/Project/Project/ManageProjects";
    }

    function SaveNITRateRemark() {
        if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
            if ($("#NITRatesForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                self.NITRateData().pro_ProjectId(self.projectID());
                nITRatesKOVM.NITRateData().ApprovedBy(self.pimsUserId());
                nITRatesKOVM.NITRateData().TabMenuId(NITRates);

                var ApprovedBy = self.pimsUserId();
                var pro_ProjectId = nITRatesKOVM.NITRateData().pro_ProjectId();
                var TabMenuId = NITRates;
                var Remark = nITRatesKOVM.NITRateData().Remark();
                var ApprovedFlag = nITRatesKOVM.NITRateData().ApprovedFlag();

                var dataVal = nITRatesKOVM.NITRateData;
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
                            $('#ApprovedPopUpNITRates').modal('toggle');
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
                $("#NITRatesForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Problem in Data Loading.");
            $("#loader").hide();
        }
    }

    function SaveData() {
        if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
            if ($("#NITRatesForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                self.NITRateData().pro_ProjectId(self.projectID());
                self.NITRateData().TabMenuId(NITRates);
                //self.NITRateData().ApprovedBy(self.pimsUserId());


                if (self.NITRateData().Is_Draft() == false) {
                    if (self.NITRateData().ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                        self.NITRateData().ApprovedBy(self.pimsUserId());
                        self.NITRateData().ApprovedFlag(null);

                    }
                    else {
                        self.NITRateData().ApprovedBy(self.pimsUserId());
                        self.NITRateData().ApprovedFlag(true);
                    }
                }
                else {
                    self.NITRateData().ApprovedFlag(null);
                    self.NITRateData().ApprovedBy(null);
                }

                if (self.NITRateData().pro_Nit_Approval_Date() != null) {
                    self.NITRateData().pro_Nit_Approval_Date = ko.observable(moment(self.NITRateData().pro_Nit_Approval_Date()).format("MM/DD/YYYY"));
                    // projectVM.projectInfo.pro_Sanction_Estimation_Date = ko.observable(CorrectDate(projectVM.projectInfo.pro_Sanction_Estimation_Date()));

                }

                var dataVal = self.NITRateData();
                if (self.NITRateData().pro_Nit_Amount() != undefined && self.NITRateData().pro_Nit_Approval_Date() != undefined && self.NITRateData().pro_Justification_Amount() != undefined) {
                    $.ajax({
                        url: APIUrl + "project/AddUpdateNITRates",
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
                            if (self.projectID() != undefined && self.projectID() != 0 && self.projectID() != "" && self.projectID() != null) {
                                projectVM.GetDataForButton(self.projectID());
                            }
                            alertify.success("Tender Open Details Data saved successfully."); //Data saved successfully
                            $("#loader").hide();

                            //EnableDisableSumbitButton(self.projectID());
                            //self.AfterSaveFlag(true);
                        },
                        error: function (jqXHR, textStatus, errorThrown) {
                            alertify.error("Failure in saving Project");
                            $("#loader").hide();
                        }
                    });
                }
                else {
                    alertify.error("Fill all the Input fields.");
                    $("#loader").hide();
                }
            }
            else {
                $("#NITRatesForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            //alertify.error("Create a project to proceed.");
            $("#loader").hide();
        }
    }

    //ko.computed(function () {
    //    return ko.toJSON(self.NITRateData());
    //}).subscribe(function () {
    //    self.AfterSaveFlag(false);
    //});
}