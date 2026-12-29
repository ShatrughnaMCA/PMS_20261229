var ProjectInformationPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ProjectId = ko.observable();
    self.ProjectTypeId = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.ProjectName = ko.observable();
    self.JobNo = ko.observable();
    self.ContractBondNo = ko.observable();
    self.WorkCodeId = ko.observable();
    self.Description = ko.observable();
    self.Duration = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.SrEngineer = ko.observable();
    self.JrEngineer = ko.observable();
    self.AsstEngineer = ko.observable();
    self.TenderDate = ko.observable();
    self.TenderSanctionDate = ko.observable();
    self.TenderAmount = ko.observable();
    //self.EstimatedCost = ko.observable();
    self.EstimatedCost = ko.pureComputed({
        read: function () {
            var val = (self.TenderAmount() == undefined || self.TenderAmount() == "") ? 0 : parseFloat(self.TenderAmount());
            if (isNaN(val))
                val = 0;
            return val.toFixed(2);
        },
        write: function (value) {
        },
        owner: this
    });
    self.BondAmount = ko.observable();
    self.GSTAmount = ko.observable();
    //self.TotalBondAmount = ko.observable();
    self.TotalBondAmount = ko.pureComputed({
        read: function () {
            var boq = (self.BondAmount() == undefined || self.BondAmount() == "") ? 0 : self.BondAmount();
            var cr = (self.GSTAmount() == undefined || self.GSTAmount() == "") ? 0 : self.GSTAmount();
            var val = (parseFloat(boq) + parseFloat(cr));
            if (isNaN(val))
                val = 0;
            return val.toFixed(2);
        },
        write: function (value) {
        },
        owner: this
    });
    //self.RevisedBondAmount = ko.observable();
    self.RevisedBondAmount = ko.pureComputed({
        read: function () {
            var val = (self.TotalBondAmount() == undefined || self.TotalBondAmount() == "") ? 0 : parseFloat(self.TotalBondAmount());
            if (isNaN(val))
                val = 0;
            return val.toFixed(2);
        },
        write: function (value) {
        },
        owner: this
    });
    self.PartyId = ko.observable();
    self.EMD_Amount = ko.observable();
    self.EMD_DepositDate = ko.observable();
    self.EMD_TransactionNo = ko.observable();
    self.IsSpecialProject = ko.observable();
    self.IsVillageProject = ko.observable();
    self.ProjectLocation = ko.observable();
    self.CompletionExtDate = ko.observable();
    self.CompletionDate = ko.observable();
    self.BOQAmount = ko.observable();
    self.CessRate = ko.observable();
    //self.NIT_Tender_Variance = ko.observable();
    self.NIT_Tender_Variance = ko.pureComputed({
        read: function () {
            var tda = (self.EstimatedCost() == undefined || self.EstimatedCost() == "") ? 0 : self.EstimatedCost();
            var nit = (self.NIT_Amount() == undefined || self.NIT_Amount() == "") ? 0 : self.NIT_Amount();
            var val = (((parseFloat(tda) - parseFloat(nit)) / parseFloat(nit)) * 100);
            if (isNaN(val) || !isFinite(val))
                val = 0;
            return val.toFixed(2);
        },
        write: function (value) {
        },
        owner: this
    });
    //self.NIT_Amount = ko.observable();
    self.NIT_Amount = ko.pureComputed({
        read: function () {
            var boq = (self.BOQAmount() == undefined || self.BOQAmount() == "") ? 0 : self.BOQAmount();
            var cr = (self.CessRate() == undefined || self.CessRate() == "") ? 0 : self.CessRate();
            var val = (parseFloat(boq) + parseFloat(cr));
            if (isNaN(val))
                val = 0;
            return val.toFixed(2);
        },
        write: function (value) {
        },
        owner: this
    });
    self.NIT_SanctionDate = ko.observable();
    self.NIT_ApprovalDate = ko.observable();
    self.NIT_MemberI = ko.observable();
    self.NIT_MemberII = ko.observable();
    self.NIT_MemberIII = ko.observable();
    self.NIT_MemberIV = ko.observable();
    self.NIT_MemberV = ko.observable();
    self.Closure_Date = ko.observable();
    self.Closure_PojectCompletionDate = ko.observable();
    self.Closure_Amount = ko.observable();
    self.Closure_TimeExtPenalty = ko.observable();
    self.Closure_DefaultMemo = ko.observable();
    self.Closure_OtherRecovery = ko.observable();
    self.Closure_WithheldAmount = ko.observable();
    self.Closure_SecurityAmount = ko.observable();
    self.Closure_JrManager = ko.observable();
    self.Closure_SrManager = ko.observable();
    self.Closure_Manager = ko.observable();
    self.Closure_ApproverId = ko.observable();
    self.Closure_ApprovalDate = ko.observable();
    self.Closure_IsApproved = ko.observable();
    self.Closure_ApproverRemark = ko.observable();
    self.IsActive = ko.observable();
    self.ProjectStatusId = ko.observable();
    self.ProjectApproverId = ko.observable();
    self.ProjectApprovalDate = ko.observable();
    self.ProjectAwardTypeId = ko.observable();
    self.ProjectRemarks = ko.observable();
    self.CreatedDate = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.FinancialYearCode = ko.observable();

    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    self.Division = ko.observable();
    self.Department = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.ProjectStatus = ko.observable();
    self.ProjectType = ko.observable();
    self.ProjectApprover = ko.observable();
    self.ProjectAwardType = ko.observable();

    self.ActionType = ko.observable();
    self.ReturnType = ko.observable();
    self.FilterType = ko.observable();
    self.UserRefId = ko.observable();

    self.VariationAmount = ko.observable();
    self.Project_Milestone = ko.observable();
}

