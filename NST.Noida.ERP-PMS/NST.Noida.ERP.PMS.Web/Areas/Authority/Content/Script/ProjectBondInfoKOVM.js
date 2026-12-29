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

var PartyPrototype = function () {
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
};

var ProjectInfoVVM = function () {
    var self = this;

    self.ProjectVM = ko.observable(new ProjectInformationPrototype());
    self.PartyVM = ko.observable(new PartyPrototype());
   
    self.BondTypeDropDownList = ko.observableArray(
        [
            { Text: "CONTRACT BOND", Value: 1, RefCode: "CB" },
            { Text: "WORK ORDER", Value: 2, RefCode: "WO" },
            { Text: "SUPPLY ORDER", Value: 3, RefCode: "SO" },
            { Text: "EOI", Value: 4, RefCode: "EOI" },
            { Text: "MOU", Value: 5, RefCode: "MOU" },
            { Text: "AMC", Value: 34, RefCode: "AMC" }
        ]
    );

    self.StatusDropDownList = ko.observableArray([
        { 'Text': 'ACTIVE', 'Value': 1 },
        { 'Text': 'COMPLETED', 'Value': 5 },
        { 'Text': 'ON HOLD', 'Value': 6 },
        { 'Text': 'CLOSED', 'Value': 3 }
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

    self.ActivePage = ko.observable();
    self.ApproverStatusId = ko.observable();
    self.UserRefId = ko.observable();

    self.InitializeBasicInfo = function () {
        self.ActivePage("NewProject");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindProjectDropDownList();
        self.BindBondTypeDropDownList();
        //self.BindJobNoDropDownList();


        self.BindWorkCodeDropDownList();
        self.BindProjectTypeDropDownList();
        //self.BindAwardTypeDropDownList();
        self.BindPartyDropDownList();
        self.BindSanctionOfficerDropDownList();

        //self.BindProjectApproverDropDownList(); 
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
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindProjectDropDownList = function () {
        jQuery("#ProjectDropDownList").kendoDropDownList({
            "change": self.ProjectDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/Authority/Project/GetProjectInformationAsDataSource"
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            //"template": "#if(_fTypeId=='1'){#<label>#=ContractBondNo# </label> #}else{# <label> #=ProjectName# </label> #}#</label>",
            "dataTextField": "ContractBondNo", "dataValueField": "ProjectId", "filter": "contains", "optionLabel": "---select project name---",
            "cascadeFrom": "DivisionId",
            "cascadeFromField": "DivisionId"
        });
    };

    self.ProjectDropDownListChangeEvent = function (e) {
        //alert("Project");
        if (e.sender._old != "" && e.sender._old != undefined) {
            var _PR = e.sender.dataSource.data().find(x => x.ProjectId == e.sender._old);
            self.GetProjectInformationById(e.sender._old);
        }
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
        jQuery("#BondTypeDropDownList").kendoDropDownList({
            //"change": self.JobNoDropDownListChangeEvent,
            "dataSource": {
                "data": self.BondTypeDropDownList()
            },
            "dataTextField": "Text", "dataValueField": "Value"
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
            "change": self.ProjectTypeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?FilterType=ProjectType'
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
                        "url": '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?FilterType=Work_Award_Through'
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
                        "url": '/Authority/Project/GetMasterDataConfigValueByTypeAsDataSource?FilterType=Project_Status',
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
            "dataTextField": "RefName", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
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
            "template": "<label>#=PartyName# [#=PartyCode#]</label>",
            "dataTextField": "PartyName", "dataValueField": "PartyId", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.PartyDropDownListChangeEvent = function (e) {
        var _partyId = e.sender._old;
        if (_partyId != "" && _partyId != undefined) {
            var _party = e.sender.dataSource.data().find(x => x.PartyId == _partyId);
            var _newParty = new PartyPrototype();
            ko.mapping.fromJS(_party, {}, _newParty);
            self.PartyVM(_newParty);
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
    };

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
                    jQuery("#FinancialYearDropDownList").data("kendoDropDownList").text(response.FinancialYearCode);
                    jQuery("#ProjectTypeId").data("kendoDropDownList").text(response.ProjectType);
                    jQuery("#SanctionBy").data("kendoDropDownList").value(response.SanctionBy);
                    jQuery("#WorkCodeId").data("kendoDropDownList").text(response.WorkCode);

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
                url: '/Authority/Project/GetPartyDetailById?PartyId=' + parseInt(partyId),
                beforeSend: function () { $("#loader").show(); },
                complete: function () { $("#loader").hide(); },
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.PartyVM);
                    jQuery("#PartyId").data("kendoDropDownList").text(response.PartyName);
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

    self.SaveProjectBondInfo = function () {
        var _Isvalid = $("#project-info-container").validationEngine("validate", { validateNonVisibleFields: true });
        if (_Isvalid) {
            self.ProjectVM().ActionType("BOND_INFO");
            var _fycode = self.ProjectVM().FinancialYearCode();
            if (_fycode != undefined && _fycode != "" && _fycode != null) {
                var _startDate = self.ProjectVM().StartDate();
                var _endDate = self.ProjectVM().EndDate();
                var _completionDate = self.ProjectVM().CompletionDate();
                var _extensionDate = self.ProjectVM().CompletionExtDate();
                if (_startDate != undefined && _startDate != '' && _startDate != null && typeof (_startDate) == 'string') {
                    self.ProjectVM().StartDate(new Date(parseInt(_startDate.replace('/Date(', ''))));
                }
                if (_endDate != undefined && _endDate != '' && _endDate != null && typeof (_endDate) == 'string') {
                    self.ProjectVM().EndDate(new Date(parseInt(_endDate.replace('/Date(', ''))));
                }
                if (_completionDate != undefined && _completionDate != '' && _completionDate != null && typeof (_completionDate) == 'string') {
                    self.ProjectVM().CompletionDate(new Date(parseInt(_completionDate.replace('/Date(', ''))));
                }
                if (_extensionDate != undefined && _extensionDate != '' && _extensionDate != null && typeof (_extensionDate) == 'string') {
                    self.ProjectVM().CompletionExtDate(new Date(parseInt(_extensionDate.replace('/Date(', ''))));
                }

                self.SaveProjectInformationDetail();
            }
            else {
                alertify.error("Please select Financial Year.");
            }
        }
    };
};

