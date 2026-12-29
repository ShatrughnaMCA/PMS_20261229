// new code. At thet time of merging showing extra  
var ProjectKOVM = function () {
    var self = this;

    self.pro_ProjectId = ko.observable();
    self.pro_ParentProjectId = ko.observable(0);
    self.pro_Name = ko.observable();
    self.pro_Desc = ko.observable();
    self.pro_Job = ko.observable();
    self.pro_StartDate = ko.observable('');
    self.pro_EndDate = ko.observable('');
    self.pro_ApprovalDate = ko.observable();
    self.pro_TenderDate = ko.observable('');
    self.pro_EstimatedCost = ko.observable();
    self.pro_Department = ko.observable();
    self.pro_Duration = ko.observable();
    self.pro_Stackholder = ko.observable();
    self.dep_Name = ko.observable();
    self.ProjectDriven_Name = ko.observable();
    self.FinancialYear_Name = ko.observable();
    self.EngineeringDepartmentName = ko.observable();

    self.pro_Type = ko.observable();
    self.pro_Category = ko.observable();
    self.pro_SubCategory = ko.observableArray([]);
    self.pro_SubCategoryList = ko.observableArray([]);
    self.EngineeringDepartment = ko.observable();
    self.pro_VillageName = ko.observable();
    self.pro_FinancialYear = ko.observable();
    self.ProjectEr = ko.observable();
    self.ProjectAsstEr = ko.observable();
    self.ProjectJuniorEr = ko.observable();
    self.ProjectCME = ko.observable();
    self.ProjectDriven = ko.observable();
    self.pro_ContractorCode = ko.observable();
    self.Is_Draft = ko.observable(false);
    self.pro_DetailedProjectReportPath = ko.observable();


    self.pro_Village_Sector_Id = ko.observable();
    self.pro_Is_Village = ko.observable(true);

    self.ProjectTypeList = ko.observableArray([]);
    self.ProjectCatList = ko.observableArray([]);
    self.ProjectSubCatList = ko.observableArray([]);
    self.DepartmentList = ko.observableArray([]);
    self.DurationList = ko.observableArray([]);
    self.EngineeringDepartmentList = ko.observableArray([]);
    self.ProjectErList = ko.observableArray([]);
    self.ProjectAsstErList = ko.observableArray([]);
    self.ProjectJuniorErList = ko.observableArray([]);
    self.ProjectCMEList = ko.observableArray([]);
    self.ProjectDrivenList = ko.observableArray([]);
    self.ContractorList = ko.observableArray([]);
    self.FinancialYearList = ko.observableArray([]);// Financial Year Dropdown    

    //Added on 5July 2018
    self.ProjectVariationApprovedByList = ko.observableArray([]);
    self.pro_Extended_Date_Completion = ko.observable('');
    self.pro_Variation_Approved_By = ko.observable();
    self.pro_Variation_Approval_Date = ko.observable('');


    self.pro_ClosureDate = ko.observable();
    self.Bond_ClosureDate = ko.observable();
    self.pro_VariationAmount = ko.observable();
    self.pro_ClosureAmount = ko.observable();
    self.pro_CBAmount = ko.observable();
    self.pro_Remarks = ko.observable();
    self.pro_Status_Name = ko.observable();

    //Added on 27 July 2018
    self.pro_Sanction_Estimation_Date = ko.observable('');
    self.pro_Tender_Below_Justification_Amount = ko.observable();
    self.pro_Revised_Contractor_Bond_Amount = ko.observable();
    self.pro_Nit_Amount = ko.observable();
    self.pro_Nit_Approval_Date = ko.observable('');
    self.pro_Justification_Amount = ko.observable();
    self.pro_Tentative = ko.observable(false);

    self.pro_Tender_Below_Nit_Amount = ko.observable();

    //Added on 23 October 2018
    self.pro_SpecialProject = ko.observable(false);

    self.pro_EstimatedCostNegotiated = ko.observable();
}

