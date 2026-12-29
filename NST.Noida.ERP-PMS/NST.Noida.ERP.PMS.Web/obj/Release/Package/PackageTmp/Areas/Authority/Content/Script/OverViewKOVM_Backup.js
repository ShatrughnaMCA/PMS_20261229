var ProjectInfoPrototype = function () {
    var self = this;
    self.pro_ProjectId = ko.observable();
    self.pro_Name = ko.observable();
    self.pro_Desc = ko.observable();
    self.pro_Job = ko.observable();
    self.pro_Duration = ko.observable();
    self.pro_StartDate = ko.observable();
    self.pro_EndDate = ko.observable();
    self.pro_ApprovalDate = ko.observable();
    self.pro_TenderDate = ko.observable();
    self.pro_EstimatedCost = ko.observable();
    self.pro_ContractorCode = ko.observable();
    self.pro_SytemCreatedDate = ko.observable();
    self.pro_LastModifiedDate = ko.observable();
    self.pro_AddedBy = ko.observable();
    self.pro_UpdatedBy = ko.observable();
    self.pro_IsActive = ko.observable();
    self.pro_Stackholder = ko.observable();
    self.pro_Department = ko.observable();
    self.pro_Remarks = ko.observable();
    self.pro_VariationAmount = ko.observable();
    self.pro_CBAmount = ko.observable();
    self.pro_ClosureDate = ko.observable();
    self.pro_ClosureAmount = ko.observable();
    self.pro_Closure_ApprovedBy = ko.observable();
    self.pro_Closure_ApproveDate = ko.observable();
    self.pro_Closure_ApprovedFlag = ko.observable();
    self.pro_Closure_ApproverRemark = ko.observable();
    self.pro_status = ko.observable();
    self.pro_Type = ko.observable();
    self.pro_Category = ko.observable();
    self.pro_SubCategory = ko.observable();
    self.EngineeringDepartment = ko.observable();
    self.pro_VillageName = ko.observable();
    self.pro_FinancialYear = ko.observable();
    self.ProjectEr = ko.observable();
    self.ProjectAsstEr = ko.observable();
    self.ProjectJuniorEr = ko.observable();
    self.ProjectCME = ko.observable();
    self.ProjectDriven = ko.observable();
    self.pro_DetailedProjectReportPath = ko.observable();
    self.Is_Draft = ko.observable();
    self.pro_ParentProjectId = ko.observable();
    self.pro_Village_Sector_Id = ko.observable();
    self.pro_Is_Village = ko.observable("1");
    self.pro_Extended_Date_Completion = ko.observable();
    self.pro_Variation_Approved_By = ko.observable();
    self.pro_Variation_Approval_Date = ko.observable();
    self.pro_Variation_Remark = ko.observable();
    self.pro_Variation_Initiation_Date = ko.observable();
    self.pro_Variation_Approved_Flag = ko.observable();
    self.pro_Nit_Rate = ko.observable();
    self.pro_Sanction_Estimation_Date = ko.observable();
    self.pro_Tender_Below_Nit_Amount = ko.observable();
    self.pro_Tender_Below_Justification_Amount = ko.observable();
    self.pro_Revised_Contractor_Bond_Amount = ko.observable();
    self.pro_Nit_Amount = ko.observable();
    self.pro_Nit_Approval_Date = ko.observable();
    self.pro_Justification_Amount = ko.observable();
    self.pro_Tentative = ko.observable();
    self.pro_SpecialProject = ko.observable();
    self.Is_SubmitCount = ko.observable();
    self.Address = ko.observable();
    self.CircleCodeUID = ko.observable();
    self.ProjectErName = ko.observable();
    self.ProjectAsstErName = ko.observable();
    self.ProjectJuniorErName = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.BOQAmount = ko.observable();
    self.CessRate = ko.observable();
    self.pro_JustificationRate = ko.observable();
    self.WorkCodeId = ko.observable();
    self.NITApproveCommitteeFirstMember = ko.observable();
    self.NITApproveCommitteeSecondMember = ko.observable();
    self.NITApproveCommitteeThirdMember = ko.observable();
    self.NITApproveCommitteeFourthMember = ko.observable();
    self.NITApproveCommitteeFifthMember = ko.observable();
    self.pro_Closure_ActualCompletionDate = ko.observable();
    self.pro_Closure_PanaltyTimeExtention = ko.observable();
    self.pro_Closure_DefaultMemo = ko.observable();
    self.pro_Closure_AnyOtherRecovery = ko.observable();
    self.pro_Closure_JuniorManager = ko.observable();
    self.pro_Closure_Manager = ko.observable();
    self.pro_Closure_SeniorManager = ko.observable();
    self.pro_Closure_SecurityWithHeldAmount = ko.observable();
    self.pro_VendorName = ko.observable();
    self.pro_EstimatedCostNegotiated = ko.observable();

    self.Bond_ClosureDate = ko.observable();
    self.pro_Hurdle_Extension_Date = ko.observable();
    self.pro_Hurdle_Approved_By = ko.observable();
    self.pro_Hurdle_Approval_Date = ko.observable();
    self.Pro_Hurdle_Reason = ko.observable();
    self.pro_Hurdle_Remark = ko.observable();
    self.pro_Hurdle_Initiation_Date = ko.observable();
    self.pro_Hurdle_Approved_Flag = ko.observable();
    self.pro_Hurdle_Extention_Date = ko.observable();
    self.pro_Work_Awarded_Through = ko.observable();
}

