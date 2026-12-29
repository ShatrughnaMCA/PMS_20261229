var InvoiceVM = function (data) {
    var self = this;
    self.Id = ko.observable();
    self.IncomeTax = ko.observable();
    self.LabourCess = ko.observable();
   
    self.Security = ko.observable();
    self.MiscellaneousDeposit = ko.observable();
    self.OtherDeductionOrRecoveryAmount = ko.observable();
    self.NetAmount = ko.observable();
    self.WorkCodeID = ko.observable();
    self.CategoryID = ko.observable();
    self.TDSSectionId = ko.observable();

    self.ChargeId = ko.observable();
    self.IsAdd = ko.observable();
    self.IsPercentage = ko.observable();
    self.IsDescription = ko.observable();
    self.AdditionalAmount = ko.observable();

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

}

var VendorBillVM = function (data) {
    var self = this;
    self.BillId = ko.observable();
    self.BillDescription = ko.observable();
    self.BillAmount = ko.observable();
    self.CGST = ko.observable();
    self.SGST = ko.observable();
    self.IGST = ko.observable();
    self.Other = ko.observable();
    self.TotalBill = ko.observable();

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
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


var InvoiceDocumentVM = function (data) {
    var self = this;
    self.Id = ko.observable();
    self.DocumentId = ko.observable();
    self.DocumentTypeId = ko.observable();
    self.DocumentName = ko.observable();
    self.DocumentType = ko.observable();

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var InvoiceChargeTypeVM = function (data) {
    var self = this;
    self.Text = ko.observable();
    self.Value = ko.observable();

    if (data != null) ko.mapping.fromJS(data, {}, self);
}

var InvoiceVVM = function (charges) {
    var self = this;
    self.WorkDepartmentId = ko.observable();
    self.ProjectId = ko.observable();
    self.WorkCodeId = ko.observable();
    self.WorkCode = ko.observable();
    self.PartyId = ko.observable();
    self.VendorId = ko.observable();
    self.BankName = ko.observable();
    self.AccountNo = ko.observable();
    self.IFSCCode = ko.observable();
    self.InvoiceDate = ko.observable();
    self.TenderProjectCode = ko.observable();
    self.ContractorBondNo = ko.observable();

    self.TaxHeadId = ko.observable();
    self.TaxHeadName = ko.observable();
    self.TaxHeadAmount = ko.observable();
    self.TaxInPercent = ko.observable();

    self.DeductionHeadName = ko.observable();
    self.DeductionHeadAmount = ko.observable();
    self.DeductionInPercent = ko.observable();

    self.InvoiceModel = ko.observable(new InvoiceVM());
    self.VendorBillModel = ko.observable(new VendorBillVM());

    self.InvoiceChargeModel = ko.observable(new InvoiceChargeVM());
    self.InvoiceChargeTypeModel = ko.observable(new InvoiceChargeTypeVM());
   
    self.InvoiceDocumentModel = ko.observable(new InvoiceDocumentVM());

    

    self.TaxHeadId = ko.observable();
    self.TaxHeadName = ko.observable();
    self.TaxHeadAmount = ko.observable();
    self.TaxInPercent = ko.observable();
    self.TaxTypeId = ko.observable();
    self.TaxType = ko.observable();

    self.SNo = ko.observable();
    self.BillAmount = ko.observable();
    self.TaxableBillAmount = ko.observable();
    self.BillDescription = ko.observable();

    self.DocumentRefId = ko.observable();

    self.TotalDeductionAmount = ko.observable();
    self.TotalTaxAmount = ko.observable();

    self.VendorBillList = ko.observableArray([]);

    self.InvoiceChargeList = ko.observableArray([]);
    //self.InvoiceChargeList.push(new InvoiceChargeVM());

    self.TaxDeductionList = ko.observableArray([]);
    //self.TaxDeductionList.push(new InvoiceDeductionVM());

    self.InvoiceDocumentList = ko.observableArray([]);
    //self.InvoiceDocumentList.push(new InvoiceDocumentVM());

    self.InvoiceChargeDropDown = ko.observable([]);
    self.InvoiceDeductionDropDown = ko.observable([]);
    self.InvoiceDocumentDropDown = ko.observable([]);

    self.InvoiceChargeTypeDropDown = ko.observableArray([]);

    //self.WorkCodeDropDown = ko.observable([]);
    self.WorkCircleDropDown = ko.observable([]);
    self.ProjectDropDown = ko.observable([]);
    //self.PartyDropDown = ko.observable([]);

    self.InvoiceTaxTypeDropDown = ko.observable([
        { Text: "CGST", Value: "CGST" },
        { Text: "SGST", Value: "SGST" },
        { Text: "IGST", Value: "IGST" },
        { Text: "OTHER", Value: "OTHER" }
    ]);

    self.SaveNetPayable = function (obj) {

    }



    self.AddInvoiceCharge = function (item) {
        self.InvoiceChargeList.push(new InvoiceChargeVM());
    }

    self.DeleteInvoiceCharge = function (invoice) {
        self.InvoiceChargeList.remove(invoice);
    }

    self.AddInvoiceDocument = function () {
        self.InvoiceDocumentList.push(new InvoiceDocumentVM());
    }

    self.DeleteInvoiceDocument = function (docs) {
        self.InvoiceDocumentList.remove(docs);
    }


    self.BindDepartmentDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            url: '/ManagePayment/GetWorkCircleDropDownList',
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.WorkCircleDropDown);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    };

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
            beforeSend: function () { $("#loader").show(); },
            complete: function () { $("#loader").hide(); },
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.TaxDeductionList);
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

    //self.BindDepartmentDropDownList = function () {
    //    jQuery("#WorkDepartmentId").kendoDropDownList({
    //        "dataSource": {
    //            "type": "aspnetmvc-ajax",
    //            "transport": {
    //                "read": {
    //                    "url": "/ManagePayment/GetWrockCircleDropDownListAsDataSource",
    //                    "data": { RefId: 0 }
    //                }
    //            },
    //            "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
    //            "schema": { "data": "Data", "total": "Total" }
    //        },
    //        "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
    //    });
    //};

    //self.BindProjectDropDownList = function () {
    //    var refid = self.InvoiceModel().WorkDepartmentId();
    //    refid = (refid != "" && refid != undefined) ? refid : 0;
    //    jQuery("#ProjectId").kendoDropDownList({
    //        "dataSource": {
    //            "type": "aspnetmvc-ajax",
    //            "transport": {
    //                "read": {
    //                    "url": "/ManagePayment/GetProjectDropDownListAsDataSource",
    //                    "data": { RefId: refid }
    //                }
    //            },
    //            "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
    //            "schema": { "data": "Data", "total": "Total" }
    //        },
    //        "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
    //    });
    //};

    self.BindProjectDropDownList = function () {
        var refid = self.WorkDepartmentId();
        refid = (refid != "" && refid != undefined) ? refid : 0;

        $.ajax({
            type: "GET",
            dataType: "Json",
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            url: '/ManagePayment/GetProjectDropDownList',
            data: { circleCodeUID: refid },
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ProjectDropDown);

                if (viewModel.ProjectId() != "" && viewModel.ProjectId() != undefined) {
                    viewModel.ProjectId(viewModel.ProjectId().toString());
                }
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    };

    //self.BindWorkCodeDropDown = function () {
    //    $.ajax({
    //        type: "GET",
    //        dataType: "Json",
    //        url: '/ManagePayment/GetWorkCodeDropDownList',
    //        contentType: 'application/json; charset=utf-8',
    //        success: function (response) {
    //            ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
    //        },
    //        error: function (textStatus, errorThrown) {
    //            alertify.error("Network Error, try again later.").dismissOthers();
    //        }
    //    });
    //}

    self.BindWorkCodeDropDown = function () {
        var refid = self.WorkDepartmentId();
        refid = (refid != "" && refid != undefined) ? refid : 0;
        jQuery("#WorkCodeId").kendoDropDownList({
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": {
                    "read": {
                        "url": "/ManagePayment/GetWorkCodeDropDownListAsDataSource",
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
        var refid = self.InvoiceModel().WorkDepartmentId();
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

    self.BindVendorDetailsById = function () {
        var projectId = self.InvoiceModel().ProjectId();
        var partyId = self.InvoiceModel().PartyId();
        if (projectId != undefined && projectId != "") {
            $.ajax({
                type: "POST",
                dataType: "Json",
                url: '/ManagePayment/GetPartyDetailById',
                data: JSON.stringify({ ProjectId: projectId, PartyId: partyId }),
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    if (response != null) {
                        self.InvoiceModel().WorkCode(response.WorkCodeId);
                        self.InvoiceModel().VendorAddress(response.PartyAddress);
                    }
                    else {
                        self.InvoiceModel().WorkCode('');
                        self.InvoiceModel().VendorAddress('');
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


    //self.InvoiceModel().WorkDepartmentId.subscribe(function (item) {
    //    if (item != undefined && item != "") {
    //        self.BindProjectDropDownList();
    //    }
    //});

    self.WorkDepartmentId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindProjectDropDownList();
        }
    });

    self.InvoiceModel().ProjectId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindVendorDetailsById();
        }
    });
    self.InvoiceModel().PartyId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindVendorDetailsById();
        }
    });



    self.ChargeIdChangeEvent = function (item) {
        //alert();
    }


    self.BindInvoiceChargeTypeDropDown = function () {
        var typearray = [];
        for (var i = 1; i <= 18; i++) {
            var ddl = { Text: (i + "%"), Value: i };
            typearray.push(ddl);
            self.InvoiceChargeTypeDropDown(typearray);
        }
    }

    self.AddTaxAmount = function (vm) {
        if (vm.TaxHeadId() == undefined || vm.TaxHeadId() == "") {
            return alertify.error("Select Tax Head Name");
        }
        else if (vm.TaxTypeId() == undefined || vm.TaxTypeId() == "") {
            return alertify.error("Select Tax Type");
        }
        else if (vm.TaxHeadAmount() == undefined || vm.TaxHeadAmount() == "") {
            return alertify.error("Please Enter Tax Amount");
        }
        else {
            var txype = self.InvoiceChargeDropDown().find(f => f.ChargeId() == vm.TaxHeadId());
            var tax = {
                ChargeId: vm.TaxHeadId(),
                ChargeDescription: txype.ChargeDescription(),
                AdditionalAmount: vm.TaxHeadAmount(),
                ChargeType: vm.TaxTypeId() + "%"
            };
            self.InvoiceChargeList.push(tax);
        }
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

    self.AddBillDetail = function (vm) {
        var bl = self.BillDescription();
        if (bl != "" && bl != undefined) {
            var tax = {
                //SNo: vm.SNo(),
                //BillId: vm.SNo(),
                BillDescription: vm.BillDescription(),
                BillAmount: vm.TaxableBillAmount()
                //CGST: ctx,
                //SGST: stx,
                //IGST: itx
            };

            self.VendorBillList.push(tax);

            var i = 1;
            self.VendorBillList().forEach(x => x.SNo = i++);

        }
        else {
            alertify.error("Please Enter Bill Description");
        }
    }
    self.IsTaxation = ko.observable(true);
    self.IsDeduction = ko.observable(false);
    self.ToggleTaxation = function (md) {
        //alert("Hi," + md);
        if (md == 'deduction') {
            self.IsTaxation(false);
        }
        else {
            self.IsTaxation(true);
        }
    }

    //self.AddBillDetail = function (vm) {
    //    var bl = self.BillDescription();
    //    if (bl != "" && bl != undefined) {
    //        //var txtype = self.InvoiceChargeTypeDropDown().find(f => f.Value == vm.TaxTypeId());
    //        var txtype = self.InvoiceChargeTypeDropDown().find(f => f.Value == vm.TaxInPercent());
    //        var tx = (vm.TaxableBillAmount() * txtype.Value) / 100;
    //        var ctx = 0, stx = 0, itx = 0;
    //        if (vm.TaxHeadName() == "CGST") {
    //            ctx = tx;
    //        }
    //        if (vm.TaxHeadName() == "SGST") {
    //            stx = tx;
    //        }
    //        if (vm.TaxHeadName() == "IGST") {
    //            itx = tx;
    //        }
    //        var vbill = self.VendorBillList().find(f => f.BillDescription == vm.BillDescription());
    //        var vbill2 = vbill;
    //        if (vbill != undefined) {
    //            vbill.CGST = ctx != 0 ? ctx : vbill.CGST;
    //            vbill.SGST = stx != 0 ? stx : vbill.SGST;
    //            vbill.IGST = itx != 0 ? itx : vbill.IGST;
    //            self.VendorBillList.remove(vbill2);
    //            self.VendorBillList.push(vbill);
    //        }
    //        else {
    //            var tax = {
    //                SNo: vm.SNo(),
    //                BillId: vm.SNo(),
    //                BillDescription: vm.BillDescription(),
    //                BillAmount: vm.TaxableBillAmount(),
    //                CGST: ctx,
    //                SGST: stx,
    //                IGST: itx
    //            };

    //            self.VendorBillList.push(tax);
    //        }

    //        var i = 1;
    //        self.VendorBillList().forEach(x => x.SNo = i++);
    //        //var sum = 0;
    //        //$.each(self.VendorBillList(), function () { sum += parseFloat(BillAmount) || 0; });
    //    }
    //    else {
    //        alertify.error("Please Enter Bill Description");
    //    }
    //}

    self.DeleteBillDetail = function (bill) {
        self.VendorBillList.remove(bill);
        var i = 1;
        self.VendorBillList().forEach(x => x.SNo = i++);
    }

    self.TaxTypeId.subscribe(function (txtype) {
        if (self.TaxableBillAmount() != undefined && self.TaxableBillAmount() > 0) {
            var tx = (self.TaxableBillAmount() * txtype) / 100;
            self.TaxHeadAmount(tx);
        }
        
    });

    self.TaxInPercent.subscribe(function (txtype) {
        if (self.TaxableBillAmount() != undefined && self.TaxableBillAmount() > 0) {
            var tx = (self.TaxableBillAmount() * txtype) / 100;
            self.TaxHeadAmount(tx);
        }

    });

    self.BindDepartmentDropDownList();
    self.BindProjectDropDownList();
    self.BindPartyDropDownList();
    //self.BindInvoiceChargeDropDown();
    self.BindTaxDeductionDropDown();
    self.BindInvoiceDocumentDropDown();
    self.BindInvoiceChargeTypeDropDown();

    self.BindWorkCodeDropDown();
}


