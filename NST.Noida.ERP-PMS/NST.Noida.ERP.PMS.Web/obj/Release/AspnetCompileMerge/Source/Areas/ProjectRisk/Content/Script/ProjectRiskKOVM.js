//Model
var RiskPrototype = function (projectId) {
	var self = this;
	self.ris_Id = ko.observable();
	self.ris_pro_ProjectId = ko.observable(projectId());
	self.ris_Risk_Issue = ko.observable();
	self.ris_Mitigation = ko.observable();
	self.ris_AssignedTo = ko.observable();
	self.ris_SytemCreatedDate = ko.observable();
	self.ris_LastModifiedDate = ko.observable();
	self.ris_AddedBy = ko.observable();
	self.ris_UpdatedBy = ko.observable();
	self.ris_IsActive = ko.observable(1);
	self.ProjectInfo = ko.observable();
	self.ris_Status = ko.observable(1);
	self.ris_IsDone = ko.observable(true);
    self.ris_IsEdited = ko.observable(true);

    self.ris_StatusName = ko.observable();
}



//ViewModel
function RiskViewModel() {
	var self = this;
	self.status = ko.observableArray([]);
	self.assignedTo = ko.observableArray([]);
	self.projectRisks = ko.observableArray();
	self.projectOldRisks = [];
	self.deletedRisks = ko.observableArray();
	self.projectId = ko.observable();

	self.editRisk = function (risk) {
		risk.ris_IsDone(!risk.ris_IsDone());
		risk.ris_IsEdited(true);
	}

	self.removeRisk = function (risk) {
		if (risk.ris_Id()) {
			risk.ris_IsActive(2);
			self.deletedRisks.push(risk);
		}
		self.projectRisks.remove(risk);
		MoveToPreviousPage('grid');
	}

	//binding status dropdown
	self.getStatus = function () {
		$.ajax({
			type: "GET",
			dataType: "Json",
			url: APIUrl + 'General/GetStatusList',
			success: function (response) {
				ko.mapping.fromJS(response, {}, self.status);
			}
		});
	}

	self.getStatus();

	//binding AssignedTo dropdown
	self.getAssignedTo = function () {
		$.ajax({
			type: "GET",
			dataType: "Json",
			url: APIUrl + 'General/GetConfigValuesListByTypeName?masterDataType=' + 'AssignedTo',
			success: function (response) {
				ko.mapping.fromJS(response, {}, self.assignedTo);
			}
		});
	}

	self.getAssignedTo();

	//method called when project is selected
	//projectPMSPartialKOVM.selectedValue.subscribe(function (projectId) {
	//	self.projectId(projectId);
	//	if (projectId) {
	//		$("#loader").show();
	//		$.ajax({
	//			type: "GET",
	//			dataType: "Json",
	//			url: APIUrl + 'projectrisks/GetProjectRisksByProjectId/?projectId=' + projectId,
	//			success: function (response) {
	//				ko.mapping.fromJS(response, {}, self.projectRisks);
	//				self.projectOldRisks = response;
	//				$("#loader").hide();
	//			}
	//		});
	//	}
	//	else {
	//		self.projectRisks([]);
	//	}
	//	$("#loader").hide();
	//	MoveToFirstPage('grid');
	//});

	function checkValidation() {
		for (var i = 0; i < self.projectRisks().length; i++) {
			var risk = self.projectRisks()[i];
			if (risk.ris_Risk_Issue() === undefined || risk.ris_Mitigation() === undefined || risk.ris_AssignedTo() === undefined) {
				var gridR = $("#grid").data("kendoGrid");
				var dataSource = gridR.dataSource;
				var items = dataSource.data().length;
				var pageSize = dataSource.pageSize();
				var pageNum = parseInt((i + 1) / pageSize) + 1;
				dataSource.page(pageNum);
				return true;
			}
		}
		return false;
	}

	//method called when submitted
	self.sendData = function () {
		//$('#ErrorMsg').validationEngine('hide');
		if ($("#riskForm").validationEngine('validate', { validateNonVisibleFields: true })) {
			$("#loader").show();
			var reCheck = checkValidation();
			if (reCheck) {
				$('#ErrorMsg').validationEngine('showPrompt', 'Please fill all fields.', "updatePromptsPosition");
				$("#loader").hide();
				return;
			}
			projectRisks = self.projectRisks().concat(self.deletedRisks());
			var allRisks = ko.mapping.toJS(projectRisks);
			for (var i = 0; i < allRisks.length; i++) {
				if ((allRisks[i].ris_IsActive === 2 || allRisks[i].ris_IsEdited || allRisks[i].ris_Id === undefined) === false) {
					allRisks.splice(i--, 1);
				}
			}
			if (allRisks.length > 0) {
				$.ajax({
					type: "POST",
					contentType: "application/json; charset=utf-8",
					url: APIUrl + 'projectrisks/SaveProjectRisks/',
					data: JSON.stringify(allRisks),
					success: function (data) {
						if (data)
							alertify.success('Record Saved Successfully').dismissOthers();
						else
							alertify.error('Something went wrong').dismissOthers(); 
						projectPMSPartialKOVM.selectedValue.valueHasMutated();
						$("#loader").hide();
					}
				});
			}
			else {
				if (riskVM.projectId()) {
					alertify.success('Nothing was changed. Already up to date.').dismissOthers(); 
				}
				else {
                    alertify.error("Create a project to proceed.");
				}
				$("#loader").hide();
			}
		}
	}

	//method called when cancel in grid is pressed
	self.cancelRisk = function (risk) {
		if (risk.ris_Id() !== undefined) {
			var index = self.projectRisks.indexOf(risk);
			var oldRisk = self.projectOldRisks[index];
			self.projectRisks.replace(risk, ko.mapping.fromJS(oldRisk));
			self.projectRisks()[index].ris_IsEdited(false);
		}
	}

	//to go back to dashboard
	self.btnCancel = function () {
		window.location.href = "/";
	}
}

function RiskHeaderVM() {
	var self = this;
	self.addNewRisk = function () {
		if (riskVM.projectId()) {
			riskVM.projectRisks.push(new RiskPrototype(riskVM.projectId));
			MoveToLastPage('grid');
		}
		else {
			alertify.error("Please select project first.").dismissOthers(); 
		}
	}
}

