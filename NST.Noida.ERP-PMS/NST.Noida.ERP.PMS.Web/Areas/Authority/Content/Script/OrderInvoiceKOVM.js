var WorkAndSupplyOrderPrototype = function () {
    var self = this;
    self.OrderId = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.OrderTypeId = ko.observable(2);
    self.JobNo = ko.observable();
    self.SupplyOrderName = ko.observable();
    
    self.Description = ko.observable();
    self.OrderDate = ko.observable();
    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.CompletionDate = ko.observable();
    self.EstimatedAmount = ko.observable();
    self.VariationAmount = ko.observable();
    self.OrderAmount = ko.observable();
    self.EMDAmount = ko.observable();
    self.EPFAmount = ko.observable();
    self.ESIAmount = ko.observable();
    self.PartyId = ko.observable();
    self.ApproverI = ko.observable();
    self.ApproverII = ko.observable();
    self.ApproverIII = ko.observable();
    self.IsActive = ko.observable(1);
    self.StatusId = ko.observable(1);
    self.ApproverId = ko.observable();
    self.ApprovalDate = ko.observable();
    self.Remarks = ko.observable();
    self.FinancialYearCode = ko.observable("2024-25");
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();

    self.InvoiceCode = ko.observable();
    self.SanctionBy = ko.observable('SM');
    self.SanctionOfficer = ko.observable();
    self.OrderCode = ko.observable();
    self.OrderNo = ko.observable();
    self.SanctionDate = ko.observable();
    self.GISurl = ko.observable();
    self.TaxableAmount = ko.observable();
    self.GSTAmount = ko.observable();
    self.GrossAmount = ko.observable();
    //self.GrossAmount = ko.pureComputed({
    //    read: function () {
    //        var boq = (self.TaxableAmount() == undefined || self.TaxableAmount() == "") ? 0 : self.TaxableAmount();
    //        var cr = (self.GSTAmount() == undefined || self.GSTAmount() == "") ? 0 : self.GSTAmount();
    //        var vrn = (self.VariationAmount() == undefined || self.VariationAmount() == "") ? 0 : self.VariationAmount();
    //        var val = (parseFloat(boq) + parseFloat(cr));
    //        if (isNaN(val))
    //            val = 0;
    //        return val.toFixed(2);
    //    },
    //    write: function (value) {
    //    },
    //    owner: this
    //});

    self.ApprovedBudget = ko.observable();
    self.RevisedBudget = ko.observable();
    self.BudgetAmount = ko.observable();
    self.BalanceAmount = ko.observable();
    self.EstimatedBalance = ko.observable();
    self.OrderFYCode = ko.observable();
    self.CommisionRate = ko.observable();
    self.EmployerCommission = ko.observable();

    self.OrderType = ko.observable();
    self.Department = ko.observable();
    self.Division = ko.observable();
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();
    self.UserRefId = ko.observable();

    self.TenderDocPath = ko.observable();
    self.BOQDocPath = ko.observable();
    self.OrderDocPath = ko.observable();

    self.ActionType = ko.observable();
    self.ReturnType = ko.observable();
    self.DivisionCode = ko.observable();
    self.OrderTypeCode = ko.observable("WO");
}

