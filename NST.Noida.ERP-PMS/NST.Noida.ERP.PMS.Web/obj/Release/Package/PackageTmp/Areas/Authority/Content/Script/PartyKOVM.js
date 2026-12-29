var Party = function (data) {
    var self = this;
    self.PartyId = ko.observable();
    self.EntityTypeId = ko.observable();
    self.PartyName = ko.observable();
    self.IsActive = ko.observable();
    self.PartyTypeId = ko.observable();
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

    self.COALedgerDetail = ko.observable(new COADetails());
    self.EmployeeId = ko.observable();

    self.SelectedPartyId = ko.observable(); // contractor Id , allottee Id or etc depends on party type id
    self.Status = ko.observable();
    self.LedgerName = ko.computed(function () {
        return self.PartyName();
    });

    self.IsLedgerId = ko.observable(true);

    // only  for update
    self.AccountCategoryId = ko.observable();
    self.AccountHeadId = ko.observable();
    self.PrimaryAccountId = ko.observable();

    if (data != null)
        ko.mapping.fromJS(data, {}, self);
}

var COADetails = function () {
    var self = this;
    self.AccountCategoryId = ko.observable();
    self.AccountHeadId = ko.observable();
    self.PrimaryAccountId = ko.observable();
    self.AccountCategoryName = ko.observable();
    self.AccountHeadName = ko.observable();
    self.PrimaryAccountName = ko.observable();
}