var OverviewStatusPrototype = function () {
    var self = this;
    self.Status_Id = ko.observable();
    self.pro_ProjectId = ko.observable($("#hdnProjectId").val());
    self.CurrentStatusId = ko.observable();
    self.ProDescription = ko.observable();
    self.mil_Id = ko.observable();
    self.tas_Id = ko.observable();
    self.tas_Name = ko.observable();
    self.InspectedDate = ko.observable();
    self.InspectedBy = ko.observable();
    self.CompletionPercentage = ko.observable();
    self.CreatedDate = ko.observable();
    self.LastModDate = ko.observable();
    self.tas_ActualStartDate = ko.observable();
    self.tas_ActualEndDate = ko.observable();
    self.tas_PlannedStartDate = ko.observable();
    self.tas_PlannedEndDate = ko.observable();
    self.pro_Name = ko.observable();
    self.ContractBondNo = ko.observable();
    self.pro_Name = ko.observable();

    self.TaskDropDownOver = ko.observableArray();
    self.projectOverViewImageVM = ko.observableArray([]);
}

var ProjectOverviewPrototype = function () {
    var self = this;
    self.pro_ProjectId = ko.observable();
    self.pro_Name = ko.observable();
    self.pro_StartDate = ko.observable();
    self.pro_EndDate = ko.observable();
    self.pro_Category = ko.observable();
    self.pro_Type = ko.observable();
    self.pro_Village_Sector_Id = ko.observable();
    self.pro_Is_Village = ko.observable();
    self.pro_EstimatedCost = ko.observable();
    self.TranPro_con_ContractorId = ko.observable();
    self.TranPro_CBNumber = ko.observable();
    self.TranPro_ContractorBondAmount = ko.observable();
    self.con_Name = ko.observable();
    self.pro_CategoryName = ko.observable();
    self.pro_TypeName = ko.observable();
    self.pro_Village_SectorName = ko.observable();

    self.ProDescription = ko.observable();
    self.config_MasterDataValue = ko.observable();
    self.mil_Name = ko.observable();
    self.CreatedDate = ko.observable();
    self.InspectedDate = ko.observable();
    self.imageName = ko.observable();

    self.DepartmentId = ko.observable();
    self.DepartmentName = ko.observable();
    self.WorkCircle = ko.observable();
    self.WorkCircleId = ko.observable();
}

