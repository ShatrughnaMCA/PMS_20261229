var VariationPrototype = function () {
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

var TentativeVariationVVM = function () {
    var self = this;
    self.VariationVM = ko.observable(new VariationPrototype());

    self.projectID = ko.observable();
    self.VariationApproverDropDownList = ko.observableArray();
   
    self.AfterSaveFlag = ko.observable(false);

    //self.AddedBy = ko.observable();
    self.UserType = ko.observable();
    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();

    self.IsWork = ko.observable();
    
    self.BindVariationApproverDropDownList = function (userid, _appId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetApproverListAsDataSource?RefId=107',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, _tvvm.VariationApproverDropDownList);
                if (_tvvm.VariationVM().pro_Variation_Approved_By() != undefined && _tvvm.VariationVM().pro_Variation_Approved_By() != null) {
                    _tvvm.VariationVM().pro_Variation_Approved_By(parseInt(_tvvm.VariationVM().pro_Variation_Approved_By()));
                }
            }
        });
    }
    if (LoggedIn_userId != null && _appid != null) {
        self.BindVariationApproverDropDownList(LoggedIn_userId, _appid);
    }
    
    self.CancelVariationDetail = function () {
        //history.back(-1);
        window.location.href = "/Authority/Project/ManageProject";
    }

    self.SubmitVariationDetail = function () {
        $("#loader").show();
        var _tvProjectId = $('#NewProjectId').val();
        //self.VariationVM().pro_ProjectId(_tvProjectId);
        if (_tvProjectId != 0 && _tvProjectId != undefined && _tvProjectId != '') {
            if ($("#tentativeVariation").validationEngine("validate", { validateNonVisibleFields: true })) {
                self.VariationVM().pro_ProjectId(_tvProjectId);
                //self.VariationVM().TabMenuId(TentativeVariation);

                //if (self.VariationVM().Is_Draft() == false) {
                //    if (self.VariationVM().pro_Variation_Approved_By() != projectVM.projectInfo.pro_AddedBy()) {
                //        self.VariationVM().ApprovedBy(self.VariationVM().pro_Variation_Approved_By());
                //    }
                //    else {
                //        self.VariationVM().ApprovedBy(self.VariationVM().pro_Variation_Approved_By());
                //        self.VariationVM().ApprovedFlag(true);
                //    }
                //}
                //else {
                //    self.VariationVM().ApprovedFlag(null);
                //    self.VariationVM().ApprovedBy(null);
                //}

                ////self.VariationVM().ApprovedBy(self.VariationVM().pro_Variation_Approved_By());
                //self.VariationVM().pro_Extended_Date_Completion(CorrectDate(self.VariationVM().pro_Extended_Date_Completion()));
                //self.VariationVM().pro_Variation_Initiation_Date(CorrectDate(self.VariationVM().pro_Variation_Initiation_Date()));

                var dataVal = self.VariationVM();
                $.ajax({
                    url: "/Authority/Project/SaveProjectTentativeVariation",
                    type: "post",
                    data: ko.toJSON(dataVal),
                    contentType: "application/json",
                    success: function (response) {
                        if (response.ReturnType == 'SUCCESS') {
                            alertify.success("Tentative Variation saved successfully");
                            $("#loader").hide();
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Network Error! Try again later...");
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
        $("#loader").hide();
    }

    self.GetVariationDetailByProjectId = function (projectId) {
        $("#loader").show();
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetProjectTentativeVariationById/?pro_ProjectId=' + projectId,
            contentType: "application/json",
            beforeSend: function () {
                $('#loader').show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.VariationVM);
                $("#loader").hide();
            },
            error: function (textStatus, errorThrown) {
                $("#loader").hide();
                alertify.error("Network Error! Try again later....").dismissOthers();
            }
        });
    }
}
