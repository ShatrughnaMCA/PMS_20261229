var InvoiceVM = function (data) {
    var self = this;
    self.InvoiceNo = ko.observable();

    self.WorkDepartmentId = ko.observable();
    self.ProjectId = ko.observable();
    self.ProjectName = ko.observable();
    self.PartyId = ko.observable();
    self.WorkCode = ko.observable();
    self.VendorCode = ko.observable();
    self.VendorName = ko.observable();
    self.VendorAddress = ko.observable();
    self.InvoiceCode = ko.observable();
    self.InvoiceDate = ko.observable();
    self.InvoiceBillAmount = ko.observable();
    self.BankName = ko.observable();
    self.AccountNo = ko.observable();
    self.IFSCCode = ko.observable();

    self.PartyInvoiceList = ko.observable();
    self.InvoiceBillList = ko.observable();
    self.AttachmentList = ko.observable();
}

var InvoiceChargeVM = function (charge) {
    var self = this;
    self.ChargeId = ko.observable();
    self.ChargeDescription = ko.observable();
    self.IsAdd = ko.observable();
    self.IsPercentage = ko.observable();
    self.IsDescription = ko.observable();
    self.AdditionalAmount = ko.observable();
    self.ChargeType = ko.observable();

    if (charge != null)
        ko.mapping.fromJS(charge, {}, self);
}

var InvoiceDeductionVM = function (charge) {
    var self = this;
    self.ChargeId = ko.observable();
    self.ChargeDescription = ko.observable();
    self.IsAdd = ko.observable();
    self.IsPercentage = ko.observable();
    self.IsDescription = ko.observable();
    self.AdditionalAmount = ko.observable();

    if (charge != null)
        ko.mapping.fromJS(charge, {}, self);
}

