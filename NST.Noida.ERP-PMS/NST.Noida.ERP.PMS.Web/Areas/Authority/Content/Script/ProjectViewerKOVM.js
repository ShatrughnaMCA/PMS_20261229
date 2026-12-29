var ProjectInfoPrototype = function () {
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

    self.ApprovedFlag = ko.observable();
    self.ApprovedBy = ko.observable();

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

    //self.ProjectTypeList = ko.observableArray([]);
    //self.ProjectCatList = ko.observableArray([]);
    //self.ProjectSubCatList = ko.observableArray([]);
    //self.DepartmentList = ko.observableArray([]);
    //self.DurationList = ko.observableArray([]);
    //self.EngineeringDepartmentList = ko.observableArray([]);
    //self.ProjectErList = ko.observableArray([]);
    //self.ProjectAsstErList = ko.observableArray([]);
    //self.ProjectJuniorErList = ko.observableArray([]);
    //self.ProjectCMEList = ko.observableArray([]);
    //self.ProjectDrivenList = ko.observableArray([]);
    //self.ContractorList = ko.observableArray([]);
    //self.FinancialYearList = ko.observableArray([]);// Financial Year Dropdown    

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

    self.WorkCircleCode = ko.observable();
    self.WorkCircleName = ko.observable();
    self.WorkCode = ko.observable();
    self.Address = ko.observable();

    //Added on 25 April 2019
    self.BOQAmount = ko.observable();
    self.CessRate = ko.observable();
    self.pro_JustificationRate = ko.observable();
    self.pro_VendorName = ko.observable();
    self.pro_Nit_Rate = ko.observable();

    self.pro_EstimatedCostNegotiated = ko.observable();

    self.ProjectType = ko.observable();
    self.UserRefId = ko.observable();
}

var ContractBondPrototype = function () {
    var self = this;
    self.TranPro_Id = ko.observable();
    self.TranPro_pro_ProjectId = ko.observable();
    self.TranPro_con_ContractorId = ko.observable();
    self.TranPro_CBNumber = ko.observable();
    self.TranPro_ContractorRate = ko.observable();
    self.TranPro_Variance = ko.observable();
    self.TranPro_Negotiation = ko.observable(false);
    self.TranPro_NegotiationRate = ko.observable();
    self.TranPro_NegotiationInitiatedDate = ko.observable();
    self.TranPro_DocumentReference = ko.observable();
    self.TranPro_TANNumber = ko.observable();
    self.TranPro_EMD = ko.observable();
    self.TranPro_TransactionNumber = ko.observable();
    self.TranPro_DepositDate = ko.observable('');
    self.TranPro_AccountsPartyUniqueID = ko.observable();
    self.TranPro_ContractorBondAmount = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.Negotiation_InitiationDate = ko.observable();

    self.NITApproveCommitteeFirstMember = ko.observable();
    self.NITApproveCommitteeSecondMember = ko.observable();
    self.NITApproveCommitteeThirdMember = ko.observable();
    self.NITApproveCommitteeFourthMember = ko.observable();
    self.NITApproveCommitteeFifthMember = ko.observable();

    self.pro_ProjectId = ko.observable();
    self.pro_Nit_Approval_Date = ko.observable();
    self.pro_JustificationRate = ko.observable(0);
    //self.ApprovedBy = ko.observable();
    //self.ApproveDate = ko.observable();
    //self.ApprovedFlag = ko.observable();
    //self.Remark = ko.observable();
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);
    self.TenderAmount = ko.observable();

    self.pro_Nit_Rate = ko.observable(0);
    self.BOQAmount = ko.observable(0);
    self.CessRate = ko.observable(0);
    self.pro_VendorName = ko.observable();

    self.pro_Nit_Amount = ko.pureComputed({

        read: function () {
            //var val = ((parseFloat(self.BOQAmount()) * (parseFloat(self.CessRate()) / 100)) + parseFloat(self.BOQAmount()));
            var val = (parseFloat(self.CessRate()) + parseFloat(self.BOQAmount()));
            if (isNaN(val))
                val = 0;
            return val.toFixed(2);
        },
        write: function (value) {
        },
        owner: this
    });

    self.pro_Nit_BelowAbove = ko.pureComputed({
        read: function () {
            var val = (((parseFloat(self.TenderAmount()) - parseFloat(self.pro_Nit_Amount())) / parseFloat(self.pro_Nit_Amount())) * 100);
            if (isNaN(val) || !isFinite(val)) // 21 Jan 2020 // || self.CessRate() == undefined || self.CessRate() == "" || val == Infinity)
                val = 0;
            return val.toFixed(2);
        },
        write: function (value) {
        },
        owner: this
    });

    self.pro_Justification_Amount = ko.observable();

    self.pro_Justification_BelowAbove = ko.observable();

    self.pro_Name = ko.observable();
}

