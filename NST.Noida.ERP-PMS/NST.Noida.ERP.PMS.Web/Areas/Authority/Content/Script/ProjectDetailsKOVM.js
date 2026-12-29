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
    self.BondAmount = ko.observable();
    self.GSTAmount = ko.observable();
    self.TotalBondAmount = ko.observable();
    self.RevisedBondAmount = ko.observable();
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
    self.NIT_Amount = ko.observable();
    self.NIT_SanctionDate = ko.observable();
    self.NIT_ApprovalDate = ko.observable();
    self.NIT_MemberI = ko.observable();
    self.NIT_MemberII = ko.observable();
    self.NIT_MemberIII = ko.observable();
    self.NIT_MemberIV = ko.observable();
    self.NIT_MemberV = ko.observable();
    self.Closure_Date = ko.observable(new Date());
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
    self.ApproverStatusId = ko.observable();
    self.ApproverRemarks = ko.observable();
    self.IsFinalBillPaid = ko.observable();
    self.IsSecurityRefunded = ko.observable();
    self.IsWithheldRefunded = ko.observable();
    self.CBReferenceCode = ko.observable();
    //self.CBReferenceCode = ko.pureComputed({
    //    read: function () {
    //        var _fy = (self.FinancialYearCode() == undefined || self.FinancialYearCode() == "") ? "" : self.FinancialYearCode();
    //        var _dvc = (self.DivisionCode() == undefined || self.DivisionCode() == "") ? "" : self.DivisionCode();
    //        var _officer = (self.SanctionBy() == undefined || self.SanctionBy() == "") ? "" : self.SanctionBy();
    //        var _cbno = (self.CBRefNo() == undefined || self.CBRefNo() == "") ? "" : self.CBRefNo();
    //        var val = _cbno + "/" + _officer + "/" + _dvc + "/" + _fy

    //        return val;
    //    },
    //    write: function (value) {
    //    },
    //    owner: this
    //});
    self.GISRefId = ko.observable();
    self.GISRefCode = ko.observable();
    self.GISurl = ko.observable();
    self.CBRefNo = ko.observable();
    self.SanctionBy = ko.observable();
    self.SanctionOfficer = ko.observable();

    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    self.Division = ko.observable();
    self.Department = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.ProjectStatus = ko.observable();
    self.ProjectType = ko.observable();
    self.ProjectApprover = ko.observable();
    self.ApproverStatus = ko.observable();
    self.ProjectAwardType = ko.observable();

    self.ActionType = ko.observable();
    self.ReturnType = ko.observable();
    self.FilterType = ko.observable();
    self.UserRefId = ko.observable();

    self.VariationAmount = ko.observable();
    self.Project_Milestone = ko.observable();

    self.DivisionCode = ko.observable();
};

var VariationPrototype = function () {
    var self = this;
    self.VariationId = ko.observable();
    self.ProjectId = ko.observable();
    self.VariationTypeId = ko.observable();
    self.Description = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.VariationAmount = ko.observable();
    self.InitiationDate = ko.observable();
    self.VariationDate = ko.observable();
    self.ApproverId = ko.observable();
    self.ApprovalDate = ko.observable();
    self.IsApproved = ko.observable();
    self.ApproverI = ko.observable();
    self.ApproverII = ko.observable();
    self.ApproverIII = ko.observable();
    self.ApproverIV = ko.observable();
    self.ApproverV = ko.observable();
    self.Remarks = ko.observable();
    self.UDF1 = ko.observable();
    self.UDF2 = ko.observable();
    self.UDF3 = ko.observable();
    self.UDF4 = ko.observable();
    self.UDF5 = ko.observable();
    self.IsActive = ko.observable();
    self.StatusId = ko.observable();
    self.CreatedDate = ko.observable();
    self.CreatedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.ModifiedBy = ko.observable();

    self.VariationType = ko.observable();
    self.ActionType = ko.observable();
};

var PartyPrototype = function () {
    var self = this;
    self.PartyId = ko.observable();
    self.PartyName = ko.observable();
    self.IsActive = ko.observable();
    self.PartyTypeId = ko.observable();
    self.BankName = ko.observable();
    self.BranchAddress = ko.observable();
    self.IFSC = ko.observable();
    self.AccountNo = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.GSTNo = ko.observable();
    self.PAN = ko.observable();
    self.PermanentAddress = ko.observable();
    self.CorrespondAddress = ko.observable();
    self.AuthorizedSignatory = ko.observable();
    self.PartyCode = ko.observable();
};

var DocumentPrototype = function () {
    var self = this;
    self.ProjectDocumentPath = ko.observable();
    self.BOQDocumentPath = ko.observable();
    self.TenderDocumentPath = ko.observable();
    self.ExtensionDocumentPath = ko.observable();
    self.BondDocumentPath = ko.observable();
    self.NITDocumentPath = ko.observable();
};