var TaskPrototype = function () {
    var self = this;
    self.tas_Id = ko.observable();
    self.tas_pro_ProjectId = ko.observable($("#hdnProjectId").val());
    self.tas_mil_id = ko.observable();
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
    self.tas_Image = ko.observable();
    self.tas_InspectedBy = ko.observable();
    self.tas_InspectionDate = ko.observable();
    self.tas_Remarks = ko.observable();
    self.tas_Completion = ko.observable();

    self.tas_FilePath = ko.observable();

    self.IsVisible = ko.observable();
    self.Status_Id = ko.observable();
    self.data_Type = ko.observable();
    self.tas_index = ko.observable();
    self.tas_mil_name = ko.observable();
    self.tas_status_name = ko.observable();
    self.tas_assignedTo_name = ko.observable();

    self.pro_Name = ko.observable();
    self.ContractBondNo = ko.observable();
    self.ActionType = ko.observable();
    self.ReturnType = ko.observable();
}

var ProjectOverViewVVM = function () {
    var self = this;
    self.ProjectVM = ko.observable(new ProjectInformationPrototype());
    self.ProjectTaskVM = ko.observable(new TaskPrototype());
    self.TaskStatusVM = ko.observable(new TaskPrototype());

    self.StatusDropDownList = ko.observableArray([]);
    self.MilestoneDropDownList = ko.observableArray([]);
    self.TaskDropDownList = ko.observableArray([]);
    self.InspectionTeamDropDownList = ko.observableArray([]);
    
    self.TaskKendoGrid = ko.observableArray([]);
    
    self.TaskStatusDropDownList = ko.observableArray([
        { 'Text': 'Active', 'Id': 1 },
        { 'Text': 'Monitored', 'Id': 2 },
        { 'Text': 'Closed', 'Id': 3 },
    ]);

    self.ActivePage = ko.observable();

    self.InitializeProjectOverviewPage = function (id) {
        self.ActivePage("Overview");
        self.GetProjectInformationDetailById(id);
        self.BindMilestoneDropDownList(id);
        self.ProjectTaskVM().tas_pro_ProjectId(id);
        self.TaskStatusVM().tas_pro_ProjectId(id);

        //self.BindWorkPercentageDropDownList();
        self.BindInspectionTeamDropDownList();
        self.BindStatusDropDownList();

        self.BindTaskKendoGridData(null, id);
    }



    self.LoadProjectDetail = function (id) {
        self.TaskVM().tas_pro_ProjectId(id);
        self.ActivePage("Overview");
        self.BindInspectionTeamDropDownList();
        self.BindStatusDropDownList();

        self.BindTaskKendoGridData(null,id);
    }

    self.InitializeOverviewStatusPage = function () {
        self.ActivePage("OverviewStatus");
        self.BindInspectionTeamDropDownList();
        self.BindStatusDropDownList();
        self.BindMilestoneDropDownList(2);
    }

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
    
    self.BindTaskKendoGridData = function (mil_Id, project_Id) {
        //self.TaskVM().tas_pro_ProjectId(_ProjectId);  
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json',
            //data: ko.toJSON(self.TaskVM),
            //url: '/Authority/Project/GetProjectTasksByMileStoneIdAsDataSource?tas_pro_ProjectId=' + project_Id + '&tas_mil_id=' + mil_Id,
            url: '/Authority/Project/GetProjectTasksForOverviewByMileStoneId?tas_pro_ProjectId=' + project_Id + '&tas_mil_id=' + mil_Id,
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.TaskKendoGrid);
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
            //url: '/Authority/Project/GetMilestonesByProjectIdAsDataSource?mil_pro_ProjectId=' + _ProjectId,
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

    self.ProjectTaskVM().tas_mil_id.subscribe(function (item) {
        if (item != undefined && item != "" && parseInt(item) > 0) {
            self.BindMilestoneTaskDropDownList(item, $('#hdnProjectId').val())
            
        }
        self.BindTaskKendoGridData(item, self.ProjectVM().ProjectId());
    });

    self.TaskStatusVM().tas_mil_id.subscribe(function (item) {
        if (item != undefined && item != "" && parseInt(item) > 0) {
            self.BindMilestoneTaskDropDownList(item, $('#hdnProjectId').val())
        }
        self.BindTaskKendoGridData(item, self.ProjectVM().ProjectId());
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

    self.EditTaskKendoGridRow = function (row) {
        //row.IsVisible(true);
        var _proTask = new TaskPrototype();
        ko.mapping.fromJS(row, {}, _proTask);

        var _startDate = _proTask.tas_ActualStartDate();
        var _endDate = _proTask.tas_ActualEndDate();
        var _inspDate = _proTask.tas_InspectionDate();
        ko.mapping.fromJS(_proTask, {}, self.TaskStatusVM);
        if (_startDate != undefined && _startDate != '' && _startDate != null && typeof (_startDate) == 'string') {
            self.TaskStatusVM().tas_ActualStartDate(new Date(parseInt(_startDate.replace('/Date(', ''))));
        }
        if (_endDate != undefined && _endDate != '' && _endDate != null && typeof (_endDate) == 'string') {
            self.TaskStatusVM().tas_ActualEndDate(new Date(parseInt(_endDate.replace('/Date(', ''))));
        }
        if (_inspDate != undefined && _inspDate != '' && _inspDate != null && typeof (_inspDate) == 'string') {
            self.TaskStatusVM().tas_InspectionDate(new Date(parseInt(_inspDate.replace('/Date(', ''))));
        }
    }
    
    self.CancelTaskStatusAction = function () {
        history.back(-1);
    }
    
    self.GetProjectInformationDetailById = function (ProjectId) {
        $("#loader").show();
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: '/Authority/Project/GetProjectInformationDetailById?ProjectId=' + ProjectId,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectVM);
            },
            error: function (textStatus, errorThrown) {
                $("#loader").hide();
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
        $("#loader").hide();
    }

    self.SaveMilestoneTask = function () {
        self.ProjectTaskVM().ActionType("SAVETASK");
        var data = self.ProjectTaskVM();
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
}