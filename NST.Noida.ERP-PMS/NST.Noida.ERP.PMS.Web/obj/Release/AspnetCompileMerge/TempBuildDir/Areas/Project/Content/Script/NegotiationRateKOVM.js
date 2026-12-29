var NegotiationRateModal = function () {
    var self = this;
    self.TranPro_pro_ProjectId = ko.observable();
    self.TranPro_NegotiationRate = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TranPro_NegotiationInitiatedDate = ko.observable();
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);


    self.ApprovedByNegotation = ko.observable();
    self.ApproveDateNegotation = ko.observable();
    self.ApprovedFlagNegotation = ko.observable();

}

var NegotiationRateKOVM = function () {
    var self = this;
    self.projectID = ko.observable();
    self.ProjectApprovedByList = ko.observableArray();
    self.NegotiationRateModalData = ko.observable(new NegotiationRateModal());
    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);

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
    //            ko.mapping.fromJS(response, {}, negotiationRateKOVM.pimsUsers);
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

    self.loadProjectApprovedByList = function () {
        var aa = 'Variation_Approved_By';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectApprovedByList);
            }
        });
    }
    self.loadProjectApprovedByList();

    self.btnCancel = function () {
        //history.back(-1);
        window.location.href = "/Project/Project/ManageProjects";
    }

    self.btnNegotiationApprove = function () {
        self.NegotiationRateModalData().ApprovedFlag(true);
        self.NegotiationRateModalData().Remark('');
    }

    self.btnNegotiationReject = function () {
        self.NegotiationRateModalData().ApprovedFlag(false);
        self.NegotiationRateModalData().Remark('');
    }

    self.SaveAsDraft = function () {
        $("#loader").show();
        negotiationRateKOVM.NegotiationRateModalData().Is_Draft(true);
        SaveData();
    }

    self.SubmitNegotiationRate = function () {
        $("#loader").show();
        negotiationRateKOVM.NegotiationRateModalData().Is_Draft(false);
        if ($(".ApproverListApprove").validationEngine("validate", { validateNonVisibleFields: false })) {
            SaveData();
            $("#SelectNegotiationApproverPopUp").modal('hide');
            window.location.href = "/Project/Project/ManageProjects";
        }
        else {
            $(".ApproverListApprove").validationEngine({});
            $("#loader").hide();
        }
    }
    self.SubmitByAdmin = function () {
        $("#loader").show();
        negotiationRateKOVM.NegotiationRateModalData().Is_Draft(false);
        SaveData();
        EnabledControlsProjectCommon();
    }
    function SaveData() {
        if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
            if ($("#NegotiationRateForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                self.NegotiationRateModalData().TranPro_pro_ProjectId(self.projectID());
                //c(self.pimsUserId());
                self.NegotiationRateModalData().TabMenuId(NegotiationRate);

                if (self.NegotiationRateModalData().Is_Draft() == false) {
                    if (self.NegotiationRateModalData().ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                        self.NegotiationRateModalData().ApprovedBy(self.pimsUserId);

                    }
                    else {
                        self.NegotiationRateModalData().ApprovedFlag(true);
                    }
                }
                else {
                    self.NegotiationRateModalData().ApprovedFlag(null);
                    self.NegotiationRateModalData().ApprovedBy(null);
                }

                var dataVal = self.NegotiationRateModalData();


                $.ajax({
                    url: APIUrl + "Project/AddUpdateNegotiationRate",
                    type: "post",
                    data: ko.toJSON(dataVal),
                    contentType: "application/json",
                    beforeSend: function () {
                        $('#loader').show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (responsedata) {
                        if (responsedata > 0) {
                            if (self.projectID() != undefined && self.projectID() != 0 && self.projectID() != "" && self.projectID() != null) {
                                projectVM.GetDataForButton(self.projectID());
                            }
                            alertify.success("Negotiation Rates saved successfully."); //Data saved successfully
                            $("#loader").hide();
                            //EnableDisableSumbitButton(self.projectID());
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
                $("#NegotiationRateForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            //alertify.error("Create a project to proceed.");
            $("#loader").hide();
        }
    }

    self.saveNegotiationRemark = function () {
        $("#loader").show();
        SaveNegotiationRemark();
        window.location.href = "/Project/Project/ManageProjects";
    }

    function SaveNegotiationRemark() {

        if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
            if ($("#NegotiationRateForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                self.NegotiationRateModalData().TranPro_pro_ProjectId(self.projectID());
                self.NegotiationRateModalData().ApprovedBy(self.pimsUserId());
                self.NegotiationRateModalData().TabMenuId(NegotiationRate);

                var ApprovedBy = self.pimsUserId();
                var pro_ProjectId = self.projectID();
                var TabMenuId = NegotiationRate;
                var Remark = self.NegotiationRateModalData().Remark();
                var ApprovedFlag = self.NegotiationRateModalData().ApprovedFlag();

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
                            $('#ApprovedPopUpNegotiation').modal('toggle');
                            EnableDisableSumbitButton(self.projectID());
                        }

                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Failure in saving Project");
                        $('#ApprovedPopUpNegotiation').modal('toggle');
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#NegotiationRateForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Create a project to proceed.");
            $("#loader").hide();
        }
    }
}