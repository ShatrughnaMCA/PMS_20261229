var TentativeVariationModal = function () {
    var self = this;
    self.pro_ProjectId = ko.observable();
    self.pro_VariationAmount = ko.observable();
    self.pro_Variation_Approved_By = ko.observable();
    self.pro_Variation_Approval_Date = ko.observable();
    self.pro_Extended_Date_Completion = ko.observable();
    self.pro_Variation_Remark = ko.observable();
    self.pro_Variation_Initiation_Date = ko.observable();
    self.pro_Variation_Approved_Flag = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);
    self.ApprovedByVariation = ko.observable();
    self.ApproveDateVariation = ko.observable();
    self.ApprovedFlagVariation = ko.observable();

    //self.pro_Hurdle_Extention_Date = ko.observable();
    //self.pro_Hurdle_Approved_By = ko.observable();
    //self.Pro_Hurdle_Reason = ko.observable();
    //self.pro_Hurdle_Initiation_Date = ko.observable();
}

var TentativeVariationKOVM = function () {
    var self = this;
    self.projectID = ko.observable();
    self.ProjectVariationApprovedByList = ko.observableArray();
    self.TentativeVariationData = ko.observable(new TentativeVariationModal());
    self.AfterSaveFlag = ko.observable(false);

    //self.AddedBy = ko.observable();
    self.UserType = ko.observable();
    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();

    self.IsWork = ko.observable();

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
    //            ko.mapping.fromJS(response, {}, variationKOVM.ProjectVariationApprovedByList);

    //            $.each(variationKOVM.ProjectVariationApprovedByList(), function (index, val) {

    //                if (val != null && val != undefined)
    //                {
    //                    if (val.Text().trim() !='PMSAdmin') {
    //                    variationKOVM.ProjectVariationApprovedByList.remove(val);
    //                    //return false;
    //                    }
    //                }
    //            });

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
                ko.mapping.fromJS(response, {}, variationKOVM.ProjectVariationApprovedByList);
                if (variationKOVM.TentativeVariationData().pro_Variation_Approved_By() != undefined && variationKOVM.TentativeVariationData().pro_Variation_Approved_By() != null) {
                    variationKOVM.TentativeVariationData().pro_Variation_Approved_By(parseInt(variationKOVM.TentativeVariationData().pro_Variation_Approved_By()));
                }
            }
        });
    }
    if (LoggedIn_userId != null && _appid != null) {
        self.getPimsUsersData(LoggedIn_userId, _appid);
    }

    //self.loadProjectVariationApprovedByList1 = function () {
    //    var aa = 'Variation_Approved_By';
    //    $.ajax({
    //        type: "GET",
    //        dataType: "Json",
    //        contentType: 'application/json;',
    //        url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
    //        //url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + AssignedTo,
    //        success: function (response) {
    //            ko.mapping.fromJS(response, {}, self.ProjectVariationApprovedByList);
    //        }
    //    });
    //}
    //self.loadProjectVariationApprovedByList1();

    self.btnCancel = function () {
        //history.back(-1);
        window.location.href = "/Project/Project/ManageProjects";
    }

    self.btnApprove = function () {
        self.TentativeVariationData().ApprovedFlag(true);
        self.TentativeVariationData().Remark('');
    }

    self.btnReject = function () {
        self.TentativeVariationData().ApprovedFlag(false);
        self.TentativeVariationData().Remark('');
    }

    //self.SaveVariation = function () {

    //    $("#loader").show();
    //    self.TentativeVariationData().Is_Draft(true);
    //    if (self.TentativeVariationData().Is_Draft() == true) {
    //        //self.TentativeVariationData().pro_Variation_Approved_By('');
    //        if (self.TentativeVariationData().pro_Variation_Approved_By() != ""
    //            && self.TentativeVariationData().pro_Variation_Approved_By() != null) {
    //            self.TentativeVariationData().pro_Variation_Approved_By('');
    //            alertify.success("In draft, not allow to select approvedby from list.");
    //        }
    //        else {
    //            self.TentativeVariationData().pro_Variation_Approved_By('');
    //            SaveData();
    //        }
    //    }
    //    else {
    //        SaveData();
    //    }
    //  }
    //    $("#loader").hide();
    //}
    self.SaveVariation = function ()
    {
        $("#loader").show();
        self.TentativeVariationData().Is_Draft(true);
        if (variationKOVM.IsWork() == true) {
            SaveData();
        }
        $("#loader").hide();
    }

    self.SaveVariationAdmin = function () {
        $("#loader").show();
        self.TentativeVariationData().Is_Draft(true);
        SaveData();
    }

    self.SubmitVariation = function () {
        $("#loader").show();
        self.TentativeVariationData().Is_Draft(false);
        SaveData();
        
    }

    self.SubmitVariationAdmin = function () {
        $("#loader").show();
        self.TentativeVariationData().Is_Draft(false);
        SaveData();
        $("#loader").hide();
        
    }

    //self.SubmitVariation = function () {
    //    var approvedby = $("#projectDriven").val();
    //    if (variationKOVM.TentativeVariationData().pro_Variation_Approved_By() != null && variationKOVM.TentativeVariationData().pro_Variation_Approved_By() != undefined
    //        && variationKOVM.TentativeVariationData().pro_Variation_Approved_By() != '' && variationKOVM.TentativeVariationData().pro_Variation_Approved_By() != 0)
    //    {
    //        self.TentativeVariationData().Is_Draft(false);
    //        SaveData();
    //        if (variationKOVM.UserType() == 'A') {

    //        }
    //        else { window.location.href = "/Project/Project/ManageProjects";}
           
    //    }
    //    else {

    //        if (approvedby == null || approvedby == undefined || approvedby == '') {
    //            alertify.success("Select approved by from list."); //Data saved successfully
    //        }
    //        else {
    //            self.TentativeVariationData().Is_Draft(false);
    //            SaveData();
    //            window.location.href = "/Project/Project/ManageProjects";
    //        }
    //    }
    //}

    self.saveTentativeRemark = function () {
        $("#loader").show();
        SaveRemark();
        window.location.href = "/Project/Project/ManageProjects";
    }


    function SaveData() {
        if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
            if ($("#tentativeVariation").validationEngine("validate", { validateNonVisibleFields: true })) {
                self.TentativeVariationData().pro_ProjectId(self.projectID());
                self.TentativeVariationData().TabMenuId(TentativeVariation);

                if (self.TentativeVariationData().Is_Draft() == false) {
                    if (self.TentativeVariationData().pro_Variation_Approved_By() != projectVM.projectInfo.pro_AddedBy()) {
                        self.TentativeVariationData().ApprovedBy(self.TentativeVariationData().pro_Variation_Approved_By());
                    }
                    else {
                        self.TentativeVariationData().ApprovedBy(self.TentativeVariationData().pro_Variation_Approved_By());
                        self.TentativeVariationData().ApprovedFlag(true);
                    }
                }
                else {
                    self.TentativeVariationData().ApprovedFlag(null);
                    self.TentativeVariationData().ApprovedBy(null);
                }





                //self.TentativeVariationData().ApprovedBy(self.TentativeVariationData().pro_Variation_Approved_By());
                self.TentativeVariationData().pro_Extended_Date_Completion(CorrectDate(self.TentativeVariationData().pro_Extended_Date_Completion()));
                self.TentativeVariationData().pro_Variation_Initiation_Date(CorrectDate(self.TentativeVariationData().pro_Variation_Initiation_Date()));

                var dataVal = self.TentativeVariationData();
                $.ajax({
                    url: APIUrl + "project/AddUpdateVariation",
                    type: "post",
                    data: ko.toJSON(dataVal),
                    contentType: "application/json",
                    success: function (data) {
                        if (data > 0) {
                            if (self.projectID() != undefined && self.projectID() != 0 && self.projectID() != "" && self.projectID() != null) {
                                projectVM.GetDataForButton(self.projectID());
                            }
                            alertify.success("Tentative Variation saved successfully"); //Data saved successfully
                            $("#loader").hide();
                            EnableDisableSumbitButton(self.projectID());
                            window.location.href = "/Project/Project/ManageProjects";
                            //self.AfterSaveFlag(true);
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Failure in saving Project");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#tentativeVariation").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            //alertify.error("Create a project to proceed.");
            $("#loader").hide();
        }
    }

    function SaveRemark() {
        if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
            if ($("#tentativeVariation").validationEngine("validate", { validateNonVisibleFields: true })) {
                //self.NegotiationRateModalData().TranPro_pro_ProjectId(self.projectID());
                //self.NegotiationRateModalData().ApprovedBy(self.pimsUserId());
                //self.NegotiationRateModalData().TabMenuId(NegotiationRate);

                var ApprovedBy = self.TentativeVariationData().pro_Variation_Approved_By();
                var pro_ProjectId = self.projectID();
                var TabMenuId = TentativeVariation;
                var Remark = self.TentativeVariationData().Remark();
                var ApprovedFlag = self.TentativeVariationData().ApprovedFlag();

                //var dataVal = self.NegotiationRateModalData();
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
                            $('#ApprovedPopUpTentative').modal('toggle');
                            EnableDisableSumbitButton(self.projectID());
                            
                        }

                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Failure in saving Project");
                        $('#ApprovedPopUpTentative').modal('toggle');
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#tentativeVariation").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Create a project to proceed.");
            $("#loader").hide();
        }
    }

    //function SaveRemark() {
    //    if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
    //        if ($("#tentativeVariation").validationEngine("validate", { validateNonVisibleFields: true })) {
    //            self.TentativeVariationData().pro_ProjectId(self.projectID());
    //            var dataVal = self.TentativeVariationData();
    //            $.ajax({
    //                url: APIUrl + "project/AddUpdateVariationRemark",
    //                type: "post",
    //                data: ko.toJSON(dataVal),
    //                contentType: "application/json",
    //                success: function (data) {
    //                    alertify.success("Data saved successfully");
    //                    $("#loader").hide();
    //                    EnableDisableSumbitButton(self.projectID());
    //                },
    //                error: function (jqXHR, textStatus, errorThrown) {
    //                    alertify.error("Failure in saving Tentative Variation");
    //                    $("#loader").hide();
    //                }
    //            });
    //        }
    //        else {
    //            $("#tentativeVariation").validationEngine();
    //            $("#loader").hide();
    //        }
    //    }
    //    else {
    //        alertify.error("Create a project to proceed.");
    //        $("#loader").hide();
    //    }
    //}
}
