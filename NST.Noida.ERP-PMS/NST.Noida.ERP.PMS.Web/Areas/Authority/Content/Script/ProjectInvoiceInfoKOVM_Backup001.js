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
    self.BondTypeId = ko.observable();
    self.RefundTypeId = ko.observable();
    self.FinancialYearCode = ko.observable("2023-24");

    self.Division = ko.observable();
    self.Department = ko.observable();
    self.ProjectName = ko.observable();
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    self.WorkCode = ko.observable();
    self.ActionType = ko.observable();
    self.FilterType = ko.observable();
    self.ReturnType = ko.observable();
    self.UserRefId = ko.observable();
    self.InvoiceDocPath = ko.observable();
}

var ProjectInvoiceInfoVVM = function () {
    var self = this;
    self.InvoiceVM = ko.observable(new ProjectInvoicePrototype());

    self.DivisionDropDownList = ko.observableArray([]);
    self.ProjectDropDownList = ko.observableArray([]);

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

    self.ActivePage = ko.observable();
    self.ActionType = ko.observable();
    self.InitializeInvoicePage = function (id) {
        self.ActivePage("Invoice");
        self.BindFinancialYearDropDownList();
        self.BindDivisionDropDownList();
        self.BindApproverDropDownList();
        self.BindContractDropDownList();

        if (id != undefined && id != "" && id != null && id>0) {
            self.BindProjectInvoiceDetailById(id);
            self.ActionType("EDIT");
           
        }
        else {
            self.ActionType("ADD");
        }
    }

    self.InitializeInvoiceDetailPage = function (id) {
        self.ActivePage("InvoiceDetail");
        if (id != undefined && id != "") {
            self.BindProjectInvoiceDetailById(id);
            self.ActionType("VIEW");
        }
        else {

        }
    }

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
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
    }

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
    }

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
            "placeholder": "--Select Division--"
        });
    }

    self.BindContractDropDownList = function () {
        jQuery("#ProjectId").kendoComboBox({
            "change": self.ContractBondChangeEvent,
            "dataSource": {
                "type": "aspnetmvc-ajax",
                "transport": { "read": { "url": "/Authority/Project/GetProjectInformationAsDataSource" } },
                "pageSize": 999, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
                "schema": { "data": "Data", "total": "Total" }
            },
            "dataTextField": "ContractBondNo",
            "filter": "contains",
            "height": 290,
            "minLength": 3,
            "dataValueField": "ProjectId",
            "placeholder": "--Select Bond No--",
            "cascadeFrom": "DivisionId",
            "cascadeFromField": "DivisionId"
        });
    }

    self.ContractBondChangeEvent = function (e) {
        //alert(e.sender._old);
        if (e.sender._old != "" && e.sender._old != undefined) {
            var pi = e.sender.dataSource.data().find(f => f.ProjectId == e.sender._old);
            self.InvoiceVM().ProjectName(pi.ProjectName);
            self.InvoiceVM().ContractBondNo(pi.ContractBondNo);
            self.InvoiceVM().WorkCodeId(pi.WorkCodeId);
            self.InvoiceVM().WorkCode(pi.WorkCode);
            self.InvoiceVM().PartyId(pi.PartyId);
            self.InvoiceVM().PartyName(pi.PartyName);
            self.InvoiceVM().PartyCode(pi.PartyCode);
            self.InvoiceVM().BankName(pi.BankName);
            self.InvoiceVM().BranchAddress(pi.BranchAddress);
            self.InvoiceVM().IFSC(pi.IFSC);
            self.InvoiceVM().AccountNo(pi.AccountNo);
            self.InvoiceVM().DepartmentId(pi.DepartmentId);
            self.InvoiceVM().Department(pi.Department);
        }
        else {
            self.InvoiceVM().ProjectName('');
            self.InvoiceVM().WorkCodeId('');
            self.InvoiceVM().WorkCode('');
            self.InvoiceVM().PartyId('');
            self.InvoiceVM().PartyName('');
            self.InvoiceVM().PartyCode('');
            self.InvoiceVM().BankName('');
            self.InvoiceVM().BranchAddress('');
            self.InvoiceVM().IFSC('');
            self.InvoiceVM().AccountNo('');
            self.InvoiceVM().DepartmentId('');
            self.InvoiceVM().Department('');
        }
    }

    self.BindProjectInvoiceDetailById = function (id) {
        var refid = self.InvoiceVM().DivisionId();
        refid = (refid != "" && refid != undefined) ? refid : 0;

        $.ajax({
            type: "GET",
            dataType: "Json",
            url: '/Authority/Project/GetProjectInvoiceDetailById',
            data: { Id: id },
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.InvoiceVM);
                if (response.IsFinalBill == true) {
                    self.InvoiceVM().IsFinalBill("1");
                }
                else {
                    self.InvoiceVM().IsFinalBill("0");
                }
                if (self.ActionType() == "EDIT") {
                    //$("#DivisionId").data("kendoComboBox").dataSource.value(response.DivisionId);
                    $("#DivisionId").val(response.DivisionId);
                    $("#ProjectId").val(response.ProjectId);
                }
                
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    };
    
    self.InvoiceDocumentChangeEvent = function (elemet, event) {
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

    self.SaveProjectInvoiceData = function () {

    }
    self.ClearProjectInvoiceData = function () {

    }
}

var InvoiceVM = function (data) {
    var self = this;

    self.InvoiceNo = ko.observable();
    self.InvoiceId = ko.observable();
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

    self.CgstInPercent = ko.observable();
    self.SgstInPercent = ko.observable();
    self.IgstInPercent = ko.observable();
    self.IsDisabled = ko.observable(false);
    self.IsGSTDisabled = ko.observable(false);
    self.IsEdit = ko.observable();

    self.CGST = ko.computed(function () {

        if (self.CgstInPercent() != undefined && self.CgstInPercent() > 0) {
            self.IgstInPercent(0);
            self.IsDisabled(true);
            return (self.NetAmount() * parseInt(self.CgstInPercent())) / 100;
        }
        else {
            self.IsDisabled(false);
            return 0;
        }

    }, self);

    self.SGST = ko.computed(function () {

        if (self.SgstInPercent() != undefined && self.SgstInPercent() > 0) {
            self.IgstInPercent(0);
            return (self.NetAmount() * parseInt(self.CgstInPercent())) / 100;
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
    self.InvoiceId = ko.observable();
    self.PartyCode = ko.observable();
    self.GrossAmount = ko.observable();
    self.Tax = ko.observable();
    self.NetAmount = ko.observable();
    self.Status = ko.observable();
    self.InvoiceBillAmount = ko.observable();
    self.InvoiceDate = ko.observable();
    self.IsEdit = ko.observable();
    self.InvoiceDocumentPath = ko.observable();
    self.LoginUserId = ko.observable();

    self.InvoiceItemList = ko.observableArray([]);

    if (data != null) ko.mapping.fromJS(data, {}, self);
}

var InvoiceVVM = function () {
    var self = this;
    self.DepartmentId = ko.observable();
    self.WorkDepartmentId = ko.observable();
    self.ProjectId = ko.observable();
    self.ProjectName = ko.observable();
    self.PartyId = ko.observable();
    //self.WorkCode = ko.observable();
    self.VendorCode = ko.observable();
    self.PartyCode = ko.observable();
    self.VendorName = ko.observable();
    self.VendorAddress = ko.observable();
    self.BankName = ko.observable();
    self.AccountNo = ko.observable();
    self.IFSCCode = ko.observable();
    self.BookingNo = ko.observable();
    self.StatusId = ko.observable();
    self.BondNo = ko.observable();

    self.ActionType = ko.observable();

    self.InvoiceModel = ko.observable(new InvoiceVM());
    // self.InvoiceDocumentModel = ko.observable(new InvoiceDocumentVM());

    self.InvoiceCode = ko.observable();
    self.InvoiceDate = ko.observable();
    self.InvoiceBillAmount = ko.observable();
    self.InvoiceNo = ko.observable();
    self.InvoiceId = ko.observable();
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
    self.GeneratedInvoiceListVM = ko.observableArray([]);
    self.BookingInvoiceDeductionList = ko.observableArray([]);
    self.ItemGridIndex = 0;

    self.InvoiceGridModel = ko.observable(new InvoiceGridVM());
    self.InvoiceGridListModel = ko.observableArray([]);
    self.InvoiceChargeList = ko.observableArray([]);

    self.InvoiceDocumentList = ko.observableArray([]);
    self.InvoiceBillDocumentList = ko.observableArray([]);
    self.InvoiceDocumentDropDown = ko.observable([]);

    self.WorkCodeDropDown = ko.observable([]);
    self.WorkCircleDropDown = ko.observable([]);
    self.ProjectDropDown = ko.observable([]);
    self.PartyDropDown = ko.observable([]);

    self.WorkCodeId = ko.observable();
    self.PartyInvoiceList = ko.observable();
    self.InvoiceBillList = ko.observable();
    self.AttachmentList = ko.observable();
    self.InvoiceItemList = ko.observableArray([]);
    self.PartyInvoice = ko.observable();
    self.InvoiceDocument = ko.observableArray([]);
    self.fileInput = ko.observable();

    self.LoginUserId = ko.observable();
    self.IsEdit = ko.observable(false);
    self.InvoiceDocumentPath = ko.observable();
    self.InvoiceDocumentPathT = ko.observable();

    self.InitializeInvoicePage = function () {
        self.BindDepartmentDropDownList();
        //self.BindProjectDropDownList();
        //self.BindPartyDropDownList();
        self.BindWorkCodeDropDown();
        self.BindInvoiceDocumentDropDown();
        self.AddInvoiceList();
    }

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

            if (item.ServiceName() != undefined && item.ServiceName() != "") {

                if (item.WorkCodeId() != undefined && item.WorkCodeId() != "") {

                    if (item.NetAmount() != undefined && item.NetAmount() != 0 && item.NetAmount() > 0) {

                        self.InvoiceGridListModel.push(nitem);
                    }
                    else {
                        return alertify.error("Please enter net amount.");
                    }
                }
                else {
                    return alertify.error("Please select work code.");
                }
            }
            else {
                return alertify.error("Please enter item/service.");
            }
        }
        else {
            self.InvoiceGridListModel.push(nitem);
        }
    }

    self.DeleteInvoiceGridListItem = function (invoice) {
        self.InvoiceGridListModel.remove(invoice);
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
            url: '/Payment/ManagePayment/GetWorkCodeDropDownList',
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.WorkCodeDropDown);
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
            url: '/Payment/ManagePayment/GetDocumentTypeList',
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
        $.ajax({
            type: "GET",
            dataType: "Json",
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            url: '/Payment/ManagePayment/GetWorkCircleDropDownList',
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.WorkCircleDropDown);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    };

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
            url: '/Payment/ManagePayment/GetProjectDropDownList',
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

    self.BindPartyDropDownList = function () {
        var projectId = self.ProjectId();
        projectId = (projectId != "" && projectId != undefined) ? projectId : 0;
        $.ajax({
            type: "GET",
            dataType: "Json",
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            data: { projectId: projectId },
            url: '/Payment/ManagePayment/GetPartyDropDownList?projectId=' + projectId,
            contentType: 'application/json; charset=utf-8',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.PartyDropDown);

                if (viewModel.PartyId() != "" && viewModel.PartyId() != undefined) {
                    viewModel.PartyId(viewModel.PartyId().toString());
                }
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Network Error, try again later.").dismissOthers();
            }
        });
    };



    self.GenerateBookingNo = function () { }

    self.BindVendorDetailsById = function () {
        var projectId = self.ProjectId();
        var partyId = self.PartyId();

        if (projectId != undefined && projectId != "") {
            $.ajax({
                type: "POST",
                dataType: "Json",
                url: '/Payment/ManagePayment/GetPartyDetailById',
                data: JSON.stringify({ ProjectId: projectId, PartyId: partyId }),
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    if (response != null) {
                        self.AccountNo(response.PartyAccountNo);
                        self.BankName(response.BankName);
                        self.PartyCode(response.PartyCode);
                        self.DepartmentId(response.DepartmentId);
                    }
                    else {
                        self.VendorAddress('');
                    }
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Network Error, try again later.").dismissOthers();
                }
            });
        }
        else {
            alertify.error("Please select project.");
        }
    }

    self.WorkDepartmentId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindProjectDropDownList();
        }
    });

    self.ProjectId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindPartyDropDownList();
        }
    });

    self.PartyId.subscribe(function (item) {
        if (item != undefined && item != "") {
            self.BindVendorDetailsById();
        }
    });

    self.GetInvoiceBookingDetails = function (invoiceBookingId) {

        if (invoiceBookingId > 0) {

            $.ajax({
                type: "GET",
                dataType: "Json",
                beforeSend: function () {
                    $("#loader").show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                url: '/Payment/ManagePayment/GetInvoiceDetailById?BookingId=' + parseInt(invoiceBookingId),
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    $("#loader").show();
                    self.BookingNo(response.BookingNo);
                    self.StatusId(response.StatusId);

                    self.WorkDepartmentId(response.WorkDepartmentId);
                    self.ProjectId(response.ProjectId);
                    self.PartyId(response.PartyId);
                    self.BondNo(response.BondNo);

                    ko.mapping.fromJS(response.PartyInvoiceList, {}, self.GeneratedInvoiceList);
                    ko.mapping.fromJS(response.InvoiceBillList, {}, self.InvoiceDocumentList);
                    ko.mapping.fromJS(response.BookingInvoiceDeductionList, {}, self.BookingInvoiceDeductionList);
                    $("#loader").hide();
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Network Error, try again later.").dismissOthers();
                }
            });
        }
    }

    self.SaveInvoiceItemList = function (invm, event) {
        if (invm.InvoiceNo() != undefined && invm.InvoiceNo() != "") {
            if (invm.InvoiceBillAmount() != undefined && invm.InvoiceBillAmount() > 0) {
                if (invm.InvoiceDate() != undefined && invm.InvoiceDate() != "") {

                    if (self.IsEdit() != true) {
                        if ($("#UploadInvoiceDoc").val() == undefined || $("#UploadInvoiceDoc").val() == "") {
                            return alertify.error("Please upload an invoice document.");
                        }
                    }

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
                        var generatedInvoiceDetails = new GeneratedInvoiceVM();// party invoice

                        var tx = 0;
                        var netamount = 0;

                        for (var i = 0; i < self.InvoiceGridListModel().length; i++) {
                            var inv = self.InvoiceGridListModel()[i];
                            if (inv.ServiceName() != "" && inv.ServiceName() != undefined) {
                                if (inv.NetAmount() != undefined && inv.NetAmount() != 0 && inv.NetAmount() > 0) {
                                    if (inv.WorkCodeId() != "" && inv.WorkCodeId() != undefined) {

                                        var nmt = (inv.NetAmount() == undefined || inv.NetAmount() == "") ? 0 : inv.NetAmount();
                                        var ctx = (inv.CGST() == undefined || inv.CGST() == "") ? 0 : inv.CGST();
                                        var stx = (inv.SGST() == undefined || inv.SGST() == "") ? 0 : inv.SGST();
                                        var itx = (inv.IGST() == undefined || inv.IGST() == "") ? 0 : inv.IGST();
                                        var etx = (inv.EducationCess() == undefined || inv.EducationCess() == "") ? 0 : inv.EducationCess();
                                        var ltx = (inv.LabourCess() == undefined || inv.LabourCess() == "") ? 0 : inv.LabourCess();
                                        var otx = (inv.OtherCess() == undefined || inv.OtherCess() == "") ? 0 : inv.OtherCess();

                                        netamount += parseInt(nmt);
                                        tx += (parseInt(ctx) + parseInt(stx) + parseInt(itx) + parseInt(etx) + parseInt(ltx) + parseInt(otx));

                                        generatedInvoiceDetails.InvoiceItemList().push(inv);
                                    }
                                    else {
                                        flag = false;
                                        return alertify.error("Please enter work code at row " + (i + 1));
                                    }
                                }
                                else {
                                    flag = false;
                                    return alertify.error("Please enter net amount at row " + (i + 1));
                                }
                            }
                            else {
                                flag = false;
                                return alertify.error("Please enter item/service at row " + (i + 1));
                            }
                        }

                        var ga = parseInt(tx) + parseInt(netamount);

                        if (ga != invm.InvoiceBillAmount()) {
                            return alertify.error("Gross amount should be equal to invoice amount.");
                        }

                        generatedInvoiceDetails.InvoiceId(self.InvoiceId());
                        generatedInvoiceDetails.BookingNo(self.BookingNo());
                        generatedInvoiceDetails.InvoiceNo(invm.InvoiceNo());
                        generatedInvoiceDetails.PartyCode(self.PartyCode());
                        generatedInvoiceDetails.GrossAmount(ga);
                        generatedInvoiceDetails.Tax(tx);
                        generatedInvoiceDetails.NetAmount(netamount);
                        generatedInvoiceDetails.InvoiceBillAmount(invm.InvoiceBillAmount());
                        generatedInvoiceDetails.InvoiceDate(invm.InvoiceDate());
                        generatedInvoiceDetails.Status('Draft');//InvoiceDocumentPath

                        self.LoginUserId($("#hdnLoginUserId").val());

                        self.GeneratedInvoiceListVM.push(generatedInvoiceDetails);
                        //self.TempInvoiceListVM = ko.observableArray([]);
                        //self.TempInvoiceListVM.push(generatedInvoiceDetails);

                        if (flag == true) {
                            self.PartyInvoiceList(self.GeneratedInvoiceListVM());
                            //self.PartyInvoiceList(self.TempInvoiceListVM());
                            self.AttachmentList(self.InvoiceDocumentList());
                            var docpath;
                            var invno = invm.InvoiceNo();
                            var bookid;
                            self.ActionType("InvoiceItem");
                            $.ajax({
                                method: "POST",
                                type: "POST",
                                dataType: "Json",
                                beforeSend: function () {
                                    $("#loader").show();
                                },
                                complete: function () {
                                    $("#loader").hide();
                                    generatedInvoiceDetails.InvoiceDocumentPath(docpath);
                                    self.GetInvoiceBookingDetails(bookid);
                                },
                                url: '/Payment/ManagePayment/SaveInvoiceDetail',
                                data: ko.toJSON({ invoice: self }),
                                contentType: 'application/json; charset=utf-8',
                                success: function (response) {
                                    if (response != null) {

                                        if (response.StatusMessage != "") {
                                            if (response.IsSuccess == false) {
                                                alertify.error(response.StatusMessage);
                                            }
                                            else {

                                                $("#BookingNo").val(response.BookingNo);
                                                $("#InvoiceNo").val(response.InvoiceNo);
                                                $("#ProjectId").val(response.ProjectId);
                                                docpath = "/UploadFiles/" + response.BookingNo + "/" + response.InvoiceNo + "/" + response.BookingNo + "-" + response.InvoiceNo + ".pdf";

                                                self.InvoiceDocumentPathT(docpath);
                                                ////self.GeneratedInvoiceListVM().find(x => x.InvoiceNo() == invm.InvoiceNo()).InvoiceDocumentPath(docpath);
                                                //var tt = self.GeneratedInvoiceListVM().find(x => x.InvoiceNo() == invm.InvoiceNo());
                                                //tt.InvoiceDocumentPath(docpath);

                                                //self.TempInvoiceListVM = ko.observableArray([]);
                                                //generatedInvoiceDetails.InvoiceDocumentPath(docpath);
                                                //self.GeneratedInvoiceListVM.push(generatedInvoiceDetails);

                                                //$("#divinvoice").submit();
                                                SaveInvoiceDocumentFile();//add by skumar
                                                self.InvoiceGridListModel.removeAll();
                                                self.InvoiceGridListModel.push(new InvoiceGridVM());

                                                self.InvoiceNo('');
                                                self.InvoiceBillAmount('');
                                                self.InvoiceDate('');
                                                //self.InvoiceDocumentPath = ko.observable();
                                                self.InvoiceDocumentPathT = ko.observable();
                                                self.BookingNo('');

                                                self.ActionType('');

                                                bookid = response.BookingId;
                                                //self.GetInvoiceBookingDetails(response.BookingId);
                                                self.IsEdit(false);
                                            }
                                        }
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

    // delete invoice details.
    self.DeleteGeneratedInvoiceItem = function (invoice) {

        //self.GeneratedInvoiceList.remove(invoice);
        alertify.confirm('Confirm Delete', 'Are you delete this booking invoice?', function () {

            // delete the booking invoice
            $.ajax({
                method: "POST",
                type: "POST",
                beforeSend: function () {
                    $("#loader").show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                dataType: "Json",
                url: '/Payment/ManagePayment/DeleteBookingInvoice',
                data: ko.toJSON({ invoiceNo: invoice.InvoiceId(), bookingNo: self.bookingNo() }),
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    if (response != null) {

                        self.GetInvoiceBookingDetails(self.BookingId());
                        alertify.success("Booking invoice removed successfully.");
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
            , function () {

                //do nothing.
            });
    }

    self.EditGeneratedInvoiceItem = function (invoice) {
        if (invoice != undefined) {
            if (invoice.InvoiceItemList().length > 0) {

                self.InvoiceGridListModel.removeAll();
                self.InvoiceNo(invoice.InvoiceNo());
                self.InvoiceId(invoice.InvoiceId());
                self.InvoiceBillAmount(invoice.InvoiceBillAmount());

                if (invoice.InvoiceDate() != null && invoice.InvoiceDate() != undefined) {
                    self.InvoiceDate(new Date(parseInt(invoice.InvoiceDate().replace("/Date(", "").replace(")/", ""), 10)));
                }

                //self.InvoiceDocumentPath(invoice.InvoiceDocumentPath());
                self.InvoiceDocumentPathT(invoice.InvoiceDocumentPath());
                self.BookingNo(invoice.BookingNo());

                for (var i = 0; i < invoice.InvoiceItemList().length; i++) {
                    var item = invoice.InvoiceItemList()[i];
                    self.IsEdit(true);
                    self.InvoiceGridListModel.push(new InvoiceGridVM(item));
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
                    DocumentTypeId: dvm.DocumentRefId(),
                    DocumentName: idoc.DocumentName(),
                    DocumentType: idoc.DocumentName(),
                    DocumentPath: undefined
                };
                self.InvoiceDocumentList.push(new InvoiceDocumentVM(docs));
            }
            else {
                alertify.error('Document type already added.');
            }
        }
        else {
            alertify.error('Please select document type.');
        }
    }

    self.SubmitInvoiceForm = function (model, event) {

        if (self.WorkDepartmentId != undefined && self.WorkDepartmentId != "" && self.GeneratedInvoiceList().length > 0) {

            self.PartyInvoiceList(self.GeneratedInvoiceList());
            self.AttachmentList(self.InvoiceDocumentList());
            self.InvoiceModel().PartyInvoiceList(self.GeneratedInvoiceList());
            self.InvoiceModel().AttachmentList(self.InvoiceDocumentList());

            for (var i = 0; i < self.PartyInvoiceList().length; i++) {
                var invoice = self.PartyInvoiceList()[i];
                if (invoice.InvoiceDate() != null && invoice.InvoiceDate() != undefined) {
                    invoice.InvoiceDate(new Date(parseInt(invoice.InvoiceDate().replace("/Date(", "").replace(")/", ""), 10)));
                }
            }
            self.ActionType("BookInvoice");
            $.ajax({
                method: "POST",
                type: "POST",
                beforeSend: function () {
                    $("#loader").show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                dataType: "Json",
                url: '/Payment/ManagePayment/SubmitInvoiceDetail',
                data: ko.toJSON({ invoice: model }),
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    if (response != null) {
                        // after submit updload invoice documents
                        //$("#divinvoice").submit();
                        self.ActionType("BookInvoice");
                        SaveAttachmentFiles();
                        //alertify.alert('Booking invoice Saved', 'Booking invoice submitted successfully.', function () { window.location.href = "/Payment/managePayment/ManageInvoice"; });                       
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

    self.CancelInvoiceForm = function () {
        window.location.href = "/Payment/managePayment/ManageInvoice";
    }

    self.ClearInvoiceItemList = function () {
        self.InvoiceGridListModel.removeAll();
        self.InvoiceGridListModel.push(new InvoiceGridVM());

        self.InvoiceNo('');
        self.InvoiceBillAmount('');
        self.InvoiceDate('');
        self.InvoiceDocumentPath = ko.observable();
        self.InvoiceDocumentPathT = ko.observable();
        self.BookingNo('');

        //self.GetInvoiceBookingDetails(response.BookingId);
        self.IsEdit(false);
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
                self.InvoiceDocument.push({ FileName: decodeURIComponent(theFile.name), DocumentName: elemet.DocumentName, DocumentId: elemet.DocumentId });
                return function (e) { };
            })(f);

        }
    };

    self.UploadInvoiceDocs = function () {

        if (self.WorkDepartmentId() == undefined || self.WorkDepartmentId() == "") {
            return alertify.error("Please select Department");
        }

        if (self.ProjectId() == undefined || self.ProjectId() == "") {
            return alertify.error("Please select Project");
        }

        if (self.PartyId() == undefined || self.PartyId() == "") {
            return alertify.error("Please select Party");
        }

        //if (self.BookingNo() == null || self.BookingNo() == "" || self.BookingNo() == undefined) {
        if (self.BookingNo() != null && self.BookingNo() != "" && self.BookingNo() != undefined) {
            $.ajax({
                method: "POST",
                type: "POST",
                beforeSend: function () {
                    $("#loader").show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                dataType: "Json",
                url: '/Payment/ManagePayment/SaveBooking',
                data: ko.toJSON({ invoice: self }),
                contentType: 'application/json; charset=utf-8',
                success: function (response) {
                    if (response != null) {
                        // after submit updload invoice documents
                        if (self.InvoiceDocumentList().length > 0) {
                            $("#BookingNo").val(response.BookingNo);
                            $("#divinvoice").submit();
                        } else {
                            alertify.error("Add at least one document to upload.");
                        }
                    }
                    else {
                        //
                    }
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Network Error, try again later.").dismissOthers();
                }
            });

        } else {

            if (self.InvoiceDocumentList().length > 0) {
                $("#divinvoice").submit();
            } else {
                alertify.error("Add at least one document to upload.");
            }
        }
    }
}