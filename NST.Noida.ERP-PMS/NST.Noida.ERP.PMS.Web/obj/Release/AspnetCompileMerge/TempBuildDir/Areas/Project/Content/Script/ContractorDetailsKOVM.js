var Contractor = function () {
    this.PartyId = ko.observable();
    this.PartyName = ko.observable();
    this.PartyNameWithGST = ko.observable();
    this.GSTNo = ko.observable();
    this.PartyTypeId = ko.observable();
    this.PhoneNo = ko.observable();
    this.EmailId = ko.observable();
    this.PartyAddress = ko.observable();
    this.CorrespondenceAddress = ko.observable();

    this.GSTNo = ko.observable();
    this.AuthorizedSignatory = ko.observable();
    this.BankName = ko.observable();
    this.IFSCode = ko.observable();
    this.PartyAcno = ko.observable();
    this.BranchName = ko.observable();
    this.PanNo = ko.observable();
    this.TinTanNo = ko.observable();
    this.con_ContractorBondDocumentPath = ko.observable();
    this.MobileNo = ko.observable();
    this.TypeName = ko.observable();

}

var ContractorTranProject = function () {
    var self = this;
    self.TranPro_Id = ko.observable();
    self.TranPro_pro_ProjectId = ko.observable();
    self.TranPro_con_ContractorId = ko.observable();
    self.TranPro_CBNumber = ko.observable();
    self.TranPro_ContractorRate = ko.observable();
    self.TranPro_Variance = ko.observable();
    self.TranPro_Negotiation = ko.observable(false);
    self.TranPro_NegotiationRate = ko.observable();
    self.TranPro_NegotiationInitiatedDate = ko.observable();
    self.TranPro_DocumentReference = ko.observable();
    self.TranPro_SytemCreatedDate = ko.observable();
    self.TranPro_LastModifiedDate = ko.observable();
    self.TranPro_AddedBy = ko.observable();
    self.TranPro_UpdatedBy = ko.observable();
    self.TranPro_TANNumber = ko.observable();
    self.TranPro_EMD = ko.observable();
    self.TranPro_TransactionNumber = ko.observable();
    self.TranPro_DepositDate = ko.observable();
    self.TranPro_AccountsPartyUniqueID = ko.observable();
    self.TranPro_ContractorBondAmount = ko.observable();
    self.TranPro_DocumentReference = ko.observable();
    self.ApprovedBy = ko.observable();
    self.ApproveDate = ko.observable();
    self.ApprovedFlag = ko.observable();
    self.Remark = ko.observable();
    self.TabMenuId = ko.observable();
    self.Is_Draft = ko.observable(false);
    self.Negotiation_InitiationDate = ko.observable();
}

var uploadFile = function (data) {
    this._proImage_Id = ko.observable(data._proImage_Id);
    this._proImage_ProjectId = ko.observable(data._proImage_ProjectId);
    this._proImage_Name = ko.observable(data._proImage_Name);
    this._proImage_Type = ko.observable(data._proImage_Type);
    this._proImage_IsActive = ko.observable(data._proImage_IsActive);
}