var PartyKOVM = function () {
    var self = this;
    self.PartyVM = ko.observable(new Party(null));
    self.PartyVM_Empty = ko.observable(new Party(null));
    self.PartyTypeList = ko.observableArray([]);
    self.PartyList = ko.observableArray([]);
    self.BankList = ko.observableArray([]);
    self.BranchList = ko.observableArray([]);
    self.GenderList = ko.observableArray([]);
    self.EntityTypeList = ko.observableArray([]);
    self.minDate = new Date(1900, 0, 1);

    self.AccountCategoryCombo = ko.observableArray([]);
    self.AccountHeadCombo = ko.observableArray([]);
    self.PrimaryAccountCombo = ko.observableArray([]);

    self.GetPartyDropDown = function () {

        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetPartyDropDown',
            success: function (response) {
                ko.mapping.fromJS(response.PartyTypeList, {}, partyKOVM.PartyTypeList);
                ko.mapping.fromJS(response.GenderList, {}, partyKOVM.GenderList);
                ko.mapping.fromJS(response.EntityTypeList, {}, partyKOVM.EntityTypeList);
                self.PartyVM().PartyTypeId("27");
                self.GetAccountCategoryropDown();

            }
        });
    }

    self.GetAccountCategoryropDown = function () {

        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetAccountCategoryDropDown',
            success: function (response) {
                if (response != null) {
                    ko.mapping.fromJS(response, {}, partyKOVM.AccountCategoryCombo);
                }
                else {
                    ko.mapping.fromJS([], {}, partyKOVM.AccountCategoryCombo);

                    self.PartyVM.COALedgerDetail()
                        .AccountHeadId('')
                        .PrimaryAccountId('')
                        .AccountCategoryId('');
                }
            }
        });
    }
    

    self.PartyVM().COALedgerDetail().AccountCategoryId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {

            $.ajax({
                type: "GET",
                dataType: "Json",
                url: APIUrl + 'General/GetAllHeadDropDown?accountCategoryId=' + newValue,
                success: function (response) {
                    if (response != null) {
                        ko.mapping.fromJS([], {}, partyKOVM.AccountHeadCombo);
                        ko.mapping.fromJS([], {}, partyKOVM.PrimaryAccountCombo);
                        if (partyKOVM.PartyVM().PartyId() == null)
                            self.PartyVM().COALedgerDetail()
                                .AccountHeadId('')
                                .PrimaryAccountId('');

                        if (response != null) {
                            ko.mapping.fromJS(response, {}, partyKOVM.AccountHeadCombo);
                            self.PartyVM().COALedgerDetail().AccountHeadName();
                        }
                    }
                }
            });
        }
    });

    self.PartyVM().COALedgerDetail().AccountHeadId.subscribe(function (newValue) {
        if (isNaN(newValue) == false && newValue != "") {
            $.ajax({
                type: "GET",
                dataType: "Json",
                url: APIUrl + 'General/GetPrimaryDropDown?accountHeadId=' + newValue,
                success: function (response) {
                    ko.mapping.fromJS([], {}, partyKOVM.PrimaryAccountCombo);
                    if (partyKOVM.PartyVM().PartyId() == null)
                        self.PartyVM().COALedgerDetail().PrimaryAccountId('');

                    if (response != null) {
                        ko.mapping.fromJS(response, {}, partyKOVM.PrimaryAccountCombo);
                    }
                }
            });
        }
    });

    self.PartyVM().PartyTypeId.subscribe(function (data) {
        var typeId = data;
        self.PartyVM().EntityTypeId(75);
    })

    self.PartyVM().EntityTypeId.subscribe(function (data) {
        if (data == 75) { // in case of individual
            self.PartyVM()
                .TinTanNo('')
                .ServiceTaxNo('')
                .AuthorizedSignatory('')
        }
        else if (data == 76) { // in case of company
            self.PartyVM()
                .Gender(0)
                .DateofBirth('')
                .MotherName('')
                .FatherName('')
        } else if (data == 0 || data == undefined) { // in case of company
            self.PartyVM()
                .Gender(0)
                .DateofBirth('')
                .MotherName('')
                .FatherName('')
                .TinTanNo('')
                .ServiceTaxNo('')
                .AuthorizedSignatory('')
        }
    })

    self.CancelData = function () {
        window.location.href = '/General/ManageContractor/ManagePartyMaster';
    }

    self.GetPartybyId = function (Id) {
        if (parseInt(Id) > 0) {

            $.ajax({
                type: "GET",
                dataType: "Json",
                url: APIUrl + 'General/GetPartyById?id=' + Id,
                success: function (response) {
                    if (response != null) {
                        ko.mapping.fromJS(response, {}, self.PartyVM);
                        ko.mapping.fromJS(response.COALedgerDetail, {}, self.PartyVM().COALedgerDetail);
                        if (response.LedgerId > 0)
                            partyKOVM.PartyVM().IsLedgerId(true);
                    }
                    else
                        alertify.error('Something went wrong.Contant admin');
                }
            });
        }
    }

    self.SaveData = function () {
        if ($("#addEditParty").validationEngine('validate', { validateNonVisibleFields: false })) {

            if (self.PartyVM().IsLedgerId()) {
                self.PartyVM()
                    .AccountCategoryId(parseInt(self.PartyVM().COALedgerDetail().AccountCategoryId()))
                    .AccountHeadId(parseInt(self.PartyVM().COALedgerDetail().AccountHeadId()))
                    .PrimaryAccountId(parseInt(self.PartyVM().COALedgerDetail().PrimaryAccountId()));
            }

            $.ajax({
                type: "POST",
                contentType: "application/json; charset=utf-8",
                url: APIUrl + 'General/SaveParty',
                data: ko.toJSON(partyKOVM.PartyVM()),
                beforeSend: function () {
                    $("#loader").show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                success: function (response) {
                    if (response != null) {
                        if (response.status == parseInt(_duplicateRecord)) {
                            alertify.error("Duplicate Data cannot be saved");
                        }
                        else if (response.ErrorMsg != null) {
                            alertify.error(response.ErrorMsg);
                        }
                        else {
                            alertify.success('Data saved successfully.');
                            window.location.href = "/General/ManageContractor/ManagePartyMaster";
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
    }

    self.GetPartyDropDown();

    self.IsLedgerName = function () {
        var IsLedgerName = 'No';
        if (partyKOVM.PartyVM().LedgerId() > 0) {
            IsLedgerName = "Yes";
        }
        return IsLedgerName;
    }

    self.PartyTypeName = function () {
        var PartyType = '';
        $.each(partyKOVM.PartyTypeList(), function (index, item) {
            if (item.ConfigurationId() == self.PartyVM().PartyTypeId()) {
                PartyType = item.ConfigText();
                return false;
            }
        });
        return PartyType;
    }

    self.PartyVM().COALedgerDetail().AccountCategoryName = function () {
        var AccountCategoryName = '';
        $.each(partyKOVM.AccountCategoryCombo(), function (index, item) {
            if (item.AccountCategoryId() == self.PartyVM().COALedgerDetail().AccountCategoryId()) {
                AccountCategoryName = item.AccountCategoryDescription();
                return false;
            }
        });
        return AccountCategoryName;
    }

    self.PartyVM().COALedgerDetail().AccountHeadName = function () {
        var AccountHeadName = '';
        $.each(partyKOVM.AccountHeadCombo(), function (index, item) {
            if (item.LedgerId() == self.PartyVM().COALedgerDetail().AccountHeadId()) {
                AccountHeadName = item.LedgerName();
                return false;
            }
        });
        return AccountHeadName;
    }

    self.PartyVM().COALedgerDetail().PrimaryAccountName = function () {
        var PrimaryAccountName = '';
        $.each(partyKOVM.PrimaryAccountCombo(), function (index, item) {
            if (item.LedgerId() == self.PartyVM().COALedgerDetail().PrimaryAccountId()) {
                PrimaryAccountName = item.LedgerName();
                return false;
            }
        });
        return PrimaryAccountName;
    }
}