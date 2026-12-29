var ProjectInvoicePrototype = function () {
    var self = this;
    self.Id = ko.observable();
    self.ProjectId = ko.observable();
    self.ContractBondNo = ko.observable();
    self.DepartmentId = ko.observable();
    self.DivisionId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.PartyId = ko.observable();
    self.BankName = ko.observable();
    self.BranchAddress = ko.observable();
    self.IFSC = ko.observable();
    self.AccountNo = ko.observable();
    self.InvoiceNo = ko.observable();
    self.InvoiceDate = ko.observable();
    self.TotalUptodateAmount = ko.observable();
    self.LastPaidAmount = ko.observable();
    self.PayableAmount = ko.observable();
    self.TaxableAmount = ko.observable();
    self.GSTAmount = ko.observable();
    self.GrossAmount = ko.observable();
    self.PermanentDeduction = ko.observable();
    self.PermanentDeductionReason = ko.observable();
    self.WithheldAmount = ko.observable();
    self.WithheldReason = ko.observable();
    self.StatusId = ko.observable(1);
    self.IsActive = ko.observable(true);
    self.IsFinalBill = ko.observable("0");
    self.BillNo = ko.observable();
    self.Description = ko.observable();
    self.EntryDate = ko.observable();
    self.OriginatorId = ko.observable();
    self.ApproverId = ko.observable();
    self.ApprovalDate = ko.observable();
    self.ApproverRemarks = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedDate = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedDate = ko.observable();
    self.BondTypeId = ko.observable(1);
    self.RefundTypeId = ko.observable();
    self.FinancialYearCode = ko.observable("2024-25");
    self.ProjectStatusId = ko.observable();
    self.ApproverStatusId = ko.observable();
    self.InvoiceTypeId = ko.observable(1);
    self.InvoiceType = ko.observable();

    self.Division = ko.observable();
    self.Department = ko.observable();
    self.ProjectName = ko.observable();
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    self.WorkCode = ko.observable();
    self.WorkCodeDescription = ko.observable();

    self.BudgetAmount = ko.observable();
    self.BudgetBalance = ko.observable();
    self.BondAmount = ko.observable();
    self.BondGSTAmount = ko.observable();
    self.TotalBondAmount = ko.observable();
    self.TotalRefundAmount = ko.observable();
    self.TotalPaidAmount = ko.observable();
    self.BondBalance = ko.observable();

    self.EMD = ko.observable();
    self.SecurityAmount = ko.observable();
    self.WithheldRefund = ko.observable();

    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
    self.CompletionDate = ko.observable();

    self.ActionType = ko.observable();
    self.FilterType = ko.observable();
    self.ReturnType = ko.observable();
    self.UserRefId = ko.observable();
    self.InvoiceDocPath = ko.observable();

    self.Status = ko.observable();
    self.ProjectApprover = ko.observable();
    self.ApproverStatus = ko.observable();

    self.InvoiceCode = ko.observable();
};