var ContractorPrototype = function () {
    var self = this;
    self.PartyId = ko.observable();
    self.PartyName = ko.observable();
    self.IsActive = ko.observable();
    self.PartyTypeId = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.IFSCode = ko.observable();
    self.PartyAcno = ko.observable();
    self.MobileNo = ko.observable();
    self.EmailId = ko.observable();
    self.GSTNo = ko.observable();
    self.PanNo = ko.observable();
    self.PartyAddress = ko.observable();
    self.CorrespondenceAddress = ko.observable();
    self.AuthorizedSignatory = ko.observable();
    self.PartyCode = ko.observable();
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

var DocumentPrototype = function () {
    var self = this;
    self.ProjectDocumentPath = ko.observable();
    self.BOQDocumentPath = ko.observable();
    self.TenderDocumentPath = ko.observable();
    self.ExtensionDocumentPath = ko.observable();
    self.BondDocumentPath = ko.observable();
    self.NITDocumentPath = ko.observable();
}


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

var ProjectDetailVVM = function () {
    var self = this;
    self.ProjectInfoVM = ko.observable(new ProjectInfoPrototype());
    self.ContractBondVM = ko.observable(new ContractBondPrototype());
    self.ContractorVM = ko.observable(new ContractorPrototype());
    self.DocumentVM = ko.observable(new DocumentPrototype());

    self.MilestoneKendoGridData = ko.observableArray([]);
    self.PaymentKendoGridData = ko.observableArray([]);

    self.IsFinal = ko.observable(false);
    self.IsInEditMode = ko.observable(false);

    self.projectInfo = new ProjectInfoPrototype();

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
   
    self.ExtendedApprovedImageGet = ko.observableArray([]);
    self.OverviewData = ko.observableArray([]);

    self.contractorImageGet = ko.observableArray([]);
    self.tenderImageGet = ko.observableArray([]);
    self.ExtendedApprovedImageGet = ko.observableArray([]);
    self.BOQImageGet = ko.observableArray([]);
    self.pro_VillSector = ko.observable();
    
    self.projectRisks = ko.observableArray([]);
    self.projectTasks = ko.observableArray([]);
    self.InvoiceDetailsList = ko.observableArray([]);
    
    //self.loadProjectTypeList = function () {
    //    var aa = 'ProjectType';
    //    $.ajax({
    //        type: "GET",
    //        dataType: "Json",
    //        contentType: 'application/json;',
    //        //            data: JSON.stringify({ masterDataType: "Category"}),
    //        url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + aa,
    //        success: function (response) {
    //            ko.mapping.fromJS(response, {}, self.projectInfo.ProjectTypeList);
    //        }
    //    });
    //}
    //self.loadProjectTypeList();
    

    //Contractor Tab
    self.BindContractorDetail = function (partyId) {
        if (partyId != undefined && partyId != "" && parseInt(partyId) > 0) {
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Project/GetContractorDetailById?id=' + parseInt(partyId),
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.ContractorVM);
                }
            });
        }
    }
    
    self.ContractBondVM().TranPro_con_ContractorId.subscribe(function (conId) {
        if (conId != "" && conId != undefined) {
            self.BindContractorDetail(conId);
        }
        else {
            self.ContractorVM(new ContractorPrototype());
        }
    });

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

    self.GetProjectDetailById = function (projectId) {
        if (projectId != '' && projectId != undefined && parseInt(projectId) > 0) {
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Project/GetProjectInfoDetailById?pro_ProjectId=' + parseInt(projectId),
                beforeSend: function () {
                    $("#loader").show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.ProjectInfoVM);
                    
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Network Error! Try again later....").dismissOthers();
                    $("#loader").hide();
                }
            });
        }
    }

    self.ProjectInfoVM().pro_ProjectId.subscribe(function (projectId) {
        if (projectId != "" && projectId != undefined && parseInt(projectId) > 0) {
            self.BindContractBondDetail(projectId);
            self.BindPaymentKendoGridData(projectId);
            self.BindProjectMilestone(projectId);
            self.GetUploadedProjectDocument(projectId);
        }
        else {
            self.ContractBondVM(new ContractBondPrototype());
            self.PaymentKendoGridData([]);
        }
    });

    self.BindContractBondDetail = function (projectId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetContractBondDetailByProjectId?TranPro_pro_ProjectId=' + projectId,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ContractBondVM);
            }
        });
    };

    self.GetUploadedProjectDocument = function (_projectId) {
        if (_projectId != undefined && _projectId != '' && _projectId > 0) {
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Project/GetProjectDocumentListAsDataSource/?ProjectId=' + _projectId,
                contentType: "application/json",
                beforeSend: function () {
                    $('#loader').show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                success: function (response) {
                    if (response != null && response.Data.length > 0) {
                        var pdoc = response.Data.find(f => f.FileType == "PROJECT");
                        if (pdoc != null && pdoc != undefined) {
                            self.DocumentVM().ProjectDocumentPath(pdoc.FilePath);
                        }
                        var boqdoc = response.Data.find(f => f.FileType == "BOQ");
                        if (boqdoc != null && boqdoc != undefined) {
                            self.DocumentVM().BOQDocumentPath(boqdoc.FilePath);
                        }
                        var tdoc = response.Data.find(f => f.FileType == "TENDER");
                        if (tdoc != null && tdoc != undefined) {
                            self.DocumentVM().TenderDocumentPath(tdoc.FilePath);
                        }
                        var etdoc = response.Data.find(f => f.FileType == "EXTENSION");
                        if (etdoc != null && etdoc != undefined) {
                            self.DocumentVM().ExtensionDocumentPath(etdoc.FilePath);
                        }
                        var cbdoc = response.Data.find(f => f.FileType == "CONTRACTBOND");
                        if (cbdoc != null && cbdoc != undefined) {
                            self.DocumentVM().BondDocumentPath(cbdoc.FilePath);
                        }
                        var ndoc = response.Data.find(f => f.FileType == "NIT");
                        if (ndoc != null && ndoc != undefined) {
                            self.DocumentVM().NITDocumentPath(ndoc.FilePath);
                        }
                    }

                    $("#loader").hide();
                },
                error: function (textStatus, errorThrown) {
                    $("#loader").hide();
                    alertify.error("Network Error! Try again later....").dismissOthers();
                }
            });
        }
    }

    self.BindPaymentKendoGridData = function (projectId) {
        if (projectId != "" && projectId != undefined && parseInt(projectId) > 0) {
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Report/GetChecklistReportAsDataSource?ProjectId=' + parseInt(projectId),
                success: function (response) {
                    ko.mapping.fromJS(response.Data, {}, self.PaymentKendoGridData);
                }
            });
        }
    };

    self.BindProjectMilestone = function (projectId) {
        if (projectId != '' && projectId != undefined && parseInt(projectId) > 0) {
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Project/GetMilestonesAsDataSource/?mil_pro_ProjectId=' + projectId,
                success: function (response) {
                    ko.mapping.fromJS(response.Data, {}, self.MilestoneKendoGridData);
                    //mil_pro_ProjectId
                },
                error: function (textStatus, errorThrown) {
                }
            });
        }
    };

    self.GetData = function (projectId) {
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
                    //self.SectorVillageGet(response, responseMaster);


                    ko.mapping.fromJS(response.projectRiskVM, {}, self.projectRisks);
                    ko.mapping.fromJS(response.projectTaskVM, {}, self.projectTasks);

                    //ko.mapping.fromJS(response.invoiceDetailVM, {}, self.InvoiceDetailsList);
                    //self.GetNegotiation(projectId);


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

    self.UpdateProjectInfoStatus = function () {
        $.ajax({
            url: "/Authority/Project/SaveProjectInfoStatusDetail",
            type: "post",
            data: ko.toJSON(self.ProjectInfoVM),
            contentType: "application/json",
            success: function (response) {
                if (response.ReturnType == "SUCCESS") {
                    alertify.alert('Project Info', 'Project updated successfully!', function () { window.location.href = "/Authority/Project/Manage"; });
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alertify.error("Provider failed to save data, try again later..");
                $("#loader").hide();
            }
        });
    }
}








