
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
    self.ProjectErName = ko.observable();
    self.ProjectAsstErName = ko.observable();
    self.ProjectJuniorErName = ko.observable();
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
    self.pro_Variation_Initiation_Date = ko.observable();


    self.pro_ClosureDate = ko.observable();
    self.pro_VariationAmount = ko.observable();
    self.pro_ClosureAmount = ko.observable();
    self.pro_CBAmount = ko.observable();
    self.pro_Remarks = ko.observable();
    self.pro_Status_Name = ko.observable();
    self.Bond_ClosureDate = ko.observable();



    self.pro_Closure_ActualCompletionDate = ko.observable();
    self.pro_Closure_PanaltyTimeExtention = ko.observable();
    self.pro_Closure_DefaultMemo = ko.observable();
    self.pro_Closure_AnyOtherRecovery = ko.observable();
    self.pro_Closure_JuniorManager = ko.observable();
    self.pro_Closure_Manager = ko.observable();
    self.pro_Closure_SeniorManager = ko.observable();
    self.pro_Closure_SecurityWithHeldAmount = ko.observable();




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

    self.NITApproveCommitteeFirstMember = ko.observable();
    self.NITApproveCommitteeSecondMember = ko.observable();
    self.NITApproveCommitteeThirdMember = ko.observable();
    self.NITApproveCommitteeFourthMember = ko.observable();
    self.NITApproveCommitteeFifthMember = ko.observable();

    self.WorkCircleCode = ko.observable(); self.WorkCode = ko.observable(); self.Address = ko.observable();

    //Added on 25 April 2019
    self.BOQAmount = ko.observable();
    self.CessRate = ko.observable();
    self.pro_JustificationRate = ko.observable();
    self.pro_VendorName = ko.observable();
    self.pro_Nit_Rate = ko.observable();

    self.pro_EstimatedCostNegotiated = ko.observable();
}

var NegotiationRateModal = function () {
    var self = this;
    self.TranPro_pro_ProjectId = ko.observable();
    self.TranPro_NegotiationRate = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TranPro_NegotiationInitiatedDate = ko.observable();
}

ProjectKOVM.prototype.toJSON = function () {

    var copy = ko.toJS(this); //easy way to get a clean copy   

    copy.pro_StartDate = CorrectDate(copy.pro_StartDate);
    copy.pro_EndDate = CorrectDate(copy.pro_EndDate);

    delete copy.ProjectTypeList; //remove an extra property 
    delete copy.ProjectCatList;
    delete copy.ProjectSubCatList;
    delete copy.DepartmentList;
    delete copy.EngineeringDepartmentList;
    delete copy.ProjectErList;
    delete copy.ProjectAsstErList;
    delete copy.ProjectJuniorErList;
    delete copy.ProjectCMEList;
    delete copy.ProjectDrivenList;
    delete copy.ContractorList;
    delete copy.ProjectVariationApprovedByList;

    return copy; //return the copy to be serialized

};

var workCode = function (tranWork_index) {
    this.TranWork_Id = ko.observable();
    this.TranWork_WorkCodeId = ko.observable();
    this.TranWork_WorkCodeDesc = ko.observable();
    this.TransWork_AccountCode = ko.observable();
    this.TranWork_IsDeleted = ko.observable(false);
    this.TranWork_index = ko.observable('n' + tranWork_index);
}

var scopeOfWork = function () {
    this.TranScop_ScopeName = ko.observable();
    this.TranScop_Id = ko.observable();
    this.TranScop_IsDeleted = ko.observable(false);
}