var ContractorDetailsKOVM = function () {
    var self = this;
    self.projectID = ko.observable();
    self.pro_Tran_Project = ko.observable(new ContractorTranProject());
    self.contractorDetails = ko.observable(new Contractor());
    self.ContractorList = ko.observableArray([]);
    self.contractorImageGet = ko.observableArray([]);
    self.projectImageVM = ko.observableArray([]);
    self.pimsUsers = ko.observableArray([]);
    self.pimsUserId = ko.observable();
    self.AfterSaveFlag = ko.observable(false);
    self.IsCbNumberExist = ko.observable(0);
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

    self.loadContractorName = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            //url: APIUrl + 'General/GetContractors',
            url: APIUrl + 'General/GetContractorList',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.ContractorList);
            }
        });
        
        //jQuery(function () {
        //    jQuery("#BankId").kendoDropDownList({
        //        "change": BankChangeEvent,
        //        "dataSource": {
        //            "type": "aspnetmvc-ajax",
        //            "transport": { "read": { "url": APIUrl + "General/GetContractors", } },
        //            "pageSize": 100, "page": 0, "total": 0, "serverPaging": true, "serverFiltering": true, "filter": [],
        //            "schema": { "data": "Data", "total": "Total" }
        //        },
        //        "dataTextField": "Text", "dataValueField": "Id", "filter": "contains", "optionLabel": "---select---"
        //    });
        //});
    }
    self.loadContractorName();

    self.pro_Tran_Project().TranPro_con_ContractorId.subscribe(function (conId) {

        if (conId == '') {
            self.contractorDetails(new Contractor());
            self.pro_Tran_Project().TranPro_EMD('');
            self.pro_Tran_Project().TranPro_TransactionNumber('');
            self.pro_Tran_Project().TranPro_DepositDate('');
            self.pro_Tran_Project().TranPro_AccountsPartyUniqueID('');
            self.pro_Tran_Project().TranPro_Negotiation(false);
            self.pro_Tran_Project().TranPro_NegotiationRate('');
            self.pro_Tran_Project().TranPro_ContractorBondAmount('');
            self.pro_Tran_Project().TranPro_DocumentReference('');
            return false;
        }

        //ko.utils.arrayFirst(self.ContractorList(),
        //    function (item) {
        //        if (item.PartyId() == conId) {

        //            self.contractorDetails(item);
        //            self.pro_Tran_Project().TranPro_con_ContractorId(conId);
        //            // return item;
        //        }
        //        else if (conId == '') {
        //            self.contractorDetails(new Contractor());
        //        }
        //    });
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetContractorDetailsById?con_Id=' + conId,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.contractorDetails);
                self.pro_Tran_Project().TranPro_con_ContractorId(conId);
                self.pro_Tran_Project().TranPro_AccountsPartyUniqueID(response.PartyCode);
            }
        });
        
    })

    self.pro_Tran_Project().TranPro_CBNumber.subscribe(function (nval) {
        projectPMSPartialKOVM.cbNumber(nval);
        projectClosurePartialViewKOVM.cbNumber(nval);
        paymentDetailsPartialViewKOVM.cbNumber(nval);

    });
    self.pro_Tran_Project().TranPro_ContractorBondAmount.subscribe(function (nval) {
        projectPMSPartialKOVM.TranPro_ContractorBondAmount(nval);
        projectClosurePartialViewKOVM.TranPro_ContractorBondAmount(nval);
        paymentDetailsPartialViewKOVM.TranPro_ContractorBondAmount(nval);
    });
    self.pro_Tran_Project().TranPro_con_ContractorId.subscribe(function (nval) {
        $.each(self.ContractorList(), function (index, val) {
            if (val.PartyId() == nval) {
                projectPMSPartialKOVM.pro_ContractorName(val.PartyNameWithGST());
                //taskPartialViewKOVM.pro_ContractorName(val.con_Name_GST());
                projectClosurePartialViewKOVM.pro_ContractorName(val.PartyNameWithGST());
                paymentDetailsPartialViewKOVM.pro_ContractorName(val.PartyNameWithGST());
                return false;
            }
        });
    });

    self.SaveAsDraft = function () {
        $("#loader").show();
        contractorDetailsKOVM.pro_Tran_Project().Is_Draft(true);
        SaveData();
    }

    self.Submit = function () {
        $("#loader").show();
        self.pro_Tran_Project().Is_Draft(false);
        if ($(".ApproverListApprove").validationEngine("validate", { validateNonVisibleFields: false })) {
            SaveData();
            $('#SelectContactorApproverPopUp').modal('hide');
            window.location.href = "/Project/Project/ManageProjects";
        }
        else {
            $(".ApproverListApprove").validationEngine({});
            $("#loader").hide();
        }
    }
    self.SubmitByAdmin = function () {
        $("#loader").show();
        self.pro_Tran_Project().Is_Draft(false);
        SaveData();
        EnabledControlsProjectCommon();
    }
    self.btnApproveContractor = function () {
        contractorDetailsKOVM.pro_Tran_Project().ApprovedFlag(true);
        contractorDetailsKOVM.pro_Tran_Project().Remark('');
    }

    self.btnRejectedContractor = function () {
        contractorDetailsKOVM.pro_Tran_Project().ApprovedFlag(false);
        contractorDetailsKOVM.pro_Tran_Project().Remark('');
    }

    self.saveContractorRemark = function () {
        SaveContractorRemark();
    }
    self.btnCancel = function () {
        window.location.href = "/Project/Project/ManageProjects";
    }

    self.IsCbNumberExist = function () {
        var isExist = 0;
        self.pro_Tran_Project().TranPro_pro_ProjectId(self.projectID());
        $.ajax({
            type: "post",
            url: APIUrl + "project/ContractorBondAlreadyExist",
            data: ko.toJSON(contractorDetailsKOVM),
            contentType: "application/json",
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (response) {
                if (response == 1) {
                    isExist = 1;

                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                alertify.error("Failure in saving Project");
                $("#loader").hide();
            }
        });
        return isExist;
    }
    function SaveData() {
        if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
            if ($("#ContractorDetailsForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                var fileContractorReport = $("#UploadFileContractor")[0].files;
                if (fileContractorReport.length > 0) {

                    $.each(fileContractorReport, function (index, data) {
                        contractorDetailsKOVM.projectImageVM.push({ 'proImage_Name': data.name, 'proImage_Type': contractorImage, 'proImage_ProjectId': 0, 'proImage_IsActive': 0 });
                    });
                }
                $.each(contractorDetailsKOVM.contractorImageGet(), function (index, val) {
                    if (val.proImage_IsActive() == 1) {
                        var value = parseInt(val.proImage_Id());
                        idToDeleteC.push(value);
                    }
                });
                if (contractorDetailsKOVM.pro_Tran_Project().TranPro_DepositDate() != null) { contractorDetailsKOVM.pro_Tran_Project().TranPro_DepositDate = ko.observable(CorrectDate(contractorDetailsKOVM.pro_Tran_Project().TranPro_DepositDate())); }

                self.pro_Tran_Project().TranPro_pro_ProjectId(self.projectID());
                self.pro_Tran_Project().TabMenuId(ContractorDetails);
                //self.pro_Tran_Project().ApprovedBy(self.pimsUserId());

                if (self.pro_Tran_Project().Is_Draft() == false) {
                    if (self.pro_Tran_Project().ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                        self.pro_Tran_Project().ApprovedBy(self.pimsUserId());
                    }
                    else {
                        self.pro_Tran_Project().ApprovedBy(self.pro_Tran_Project().ApprovedBy());
                        self.pro_Tran_Project().ApprovedFlag(true);
                    }
                }
                else {
                    self.pro_Tran_Project().ApprovedFlag(null);
                    self.pro_Tran_Project().ApprovedFlag(null);
                    self.pro_Tran_Project().ApprovedBy(null);
                }

                $.ajax({
                    url: APIUrl + "project/AddContractorProTransDetails",
                    type: "post",
                    //data: ko.toJSON(contractorDetailsKOVM),
                    //data: ko.toJSON({ proTranProject: contractorDetailsKOVM }),
                    data: ko.toJSON({ projectImageVM: contractorDetailsKOVM.projectImageVM(), pro_Tran_Project: contractorDetailsKOVM.pro_Tran_Project() }),
                    contentType: 'application/json; charset=utf-8',
                    beforeSend: function () {
                        $('#loader').show();
                    },
                    complete: function () {
                        $("#loader").hide();
                    },
                    success: function (data) {
                        if (data > 0) {
                            if (self.projectID() != undefined && self.projectID() != 0 && self.projectID() != "" && self.projectID() != null) {
                                projectVM.GetDataForButton(self.projectID());
                            }
                            $("#ParentIDContractor").val(self.projectID());

                            $("#ContractorDetailsForm").submit();
                            alertify.success("Contractor details saved successfully"); //Data saved successfully
                            EnableDisableSumbitButton(self.projectID());

                            $("#loader").hide();
                            if (contractorDetailsKOVM.pro_Tran_Project().Is_Draft() == false && self.pro_Tran_Project().ApprovedBy() != projectVM.projectInfo.pro_AddedBy()) {
                                window.location.href = "/Project/Project/ManageProjects";
                            }
                        }
                        else if (data == -1) {
                            alertify.error("The Entered Contractor Bond Number already Exist.").dismissOthers();
                            contractorDetailsKOVM.pro_Tran_Project().TranPro_CBNumber('');

                            $("#loader").hide();
                        }
                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Something went wrong. Please contact ADMIN.");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#ContractorDetailsForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            //alertify.error("Create a project to proceed.");
        }
    }

    //function SubmitConData() {
    //    if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
    //        if ($("#ContractorDetailsForm").validationEngine("validate", { validateNonVisibleFields: true })) {

    //            $.ajax({
    //                url: APIUrl + "project/UpdateProject?projectId =" + self.projectID(),
    //                type: "post",
    //                contentType: "application/json",
    //                beforeSend: function () {
    //                    $('#loader').show();
    //                },
    //                complete: function () {
    //                    $("#loader").hide();
    //                },
    //                success: function (data) {

    //                    if (data) {
    //                        alertify.success("Data Submitted Successfully.");
    //                        EnableDisableSumbitButton(self.projectID());
    //                        $("#loader").hide();
    //                    }
    //                    else {
    //                        alertify.error("Data Not Submitted, contact ADMIN.");
    //                        $("#loader").hide();
    //                    }
    //                },
    //                error: function (jqXHR, textStatus, errorThrown) {
    //                    alertify.error("Something went wrong. Please contact ADMIN.");
    //                    $("#loader").hide();
    //                }
    //            });
    //        }
    //        else {
    //            $("#ContractorDetailsForm").validationEngine();
    //            $("#loader").hide();
    //        }
    //    }
    //    else {
    //        alertify.error("Create a project to proceed.");
    //        $("#loader").hide();
    //    }
    //}

    function SaveContractorRemark() {
        if (self.projectID() != 0 && self.projectID() != undefined && self.projectID() != null) {
            if ($("#ContractorDetailsForm").validationEngine("validate", { validateNonVisibleFields: true })) {
                var ApprovedBy = self.pimsUserId();
                var pro_ProjectId = self.projectID();
                var TabMenuId = ContractorDetails;
                var Remark = contractorDetailsKOVM.pro_Tran_Project().Remark();
                var ApprovedFlag = contractorDetailsKOVM.pro_Tran_Project().ApprovedFlag();

                $.ajax({
                    url: APIUrl + "Project/AddUpdateProjectRemark",
                    type: "post",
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
                            $('#ApprovedPopUpContractor').modal('toggle');
                            window.location.href = "/Project/Project/ManageProjects";
                        }

                    },
                    error: function (jqXHR, textStatus, errorThrown) {
                        alertify.error("Failure in saving");
                        $("#loader").hide();
                    }
                });
            }
            else {
                $("#ContractorDetailsForm").validationEngine();
                $("#loader").hide();
            }
        }
        else {
            alertify.error("Problem in Data Loading.");
            $("#loader").hide();
        }
    }

    self.fileSelectContractor = function (elemet, event) {
        var files = event.target.files;// FileList object
        // Loop through the FileList and render image files as thumbnails.
        for (var i = 0, f; f = files[i]; i++) {

            var reader = new FileReader();

            reader.onload = (function (theFile) {
                var file_name = decodeURIComponent(theFile.name);
                var extension = file_name.replace(/^.*\./, '');

                // Iff there is no dot anywhere in filename, we would have extension == filename,
                // so we account for this possibility now
                if (extension == file_name) {
                    extension = '';
                } else {
                    // if there is an extension, we convert to lower case
                    // (N.B. this conversion will not effect the value of the extension
                    // on the file upload.)
                    extension = extension.toLowerCase();
                }

                switch (extension) {
                    case 'pdf':
                        break;

                    default:
                        // Cancel the form submission
                        // event.preventDefault();
                        $("#UploadFileContractor").val('');
                        alertify.error("Please Upload only pdf document.");
                        return false;
                }

                elemet.pro_Tran_Project().TranPro_DocumentReference(decodeURIComponent(theFile.name));
                return function (e) {
                };
            })(f);

        }

    }

}