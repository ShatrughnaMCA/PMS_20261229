var PartyInfoPrototype = function () {
    var self = this;
    self.PartyId = ko.observable();
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    self.PartyTypeId = ko.observable();
    self.PartyEntityId = ko.observable();
    self.PhoneNo = ko.observable();
    self.MobileNo = ko.observable();
    self.Email = ko.observable();
    self.PermanentAddress = ko.observable();
    self.CorrespondAddress = ko.observable();
    self.PAN = ko.observable();
    self.GSTNo = ko.observable();
    self.TinTanNo = ko.observable();
    self.ServiceTaxNo = ko.observable();
    self.FaxNumber = ko.observable();
    self.AccountNo = ko.observable();
    self.IFSC = ko.observable();
    self.BankId = ko.observable();
    self.BankName = ko.observable();
    self.BranchId = ko.observable();
    self.BranchAddress = ko.observable();
    self.LedgerId = ko.observable();
    self.AuthorizedSignatory = ko.observable();
    self.AnnualIncome = ko.observable();
    self.YearlyTurnover = ko.observable();
    self.IsActive = ko.observable();
    self.StatusId = ko.observable();
    self.DateOfBirth = ko.observable();
    self.GenderTypeId = ko.observable();
    self.FatherName = ko.observable();
    self.MotherName = ko.observable();
    self.MaritalStatusId = ko.observable();
    self.AadharNo = ko.observable();
    self.EmployeeId = ko.observable();
    self.EmployeeCode = ko.observable();
    self.OrganizationId = ko.observable();
    self.OccupationId = ko.observable();
    self.CategoryId = ko.observable();
    self.Religion = ko.observable();
    self.IsBeneficiary = ko.observable();
    self.BeneficiaryName = ko.observable();
    self.BeneficiaryMobileNo = ko.observable();
    self.BeneficiaryEmail = ko.observable();
    self.BeneficiaryAddress = ko.observable();
    self.BeneficiaryPAN = ko.observable();
    self.BeneficiaryGSTNo = ko.observable();
    self.BeneficiaryAccountNo = ko.observable();
    self.BeneficiaryIFSC = ko.observable();
    self.BeneficiaryBank = ko.observable();
    self.BeneficiaryBankBranch = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedOn = ko.observable();

    self.PartyType = ko.observable();
    self.EntityType = ko.observable();
    self.Message = ko.observable();
};
var PartyPrototype = function () {
    var self = this;
    self.PartyId = ko.observable();
    self.EntityTypeId = ko.observable(75);
    self.PartyName = ko.observable();
    self.PartyCode = ko.observable();
    self.LedgerName = ko.computed(function () {
        return self.PartyName();
    });
    self.IsActive = ko.observable(true);
    self.PartyTypeId = ko.observable(27);
    self.IFSCode = ko.observable();
    self.PartyAcno = ko.observable();
    self.BankName = ko.observable();
    self.BranchName = ko.observable();
    self.PanNo = ko.observable();
    self.TinTanNo = ko.observable();
    self.ServiceTaxNo = ko.observable();
    self.PhoneNo = ko.observable();
    self.MobileNo = ko.observable();
    self.EmailId = ko.observable();
    self.PartyAddress = ko.observable();
    self.GSTNo = ko.observable();
    self.LedgerId = ko.observable();
    self.CreatedBy = ko.observable();
    self.CreatedOn = ko.observable();
    self.ModifiedBy = ko.observable();
    self.ModifiedOn = ko.observable();

    self.CorrespondenceAddress = ko.observable();
    self.AuthorizedSignatory = ko.observable();
    self.DateofBirth = ko.observable();
    self.Gender = ko.observable();
    self.FatherName = ko.observable();
    self.MotherName = ko.observable();
    self.MaritalStatus = ko.observable();
    self.AadhaarNumber = ko.observable();

    self.BankId = ko.observable();
    self.BranchId = ko.observable();

    self.EmployeeId = ko.observable();

    self.Status = ko.observable();

    self.IsLedgerId = ko.observable(true);

    // only  for update
    self.AccountCategoryId = ko.observable();
    self.AccountHeadId = ko.observable();
    self.PrimaryAccountId = ko.observable();
    // new added fields
    self.IsBeneficiary = ko.observable('FALSE');
    self.BeneficiaryName = ko.observable();
    self.BeneficiaryMobileNo = ko.observable();
    self.BeneficiaryEmail = ko.observable();
    self.BeneficiaryAddress = ko.observable();
    self.BeneficiaryPAN = ko.observable();
    self.BeneficiaryGSTNo = ko.observable();
    self.BeneficiaryAccountNo = ko.observable();
    self.BeneficiaryIFSC = ko.observable();
    self.BeneficiaryBank = ko.observable();
    self.BeneficiaryBankBranch = ko.observable();
};