var MilestonePrototype = function () {
    var self = this;
    self.mil_Id = ko.observable();
    self.mil_Name = ko.observable();
    self.mil_StartDate = ko.observable();
    self.mil_EndDate = ko.observable();
    self.mil_TotalWorkPercentage = ko.observable();
    self.mil_InspectedDate = ko.observable();
    self.mil_InspectedBy = ko.observable();
    self.mil_Remarks = ko.observable();
    self.mil_pro_ProjectId = ko.observable();
    self.mil_SytemCreatedDate = ko.observable();
    self.mil_LastModifiedDate = ko.observable();
    self.mil_AddedBy = ko.observable();
    self.mil_UpdatedBy = ko.observable();
    self.mil_IsActive = ko.observable();
    self.mil_InspectedStatus = ko.observable();
    self.mil_CompletionPercentage = ko.observable();
    self.mil_ActualWorkPercentage = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TentativeFileName = ko.observable();
    self.NewCB_TenderAmount = ko.observable();
    self.NewCBAmount = ko.observable();
    self.AboveBelowCBAmt = ko.observable();
    self.WorkPercentAfterVariation = ko.observable();
    self.mil_OriginalWorkAmt = ko.observable();

    self.ProjectTaskList = ko.observable();
};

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
    self.tas_InspectedBy = ko.observable();
    self.tas_InspectionDate = ko.observable();
    self.tas_Remarks = ko.observable();
    self.tas_Completion = ko.observable();
};

var GISPrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ProjectId = ko.observable();
    self.GISKey = ko.observable();
    self.GISPassword = ko.observable();
    self.Description = ko.observable();
    self.EntryDate = ko.observable();
    self.Longitude = ko.observable();
    self.Latitude = ko.observable();
    self.Altitude = ko.observable();
    self.StartingPoint = ko.observable();
    self.EndingPoint = ko.observable();
    self.GISUrl = ko.observable();
    self.RefUrl = ko.observable();
    self.StatusId = ko.observable();
    self.IsActive = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApprovalDate = ko.observable();
    self.IsApproved = ko.observable();
    self.ApproverRemark = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.UDF01 = ko.observable();
    self.UDF02 = ko.observable();
    self.UDF03 = ko.observable();
    self.UDF04 = ko.observable();
    self.UDF05 = ko.observable();
    self.UDF06 = ko.observable();
    self.UDF07 = ko.observable();
    self.UDF08 = ko.observable();
    self.UDF09 = ko.observable();
    self.UDF10 = ko.observable();
};

