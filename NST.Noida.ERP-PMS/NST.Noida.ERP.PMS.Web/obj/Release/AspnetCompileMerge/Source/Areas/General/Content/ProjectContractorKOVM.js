//Model
var ContractorPrototype = function () {
	var self = this;
	self.con_ContractorId = ko.observable();
	self.con_Name = ko.observable();
    self.con_Type = ko.observable();
    self.con_Mobile = ko.observable();
	self.con_PhNo = ko.observable();
	self.con_Email = ko.observable();
	self.con_Address1 = ko.observable();
    self.con_Address2 = ko.observable();
    self.con_Address3 = ko.observable();
    self.con_City = ko.observable();
    self.StateId = ko.observable();
    self.PinCode = ko.observable();
	self.con_GSTNo = ko.observable();
	self.con_SigningAuthority = ko.observable();
	self.con_BankName = ko.observable();
	self.con_IFSCCode = ko.observable();
	self.con_AccountNo = ko.observable();
	self.con_BranchName = ko.observable();
	self.con_SytemCreatedDate = ko.observable();
	self.con_LastModifiedDate = ko.observable();
	self.con_AddedBy = ko.observable();
	self.con_UpdatedBy = ko.observable();
    self.con_IsActive = ko.observable(1);
    self.con_PANno = ko.observable();
    self.con_TANno = ko.observable();
    self.con_BankNameGurantor = ko.observable();
    self.con_AadhaarNo = ko.observable();
    self.con_DINNo = ko.observable();
    
}

var result = false;

//ViewModel
function ManageContractorVM() {
	var self = this;

	self.projectContractors = ko.observableArray();

	self.editContractor = function (contractor) {
		window.location.href = 'Contractor?con_Id=' + contractor.con_ContractorId();
	}

	self.deleteContractor = function (contractor) {
		alertify.confirm(function () {
            $("#loader").show();			
        }, function () { }).setHeader('<h5><b> DELETE CONTRACTOR </b></h5> ').setting({
            'label': { ok: 'YES', cancel: 'NO' },
            'message': 'Are you sure, you want to Delete?',
            transition: 'zoom',
            'onok': function () {
                $.ajax({
                    type: "GET",
                    contentType: "application/json; charset=utf-8",
                    url: APIUrl + 'General/RemoveContractorById?con_Id=' + contractor.con_ContractorId(),
                    success: function (response) {
                        $("#loader").hide();
                        if (response) {
                            alertify.success('Deleted Successfully').dismissOthers();
                            self.projectContractors.remove(contractor);
                            MoveToPreviousPage('grid');
                        }
                        else {
                            alertify.error('Cannot be deleted as a project is assigned to it.').dismissOthers();
                        }
                    },
                    error: function (err) {
                        alertify.error('Something went wrong. Please contact admin.').dismissOthers();
                        $("#loader").hide();
                    }
                }); }
            }).show(); 
		
	}

	self.getContractors = function () {
		$.ajax({
			type: "GET",
			dataType: "Json",
            url: APIUrl + 'General/GetContractors',
			success: function (response) {
                ko.mapping.fromJS(response, {}, self.projectContractors);

			}
		});
	}
	self.getContractors();

	//to go back to dashboard
	self.btnCancel = function () {
		window.location.href = "/";
	}
}

function ContractorVM(con_Id) {
	var self = this;
    self.contractorType = ko.observableArray([]);
    self.StateList = ko.observableArray([]);
	self.projectId = ko.observable();
    self.contractor = new ContractorPrototype();
	self.isEnabled = ko.observable();
	if (con_Id)
		self.isEnabled(false);
	else
		self.isEnabled(true);
	//binding AssignedTo dropdown
	self.getContractorType = function () {
		$.ajax({
			type: "GET",
			dataType: "Json",
			url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + 'ContractorType',
            success: function (response) {
                if (response != null) {
                    ko.mapping.fromJS(response, {}, self.contractorType);
                    conVM.contractor.con_Type(nCompany);
                }
                
			}
		});
	}

    self.getContractorType();

    self.getStateList = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'General/GetStateList',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.StateList);
            }
        });
    }

    self.getStateList();

	self.getContractorById = function () {
		if (con_Id) {
			$.ajax({
				type: "GET",
				dataType: "Json",
				url: APIUrl + 'General/GetContractorById?con_Id=' + con_Id,
				success: function (response) {
					ko.mapping.fromJS(response, {}, self.contractor);
				}
			});
		}
	}
	self.getContractorById();

    self.saveContractor = function () {
        
		self.contractor.con_Type.valueHasMutated();
        if ($("#formID").validationEngine('validate')) {
            $("#btnSaveContractor").prop('disabled', true);
			$.ajax({
				type: "POST",
				contentType: "application/json; charset=utf-8",
				url: APIUrl + 'General/SaveContractor',
                data: ko.toJSON(self.contractor),
                beforeSend: function () {
                    $("#loader").show();
                },
                complete: function () {
                    $("#loader").hide();
                },
                success: function (data) {
                    $("#btnSaveContractor").prop('disabled', false);
                    if (!data) {
                        alertify.error("Data Already Exist with GST No./TIN No./PAN No.");

                    }
                    else {
                        //$("#btnSaveContractor").prop('disabled', false);
                        //window.location.hash = data;
                        //window.location.href = "ManageContractors" + window.location.hash;
                        //window.history.back();
                        alertify.success("Data Saved Successfully");
                        window.location.href = "/General/ManageContractor/ManageContractors"
                    }
                },
                error: function (jqXHR, textStatus, errorThrown) {
                    alertify.error("Failure in saving Project");
                    $("#btnSaveContractor").prop('disabled', false);
                    $("#loader").hide();
                }
			});
        }
        
	}

	self.cancel = function () {
		window.history.back();
	}
}

function ContractorHeaderVM() {
	var self = this;
	self.addNewContractor = function () {
		window.location.href = "Contractor";
	}
}