var Contractor = function () {
    this.con_ContractorId = ko.observable();
    this.con_Name = ko.observable(); this.con_Name_GST = ko.observable();
    this.con_Type = ko.observable();
    this.con_PhNo = ko.observable();
    this.con_Email = ko.observable();
    this.con_Address1 = ko.observable();
    this.con_Address2 = ko.observable();
    this.con_GSTNo = ko.observable();
    this.con_SigningAuthority = ko.observable();
    this.con_BankName = ko.observable();
    this.con_IFSCCode = ko.observable();
    this.con_AccountNo = ko.observable();
    this.con_BranchName = ko.observable();
    this.con_PANno = ko.observable();
    this.con_TANno = ko.observable();
    this.con_ContractorBondDocumentPath = ko.observable();
}
// new code. At thet time of merging showing extra 

var OverviewStatusDetails_modal = function () {
    var self = this;
    self.Status_Id = ko.observable();
    self.pro_ProjectId = ko.observable($("#hidProjectId").val());
    self.CurrentStatusId = ko.observable();
    self.ProDescription = ko.observable();
    self.mil_Id = ko.observable();
    self.tas_Id = ko.observable();
    self.CreatedDate = ko.observable();
    self.LastModDate = ko.observable();
    self.TaskDropDownOver = ko.observableArray();
    self.projectOverViewImageVM = ko.observableArray([]);

    self.InspectedBy = ko.observable();
    self.InspectedDate = ko.observable();
    self.CompletionPercentage = ko.observable();
}

