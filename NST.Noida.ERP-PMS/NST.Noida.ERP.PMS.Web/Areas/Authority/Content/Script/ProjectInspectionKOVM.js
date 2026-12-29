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
    self.EstimatedCost = ko.observable();
    //self.EstimatedCost = ko.pureComputed({
    //    read: function () {
    //        var val = (self.TenderAmount() == undefined || self.TenderAmount() == "") ? 0 : parseFloat(self.TenderAmount());
    //        if (isNaN(val))
    //            val = 0;
    //        return val.toFixed(2);
    //    },
    //    write: function (value) {
    //    },
    //    owner: this
    //});
    self.BondAmount = ko.observable();
    self.GSTAmount = ko.observable();
    self.TotalBondAmount = ko.observable();
    //self.TotalBondAmount = ko.pureComputed({
    //    read: function () {
    //        var boq = (self.BondAmount() == undefined || self.BondAmount() == "") ? 0 : self.BondAmount();
    //        var cr = (self.GSTAmount() == undefined || self.GSTAmount() == "") ? 0 : self.GSTAmount();
    //        var val = (parseFloat(boq) + parseFloat(cr));
    //        if (isNaN(val))
    //            val = 0;
    //        return val.toFixed(2);
    //    },
    //    write: function (value) {
    //    },
    //    owner: this
    //});
    self.RevisedBondAmount = ko.observable();
    //self.RevisedBondAmount = ko.pureComputed({
    //    read: function () {
    //        var val = (self.TotalBondAmount() == undefined || self.TotalBondAmount() == "") ? 0 : parseFloat(self.TotalBondAmount());
    //        if (isNaN(val))
    //            val = 0;
    //        return val.toFixed(2);
    //    },
    //    write: function (value) {
    //    },
    //    owner: this
    //});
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
    self.NIT_Tender_Variance = ko.observable();
    //self.NIT_Tender_Variance = ko.pureComputed({
    //    read: function () {
    //        var tda = (self.EstimatedCost() == undefined || self.EstimatedCost() == "") ? 0 : self.EstimatedCost();
    //        var nit = (self.NIT_Amount() == undefined || self.NIT_Amount() == "") ? 0 : self.NIT_Amount();
    //        var val = (((parseFloat(tda) - parseFloat(nit)) / parseFloat(nit)) * 100);
    //        if (isNaN(val) || !isFinite(val))
    //            val = 0;
    //        return val.toFixed(2);
    //    },
    //    write: function (value) {
    //    },
    //    owner: this
    //});
    self.NIT_Amount = ko.observable();
    //self.NIT_Amount = ko.pureComputed({
    //    read: function () {
    //        var boq = (self.BOQAmount() == undefined || self.BOQAmount() == "") ? 0 : self.BOQAmount();
    //        var cr = (self.CessRate() == undefined || self.CessRate() == "") ? 0 : self.CessRate();
    //        var val = (parseFloat(boq) + parseFloat(cr));
    //        if (isNaN(val))
    //            val = 0;
    //        return val.toFixed(2);
    //    },
    //    write: function (value) {
    //    },
    //    owner: this
    //});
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
};

var ProjectInspectionPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ProjectId = ko.observable();
    self.ContractBondNo = ko.observable();
    self.MilestoneId = ko.observable();
    self.TaskName = ko.observable();
    self.AssignedTo = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.Description = ko.observable();
    self.CompletionDate = ko.observable();
    self.IsActive = ko.observable();
    self.StatusId = ko.observable();
    self.IsInspected = ko.observable();
    self.InspectedBy = ko.observable();
    self.InspectionDate = ko.observable();
    self.Remarks = ko.observable();
    self.CompletedWork = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();

    self.ProjectName = ko.observable();
    self.Milestone = ko.observable();
    self.Status = ko.observable();
    self.Division = ko.observable();
    self.DivisionId = ko.observable();
    self.UserRefId = ko.observable();

    self.tas_FilePath = ko.observable();
};

var ProjectsMilestonePrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ProjectId = ko.observable();
    self.ContractBondNo = ko.observable();
    self.Milestone = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.Description = ko.observable();
    self.WorkPercentage = ko.observable();
    self.CompletedWork = ko.observable();
    self.IsActive = ko.observable();
    self.StatusId = ko.observable();
    self.InspectedDate = ko.observable();
    self.InspectedBy = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApprovalDate = ko.observable();
    self.IsApproved = ko.observable();
    self.Remarks = ko.observable();
    self.CreatedDate = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.ModifiedBy = ko.observable();

    self.ProjectName = ko.observable();
    self.DivisionId = ko.observable();
    self.Division = ko.observable();
    self.ApproverName = ko.observable();
    self.UserRefId = ko.observable();

    self.ProjectStartDate = ko.observable();
    self.ProjectEndDate = ko.observable();
};

var ProjectInspectionVVM = function () {
    var self = this;
    self.ProjectVM = ko.observable(new ProjectInformationPrototype());
    self.MilestoneVM = ko.observable(new ProjectsMilestonePrototype());
    self.InspectionVM = ko.observable(new ProjectInspectionPrototype());

    self.ProjectMilestoneList = ko.observableArray([]);
    self.ProjectInspectionList = ko.observableArray([]);

    //self.ProjectTaskVM = ko.observable(new TaskPrototype());
    //self.TaskStatusVM = ko.observable(new TaskPrototype());

    self.StatusDropDownList = ko.observableArray([]);
    self.MilestoneDropDownList = ko.observableArray([]);
    //self.TaskDropDownList = ko.observableArray([]);
    self.InspectionTeamDropDownList = ko.observableArray([]);

    //self.TaskKendoGrid = ko.observableArray([]);

    self.TaskStatusDropDownList = ko.observableArray([
        { 'Text': 'Active', 'Id': 1 },
        { 'Text': 'Monitored', 'Id': 2 },
        { 'Text': 'Closed', 'Id': 3 }
    ]);

    self.ActivePage = ko.observable();

    self.InitializeManageInspectionPage = function (id) {
        self.ActivePage("ManageInspection");
        self.GetProjectInformationDetailById(id);
        self.BindMilestoneDropDownList(id);

        self.InspectionVM().ProjectId(id);

        //self.ProjectTaskVM().tas_pro_ProjectId(id);
        //self.TaskStatusVM().tas_pro_ProjectId(id);
        //self.BindWorkPercentageDropDownList();
        self.BindInspectionTeamDropDownList();
        self.BindStatusDropDownList();

        self.BindTaskKendoGridData(null, id);
    };

    self.InitializeInspectionPage = function () {
        self.ActivePage("Inspection");

        self.BindDivisionDropDownList();
        self.BindContractBondDropDownList();
        self.BindSurveyStatusDropDownList();

        //self.BindInspectionTeamDropDownList();
        //self.BindStatusDropDownList();
        //self.BindMilestoneDropDownList(2);
    };

    self.InitializeInspectionEPage = function (_projectId) {
        self.ActivePage("InspectionE");
        if (_projectId != null && _projectId != "" && _projectId != undefined) {
            self.GetProjectInformationDetailById(_projectId);
            self.BindProjectMilestoneList(_projectId);
            self.BindProjectInspectionList(_projectId);
        }
        //self.BindDivisionDropDownList();
        //self.BindContractBondDropDownList();
        self.BindSurveyStatusDropDownList();
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetDivisionListAsDataSource'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindContractBondDropDownList = function () {
        jQuery("#ContractBondDropDownList").kendoDropDownList({
            "change": self.ContractBondDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetContractBondDropDownAsDataSource'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "DivisionDropDownList",
            "cascadeFromField": "RefId"
        });
    };

    self.ContractBondDropDownListChangeEvent = function (e) {
        if (self.ActivePage() == "Inspection") {
            var id = e.sender._old;
            if (id != undefined && id != '') {
                self.GetProjectInformationDetailById(id);//added
                self.BindProjectMilestoneList(id);
                self.BindProjectInspectionList(id);

                var data = e.sender.dataSource.data().find(f => f.Id == id);
                self.MilestoneVM().ProjectName(data.RefName);
                self.MilestoneVM().ProjectStartDate(data.StartDate);
                self.MilestoneVM().ProjectEndDate(data.EndDate);
                //self.ProjectId(data.FilterTypeId);
            }
            else {
                self.MilestoneVM().ProjectName('');
            }
        }
    };

    self.GetProjectInformationDetailById = function (ProjectId) {
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: '/Authority/Project/GetProjectInformationDetailById?ProjectId=' + ProjectId,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectVM);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    };

    self.BindProjectMilestoneList = function (projectId) {
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: '/Authority/Project/GetProjectsMilestoneAsDataSource?ProjectId=' + projectId,
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.ProjectMilestoneList);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    };

    self.BindProjectInspectionList = function (_projectId) {
        if (_projectId != "" && _projectId != undefined && _projectId != null) {
            $.ajax({
                type: "GET",
                dataType: "Json",
                contentType: 'application/json',
                url: '/Authority/Project/GetProjectsInspectionInfoAsDataSource?ProjectId=' + _projectId,
                success: function (response) {
                    ko.mapping.fromJS(response.Data, {}, self.ProjectInspectionList);
                }
            });
        }
        else {
            self.ProjectInspectionList([]);
        }
    };

    self.BindSurveyStatusDropDownList = function () {
        jQuery("#SurveyStatusDropDownList").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?FilterType=SURVEY_STATUS'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };


    self.BindInspectionTeamDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetApproverListAsDataSource?RefId=107',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.InspectionTeamDropDownList);
            }
        });
    };

    self.BindStatusDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?FilterType=SURVEY_STATUS',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.StatusDropDownList);
            }
        });
    };

    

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
    };

    self.EditInspectionKendoGridRow = function (row) {
        alert("edit");
        var _proTask = new ProjectInspectionPrototype();
        ko.mapping.fromJS(row, {}, _proTask);

        var _startDate = _proTask.StartDate();
        var _endDate = _proTask.EndDate();
        var _inspDate = _proTask.InspectionDate();
        ko.mapping.fromJS(_proTask, {}, self.InspectionVM);
        if (_startDate != undefined && _startDate != '' && _startDate != null && typeof (_startDate) == 'string') {
            self.InspectionVM().StartDate(new Date(parseInt(_startDate.replace('/Date(', ''))));
        }
        if (_endDate != undefined && _endDate != '' && _endDate != null && typeof (_endDate) == 'string') {
            self.InspectionVM().EndDate(new Date(parseInt(_endDate.replace('/Date(', ''))));
        }
        if (_inspDate != undefined && _inspDate != '' && _inspDate != null && typeof (_inspDate) == 'string') {
            self.InspectionVM().InspectionDate(new Date(parseInt(_inspDate.replace('/Date(', ''))));
        }
    };

    self.CancelTaskStatusAction = function () {
        history.back(-1);
    };

    self.SaveProjectInspectionInfo = function () {
        if ($("#inspection-info").validationEngine("validate", { validateNonVisibleFields: true })) {
            var formData = new FormData($("#inspection-info").get(0));
            if (formData != null) {
                $.ajax({
                    url: '/Authority/Project/SaveProjectInspectionInfo',
                    type: "POST",
                    data: formData,
                    contentType: false,
                    enctype: 'multipart/form-data',
                    processData: false,
                    success: function (response) {
                        if (response != null && response != '') {
                            //alertify.alert('Project Info', 'Inspection Info updated successfully!', function () { window.location.reload(true); });
                            alertify.alert('Project Info', 'Inspection Info updated successfully!', function () { });
                        }
                    }
                });
            }
        }
        else {
            // to do
        }
    };

    self.UpdateProjectInspectionInfo = function () {
        var formData = new FormData($("#inspection-info").get(0));
        if (formData != null) {
            $.ajax({
                url: '/Authority/Project/SaveProjectInspectionInfo',
                type: "POST",
                data: formData,
                contentType: false,
                enctype: 'multipart/form-data',
                processData: false,
                success: function (response) {
                    if (response != null && response != '') {
                        //alertify.alert('Project Info', 'Inspection Info updated successfully!', function () { window.location.reload(true); });
                        alertify.alert('Project Info', 'Inspection Info updated successfully!', function () { });
                    }
                }
            });
        }
    };
    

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
    };
};