var InvoiceDocumentVM = function (data) {
    var self = this;
    self.Id = ko.observable();
    self.SNo = ko.observable();
    self.InvoiceNo = ko.observable();
    self.DocumentId = ko.observable();
    self.DocumentTypeId = ko.observable();
    self.DocumentName = ko.observable();
    self.DocumentType = ko.observable();
    self.InvoiceDocument = ko.observableArray([]);

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var InvoiceGridVM = function (data) {
    var self = this;
    self.SNo = ko.observable();
    self.ServiceName = ko.observable();
    self.WorkCodeId = ko.observable();
    self.NetAmount = ko.observable();
    self.EducationCess = ko.observable();
    self.LabourCess = ko.observable();
    self.OtherCess = ko.observable();
    self.TaxInPercent = ko.observable();
    self.CgstInPercent = ko.observable();
    self.SgstInPercent = ko.observable();
    self.IgstInPercent = ko.observable();
    self.EducationCessInPercent = ko.observable();
    self.LabourCessInPercent = ko.observable();
    self.OtherCessInPercent = ko.observable();

    self.IsDisabled = ko.observable(false);
    self.IsGSTDisabled = ko.observable(false);

    self.CGST = ko.computed(function () {

        if (self.CgstInPercent() != undefined && self.CgstInPercent() > 0) {
            self.IgstInPercent(0);
            self.IsDisabled(true);
            return (self.NetAmount() * self.CgstInPercent()) / 100;;
        }
        else {
            self.IsDisabled(false);
            return 0;
        }

    }, self);

    self.SGST = ko.computed(function () {

        if (self.SgstInPercent() != undefined && self.SgstInPercent() > 0) {
            self.IgstInPercent(0);
            return (self.NetAmount() * self.SgstInPercent()) / 100;
        }
        else {
            return 0;
        }

    }, self);

    self.IGST = ko.computed(function () {
        if ((self.CgstInPercent() == undefined || self.CgstInPercent() == "" || self.CgstInPercent() == 0)
            && (self.SgstInPercent() == undefined || self.SgstInPercent() == "" || self.SgstInPercent() == 0)) {
            if (self.IgstInPercent() != undefined && self.IgstInPercent() > 0) {

                self.CgstInPercent(0);
                self.SgstInPercent(0);
                self.IsGSTDisabled(true);

                return (self.NetAmount() * self.IgstInPercent()) / 100;;
            }
            else {
                self.IsGSTDisabled(false);
                return 0;
            }
        }
        else {
            self.IgstInPercent(0);
            return 0;
        }

    }, self);

    if (data != null) ko.mapping.fromJS(data, {}, self);
}

var GeneratedInvoiceVM = function (data) {
    var self = this;
    self.SNo = ko.observable();
    self.BookingNo = ko.observable();
    self.InvoiceNo = ko.observable();
    self.PartyCode = ko.observable();
    self.GrossAmount = ko.observable();
    self.Tax = ko.observable();
    self.NetAmount = ko.observable();
    self.Status = ko.observable();
    self.InvoiceBillAmount = ko.observable();
    self.InvoiceDate = ko.observable();

    self.InvoiceItemList = ko.observableArray([]);

    if (data != null) ko.mapping.fromJS(data, {}, self);
}

var InvoiceChargeTypeVM = function (data) {
    var self = this;
    self.Text = ko.observable();
    self.Value = ko.observable();

    if (data != null) ko.mapping.fromJS(data, {}, self);
}

var InvoiceVVM = function (charges) {
    var self = this;
    self.InvoiceModel = ko.observable(new InvoiceVM());
    self.InvoiceChargeModel = ko.observable(new InvoiceChargeVM());
    self.InvoiceChargeTypeModel = ko.observable(new InvoiceChargeTypeVM());
    self.InvoiceDeductionModel = ko.observable(new InvoiceDeductionVM());
    self.InvoiceDocumentModel = ko.observable(new InvoiceDocumentVM());

    self.WorkDepartmentId = ko.observable();
    self.ProjectId = ko.observable();
    self.ProjectName = ko.observable();
    self.PartyId = ko.observable();
    self.WorkCode = ko.observable();
    self.VendorCode = ko.observable();
    self.PartyCode = ko.observable();
    self.VendorName = ko.observable();
    self.VendorAddress = ko.observable();
    self.InvoiceCode = ko.observable();
    self.InvoiceDate = ko.observable();
    self.InvoiceBillAmount = ko.observable();
    self.BankName = ko.observable();
    self.AccountNo = ko.observable();
    self.IFSCCode = ko.observable();


    self.BookingNo = ko.observable();
    self.InvoiceNo = ko.observable();

    self.ServiceName = ko.observable();
    self.NetAmount = ko.observable();
    self.CGST = ko.observable();
    self.SGST = ko.observable();
    self.IGST = ko.observable();
    self.EducationCess = ko.observable();
    self.LabourCess = ko.observable();
    self.OtherCess = ko.observable();

    self.DocumentRefId = ko.observable();

    self.GeneratedInvoiceList = ko.observableArray([]);
    self.ItemGridIndex = 0;

    self.InvoiceGridModel = ko.observable(new InvoiceGridVM());
    self.InvoiceGridListModel = ko.observableArray([]);
    self.InvoiceChargeList = ko.observableArray([]);
    self.TaxDeductionList = ko.observableArray([]);
    self.TaxDeductionList.push(new InvoiceDeductionVM());
    self.InvoiceDocumentList = ko.observableArray([]);
    self.InvoiceBillDocumentList = ko.observableArray([]);
    self.InvoiceChargeDropDown = ko.observable([]);
    self.InvoiceDeductionDropDown = ko.observable([]);
    self.InvoiceDocumentDropDown = ko.observable([]);
    self.WorkCodeDropDown = ko.observable([]);
    self.WorkCodeId = ko.observable();

    self.PartyInvoiceList = ko.observable();
    self.InvoiceBillList = ko.observable();
    self.AttachmentList = ko.observable();
    self.InvoiceItemList = ko.observableArray([]);
    self.PartyInvoice = ko.observable();
    self.InvoiceDocument = ko.observable();

    self.InvoiceGrossAmount = ko.computed(function () {
        if (self.InvoiceGridListModel().length > 0) {
            var tl = self.InvoiceGridListModel().length;

            var tx = 0;
            var netamount = 0;
            for (var i = 0; i < tl; i++) {
                var inv = self.InvoiceGridListModel()[i];
                var nmt = (inv.NetAmount() == undefined || inv.NetAmount() == "") ? 0 : inv.NetAmount();
                var ctx = (inv.CGST() == undefined || inv.CGST() == "") ? 0 : inv.CGST();
                var stx = (inv.SGST() == undefined || inv.SGST() == "") ? 0 : inv.SGST();
                var itx = (inv.IGST() == undefined || inv.IGST() == "") ? 0 : inv.IGST();
                var etx = (inv.EducationCess() == undefined || inv.EducationCess() == "") ? 0 : inv.EducationCess();
                var ltx = (inv.LabourCess() == undefined || inv.LabourCess() == "") ? 0 : inv.LabourCess();
                var otx = (inv.OtherCess() == undefined || inv.OtherCess() == "") ? 0 : inv.OtherCess();
                netamount += parseInt(nmt);
                tx += (parseInt(ctx) + parseInt(stx) + parseInt(itx) + parseInt(etx) + parseInt(ltx) + parseInt(otx));

            }
            return (parseInt(tx) + parseInt(netamount));
        }
        else {
            return 0;
        }
    }, self);

    self.IsInvoiceGridListAdd = function (index) {

        var rowno = self.InvoiceGridListModel().length;
        var lr = self.InvoiceGridListModel()[rowno - 1];
        if (lr != undefined) {
            var lastIndex = self.InvoiceGridListModel().lastIndexOf(lr);
            if (self.InvoiceGridListModel().length == 1 || lr.SNo() == index)
                return true;
            return false;
        }
        else {
            return true;
        }
    }

    self.IsInvoiceGridListRemove = function (index) {
        if (self.InvoiceGridListModel().length == 1)
            return false;
        return true;
    }

    self.InvoiceChargeTypeDropDown = ko.observable([
        { Text: "Fixed", Value: "Fixed" },
        { Text: "Percent", Value: "Percent" }
    ]);

    self.SaveNetPayable = function (obj) {

    }

    self.AddInvoiceCharge = function (item) {
        self.InvoiceChargeList.push(new InvoiceChargeVM());
    }

    self.AddInvoiceList = function (item) {
        var nitem = new InvoiceGridVM();
        if (self.InvoiceGridListModel().length == undefined) {
            self.ItemGridIndex = 1;
            nitem.SNo(1);
        }
        else {
            var invln = self.InvoiceGridListModel().length;

            var i = 1;
            $.each(self.InvoiceGridListModel(), function (index, value) {
                value.SNo(index + 1);
            });

            self.ItemGridIndex = (self.InvoiceGridListModel().length + 1);
            nitem.SNo(self.InvoiceGridListModel().length + 1);
        }

        if (item != undefined && self.InvoiceGridListModel().length > 0) {
            if (item.ServiceName() != undefined && item.ServiceName() != "" && item.NetAmount() != undefined
                && item.NetAmount() != 0 && item.NetAmount() > 0) {
                self.InvoiceGridListModel.push(nitem);
            }
            else {
                return alertify.error("Please fill/service item detail.");
            }
        }
        else {
            self.InvoiceGridListModel.push(nitem);
        }
    }

    self.DeleteInvoiceCharge = function (invoice) {
        self.InvoiceChargeList.remove(invoice);
    }

    self.AddTaxDeduction = function (item) {
        self.TaxDeductionList.push(new InvoiceDeductionVM());
    }

    self.DeleteInvoiceGridListItem = function (invoice) {
        self.InvoiceGridListModel.remove(invoice);
    }

    self.AddInvoiceDocument = function () {
        self.InvoiceDocumentList.push(new InvoiceDocumentVM());
    }

    self.DeleteInvoiceDocument = function (docs) {
        self.InvoiceDocumentList.remove(docs);
    }

    self.DeleteBillDocument = function (docs) {
        self.InvoiceBillDocumentList.remove(docs);
    }

    self.BindWorkCodeDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/ManagePayment/GetWorkCodeDropDownList',
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    }

    self.BindInvoiceChargeDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/ManagePayment/GetInvoiceChargeDetail',
            data: JSON.stringify({ IsAdd: true }),
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.InvoiceChargeDropDown);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    }

    self.BindTaxDeductionDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/ManagePayment/GeDeductionTypeList',
            data: JSON.stringify({ IsAdd: false }),
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.InvoiceDeductionDropDown);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    }

    self.BindInvoiceDocumentDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/ManagePayment/GetDocumentTypeList',
            data: JSON.stringify({ Id: 0 }),
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.InvoiceDocumentDropDown);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    }

    self.BindDepartmentDropDownList = function () {
        jQuery("#WorkDepartmentId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/ManagePayment/GetWrockCircleDropDownListAsDataSource",
                        "data": { RefId: 0 }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindProjectDropDownList = function () {
        var refid = self.WorkDepartmentId();
        refid = (refid != "" && refid != undefined) ? refid : 0;
        jQuery("#ProjectId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/ManagePayment/GetProjectDropDownListAsDataSource",
                        "data": { RefId: refid }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindPartyDropDownList = function () {
        var refid = self.WorkDepartmentId();
        refid = (refid != "" && refid != undefined) ? refid : 0;
        jQuery("#PartyId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/ManagePayment/GetPartyDropDownListAsDataSource",
                        "data": { RefId: refid }
                    }
                },
                "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        });
    };

    self.BindInvoiceChargeTypeDropDown = function () {
        var typearray = [];
        for (var i = 1; i <= 18; i++) {
            var ddl = { Text: (i + "%"), Value: i };
            typearray.push(ddl);
            self.InvoiceChargeTypeDropDown(typearray);
        }
    }

    self.BindDepartmentDropDownList();
    self.BindProjectDropDownList();
    self.BindPartyDropDownList();
    self.BindInvoiceChargeDropDown();
    self.BindTaxDeductionDropDown();
    self.BindInvoiceDocumentDropDown();
    self.BindInvoiceChargeTypeDropDown();
    self.AddInvoiceList();
    self.BindWorkCodeDropDown();

    self.GenerateBookingNo = function () {
        var dt = new Date();
        var _date = dt.getDate();
        var _month = dt.getMonth();
        _date = _date < 10 ? ("0" + _date) : _date;
        _month = _month < 10 ? ("0" + _month) : _month;

        return (dt.getFullYear() + _month.toString() + _date.toString() + dt.getHours().toString() + dt.getMinutes().toString() + dt.getSeconds());
    }

    self.BindVendorDetailsById = function () {
        var projectId = self.ProjectId();
        var partyId = self.PartyId();

        if (projectId != undefined && projectId != "") {
            $.ajax({
                type: "POST",
                dataType: "Json",
                url: '/ManagePayment/GetPartyDetailById',
                data: JSON.stringify({ ProjectId: projectId, PartyId: partyId }),
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    if (response != null) {
                        self.WorkCode(response.WorkCodeId);
                        self.AccountNo(response.PartyAccountNo);
                        self.BankName(response.BankName);
                        self.PartyCode(response.PartyCode);
                        self.BookingNo(self.GenerateBookingNo());
                    }
                    else {
                        self.WorkCode('');
                        self.VendorAddress('');
                    }
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Network Error, try again later.").dismissOthers();
                }
            });
        }
        else {
            //
        }
    }

    self.WorkDepartmentId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindProjectDropDownList();
        }
    });

    self.ProjectId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindVendorDetailsById();
        }
    });

    self.PartyId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindVendorDetailsById();
        }
    });

    self.InvoiceChargeModel().ChargeType.subscribe(function () {
        alert(self.InvoiceChargeModel().ChargeType());
    });

    self.SaveInvoiceItemList = function (invm, event) {
        if (invm.InvoiceNo() != undefined && invm.InvoiceNo() != "") {
            if (invm.InvoiceBillAmount() != undefined && invm.InvoiceBillAmount() > 0) {
                if (invm.InvoiceDate() != undefined && invm.InvoiceDate() != "") {

                    if (self.WorkDepartmentId() == undefined || self.WorkDepartmentId() == "") {
                        return alertify.error("Please select Department");
                    }
                    if (self.ProjectId() == undefined || self.ProjectId() == "") {
                        return alertify.error("Please select Project");
                    }
                    if (self.PartyId() == undefined || self.PartyId() == "") {
                        return alertify.error("Please select Party");
                    }

                    if (self.InvoiceGridListModel().length > 0) {
                        var flag = true;
                        self.InvoiceItemList.removeAll();
                        var _Invoice = new GeneratedInvoiceVM();// party invoice

                        var tx = 0;
                        var netamount = 0;

                        for (var i = 0; i < self.InvoiceGridListModel().length; i++) {
                            var inv = self.InvoiceGridListModel()[i];
                            if (inv.NetAmount() > 0 && inv.ServiceName() != "" && inv.ServiceName() != undefined) {

                                var nmt = (inv.NetAmount() == undefined || inv.NetAmount() == "") ? 0 : inv.NetAmount();
                                var ctx = (inv.CGST() == undefined || inv.CGST() == "") ? 0 : inv.CGST();
                                var stx = (inv.SGST() == undefined || inv.SGST() == "") ? 0 : inv.SGST();
                                var itx = (inv.IGST() == undefined || inv.IGST() == "") ? 0 : inv.IGST();
                                var etx = (inv.EducationCess() == undefined || inv.EducationCess() == "") ? 0 : inv.EducationCess();
                                var ltx = (inv.LabourCess() == undefined || inv.LabourCess() == "") ? 0 : inv.LabourCess();
                                var otx = (inv.OtherCess() == undefined || inv.OtherCess() == "") ? 0 : inv.OtherCess();

                                netamount += parseInt(nmt);
                                tx += (parseInt(ctx) + parseInt(stx) + parseInt(itx) + parseInt(etx) + parseInt(ltx) + parseInt(otx));

                                //self.InvoiceItemList.push(inv);
                                _Invoice.InvoiceItemList().push(inv);
                            }
                            else {
                                flag = false;
                            }
                        }

                        var ga = parseInt(tx) + parseInt(netamount);

                        if (self.BookingNo() == undefined || self.BookingNo() == "") {
                            self.BookingNo(self.GenerateBookingNo());
                        }

                        if (ga != invm.InvoiceBillAmount()) {
                            return alertify.error("Gross amount should be equal to invoice amount.");
                        }

                        _Invoice.BookingNo(self.BookingNo());
                        _Invoice.InvoiceNo(invm.InvoiceNo());
                        _Invoice.PartyCode(self.PartyCode());
                        _Invoice.GrossAmount(ga);
                        _Invoice.Tax(tx);
                        _Invoice.NetAmount(netamount);
                        _Invoice.InvoiceBillAmount(invm.InvoiceBillAmount());
                        _Invoice.InvoiceDate(invm.InvoiceDate());
                        _Invoice.Status('Draft');

                        var isDuplicateInvoice = self.GeneratedInvoiceList().find(f => f.InvoiceNo() == invm.InvoiceNo());
                        if (isDuplicateInvoice) {
                            return alertify.error("Invoice no. is already added.");
                        }

                        self.GeneratedInvoiceList.push(_Invoice);
                       // self.PartyInvoice(_Invoice);

                        if (flag == true) {

                            self.PartyInvoiceList(self.GeneratedInvoiceList());
                            self.AttachmentList(self.InvoiceDocumentList());

                            $.ajax({
                                method: "POST",
                                type: "POST",
                                dataType: "Json",
                                url: '/ManagePayment/SaveInvoiceDetail',
                                data: ko.toJSON({ invoice: self }),
                                contentType: 'application/json; charset=utf-8',
                                success: function (response) {
                                    if (response != null) {

                                        var invoiceform = new FormData($("#divinvoice").get(0));
                                        invoiceform.append("InvoiceNo", self.InvoiceNo());

                                        self.InvoiceGridListModel.removeAll();
                                    }
                                    else {
                                        //
                                    }
                                },
                                error: function (textStatus, errorThrown) {
                                    alertify.error("Network Error, try again later.").dismissOthers();
                                }
                            });
                        }
                    }
                }
                else {
                    return alertify.error("Please enter invoice date.");
                }
            }
            else {
                return alertify.error("Please enter invoice amount.");
            }
        }
        else {
            return alertify.error("Please enter invoice no.");
        }
    }

    self.GetInvoiceBookingDetails = function (invoiceBookingId) {

        if (invoiceBookingId > 0) {

            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/ManagePayment/GetInvoiceDetailById?BookingId=' + parseInt(invoiceBookingId),
                contentType: 'application/json; charset=utf-8',
                success: function (response) {

                    ko.mapping.fromJS(response.WorkDepartmentId, {}, self.WorkDepartmentId);
                    ko.mapping.fromJS(response.ProjectId, {}, self.ProjectId);
                    ko.mapping.fromJS(response.PartyId, {}, self.PartyId);

                    ko.mapping.fromJS(response.PartyInvoiceList, {}, self.GeneratedInvoiceList);
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Network Error, try again later.").dismissOthers();
                }
            });
        }
    }

    // delete invoice details.
    self.DeleteGeneratedInvoiceItem = function (invoice) {
        self.GeneratedInvoiceList.remove(invoice);
    }

    self.EditGeneratedInvoiceItem = function (invoice) {
        if (invoice != undefined) {
            if (invoice.InvoiceItemList().length > 0) {

                self.InvoiceGridListModel.removeAll();
                self.InvoiceNo(invoice.InvoiceNo());
                self.InvoiceBillAmount(invoice.InvoiceBillAmount());
                self.InvoiceDate(invoice.InvoiceDate());

                for (var i = 0; i < invoice.InvoiceItemList().length; i++) {
                    var item = invoice.InvoiceItemList()[i];
                    self.InvoiceGridListModel.push(item);
                }
            }
        }
    }

    self.AddDocumentList = function (dvm) {
        if (dvm.DocumentRefId() != undefined && dvm.DocumentRefId() != "") {

            var isExists = self.InvoiceDocumentList().find(f => f.DocumentId == dvm.DocumentRefId());
            if (!isExists) {
                var idoc = self.InvoiceDocumentDropDown().find(f => f.DocumentId() == dvm.DocumentRefId());
                var docs = {
                    DocumentId: dvm.DocumentRefId(),
                    DocumentName: idoc.DocumentName()
                };
                self.InvoiceDocumentList.push(docs);
            }
            else {
                alertify.error('Document type already added.');
            }
        }
        else {
            alertify.error('Please select document type.');
        }
    }

    self.NetAmountChangeEvent = function (obj, event) {
        if (obj.NetAmount() == undefined || obj.NetAmount() == "" || obj.NetAmount() == 0) {
            obj.NetAmount(0);
            obj.CgstInPercent(0);
            obj.CGST(0);
            obj.SgstInPercent(0);
            obj.SGST(0);
            obj.IgstInPercent(0);
            obj.IGST(0);
            obj.EducationCess(0);
            obj.LabourCess(0);
            obj.OtherCess(0);
        }
    }

    self.TaxInPercentChangeEvent = function (obj, event) {
        if (obj != undefined && obj.NetAmount() != undefined) {
            obj.CgstInPercent.subscribe(function (item) {
                var tx = obj.CgstInPercent();
                var txval = (obj.NetAmount() * obj.CgstInPercent()) / 100;
                obj.CGST(txval);
            });
        }
        else {
            alertify.error("Please enter net amount.");
        }
    }

    self.CgstInPercentChangeEvent = function (obj, event) {
        if (obj != undefined && obj.NetAmount() != undefined) {

            if (obj.IgstInPercent() == undefined || obj.IgstInPercent() == "" || obj.IgstInPercent() == 0) {
                if (obj.CgstInPercent() != undefined && obj.CgstInPercent() > 0) {
                    var tx = obj.CgstInPercent();
                    var txval = (obj.NetAmount() * obj.CgstInPercent()) / 100;
                    obj.CGST(txval);
                    obj.IgstInPercent(0);
                    obj.IGST(0);
                    obj.IsDisabled(true);
                }
                else {
                    obj.CGST(0);
                    obj.IsDisabled(false);
                }
            }
            else {
                obj.CgstInPercent(0);
                obj.CGST(0);
            }
        }
        else {
            alertify.error("Please enter NetAmount");
        }
    }

    self.SgstInPercentChangeEvent = function (obj, event) {
        if (obj != undefined && obj.NetAmount() != undefined) {

            if (obj.IgstInPercent() == undefined || obj.IgstInPercent() == "" || obj.IgstInPercent() == 0) {
                if (obj.SgstInPercent() != undefined && obj.SgstInPercent() > 0) {
                    var tx = obj.SgstInPercent();
                    var txval = (obj.NetAmount() * obj.SgstInPercent()) / 100;
                    obj.SGST(txval);
                    obj.IgstInPercent(0);
                    obj.IGST(0);
                }
                else {
                    obj.SGST(0);
                }
            }
            else {
                obj.SgstInPercent(0);
                obj.SGST(0);
            }
        }
        else {
            alertify.error("Please enter NetAmount");
        }
    }

    self.IgstInPercentChangeEvent = function (obj, event) {
        if (obj != undefined && obj.NetAmount() != undefined) {

            if ((obj.CgstInPercent() == undefined || obj.CgstInPercent() == "" || obj.CgstInPercent() == 0) && (obj.SgstInPercent() == undefined || obj.SgstInPercent() == "" || obj.SgstInPercent() == 0)) {
                if (obj.IgstInPercent() != undefined && obj.IgstInPercent() > 0) {
                    var tx = obj.IgstInPercent();
                    var txval = (obj.NetAmount() * obj.IgstInPercent()) / 100;
                    obj.IGST(txval);

                    obj.CgstInPercent(0);
                    obj.CGST(0);
                    obj.SgstInPercent(0);
                    obj.SGST(0);
                    obj.IsGSTDisabled(true);
                }
                else {
                    obj.IGST(0);
                    obj.IsGSTDisabled(false);
                }
            }
            else {
                obj.IgstInPercent(0);
                obj.IGST(0);
            }
        }
        else {
            alertify.error("Please enter NetAmount");
        }
    }

    self.fileSelect = function (elemet, event) {
        var files = event.target.files;// FileList object
        // Loop through the FileList and render image files as thumbnails.
        for (var i = 0, f; f = files[i]; i++) {

            var reader = new FileReader();

            reader.onload = (function (theFile) {
                elemet.InvoiceDocument(decodeURIComponent(theFile.name));
                return function (e) { };
            })(f);

        }
    };

    self.fileInvoiceSelect = function (elemet, event) {
        var files = event.target.files;// FileList object
        // Loop through the FileList and render image files as thumbnails.
        for (var i = 0, f; f = files[i]; i++) {

            var reader = new FileReader();

            reader.onload = (function (theFile) {
                elemet.InvoiceDocument.push({ FileName: decodeURIComponent(theFile.name), DocumentName: elemet.DocumentName, DocumentId: elemet.DocumentId });
                return function (e) { };
            })(f);

        }
    };

    self.SubmitInvoiceForm = function (model, event) {

        if (self.WorkDepartmentId != undefined && self.WorkDepartmentId != "" && self.GeneratedInvoiceList().length > 0) {

            self.PartyInvoiceList(self.GeneratedInvoiceList());
            self.AttachmentList(self.InvoiceDocumentList());
            self.InvoiceModel().PartyInvoiceList(self.GeneratedInvoiceList());
            self.InvoiceModel().AttachmentList(self.InvoiceDocumentList());

            $.ajax({
                method: "POST",
                type: "POST",
                dataType: "Json",
                url: '/ManagePayment/SubmitInvoiceDetail',
                data: ko.toJSON({ invoice: model }),
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    if (response != null) {
                        // after submit updload invoice documents
                        $("#divinvoice").submit();
                    }
                    else {
                        //
                    }
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Network Error, try again later.").dismissOthers();
                }
            });
        }
        else {
            alertify.error("Please add invoice detail.");
        }
    }

    
}