var OverviewProjectDetails_modal = function () {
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

var ProjectOverViewKOVM = function () {
    var self = this;

    self.CurrentStatusDropDown = ko.observableArray([]);
    self.taskMilestoneDropDown = ko.observableArray([]);
    self.TaskDropDown = ko.observableArray([]);
    self.InspectedByDropDown = ko.observableArray([]);
    self.CompletionPercentageDropDown = ko.observableArray([]);

    self.OverviewStatusDetailVM = ko.observable(new OverviewStatusDetails_modal());
    self.overviewStatusDetails_modal = new OverviewStatusDetails_modal();
    self.ImageFormData = ko.observableArray();
    self.OverviewData = ko.observableArray();
    self.OldOverviewData = ko.observableArray();
    self.TotalOverviewList = ko.observableArray([]);
    self.ProjectDetailsData = ko.observable(new OverviewProjectDetails_modal());
    //self.projectOverViewImageVM = ko.observableArray([]);

    // new code
    self.contractorDetails = ko.observable(new Contractor());
    self.projectInfo = new ProjectKOVM();

    self.ReadOnlyCompletionPercentage = ko.observable(true);
    self.CompletionPercentageDropDownValues = ko.observableArray([]);
    self.CompletionPercentageDropDownValues = ko.observableArray([]);


    // new
    self.tabid = ko.observable();
    self.villageSectorValues = ko.observableArray([]);
    self.pro_VillSector = ko.observable();
    self.textForRadio = ko.observable();
    // Loading all Dropdowns
    self.loadDepartments = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetAllDeparments',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.DepartmentList);
            }
        });
    }
    self.loadDepartments();

    self.pro_subCategoriesName = function () {
        var subCatNameList = [];
        $.each(self.projectInfo.pro_SubCategoryList(), function (index, val) {

            $.each(self.projectInfo.ProjectSubCatList(), function (indx, item) {

                if (val == item.Value()) {
                    subCatNameList.push(item.Text());
                    return false;
                }
            })
        })
        return subCatNameList.join(", ");
    }

    self.pro_projectType = function () {
        var proType = null;
        $.each(self.projectInfo.ProjectTypeList(), function (indx, item) {
            if (self.projectInfo.pro_Type() == item.Value()) {
                proType = item.Text();
                return false;
            }
        })
        return proType;
    }

    self.pro_EngDepartment = function () {
        var engDept = null;
        $.each(self.projectInfo.EngineeringDepartmentList(), function (indx, item) {
            if (self.projectInfo.EngineeringDepartment() == item.Value()) {
                engDept = item.Text();
                return false;
            }
        })
        return engDept;
    }

    // new code


    self.GetCurrentStatusDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetAllConfigValuesByTypeName?masterDataType=' + OverView_Status,
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.CurrentStatusDropDown);
            }
        });
    }
    self.GetCurrentStatusDropDown();


    self.OverviewStatusDetailVM().CurrentStatusId.subscribe(function (item) {

        if (item == 2085) {
            projectOverViewKOVM.OverviewStatusDetailVM().CompletionPercentage(100);
            projectOverViewKOVM.ReadOnlyCompletionPercentage(false);
        }
        else {

            projectOverViewKOVM.OverviewStatusDetailVM().CompletionPercentage(0);
            projectOverViewKOVM.ReadOnlyCompletionPercentage(true);
        }
    })

    self.GetInspectedByDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetAllConfigValuesByTypeName?masterDataType=' + s_overview_inspectedby,
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.InspectedByDropDown);
            }
        });
    }
    self.GetInspectedByDropDown();

    self.GetCompletionPercentageDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetAllConfigValuesByTypeName?masterDataType=' + s_overview_completionpercentage,
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.CompletionPercentageDropDown);
                ko.mapping.fromJS(response.Data, {}, self.CompletionPercentageDropDownValues);
            }
        });
    }
    self.GetCompletionPercentageDropDown();

    //Get Project Milestone
    self.load_TaskMilestone = function (ProjectId) {
        $("#ParentIDOverview").val(ProjectId);
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: APIUrl + 'ProjectMilestone/GetMilestonesListByProjectId?projectId=' + ProjectId,
            success: function (milestoneList) {
                if (milestoneList != null && milestoneList.length > 0) {
                    self.taskMilestoneDropDown(milestoneList); // mapped/added to milestone array                   
                } else {
                    self.taskMilestone.removeAll();
                    alertify.error("please add project milestone for this project").dismissOthers();
                }
                $("#loader").hide();
            }
        });
    }

    self.OverviewStatusDetailVM().mil_Id.subscribe(function (item) {
        self.load_ProjectTask(item, 0);
    });

    self.BindTaskDropDown = function (item) {
        $("#loader").show();
        milestoneId = item.mil_Id();
        if (milestoneId != "") {
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: APIUrl + 'ProjectTasks/GetProjectTasksForOverviewByMileStoneId/?milestoneId=' + milestoneId,
                success: function (response) {
                    if (response.length > 0) {
                        ko.mapping.fromJS(response, {}, item.TaskDropDownOver);
                        $.each(self.OverviewData(), function (index, overview) {
                            if (overview.tas_Id() != null && overview.tas_Id() != "") {
                                item.TaskDropDownOver.remove(
                                    function (item) {
                                        return item.tas_Id() == overview.tas_Id();
                                        return false;
                                    }
                                )
                            }
                        });
                        var flag = false;
                        $.each(item.TaskDropDownOver(), function (index, val) {
                            if (val.tas_Id() == item.tas_Id()) {
                                flag = true;
                            }
                        });
                        if (!flag) {
                            item.tas_Id("");
                        }
                    }
                    else {
                        item.tas_Id("");
                        item.TaskDropDownOver.removeAll();
                    }
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                }
            });
        }
        $("#loader").hide();
    }

    self.EditTaskBinding = function (taskVal) {
        if (taskVal.OverviewStatusDetailVM().mil_Id() != null && taskVal.OverviewStatusDetailVM().mil_Id() != "") {
            $.each(self.OverviewData(), function (index, overview) {
                if (overview.tas_Id() != null && overview.tas_Id() != "") {
                    self.TaskDropDown.remove(
                        function (item) {
                            return item.tas_Id() == overview.tas_Id();
                        }
                    )
                }
            });
            if (self.TaskDropDown().length == 0) {
                alertify.error("No Task Exists for this milestone.");
            }
        }
    }

    self.fileSelect = function (elemet, event) {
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

    self.EditOverview = function (overview) {
        overview.IsVisible(true);
    }

    self.cancelOverviewEdit = function (overview) {
        alertify.confirm('Information!', 'Are you want to undo this status?', function () {
            var index = self.OverviewData.indexOf(overview);
            var oldOverview = self.OldOverviewData()[index];
            var unmapped = ko.mapping.toJS(oldOverview);// unmapped object form old array
            var objOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
            self.OverviewData.replace(overview, objOld);
        }, function () {
            // no
        });
    }


    // Village Sector display
    //self.SectorVillageGet = function (response) {

    //    var radioText = 'Village Name';
    //    var value_VillageSector = 'Project_Village';
    //    var _url = APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + value_VillageSector;
    //    if (response.pro_Is_Village != true) {
    //        radioText = 'Sector';
    //        _url = apiUrlLMS + 'General/GetAllSectors';
    //    }
    //    self.textForRadio(radioText);
    //    $.ajax({
    //        type: "GET",
    //        dataType: "Json",
    //        contentType: 'application/json;',
    //        url: _url,
    //        success: function (sectorVillageResponse) {
    //            ko.mapping.fromJS(sectorVillageResponse, {}, self.villageSectorValues);
    //            var VillSector = [];

    //            if (response.pro_Village_Sector_Id != null && response.pro_Village_Sector_Id.length > 0) {
    //                var value = response.pro_Village_Sector_Id.split(',');
    //                $.each(value, function (index, val) {
    //                    $.each(self.villageSectorValues(), function (indx, item) {

    //                        if (val == item.Value()) {
    //                            VillSector.push(item.Text());
    //                            return false;
    //                        }
    //                    })
    //                })
    //                var value = VillSector.join(", ");
    //                self.pro_VillSector(value);
    //            }
    //        }
    //    });
    //}
    // Village Sector display

    self.GetProjectDetailsOverview = function (ProjectId) {
        $("#loader").show();
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: APIUrl + 'ProjectOverview/GetProjectDetailsOverview?projectId=' + ProjectId,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectDetailsData);
                //self.SectorVillageGet(response);
            },
            error: function (textStatus, errorThrown) {
                $("#loader").hide();
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: APIUrl + 'ProjectOverview/GetAllProjectOverviewStatusData?projectId=' + ProjectId,
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.OverviewData);
                ko.mapping.fromJS(response.Data, {}, self.OldOverviewData);
            },
            error: function (textStatus, errorThrown) {
                $("#loader").hide();
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
        $("#loader").hide();
    }

    self.btnSubmit = function () {
        var valid = $("#overViewGrid").validationEngine("validate", { validateNonVisibleFields: false });


        if (valid == true) {
            $("#loader").show();

            $.each(self.OverviewData(), function (index, val) {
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
                            ko.mapping.fromJS(result, {}, self.OverviewData);
                            projectOverViewKOVM.GetProjectDetailsOverview(ProjectId);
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
                url: APIUrl + 'ProjectTasks/GetProjectTasksForOverviewByMileStoneId/?milestoneId=' + milestoneId,
                success: function (response) {
                    if (response.length > 0) {
                        ko.mapping.fromJS(response, {}, self.TaskDropDown);
                        //ko.mapping.fromJS(PUId, {}, self.OverviewStatusDetailVM().tas_Id);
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
            self.OverviewStatusDetailVM().tas_Id("");
        }
    }

    self.btnCancel = function () {
        history.back(-1);
    }

    function ClearData() {
        self.OverviewStatusDetailVM().mil_Id('0');
        self.OverviewStatusDetailVM().tas_Id('0');
        self.OverviewStatusDetailVM().CurrentStatusId(null);
        self.OverviewStatusDetailVM().InspectedBy(null);
        self.OverviewStatusDetailVM().CompletionPercentage(null);

        self.OverviewStatusDetailVM().ProDescription('');
        self.OverviewStatusDetailVM().InspectedDate(null);
    }
    self.Submit = function () {
        $("#loader").show();
        SaveData();
        $("#loader").hide();


        //self.fileSelect(null);
        //$('#'+'File1').html($('#'+'File1').html());


        //window.location.href = "/Project/Project/ProjectOverView";
        //projectOverViewKOVM.tabid("1");
    }

    function SaveData() {
        var FormValidation = $("#frmStatusUpdates").validationEngine('validate', { validateNonVisibleFields: true });
        //CompletionPercentage
        if (projectOverViewKOVM.OverviewStatusDetailVM().CurrentStatusId() != 2085) {
            if (projectOverViewKOVM.OverviewStatusDetailVM().CompletionPercentage() == 100) {
                alertify.success("Completion 100% not allowed if current status not completed.").dismissOthers();
                FormValidation = false;
                self.GetProjectDetailsOverview(ProjectId);
                return false;
                $("#loader").hide();
            }
        }
        if (projectOverViewKOVM.OverviewStatusDetailVM().CompletionPercentage() <= 0) {
            alertify.success("Select Completion percentage.").dismissOthers();
            FormValidation = false;
            return false; $("#loader").hide();
        }

        if (self.OverviewStatusDetailVM().mil_Id() == undefined || self.OverviewStatusDetailVM().mil_Id() == "0"
            || self.OverviewStatusDetailVM().InspectedBy == undefined || self.OverviewStatusDetailVM().mil_Id() == "0"
            || self.OverviewStatusDetailVM().CurrentStatusId == undefined || self.OverviewStatusDetailVM().CurrentStatusId() == "0"
            || self.OverviewStatusDetailVM().CompletionPercentage == undefined || self.OverviewStatusDetailVM().CompletionPercentage() == "0"
        ) {
            alertify.error("Select values from list.");
            return false;
            $("#loader").hide();
        }

        if (FormValidation) {
            if (projectOverViewKOVM.OverviewStatusDetailVM().CurrentStatusId() != '' && projectOverViewKOVM.OverviewStatusDetailVM().CurrentStatusId() != null) {
                projectOverViewKOVM.OverviewStatusDetailVM().projectOverViewImageVM.removeAll();
                var fileprojectreport = self.ImageFormData();
                if (fileprojectreport.length > 0) {

                    $.each(fileprojectreport, function (index, data) {
                        projectOverViewKOVM.OverviewStatusDetailVM().projectOverViewImageVM.push({ 'proimage_status_id': 0, 'proimage_name': data.name, 'proimage_type': 'OV', 'proimage_projectid': 0, 'proimage_isactive': 0 });
                    });
                }
                //self.OverviewStatusDetailVM().InspectedDate = CorrectDate(self.OverviewStatusDetailVM().InspectedDate());
                var xdate = CorrectDate(self.OverviewStatusDetailVM().InspectedDate());
                self.OverviewStatusDetailVM().InspectedDate(xdate);
                var data = self.OverviewStatusDetailVM();
                $.ajax({

                    dataType: 'json',
                    type: 'POST',
                    contentType: 'application/json',
                    data: ko.toJSON(data),
                    url: APIUrl + "ProjectOverview/AddOverviewStatus",
                    success: function (data) {
                        if (data == true) {
                            $("#frmStatusUpdates").submit();
                            alertify.success("Data saved successfully.").dismissOthers();
                            ClearData();
                            self.ImageFormData.removeAll();
                            $("#loader").hide();
                            //window.location.href = '/Project/Project/ProjectOverView';
                            projectOverViewKOVM.GetProjectDetailsOverview(ProjectId);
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
            $("#frmStatusUpdates").validationEngine({});
            $("#loader").hide();
            //return false;
        }
    }
}