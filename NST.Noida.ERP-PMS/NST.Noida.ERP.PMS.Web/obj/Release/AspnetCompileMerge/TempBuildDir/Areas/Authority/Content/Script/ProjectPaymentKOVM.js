var InvoiceDetail = function (projectId, invoiceId, dataType) {
    var self = this;
    self.inv_Id = ko.observable(invoiceId);
    self.inv_pro_ProjectId = ko.observable(projectId);
    self.inv_InvoiceNo = ko.observable();
    self.inv_InvoiceDate = ko.observable();
    self.inv_InvoiceAmount = ko.observable(0);
    self.inv_CGST = ko.observable(0);
    self.inv_SGST = ko.observable(0);
    self.inv_IGST = ko.observable(0);
    self.inv_CGST_out = ko.observable(0);
    self.inv_SGST_out = ko.observable(0);
    self.inv_IGST_out = ko.observable(0);
    // self.inv_TotalAmount = ko.observable();
    self.inv_AmountPaid = ko.observable();
    //self.inv_AmountPaidDate = ko.observable();
    self.inv_AmountPaidDate = ko.observable();
    self.inv_Process = ko.observable(invoice_Process_UnPaid);
    self.inv_TotalAmount = ko.computed(function () {
        return Number(self.inv_InvoiceAmount()) + (Number(self.inv_CGST()) + Number(self.inv_SGST()) + Number(self.inv_IGST()) - (Number(self.inv_CGST_out()) + Number(self.inv_SGST_out()) + Number(self.inv_IGST_out())));
    });
    self.inv_SystemCreatedDate = ko.observable();
    self.inv_LastModifiedDate = ko.observable();
    self.inv_AddedBy = ko.observable();
    self.inv_UpdatedBy = ko.observable();
    self.inv_IsActive = ko.observable(1);// 1 for active
    self.isEditable = ko.observable(true);
    self.data_Type = ko.observable(dataType);

    self.inv_InvoicePath = ko.observable();
    self.inv_index = ko.observable();

    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);

    self.ApprovedByPayment = ko.observable();
    self.ApproveDatePayment = ko.observable();
    self.ApprovedFlagPayment = ko.observable();

    self.GrossAmount = ko.computed(function () {
        return Number(self.inv_TotalAmount());
    });
    self.IncomeTax = ko.observable(0);
    self.LabourCess = ko.observable(0);
    self.CGST = ko.observable(0);
    self.SGST = ko.observable(0);
    self.IGST = ko.observable(0);
    self.Security = ko.observable(0);
    self.MiscellaneousDeposit = ko.observable(0);

    self.OtherDeductionOrRecoveryAmount = ko.observable(0);
    // self.NetAmount = ko.observable(0);

    self.NetAmount = ko.computed(function () {
        // return Number(self.inv_InvoiceAmount()) + Number(self.inv_CGST()) + Number(self.inv_SGST()) + Number(self.inv_IGST());
        var amountreturn = Number(self.GrossAmount()) - Number(self.IncomeTax()) - Number(self.LabourCess()) - Number(self.CGST()) - Number(self.SGST()) - Number(self.IGST()) - Number(self.Security()) - Number(self.MiscellaneousDeposit()) - Number(self.OtherDeductionOrRecoveryAmount());
        if (parseFloat(amountreturn) < 0) {
            alertify.error("Net Amount should be greater then zero.").dismissOthers();
            self.IncomeTax(0); self.IncomeTax(0); self.LabourCess(0); self.CGST(0); self.SGST(0); self.IGST(0);
            self.Security(0); self.MiscellaneousDeposit(0); self.OtherDeductionOrRecoveryAmount(0);
        }
        else {
            return amountreturn;
        }

        //return Number(self.GrossAmount()) - Number(self.IncomeTax())- Number(self.LabourCess())- Number(self.CGST()) - Number(self.SGST())- Number(self.IGST()) - Number(self.Security()) - Number(self.MiscellaneousDeposit()) - Number(self.OtherDeductionOrRecoveryAmount());
    });
    self.IsGSTorIGST = ko.observable("1");
    self.IsGSTorIGST_out = ko.observable("1");
}


// Add New Payment Invoice
var ProjectPaymentHeadKOVM = function () {

    var self = this;
    self.visible = ko.observable(false);
    self.AddInvDetail = function () {
        if (paymentVM.pro_ProjectId() > 0) {
            $("#InvoiceHeader").show();
            paymentVM.InvoiceDetailsHeaderList.push(new InvoiceDetail(paymentVM.pro_ProjectId(), 0, 'created'));
        }
        //else
        //alertify.error("Create a project to proceed.").dismissOthers();
    }
}

