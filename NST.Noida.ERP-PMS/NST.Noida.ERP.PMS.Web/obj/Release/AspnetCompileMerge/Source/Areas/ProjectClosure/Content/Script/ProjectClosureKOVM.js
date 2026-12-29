//Model
var ProjectClosureUpdateModel = function (projectId) {
    var self = this;
    self.pro_ProjectId = ko.observable(projectId());
    self.pro_status = ko.observable();
    self.pro_ClosureAmount = ko.observable();
    self.pro_ClosureDate = ko.observable();
    self.Bond_ClosureDate = ko.observable();
    self.pro_CBAmount = ko.observable();
    self.pro_VariationAmount = ko.observable();
    self.pro_Remarks = ko.observable();
    self.pro_Closure_ApprovedBy = ko.observable();
    self.pro_Closure_ApproveDate = ko.observable();
    self.pro_Closure_ApprovedFlag = ko.observable();
    self.pro_Closure_ApproverRemark = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);




    self.pro_Closure_ActualCompletionDate = ko.observable();
    self.pro_Closure_PanaltyTimeExtention = ko.observable();
    self.pro_Closure_DefaultMemo = ko.observable();
    self.pro_Closure_AnyOtherRecovery = ko.observable();
    self.pro_Closure_JuniorManager = ko.observable();
    self.pro_Closure_Manager = ko.observable();
    self.pro_Closure_SeniorManager = ko.observable();
    self.pro_Closure_SecurityWithHeldAmount = ko.observable();
}

function Arrayfilter() {

    if (projectClosureKOVM.ProjectMilestone().length > 0) {
        projectClosureKOVM.projectMilestoneCompletion(0);// set default value as 0
        ko.utils.arrayForEach(projectClosureKOVM.ProjectMilestone(), function (projectMilestone) {
            if (projectMilestone.mil_Id() > 0) {
                if (projectMilestone.mil_CompletionPercentage_Name() != '') {
                    var milestoneCompletion = parseInt(projectMilestone.mil_CompletionPercentage_Name());
                    projectClosureKOVM.projectMilestoneCompletion((projectClosureKOVM.projectMilestoneCompletion() == undefined ? 0 : projectClosureKOVM.projectMilestoneCompletion()) + milestoneCompletion); // replace that observable object in that array/list
                }
            }
        });
    }

}

