var InvoiceVM = function (data) {
    var self = this;
    self.inv_Id = ko.observable();
    self.inv_pro_ProjectId = ko.observable();
    self.inv_InvoiceNo = ko.observable();
    self.inv_InvoiceDate = ko.observable();
    self.inv_InvoiceAmount = ko.observable();
    self.inv_CGST = ko.observable();
    self.inv_SGST = ko.observable();
    self.inv_IGST = ko.observable();
    self.inv_TotalAmount = ko.observable();
    self.inv_InvoicePath = ko.observable();
    self.inv_AmountPaid = ko.observable();
    self.inv_AmountPaidDate = ko.observable();
    self.inv_Process = ko.observable();
    self.inv_SystemCreatedDate = ko.observable();
    self.inv_LastModifiedDate = ko.observable();
    self.inv_AddedBy = ko.observable();
    self.inv_UpdatedBy = ko.observable();
    self.inv_IsActive = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.GrossAmount = ko.observable();
    self.IncomeTax = ko.observable();
    self.LabourCess = ko.observable();
    self.inv_CGST_out = ko.observable();
    self.inv_SGST_out = ko.observable();
    self.inv_IGST_out = ko.observable();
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
    self.DeductionAmount = ko.observable();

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
    self.InvoiceModel = ko.observable(new InvoiceVM());
    self.InvoiceChargeModel = ko.observable(new InvoiceChargeVM());
    self.InvoiceChargeTypeModel = ko.observable(new InvoiceChargeTypeVM());
    self.InvoiceDeductionModel = ko.observable(new InvoiceDeductionVM());
    self.InvoiceDocumentModel = ko.observable(new InvoiceDocumentVM());

    self.TaxHeadId = ko.observable();
    self.TaxHead = ko.observable();
    self.TaxHeadAmount = ko.observable();
    self.TaxTypeId = ko.observable();
    self.TaxType = ko.observable();

    self.DeductionTypeId = ko.observable();
    self.DeductionType = ko.observable();
    self.DeductionAmount = ko.observable();
    self.DeductionId = ko.observable();

    self.DocumentRefId = ko.observable();

    self.TotalDeductionAmount = ko.observable();
    self.TotalTaxAmount = ko.observable();

    self.InvoiceChargeList = ko.observableArray([]);
    //self.InvoiceChargeList.push(new InvoiceChargeVM());

    self.TaxDeductionList = ko.observableArray([]);
    self.TaxDeductionList.push(new InvoiceDeductionVM());

    self.InvoiceDocumentList = ko.observableArray([]);
    self.InvoiceDocumentList.push(new InvoiceDocumentVM());

    self.InvoiceChargeDropDown = ko.observable([]);
    self.InvoiceDeductionDropDown = ko.observable([]);
    self.InvoiceDocumentDropDown = ko.observable([]);

    //self.InvoiceChargeTypeDropDown = ko.observableArray([]);
    //self.InvoiceChargeTypeDropDown.push([
    //    { Text: "Fixed", Value: "Fixed" },
    //    { Text: "Percent", Value: "Percent" }
    //]);

    self.InvoiceChargeTypeDropDown = ko.observable([
        { Text: "Fixed", Value: "Fixed" },
        { Text: "Percent", Value: "Percent" }
    ]);

    self.SaveNetPayable = function (obj) {

    }



    self.AddInvoiceCharge = function (item) {
        self.InvoiceChargeList.push(new InvoiceChargeVM());
    }

    self.DeleteInvoiceCharge = function (invoice) {
        self.InvoiceChargeList.remove(invoice);
    }

    

    self.DeleteTaxDeduction = function (invoice) {
        self.TaxDeductionList.remove(invoice);
    }

    self.AddInvoiceDocument = function () {
        self.InvoiceDocumentList.push(new InvoiceDocumentVM());
    }

    self.DeleteInvoiceDocument = function (docs) {
        self.InvoiceDocumentList.remove(docs);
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
        var refid = self.InvoiceModel().WorkDepartmentId(); 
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


    self.InvoiceModel().WorkDepartmentId.subscribe(function (item) {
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

    self.AddTaxDeduction = function (item) {
        if (item.DeductionId() == undefined || item.DeductionId() == "") {
            return alertify.error("Select Deduction Item.");
        }
        else if (item.DeductionAmount() == undefined || item.DeductionAmount() == "") {
            return alertify.error("Please Enter Deduction Amount.");
        }
        else {
            var ddtype = self.InvoiceDeductionDropDown().find(f => f.ChargeId() == item.DeductionId());
            var ddn = {
                ChargeId: ddtype.ChargeId(),
                ChargeDescription: ddtype.ChargeDescription(),
                DeductionAmount: item.DeductionAmount()
            };
            self.TaxDeductionList.push(ddn);
            //var tddn = self.TaxDeductionList().forEach(t => t.InvoiceDeductionModel().DeductionAmount().sum());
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

    self.BindDepartmentDropDownList();
    self.BindProjectDropDownList();
    self.BindPartyDropDownList();
    self.BindInvoiceChargeDropDown();
    self.BindTaxDeductionDropDown();
    self.BindInvoiceDocumentDropDown();
    self.BindInvoiceChargeTypeDropDown();
}


