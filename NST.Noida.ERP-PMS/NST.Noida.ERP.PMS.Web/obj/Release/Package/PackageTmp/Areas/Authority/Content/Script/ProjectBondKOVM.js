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
    self.ProjectTypeCode = ko.observable();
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
    self.BondTypeId = ko.observable(1);
    self.BondType = ko.observable();
    self.BondTypeCode = ko.observable();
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

    self.BondTypeDropDownList = ko.observableArray(
        [
            { Text: "CONTRACT BOND", Value: 1, RefCode: "CB" },
            { Text: "WORK ORDER", Value: 2, RefCode: "WO" },
            { Text: "SUPPLY ORDER", Value: 3, RefCode: "SO" },
            { Text: "EOI", Value: 4, RefCode: "EOI" },
            { Text: "MOU", Value: 5, RefCode: "MOU" },
            { Text: "AMC", Value: 34, RefCode: "AMC" },
            { Text: "GEMS PORTAL", Value: 6, RefCode: "GEMS" }
        ]
    );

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

    self.InitializeNewProject = function () {
        self.ActivePage("NewProject");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindBondTypeDropDownList();
        self.BindJobNoDropDownList();

        
        self.BindWorkCodeDropDownList();
        self.BindProjectTypeDropDownList();
        self.BindAwardTypeDropDownList();
        self.BindPartyDropDownList();
        self.BindSanctionOfficerDropDownList();

        self.BindProjectApproverDropDownList();
        self.BindMilestoneInspectorDropDownList();
        self.BindMilestoneApproverDropDownList();
        self.BindVariationApproverDropDownList();
    };

    self.InitializeProjectEditPage = function (_projectId) {
        self.ActivePage("EditProject");

        self.GetProjectInformationById(_projectId);
        //self.GetProjectMilestoneListData();
    };

    self.InitializeProjectViewPage = function (_projectId) {
        self.ActivePage("ViewProject");

        self.GetProjectInformationById(_projectId);
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDropDownListBoundEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetFinancialYearDropDownAsDataSource'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Value", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.FinancialYearDropDownListBoundEvent = function (e) {
        //alert("FY");
        if (e.sender != undefined) {
            var _FY = e.sender.dataSource.data().find(x => x.IsActive == true);
            self.ProjectVM().FinancialYearCode(_FY.Text);
            jQuery("#FinancialYearDropDownList").data("kendoDropDownList").text(_FY.Text);
        }
        else {
                // to do
        }
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionId").kendoDropDownList({
            "change": self.DivisionDropDownListChangeEvent,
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
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascade": self.CascadeJobNo
        });
    };

    self.BindJobNoDropDownList = function () {
        jQuery("#JobNoDropDownList").kendoDropDownList({
            "change": self.JobNoDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetJobNoDropDownListAsDataSource?FilterType=Bond_Type'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascade": self.CascadeJobNo
        });
    };

    self.JobNoDropDownListChangeEvent = function (e) {
        if (e.sender._old !== "") {
            $.ajax({
                type: "GET",
                cache: false,
                dataType: "Json",
                url: '/Authority/Project/GetProjectEstimationForContractBondByJobNo?JobId=' + parseInt(e.sender._old),
                beforeSend: function () { $("#loader").show(); },
                complete: function () { $("#loader").hide(); },
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.ProjectVM);
                    jQuery("#ProjectTypeId").data("kendoDropDownList").text(response.ProjectType);
                    jQuery("#WorkCodeId").data("kendoDropDownList").text(response.WorkCode);
                    
                    if (response.SanctionBy != null && response.SanctionBy != undefined && response.SanctionBy != "") {
                        var _officer = self.SanctionOfficerDropDownList().find(x => x.Value == response.SanctionBy);
                        jQuery("#SanctionBy").data("kendoDropDownList").text(_officer.Text);
                    }
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    $("#loader").hide();
                }
            });                                                  
        }
        else {
            alertify.Message("Please select Job No..");
        }
    };

    self.BindBondTypeDropDownList = function () {
        jQuery("#BondTypeId").kendoDropDownList({
            //"change": self.JobNoDropDownListChangeEvent,
            "dataSource": {
                "data": self.BondTypeDropDownList()
            }, 
            "dataTextField": "Text", "dataValueField": "Value",
            "cascade": self.CascadeJobNo
        });
    };

    self.CascadeJobNo = function () {
        var region = jQuery("#DivisionId").data("kendoDropDownList");
        var category = jQuery("#BondTypeId").data("kendoDropDownList");
        var _JobNoDropDownList = jQuery("#JobNoDropDownList").data("kendoDropDownList");
        if (region.value() && category.value()) { //check if parents have value
            _JobNoDropDownList.enable(true); //enable the widget
            _JobNoDropDownList.dataSource.filter([ //filter the dataSource
                { field: "DivisionId", operator: "eq", value: parseInt(region.value()) },
                { field: "RefId", operator: "eq", value: parseInt(category.value()) }
            ]);
        } else {
            if (_JobNoDropDownList != undefined) {
                _JobNoDropDownList.value(""); //clear the value
                _JobNoDropDownList.enable(false); //disable the widget
            } 
        }
    };

    self.BindSanctionOfficerDropDownList = function () {
        jQuery("#SanctionBy").kendoDropDownList({
            "change": self.OfficerCodeDropDownListChangeEvent,
            "dataSource": {
                "data": self.SanctionOfficerDropDownList()
            },
            "dataTextField": "Text",
            "dataValueField": "Value",
            "filter": "contains",
            "optionLabel": "---select---"
        });
    };

    self.OfficerCodeDropDownListChangeEvent = function (e) {

    };

    self.DivisionDropDownListChangeEvent = function (e) {
        _divisionId = e.sender._old;
        if (_divisionId != undefined && _divisionId != '') {
            var dvzn = jQuery("#DivisionId").data("kendoDropDownList").dataSource.data().find(f => f.Id == _divisionId);
            self.ProjectVM().DepartmentId(dvzn.RefId);
            self.ProjectVM().DivisionCode(dvzn.RefCode);
        }
        else {
            self.ProjectVM().DepartmentId('');
            self.ProjectVM().DivisionCode('');
        }
    };

    self.BindWorkCodeDropDownList = function () {
        jQuery("#WorkCodeId").kendoDropDownList({
            "change": self.WorkCodeDropDownChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetWorkCodeIdAsDataSource'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "DivisionId",
            "cascadeFromField": "RefId"
        });
    };

    self.WorkCodeDropDownChangeEvent = function (e) {
        if (e.sender._old != undefined && e.sender._old != "") {
            var wc = jQuery("#WorkCodeId").data("kendoDropDownList").dataSource.data().find(f => f.Id == e.sender._old);
            self.ProjectVM().WorkCodeDescription(wc.RefName);
        }
        else {
            self.ProjectVM().WorkCodeDescription('');
        }
    };

    self.BindProjectTypeDropDownList = function () {
        jQuery("#ProjectTypeId").kendoDropDownList({
            "change" : self.ProjectTypeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetPMSConfigurationDataByTypeAsDataSource?FilterType=ProjectType'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.ProjectTypeChangeEvent = function (e) {
        if (e.sender._old !== undefined && e.sender._old !== "") {
            var _PT = jQuery("#ProjectTypeId").data("kendoDropDownList").dataSource.data().find(x => x.Id == e.sender._old);
            self.ProjectVM().ProjectTypeCode(_PT.RefCode);
        }
    };

    self.BindAwardTypeDropDownList = function () {
        jQuery("#ProjectAwardTypeId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetPMSConfigurationDataByTypeAsDataSource?FilterType=Work_Award_Through',
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindProjectStatusDropDownList = function () {
        jQuery("#ProjectStatusId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetPMSConfigurationDataByTypeAsDataSource?FilterType=Project_Status',
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindProjectApproverDropDownList = function () {
        jQuery("#ProjectApproverId").kendoDropDownList({
            "change": self.ProjectApproverDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetApproverListAsDataSource?RefId=107',
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "NameAndCode", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.ProjectApproverDropDownListChangeEvent = function (e) {
        if (e.sender._old != undefined && e.sender._old != "") {
            var ap = jQuery("#ProjectApproverId").data("kendoDropDownList").dataSource.data().find(f => f.Id == e.sender._old);
            self.ProjectVM().ProjectApprover(ap.RefName);
            //self.ProjectVM().ProjectApprover(wc.Text);
        }
        else {
            self.ProjectVM().ProjectApprover('');
        }
    };

    self.BindMilestoneApproverDropDownList = function () {
        jQuery("#Milestone_ApprovedBy").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetApproverListAsDataSource?RefId=107',
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "NameAndCode", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindMilestoneInspectorDropDownList = function () {
        jQuery("#Milestone_InspectedBy").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetApproverListAsDataSource?RefId=107',
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "NameAndCode", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindVariationApproverDropDownList = function () {
        jQuery("#Variation_ApproverId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetApproverListAsDataSource?RefId=107',
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "NameAndCode", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    }

    self.BindPartyDropDownList = function () {
        jQuery("#PartyId").kendoDropDownList({
            "change": self.PartyDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetContractorListAsDataSource'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            //"template": "<label>#=PartyName# [#=PartyCode#]</label>",
            "dataTextField": "PartyNameWithCode", "dataValueField": "PartyId", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.PartyDropDownListChangeEvent = function (e) {
        var _partyId = e.sender._old;
        if (_partyId != "" && _partyId != undefined) {
            var _party = e.sender.dataSource.data().find(x => x.PartyId == _partyId);
            if (self.ActivePage() == "EditProject") {
                var _newParty = new PartyPrototype();
                ko.mapping.fromJS(_party, {}, _newParty);
                self.PartyVM(_newParty);
            }
            else {
                ko.mapping.fromJS(_party, {}, self.PartyVM);
            }
        }
        else {
            self.PartyVM(new PartyPrototype());
        }
    };

    self.CancelSaveAction = function () {
        history.back(-1);
        //window.location.href = "/Authority/Project/Manage";
    };

    self.SaveProjectBasicInfo = function () {
        var _Isvalid = $("#project-info-container").validationEngine("validate", { validateNonVisibleFields: true });
        if (_Isvalid) {
            self.ProjectVM().ActionType("PROJECTINFORMATION");
            var _fycode = self.ProjectVM().FinancialYearCode();
            if (_fycode != undefined && _fycode != "" && _fycode != null) {
                var _startDate = self.ProjectVM().StartDate();
                var _endDate = self.ProjectVM().EndDate();
                var _tenderDate = self.ProjectVM().TenderDate();
                var _sanctionDate = self.ProjectVM().TenderSanctionDate();
                if (_startDate != undefined && _startDate != '' && _startDate != null && typeof (_startDate) == 'string') {
                    self.ProjectVM().StartDate(new Date(parseInt(_startDate.replace('/Date(', ''))));
                }
                if (_endDate != undefined && _endDate != '' && _endDate != null && typeof (_endDate) == 'string') {
                    self.ProjectVM().EndDate(new Date(parseInt(_endDate.replace('/Date(', ''))));
                }
                if (_tenderDate != undefined && _tenderDate != '' && _tenderDate != null && typeof (_tenderDate) == 'string') {
                    self.ProjectVM().TenderDate(new Date(parseInt(_tenderDate.replace('/Date(', ''))));
                }
                if (_sanctionDate != undefined && _sanctionDate != '' && _sanctionDate != null && typeof (_sanctionDate) == 'string') {
                    self.ProjectVM().TenderSanctionDate(new Date(parseInt(_sanctionDate.replace('/Date(', ''))));
                }

                self.SaveProjectInformationDetail();
            }
            else {
                alertify.error("Please select Financial Year.");
            }
        }
    }

    self.SaveContractBondDetail = function () {
        var _projectId = self.ProjectVM().ProjectId();
        if (_projectId != undefined && _projectId != "" && _projectId != null && parseInt(_projectId) > 0) {
            var _Isvalid = $("#contract-bond-container").validationEngine("validate", { validateNonVisibleFields: true });
            if (_Isvalid) {
                self.ProjectVM().ActionType("CONTRACTBOND");
                var _startDate = self.ProjectVM().NIT_ApprovalDate();
                var _endDate = self.ProjectVM().EMD_DepositDate();
                if (_startDate != undefined && _startDate != '' && _startDate != null && typeof (_startDate) == 'string') {
                    self.ProjectVM().NIT_ApprovalDate(new Date(parseInt(_startDate.replace('/Date(', ''))));
                }
                if (_endDate != undefined && _endDate != '' && _endDate != null && typeof (_endDate) == 'string') {
                    self.ProjectVM().EMD_DepositDate(new Date(parseInt(_endDate.replace('/Date(', ''))));
                }

                self.SaveProjectInformationDetail();
            }
        }
        else {
            alertify.error("Please save project information early.");
        }
    }

    self.SaveProjectGISDetail = function () {
        var _projectId = self.ProjectVM().ProjectId();
        if (_projectId != undefined && _projectId != "" && _projectId != null && parseInt(_projectId) > 0) {
            var _Isvalid = $("#gis-form-container").validationEngine("validate", { validateNonVisibleFields: true });
            if (_Isvalid) {
                self.ProjectVM().ActionType("PROJECTGIS");
                $.ajax({
                    url: "/Authority/Project/SaveProjectGISDetail",
                    type: "post",
                    data: ko.toJSON(self.GISVM),
                    contentType: "application/json",
                    beforeSend: function () { $('#loader').show(); },
                    complete: function () { $("#loader").hide(); },
                    success: function (response) {
                        var msg = "GIS: " + response.Message;
                        alertify.success(msg);
                        //self.GetProjectMilestoneListData();
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Network Error! Try again later...");
                        $("#loader").hide();
                    }
                });
                //self.SaveProjectInformationDetail();
            }
        }
        else {
            alertify.error("Please save project information early.");
        }
    }

    self.SaveProjectClosureDetail = function () {
        var _projectId = self.ProjectVM().ProjectId();
        if (_projectId != undefined && _projectId != "" && _projectId != null && parseInt(_projectId) > 0) {
            var _Isvalid = $("#closure-form-container").validationEngine("validate", { validateNonVisibleFields: true });
            if (_Isvalid) {
                self.ProjectVM().ActionType("PROJECTCLOSURE");
                var _cld = self.ProjectVM().Closure_Date();
                var cnd = self.ProjectVM().CompletionDate();
                var pcd = self.ProjectVM().Closure_PojectCompletionDate();
                if (_cld != undefined && _cld != '' && _cld != null && typeof (_cld) == 'string') {
                    self.ProjectVM().Closure_Date(new Date(parseInt(_cld.replace('/Date(', ''))));
                }
                if (cnd != undefined && cnd != '' && cnd != null && typeof (cnd) == 'string') {
                    self.ProjectVM().CompletionDate(new Date(parseInt(cnd.replace('/Date(', ''))));
                }
                if (pcd != undefined && pcd != '' && pcd != null && typeof (pcd) == 'string') {
                    self.ProjectVM().Closure_PojectCompletionDate(new Date(parseInt(pcd.replace('/Date(', ''))));
                }
                self.SaveProjectInformationDetail();
            }
        }
        else {
            alertify.error("Please save project information early.");
        }
    }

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
    }

    self.SaveProjectStatusDetail = function () {
        var _Isvalid = $("#submission-form-container").validationEngine("validate", { validateNonVisibleFields: true });
        if (_Isvalid) {
            self.ProjectVM().ActionType("PROJECTSTATUS");
            self.SaveProjectInformationDetail();
        }
    }

    self.RejectProjectInformation = function () {
        //self.ProjectVM().ProjectStatusId(4);
        self.ProjectVM().ApproverStatusId(4);
        var remk = (self.ProjectVM().ProjectRemarks() != undefined && self.ProjectVM().ProjectRemarks() != "") ? self.ProjectVM().ProjectRemarks() : "REJECTED";
        self.ProjectVM().ProjectRemarks(remk);
        self.ProjectVM().ActionType("PROJECTSTATUS");
        self.SaveProjectInformationDetail();
    }

    self.ApproveProjectInformation = function () {
        //self.ProjectVM().ProjectStatusId(1);
        self.ProjectVM().ApproverStatusId(1);
        var remk = (self.ProjectVM().ProjectRemarks() != undefined && self.ProjectVM().ProjectRemarks() != "") ? self.ProjectVM().ProjectRemarks() : "APPROVED";
        self.ProjectVM().ProjectRemarks(remk);
        self.ProjectVM().ActionType("PROJECTSTATUS");
        self.SaveProjectInformationDetail();
    }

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
    }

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
    }

    self.SaveProjectDocument = function () {
        var _projectId = self.ProjectVM().ProjectId();
        if (_projectId != undefined && _projectId != '' && _projectId > 0) {
            $('#ProjectId').val(_projectId);
            var formData = new FormData($("#project-document-container").get(0));
            if (formData != null) {
                $.ajax({
                    url: '/Authority/Project/SaveProjectDocuments',
                    type: "POST",
                    data: formData,
                    contentType: false,
                    enctype: 'multipart/form-data',
                    processData: false,
                    success: function (response) {
                        if (response != null && response != '') {
                            alertify.success("Document uploaded successfully.");
                            //window.location.reload(true);
                        }
                        else {
                            alertify.error("Provider failed to upload document, try again..");
                        }
                    }
                });
            }
        }
        else {
            alertify.error("Create project to proceed.");
        }
    }

    self.SaveProjectMilestone = function () {
        var _projectId = self.ProjectVM().ProjectId();
        if (_projectId != 0 && _projectId != undefined && _projectId != null) {
            if ($("#milestone-container").validationEngine("validate", { validateNonVisibleFields: true })) {
                self.MilestoneVM().mil_pro_ProjectId(_projectId);

                var _mil_startDate = self.MilestoneVM().mil_StartDate();
                var _mil_endDate = self.MilestoneVM().mil_EndDate();
                var _mil_inspectionDate = self.MilestoneVM().mil_InspectedDate();
                var _mil_approvalDate = self.MilestoneVM().ApproveDate();
                if (_mil_startDate != undefined && _mil_startDate != '' && _mil_startDate != null && typeof (_mil_startDate) == 'string') {
                    self.MilestoneVM().mil_StartDate(new Date(parseInt(_mil_startDate.replace('/Date(', ''))));
                }
                if (_mil_endDate != undefined && _mil_endDate != '' && _mil_endDate != null && typeof (_mil_endDate) == 'string') {
                    self.MilestoneVM().mil_EndDate(new Date(parseInt(_mil_endDate.replace('/Date(', ''))));
                }
                if (_mil_inspectionDate != undefined && _mil_inspectionDate != '' && _mil_inspectionDate != null && typeof (_mil_inspectionDate) == 'string') {
                    self.MilestoneVM().mil_InspectedDate(new Date(parseInt(_mil_inspectionDate.replace('/Date(', ''))));
                }
                if (_mil_approvalDate != undefined && _mil_approvalDate != '' && _mil_approvalDate != null && typeof (_mil_approvalDate) == 'string') {
                    self.MilestoneVM().ApproveDate(new Date(parseInt(_mil_approvalDate.replace('/Date(', ''))));
                }
                $.ajax({
                    url: "/Authority/Project/SaveProjectMilteStone",
                    type: "post",
                    data: ko.toJSON(self.MilestoneVM),
                    contentType: "application/json",
                    beforeSend: function () { $('#loader').show(); },
                    complete: function () { $("#loader").hide(); },
                    success: function (response) {
                        var msg = "Milestone " + response.ReturnType + " successfull!";
                        alertify.success(msg);
                        self.MilestoneVM(new MilestonePrototype());
                        self.GetProjectMilestoneListData();
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Network Error! Try again later...");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#milestone-container").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Please create project early.");
            $("#loader").hide();
        }
    }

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

                    if (self.ActivePage() == "EditProject") {
                        self.BindFinancialYearDropDownList();
                        self.BindDivisionDropDownList();
                        self.BindWorkCodeDropDownList();
                        self.BindProjectTypeDropDownList();
                        self.BindAwardTypeDropDownList();
                        self.BindPartyDropDownList();
                        self.BindSanctionOfficerDropDownList();

                        self.BindProjectApproverDropDownList();
                        self.BindMilestoneInspectorDropDownList();
                        self.BindMilestoneApproverDropDownList();
                        self.BindVariationApproverDropDownList();
                        self.ProjectVM().Closure_Date(new Date());
                        if (response.UserRefId != 1613) {
                            $('#PartyId').data("kendoDropDownList").enable(false);
                        }
                    }
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    $("#loader").hide();
                }
            });
        }
        else {

        }
    }

    self.GetPartyDetailByPartyId = function (partyId) {
        if (partyId != undefined && parseInt(partyId) > 0) {
            $.ajax({
                type: "GET",
                cache: false,
                dataType: "Json",
                url: '/Authority/Project/GetContractorListAsDataSource?PartyId=' + parseInt(partyId),
                beforeSend: function () { $("#loader").show(); },
                complete: function () { $("#loader").hide(); },
                success: function (response) {
                    ko.mapping.fromJS(response.Data[0], {}, self.PartyVM);
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    $("#loader").hide();
                }
            });
        }
        else {

        }
    }

    self.EditMilestone = function (milestone) {
        var _proMil = new MilestonePrototype();
        ko.mapping.fromJS(milestone, {}, _proMil);
        //self.ProjectId(_proMil.mil_pro_ProjectId());
        _proMil.mil_StartDate(new Date(parseInt(_proMil.mil_StartDate().replace('/Date(', ''))));
        _proMil.mil_EndDate(new Date(parseInt(_proMil.mil_EndDate().replace('/Date(', ''))));
        var isInspDateNull = (_proMil.mil_InspectedDate() != "" && _proMil.mil_InspectedDate() != undefined) ? true : false;
        if (isInspDateNull) {
            _proMil.mil_InspectedDate(new Date(parseInt(_proMil.mil_InspectedDate().replace('/Date(', ''))));
        }
        ko.mapping.fromJS(_proMil, {}, _pvvm.MilestoneVM);
        //jQuery("#MilestoneInspectorDropDownList").data("kendoDropDownList").dataSource.read();
    }

    self.DeleteMilestone = function (milestone) {
        alertify.confirm('Information!', 'Are you sure, you want to delete this milestone?', function () { self.ProjectMilestonesKendoGridData.remove(milestone); }
            , function () { });
    }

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
    }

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
    }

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
    }

    self.SaveProjectVariation = function () {
        var _projectId = self.ProjectVM().ProjectId();
        if (_projectId != 0 && _projectId != undefined && _projectId != null) {
            if ($("#variation-container").validationEngine("validate", { validateNonVisibleFields: true })) {

                self.VariationVM().ProjectId(_projectId);
                self.VariationVM().ActionType("SAVEVARIATION");
                var _var_startdate = self.VariationVM().StartDate();
                var _var_enddate = self.VariationVM().InitiationDate();

                if (_var_startdate != undefined && _var_startdate != '' && _var_startdate != null && typeof (_var_startdate) == 'string') {
                    self.MilestoneVM().mil_StartDate(new Date(parseInt(_var_startdate.replace('/Date(', ''))));
                }
                if (_var_enddate != undefined && _var_enddate != '' && _var_enddate != null && typeof (_var_enddate) == 'string') {
                    self.MilestoneVM().mil_EndDate(new Date(parseInt(_var_enddate.replace('/Date(', ''))));
                }

                $.ajax({
                    url: "/Authority/Project/SaveProjectVariation",
                    type: "post",
                    data: ko.toJSON(self.VariationVM),
                    contentType: "application/json",
                    beforeSend: function () { $('#loader').show(); },
                    complete: function () { $("#loader").hide(); },
                    success: function (response) {
                        var msg = "Milestone " + response.ReturnType + " successfull!";
                        alertify.success(msg);
                        self.VariationVM(new VariationPrototype());
                        self.GetProjectVariationListData();
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Network Error! Try again later...");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#milestone-container").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Problem in Data Loading.");
            $("#loader").hide();
        }
    }

    self.EditVariation = function (variation) {
        var _proVariation = new VariationPrototype();
        ko.mapping.fromJS(variation, {}, _proVariation);
        if (_proVariation.InitiationDate() != undefined && _proVariation.InitiationDate() != null && _proVariation.InitiationDate() != "") {
            _proVariation.InitiationDate(new Date(parseInt(_proVariation.InitiationDate().replace('/Date(', ''))));
        }
        if (_proVariation.VariationDate() != undefined && _proVariation.VariationDate() != null && _proVariation.VariationDate() != "") {
            _proVariation.VariationDate(new Date(parseInt(_proVariation.VariationDate().replace('/Date(', ''))));
        }
        //_proVariation.InitiationDate(new Date(parseInt(_proVariation.InitiationDate().replace('/Date(', ''))));
        //_proVariation.VariationDate(new Date(parseInt(_proVariation.VariationDate().replace('/Date(', ''))));
        //var isInspDateNull = (_proVariation.InitiationDate() != "" && _proVariation.InitiationDate() != undefined) ? true : false;
        //if (isInspDateNull) {
        //    _proVariation.InitiationDate(new Date(parseInt(_proVariation.InitiationDate().replace('/Date(', ''))));
        //}
        //var isVarDateNull = (_proVariation.VariationDate() != "" && _proVariation.VariationDate() != undefined) ? true : false;
        //if (isVarDateNull) {
        //    _proVariation.VariationDate(new Date(parseInt(_proVariation.VariationDate().replace('/Date(', ''))));
        //}
        ko.mapping.fromJS(_proVariation, {}, _pvvm.VariationVM);
    }

    self.DeleteVariation = function (variation) {
        alertify.confirm('Information!', 'Are you sure, you want to delete this variation?', function () {
            self.ProjectMilestonesKendoGridData.remove(variation);
        }
            , function () {
                // no
            });
    }

    self.TimeExtensionDocumentChangeEvent = function (elemet, event) {
        if (event.target.files.length == 0) {
            self.IsTEDocumentUploaded(false);
        }
        else {
            self.IsTEDocumentUploaded(true);
        }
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
                        $("#TimeExtensionDocument").val('');
                        self.IsTEDocumentUploaded(false);
                        alertify.error("Only pdf document.");
                        return false;
                }

                ////elemet.tas_Image(decodeURIComponent(theFile.name))
                //if (self.ImageFormData().length > 0)
                //    self.ImageFormData.removeAll();
                //self.ImageFormData.push(theFile);
                //return function (e) {
                //};
            })(f);

        }
    };

    self.SaveProjectTimeExtension = function () {
        var _projectId = self.ProjectVM().ProjectId();
        if (_projectId != undefined && _projectId != '' && _projectId > 0) {
            var _Isvalid = $("#time-ext-container").validationEngine("validate", { validateNonVisibleFields: true });
            if (_Isvalid) {
                $('#TEProjectId').val(_projectId);
                var formData = new FormData($("#time-ext-container").get(0));
                if (formData != null) {
                    $.ajax({
                        url: '/Authority/Project/SaveProjectTimeExtension',
                        type: "POST",
                        data: formData,
                        contentType: false,
                        enctype: 'multipart/form-data',
                        processData: false,
                        success: function (response) {
                            if (response != null) {
                                if (response.ReturnType == "SUCCESS") {
                                    alertify.success("Data saved successfully.");
                                    window.location.reload(true);
                                }
                                else {
                                    alertify.error(response.ReturnType);
                                }
                            }
                            else {
                                alertify.error("Provider failed to save data, try again..");
                            }
                        }
                    });
                }
            }
        }
        else {
            alertify.error("Create project to proceed.");
        }
    }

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

    self.ContractBondAutoComputation = ko.computed(function () {
        if (self.ActivePage() === "NewProject") {
            var _fy = (self.ProjectVM().FinancialYearCode() === undefined || self.ProjectVM().FinancialYearCode() === "") ? "" : self.ProjectVM().FinancialYearCode();
            var _dvc = (self.ProjectVM().DivisionCode() === undefined || self.ProjectVM().DivisionCode() === "") ? "" : self.ProjectVM().DivisionCode();
            var _protype = self.ProjectVM().ProjectTypeCode() === undefined || self.ProjectVM().ProjectTypeCode() == "" ? "" : self.ProjectVM().ProjectTypeCode();
            var _officer = (self.ProjectVM().SanctionBy() === undefined || self.ProjectVM().SanctionBy() === "") ? "" : self.ProjectVM().SanctionBy();
            var _cbno = (self.ProjectVM().CBRefNo() === undefined || self.ProjectVM().CBRefNo() === "") ? "" : self.ProjectVM().CBRefNo();
            var _cbsno = '';
            var _btype = '';
            if (_cbno === undefined || _cbno === '' || _cbno === null) {
                _cbsno = '';
            }
            else {
                if (parseInt(_cbno) < 10) {
                    _cbsno = "0" + _cbno.toString().slice(-2);
                }
                else {
                    _cbsno = _cbno;
                }
            }

            if (self.ProjectVM().BondTypeId() != undefined && self.ProjectVM().BondTypeId() != "") {
                var _BT = self.BondTypeDropDownList().find(x => x.Value == self.ProjectVM().BondTypeId());
                _btype = _BT.RefCode;
            }
            else {
                _btype = '';
            }
            var val1 = _cbsno + "/" + _officer + "/" + _dvc + "/" + _btype + "/" + _protype + "/" + _fy;
            var val2 = _cbsno + "/" + _officer + "/" + _dvc + "/" + _btype + "/" + _fy;
            self.ProjectVM().ContractBondNo(val1);
            self.ProjectVM().CBReferenceCode(val2);
        }
        return false;
    });
}

