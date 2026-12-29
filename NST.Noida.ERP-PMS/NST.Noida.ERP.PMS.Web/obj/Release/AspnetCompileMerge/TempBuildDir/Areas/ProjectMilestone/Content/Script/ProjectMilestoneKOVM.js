
var MilestonePrototype = function (projectId, milindex) {
    var self = this;
    self.mil_Id = ko.observable();
    self.mil_Name = ko.observable().extend({ required: true });
    self.mil_EndDate = ko.observable();
    self.mil_StartDate = ko.observable();
    self.mil_InspectedDate = ko.observable();
    self.mil_InspectedBy = ko.observable();
    self.mil_Remarks = ko.observable();
    self.mil_pro_ProjectId = ko.observable(projectId());
    self.mil_SytemCreatedDate = ko.observable();
    self.mil_LastModifiedDate = ko.observable();
    self.mil_AddedBy = ko.observable();
    self.mil_UpdatedBy = ko.observable();
    self.mil_IsActive = ko.observable(1);
    self.mil_InspectedStatus = ko.observable();
    self.mil_IsDone = ko.observable(true);
    self.mil_IsEdited = ko.observable(true);
    self.IsVisible = ko.observable(false);
    self.mil_TotalWorkPercentage = ko.observable();
    self.mil_index = ko.observable(milindex());
    self.mil_ActualWorkPercentage = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.ProjectTasks = ko.observableArray([]);
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);
    self.IsTaskCollapsable = ko.observable(false);
    self.ApprovedByMileStone = ko.observable();
    self.ApproveDateMileStone = ko.observable();
    self.ApprovedFlagMileStone = ko.observable();
    // Added on 03/29/2019
    self.TentativeFileName = ko.observable();
    self.NewCB_TenderAmount = ko.observable();
    self.NewCBAmount = ko.observable();
    self.AboveBelowCBAmt = ko.observable();
    self.WorkPercentageAfterVariation = ko.observable();
}

var TentativeVariation_Model = function () {
    var self = this;
    self.MilestoneId = ko.observable();
    self.TentativeExcelFileName = ko.observable();
    self.NewCB_TenderAmount = ko.observable();
    self.IsAboveTenderAmt = ko.observable();
    self.NewCBAmount = ko.observable();
    self.AboveBelowCBAmt = ko.pureComputed({
        read: function () {
            var val = (((parseFloat(self.NewCB_TenderAmount()) - parseFloat(self.NewCBAmount())) / parseFloat(self.NewCB_TenderAmount())) * 100);
            if (isNaN(val) || self.NewCB_TenderAmount() == undefined || self.NewCB_TenderAmount() == "" || self.NewCBAmount() == undefined || self.NewCBAmount() == "")
                val = 0;
            if (val.toFixed(2) >= 0)
                self.IsAboveTenderAmt(false);
            else
                self.IsAboveTenderAmt(true);
            return (Math.abs(val.toFixed(2)));
        },
        write: function (value) {
        },
        owner: this
    });
}