var ProjectInfoVVM = function () {
    var self = this;

    self.ProjectVM = ko.observable(new ProjectInformationPrototype());
    self.PartyVM = ko.observable(new PartyPrototype());
    self.DocumentVM = ko.observable(new DocumentPrototype());
    self.VariationVM = ko.observable(new VariationPrototype());
    self.MilestoneVM = ko.observable(new MilestonePrototype());
    self.TaskVM = ko.observable(new TaskPrototype());
    self.GISVM = ko.observable(new GISPrototype());

    self.ProjectMilestonesKendoGridData = ko.observableArray([]);
    self.ProjectVariationsKendoGridData = ko.observableArray([]);

    self.SpecialProjectDropDownList = ko.observableArray([
        { Text: "Yes", Value: true },
        { Text: "No", Value: false }
    ]);

    self.ProjectStatusOptionDropDownList = ko.observableArray([
        { Text: "APPROVED", Value: 1 },
        { Text: "REJECTED", Value: 2 }
    ]);

    self.StatusDropDownList = ko.observableArray([
        { 'Text': 'ACTIVE', 'Value': 1 },
        { 'Text': 'COMPLETED', 'Value': 5 },
        { 'Text': 'ON HOLD', 'Value': 6 },
        { 'Text': 'CLOSED', 'Value': 3 }
    ]);

    self.VariationTypeDropDownList = ko.observableArray([
        { 'Text': 'ENTITY VARIATION', 'Id': 1 },
        { 'Text': 'FINAL VARIATION', 'Id': 2 }
    ]);

    self.ApproverStatusDropDownList = ko.observableArray([
        { 'Text': 'APPROVED', 'Value': 1 },
        { 'Text': 'CANCELLED', 'Value': 3 },
        { 'Text': 'REJECTED', 'Value': 4 },
        { 'Text': 'OBJECTION', 'Value': 5 }
    ]);

    self.SanctionOfficerDropDownList = ko.observableArray(
        [
            { Text: "SENIOR MANAGER", Value: 'SM' },
            { Text: "ASST. GENERAL MANAGER", Value: 'AGM' },
            { Text: "DEPUTY GENERAL MANAGER", Value: 'DGM' },
            { Text: "GENERAL MANAGER", Value: 'GM' },
            { Text: "DIRECTOR", Value: 'D' },
            { Text: "DEPUTY DIRECTOR", Value: 'DD' },
            { Text: "ASST. DIRECTOR", Value: 'AD' },
            { Text: "SPO", Value: 'SPO' },
            { Text: "OSD", Value: 'OSD' },
            { Text: "DCEO", Value: 'DCEO' },
            { Text: "ACEO", Value: 'ACEO' },
            { Text: "CEO", Value: 'CEO' }
        ]
    );

    self.IsTEDocumentUploaded = ko.observable(false);
    self.ActivePage = ko.observable();
    self.ApproverStatusId = ko.observable();
    self.UserRefId = ko.observable();

    self.InitializeProjectViewPage = function (_projectId) {
        self.ActivePage("ViewProject");

        self.GetProjectInformationById(_projectId);
    };

    self.CancelSaveAction = function () {
        history.back(-1);
        //window.location.href = "/Authority/Project/Manage";
    };
    
    self.SubmitProjectDetail = function () {
        var _projectId = self.ProjectVM().ProjectId();
        if (_projectId != undefined && _projectId != "" && _projectId != null && parseInt(_projectId) > 0) {
            var _Isvalid = $("#submission-form-container").validationEngine("validate", { validateNonVisibleFields: true });
            if (_Isvalid) {
                self.ProjectVM().ActionType("SUBMIT");
                self.SaveProjectInformationDetail();
            }
        }
        else {
            alertify.error("Please save project information early.");
        }
    };

    self.SaveProjectStatusDetail = function () {
        var _Isvalid = $("#submission-form-container").validationEngine("validate", { validateNonVisibleFields: true });
        if (_Isvalid) {
            self.ProjectVM().ActionType("PROJECTSTATUS");
            self.SaveProjectInformationDetail();
        }
    };

    self.RejectProjectInformation = function () {
        //self.ProjectVM().ProjectStatusId(4);
        self.ProjectVM().ApproverStatusId(4);
        var remk = (self.ProjectVM().ProjectRemarks() != undefined && self.ProjectVM().ProjectRemarks() != "") ? self.ProjectVM().ProjectRemarks() : "REJECTED";
        self.ProjectVM().ProjectRemarks(remk);
        self.ProjectVM().ActionType("PROJECTSTATUS");
        self.SaveProjectInformationDetail();
    };

    self.ApproveProjectInformation = function () {
        //self.ProjectVM().ProjectStatusId(1);
        self.ProjectVM().ApproverStatusId(1);
        var remk = (self.ProjectVM().ProjectRemarks() != undefined && self.ProjectVM().ProjectRemarks() != "") ? self.ProjectVM().ProjectRemarks() : "APPROVED";
        self.ProjectVM().ProjectRemarks(remk);
        self.ProjectVM().ActionType("PROJECTSTATUS");
        self.SaveProjectInformationDetail();
    };

    self.SubmitApproverAction = function () {
        var _statusId = self.ApproverStatusId();
        var _remarks = self.ProjectVM().ApproverRemarks();
        if (_statusId == undefined || _statusId == "") {
            alertify.error("Please select Approver status");
            return false;
        }
        else if (_remarks == undefined || _remarks == "") {
            alertify.error("Please select Approver remarks");
            return false;
        }
        else {
            self.ProjectVM().ApproverStatusId(_statusId);
            self.ProjectVM().ActionType("PROJECTSTATUS");
            self.SaveProjectInformationDetail();
        }
    };

    self.SaveProjectInformationDetail = function () {
        $("loader").show();
        $.ajax({
            url: "/Authority/Project/SaveProjectInformation",
            type: "post",
            data: ko.toJSON(self.ProjectVM),
            contentType: "application/json",
            success: function (response) {
                var msg = self.ProjectVM().ActionType() == "PROJECTINFORMATION" ? "Project Info" : (self.ProjectVM().ActionType() == "CONTRACTBOND" ? "Contract Bond Info" : (self.ProjectVM().ActionType() == "PROJECTCLOSURE" ? "Closure Info" : (self.ProjectVM().ActionType() == "SUBMIT" ? "Project Submitted" : "Project Info ")));
                if (response.ProjectId > 0) {
                    if (self.ProjectVM().ActionType() != "PROJECTSTATUS") {
                        _pvvm.ProjectVM().ProjectId(response.ProjectId);
                    }

                    alertify.success(msg + " saved successfully.");
                    $("#loader").hide();
                }
                else {
                    if (response.ReturnType == "EXIST") {
                        alertify.error("Project already exist.");
                        $("#loader").hide();
                    }
                    else {
                        alertify.error("Provider failed to save data. Try again later..");
                        $("#loader").hide();
                    }
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alertify.error("Network Error! Try again later...");
                $("#loader").hide();
            }
        });
    };

    self.GetProjectInformationById = function (projectId) {
        if (projectId != undefined && parseInt(projectId) > 0) {
            $.ajax({
                type: "GET",
                cache: false,
                dataType: "Json",
                url: '/Authority/Project/GetProjectInformationDetailById?ProjectId=' + parseInt(projectId),
                beforeSend: function () { $("#loader").show(); },
                complete: function () { $("#loader").hide(); },
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.ProjectVM);
                    self.GetPartyDetailByPartyId(response.PartyId);

                    self.GetProjectMilestoneListData();
                    self.GetProjectVariationListData();
                    self.GetUploadedProjectDocument(response.ProjectId);
                    self.GetProjectGISDetail();

                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    $("#loader").hide();
                }
            });
        }
        else {
                 //to do
        }
    };

    self.GetPartyDetailByPartyId = function (partyId) {
        if (partyId != undefined && parseInt(partyId) > 0) {
            $.ajax({
                type: "GET",
                cache: false,
                dataType: "Json",
                //url: '/Authority/Project/GetContractorListAsDataSource?PartyId=' + parseInt(partyId),
                url: '/Authority/Project/GetPartyDetailById?PartyId=' + parseInt(partyId),
                beforeSend: function () { $("#loader").show(); },
                complete: function () { $("#loader").hide(); },
                success: function (response) {
                    //ko.mapping.fromJS(response.Data[0], {}, self.PartyVM);
                    ko.mapping.fromJS(response, {}, self.PartyVM);
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    $("#loader").hide();
                }
            });
        }
        else {
                   //to do
        }
    };


    self.GetProjectMilestoneListData = function (projectId) {
        var _projectId = self.ProjectVM().ProjectId();
        if (_projectId != undefined && _projectId != '' && _projectId > 0) {
            $("#loader").show();
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Project/GetProjectMilestoneListAsDataSource/?mil_pro_ProjectId=' + _projectId,
                beforeSend: function () { $("#loader").show(); },
                complete: function () { $("#loader").hide(); },
                success: function (response) {
                    ko.mapping.fromJS(response.Data, {}, self.ProjectMilestonesKendoGridData);
                    $("#loader").hide();
                },
                error: function (textStatus, errorThrown) {
                    //alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    $("#loader").hide();
                }
            });
        }
    };

    self.GetProjectGISDetail = function (projectId) {
        var _projectId = self.ProjectVM().ProjectId();
        if (_projectId != undefined && _projectId != '' && _projectId > 0) {
            $("#loader").show();
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Project/GetProjectGISDetailByProjectId/?ProjectId=' + _projectId,
                beforeSend: function () { $("#loader").show(); },
                complete: function () { $("#loader").hide(); },
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.GISVM);
                    $("#loader").hide();
                },
                error: function (textStatus, errorThrown) {
                    //alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    $("#loader").hide();
                }
            });
        }
    };

    self.GetProjectVariationListData = function (projectId) {
        var _projectId = self.ProjectVM().ProjectId();
        if (_projectId != undefined && _projectId != '' && _projectId > 0) {
            $("#loader").show();
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Project/GetProjectVariationAsDataSource/?ProjectId=' + _projectId,
                beforeSend: function () { $("#loader").show(); },
                complete: function () { $("#loader").hide(); },
                success: function (response) {
                    ko.mapping.fromJS(response.Data, {}, self.ProjectVariationsKendoGridData);
                    $("#loader").hide();
                },
                error: function (textStatus, errorThrown) {
                    //alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    $("#loader").hide();
                }
            });
        }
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
                        var pdoc = response.Data.find(f => f.FileType == "Project");
                        if (pdoc != null && pdoc != undefined) {
                            self.DocumentVM().ProjectDocumentPath(pdoc.FilePath);
                        }
                        var boqdoc = response.Data.find(f => f.FileType == "BOQ");
                        if (boqdoc != null && boqdoc != undefined) {
                            self.DocumentVM().BOQDocumentPath(boqdoc.FilePath);
                        }
                        var tdoc = response.Data.find(f => f.FileType == "Tender");
                        if (tdoc != null && tdoc != undefined) {
                            self.DocumentVM().TenderDocumentPath(tdoc.FilePath);
                        }
                        var etdoc = response.Data.find(f => f.FileType == "Extension");
                        if (etdoc != null && etdoc != undefined) {
                            self.DocumentVM().ExtensionDocumentPath(etdoc.FilePath);
                        }
                        var cbdoc = response.Data.find(f => f.FileType == "Contractor");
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
    };
}