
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

var ProjectPaymentKOVM = function () {
    var self = this;
    self.pro_ProjectId = ko.observable();
    self.invoice_process_paid = ko.observable(invoice_Process_Paid);
    self.TotalInvoiceDetailsList = ko.observableArray([]);
    self.InvoiceDetailsHeaderList = ko.observableArray([]);
    self.InvoiceDetailsList_deleted = ko.observableArray([]);

    self.InvoiceDetailsList = ko.observableArray([]);
    self.oldInvoiceDetailsList = ko.observableArray([]);
    self.InvoiceProcessList = ko.observableArray([]);
    self.visible = ko.observable(false);
    self.Is_DraftFlag = ko.observable(false); self.ApprovedBy = ko.observable();

    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);
    self.ApprovedFlag = ko.observable(false);
    self.Remarks = ko.observable();
    //Bind PIMS Users DropDown
    //self.getPimsUsersData = function () {
    //    //APIURL
    //    // var userName = self.UserName();
    //    $.ajax({
    //        type: "Get",
    //        dataType: "Json",
    //        //url: 'http://localhost:8081/api/ManageApplications/GetAllUser?UserName=' + userName, 
    //        url: APIUrl + 'General/GetPIMSUsers',
    //        //url: PMISAPIurl+'ManageApplications/GetAllUser?UserName=' + userName, 
    //        success: function (response) {
    //            ko.mapping.fromJS(response, {}, paymentVM.pimsUsers);
    //        }
    //    });
    //}
    //self.getPimsUsersData();
    self.getPimsUsersData = function (userid, _appId) {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetApproversListByApplicationId?logedInUserId=' + userid + '&applicationId=' + _appId,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.pimsUsers);
            }
        });
    }
    if (LoggedIn_userId != null && _appid != null) {
        self.getPimsUsersData(LoggedIn_userId, _appid);
    }

    self.invh_TotalAmount = ko.computed(function () {
        var total = 0;
        for (var i = 0; i < self.InvoiceDetailsHeaderList().length; i++) {
            if (self.InvoiceDetailsHeaderList()[i].inv_TotalAmount())
                total += parseFloat(self.InvoiceDetailsHeaderList()[i].inv_TotalAmount());
        }
        return total.toFixed(2);
    });

    self.SetGSTorIGST = function (obj, event) {
        var data = obj.IsGSTorIGST();
        if (data == "1")
            obj.inv_IGST(0);
        else {
            obj.inv_CGST(0);
            obj.inv_SGST(0);
        }
        obj.IsGSTorIGST(data);
    }

    self.SetGSTorIGST_out = function (obj, event) {
        var data = obj.IsGSTorIGST_out();
        if (data == "1")
            obj.inv_IGST_out(0);
        else {
            obj.inv_CGST_out(0);
            obj.inv_SGST_out(0);
        }
        obj.IsGSTorIGST_out(data);
    }

    self.fileSelect = function (elemet, event) {
        var files = event.target.files;// FileList object
        // Loop through the FileList and render image files as thumbnails.
        for (var i = 0, f; f = files[i]; i++) {

            var reader = new FileReader();

            reader.onload = (function (theFile) {
                var eleIndex = elemet.inv_index();
                paymentVM.InvoiceDetailsHeaderList()[eleIndex].inv_InvoicePath(escape(theFile.name));
                return function (e) {

                    //paymentVM.InvoiceDetailsHeaderList()[eleIndex].inv_InvoicePath(escape(theFile.name))
                    //self.files.push(new FileModel(escape(theFile.name), e.target.result));
                };
            })(f);

        }
    };

    self.loadInvoiceProcessList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + 'Invoice_Process',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.InvoiceProcessList);
            }
        });
    }
    self.loadInvoiceProcessList();

    self.EditInvoiceDetail = function (data) {

        if (self.InvoiceDetailsList().length > 0) {
            if (data != null) {
                var flag = false;
                flag = !data.IsVisible();

                data.IsVisible(flag);// to handle visibility of input and label           

                if (data.inv_Id() > 0) {
                    data.data_Type('updated');
                }
            }
        } /*else { alertify.error("No data found").dismissOthers(); }*/
    }

    self.RemoveInvHeaderDetail = function (invoice) {
        self.InvoiceDetailsHeaderList.remove(invoice);
        if (self.InvoiceDetailsHeaderList().length == 0) { $("#InvoiceHeader").hide(); }
    }

    self.RemoveInvDetail = function (invoice) {
        if (self.InvoiceDetailsList().length > 0) {

            if (invoice.inv_Id() > 0) {
                invoice.data_Type('deleted');
                self.InvoiceDetailsList.remove(invoice);
                self.InvoiceDetailsList_deleted.push(invoice);
                MoveToPreviousPage('invoiceDetailsGrid');
            }
        } else { /*alertify.error("No data found").dismissOthers(); */ }
    }

    self.CancelInvoiceDetail = function (data) {
        if (self.InvoiceDetailsList().length > 0) {

            if (data.inv_Id() > 0) {
                if (data.data_Type() == 'updated') {
                    data.data_Type(null);
                    Arrayfilter(data);
                }
            }
            MoveToPreviousPage('invoiceDetailsGrid');
        } /*else { alertify.error("No data found").dismissOthers(); }*/
    }

    //projectPMSPartialKOVM.selectedValue.subscribe(function (projectId) {
    //    if (projectId) {
    //        $("#loader").show();
    //        self.InvoiceDetailsList_deleted([]);
    //        self.InvoiceDetailsList([]);
    //        self.oldInvoiceDetailsList([]);
    //        self.InvoiceDetailsHeaderList([]);
    //        $("#ParentIDPayment").val(projectId);// set it for document upload
    //        self.loadProjectPayment(projectId);
    //    }
    //    else {
    //        self.InvoiceDetailsList_deleted([]);
    //        self.pro_ProjectId(0);
    //        $("#ParentIDPayment").val(0);// set it for document upload
    //        self.InvoiceDetailsList([]);
    //        self.oldInvoiceDetailsList([]);
    //        self.visible(false);
    //        projectPaymentHeadKOVM.visible(false);
    //        self.InvoiceDetailsHeaderList([]);
    //    }
    //});

    self.loadProjectPayment = function (projectId) {
        $("#loader").show();
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json;',
            url: APIUrl + 'ProjectPayment/GetProjectPaymentsByProjectId?projectId=' + projectId,
            success: function (data) {
                self.AfterSaveFlag(false);
                if (data != null && data.length > 0) {
                    self.pro_ProjectId(projectId);
                    ko.mapping.fromJS(data, {}, self.InvoiceDetailsList);
                    ko.mapping.fromJS(data, {}, self.oldInvoiceDetailsList);

                    //self.AfterSaveFlag(true);
                }
                self.visible(true);
                projectPaymentHeadKOVM.visible(true);
                $("#loader").hide();
            },
            error: function (err) {
                alertify.error('Something went wrong');
                $("#loader").hide();
            }
        });
    }

    self.SaveAsDraft = function () {
        $("#loader").show();
        self.Is_DraftFlag(true);
        SavePaymentData();
    }

    self.SubmitPayment = function () {
        $("#loader").show();
        self.Is_DraftFlag(false);
        if ($(".ApproverListApprove").validationEngine("validate", { validateNonVisibleFields: false })) {
            SavePaymentData();
            $('#SelectApproverPopUp').modal('hide');
            window.location.href = "/Project/Project/ManageProjects";
        }
        else {
            $(".ApproverListApprove").validationEngine({});
            $("#loader").hide();
        }
    }

    self.SubmitPaymentAdmin = function () {
        $("#loader").show();
        self.Is_DraftFlag(false);
        SavePaymentData();
        EnabledControlsProjectCommon();
    }

    function SavePaymentData() {
        if (self.pro_ProjectId() > 0) {

            if (self.InvoiceDetailsList().length <= 0 && self.InvoiceDetailsList_deleted().length <= 0 && self.InvoiceDetailsHeaderList().length <= 0) {
                alertify.error("Please Insert Payment Data").dismissOthers();
                if (self.Is_DraftFlag() == true) {
                    $('.nav-tabs a[href="#tab' + 8 + '"]').tab('show');
                    $("#loader").hide();
                }
                return false;
            }

            var isValid = $("#PaymentForm").validationEngine('validate', { validateNonVisibleFields: true });
            var isValidHeader = $("#PaymentFormHeader").validationEngine('validate', { validateNonVisibleFields: true });

            if (isValid && isValidHeader) {
                $.each(self.InvoiceDetailsHeaderList(), function (index, val) {
                    val.ApprovedBy(self.pimsUserId());
                    val.TabMenuId(PaymentDetails);
                    val.Is_Draft(self.Is_DraftFlag());
                    //val.ApprovedFlag(null);
                    // new code on 23 jan 2019
                    if (val.Is_Draft() == false) {
                        if (self.ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                            val.ApprovedBy(self.pimsUserId());

                        }
                        else {
                            val.ApprovedFlag(true);
                            val.ApprovedBy(self.ApprovedBy());
                        }
                    }
                    else {
                        val.ApprovedBy(null);
                        val.ApprovedFlag(null);
                    }
                    // new code on 23 jan 2019
                });

                $.each(self.InvoiceDetailsList(), function (index, val) {
                    val.ApprovedBy(self.pimsUserId());
                    val.TabMenuId(PaymentDetails);
                    val.Is_Draft(self.Is_DraftFlag());
                    //val.ApprovedFlag(self.ApprovedFlag());
                    // new code on 23 jan 2019
                    if (val.Is_Draft() == false) {
                        if (self.ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                            val.ApprovedBy(self.pimsUserId());

                        }
                        else {
                            val.ApprovedFlag(true);
                            val.ApprovedBy(self.ApprovedBy());
                        }
                    }
                    else {
                        val.ApprovedBy(null);
                        val.ApprovedFlag(null);
                    }
                    // new code on 23 jan 2019
                });
                //self.InvoiceDetailsHeaderList.ApprovedBy(self.pimsUserId);

                if (!self.pro_ProjectId) {
                    alertify.error('Please Create project first').dismissOthers();
                    $("#loader").hide();
                    return;
                }

                //copy.invh_InvoiceDate = CorrectDate(copy.invh_InvoiceDate);
                self.TotalInvoiceDetailsList([]);
                self.TotalInvoiceDetailsList.pushAll(self.InvoiceDetailsHeaderList()); // new Added data
                self.TotalInvoiceDetailsList.pushAll(self.InvoiceDetailsList()); // updated data
                self.TotalInvoiceDetailsList.pushAll(self.InvoiceDetailsList_deleted());// Deleted data from grid

                // remove un-changed data
                self.TotalInvoiceDetailsList.remove(
                    function (item) {
                        if (item.data_Type() == 'updated') {
                            return item.inv_Process() == invoice_Process_UnPaid;
                        }
                        else {
                            return item.data_Type() == null;
                        }
                    }
                )

                $.each(self.InvoiceDetailsHeaderList(), function (index, item) {
                    if (item.inv_InvoiceDate() != null && item.inv_InvoiceDate() != undefined) {
                        item.inv_InvoiceDate = CorrectDate(item.inv_InvoiceDate());
                    }
                })


                if (self.TotalInvoiceDetailsList().length == 0) {
                    if (self.oldInvoiceDetailsList().length > 0) {
                        //$.each(self.oldInvoiceDetailsList(), function (index, item) {
                        //    item.data_Type() == 'updated';
                        //});

                        self.TotalInvoiceDetailsList.pushAll(self.oldInvoiceDetailsList());

                        $.each(self.TotalInvoiceDetailsList(), function (index, val) {
                            val.data_Type('updated');
                            //val.ApprovedBy(self.ApprovedBy());
                            val.TabMenuId(PaymentDetails);
                            val.Is_Draft(self.Is_DraftFlag());
                            //val.ApprovedFlag(self.ApprovedFlag());
                            // new code on 23 jan 2019
                            if (val.Is_Draft() == false) {
                                if (self.ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                                    val.ApprovedBy(self.pimsUserId());

                                }
                                else {
                                    val.ApprovedFlag(true);
                                    val.ApprovedBy(self.ApprovedBy());
                                }
                            }
                            else {
                                val.ApprovedBy(null);
                                val.ApprovedFlag(null);
                            }
                            // new code on 23 jan 2019
                        });
                    }
                }

                if (self.TotalInvoiceDetailsList().length > 0) {
                    $.each(self.InvoiceDetailsList(), function (index, item) {
                        if (item.inv_Process_Name() != 'UnPaid')   // && typeof (item.inv_Process_Name()) == 
                            item.inv_AmountPaidDate = CorrectDate(item.inv_AmountPaidDate());
                        //item.inv_AmountPaidDate = CorrectDate(item.inv_AmountPaidDate);
                    })
                    var copy = ko.toJSON(self.TotalInvoiceDetailsList());
                    $.ajax({
                        async: false,
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        url: APIUrl + 'ProjectPayment/SavePayment',
                        data: copy,
                        beforeSend: function () {
                            $('#loader').show();
                        },
                        complete: function () {
                            $("#loader").hide();
                        },
                        success: function (data) {
                            if (data == true) {
                                $("#PaymentFormHeader").submit();

                                if (self.pro_ProjectId() != undefined && self.pro_ProjectId() != 0 && self.pro_ProjectId() != "" && self.pro_ProjectId() != null) {
                                    projectVM.GetDataForButton(self.pro_ProjectId());
                                }

                                //$('form').validationEngine('hideAll');
                                $('#PaymentFormHeader').validationEngine('hideAll');

                                self.InvoiceDetailsHeaderList([]);
                                $("#InvoiceHeader").hide();
                                //$("#ParentIDPayment1").val(data);
                                //self.loadProjectPayment(self.pro_ProjectId());

                                $("#loader").hide();
                                alertify.success('Payment Successfully Saved.').dismissOthers();
                                self.loadProjectPayment(self.pro_ProjectId());
                                //self.AfterSaveFlag(true);
                            }
                            else {
                                $("#loader").hide();
                                alertify.error('Something went wrong').dismissOthers();
                            }
                            self.pro_ProjectId.valueHasMutated();
                        }
                    });
                }
                else {
                    //alertify.error("no change in data").dismissOthers();
                    //$.each(self.InvoiceDetailsList(), function (index, item) {
                    //    if (item.IsVisible() == true)
                    //        item.IsVisible(false);
                    //});
                    $("#loader").hide();
                }
            } else {
                $("#PaymentForm").validationEngine();
                $("#PaymentFormHeader").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            //alertify.error("Create project to proceed").dismissOthers();
            $("#loader").hide();
        }

        self.InvoiceDetailsList_deleted.removeAll();
    }

    //to go back to dashboard
    self.btnCancel = function () {
        //window.location.href = "/";
        window.location.href = "/Project/Project/ManageProjects";
    }

    self.btnPaymentApprove = function () {
        //self.TotalInvoiceDetailsList.ApprovedFlag(true);
        paymentVM.ApprovedFlag(true);
        //self.TotalInvoiceDetailsList.Remark('');
        //self.Remarks('');
    }

    self.btnPaymentReject = function () {
        //self.TotalInvoiceDetailsList.ApprovedFlag(false);
        paymentVM.ApprovedFlag(false);
        //self.TotalInvoiceDetailsList.Remark('');
        //self.Remarks('');
    }

    self.savePaymentRemark = function () {
        SavePaymentRemark();
        $('#ApprovedPopUpPayment').modal('toggle');
        window.location.href = "/Project/Project/ManageProjects";
    }

    function SavePaymentRemark() {
        if (self.pro_ProjectId() != 0 && self.pro_ProjectId() != undefined && self.pro_ProjectId() != null) {
            if ($("#PaymentForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                //self.NITRateData().pro_ProjectId(self.projectID());
                //nITRatesKOVM.NITRateData().ApprovedBy(self.pimsUserId());
                //nITRatesKOVM.NITRateData().TabMenuId(NITRates);

                var ApprovedBy = self.pimsUserId();
                var pro_ProjectId = self.pro_ProjectId();
                var TabMenuId = PaymentDetails;
                //var Remark = paymentVM.TotalInvoiceDetailsList().Remark();
                //var ApprovedFlag = paymentVM.TotalInvoiceDetailsList().ApprovedFlag();
                var Remark = paymentVM.Remarks();
                var ApprovedFlag = self.ApprovedFlag();

                var dataVal = paymentVM.TotalInvoiceDetailsList;
                $.ajax({
                    url: APIUrl + "Project/AddUpdateProjectRemark",
                    type: "post",
                    //data: ko.toJSON(dataVal),
                    data: "{ ApprovedBy: '" + ApprovedBy + "',pro_ProjectId:'" + pro_ProjectId + "',TabMenuId:'" + TabMenuId + "',Remark:'" + Remark + "',ApprovedFlag:'" + ApprovedFlag + "' }",
                    contentType: "application/json",
                    beforeSend: function () {
                        $('#loader').show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (data) {
                        if (data > 0) {
                            alertify.success("Data saved successfully");
                            $("#loader").hide();
                            EnableDisableSumbitButton(data);

                        }

                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Failure in saving");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#PaymentForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Problem in Data Loading.");
            $("#loader").hide();
        }
    }


    ko.observableArray.fn.pushAll = function (valuesToPush) {
        var underlyingArray = this();
        this.valueWillMutate();
        ko.utils.arrayPushAll(underlyingArray, valuesToPush);
        this.valueHasMutated();
        return this;
    };

    // function to replace data/item/object in Array
    function Arrayfilter(paymentInvoice) {

        if (paymentVM.oldInvoiceDetailsList().length > 0) {

            ko.utils.arrayForEach(paymentVM.oldInvoiceDetailsList(), function (paymentInvoice_Old) {

                if (paymentInvoice_Old.inv_Id() == paymentInvoice.inv_Id()) {

                    var unmapped = ko.mapping.toJS(paymentInvoice_Old);// unmapped object form old array 
                    var objpaymentInvoiceOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                    paymentVM.InvoiceDetailsList.replace(paymentInvoice, objpaymentInvoiceOld); // replace that observable object in that array/list

                }
            });
        }
    }
}