var uploadFile = function (data) {

    this._proImage_Id = ko.observable(data._proImage_Id);
    this._proImage_ProjectId = ko.observable(data._proImage_ProjectId);
    this._proImage_Name = ko.observable(data._proImage_Name);
    this._proImage_Type = ko.observable(data._proImage_Type);
    this._proImage_IsActive = ko.observable(data._proImage_IsActive);
    this._projectName_Number = ko.observable();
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

var NitRate = function () {
    var self = this;

    self.SlNo = ko.observable();
    self.TranNit_Id = ko.observable();
    self.TranNit_pro_ProjectId = ko.observable();
    self.TranNit_ItemCode = ko.observable();
    self.TranNit_Description = ko.observable();
    self.TranNit_Units = ko.observable();
    self.TranNit_Quantity = ko.observable('');
    self.TranNit_Amount = ko.observable('');
    self.Nit_IsDone = ko.observable(true);
    self.Nit_IsVisible = ko.observable(true);
    self.Nit_IsEdited = ko.observable(false);
    self.TranNit_Grandtotal = ko.computed(function () {

        return (parseFloat(self.TranNit_Quantity()) * parseFloat(self.TranNit_Amount()));
    });
}

var ContractorTranProject = function () {
    var self = this;
    self.TranPro_con_ContractorId = ko.observable();
    self.TranPro_TANNumber = ko.observable();
    self.TranPro_CBNumber = ko.observable();
    self.TranPro_EMD = ko.observable();
    self.TranPro_TransactionNumber = ko.observable();
    self.TranPro_DepositDate = ko.observable('');
    self.TranPro_AccountsPartyUniqueID = ko.observable();
    self.TranPro_ContractorRate = ko.observable();
    self.TranPro_Variance = ko.observable();
    self.TranPro_Negotiation = ko.observable(false);
    self.TranPro_NegotiationRate = ko.observable();
    self.TranPro_NegotiationInitiatedDate = ko.observable();
    self.TranPro_ContractorBondAmount = ko.observable();
    self.TranPro_DocumentReference = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.Negotiation_InitiationDate = ko.observable();
}

var ProjectVM = function () {
    var self = this;
    self.IsFinal = ko.observable(false);
    self.IsInEditMode = ko.observable(false);

    self.projectInfo = new ProjectKOVM();

    self.pro_Tran_WorkCode = ko.observableArray([]);
    self.pro_Tran_WorkCode.push(new workCode(90));

    self.pro_Tran_ScopeOfWork = ko.observableArray([]);
    self.pro_Tran_ScopeOfWork.push(new scopeOfWork());

    self.pro_Tran_NIT = ko.observableArray([]);
    self.proTranOldNit = ko.observableArray([]);
    self.duplicateNITs = ko.observableArray([]);
    self.pro_Tran_Project = ko.observable(new ContractorTranProject());
    self.contractorDetails = ko.observable(new Contractor());

    self.contractorRateDiff = ko.observable();
    self.ContractorRateText = ko.observable();

    self.villageSectorValues = ko.observableArray([]);
    self.textForRadio = ko.observable();

    self.pro_tran_ScopeOfWork_Deleted = ko.observableArray([]);
    self.pro_tran_WorkCode_Deleted = ko.observableArray([]);

    self.projectImageVM = ko.observableArray([]);
    self.projectImageGet = ko.observableArray([]);
    self.projectMilestone = ko.observableArray([]);
    self.ExtendedApprovedImageGet = ko.observableArray([]);
    self.OverviewData = ko.observableArray([]);

    self.contractorImageGet = ko.observableArray([]);
    self.tenderImageGet = ko.observableArray([]);
    self.ExtendedApprovedImageGet = ko.observableArray([]);
    self.BOQImageGet = ko.observableArray([]);
    self.pro_VillSector = ko.observable();

    self.pro_categoryName = function () {
        var categoryName = null;
        $.each(self.projectInfo.ProjectCatList(), function (indx, item) {
            if (self.projectInfo.pro_Category() == item.Value()) {
                categoryName = item.Text();
                return false;
            }
        })
        return categoryName;
    }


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

    self.pro_FinancYear = function () {
        var finYear = null;
        $.each(self.projectInfo.FinancialYearList(), function (indx, item) {
            if (self.projectInfo.pro_FinancialYear() == item.Value()) {
                finYear = item.Text();
                return false;
            }
        })
        return finYear;
    }

    self.pro_juniorEng = function () {
        var juniorEng = null;
        $.each(self.projectInfo.ProjectJuniorErList(), function (indx, item) {
            if (self.projectInfo.ProjectJuniorEr() == item.Value()) {
                juniorEng = item.Text();
                return false;
            }
        })
        return juniorEng;
    }

    self.pro_AssistEng = function () {
        var AssistEng = null;
        $.each(self.projectInfo.ProjectAsstErList(), function (indx, item) {
            if (self.projectInfo.ProjectAsstEr() == item.Value()) {
                AssistEng = item.Text();
                return false;
            }
        })
        return AssistEng;
    }

    self.pro_ProjectEng = function () {
        var ProjectEng = null;
        $.each(self.projectInfo.ProjectErList(), function (indx, item) {
            if (self.projectInfo.ProjectEr() == item.Value()) {
                ProjectEng = item.Text();
                return false;
            }
        })
        return ProjectEng;
    }


    self.pro_VariationAmt = function () {
        var VariationAmt = null;
        $.each(self.projectInfo.ProjectVariationApprovedByList(), function (indx, item) {
            if (self.projectInfo.pro_Variation_Approved_By() == item.Value()) {
                VariationAmt = item.Text();
                return false;
            }
        })
        return VariationAmt;
    }

    self.projectRisks = ko.observableArray([]);
    self.projectTasks = ko.observableArray([]);
    self.InvoiceDetailsList = ko.observableArray([]);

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

    self.loadProjectTypeList = function () {
        var aa = 'ProjectType';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            //            data: JSON.stringify({ masterDataType: "Category"}),
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectTypeList);
            }
        });
    }
    self.loadProjectTypeList();

    self.loadProjectCatList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            //            data: JSON.stringify({ masterDataType: "Category"}),
            url: APIUrl + 'Project/GetPMSCategory',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectCatList);
            }
        });
    }
    self.loadProjectCatList();

    self.loadProjectSubCatList = function () {
        var aa = 'Sub_Category';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectSubCatList);
            }
        });
    }
    self.loadProjectSubCatList();

    self.loadEngineeringDepartmentList = function () {
        var aa = 'EngineeringDepartment';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.EngineeringDepartmentList);
            }
        });
    }
    self.projectInfo.EngineeringDepartment.subscribe(function (data) {
        $.each(self.projectInfo.EngineeringDepartmentList(), function (index, val) {
            if (val.Value() == parseInt(data)) {
                self.projectInfo.EngineeringDepartmentName(val.Text());
                return false;
            }
        })
    })

    self.loadEngineeringDepartmentList();

    self.loadProjectDrivenList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectDrivenList);
            }
        });
    }
    self.loadProjectDrivenList();

    self.loadProjectVariationApprovedByList = function () {
        var aa = 'Variation_Approved_By';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectVariationApprovedByList);
            }
        });
    }
    self.loadProjectVariationApprovedByList();

    self.loadProjectCMEList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectCMEList);
            }
        });
    }
    self.loadProjectCMEList();

    self.loadProjectErList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectErList);
            }
        });
    }
    self.loadProjectErList();

    self.loadProjectAsstErList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectAsstErList);
            }
        });
    }
    self.loadProjectAsstErList();

    self.loadProjectJuniorErList = function () {
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ProjectJuniorErList);
            }
        });
    }
    self.loadProjectJuniorErList();

    //Contractor Tab
    self.loadContractorName = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetContractors',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.ContractorList);
            }
        });
    }
    self.loadContractorName();

    self.loadProjectFinancialYear = function () {

        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + 'Project_FinYear',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectInfo.FinancialYearList);
            }
        });
    }
    self.loadProjectFinancialYear();

    self.loadVillages_Sectors = function (data) {
        var radioText = 'Village Name';
        var value = 'Project_Village';
        if (data != true) { value = 'Project_Sector'; radioText = 'Sector'; }
        self.textForRadio(radioText);

        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetAllVillages',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.villageSectorValues);
            }
        });
    }

    self.projectInfo.pro_Is_Village.subscribe(function (newVal) {
        self.loadVillages_Sectors(newVal);
    });

    self.loadVillages_Sectors(true);

    self.pro_Tran_Project().TranPro_con_ContractorId.subscribe(function (conId) {

        ko.utils.arrayFirst(self.projectInfo.ContractorList(),
            function (item) {
                if (item.PartyId() == conId) {

                    self.contractorDetails(item);
                    self.pro_Tran_Project().TranPro_con_ContractorId(conId);
                    // return item;
                }
            });
    })

    self.btnCancel = function () {
        history.back(-1);
    }

    self.NegotiationRateModalData = ko.observable(new NegotiationRateModal());
    self.GetNegotiation = function (projectId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'project/GetContractorpro_Tran_ProjectDataByProjectId?projectId=' + projectId,
            success: function (response) {
                if (response != null) {
                    ko.mapping.fromJS(response, {}, self.NegotiationRateModalData());
                }
                $("#loader").hide();
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                $("#loader").hide();
            }
        });
    }

    self.GetData = function (projectId) {
        $("#loader").show();
        var aa = 'Engineer';
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (responseMaster) {

                $.ajax({
                    type: "GET",
                    dataType: "Json",
                    url: APIUrl + 'project/GetViewAllProjectDetailsByProjectId?projectId=' + projectId,
                    beforeSend: function () {
                        $("#loader").show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (response) {
                        if (response.projectInfo != null) {
                            self.SectorVillageGet(response, responseMaster);


                            ko.mapping.fromJS(response.projectRiskVM, {}, self.projectRisks);
                            ko.mapping.fromJS(response.projectTaskVM, {}, self.projectTasks);

                            ko.mapping.fromJS(response.invoiceDetailVM, {}, self.InvoiceDetailsList);
                            self.GetNegotiation(projectId);


                            $.ajax({
                                type: "GET",
                                dataType: "json",
                                contentType: 'application/json; charset=UTF-8',
                                url: APIUrl + 'projectMilestone/FetchAllMilestonesById?projectId=' + projectId,
                                success: function (response) {
                                    ko.mapping.fromJS(response, {}, self.OverviewData);
                                },
                                error: function (textStatus, errorThrown) {
                                    $("#loader").hide();
                                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                                }
                            });

                            $.ajax({
                                type: "GET",
                                dataType: "Json",
                                url: APIUrl + 'projectMilestone/GetAllMilestoneWithTasksById/?projectId=' + projectId,
                                success: function (response) {
                                    ko.mapping.fromJS(response, {}, self.projectMilestone);
                                },
                                error: function (textStatus, errorThrown) {
                                }
                            });


                        } else {
                            alertify.error("This project has no milestone.").dismissOthers();
                            window.location.href = '/Project/Project/ManageProjects';
                        }

                        $("#loader").hide();
                    },
                    error: function (textStatus, errorThrown) {
                        alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                        $("#loader").hide();
                    }
                });
            }
        });
    }

    self.SectorVillageGet = function (response, responseMaster) {

        var radioText = 'Village Name';
        var value_VillageSector = 'Project_Village';
        var _url = APIUrl + 'General/GetAllVillages';
        if (response.projectInfo.pro_Is_Village != true) {
            radioText = 'Sector';
            _url = APIUrl + 'General/GetAllSectors';
        }
        self.textForRadio(radioText);
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: _url,
            success: function (sectorVillageResponse) {
                ko.mapping.fromJS(sectorVillageResponse, {}, self.villageSectorValues);

                ko.mapping.fromJS(responseMaster, {}, self.projectInfo.ProjectJuniorErList);
                ko.mapping.fromJS(response.pro_Tran_NIT, {}, self.proTranOldNit);

                ko.mapping.fromJS(response, {}, projectVM);

                var VillSector = [];

                if (projectVM.projectInfo.pro_Village_Sector_Id() != null && projectVM.projectInfo.pro_Village_Sector_Id().length > 0) {
                    var value = projectVM.projectInfo.pro_Village_Sector_Id().split(',');

                    $.each(value, function (index, val) {

                        $.each(self.villageSectorValues(), function (indx, item) {

                            if (val == item.Value()) {
                                VillSector.push(item.Text());
                                return false;
                            }
                        })
                    })
                    var value = VillSector.join(", ");
                    self.pro_VillSector(value);
                }

                if (projectVM.pro_Tran_Project().TranPro_Negotiation() == null)
                    projectVM.pro_Tran_Project().TranPro_Negotiation(false);

                if (projectVM.pro_Tran_WorkCode().length == 0) { projectVM.pro_Tran_WorkCode.push(new workCode(99)); }
                if (projectVM.pro_Tran_ScopeOfWork().length == 0) { projectVM.pro_Tran_ScopeOfWork.push(new scopeOfWork()); }
                addImageArray();

            }
        });
    }

    self.ChangeValueOfID = function () {
        self.projectInfo.pro_Village_Sector_Id(null);
    }
}
ko.observableArray.fn.pushAll = function (valuesToPush) {
    var underlyingArray = this();
    this.valueWillMutate();
    ko.utils.arrayPushAll(underlyingArray, valuesToPush);
    this.valueHasMutated();
    return this;
};