var TaskPrototype = function () {
    var self = this;
    self.tas_Id = ko.observable();
    self.tas_pro_ProjectId = ko.observable();
    self.tas_Name = ko.observable();
    self.tas_AssignedTo = ko.observable();
    self.tas_PlannedStartDate = ko.observable();
    self.tas_PlannedEndDate = ko.observable();
    self.tas_ActualStartDate = ko.observable();
    self.tas_ActualEndDate = ko.observable();
    self.tas_SytemCreatedDate = ko.observable();
    self.tas_LastModifiedDate = ko.observable();
    self.tas_AddedBy = ko.observable();
    self.tas_UpdatedBy = ko.observable();
    self.tas_IsActive = ko.observable();
    self.tas_Status = ko.observable();
    self.tas_mil_id = ko.observable();
    self.tas_Image = ko.observable();
    self.IsVisible = ko.observable();
    self.Status_Id = ko.observable();
    self.data_Type = ko.observable();
    self.tas_index = ko.observable();
    self.tas_mil_name = ko.observable();
    self.tas_status_name = ko.observable();
    self.tas_assignedTo_name = ko.observable();

    self.pro_Name = ko.observable();
    self.ContractBondNo = ko.observable();
}

var ProjectOverViewVVM = function () {
    var self = this;
    self.ProjectInfoVM = ko.observable(new ProjectInfoPrototype());
    self.OverviewStatusVM = ko.observable(new OverviewStatusPrototype());
    self.TaskVM = ko.observable(new TaskPrototype());

    self.ProjectOverviewVM = ko.observable(new ProjectOverviewPrototype());

    self.StatusDropDownList = ko.observableArray([]);
    self.MilestoneDropDownList = ko.observableArray([]);
    self.TaskDropDownList = ko.observableArray([]);
    self.InspectionTeamDropDownList = ko.observableArray([]);
    self.WorkPercentageDropDownList = ko.observableArray([]);


    self.ImageFormData = ko.observableArray();
    self.OverviewStatusKendoGridData = ko.observableArray();
    self.ExOverviewStatusKendoGridData = ko.observableArray();

    self.TotalOverviewList = ko.observableArray([]);

    //self.projectOverViewImageVM = ko.observableArray([]);

    // new code
    //self.contractorDetails = ko.observable(new Contractor());


    self.ReadOnlyCompletionPercentage = ko.observable(true);
    self.CompletionPercentageDropDownValues = ko.observableArray([]);

    // new
    self.tabid = ko.observable();
    self.villageSectorValues = ko.observableArray([]);
    self.pro_VillSector = ko.observable();
    self.textForRadio = ko.observable();

    self.ActivePage = ko.observable();
    self.LoadProjectDetail = function (id) {
        self.ActivePage("Overview");
        self.BindWorkPercentageDropDownList();
        self.BindInspectionTeamDropDownList();
        self.BindStatusDropDownList();
    }

    self.InitializeOverviewStatusPage = function () {
        self.ActivePage("OverviewStatus");
        self.BindWorkPercentageDropDownList();
        self.BindInspectionTeamDropDownList();
        self.BindStatusDropDownList();
        self.BindMilestoneDropDownList(2);
    }

    self.BindStatusDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?FilterType=OverView_Status',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.StatusDropDownList);
            }
        });
    }

    self.OverviewStatusVM().CurrentStatusId.subscribe(function (item) {

        if (item == 2085) {
            _vvm.OverviewStatusVM().CompletionPercentage(100);
            _vvm.ReadOnlyCompletionPercentage(false);
        }
        else {

            _vvm.OverviewStatusVM().CompletionPercentage(0);
            _vvm.ReadOnlyCompletionPercentage(true);
        }
    })

    self.BindInspectionTeamDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetApproverListAsDataSource?RefId=107',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.InspectionTeamDropDownList);
            }
        });
    }

    self.BindWorkPercentageDropDownList = function () {
        //GetMasterDataConfigValueByTypeAsDataSource
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?FilterType=MIL_Completion_Percentage',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.WorkPercentageDropDownList);
                ko.mapping.fromJS(response.Data, {}, self.CompletionPercentageDropDownValues);
            }
        });
    }

    //Get Project Milestone
    self.BindMilestoneDropDownList = function (_ProjectId) {
        $("#ParentIDOverview").val(_ProjectId);
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: '/Authority/Project/GetProjectMilestoneListAsDataSource?mil_pro_ProjectId=' + _ProjectId,
            success: function (response) {
                if (response != null && response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, self.MilestoneDropDownList);
                } else {
                    self.TaskDropDownList.removeAll();
                    alertify.error("please add project milestone for this project").dismissOthers();
                }
                $("#loader").hide();
            }
        });
    }

    self.OverviewStatusVM().mil_Id.subscribe(function (item) {
        if (item != undefined && item != "" && parseInt(item) > 0) {
            self.BindMilestoneTaskDropDownList(item, $('#hdnProjectId').val())
        }
        //self.load_ProjectTask(item, 0);
    });

    self.BindMilestoneTaskDropDownList = function (milestoneId, projectId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: { tas_pro_ProjectId: projectId, tas_mil_id: milestoneId },
            url: '/Authority/Project/GetProjectTasksForOverviewByMileStoneId/?tas_mil_id=' + milestoneId,
            success: function (response) {
                if (response.Data.length > 0) {
                    ko.mapping.fromJS(response.Data, {}, self.TaskDropDownList);
                }
                else {
                    //alertify.error("No Task Exists for this milestone.").dismissOthers();
                    self.TaskDropDownList.removeAll();
                }
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
    }

    self.TaskDropDownListChangeEvent = function (e) {
        alert("task change");
        _vvm.BindProjectOverviewStatus(_ProjectId);
    }

    self.CancelMilestoneTask = function () {
        self.TaskVM(new TaskPrototype());
    }

    self.SaveMilestoneTask = function () {
        var data = self.TaskVM();
        $.ajax({
            dataType: 'json',
            type: 'POST',
            contentType: 'application/json',
            data: ko.toJSON(data),
            url: "/Authority/Project/SaveProjectMilestonesTasks",
            success: function (response) {
                if (response.tas_Id > 0) {
                    alertify.success("Data saved successfully.").dismissOthers();
                    $("#loader").hide();
                }
            },
            error: function (objAjaxRequest, strError) {
                var respText = objAjaxRequest.responseText;
                $("#loader").hide();
            }
        });
    }

    self.OverviewFileSelect = function (elemet, event) {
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
                    case 'jpeg':
                    case 'jpg':
                    case 'png':
                        break;

                    default:
                        // Cancel the form submission
                        // event.preventDefault();
                        $("#UploadOverviewImage").val('');
                        alertify.error("only jpg, jpeg & png");
                        return false;
                }

                //elemet.tas_Image(decodeURIComponent(theFile.name))
                if (self.ImageFormData().length > 0)
                    self.ImageFormData.removeAll();
                self.ImageFormData.push(theFile);
                return function (e) {
                };
            })(f);

        }
    };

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
                    case 'jpeg':
                    case 'jpg':
                    case 'png':
                        break;

                    default:
                        // Cancel the form submission
                        // event.preventDefault();
                        $("#UploadOverviewImage_" + elemet.Status_Id()).val('');
                        alertify.error("only jpg, jpeg & png.");
                        return false;
                }

                elemet.imageName(decodeURIComponent(theFile.name));
                return function (e) {
                };
            })(f);

        }
    };

    self.EditOverviewKendoGridRow = function (row) {
        row.IsVisible(true);
    }

    self.CancelOverviewKendoGridRowEdit = function (overview) {
        alertify.confirm('Information!', 'Are you want to undo this status?', function () {
            var index = self.OverviewStatusKendoGridData.indexOf(overview);
            var oldOverview = self.ExOverviewStatusKendoGridData()[index];
            var unmapped = ko.mapping.toJS(oldOverview);// unmapped object form old array
            var objOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
            self.OverviewStatusKendoGridData.replace(overview, objOld);
        }, function () {
            // no
        });
    }

    self.GetProjectDetailsOverview = function (ProjectId) {
        $("#loader").show();
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            //url: APIUrl + 'ProjectOverview/GetProjectDetailsOverview?projectId=' + ProjectId,
            url: '/Authority/Project/GetProjectOverViewDetail?pro_ProjectId=' + ProjectId,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectOverviewVM);
                //self.SectorVillageGet(response);
            },
            error: function (textStatus, errorThrown) {
                $("#loader").hide();
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });

        $("#loader").hide();
    }

    self.BindProjectOverviewStatus = function (ProjectId) {
        var _mil_Id = $('#mil_Id').val();
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            //url: APIUrl + 'ProjectOverview/GetAllProjectOverviewStatusData?projectId=' + ProjectId,
            url: '/Authority/Project/GetProjectOverviewStatusAsDataSource?pro_ProjectId=' + ProjectId + '&mil_Id=' + $('#mil_Id').val() + '&tas_Id=' + $('#tas_Id').val(),
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.OverviewStatusKendoGridData);
                ko.mapping.fromJS(response.Data, {}, self.ExOverviewStatusKendoGridData);
            },
            error: function (textStatus, errorThrown) {
                $("#loader").hide();
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
    }

    self.BindProjectTaskStatusById = function (_statusId) {
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: '/Authority/Project/GetOverviewStatusDetailById?Status_Id=' + _statusId,
            success: function (response) {
                //if (isInspDateNull) {
                //    _proMil.mil_InspectedDate(new Date(parseInt(_proMil.mil_InspectedDate().replace('/Date(', ''))));
                //}
                ko.mapping.fromJS(response, {}, self.OverviewStatusVM);
            },
            error: function (textStatus, errorThrown) {
                $("#loader").hide();
                alertify.error("Network Error!. Try again later.....").dismissOthers();
            }
        });
    }

    self.ReadOverviewStatusKendoGridData = function () {
        //_vvm.BindProjectOverviewStatus(_ProjectId);
    }

    self.SaveTaskOverviewStatus = function () {
        var FormValidation = $("#TaskOverviewForm").validationEngine('validate', { validateNonVisibleFields: true });
        ////CompletionPercentage
        //if (_vvm.OverviewStatusVM().CurrentStatusId() != 2085) {
        //    if (_vvm.OverviewStatusVM().CompletionPercentage() == 100) {
        //        alertify.success("Completion 100% not allowed if current status not completed.").dismissOthers();
        //        FormValidation = false;
        //        self.GetProjectDetailsOverview(ProjectId);
        //        return false;
        //        $("#loader").hide();
        //    }
        //}
        //if (_vvm.OverviewStatusVM().CompletionPercentage() <= 0) {
        //    alertify.success("Select Completion percentage.").dismissOthers();
        //    FormValidation = false;
        //    return false; $("#loader").hide();
        //}

        //if (self.OverviewStatusVM().mil_Id() == undefined || self.OverviewStatusVM().mil_Id() == "0"
        //    || self.OverviewStatusVM().InspectedBy == undefined || self.OverviewStatusVM().mil_Id() == "0"
        //    || self.OverviewStatusVM().CurrentStatusId == undefined || self.OverviewStatusVM().CurrentStatusId() == "0"
        //    || self.OverviewStatusVM().CompletionPercentage == undefined || self.OverviewStatusVM().CompletionPercentage() == "0"
        //) {
        //    alertify.error("Select values from list.");
        //    return false;
        //    $("#loader").hide();
        //}

        if (FormValidation) {
            if (_vvm.OverviewStatusVM().CurrentStatusId() != '' && _vvm.OverviewStatusVM().CurrentStatusId() != null) {
                //_vvm.OverviewStatusVM().projectOverViewImageVM.removeAll();
                //var fileprojectreport = self.ImageFormData();
                //if (fileprojectreport.length > 0) {

                //    $.each(fileprojectreport, function (index, data) {
                //        _vvm.OverviewStatusVM().projectOverViewImageVM.push({ 'proimage_status_id': 0, 'proimage_name': data.name, 'proimage_type': 'OV', 'proimage_projectid': 0, 'proimage_isactive': 0 });
                //    });
                //}
                ////self.OverviewStatusVM().InspectedDate = CorrectDate(self.OverviewStatusVM().InspectedDate());
                //var xdate = CorrectDate(self.OverviewStatusVM().InspectedDate());
                //self.OverviewStatusVM().InspectedDate(xdate);

                var data = self.OverviewStatusVM();
                $.ajax({
                    dataType: 'json',
                    type: 'POST',
                    contentType: 'application/json',
                    data: ko.toJSON(data),
                    url: "/Authority/Project/SaveProjectOverviewStatus",
                    success: function (response) {
                        if (response.Status_Id > 0) {
                            //$("#frmStatusUpdates").submit();
                            alertify.success("Data saved successfully.").dismissOthers();
                            //ClearData();
                            //self.ImageFormData.removeAll();
                            $("#loader").hide();
                            //window.location.href = '/Project/Project/ProjectOverView';
                            //_vvm.GetProjectDetailsOverview(ProjectId);
                        }
                    },
                    error: function (objAjaxRequest, strError) {
                        var respText = objAjaxRequest.responseText;
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#loader").hide();
            }
        }
        else {
            $("#TaskOverviewForm").validationEngine({});
            $("#loader").hide();
        }
    }

    self.SaveProjectOverviewKendoGridData = function () {
        var valid = $("#TaskOverviewForm").validationEngine("validate", { validateNonVisibleFields: false });

        if (valid == true) {
            $("#loader").show();

            $.each(self.OverviewStatusKendoGridData(), function (index, val) {
                if (val.IsVisible()) {
                    val.InspectedDate = CorrectDate(val.InspectedDate());
                    self.TotalOverviewList.push(val);
                }
            });

            var data = ko.toJS(self.TotalOverviewList());
            if (self.TotalOverviewList().length > 0) {

                $.ajax({
                    type: "POST",
                    dataType: "json",
                    contentType: 'application/json; charset=UTF-8',
                    url: APIUrl + 'ProjectOverview/EditOverviewStatus',
                    data: ko.toJSON(data),
                    success: function (result) {
                        if (result != null) {
                            $("#overViewGrid").submit();
                            ko.mapping.fromJS(result, {}, self.OverviewStatusKendoGridData);
                            _vvm.GetProjectDetailsOverview(ProjectId);
                            alertify.success("OverView data saved successfully.").dismissOthers();
                        }
                        $("#loader").hide();
                    },
                    error: function (textStatus, errorThrown) {
                        $("#loader").hide();
                        alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    }
                });

            } else {
                $("#loader").hide();
                alertify.success('Everything is already up to date.').dismissOthers();
            }

        } else {
            $("#overViewGrid").validationEngine();
        }

    }

    self.load_ProjectTask = function (milestoneId, PUId) {
        if (milestoneId != "") {
            $.ajax({
                type: "GET",
                dataType: "Json",
                //url: APIUrl + 'ProjectTasks/GetProjectTasksForOverviewByMileStoneId/?milestoneId=' + milestoneId,
                url: '/Authority/Project/GetProjectTasksForOverviewByMileStoneId/?tas_mil_id=' + milestoneId,
                success: function (response) {
                    if (response.Data.length > 0) {
                        ko.mapping.fromJS(response.Data, {}, self.TaskDropDown);
                        //ko.mapping.fromJS(PUId, {}, self.OverviewStatusVM().tas_Id);
                    }
                    else {
                        //alertify.error("No Task Exists for this milestone.").dismissOthers();
                        self.TaskDropDown.removeAll();
                    }
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                }
            });
        }
        else {
            self.OverviewStatusVM().tas_Id("");
        }
    }

    self.btnCancel = function () {
        history.back(-1);
    }

    function ClearData() {
        self.OverviewStatusVM().mil_Id('0');
        self.OverviewStatusVM().tas_Id('0');
        self.OverviewStatusVM().CurrentStatusId(null);
        self.OverviewStatusVM().InspectedBy(null);
        self.OverviewStatusVM().CompletionPercentage(null);

        self.OverviewStatusVM().ProDescription('');
        self.OverviewStatusVM().InspectedDate(null);
    }
    
}