var PartyKOVM = function () {
    var self = this;
    self.PartyInfoVM = ko.observable(new PartyInfoPrototype());
    self.PartyVM = ko.observable(new PartyPrototype());
    self.EntityTypeList = ko.observableArray([]);

    self.IsAdministrator = ko.observable(false);
    self.ActivePage = ko.observable();
    self.ActionName = ko.observable();

    self.InitializeManageContractorPage = function () {
        self.ActivePage("MANAGECONTRACTOR");
        self.BindEntityTypeDropDownList();
    };

    self.InitializeContractorPage = function (id) {
        self.ActivePage("CONTRACTOR");  
        self.BindEntityTypeDropDownList();

        if (id != undefined && id != null && id != '') {
            self.GetContractorDetailbyId(id);
        }
    };

    self.BindEntityTypeDropDownList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            //url: '/Authority/Project/GetConfigurationDataByTypeAsDataSource?FilterType=ENTITY_TYPE',
            url: '/Authority/Project/GetFMSConfigurationDataByTypeAsDataSource?FilterType=ENTITY_TYPE',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.EntityTypeList);
                self.PartyVM().PartyTypeId(27);
                self.PartyVM().EntityTypeId(75);
            }
        });
    };

    self.CancelSaveAction = function () {
        window.location.href = '/Authority/Project/ManageContractor';
    };

    self.GetContractorDetailbyId = function (Id) {
        if (parseInt(Id) > 0) {
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: '/Authority/Project/GetContractorDetailById?id=' + Id,
                success: function (response) {
                    if (response != null) {
                        ko.mapping.fromJS(response, {}, self.PartyVM);
                        self.PartyVM().IsBeneficiary('FALSE');
                        $('#EntityTypeDropDownList').data("kendoDropDownList").value(response.EntityTypeId);
                    }
                    else
                        alertify.error('Something went wrong.Contant admin');
                }
            });
        }
    };

    self.SaveContractorDetail = function () {
        if ($("#contactor-container").validationEngine('validate', { validateNonVisibleFields: false })) {
            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: '/Authority/Project/SaveContractorDetail',
                data: ko.toJSON(self.PartyVM()),
                beforeSend: function () {
                    $("#loader").show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                success: function (response) {
                    if (response != null) {
                        if (response.ErrorMsg != null) {
                            alertify.error(response.ErrorMsg);
                        }
                        else {
                            //alertify.success('Data saved successfully.');
                            //window.location.href = "/Authority/Project/ManageContractor";
                            alertify.alert('Contractor Info', 'Contractor Detail Saved successfully!', function () { window.location.href = "/Authority/Project/ManageContractor"; });
                        }
                    }
                    else
                        alertify.error('Something went wrong.Contant admin.');
                },
                error: function (jqXHR, textStatus, errorThrown) {
                    $("#loader").hide();
                }
            });
        }
        else {
            $("#addEditParty").validationEngine({});
        }
    };

    self.PartyBeneficiaryDetail = ko.computed(function () {
        self.PartyVM().BeneficiaryName(self.PartyVM().PartyName());
        self.PartyVM().BeneficiaryMobileNo(self.PartyVM().MobileNo());
        self.PartyVM().BeneficiaryEmail(self.PartyVM().EmailId());
        self.PartyVM().BeneficiaryAddress(self.PartyVM().CorrespondenceAddress());
        self.PartyVM().BeneficiaryPAN(self.PartyVM().PanNo());
        self.PartyVM().BeneficiaryGSTNo(self.PartyVM().GSTNo());
        self.PartyVM().BeneficiaryBank(self.PartyVM().BankName());
        self.PartyVM().BeneficiaryBankBranch(self.PartyVM().BranchName());
        self.PartyVM().BeneficiaryIFSC(self.PartyVM().IFSCode());
        self.PartyVM().BeneficiaryAccountNo(self.PartyVM().PartyAcno()); 
    });
};