function addImageArray() {

    if (projectVM.projectImageVM().length > 0) {

        ko.utils.arrayForEach(projectVM.projectImageVM(), function (data) {

            if (data.proImage_Type() == projectImage) {
                var unmapped = ko.mapping.toJS(data);// unmapped object form old array 
                var objimageOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                projectVM.projectImageGet.push(objimageOld);
            }

            if (data.proImage_Type() == contractorImage) {
                var unmapped = ko.mapping.toJS(data);// unmapped object form old array 
                var objimageOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                projectVM.contractorImageGet.removeAll();
                projectVM.contractorImageGet.push(objimageOld);
            }

            if (data.proImage_Type() == tenderImage) {
                var unmapped = ko.mapping.toJS(data);// unmapped object form old array 
                var objimageOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                projectVM.tenderImageGet.push(objimageOld);
            }

            if (data.proImage_Type() == extAppDocImage) {
                var unmapped = ko.mapping.toJS(data);// unmapped object form old array 
                var objimageOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object

                projectVM.ExtendedApprovedImageGet.push(objimageOld);
            }

            if (data.proImage_Type() == BOQAppDocImage) {
                var unmapped = ko.mapping.toJS(data);// unmapped object form old array 
                var objimageOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object

                projectVM.BOQImageGet.push(objimageOld);
            } 

        });

        projectVM.projectImageVM.removeAll();
    }
}