//ViewModel
function MilestoneViewModel() {
    var self = this;
    self.projectMilestones = ko.observableArray([]);
    self.mil_workPercentageDropDown = ko.observableArray();
    self.projectId = ko.observable();
    self.projectOldMilestones = [];
    self.deletedMilestones = ko.observableArray();

    self.mil_project_index = ko.observable();
    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);

    self.taskStatus = ko.observableArray();
    self.ProjectTaskAssignedTo = ko.observableArray();
    self.Is_DraftFlag = ko.observable(false);
    self.ApprovedFlag = ko.observable(); self.ApprovedBy = ko.observable();
    self.Remark = ko.observable();
    self.canAddMilestone = ko.observable(false);

    self.EstimatedTenderAmount = ko.observable();

    self.TentativeVariationVM = ko.observable(new TentativeVariation_Model());

    //Bind PIMS Users DropDown
    //self.getPimsUsersData = function () {
    //    $.ajax({
    //        type: "Get",
    //        dataType: "Json",
    //        url: APIUrl + 'General/GetPIMSUsers',
    //        success: function (response) {
    //            ko.mapping.fromJS(response, {}, milestoneVM.pimsUsers);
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
                ko.mapping.fromJS(response, {}, milestoneVM.pimsUsers);
            }
        });
    }
    if (LoggedIn_userId != null && _appid != null) {
        self.getPimsUsersData(LoggedIn_userId, _appid);
    }
    //method called when edit button(pencil icon) is clicked.---------------------------
    self.editMilestone = function (milestone) {
        milestone.mil_IsDone(!milestone.mil_IsDone());
        milestone.mil_IsEdited(true);
    }

    self.btnCancel = function () {
        //window.location.href = "/";
        window.location.href = "/Project/Project/ManageProjects";
    }

    self.fileSelect = function (elemet, event) {
        var files = event.target.files;// FileList object
        // Loop through the FileList and render image files as thumbnails.
        for (var i = 0, f; f = files[i]; i++) {

            var reader = new FileReader();

            reader.onload = (function (theFile) {
                self.TentativeVariationVM().TentativeExcelFileName(theFile.name);
                return function (e) {

                };
            })(f);

        }
    };

    self.deleteMilestoneTasks = function (data) {

    }

    self.OpenPopuUpTentativeVariation = function (data) {
        var TenderAmt = 0;
        self.EstimatedTenderAmount(parseFloat(projectVM.projectInfo.pro_EstimatedCost()));
        TenderAmt = parseFloat((parseFloat(projectVM.projectInfo.pro_EstimatedCost()) * data.mil_TotalWorkPercentage()) / 100);
        $('#TentativeVariationPopUp').modal('show');
        $('#ParentIDTentative').val(data.mil_Id());
        self.TentativeVariationVM().MilestoneId(data.mil_Id());
        self.TentativeVariationVM().TentativeExcelFileName(data.TentativeFileName());
        self.TentativeVariationVM().NewCB_TenderAmount(TenderAmt);
        self.TentativeVariationVM().NewCBAmount(data.NewCBAmount());
        self.TentativeVariationVM().AboveBelowCBAmt(Math.abs(data.AboveBelowCBAmt()));
    }

    self.deleteMilestone = function (milestone) {
        alertify.confirm('Information!', 'Are you sure, you want to delete this milestone?', function () {
            milestone.mil_IsActive(2);

            if (!milestone.mil_Id()) {
                self.projectMilestones.remove(milestone);
            }
            else {
                var response = milestone.ProjectTasks();
                var IsTaskExist = false;
                $.each(response, function (index, val) {
                    if (val.data_Type() != "deleted") {
                        IsTaskExist = true;
                        return false;
                    }
                });

                if (response.count == 0 || !IsTaskExist) {
                    self.deletedMilestones.push(milestone);
                    self.projectMilestones.remove(milestone);

                }
                else
                    alertify.error("This Cannot be deleted as its Tasks Exists.").dismissOthers();
            }
            MoveToPreviousPage('grid');
        }
            , function () {
                // no
            });

    }

    self.load_ProjectMilestoneData = function (projectId) {
        $("#loader").show();
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'projectMilestone/GetAllMilestoneWithTasksById/?projectId=' + projectId,
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (response) {
                self.AfterSaveFlag(false);  // Reset Auto Save Flag
                ko.mapping.fromJS(response, {}, self.projectMilestones);
                self.projectOldMilestones = response;
                //self.AfterSaveFlag(true);
                var maxVal = 0;
                $.each(self.projectMilestones(), function (index, val) {
                    if (val.mil_Id() > maxVal) {
                        maxVal = val.mil_Id();
                    }
                });
                self.mil_project_index(maxVal);
                if (self.canAddMilestone() == true) {
                    if (self.projectId() != undefined && self.projectId() > 0) {
                        var indexValue = !isNaN(self.mil_project_index()) ? self.mil_project_index() : 0;
                        self.mil_project_index(parseInt(indexValue) + 1);
                        self.projectMilestones.push(new MilestonePrototype(self.projectId, self.mil_project_index));
                        MoveToLastPage('grid');
                    }
                    else {
                        //alertify.error("Create a project to proceed.").dismissOthers();
                    }
                }
                $("#loader").hide();
            },
            error: function (textStatus, errorThrown) {
                //alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
    }

    function checkValidation() {
        for (var i = 0; i < self.projectMilestones().length; i++) {
            var milestone = self.projectMilestones()[i];
            if (milestone.mil_Name() == undefined || milestone.mil_StartDate() == undefined || milestone.mil_EndDate() == undefined) {
                var gridR = $("#grid").data("kendoGrid");
                var dataSource = gridR.dataSource;
                var items = dataSource.data().length;
                var pageSize = dataSource.pageSize();
                var pageNum = parseInt((i + 1) / pageSize) + 1;
                dataSource.page(pageNum);
                return true;
            }
        }
        return false;
    }

    // To get Percentage DropDown Data that is shown in mil_TotalWorkPercentage------------
    self.getDropDownData = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=MIL_Percentage',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.mil_workPercentageDropDown);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
    }
    self.getDropDownData();

    //Get Project Task Assigned To
    self.load_AssignedTo = function () {

        $.ajax({
            type: "GET",
            dataType: "json",
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=AssignedTo',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectTaskAssignedTo);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
    }
    //self.load_AssignedTo();

    //Get Status
    self.load_Status = function () {
        $.ajax({
            type: "GET",
            dataType: "json",
            url: APIUrl + 'General/GetStatusList',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.taskStatus);
            }
        });
    }
    self.load_Status();

    self.SaveTentativeVariation = function () {
        if (parseFloat(projectVM.projectInfo.pro_EstimatedCostNegotiated()) > 0)
            self.TentativeVariationVM().NewCB_TenderAmount(parseFloat(projectVM.projectInfo.pro_EstimatedCostNegotiated()));
        else
            self.TentativeVariationVM().NewCB_TenderAmount(parseFloat(projectVM.projectInfo.pro_EstimatedCost()));
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: APIUrl + 'projectMilestone/SaveTentativeVaritionMilestone/',
            data: ko.toJSON(self.TentativeVariationVM()),
            beforeSend: function () {
                $('#loader').show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (data) {
                if (data) {
                    $("#TentativeVariation").submit();
                    alertify.success("Data Saved Successfully.").dismissOthers();
                    self.load_ProjectMilestoneData(self.projectId());
                }
                $("#loader").hide();
                $('#TentativeVariationPopUp').modal('hide');
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                $("#loader").hide();
            }
        });
    }

    self.SaveAsDraft = function () {
        self.canAddMilestone(false);
        $("#loader").show();
        //milestoneVM.projectMilestones().Is_Draft(true);
        self.Is_DraftFlag(true);
        self.SaveMileStoneData();
    }

    self.sendData = function () {
        self.canAddMilestone(false);
        $("#loader").show();
        //milestoneVM.projectMilestones().Is_Draft(false);
        self.Is_DraftFlag(false);
        if ($(".ApproverListApprove").validationEngine("validate", { validateNonVisibleFields: false })) {
            self.SaveMileStoneData();
            $('#SelectMileStoneApproverPopUp').modal('hide');
            window.location.href = "/Project/Project/ManageProjects";
        }
        else {
            $(".ApproverListApprove").validationEngine({});
            $("#loader").hide();
        }
    }

    self.SubmitByAdmin = function () {
        self.canAddMilestone(false);
        $("#loader").show();
        self.Is_DraftFlag(false);
        self.SaveMileStoneData();
        EnabledControlsProjectCommon();
    }


    self.saveMileStoneRemark = function () {
        $("#loader").show();
        SaveMileStoneRemark();
        window.location.href = "/Project/Project/ManageProjects";
    }


    self.fileSelectGrid = function (elemet, event) {
        var files = event.target.files;// FileList object
        // Loop through the FileList and render image files as thumbnails.
        for (var i = 0, f; f = files[i]; i++) {

            var reader = new FileReader();

            reader.onload = (function (theFile) {
                var file_name = decodeURIComponent(theFile.name);
                var extension = file_name.replace(/^.*\./, '');

                // Iff there is no dot anywhere in filename, we would have extension == filename,
                // so we account for this possibility now
                if (extension == file_name) {
                    extension = '';
                } else {
                    // if there is an extension, we convert to lower case
                    // (N.B. this conversion will not effect the value of the extension
                    // on the file upload.)
                    extension = extension.toLowerCase();
                }

                switch (extension) {
                    case 'pdf':
                        break;

                    default:
                        // Cancel the form submission
                        // event.preventDefault();
                        $("#UploadTaskImage_" + elemet.tas_index() + "_" + elemet.tas_mil_id()).val('');
                        alertify.error("only pdf");
                        return false;
                }

                elemet.tas_Image(decodeURIComponent(theFile.name));
                return function (e) {
                };
            })(f);

        }
    };

    //method called when SAVED button is clicked
    self.SaveMileStoneData = function () {
        if (self.canAddMilestone() == true) {
            var deleteTask = [];
            $.each(self.projectMilestones()[self.projectMilestones().length - 1].ProjectTasks(), function (index, val) {
                if (val.tas_Name() == "" || val.tas_PlannedEndDate() == undefined || val.tas_PlannedStartDate() == undefined || val.tas_AssignedTo() == undefined || val.tas_Status() == undefined) {
                    deleteTask.push(val);
                }
            });
            $.each(deleteTask, function (index, val) {
                self.projectMilestones()[self.projectMilestones().length - 1].ProjectTasks.remove(val);
            });
        }
        if ($("#milestoneForm").validationEngine('validate', { validateNonVisibleFields: true })) {
            $("#loader").show();
            var reCheck = checkValidation();
            if (reCheck) {
                $('#ErrorMsg').validationEngine('showPrompt', 'Please fill all fields.', "updatePromptsPosition");
                $("#loader").hide();
                return;
            }
            //if (self.grandTotalPercentage() <= 100) {

            projectMilestones = self.projectMilestones().concat(self.deletedMilestones());

            $.each(self.projectMilestones(), function (index, val) {
                //val.ApprovedBy(self.pimsUserId());
                val.Is_Draft(self.Is_DraftFlag());
                val.TabMenuId(ProjectMilestone);

                // new code on 23 jan 2019
                if (val.Is_Draft() == false) {
                    if (self.ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                        val.ApprovedBy(self.pimsUserId());

                    }
                    else {
                        val.ApprovedFlag(true);
                        val.ApprovedBy(self.ApprovedBy());
                    }
                }
                else {
                    val.ApprovedBy(null);
                    val.ApprovedFlag(null);
                }
                // new code on 23 jan 2019

            });

            var allMilestones = ko.mapping.toJS(projectMilestones);

            var oldWorkPercentage = 0;

            for (var i = 0; i < allMilestones.length; i++) {

                if (i == 0) {
                    oldWorkPercentage = parseInt(allMilestones[i].mil_ActualWorkPercentage);
                    allMilestones[i].mil_TotalWorkPercentage = allMilestones[i].mil_ActualWorkPercentage;
                    allMilestones[i].mil_IsEdited = true;
                }
                else {
                    allMilestones[i].mil_TotalWorkPercentage = (parseInt(allMilestones[i].mil_ActualWorkPercentage) - oldWorkPercentage).toString();
                    oldWorkPercentage = parseInt(allMilestones[i].mil_ActualWorkPercentage);
                    allMilestones[i].mil_IsEdited = true;
                }

                if ((allMilestones[i].mil_IsActive === 2 || allMilestones[i].mil_IsEdited || allMilestones[i].mil_Id === undefined) === false) {
                    allMilestones.splice(i--, 1);
                } else {
                    //correct date
                    allMilestones[i].mil_StartDate = CorrectDate(allMilestones[i].mil_StartDate);
                    allMilestones[i].mil_EndDate = CorrectDate(allMilestones[i].mil_EndDate);
                }
                if (allMilestones[i].ProjectTasks.length > 0) {
                    for (var j = 0; j < allMilestones[i].ProjectTasks.length; j++) {
                        allMilestones[i].ProjectTasks[j].tas_PlannedStartDate = CorrectDate(allMilestones[i].ProjectTasks[j].tas_PlannedStartDate);
                        allMilestones[i].ProjectTasks[j].tas_PlannedEndDate = CorrectDate(allMilestones[i].ProjectTasks[j].tas_PlannedEndDate);
                    }
                }
            }
            $("#milestoneForm").submit();
            if (allMilestones.length > 0) {
                $.ajax({
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    url: APIUrl + 'projectMilestone/SaveProjectMilestoneWithTasks/',
                    data: JSON.stringify(allMilestones),
                    beforeSend: function () {
                        $('#loader').show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (data) {
                        if (data) {


                            if (milestoneVM.projectId() != undefined && milestoneVM.projectId() != 0 && milestoneVM.projectId() != "" && milestoneVM.projectId() != null) {
                                // projectVM.GetDataForButton(milestoneVM.projectId());
                                self.load_ProjectMilestoneData(milestoneVM.projectId());
                            }

                            alertify.success("MileStone Saved Successfully.").dismissOthers();
                            // self.load_ProjectMilestoneData(self.projectId());

                            projectClosureKOVM.load_ProjectMilestoneData(self.projectId()); // Update Milestone Data in Project Closure Tab


                            $("#loader").hide();
                            //self.AfterSaveFlag(true);

                            //$("#btnSendForApprovalMileStone").removeAttr("disabled", "disabled");
                            //$("#btnSaveAsDraftMileStone").attr("disabled", "disabled");
                            //$("#btnSendForApprovalMileStone").show();
                            //$("#btnSaveAsDraftMileStone").hide();

                        }
                        else {
                            self.load_ProjectMilestoneData(milestoneVM.projectId());
                            alertify.success("MileStone Saved Successfully.").dismissOthers(); /*Already upto date.*/
                        }

                        $.each(milestoneVM.projectMilestones(), function (index, val) {
                            val.mil_IsDone(false);
                            $.each(val.ProjectTasks(), function (index_t, val_t) {
                                val_t.IsVisible(false);
                            });
                        })

                        $("#loader").hide();
                    },
                    error: function (textStatus, errorThrown) {
                        alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                        $("#loader").hide();
                    }
                });
                self.deletedMilestones.removeAll();
            }
            else {
                if (milestoneVM.projectId()) {
                    alertify.success('Everything is already up to date.').dismissOthers();
                    $("#loader").hide();
                }
                else {
                    //alertify.error("Create a project to proceed.").dismissOthers();
                    $("#loader").hide();
                }
                $("#loader").hide();
            }
            //}
            //else {
            //    alertify.error("Sum of Total work percentage is more than 100. Cannot save data.").dismissOthers();
            //    $("#loader").hide();
            //}
        } else {
            $("#loader").hide();
            $("#milestoneForm").validationEngine();
            $("#loader").hide();
        }

    }

    function SaveMileStoneRemark() {
        if (self.projectId() != 0 && self.projectId() != undefined && self.projectId() != null) {
            if ($("#milestoneForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                //self.projectMilestones().mil_pro_ProjectId(self.projectId());
                //milestoneVM.projectMilestones().ApprovedBy(self.pimsUserId());
                //milestoneVM.projectMilestones().TabMenuId(NITRates);

                var ApprovedBy = self.pimsUserId();
                var pro_ProjectId = self.projectId();
                var TabMenuId = ProjectMilestone;
                var Remark = milestoneVM.Remark();
                //var ApprovedFlag = milestoneVM.projectMilestones().ApprovedFlag;
                var ApprovedFlag = milestoneVM.ApprovedFlag();

                //var dataVal = milestoneVM.NITRateData;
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
                            $('#ApprovedPopUpMileStone').modal('toggle');
                        }

                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Failure in saving");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#milestoneForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Problem in Data Loading.");
            $("#loader").hide();
        }
    }

    //method called when cancel(cross icon) is pressed
    self.cancelMilestone = function (milestone) {
        if (milestone.mil_Id() != undefined) {
            alertify.confirm('Information!', 'Are you sure, you want to undo this milestone?', function () {
                var index = self.projectMilestones.indexOf(milestone);
                var oldMilestone = self.projectOldMilestones[index];
                self.projectMilestones.replace(milestone, ko.mapping.fromJS(oldMilestone));
            }, function () {
                // no
            });
        }
    }

    self.TaskCollapsed = function (data) {
        var result = false;
        var coll = data.IsTaskCollapsable();
        if (coll == false) { result = true; }

        data.IsTaskCollapsable(result);
    }

    self.ApproveMileStone = function () {
        $("#ApprovedPopUpMileStone").modal('show');
        //milestoneVM.projectMilestones().ApprovedFlag(true);
        milestoneVM.ApprovedFlag(true);
        //milestoneVM.projectMilestones().Remark('');
        milestoneVM.Remark('');
    }

    self.RejectedMileStone = function () {
        $("#ApprovedPopUpMileStone").modal('show');
        //milestoneVM.projectMilestones().ApprovedFlag(false);
        milestoneVM.ApprovedFlag(false);
        //milestoneVM.projectMilestones().Remark('');
        milestoneVM.Remark('');
    }
}

function MilestoneHeaderVM() {
    var self = this;

    self.addNewMilestone = function () {
        milestoneVM.canAddMilestone(true);
        milestoneVM.Is_DraftFlag(true);
        milestoneVM.SaveMileStoneData();
        if (milestoneVM.projectId() != undefined && milestoneVM.projectId() > 0) {
            var indexValue = !isNaN(milestoneVM.mil_project_index()) ? milestoneVM.mil_project_index() : 0;
            milestoneVM.mil_project_index(parseInt(indexValue) + 1);
            milestoneVM.projectMilestones.push(new MilestonePrototype(milestoneVM.projectId, milestoneVM.mil_project_index));
            MoveToLastPage('grid');
        }
        else {
            //alertify.error("Create a project to proceed.").dismissOthers();
        }
    }
}

