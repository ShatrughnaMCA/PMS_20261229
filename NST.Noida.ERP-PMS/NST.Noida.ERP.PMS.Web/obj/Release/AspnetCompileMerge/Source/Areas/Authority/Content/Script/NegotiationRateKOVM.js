var NegotiationPrototype = function () {
    var self = this;
    self.TranPro_pro_ProjectId = ko.observable();
    self.TranPro_Negotiation = ko.observable('False');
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
    self.NegotiationVM = ko.observable(new NegotiationPrototype());

    self.projectID = ko.observable();
    self.ProjectApprovedByList = ko.observableArray();
   
    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);

    self.InitializeNegotiation = function () {

    }

    self.CancelSaveNegotiationAction = function () {
        //history.back(-1);
        window.location.href = "/Authority/Project/ManageProject";
    }

    self.SaveProjectBondNegotiation = function () {
        var _nrTranProId = $('#TranPro_Id').val();
        var _nrProjectId = $('#NewProjectId').val();
        if (_nrTranProId != 0 && _nrTranProId != undefined && _nrTranProId != '') {
            if ($("#negotiation-container").validationEngine("validate", { validateNonVisibleFields: true })) {
                self.NegotiationVM().TranPro_pro_ProjectId(_nrProjectId);
                //self.NegotiationVM().TabMenuId(NegotiationRate);

                $.ajax({
                    url: "/Authority/Project/SaveProjectContractBondNegotiationRate",
                    type: "post",
                    data: ko.toJSON(self.NegotiationVM()),
                    contentType: "application/json",
                    beforeSend: function () {
                        $('#loader').show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (response) {
                        if (response.ReturnType == 'SUCCESS') {
                            alertify.success("Negotiation Rates saved successfully.");
                            $("#loader").hide();
                        }
                        else {
                            alertify.error("Provider Failed to save data.");
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Network Error! Try again later.....");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#negotiation-container").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Create a project to proceed.");
            $("#loader").hide();
        }
    }





    //self.SaveProjectBondNegotiation = function () {
    //    $("#loader").show();
    //    SaveNegotiationRemark();
    //    window.location.href = "/Project/Project/ManageProjects";
    //}

    //function SaveNegotiationRemark() {

    //    if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
    //        if ($("#NegotiationRateForm").validationEngine("validate", { validateNonVisibleFields: true })) {
    //            self.NegotiationVM().TranPro_pro_ProjectId(self.projectID());
    //            self.NegotiationVM().ApprovedBy(self.pimsUserId());
    //            self.NegotiationVM().TabMenuId(NegotiationRate);

    //            var ApprovedBy = self.pimsUserId();
    //            var pro_ProjectId = self.projectID();
    //            var TabMenuId = NegotiationRate;
    //            var Remark = self.NegotiationVM().Remark();
    //            var ApprovedFlag = self.NegotiationVM().ApprovedFlag();

    //            //var dataVal = self.NegotiationVM();
    //            $.ajax({
    //                url: APIUrl + "Project/AddUpdateProjectRemark",
    //                type: "post",
    //                //data: ko.toJSON(dataVal),
    //                data: "{ ApprovedBy: '" + ApprovedBy + "',pro_ProjectId:'" + pro_ProjectId + "',TabMenuId:'" + TabMenuId + "',Remark:'" + Remark + "',ApprovedFlag:'" + ApprovedFlag + "' }",
    //                contentType: "application/json",
    //                beforeSend: function () {
    //                    $('#loader').show();
    //                },
    //                complete: function () {
    //                    $("#loader").hide();
    //                },
    //                success: function (data) {
    //                    if (data > 0) {
    //                        alertify.success("Data saved successfully");
    //                        $("#loader").hide();
    //                        $('#ApprovedPopUpNegotiation').modal('toggle');
    //                        EnableDisableSumbitButton(self.projectID());
    //                    }

    //                },
    //                error: function (jqXHR, textStatus, errorThrown) {
    //                    alertify.error("Failure in saving Project");
    //                    $('#ApprovedPopUpNegotiation').modal('toggle');
    //                    $("#loader").hide();
    //                }
    //            });
    //        }
    //        else {
    //            $("#NegotiationRateForm").validationEngine();
    //            $("#loader").hide();
    //        }
    //    }
    //    else {
    //        alertify.error("Create a project to proceed.");
    //        $("#loader").hide();
    //    }
    //}
}