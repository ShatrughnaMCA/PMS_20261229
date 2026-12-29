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

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var InvoiceGridVM = function (data) {
    var self = this;
    self.SNo = ko.observable();
    self.ServiceName = ko.observable();
    self.NetAmount = ko.observable();
    self.CGST = ko.observable();
    self.SGST = ko.observable();
    self.IGST = ko.observable();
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

    self.WorkCircle = ko.observable();

   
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
    //self.InvoiceGridListModel.push(new InvoiceGridVM());

    self.InvoiceChargeList = ko.observableArray([]);
    //self.InvoiceChargeList.push(new InvoiceChargeVM());

    self.TaxDeductionList = ko.observableArray([]);
    self.TaxDeductionList.push(new InvoiceDeductionVM());

    self.InvoiceDocumentList = ko.observableArray([]);
    self.InvoiceDocumentList.push(new InvoiceDocumentVM());

    self.InvoiceBillDocumentList = ko.observableArray([]);

    self.InvoiceChargeDropDown = ko.observable([]);
    self.InvoiceDeductionDropDown = ko.observable([]);
    self.InvoiceDocumentDropDown = ko.observable([]);

    self.PartyInvoiceList = ko.observable();
    self.InvoiceBillList = ko.observable();
    self.AttachmentList = ko.observable();
    self.InvoiceItemList = ko.observableArray([]);
    self.PartyInvoice = ko.observable();


    self.GetBookedInvoiceDetailById = function (bookId) {
        alert(bookId);
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/ManagePayment/GetInvoiceDetailById',
            //data: JSON.stringify({ BookingId: bookId }),
            data: { BookingId: bookId },
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self);
                ko.mapping.fromJS(response.PartyInvoiceList, {}, self.GeneratedInvoiceList);
                ////ko.mapping.fromJS(response, {}, self.TaxDeductionList);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    }





    //self.InvoiceGrossAmount = ko.observable();
    self.InvoiceGrossAmount = ko.computed(function () {
        if (self.InvoiceGridListModel().length > 0) {
            var tl = self.InvoiceGridListModel().length;
            //var _Invoice = new GeneratedInvoiceVM();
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
        //alert(self.ItemGridIndex);
        var rowno = self.InvoiceGridListModel().length;
        var lr = self.InvoiceGridListModel()[rowno - 1];
        if (lr != undefined) {
            var lastIndex = self.InvoiceGridListModel().lastIndexOf(lr); //self.HeadDetailVMs().length == (index + 1)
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
        var nitem = new InvoiceGridVM()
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

            self.ItemGridIndex = (self.InvoiceGridListModel().length + 1)
            nitem.SNo(self.InvoiceGridListModel().length + 1);
        }

        if (item != undefined && self.InvoiceGridListModel().length > 0) {
            if (item.ServiceName() != undefined && item.ServiceName() != "" && item.NetAmount() != undefined && item.NetAmount() != 0 && item.NetAmount() > 0) {
               self.InvoiceGridListModel.push(nitem);
            }
            else {
                //self.InvoiceGridListModel.push(nitem);
                return alertify.error("Please fill Item Detail");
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

    self.BindInvoiceChargeDropDown = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            //url: apiurl + '/ProjectPayment/GetInvoiceChargeDetail',
            url: '/ManagePayment/GetInvoiceChargeDetail',
            data: JSON.stringify({ IsAdd: true }),
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.InvoiceChargeDropDown);
                //ko.mapping.fromJS(response, {}, self.InvoiceChargeList);
                //ko.mapping.fromJS(response, {}, self.TaxDeductionList);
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
        //var refid = self.InvoiceModel().WorkDepartmentId(); 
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
        //var refid = self.InvoiceModel().WorkDepartmentId();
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
        //var projectId = self.InvoiceModel().ProjectId();
        //var partyId = self.InvoiceModel().PartyId();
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
                        //var bkno = (self.PartyCode() == null || self.PartyCode() == "") ? "INV" : self.PartyCode();
                        //self.BookingNo(bkno + "-" + self.GenerateBookingNo());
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

    //self.InvoiceModel().WorkDepartmentId.subscribe(function (item) {
    //    if (item != undefined && item != "") {
    //        self.BindProjectDropDownList();
    //    }
    //});

    //self.InvoiceModel().ProjectId.subscribe(function (item) {
    //    if (item != undefined && item != "") {
    //        self.BindVendorDetailsById();
    //    }
    //});
    //self.InvoiceModel().PartyId.subscribe(function (item) {
    //    if (item != undefined && item != "") {
    //        self.BindVendorDetailsById();
    //    }
    //});


    self.InvoiceChargeModel().ChargeType.subscribe(function () {
        alert(self.InvoiceChargeModel().ChargeType());
    });

    self.ChargeIdChangeEvent = function (item) {
        //alert();
    }

    self.DDLInvoiceChargeIdChangeEvent = function (obj, event) {
        //alert(obj.ChargeId());
        obj.ChargeId.subscribe(function (item) {
            if (item == "1") {
                self.InvoiceChargeTypeDropDown([]);
            }
            else {
                var typearray = [];
                for (var i = 1; i <= 18; i++) {
                    var ddl = { Text: (i + "%"), Value: i };
                    typearray.push(ddl);
                    self.InvoiceChargeTypeDropDown(typearray);
                }
            }
            var count = 0;
            $.each(self.InvoiceChargeList(), function (index, val) {
                var Codeval = 0;
                if (isNaN(val.ChargeId))
                    Codeval = val.ChargeId();
                else
                    Codeval = val.ChargeId;
                if (parseInt(Codeval) == parseInt(item)) {
                    ++count;
                }
                if (count > 1) {
                    //Common.DisplayError('Duplicate Account Code cannot be selected.');
                    alertify.error('Duplicate Charge cannot be selected.');
                    obj.ChargeId('');
                    self.InvoiceChargeList.remove(val);
                    return false;
                }
            });
        });
    }

    self.BindInvoiceChargeTypeDropDown = function () {
        var typearray = [];
        for (var i = 1; i <= 18; i++) {
            var ddl = { Text: (i + "%"), Value: i };
            typearray.push(ddl);
            self.InvoiceChargeTypeDropDown(typearray);
        }
    }

    self.SaveTempInvoiceGrid = function (invm) {
        if (invm.InvoiceNo() != undefined && invm.InvoiceNo() > 0 && invm.InvoiceDate() != undefined && invm.InvoiceDate() != "") {
            var flag = false;
            var rflag = false;
            if (self.PartyId() == undefined || self.PartyId() == "") {
                return alertify.error("Please select Party");
            }

            if (self.InvoiceGridListModel().length > 0) {
                if (self.GeneratedInvoiceList().length > 0) {
                    var exinv = self.GeneratedInvoiceList().find(f => f.InvoiceNo() == invm.InvoiceNo());
                    flag = exinv == undefined ? false : true;                   
                }
                if (flag == false) {
                    var tl = self.InvoiceGridListModel().length;
                    var _Invoice = new GeneratedInvoiceVM();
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

                        _Invoice.InvoiceItemList().push(inv);
                    }
                    var ga = parseInt(tx) + parseInt(netamount);

                    if (self.BookingNo() == undefined || self.BookingNo() == "") {
                        self.BookingNo(self.GenerateBookingNo());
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
                    self.GeneratedInvoiceList.push(_Invoice);

                    self.InvoiceGridListModel.removeAll();

                    ////add bill document grid
                    //var billinvoice = new InvoiceDocumentVM();
                    //billinvoice.InvoiceNo(invm.InvoiceNo());
                    //billinvoice.DocumentId(invm.InvoiceNo());
                    //billinvoice.DocumentType('BILL');
                    //billinvoice.DocumentName(invm.InvoiceNo()+'-Invoice');
                    //self.InvoiceBillDocumentList.push(billinvoice);

                    self.InvoiceNo('');
                    self.AddInvoiceList();
                }
                else {
                  
                    var exinv2 = self.GeneratedInvoiceList().find(f => f.InvoiceNo() == invm.InvoiceNo());
                    if (exinv2 != undefined) {
                        var indx = self.GeneratedInvoiceList().indexOf(exinv2);
                        var rm = self.GeneratedInvoiceList()[indx];
                        //self.GeneratedInvoiceList().remove(exinv2);
                        self.GeneratedInvoiceList().splice(indx, 1);

                        var tl = self.InvoiceGridListModel().length;
                        var _Invoice = new GeneratedInvoiceVM();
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

                            _Invoice.InvoiceItemList().push(inv);
                        }
                        var ga = parseInt(tx) + parseInt(netamount);
                        if (self.BookingNo() == undefined || self.BookingNo() == "") {
                            self.BookingNo(self.GenerateBookingNo());
                        }
                        _Invoice.BookingNo(self.BookingNo());
                        _Invoice.InvoiceNo(invm.InvoiceNo());
                        _Invoice.PartyCode(self.PartyCode());
                        _Invoice.GrossAmount(ga);
                        _Invoice.Tax(tx);
                        _Invoice.NetAmount(netamount);
                        _Invoice.Status('Draft');

                        //self.GeneratedInvoiceList.replace(exinv2,_Invoice);
                        self.GeneratedInvoiceList.push(_Invoice);
                        self.PartyInvoiceList(_Invoice);
                        self.InvoiceGridListModel.removeAll();

                        self.InvoiceNo('');
                        self.AddInvoiceList();
                    }
                    else {
                        return alertify.error("Invoice No already exist.");
                    }
                    
                }
            }
            else {

            }
        }
        else {
            alertify.error("Please enter Invoice No And Invoice Date");
        }
    }

    self.SaveInvoiceItemList = function (invm, event) {
        if (invm.InvoiceNo() != undefined && invm.InvoiceNo() > 0 && invm.InvoiceDate() != undefined && invm.InvoiceDate() != "") {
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
                for (var i = 0; i < self.InvoiceGridListModel().length; i++) {
                    var inv = self.InvoiceGridListModel()[i];
                    if (inv.NetAmount() > 0 && inv.ServiceName() != "" && inv.ServiceName() != undefined) {

                        var tx = 0;
                        var netamount = 0;
                        var nmt = (inv.NetAmount() == undefined || inv.NetAmount() == "") ? 0 : inv.NetAmount();
                        var ctx = (inv.CGST() == undefined || inv.CGST() == "") ? 0 : inv.CGST();
                        var stx = (inv.SGST() == undefined || inv.SGST() == "") ? 0 : inv.SGST();
                        var itx = (inv.IGST() == undefined || inv.IGST() == "") ? 0 : inv.IGST();
                        var etx = (inv.EducationCess() == undefined || inv.EducationCess() == "") ? 0 : inv.EducationCess();
                        var ltx = (inv.LabourCess() == undefined || inv.LabourCess() == "") ? 0 : inv.LabourCess();
                        var otx = (inv.OtherCess() == undefined || inv.OtherCess() == "") ? 0 : inv.OtherCess();
                        netamount += parseInt(nmt);
                        tx += (parseInt(ctx) + parseInt(stx) + parseInt(itx) + parseInt(etx) + parseInt(ltx) + parseInt(otx));

                        self.InvoiceItemList.push(inv);
                        _Invoice.InvoiceItemList().push(inv);
                    }
                    else {
                        flag = false;
                        //return alertify.error("Please enter Item name and Net Amount");
                    }
                }

                var ga = parseInt(tx) + parseInt(netamount);

                if (self.BookingNo() == undefined || self.BookingNo() == "") {
                    self.BookingNo(self.GenerateBookingNo());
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

                self.GeneratedInvoiceList.push(_Invoice);
                self.PartyInvoice(_Invoice);

                if (flag == true) {
                    self.PartyInvoiceList(self.GeneratedInvoiceList());
                    self.AttachmentList(self.InvoiceDocumentList());
                    $.ajax({
                        method: "POST",
                        type: "POST",
                        dataType: "Json",
                        url: '/ManagePayment/SaveInvoiceItemList',
                        //data: invoiceform,
                        data: ko.toJSON({ invoice: self }),
                        contentType: 'application/json; charset=utf-8',
                        ////enctype: 'multipart/form-data',
                        //contentType: false,
                        //processData: false, 
                        success: function (response) {
                            if (response != null) {
                                //alert("Invoice item saved");
                                ////self.GeneratedInvoiceList.push(_Invoice);
                                var invoiceform = new FormData($("#divinvoice").get(0));
                                invoiceform.append("InvoiceNo", self.InvoiceNo());
                                $.ajax({
                                    method: "POST",
                                    type: "POST",
                                    dataType: "Json",
                                    url: '/ManagePayment/SaveInvoiceItemList',
                                    data: invoiceform,
                                    contentType: 'application/json; charset=utf-8',
                                    //enctype: 'multipart/form-data',
                                    contentType: false,
                                    processData: false, 
                                    success: function (response) {
                                        if (response != null) {
                                            self.InvoiceGridListModel.removeAll();
                                            self.InvoiceNo('');
                                            self.AddInvoiceList();
                                            alert("doc saved");
                                            //self.GeneratedInvoiceList.push(_Invoice);
                                        }
                                        else {

                                        }
                                    },
                                    error: function (textStatus, errorThrown) {
                                        alertify.error("Network Error, try again later.").dismissOthers();
                                    }
                                });
                            }
                            else {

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
            return alertify.error("Please enter invoice no and invoice date");
        }

    }

    self.DeleteGeneratedInvoiceItem = function (invoice) {
        self.GeneratedInvoiceList.remove(invoice);
    }

    self.EditGeneratedInvoiceItem = function (invoice) {
        var ad = invoice;
        if (invoice != undefined) {
            if (invoice.InvoiceItemList().length > 0) {
                self.InvoiceGridListModel.removeAll();
                self.InvoiceNo(invoice.InvoiceNo());
                for (var i = 0; i < invoice.InvoiceItemList().length; i++) {
                    var item = invoice.InvoiceItemList()[i];
                    self.InvoiceGridListModel.push(item)
                }
            }
        }
        //self.InvoiceGridListModel.push(item)
    }


    self.AddDocumentList = function (dvm) {
        if (dvm.DocumentRefId() != undefined && dvm.DocumentRefId() != "") {
            var idoc = self.InvoiceDocumentDropDown().find(f => f.DocumentId() == dvm.DocumentRefId());
            var docs = {
                DocumentId: dvm.DocumentRefId(),
                DocumentName: idoc.DocumentName()
            };
            self.InvoiceDocumentList.push(docs);
        }
        else {

        }
    }

    //self.TaxInPercentChangeEvent = function (obj, event) {
    //    obj.TaxInPercent.subscribe(function (item) {
    //        var count = 0;
    //        $.each(self.InvoiceGridListModel(), function (index, val) {
    //            var Codeval = 0;
    //            if (isNaN(val.TaxInPercent))
    //                Codeval = val.TaxInPercent();
    //            else
    //                Codeval = val.TaxInPercent;
    //            if (parseInt(Codeval) == parseInt(item)) {
    //                ++count;
    //            }
    //            if (count > 1) {
    //                //Common.DisplayError('Duplicate Account Code cannot be selected.');
    //                obj.TaxInPercent('');
    //                //self.ExpenseVoucherDetailsVM.remove(val);
    //                return false;
    //            }
    //        });
    //    });
    //}

    self.NetAmountChangeEvent = function (obj, event) {
        if (obj.NetAmount() == undefined || obj.NetAmount() == "" || obj.NetAmount() == 0) {
            obj.NetAmount(0);
            obj.CgstInPercent(0)
            obj.CGST(0);
            obj.SgstInPercent(0)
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
            alertify.error("Please enter NetAmount");
        }
    }
    self.CgstInPercentChangeEvent = function (obj, event) {
        if (obj != undefined && obj.NetAmount() != undefined) {
            //obj.CgstInPercent.subscribe(function (item) {
            //    var tx = obj.CgstInPercent();
            //    var txval = (obj.NetAmount() * obj.CgstInPercent()) / 100;
            //    obj.CGST(txval);
            //});
            if (obj.IgstInPercent() == undefined || obj.IgstInPercent() == "" || obj.IgstInPercent() == 0) {
                if (obj.CgstInPercent() != undefined && obj.CgstInPercent() > 0) {
                    var tx = obj.CgstInPercent();
                    var txval = (obj.NetAmount() * obj.CgstInPercent()) / 100;
                    obj.CGST(txval);
                    obj.IgstInPercent(0)
                    obj.IGST(0)
                }
                else {
                    obj.CGST(0);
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
            //obj.SgstInPercent.subscribe(function (item) {
            //    var tx = obj.SgstInPercent();
            //    var txval = (obj.NetAmount() * obj.SgstInPercent()) / 100;
            //    obj.SGST(txval);
            //});
            if (obj.IgstInPercent() == undefined || obj.IgstInPercent() == "" || obj.IgstInPercent() == 0) {
                if (obj.SgstInPercent() != undefined && obj.SgstInPercent() > 0) {
                    var tx = obj.SgstInPercent();
                    var txval = (obj.NetAmount() * obj.SgstInPercent()) / 100;
                    obj.SGST(txval);
                    obj.IgstInPercent(0)
                    obj.IGST(0)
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
            //obj.IgstInPercent.subscribe(function (item) {
            //    var tx = obj.IgstInPercent();
            //    var txval = (obj.NetAmount() * obj.IgstInPercent()) / 100;
            //    obj.IGST(txval);
            //});
            if ((obj.CgstInPercent() == undefined || obj.CgstInPercent() == "" || obj.CgstInPercent() == 0) && (obj.SgstInPercent() == undefined || obj.SgstInPercent() == "" || obj.SgstInPercent() == 0)) {
                if (obj.IgstInPercent() != undefined && obj.IgstInPercent() > 0) {
                    var tx = obj.IgstInPercent();
                    var txval = (obj.NetAmount() * obj.IgstInPercent()) / 100;
                    obj.IGST(txval);

                    obj.CgstInPercent(0)
                    obj.CGST(0);
                    obj.SgstInPercent(0)
                    obj.SGST(0);
                }
                else {
                    obj.IGST(0);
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

    self.SubmitInvoiceForm = function (model, event) {
        if (self.WorkDepartmentId != undefined && self.WorkDepartmentId != "" && self.GeneratedInvoiceList().length > 0) {
            self.PartyInvoiceList(self.GeneratedInvoiceList());
            //self.InvoiceBillList(self.InvoiceBillDocumentList());
            self.AttachmentList(self.InvoiceDocumentList());

            self.InvoiceModel().PartyInvoiceList(self.GeneratedInvoiceList());
            //self.InvoiceModel().InvoiceBillList(self.InvoiceBillDocumentList());
            self.InvoiceModel().AttachmentList(self.InvoiceDocumentList());

            //var invoiceform = new FormData($("#divinvoice").get(0));  
            ////invoiceform.append('PartyInvoiceList', ko.toJSON(self.GeneratedInvoiceList()));

            $.ajax({
                method: "POST",
                type: "POST",
                dataType: "Json",
                url: '/ManagePayment/SaveInvoiceDetail',
                //data: invoiceform,
                data: ko.toJSON({ invoice: model }),
                contentType: 'application/json; charset=utf-8',
                ////enctype: 'multipart/form-data',
                //contentType: false,
                //processData: false, 
                success: function (response) {
                    if (response != null) {

                    }
                    else {

                    }
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Network Error, try again later.").dismissOthers();
                }
            });
        }
        else {
            alertify.error("Please Add Invoice Detail");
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
}