var ProjectPaymentVVM = function () {
    var self = this;
    self.pro_ProjectId = ko.observable();

    self.InitializeBasicInfo = function () {
        //self.SearchPaymentChecklist();
    }


    self.SearchPaymentChecklist = function () {
        //var dataToSend = ko.toJS(self.TaxReport());
        var grid = jQuery("#ProjectPaymentReport").kendoGrid({
            "columns": [
                { "title": "Division Id", "field": "DivisionId", "hidden": true, "encoded": true, "headerAttributes": { "data-field": "DivisionId", "data-title": "DivisionId" } },
                { "title": "Division", "field": "Division", "encoded": true, "headerAttributes": { "data-field": "Division", "data-title": "Division" } },
                { "title": "Exp Voucher", "field": "ExVoucherNo", "encoded": true, "headerAttributes": { "data-field": "ExVoucherNo", "data-title": "Exp VoucherNo" } },
                { "title": "Pay Voucher", "field": "PyVoucherNo", "encoded": true, "headerAttributes": { "data-field": "PyVoucherNo", "data-title": "Pay VoucherNo" } },
                { "title": "Payment Date", "field": "PyVoucherDate", "encoded": true, template: "#= kendo.toString(kendo.parseDate(PyVoucherDate, 'yyyy-MM-dd'), 'dd-MM-yyyy') #", "headerAttributes": { "data-field": "PyVoucherNo", "data-title": "Pay VoucherNo" } },
                { "title": "BankCode", "field": "BankBranchCode", "encoded": true, "headerAttributes": { "data-field": "BankBranchCode", "data-title": "BankBranchCode" } },
                { "title": "PartyCode", "field": "PartyCode", "encoded": true, "headerAttributes": { "data-field": "PartyCode", "data-title": "Pay VoucherNo" } },
                { "title": "Party Name", "field": "PartyName", "encoded": true, "headerAttributes": { "data-field": "PartyName", "data-title": "Pay VoucherNo" } },
                { "title": "CBNo", "field": "ContractBondNo", "encoded": true, "template": "<span>#=ContractBondNo#,<br> WorkName: #=ContractWorkName#</span>" },
                { "title": "Workcode", "field": "Workcode", "encoded": true, "headerAttributes": { "data-field": "Workcode", "data-title": "Workcode" } },
                { "title": "Taxable Amt", "field": "TaxableAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "TaxableAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "TaxableAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "CGST", "field": "CGSTAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "CGSTAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "SGST", "field": "SGSTAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "SGSTAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "IGST", "field": "IGSTAmount", "encoded": true, "format": "{0:n0}", attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "IGSTAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Gross Amt", "field": "GrossAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "GrossAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "GrossAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "TDS", "field": "TDSAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "TDSAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "TDSAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Labour Cess", "field": "LabourCess", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "LabourCess", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "LabourCess", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "CGST(1%)", "field": "CGSTTDS", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "CGSTTDS", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "CGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "SGST(1%)", "field": "SGSTTDS", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "SGSTTDS", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "SGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "IGST(2%)", "field": "IGSTTDS", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "IGSTTDS", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "IGSTTDS", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Security", "field": "SecurityAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "SecurityAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "SecurityAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Withheld Amt", "field": "WithheldAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "WithheldAmount", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "WithheldAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Pmt Deduction", "field": "PermanentDeduction", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PermanentDeduction", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "PermanentDeduction", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "Net Amount", "field": "PaidAmount", "encoded": true, "format": "{0:n0}", "headerAttributes": { "data-field": "PaidAmount", "data-title": "Amount" }, attributes: { style: "text-align: right;" }, "footerTemplate": "#=kendo.toString(sum, '0.00')#", "field": "PaidAmount", "format": "{0:n}", "encoded": true, "aggregates": ["sum"], "footerAttributes": { "class": "txt-rt" } },
                { "title": "PAN", "field": "PAN", "encoded": true, "headerAttributes": { "data-field": "PAN", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" } },
                { "title": "GSTNo", "field": "GSTNo", "encoded": true, "headerAttributes": { "data-field": "GSTNo", "data-title": "Tax Amount" }, attributes: { style: "text-align: right;" } },               
            ],
            "toolbar": ["excel"],
            "excel": { "fileName": "PaymentChecklist.xlsx", "filterable": true, "allPages": true, "proxyURL": "https://fms.mynoida.in/Budget/export" },
            "excelExport": self.ExportExcelWithHeading,
            "pageable": { "input": true, "buttonCount": 5, pageSizes: [50, 100, 500] }, resizable: true,
            "sortable": true, "filterable": true, "scrollable": { "height": "200px" },
            "messages": { "noRecords": "No records available." },
            "dataSource": {
                "type": "aspnetmvc-ajax",
                //"transport": { "read": { "url": "/Report/GetChecklistReportAsDataSource", "data": self.FilterSearchParameter } },
                "transport": { "read": { "url": "/Authority/Report/GetChecklistReportAsDataSource"} },
                "pageSize": 10, "page": 1, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "aggregate": [
                    { "field": "GrossAmount", "aggregate": "sum" },
                    { "field": "TaxableAmount", "aggregate": "sum" },
                    { "field": "CGSTAmount", "aggregate": "sum" },
                    { "field": "SGSTAmount", "aggregate": "sum" },
                    { "field": "IGSTAmount", "aggregate": "sum" },
                    { "field": "PaidAmount", "aggregate": "sum" },
                    { "field": "TDSAmount", "aggregate": "sum" },
                    { "field": "PermanentDeduction", "aggregate": "sum" },
                    { "field": "WithheldAmount", "aggregate": "sum" },
                    { "field": "OtherDeduction", "aggregate": "sum" },
                    { "field": "CGSTTDS", "aggregate": "sum" },
                    { "field": "SGSTTDS", "aggregate": "sum" },
                    { "field": "IGSTTDS", "aggregate": "sum" },
                    { "field": "LabourCess", "aggregate": "sum" },
                    { "field": "SecurityAmount", "aggregate": "sum" },
                    { "field": "PenaltyAmount", "aggregate": "sum" },
                    { "field": "TEReportDeduction", "aggregate": "sum" }
                ],
                "schema": {
                    "data": "Data",
                    "total": "Total",
                    "model": {
                        "fields": {
                            "DivisionId": { "type": "number" },
                            "Division": { "type": "string" },
                            "ExVoucherNo": { "type": "string" },
                            "PyVoucherNo": { "type": "string" },
                            "BankBranchCode": { "type": "string" },
                            "PartyCode": { "type": "string" },
                            "PartyName": { "type": "string" },
                            "ContractBondNo": { "type": "string" },
                            "Workcode": { "type": "string" },
                            "WorkcodeDescription": { "type": "string" },
                            "PaidAmount": { "type": "number", "defaultValue": null },
                            "TDSAmount": { "type": "number" },
                            "TaxableAmount": { "type": "number" },
                            "CGSTAmount": { "type": "number" },
                            "SGSTAmount": { "type": "number" },
                            "IGSTAmount": { "type": "number" },
                            "GrossAmount": { "type": "number" },
                            "PermanentDeduction": { "type": "number" },
                            "WithheldAmount": { "type": "number" },
                            "OtherDeduction": { "type": "number" },
                            "CGSTTDS": { "type": "number" },
                            "SGSTTDS": { "type": "number" },
                            "IGSTTDS": { "type": "number" },
                            "LabourCess": { "type": "number" },
                            "SecurityAmount": { "type": "number" },
                            "PenaltyAmount": { "type": "number" },
                            "PyVoucherDate": { "type": "date" }
                        }
                    }
                }
            },
            "dataBound": function () {
                for (var i = 0; i < this.columns.length; i++) {
                    this.autoFitColumn(i);
                }
            }
        }).data("kendoGrid");
    }

    self.ExportExcelWithHeading = function (e) {
        var flag = $('#DivisionDropDown').val();
        var hname = "All";
        var hnameSubstring = " [ From " + $('#StartDate').val() + " To " + $('#EndDate').val() + " ]";
        if (flag != "" && flag != undefined) {
            hname = $('#DivisionDropDown').data("kendoDropDownList").text() + " Checklist " + hnameSubstring;
        }
        else {
            hname = "All Division Checklist " + hnameSubstring;
        }

        var sheet = e.workbook.sheets[0];
        sheet.frozenRows = 2;
        sheet.mergedCells = ["A1:V1"];
        sheet.name = "Payment Checklist";

        var myHeaders = [{
            value: hname.toUpperCase(),
            textAlign: "center",
            background: "#7a7a7a",
            color: "#ffffff",
            font: "bold",
            fontSize: 16,
            border: 1,
            borderColor: "#000"
        }];

        sheet.rows.splice(0, 0, { cells: myHeaders, type: "header", height: 30 });
    }
}