var ContractBondVVM = function () {
    var self = this;
    self.OrderVM = ko.observable(new WorkAndSupplyOrderPrototype());
  
    self.ActivePage = ko.observable("WorkOrder");
    self.HeaderLabelText = ko.observable("Work/Supply Order");
    self.BondLabelText = ko.observable("Contract Bond No");
    self.ActionType = ko.observable();
    self.IsOrderDocumentUploaded = ko.observable();

    self.CBPartyName = ko.observable();
    self.CBPartyCode = ko.observable();
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();

    self.MaximumLimit = ko.observable();
    self.AnnualLimit = ko.observable();

    self.ContractBondList = ko.observableArray([]);
    
    self.BondTypeDropDownList = ko.observableArray(
        [
            { Text: "WORK ORDER", Value: 2 },
            { Text: "SUPPLY ORDER", Value: 3 },
            { Text: "LABOUR PAYMENT", Value: 7 },
            { Text: "PERSONAL IMPREST", Value: 8 },
            { Text: "ELECTRICITY BILL", Value: 9 },
            { Text: "CNG/PETROL/DIESEL", Value: 10 },
            { Text: "VEHICLE MAINTENANCE", Value: 35 },
            { Text: "CONSULTANCY", Value: 11 },
            { Text: "COMMUNITY HALL", Value: 12 },
            { Text: "TENDER/ORDER EMD REFUND", Value: 13 },
            { Text: "EOI", Value: 4 },
            { Text: "MOU", Value: 5 }
        ]
    );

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


    self.InitializeManageWorkSupplyOrderPage = function () {
        self.ActivePage("ManageWorkSupplyOrder");
        self.OrderVM().OrderTypeId(2);
        self.OrderVM().OrderType("Work Order");
        self.HeaderLabelText("Work/Supply Order");

        self.BindDivisionComboBox();
        self.BindWorkCodeComboBox();
        self.BindPartyComboBox();
        self.BindComboBoxContractorBond();
    }

    self.InitializeWorkSupplyOrderPage = function (id) {
        self.ActivePage("WorkOrder");
        self.OrderVM().OrderTypeId(2);
        self.OrderVM().OrderType("Work Order");
        self.HeaderLabelText("Work/Supply Order");

        self.BindCurrentFinancialYear();
        self.BindSanctionOfficerDropDownList();
        self.BindDivisionComboBox();
        self.BindJobNoDropDownList();
        self.BindWorkCodeComboBox();
        self.BindPartyComboBox();
        self.BindApproverComboBox();
        self.BindFinancialYearDropDown();

        if (id != undefined && id != "" && id != null && id > 0) {
            self.ActionType("EDIT");
            self.GetWorkSupplyOrderDetailById(id);
        }
        else {
            self.ActionType("ADD");
        }
    }

    self.InitializeWorkSupplyOrderDetailPage = function (id) {
        self.ActivePage("WorkOrderDetail");
        self.OrderVM().OrderTypeId(2);
        self.OrderVM().OrderType("Work Order");
        self.HeaderLabelText("Work/Supply Order");
        self.ActionType("VIEW");
        self.GetWorkSupplyOrderDetailById(id);
    }

    self.BindCurrentFinancialYear = function () {
        $.get("/Authority/Project/GetFMSFinancialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsActive == true).Text;
            var fyIndex = data.Data.findIndex(x => x.IsActive == true);
            self.OrderVM().FinancialYearCode(currentFY);
            self.OrderVM().OrderFYCode(currentFY);
        });
    }

    self.OrderVM().OrderTypeId.subscribe(function (item) {
        if (item == 2) {
            self.HeaderLabelText("Work Order");
            self.BondLabelText("Work Order");
            self.OrderVM().OrderType("Work Order");
            self.OrderVM().OrderTypeCode("WO");
        }
        else if (item == 3) {
            self.HeaderLabelText("Supply Order");
            self.BondLabelText("Supply Order");
            self.OrderVM().OrderType("Supply Order");
            self.OrderVM().OrderTypeCode("SO");
        }
        else if (item == 4) {
            self.HeaderLabelText("Work Order");
            self.BondLabelText("Work Order");
            self.OrderVM().OrderType("Work Order");
            self.OrderVM().OrderTypeCode("EOI");
        }
        else if (item == 5) {
            self.HeaderLabelText("Work Order");
            self.BondLabelText("Work Order");
            self.OrderVM().OrderType("Work Order");
            self.OrderVM().OrderTypeCode("MOU");
        }
        else if (item == 7) {
            self.HeaderLabelText("LABOUR PAYMENT");
            self.BondLabelText("LABOUR PAYMENT");
            self.OrderVM().OrderType("LABOUR PAYMENT");
            self.OrderVM().OrderTypeCode("LABOUR-PAYMENT");
        }
        else if (item == 8) {
            self.HeaderLabelText("PERSONAL IMPREST");
            self.BondLabelText("PERSONAL IMPREST");
            self.OrderVM().OrderType("PERSONAL IMPREST");
            self.OrderVM().OrderTypeCode("PI");
        }
        else if (item == 9) {
            self.HeaderLabelText("ELECTRICITY BILL");
            self.BondLabelText("ELECTRICITY BILL");
            self.OrderVM().OrderType("ELECTRICITY BILL");
            self.OrderVM().OrderTypeCode("ELECTRIC-BILL");
        }
        else if (item == 10) {
            self.HeaderLabelText("CNG/PETROL/DIESEL EXPENSE");
            self.BondLabelText("CNG/PETROL/DIESEL");
            self.OrderVM().OrderType("CNG/PETROL/DIESEL");
            self.OrderVM().OrderTypeCode("PETROLEUM");
        }
        else if (item == 11) {
            self.HeaderLabelText("CONSULTANCY EXPENSE");
            self.BondLabelText("CONSULTANCY");
            self.OrderVM().OrderType("CONSULTANCY");
            self.OrderVM().OrderTypeCode("CONSULTANCY");
        }
        else if (item == 12) {
            self.HeaderLabelText("COMMUNITY HALL");
            self.BondLabelText("COMMUNITY HALL");
            self.OrderVM().OrderType("COMMUNITY-HALL");
            self.OrderVM().OrderTypeCode("COMMUNITY-HALL");
        }
        else if (item == 13) {
            self.HeaderLabelText("TENDER/ORDER EMD REFUND");
            self.BondLabelText("TENDER/ORDER EMD REFUND");
            self.OrderVM().OrderType("TENDER/ORDER EMD REFUND");
            self.OrderVM().OrderTypeCode("REFUND");
        }
        else {
            self.HeaderLabelText("Other Work/Supply Order");
            self.BondLabelText("Other Work/Supply Order");
            self.OrderVM().OrderType("Other");
            self.OrderVM().OrderTypeCode("OTH");
        }
    });

    self.BindComputedOrderCode = ko.computed(function () {
        var ordno = self.OrderVM().OrderNo();
        var sby = self.OrderVM().SanctionBy();
        var dvzn = self.OrderVM().DivisionCode();
        var sancdate = self.OrderVM().SanctionDate();
        var _FY = self.OrderVM().OrderFYCode();
        var dt = new Date();
        if (self.ActivePage() == "WorkOrder") {
            if (ordno == undefined || ordno == "" || ordno == null) {
                ordno = "";
            }
            if (sby == undefined || sby == "" || sby == null) {
                sby = "";
            }
            if (dvzn == undefined || dvzn == "" || dvzn == null) {
                dvzn = "";
            }

            //if (sancdate == undefined || sancdate == "" || sancdate == null) {
            //    dt = new Date();
            //}
            //else {
            //    dt = sancdate;
            //}

            //var dtm = dt.getFullYear() + ("0" + (dt.getMonth() + 1)).slice(-2) + ("0" + dt.getDate()).slice(-2) + ("0" + dt.getHours()).slice(-2) + ("0" + dt.getMinutes()).slice(-2);
            var dtm = dt.getFullYear() + ("0" + (dt.getMonth() + 1)).slice(-2) + ("0" + dt.getDate()).slice(-2);
            //var ordcode = ordno + "/" + sby + "/" + self.OrderVM().OrderTypeCode() + "/" + dvzn + "/" + dtm;
            var ordcode = ordno + "/" + sby + "/" + dvzn + "/" + self.OrderVM().OrderTypeCode() + "/" + _FY + "/" + dtm;
            //self.OrderVM().OrderCode(ordcode);
            self.OrderVM().SupplyOrderName(ordcode);
        }
        
    });

    self.ComputedGrossAmount = ko.computed(function () {
        if (self.ActivePage() == "WorkOrder") {
            var ta = (self.OrderVM().TaxableAmount() == undefined || self.OrderVM().TaxableAmount() == "") ? 0 : self.OrderVM().TaxableAmount();
            var gst = (self.OrderVM().GSTAmount() == undefined || self.OrderVM().GSTAmount() == "") ? 0 : self.OrderVM().GSTAmount();
            var vrn = (self.OrderVM().VariationAmount() == undefined || self.OrderVM().VariationAmount() == "") ? 0 : self.OrderVM().VariationAmount();
            var epf = (self.OrderVM().EPFAmount() == undefined || self.OrderVM().EPFAmount() == "") ? 0 : self.OrderVM().EPFAmount();
            var esi = (self.OrderVM().ESIAmount() == undefined || self.OrderVM().ESIAmount() == "") ? 0 : self.OrderVM().ESIAmount();
            //var rate = (self.OrderVM().CommissionRate() == undefined || self.OrderVM().CommissionRate() == "") ? 0 : self.OrderVM().CommissionRate();
            var comsn = (self.OrderVM().EmployerCommission() == undefined || self.OrderVM().EmployerCommission() == "") ? 0 : self.OrderVM().EmployerCommission();
            var val = (parseFloat(ta) + parseFloat(gst) + parseFloat(epf) + parseFloat(esi) + parseFloat(comsn));
            
            self.OrderVM().GrossAmount(val.toFixed(2));
        }
        return false;
    });

    self.BindFinancialYearDropDown = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            //"dataBound": self.FinancialYearDropDownListBoundEvent,
            "change": self.FinancialYearDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Authority/Project/GetFinancialYearAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "dataValueField": "Value",
            //"optionLabel": "--select--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.FinancialYearDropDownListBoundEvent = function (e) {
        if (self.ActivePage() == "WorkOrder") {

        }
        else {

        }
    };

    self.FinancialYearDropDownListChangeEvent = function (e) {
        if (self.ActivePage() == "WorkOrder") {
            var _fy = e.sender._old;
            self.OrderVM().OrderFYCode(_fy);
        }
    };

    self.BindOrderTypeDropDownList = function () {
        jQuery("#OrderTypeDropDownList").kendoDropDownList({
            "change": self.OrderTypeDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Authority/Project/GetConfigurationMasterListAsDataSource", "data": self.FilterOrderType } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Id",
            "optionLabel": "--select--"
        });
    };

    self.FilterOrderType = function () {
        return { FilterType: "ORDER_TYPE" };
    };


    self.BindSanctionOfficerDropDownList = function () {
        jQuery("#SanctionOfficerDropDownList").kendoDropDownList({
            "change": self.SanctionOfficerDropDownListChangeEvent,
            "dataSource": {
                "data": self.SanctionOfficerDropDownList()
            },
            "dataTextField": "Text",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Value"
        });
    };

    self.SanctionOfficerDropDownListChangeEvent = function (e) {
        //alert("sm");
        var _designation = self.OrderVM().SanctionBy();
        var _typeId = self.OrderVM().OrderTypeId();
        if (parseInt(_typeId) == 2) {
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Project/GetAdminApprovalRightByDesignation',
                data: { Designation: _designation },
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    self.MaximumLimit(response.MaximumLimit);
                    self.AnnualLimit(response.AnnualLimit);
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Network Error, try again later.").dismissOthers();
                }
            });
        }
    }

    self.BindPartyComboBox = function () {
        jQuery("#PartyId").kendoComboBox({
            "change": self.PartyComboBoxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Authority/Project/GetContractorListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "PartyName",
            "dataValueField": "PartyId",
            "template": "<label>#=PartyName# [#=PartyCode#]</label>",
            "filter": "contains",
            "height": 290, "minLength": 3,
            "placeholder": "--Select Party--"
        });
    }

    self.PartyComboBoxChangeEvent = function (e, vm) {
        if (self.OrderVM().PartyId() != "" && self.OrderVM().PartyId() != undefined) {
            var pm = e.sender.dataSource.data().find(x => x.PartyId == e.sender._old);
            self.OrderVM().PartyCode(pm.PartyCode);
            self.OrderVM().PartyName(pm.PartyName);
        }
        else {
            self.OrderVM().PartyCode('');
            self.OrderVM().PartyName('');
        }
    }
    
    self.BindDivisionComboBox = function () {
        jQuery("#DivisionId").kendoComboBox({
            "change": self.DivisionComboBoxChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Authority/Project/GetDivisionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0,
                "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Id",
            "placeholder": "--select division--"
        });
    };

    self.BindJobNoDropDownList = function () {
        jQuery("#JobNoDropDownList").kendoDropDownList({
            "change": self.JobNoDropDownListChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": '/Authority/Project/GetJobNoDropDownListAsDataSource?RefId=2'
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---",
            "cascadeFrom": "DivisionId",
            "cascadeFromField": "DivisionId"
        });
    };

    self.JobNoDropDownListChangeEvent = function (e) {
        if (e.sender._old !== "") {
            $.ajax({
                type: "GET",
                cache: false,
                dataType: "Json",
                url: '/Authority/Project/GetProjectEstimationForWorkOrderByJobNo?JobId=' + parseInt(e.sender._old),
                beforeSend: function () { $("#loader").show(); },
                complete: function () { $("#loader").hide(); },
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.OrderVM); 
                    if (response.WorkCodeId != null && response.WorkCodeId > 0) {
                        jQuery("#WorkCodeId").data("kendoComboBox").text(response.WorkCode);
                    }

                    if (response.SanctionBy != null && response.SanctionBy != undefined && response.SanctionBy != "") {
                        var _officer = self.SanctionOfficerDropDownList().find(x => x.Value == response.SanctionBy);
                        jQuery("#SanctionOfficerDropDownList").data("kendoDropDownList").text(_officer.Text);
                    }
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                    $("#loader").hide();
                }
            });
        }
        else {
            alertify.error("Please select Job No..");
        }
    };

    self.DivisionComboBoxChangeEvent = function (e) {
        //alert("");
        if (e.sender._old != "" && e.sender._old != undefined) {
            var wc = e.sender.dataSource.data().find(f => f.Id == e.sender._old);
            self.OrderVM().DepartmentId(wc.RefId);
            self.OrderVM().Division(wc.Text);
            self.OrderVM().DivisionCode(wc.RefCode);
        }
        else {
            self.OrderVM().DepartmentId('');
            self.OrderVM().Division('');
            self.OrderVM().DivisionCode('');
        }
    }
    
    self.BindWorkCodeComboBox = function () {
        jQuery("#WorkCodeId").kendoComboBox({
            "change": self.WorkCodeChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Authority/Project/GetWorkCodeIdAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text",
            "filter": "contains",
            "height": 250,
            "minLength": 3,
            "dataValueField": "Id",
            "placeholder": "--select workcode--",
            "cascadeFrom": "DivisionId",
            "cascadeFromField": "RefId"
        });
    }

    self.WorkCodeChangeEvent = function (e) {
        if (e.sender._old != "" && e.sender._old != undefined) {
            var wc = e.sender.dataSource.data().find(f => f.Id == e.sender._old);
            self.OrderVM().WorkCodeDescription(wc.RefName);
            self.OrderVM().WorkCode(wc.Text);
            self.OrderVM().ApprovedBudget(wc.ApprovedBudget);
            self.OrderVM().RevisedBudget(wc.RevisedBudget);
            self.OrderVM().BudgetAmount(wc.BudgetAmount);
            self.OrderVM().BalanceAmount(wc.BalanceAmount);
            self.OrderVM().EstimatedBalance(wc.EstimatedBalance);
        }
        else {
            self.OrderVM().WorkCodeDescription('');
            self.OrderVM().WorkCode('');
            self.OrderVM().ApprovedBudget('');
            self.OrderVM().RevisedBudget('');
            self.OrderVM().BudgetAmount('');
            self.OrderVM().BalanceAmount('');
            self.OrderVM().EstimatedBalance('');
        }
    }

    self.BindApproverComboBox = function () {
        jQuery("#ApproverId").kendoComboBox({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Authority/Project/GetApproverListAsDataSource", "data": self.FilterApproverByApplication } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "RefName",
            "dataValueField": "Id",
            "placeholder": "--select approver--",
            "filter": "contains",
            "height": 290,
            "minLength": 3
        });
    };

    self.FilterApproverByApplication = function () {
        return { RefId: 107 };
    }

    self.OrderDocumentChangeEvent = function (vvm, event) {
        var _file = event.target.files[0];// FileList object
        if (_file != undefined && _file.size > 0) {
            self.IsOrderDocumentUploaded(true);
            return true;
        }
        else {
            self.IsOrderDocumentUploaded('');
            alertify.error("Please upload scanned Invoice document.");
            return false;
        }
    };

    self.ValidateWorkSupplyOrderLimit = function () {
        if ($("#order-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var _divisionId = self.OrderVM().DivisionId();
            var _designation = self.OrderVM().SanctionBy();
            var _typeId = self.OrderVM().OrderTypeId();
            var _orderAmount = self.OrderVM().OrderAmount();
            var flag = parseInt(_typeId) == 2 ? true : false;
            if (flag) {
                $.ajax({
                    type: "GET",
                    dataType: "Json",
                    url: '/Authority/Project/ValidateWorkAndSupplyOrdeApprovalByDesignation',
                    data: { DivisioinId: _divisionId, Designation: _designation, OrderTypeId: _typeId, MaximumLimit: _orderAmount },
                    contentType: 'application/json; charset=utf-8',
                    success: function (response) {
                        if (response.Status == "TRUE") {
                            alertify.error(response.Message);
                            return false;
                        }
                        else {
                            self.SaveWorkSupplyOrder();
                        }
                    },
                    error: function (textStatus, errorThrown) {
                        alertify.error("Network Error, try again later.").dismissOthers();
                    }
                });
            }
            else {
                self.SaveWorkSupplyOrder();
            }
        }
        
    }

    self.SaveWorkSupplyOrder = function () {
        if ($("#order-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var flag = true;
            if (self.ActionType() == "EDIT") {
                self.OrderVM().StatusId(1);
                var _orderDate = self.OrderVM().OrderDate();
                var _startdDate = self.OrderVM().StartDate();
                var _endDate = self.OrderVM().EndDate();
                var _completionDate = self.OrderVM().CompletionDate();
                var _sanctionDate = self.OrderVM().SanctionDate();
                if (_orderDate != undefined && _orderDate != '' && _orderDate != null && typeof (_orderDate) == 'string') {
                    self.OrderVM().OrderDate(new Date(parseInt(_orderDate.replace('/Date(', ''))));
                }
                if (_startdDate != undefined && _startdDate != '' && _startdDate != null && typeof (_startdDate) == 'string') {
                    self.OrderVM().StartDate(new Date(parseInt(_startdDate.replace('/Date(', ''))));
                }
                if (_endDate != undefined && _endDate != '' && _endDate != null && typeof (_endDate) == 'string') {
                    self.OrderVM().EndDate(new Date(parseInt(_endDate.replace('/Date(', ''))));
                }
                if (_completionDate != undefined && _completionDate != '' && _completionDate != null && typeof (_completionDate) == 'string') {
                    self.OrderVM().CompletionDate(new Date(parseInt(_completionDate.replace('/Date(', ''))));
                }
                if (_sanctionDate != undefined && _sanctionDate != '' && _sanctionDate != null && typeof (_sanctionDate) == 'string') {
                    self.OrderVM().SanctionDate(new Date(parseInt(_sanctionDate.replace('/Date(', ''))));
                }
            }
            var _balanceAmount = self.OrderVM().EstimatedBalance();
            var _orderAmount = self.OrderVM().OrderAmount();

            flag = self.ActionType() != "VIEW" ? (parseFloat(_balanceAmount) >= parseFloat(_orderAmount)) : true;
            var _action = self.ActionType() != "VIEW" ? "SAVEORDER" : "SAVESTATUS";
            self.OrderVM().ActionType(_action);
            self.OrderVM().OrderCode(self.OrderVM().SupplyOrderName());//new added

            if (flag) {
                $.ajax({
                    type: "GET",
                    dataType: "Json",
                    url: '/Authority/Project/ValidateWorkAndSupplyOrdeApprovalByDesignation',
                    data: { DivisionId: self.OrderVM().DivisionId(), Designation: self.OrderVM().SanctionBy(), OrderTypeId: self.OrderVM().OrderTypeId(), MaximumLimit: self.OrderVM().OrderAmount() },
                    contentType: 'application/json; charset=utf-8',
                    success: function (response) {
                        if (response.Status == "TRUE") {
                            alertify.error(response.Message);
                            return false;
                        }
                        else {
                            var formData = new FormData($("#order-container").get(0));
                            if (formData != null) {
                                $.ajax({
                                    url: '/Authority/Project/SaveWorkSupplyOrder',
                                    type: "POST",
                                    data: formData,
                                    contentType: false,
                                    enctype: 'multipart/form-data',
                                    processData: false,
                                    success: function (response) {
                                        if (response != null && response != '') {
                                            if (response.ReturnType == "EXIST") {
                                                alertify.error("This order no and order type already exist.");
                                            }
                                            else {
                                                if (self.OrderVM().Remarks() == "REJECTED") {
                                                    window.location.href="/Authority/Project/ManageWorkSupplyOrder"
                                                }
                                                else {
                                                    alertify.alert('Work/Supply Order Info', 'INVOICE CODE: ' + response.InvoiceCode + ', Data saved successfully!', function () { window.location.reload(true); });
                                                }
                                            }
                                        }
                                    }
                                });
                            }
                        }
                    },
                    error: function (textStatus, errorThrown) {
                        alertify.error("Network Error, try again later.").dismissOthers();
                    }
                });
            }
            else {
                alertify.error("WorkCode Budget balance is less than Order Amount.");
            }
        }
        else {
            $("#order-container").validationEngine({});
        }
    }

    //self.SaveWorkSupplyOrder = function () {
    //    if ($("#order-container").validationEngine('validate', { validateNonVisibleFields: false })) {
    //        var flag = true;
    //        if (self.ActionType() == "EDIT") {
    //            self.OrderVM().StatusId(1);
    //            var _orderDate = self.OrderVM().OrderDate();
    //            var _startdDate = self.OrderVM().StartDate();
    //            var _endDate = self.OrderVM().EndDate();
    //            var _completionDate = self.OrderVM().CompletionDate();
    //            var _sanctionDate = self.OrderVM().SanctionDate();
    //            if (_orderDate != undefined && _orderDate != '' && _orderDate != null && typeof (_orderDate) == 'string') {
    //                self.OrderVM().OrderDate(new Date(parseInt(_orderDate.replace('/Date(', ''))));
    //            }
    //            if (_startdDate != undefined && _startdDate != '' && _startdDate != null && typeof (_startdDate) == 'string') {
    //                self.OrderVM().StartDate(new Date(parseInt(_startdDate.replace('/Date(', ''))));
    //            }
    //            if (_endDate != undefined && _endDate != '' && _endDate != null && typeof (_endDate) == 'string') {
    //                self.OrderVM().EndDate(new Date(parseInt(_endDate.replace('/Date(', ''))));
    //            }
    //            if (_completionDate != undefined && _completionDate != '' && _completionDate != null && typeof (_completionDate) == 'string') {
    //                self.OrderVM().CompletionDate(new Date(parseInt(_completionDate.replace('/Date(', ''))));
    //            }
    //            if (_sanctionDate != undefined && _sanctionDate != '' && _sanctionDate != null && typeof (_sanctionDate) == 'string') {
    //                self.OrderVM().SanctionDate(new Date(parseInt(_sanctionDate.replace('/Date(', ''))));
    //            }
    //        }
    //        var _balanceAmount = self.OrderVM().EstimatedBalance();
    //        var _orderAmount = self.OrderVM().OrderAmount();

    //        flag = self.ActionType() != "VIEW" ? (parseFloat(_balanceAmount) >= parseFloat(_orderAmount)) : true;
    //        var _action = self.ActionType() != "VIEW" ? "SAVEORDER" : "SAVESTATUS";
    //        self.OrderVM().ActionType(_action);
    //        self.OrderVM().OrderCode(self.OrderVM().SupplyOrderName());//new added
            
    //        if (flag) {
    //            var formData = new FormData($("#order-container").get(0));
    //            if (formData != null) {
    //                $.ajax({
    //                    url: '/Authority/Project/SaveWorkSupplyOrder',
    //                    type: "POST",
    //                    data: formData,
    //                    contentType: false,
    //                    enctype: 'multipart/form-data',
    //                    processData: false,
    //                    success: function (response) {
    //                        if (response != null && response != '') {
    //                            if (response.ReturnType == "EXIST") {
    //                                alertify.error("This order no and order type already exist.");
    //                            }
    //                            else {
    //                                alertify.alert('Work/Supply Order Info', 'Data saved successfully!', function () { window.location.reload(true); });
    //                            }
    //                        }
    //                    }
    //                });
    //            }
    //        }
    //        else {
    //            alertify.error("WorkCode Budget balance is less than Order Amount.");
    //        }
    //    }
    //    else {
    //        $("#order-container").validationEngine({});
    //    }
    //}

    self.GetWorkSupplyOrderDetailById = function (id) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            //url: '/Authority/Project/GetWorkAndSupplyOrderDetailById',
            url: '/Authority/Project/GetWorkSupplyOrderDetailById',
            data: { OrderId: id },
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.OrderVM);
                if (self.ActionType() != "ADD") {
                    self.IsOrderDocumentUploaded(true);
                }
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    }

    self.ApproveWorkSupplyOrderDetail = function () {
        self.OrderVM().StatusId(2);
        self.OrderVM().Remarks("APPROVED");
        self.SaveWorkSupplyOrder();
    }

    self.RejectWorkSupplyOrderDetail = function () {
        self.OrderVM().StatusId(3);
        self.OrderVM().Remarks("REJECTED");
        self.SaveWorkSupplyOrder();
    }

    self.OrderVM().OrderNo.subscribe(function (number) {
        if (self.ActivePage() == "WorkOrder") {
            if (number != undefined && number != "" && parseInt(number) > 0) {
                $.ajax({
                    type: "post",
                    dataType: "Json",
                    url: '/Authority/Project/ValidateWorkSupplyOrder',
                    data: ko.toJSON(self.OrderVM()),
                    contentType: 'application/json; charset=utf-8',
                    success: function (response) {
                        if (response.StatusId == 1) {
                            alertify.success("This Order No is already saved forWork/Supply Order.");
                        }
                    },
                    error: function (textStatus, errorThrown) {
                        alertify.error("Network Error, try again later.").dismissOthers();
                    }
                });
            }
        }
    });

    self.EmployerCommissionBlurEvent = function (vvm, e) {
        if (event.currentTarget.id == "EMDAmount" || event.currentTarget.id == "EPFAmount" || event.currentTarget.id == "ESIAmount") {
            if (isNaN(vvm.OrderVM().EMDAmount()) || vvm.OrderVM().EMDAmount() == "" || vvm.OrderVM().EMDAmount() == undefined || parseFloat(vvm.OrderVM().EMDAmount()) <= 0) {
                vvm.OrderVM().EMDAmount(0);
            }
            if (isNaN(vvm.OrderVM().EPFAmount()) || vvm.OrderVM().EPFAmount() == "" || vvm.OrderVM().EPFAmount() == undefined || parseFloat(vvm.OrderVM().EPFAmount()) <= 0) {
                vvm.OrderVM().EPFAmount(0);
            }
            if (isNaN(vvm.OrderVM().ESIAmount()) || vvm.OrderVM().ESIAmount() == "" || vvm.OrderVM().ESIAmount() == undefined || parseFloat(vvm.OrderVM().ESIAmount()) <= 0) {
                vvm.OrderVM().ESIAmount(0);
            }
        }
        else if (event.currentTarget.id == "txt-commission-rate") {
            if (isNaN(vvm.OrderVM().TaxableAmount()) || vvm.OrderVM().TaxableAmount() == "" || vvm.OrderVM().TaxableAmount() == undefined || parseFloat(vvm.OrderVM().TaxableAmount()) <= 0) {
                vvm.OrderVM().TaxableAmount(0);
                vvm.OrderVM().CommisionRate(0);
                vvm.OrderVM().EmployerCommission(0);
            }
            else {
                if (isNaN(vvm.OrderVM().CommisionRate()) || vvm.OrderVM().CommisionRate() == "" || vvm.OrderVM().CommisionRate() == undefined || parseFloat(vvm.OrderVM().CommisionRate()) <= 0) {
                    vvm.OrderVM().CommisionRate(0);
                    vvm.OrderVM().EmployerCommission(0);
                }
                else {
                    var _commission = Math.round((parseFloat(vvm.OrderVM().TaxableAmount()) * parseFloat(vvm.OrderVM().CommisionRate())) / 100);
                    vvm.OrderVM().EmployerCommission(_commission.toFixed(2));
                }
            }
        }
        else if (event.currentTarget.id == "txt-employer-commission") {
            if (isNaN(vvm.OrderVM().TaxableAmount()) || vvm.OrderVM().TaxableAmount() == "" || vvm.OrderVM().TaxableAmount() == undefined || parseFloat(vvm.OrderVM().TaxableAmount()) <= 0) {
                vvm.OrderVM().TaxableAmount(0);
                vvm.OrderVM().CommisionRate(0);
                vvm.OrderVM().EmployerCommission(0);
            }
            else {
                if (isNaN(vvm.OrderVM().EmployerCommission()) || vvm.OrderVM().EmployerCommission() == "" || vvm.OrderVM().EmployerCommission() == undefined || parseFloat(vvm.OrderVM().EmployerCommission()) <= 0) {
                    vvm.OrderVM().CommisionRate(0);
                    vvm.OrderVM().EmployerCommission(0);
                }
                else {
                    var _commissionRate = ((parseFloat(vvm.OrderVM().EmployerCommission()) / parseFloat(vvm.OrderVM().TaxableAmount())) * 100);
                    vvm.OrderVM().CommisionRate(_commissionRate.toFixed(2));
                }
            }
        }
    }
}