var ProjectInvoiceInfoVVM = function () {
    var self = this;
    self.InvoiceVM = ko.observable(new ProjectInvoicePrototype());

    self.DivisionDropDownList = ko.observableArray([]);
    self.ProjectDropDownList = ko.observableArray([]);
    self.ProjectPaidVoucherList = ko.observableArray([]);

    self.ProjectId = ko.observable();
    self.DivisionId = ko.observable();

    self.BillTypeDropDownList = ko.observableArray(
        [
            { Text: "RUNNING BILL", Value: 1 },
            { Text: "FINAL BILL", Value: 2 },
            { Text: "WITHHELD REFUND", Value: 4 },
            { Text: "EMD/SECURITY REFUND", Value: 3 }
        ]
    );

    self.BondTypeDropDownList = ko.observableArray(
        [
            { Text: "Contract Bond", Value: 1 }
            //{ Text: "Contract Bond", Value: 1 },
            //{ Text: "Work Order", Value: 2 },
            //{ Text: "Supply Order", Value: 3 },
            //{ Text: "EOI", Value: 4 },
            //{ Text: "MOU", Value: 5 },
            //{ Text: "Other", Value: 6 }
        ]
    );

    self.RefundTypeDropDownList = ko.observableArray(
        [
            { Text: "WITHHELD", Value: 1 },
            { Text: "EMD/SECURITY", Value: 2 },
            { Text: "EMD/SECURITY/WITHHELD", Value: 3 }
        ]
    );
    self.IsInvoiceUploaded = ko.observable();
    self.ActivePage = ko.observable();
    self.ActionType = ko.observable();
    self.FilterType = ko.observable("PROJECT BILL");

    self.InitializeInvoicePage = function (id) {
        self.ActivePage("Invoice");
        //self.BindFinancialYearDropDownList();
        self.BindCurrentFinancialYear();
        self.BindDivisionDropDownList();
        self.BindApproverDropDownList();
        self.BindContractDropDownList();

        if (id != undefined && id != "" && id != null && parseInt(id) > 0) {
            self.BindProjectInvoiceDetailById(id);
            self.ActionType("EDIT");
        }
        else {
            self.ActionType("ADD");
            $('.row-refund').css("display", "none");
            $('.row-general').show();
        }
    };

    self.InitializeInvoiceDetailPage = function (id) {
        self.ActivePage("InvoiceDetail");
        if (id != undefined && id != "") {
            self.BindProjectInvoiceDetailById(id);
            self.ActionType("VIEW");
        }
        else {
                //TO DO
        }
    };

    self.InitializeRefundPage = function (id) {
        self.ActivePage("Refund");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindApproverDropDownList();
        self.BindContractDropDownList();

        if (id != undefined && id != "" && id != null && parseInt(id) > 0) {
            self.BindProjectInvoiceDetailById(id);
            self.ActionType("EDITREFUND");
        }
        else {
            self.ActionType("ADDREFUND");
        }
    };

    self.BindCurrentFinancialYear = function () {
        $.get("/Authority/Project/GetFMSFinancialYearListAsDataSource", function (data, status) {
            var currentFY = data.Data.find(x => x.IsActive == true).Text;
            var fyIndex = data.Data.findIndex(x => x.IsActive == true);
            self.InvoiceVM().FinancialYearCode(currentFY);
        });
    };

    self.InvoiceVM().InvoiceTypeId.subscribe(function (item) {
        if (item == 3 || item == 4) {
            $('.row-general').css("display", "none");
            $('.row-refund').show();
            self.FilterType("SECURITY");
            if (item == 4) {
                self.RefundTypeDropDownList.removeAll();
                self.RefundTypeDropDownList.push({ Text: "WITHHELD", Value: 1 });
            }
            else {
                self.RefundTypeDropDownList.removeAll();
                self.RefundTypeDropDownList.push(
                    { Text: "EMD/SECURITY", Value: 2 },
                    { Text: "EMD/SECURITY/WITHHELD", Value: 3 }
                );
            }
        }
        else {
            $('.row-refund').css("display", "none");
            $('.row-general').show();
            self.FilterType("PROJECT BILL");
        }

        if (self.ActionType() != "VIEW") {
            jQuery("#ProjectId").data("kendoComboBox").dataSource.read();
        }
    });

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            //"dataBound": self.FinancialYearDataBoundEvent,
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

    //self.FinancialYearDataBoundEvent = function (e) {
    //    alert("fy");
    //}

    self.BindApproverDropDownList = function () {
        jQuery("#ApproverId").kendoComboBox({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Authority/Project/GetApproverListAsDataSource?RefId=107" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "RefName",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "Id",
            "placeholder": "--Select Approver--"
        });
    };

    self.BindDivisionDropDownList = function () {
        jQuery("#DivisionId").kendoComboBox({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Authority/Project/GetDivisionListAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataTextField": "Text",
            "dataValueField": "Id",
            "placeholder": "--Select Division--",
            "cascade": self.CascadeProject
        });
    };

    self.BindContractDropDownList = function () {
        //var _filterType = self.ActivePage() == "Refund" ? "SECURITY" : (parseInt(self.InvoiceVM().InvoiceTypeId()) == 2 ? "SECURITY" : null);
        //var _url = "/Authority/Project/GetProjectListForInvoiceAsDataSource?FilterType=" + _filterType;
        jQuery("#ProjectId").kendoComboBox({
            "change": self.ContractBondChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Authority/Project/GetProjectListForInvoiceAsDataSource?FilterType=" + _filterType } },
                "transport": { "read": { "url": "/Authority/Project/GetProjectListForInvoiceAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ContractBondNo",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "ProjectId",
            "placeholder": "--Select Bond No--",
            //"cascadeFrom": "DivisionId",
            //"cascadeFromField": "DivisionId"
            "cascade": self.CascadeProject
        });
    };

    self.CascadeProject = function () {
        var _division = jQuery("#DivisionId").data("kendoComboBox");
        var _project = jQuery("#ProjectId").data("kendoComboBox");
        var _invoiceTypeId = self.InvoiceVM().InvoiceTypeId();
        var _filterType = (parseInt(_invoiceTypeId) == 1 ? "RUNNING" : (parseInt(_invoiceTypeId) == 2 ? "FINAL" : (parseInt(_invoiceTypeId) == 3 ? "SECURITY" : "GENERAL")));
        if (_division.value()) { //check if parents have value
            _project.enable(true); //enable the widget
            if (parseInt(_invoiceTypeId) != 4) {
                _project.dataSource.filter([ //filter the dataSource
                    { field: "DivisionId", operator: "eq", value: parseInt(_division.value()) },
                    { field: "FilterType", operator: "eq", value: _filterType }
                ]);
            }
            else {
                _project.dataSource.filter([ //filter the dataSource
                    { field: "DivisionId", operator: "eq", value: parseInt(_division.value()) }
                ]);
            }
        } else {
            _project.value(""); //clear the value
            _project.enable(false); //disable the widget
        }
    };

    self.ContractBondChangeEvent = function (e) {
        if (e.sender._old != "" && e.sender._old != undefined) {
            $.ajax({
                type: "GET",
                dataType: "Json",
                data: { ProjectId: e.sender._old },
                url: '/Authority/Project/GetProjectInformationForBillInvoice',
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    var _invoiceTypeId = self.InvoiceVM().InvoiceTypeId();
                    response.InvoiceTypeId = _invoiceTypeId;
                    ko.mapping.fromJS(response, {}, self.InvoiceVM);
                    self.InvoiceVM().IsFinalBill("0");
                    self.InvoiceVM().BondTypeId(1);

                    if (self.ActionType() == "ADD") {
                        self.InvoiceVM().Id(0);
                    }
                    if (self.ActionType() == "ADDREFUND") {
                        self.InvoiceVM().Id(0);
                        self.InvoiceVM().GrossAmount(response.TotalRefundAmount);
                        self.InvoiceVM().TaxableAmount(response.TotalRefundAmount);
                        self.InvoiceVM().GSTAmount(0);
                        self.InvoiceVM().PayableAmount(response.TotalRefundAmount);
                    }
                    self.BindProjectPaidVoucherList(e.sender._old);//
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Network Error, try again later.").dismissOthers();
                }
            });
        }
        else {
            var _invoiceTypeId = self.InvoiceVM().InvoiceTypeId();
            self.InvoiceVM(new ProjectInvoicePrototype());
            self.InvoiceVM().IsFinalBill("0");
            self.InvoiceVM().BondTypeId(1);
            self.InvoiceVM().InvoiceTypeId(_invoiceTypeId);
        }
    };

    self.BindProjectPaidVoucherList = function (projectId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            data: { ProjectId: projectId },
            url: '/Authority/Project/GetProjectPaidVoucherList',
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectPaidVoucherList);
                //TotalPaidAmount
                let sum = 0;
                if (response != null && response.length > 0) {
                    $.each(response, function (index, value) {
                        sum = parseFloat(sum) + parseFloat(value.GrossAmount);
                    });
                    console.log(sum);
                    self.InvoiceVM().TotalPaidAmount(sum);
                }
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    };

    self.BindProjectInvoiceDetailById = function (id) {
        var refid = self.InvoiceVM().DivisionId();
        refid = (refid != "" && refid != undefined) ? refid : 0;
        if (id != undefined && id != '' && id != null) {
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Project/GetProjectInvoiceDetailById',
                data: { Id: id },
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    ko.mapping.fromJS(response, {}, self.InvoiceVM);
                    $('#invoice-bill-code').text("Invoice/Bill Detail [" + self.InvoiceVM().InvoiceCode() + "]");
                    if (response.IsFinalBill == true) {
                        self.InvoiceVM().IsFinalBill("1");
                    }
                    else {
                        self.InvoiceVM().IsFinalBill("0");
                    }

                    if (response.InvoiceTypeId == 3) {
                        $('.row-general').css("display", "none");
                        $('.row-refund').show();
                    }
                    else {
                        $('.row-general').show();
                        $('.row-refund').css("display", "none");
                    }

                    if (self.ActionType() == "EDIT") {
                        self.DivisionId(response.DivisionId);
                        self.ProjectId(response.ProjectId);
                        $("#DivisionId").val(response.DivisionId);
                        $("#ProjectId").val(response.ProjectId);
                    }
                    if (self.ActionType() != "ADD") {
                        self.IsInvoiceUploaded(true);
                    }
                    
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Network Error, try again later.").dismissOthers();
                }
            });
        }
    };
    
    self.InvoiceDocumentChangeEvent = function (vvm, event) {
        var _file = event.target.files[0];// FileList object
        if (_file != undefined && _file.size > 0) {
            self.IsInvoiceUploaded(true);
            return true;
        }
        else {
            self.IsInvoiceUploaded('');
            alertify.error("Please upload scanned Invoice document.");
            return false;
        }
    };

    self.ValidateProjectInvoiceDetail = function () {
        if ($("#invoice-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var _projectId = self.InvoiceVM().ProjectId();
            var _invTypeId = self.InvoiceVM().InvoiceTypeId();
            var _projectStatusId = self.InvoiceVM().ProjectStatusId();
            var _IsFinal = self.InvoiceVM().IsFinalBill();
            var flag = true;
            if (parseInt(_invTypeId) == 1) {
                if (parseInt(_projectStatusId) == 1) {
                    if (_IsFinal == "0") {
                        var _completionDate = self.InvoiceVM().CompletionDate();

                        if (_completionDate != undefined && _completionDate != '' && _completionDate != null && typeof (_completionDate) == 'string') {
                            var _cdate1 = new Date(parseInt(_completionDate.replace('/Date(', '')));
                            _cdate1.setHours(0, 0, 0, 0)
                            var _today = new Date();
                            _today.setHours(0, 0, 0, 0);
                            if (_cdate1 < _today) {
                                flag = false;
                                alertify.error("Bill should be raised till completion date except Final/Security.");
                            }
                        }
                        else {
                            alertify.error("Please update project detail, completion date.");
                        }
                    }
                    else {
                        flag = false;
                        alertify.error("Please update project status as completed for final bill.");
                    }
                }
                else if (parseInt(_projectStatusId) == 5) {
                    if (_IsFinal == "0") {
                        flag = false;
                        alertify.error("Please set Is Final Bill as YES.");
                    }
                }
            }
            else {
                if (parseInt(_invTypeId) == 3 && parseInt(_projectStatusId) != 3) {
                    flag = false;
                    alertify.error("Please update project status as closed for refund.");
                }
            }

            if (flag) {
                if (parseInt(_projectId) > 0) {
                    $.ajax({
                        url: '/Authority/Project/ValidateProjectInvoice',
                        type: "POST",
                        data: { ProjectId: _projectId, ActionType: "MILESTONE" },
                        success: function (response) {
                            if (response.StatusId == 0) {
                                alertify.alert('Project Info', response.Message, function () { alertify.success('Ok'); });
                            }
                            else {
                                //self.SaveProjectInvoiceInfoDetail();
                                $.ajax({
                                    url: '/Authority/Project/ValidateProjectInvoice',
                                    type: "POST",
                                    data: { ProjectId: _projectId, ActionType: "PAIDINVOICE" },
                                    success: function (response) {
                                        if (response.StatusId == 0) {
                                            alertify.alert('Project Info', response.Message, function () { alertify.success('Ok'); });
                                        }
                                        else {
                                            self.SaveProjectInvoiceInfoDetail();
                                        }
                                    }
                                });
                            }
                        }
                    });
                }
                else {
                    alertify.error("Please select contract bond.");
                }
            }
            else {
                //alertify.error("Bill should be raised till completion date except Security.");
            }
        }
        else {
            $("#invoice-container").validationEngine({});
        }
    };

    self.ValidatePaidInvoice = function () {
        var _projectId = self.InvoiceVM().ProjectId();
        if (parseInt(_projectId) > 0) {
            $.ajax({
                url: '/Authority/Project/ValidateProjectInvoice',
                type: "POST",
                data: { ProjectId: _projectId, ActionType: "PAIDINVOICE" },
                success: function (response) {
                    if (response.StatusId == 0) {
                        alertify.alert('Project Info', response.Message, function () { alertify.success('Ok'); });
                    }
                    else {
                        self.SaveProjectInvoiceInfoDetail();
                    }
                }
            });
        }
        else {
            alertify.error("Please select contract bond.");
        }
    };

    self.SaveProjectInvoiceInfoDetail = function () {
        if (self.ActionType() == "EDIT") {
            //$('#StatusId').val(1);
            self.InvoiceVM().StatusId(1);
            self.InvoiceVM().DivisionId(self.DivisionId());
            self.InvoiceVM().ProjectId(self.ProjectId());
            var _EntryDate = self.InvoiceVM().EntryDate();
            var _CreatedDate = self.InvoiceVM().CreatedDate();
            if (_EntryDate != undefined && _EntryDate != '' && _EntryDate != null && typeof (_EntryDate) == 'string') {
                self.InvoiceVM().EntryDate(new Date(parseInt(_EntryDate.replace('/Date(', ''))));
            }
            if (_CreatedDate != undefined && _CreatedDate != '' && _CreatedDate != null && typeof (_CreatedDate) == 'string') {
                self.InvoiceVM().CreatedDate(new Date(parseInt(_CreatedDate.replace('/Date(', ''))));
            }
        }
        var _invoiceTypeId = self.InvoiceVM().InvoiceTypeId();
        var _grossAmount = self.InvoiceVM().GrossAmount();
        var _budgetBalance = self.InvoiceVM().BudgetBalance();
        var _cbAmount = self.InvoiceVM().TotalBondAmount();
        var _totalUptodateAmount = self.InvoiceVM().TotalUptodateAmount();
        var _balance = parseFloat(_cbAmount) - parseFloat(_grossAmount);
        if (_balance <= 0) {
            self.InvoiceVM().BondBalance(0);
        }
        else {
            self.InvoiceVM().BondBalance(parseFloat(_balance).toFixed(2));
        }
        
        if (parseFloat(_totalUptodateAmount) == 0) {
            self.InvoiceVM().TotalPaidAmount(_grossAmount);  
        }
        else {
            self.InvoiceVM().TotalPaidAmount(_totalUptodateAmount);
        }
        var flag = self.ActionType() == "VIEW" ? true : ((parseInt(_invoiceTypeId) == 3 || parseInt(_invoiceTypeId) == 4) ? true : (parseFloat(_budgetBalance) >= parseFloat(_grossAmount)));
        var cbflag = (parseFloat(_grossAmount) > parseFloat(_cbAmount)) ? false : true;
        var _action = self.ActionType() == "VIEW" ? "SAVESTATUS" : "SAVEINVOICE";
        self.InvoiceVM().ActionType(_action);
        if (cbflag == false) {
            alertify.alert("Project Invoice", "Bill Amount is greater than Contract Bond Amount.");
            return false;
        }
        if (flag) {
            var formData = new FormData($("#invoice-container").get(0));
            if (formData != null) {
                $.ajax({
                    url: '/Authority/Project/SaveProjectInvoice',
                    type: "POST",
                    data: formData,
                    contentType: false,
                    enctype: 'multipart/form-data',
                    processData: false,
                    success: function (response) {
                        if (response != null && response != '') {
                            if (response.ReturnType == "SUCCESS") {
                                alertify.alert('Bill/Invoice Info', 'Data saved successfully!', function () { window.location.reload(true); });
                            }
                            else {
                                alertify.error(response.ReturnType);
                            }
                        }
                    }
                });
            }
        }
        else {
            alertify.alert("Project Invoice", "WorkCode Budget Balance is less than Bill Amount.");
        }
    };

    //self.ValidateProjectInvoiceDetail = function () {
    //    if ($("#invoice-container").validationEngine('validate', { validateNonVisibleFields: false })) {
    //        var _projectId = self.InvoiceVM().ProjectId();
    //        var _invTypeId = self.InvoiceVM().InvoiceTypeId();
    //        var _projectStatusId = self.InvoiceVM().ProjectStatusId();
    //        if (parseInt(_invTypeId) == 1 || parseInt(_projectStatusId) == 5) {
    //            if (parseInt(_projectId) > 0) {
    //                $.ajax({
    //                    url: '/Authority/Project/ValidateProjectInvoice',
    //                    type: "POST",
    //                    data: { ProjectId: _projectId, ActionType: "MILESTONE" },
    //                    success: function (response) {
    //                        if (response.StatusId == 0) {
    //                            alertify.alert('Project Info', response.Message, function () { alertify.success('Ok'); });
    //                        }
    //                        else {
    //                            //SaveProjectInvoiceInfoDetail();
    //                            self.SaveProjectInvoiceInfoDetail();
    //                        }
    //                    }
    //                });
    //            }
    //            else {

    //            }
    //        }
    //        else {
    //            alertify.error("Bill should be raised till completion date except Security.");
    //        }
    //    }
    //    else {
    //        $("#invoice-container").validationEngine({});
    //        //alert("validate");
    //    }
    //}

    //self.SaveProjectInvoiceInfoDetail = function () {
    //    if (self.ActionType() == "EDIT") {
    //        //$('#StatusId').val(1);
    //        self.InvoiceVM().StatusId(1);
    //        self.InvoiceVM().DivisionId(self.DivisionId());
    //        self.InvoiceVM().ProjectId(self.ProjectId());
    //        var _EntryDate = self.InvoiceVM().EntryDate();
    //        var _CreatedDate = self.InvoiceVM().CreatedDate();
    //        if (_EntryDate != undefined && _EntryDate != '' && _EntryDate != null && typeof (_EntryDate) == 'string') {
    //            self.InvoiceVM().EntryDate(new Date(parseInt(_EntryDate.replace('/Date(', ''))));
    //        }
    //        if (_CreatedDate != undefined && _CreatedDate != '' && _CreatedDate != null && typeof (_CreatedDate) == 'string') {
    //            self.InvoiceVM().CreatedDate(new Date(parseInt(_CreatedDate.replace('/Date(', ''))));
    //        }
    //    }

    //    var _grossAmount = self.InvoiceVM().GrossAmount();
    //    var _budgetBalance = self.InvoiceVM().BudgetBalance();
    //    var flag = self.ActionType() == "VIEW" ? true : (parseFloat(_budgetBalance) >= parseFloat(_grossAmount));
    //    var _action = self.ActionType() == "VIEW" ? "SAVESTATUS" : "SAVEINVOICE";
    //    self.InvoiceVM().ActionType(_action);
    //    if (flag) {
    //        var formData = new FormData($("#invoice-container").get(0));
    //        if (formData != null) {
    //            $.ajax({
    //                url: '/Authority/Project/SaveProjectInvoice',
    //                type: "POST",
    //                data: formData,
    //                contentType: false,
    //                enctype: 'multipart/form-data',
    //                processData: false,
    //                success: function (response) {
    //                    if (response != null && response != '') {
    //                        alertify.alert('Bill/Invoice Info', 'Data saved successfully!', function () { window.location.reload(true); });
    //                    }
    //                }
    //            });
    //        }
    //    }
    //    else {
    //        alertify.alert("Project Invoice", "WorkCode Budget Balance is less than Bill Amount.");
    //    }
    //}

    self.ValidateProjectRefundInvoice = function () {
        if ($("#invoice-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            var _projectId = self.InvoiceVM().ProjectId();
            var _invTypeId = self.InvoiceVM().InvoiceTypeId();
            var _projectStatusId = self.InvoiceVM().ProjectStatusId();
            if (parseInt(_projectStatusId) == 3) {
                if (parseInt(_projectId) > 0) {
                    $.ajax({
                        url: '/Authority/Project/ValidateProjectInvoice',
                        type: "POST",
                        data: { ProjectId: _projectId, ActionType: "MILESTONE" },
                        success: function (response) {
                            if (response.StatusId == 0) {
                                alertify.alert('Project Info', response.Message, function () { alertify.success('Ok'); });
                            }
                            else {
                                //SaveProjectInvoiceInfoDetail();
                                self.SaveProjectRefundInvoiceInfoDetail();
                            }
                        }
                    });
                }
                else {
                    //TO DO
                }
            }
            else {
                alertify.error("Please update project status as CLOSED");
            }
        }
        else {
            $("#invoice-container").validationEngine({});
            //alert("validate");
        }
    };

    self.SaveProjectRefundInvoiceInfoDetail = function () {
        if (self.ActionType() == "EDITREFUND") {
            //$('#StatusId').val(1);
            self.InvoiceVM().StatusId(1);
            self.InvoiceVM().DivisionId(self.DivisionId());
            self.InvoiceVM().ProjectId(self.ProjectId());
            var _EntryDate = self.InvoiceVM().EntryDate();
            var _CreatedDate = self.InvoiceVM().CreatedDate();
            if (_EntryDate != undefined && _EntryDate != '' && _EntryDate != null && typeof (_EntryDate) == 'string') {
                self.InvoiceVM().EntryDate(new Date(parseInt(_EntryDate.replace('/Date(', ''))));
            }
            if (_CreatedDate != undefined && _CreatedDate != '' && _CreatedDate != null && typeof (_CreatedDate) == 'string') {
                self.InvoiceVM().CreatedDate(new Date(parseInt(_CreatedDate.replace('/Date(', ''))));
            }
        }

        var _grossAmount = self.InvoiceVM().GrossAmount();
        var _budgetBalance = self.InvoiceVM().BudgetBalance();
        var flag = true; //self.ActionType() == "VIEW" ? true : (parseFloat(_budgetBalance) >= parseFloat(_grossAmount));
        var _action = self.ActionType() == "VIEW" ? "SAVESTATUS" : "SAVEINVOICE";
        self.InvoiceVM().ActionType(_action);
        if (flag) {
            var formData = new FormData($("#invoice-container").get(0));
            if (formData != null) {
                $.ajax({
                    url: '/Authority/Project/SaveProjectInvoice',
                    type: "POST",
                    data: formData,
                    contentType: false,
                    enctype: 'multipart/form-data',
                    processData: false,
                    success: function (response) {
                        if (response != null && response != '') {
                            alertify.alert('Bill/Invoice Info', 'Data saved successfully!', function () { window.location.reload(true); });
                        }
                    }
                });
            }
        }
        else {
            alertify.alert("Project Invoice", "WorkCode Budget Balance is less than Bill Amount.");
        }
    };

    self.ClearProjectInvoiceData = function () {
        //TO DO
    };

    self.ApproveProjectInvoiceDetail = function () {
        self.InvoiceVM().StatusId(2);
        self.InvoiceVM().ApprovalDate(new Date().toJSON());
        self.InvoiceVM().ApproverRemarks("APPROVED");
        self.SaveProjectInvoiceInfoDetail();
    };

    self.RejectProjectInvoiceDetail = function () {
        self.InvoiceVM().StatusId(3);
        self.InvoiceVM().ApprovalDate(new Date().toJSON());
        self.InvoiceVM().ApproverRemarks("REJECTED");
        self.SaveProjectInvoiceInfoDetail();
    };
}