//View model
var ProjectClosureKOVM = function () {
    var self = this;
    self.pro_ProjectId = ko.observable();
    self.projectStatus = ko.observableArray();/*ko.observableArray([{ 'Text': 'Open', 'Value': true }, { 'Text': 'Closed', 'Value': false }]);*/
    self.projectClosureDate = ko.observable('');
    self.BondClosureDate = ko.observable('');
    self.projectEndDate = ko.observable();
    self.ProjectMilestone = ko.observableArray();
    self.projectMilestoneCompletion = ko.observable();

    self.ClosureUpdate = new ProjectClosureUpdateModel(self.pro_ProjectId);
    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);
    self.ApprovedFlag = ko.observable();
    self.ReadOnlyClosureData = ko.observable(true);

    self.IsWaitingForApprovalProject = ko.observable(false);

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
    //            ko.mapping.fromJS(response, {}, projectClosureKOVM.pimsUsers);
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
                ko.mapping.fromJS(response, {}, projectClosureKOVM.pimsUsers);
            }
        });
    }
    if (LoggedIn_userId != null && _appid != null) {
        self.getPimsUsersData(LoggedIn_userId, _appid);
    }
    ////Get Status
    self.load_Status = function () {
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: APIUrl + 'General/GetStatusList',
            success: function (result) {
                self.projectStatus(result);
                self.ClosureUpdate.pro_status(self.ClosureUpdate.pro_status());

            }
        });
    }
    self.load_Status();

    //$root.ClosureUpdate.pro_status
    //self.ClosureUpdate.pro_status.subscribe(function (item) {

    //    if (item == 3) {
    //        projectClosureKOVM.ReadOnlyClosureData(false);
    //        $("#closuredate").attr("disabled", "disabled");
    //    }
    //    else {
    //        projectClosureKOVM.ReadOnlyClosureData(true);
    //        $("#closuredate").removeAttr("disabled", "disabled");
    //    }
    //})

    projectPMSPartialKOVM.pro_VariationAmount.subscribe(function (nval) {
        self.ClosureUpdate.pro_VariationAmount(nval);
    });
    projectPMSPartialKOVM.TranPro_ContractorBondAmount.subscribe(function (nval) {
        var ContractorBondAmount = parseFloat(nval);
        self.ClosureUpdate.pro_CBAmount(ContractorBondAmount);
    });
    projectPMSPartialKOVM.pro_Remarks.subscribe(function (nval) {
        self.ClosureUpdate.pro_Remarks(nval);
    });
    projectPMSPartialKOVM.pro_ClosureDate.subscribe(function (nval) {
        if (nval != null) {
            nval = CorrectDate(nval);
        }
        self.projectClosureDate(nval);
    });
    projectPMSPartialKOVM.Bond_ClosureDate.subscribe(function (nval) {
        if (nval != null) {
            nval = CorrectDate(nval);
        }
        self.BondClosureDate(nval);
    });
    projectPMSPartialKOVM.pro_status.subscribe(function (nval) {
        self.ClosureUpdate.pro_status(nval);
    });
    projectPMSPartialKOVM.pro_ClosureAmount.subscribe(function (nval) {
        self.ClosureUpdate.pro_ClosureAmount(nval);
    });

    // method called when projectmilestone is display for closure
    ko.computed(function () {
        return ko.toJSON(self.ProjectMilestone());
    }).subscribe(function () {
        $("#loader").show();
        $("#ClosureForm").show();
        $("#projectClosureHead").hide();
        //self.pro_ProjectId(pro_ProjectId);
        if (self.pro_ProjectId()) {
            var projectId= self.pro_ProjectId();
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: APIUrl + 'projectMilestone/FetchAllMilestonesById/?projectId=' + projectId,
                //url: APIUrl + 'projectMilestone/GetAllMilestoneWithTasksById',
                //data: "{ projectId:'" + projectId + "'}",
                success: function (response) {

                    self.projectEndDate(projectPMSPartialKOVM.pro_EndDate());
                    ko.mapping.fromJS(response, {}, self.ProjectMilestone);
                    $("#loader").hide();

                    // If Project Status is closed(false)
                    if (projectPMSPartialKOVM.pro_status() == false) {
                        $("#ClosureForm").hide(); $("#projectClosureHead").show();
                    } else { $("#ClosureForm").show(); $("#projectClosureHead").hide(); }
                }
            });
        }
        else {
            self.ProjectMilestone([]);
            self.ClosureUpdate.pro_status('');
            self.ClosureUpdate.pro_ClosureAmount('');
            self.projectClosureDate('');
            self.BondClosureDate('');
            self.ClosureUpdate.pro_CBAmount('');
            self.ClosureUpdate.pro_VariationAmount('');
            self.ClosureUpdate.pro_Remarks('');
            $("#loader").hide();
        }
    });


    self.btnCancel = function () {
        window.location.href = "/Project/Project/ManageProjects";
        //window.location.href = "/";
    }

    self.btnClosureApprove = function () {
        //self.ClosureUpdate.pro_Closure_ApprovedFlag(true);
        self.ClosureUpdate.ApprovedFlag(true);
        self.ClosureUpdate.Remark('');
    }
    self.btnClosureReject = function () {
        //self.ClosureUpdate.pro_Closure_ApprovedFlag(false);
        self.ClosureUpdate.ApprovedFlag(false);
        self.ClosureUpdate.Remark('');
    }

    self.CheckClosureAmount = function (obj, event) {

        if (event.originalEvent) { //user changed

            var varamt = parseFloat(self.ClosureUpdate.pro_VariationAmount()); var flgvarAmt = false;
            var varCBamount = parseFloat(self.ClosureUpdate.pro_CBAmount()); var flgvarCBamount = false;

            varamt = parseFloat(self.ClosureUpdate.pro_VariationAmount());
            varCBamount = parseFloat(self.ClosureUpdate.pro_CBAmount());
            if (varamt == null || varamt == '' || varamt == 'undefined' || isNaN(varamt)) //parseFloat(varamt) == 'NaN')
            {
                self.ClosureUpdate.pro_VariationAmount(0); flgvarAmt = true;
            }


            if (varCBamount == null || varCBamount == '' || varCBamount == 'undefined' || isNaN(varCBamount))//parseFloat(varCBamount) == 'NaN') 
            {
                self.ClosureUpdate.pro_CBAmount(0); flgvarCBamount = true;
            }




            var OriginalAmt = parseFloat(self.ClosureUpdate.pro_VariationAmount()) + self.ClosureUpdate.pro_CBAmount();

            if (flgvarAmt == true) { self.ClosureUpdate.pro_VariationAmount(''); }
            if (flgvarCBamount == true) { self.ClosureUpdate.pro_CBAmount('') }

            if (parseFloat(self.ClosureUpdate.pro_ClosureAmount()) > OriginalAmt) {
                alertify.error("Closure Amount should be less than or equal to the sum of CB Amount and Variation Amount.");
            } else { // program changed

            }
        }

    }

    self.SaveAsDraft = function () {
        $("#loader").show();
        self.ClosureUpdate.Is_Draft(true);
        SaveClosureData();
    }

    self.Submit = function () {
        $("#loader").show();
        self.ClosureUpdate.Is_Draft(false);
        if ($(".ApproverListApprove").validationEngine("validate", { validateNonVisibleFields: false })) {
            SaveClosureData();
        }
        else {
            $(".ApproverListApprove").validationEngine({});
            $("#loader").hide();
        }
       // $('#SelectClosureApproverPopUp').modal('hide');
       //window.location.href = "/Project/Project/ManageProjects";
    }

    self.SubmitByAdmin = function () {
        $("#loader").show();
        self.ClosureUpdate.Is_Draft(false);
        SaveClosureData();
        EnabledControlsProjectCommon();
    }

    function SaveClosureData() {
        if (self.pro_ProjectId()) {
            var closureFormq = $("#ClosureForm").validationEngine('validate', { validateNonVisibleFields: false });
            Arrayfilter();
            projectClosureKOVM.pro_ProjectId(self.pro_ProjectId());
            projectClosureKOVM.ClosureUpdate.TabMenuId(ProjectClosure);


            //projectClosureKOVM.ClosureUpdate.ApprovedBy(self.pimsUserId());
            if (projectClosureKOVM.ClosureUpdate.Is_Draft() == false) {
                if (projectClosureKOVM.ClosureUpdate.ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                    projectClosureKOVM.ClosureUpdate.ApprovedBy(self.pimsUserId);

                }
                else {
                    projectClosureKOVM.ClosureUpdate.ApprovedFlag(true);
                }
            }
            else {

                projectClosureKOVM.ClosureUpdate.ApprovedFlag(null);
                projectClosureKOVM.ClosureUpdate.ApprovedBy(null);
            }


            var closureForm = $("#ClosureForm").validationEngine('validate', { validateNonVisibleFields: false });
            if (closureForm) {
                var milestoneCount = projectClosureKOVM.ProjectMilestone().length;
                var milestoneCompletionTotalPercentage = projectClosureKOVM.projectMilestoneCompletion() / milestoneCount;

                if (isNaN(milestoneCompletionTotalPercentage)) { milestoneCompletionTotalPercentage = 0; }

                if (projectClosureKOVM.ClosureUpdate.pro_status() == status_type_closed)
                {
                    if (milestoneCompletionTotalPercentage != 100) {
                        $("#loader").hide();
                        alertify.error("User can update project only if all the milestone is marked as complete.");
                        return false;
                    }
                }
                
                    self.ClosureUpdate.pro_ProjectId(self.pro_ProjectId);
                self.ClosureUpdate.pro_ClosureDate(self.projectClosureDate());
                self.ClosureUpdate.Bond_ClosureDate(self.BondClosureDate());
                    Date.prototype.toJSON = function () {
                        return moment(this).format();
                    }
                    var ClosureUpdateDetails = ko.toJSON(self.ClosureUpdate);
                    var varamt = parseFloat(self.ClosureUpdate.pro_VariationAmount()); var flgvarAmt = false;
                    var varCBamount = parseFloat(self.ClosureUpdate.pro_CBAmount()); var flgvarCBamount = false;
                    if (varamt == null || varamt == '' || varamt == 'undefined' || isNaN(varamt)) //parseFloat(varamt) == 'NaN')
                    {
                        self.ClosureUpdate.pro_VariationAmount(0);
                        flgvarAmt = true;
                    }
                    if (varCBamount == null || varCBamount == '' || varCBamount == 'undefined' || isNaN(varCBamount))//parseFloat(varCBamount) == 'NaN') 
                    {
                        self.ClosureUpdate.pro_CBAmount(0); flgvarCBamount = true;
                    }
                    var OriginalAmt = parseFloat(self.ClosureUpdate.pro_VariationAmount()) + self.ClosureUpdate.pro_CBAmount();

                    if (flgvarAmt == true) { self.ClosureUpdate.pro_VariationAmount(''); }
                    if (flgvarCBamount == true) { self.ClosureUpdate.pro_CBAmount('') }

                    if (parseFloat(self.ClosureUpdate.pro_ClosureAmount()) > OriginalAmt) {
                        alertify.error("Closure Amount should be less than or equal to the sum of CB Amount and Variation Amount.");
                        $("#loader").hide();
                    }

                    //if (projectClosureKOVM.ClosureUpdate.pro_status() == status_type_closed)
                    //{

                    //}
                    //else {
                    self.ClosureUpdate.TabMenuId(ProjectClosure);
                    $.ajax({
                        type: "POST",
                        url: APIUrl + "ProjectClosures/UpdateProjectClosure",
                        data: ClosureUpdateDetails,
                        contentType: "application/json",
                        success: function (data) {
                            if (data) {

                                if (self.pro_ProjectId() != undefined && self.pro_ProjectId() != 0 && self.pro_ProjectId() != "" && self.pro_ProjectId() != null) {
                                    projectVM.GetDataForButton(self.pro_ProjectId());
                                }

                                $("#loader").hide();
                                alertify.success("Closure Successfully Updated").dismissOthers();

                                // new line
                                $('#SelectClosureApproverPopUp').modal('hide');
                                window.location.href = "/Project/Project/ManageProjects";
                                // new line
                            }
                            else {
                                $("#loader").hide();
                                alertify.error("Something went wrong").dismissOthers();
                            }
                        },
                    });
                    //}
               
                //}
            }
            else {
                $("#loader").hide();
            }
        }
        else {
            $("#loader").hide();
            //alertify.error("Create a project to proceed.");
        }
    }
    self.saveClosureRemark = function () {
        $("#loader").show();
        if (self.pro_ProjectId()) {
            // Validate Closure Form
            var closureForm = $("#ClosureForm").validationEngine('validate', { validateNonVisibleFields: false });
            if (closureForm) {
                $.ajax({
                    type: "POST",
                    url: APIUrl + "ProjectClosures/UpdateProjectClosureRemark",
                    data: ClosureUpdateDetails,
                    contentType: "application/json",
                    success: function (data) {
                        if (data) {
                            $("#loader").hide();
                            alertify.success("Record Successfully Updated").dismissOthers();
                            //window.location.href = "/ProjectClosure/ProjectClosure/ProjectClosureDetails";
                        }
                        else {
                            $("#loader").hide();
                            alertify.error("Something went wrong").dismissOthers();
                        }
                    },
                });
            }
        } else {
            $("#loader").hide();
        }
    }

    self.saveClosureRemark = function () {
        SaveClosureRemark();
        $('#ApprovedPopUpClosure').modal('toggle');
        window.location.href = "/Project/Project/ManageProjects";
    }

    function SaveClosureRemark() {
        if (self.pro_ProjectId() != 0 && self.pro_ProjectId() != undefined && self.pro_ProjectId() != null) {
            if ($("#ClosureForm").validationEngine('validate', { validateNonVisibleFields: false })) {

                var ApprovedBy = self.pimsUserId();
                var pro_ProjectId = self.pro_ProjectId();
                var TabMenuId = ProjectClosure;
                var Remark = projectClosureKOVM.ClosureUpdate.Remark();
                var ApprovedFlag = projectClosureKOVM.ClosureUpdate.ApprovedFlag();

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

                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Failure in saving");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#ClosureForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Problem in Data Loading.");
            $("#loader").hide();
        }
    }

//to go back to dashboard
self.btnCancel = function () {
    window.location.href = "/";
}

self.load_ProjectMilestoneData = function (projectId) {
    $("#loader").show();
    $.ajax({
        type: "GET",
        dataType: "Json",
        url: APIUrl + 'projectMilestone/FetchAllMilestonesById/?projectId=' + projectId,
        contentType: "application/json",
        beforeSend: function () {
            $('#loader').show();
        },
        complete: function () {
            $("#loader").hide();
        },
        success: function (response) {
            ko.mapping.fromJS(response, {}, self.ProjectMilestone);
            //self.projectOldMilestones = response;

            //var maxVal = 0;
            //$.each(self.ProjectMilestone(), function (index, val) {
            //    if (val.mil_Id() > maxVal) {
            //        maxVal = val.mil_Id();
            //    }
            //});
            //self.mil_project_index(maxVal);
            $("#loader").hide();
        },
        error: function (textStatus, errorThrown) {
            $("#loader").hide();
            //alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
        }
    });
}

}