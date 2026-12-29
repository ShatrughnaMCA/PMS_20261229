var ProjectListDropDownKOVM = function () {

    var self = this;
    self.DropDownvalues = ko.observableArray();
    self.selectedValue = ko.observable();
    self.pro_ProjectId = ko.observable();
    self.pro_Name = ko.observable();
    self.pro_StackholderName = ko.observable();
    self.pro_StartDate = ko.observable('');
    self.pro_EndDate = ko.observable('');
    self.pro_Job = ko.observable();
    self.pro_Department = ko.observable();
    self.CurrentPage = ko.observable();
    self.cbNumber = ko.observable();
    self.pro_EstimatedCost = ko.observable();
    self.pro_TenderDate = ko.observable(null);
    self.TranPro_ContractorBondAmount = ko.observable();
    self.pro_ContractorName = ko.observable();
    self.pro_status = ko.observable();
    self.pro_VariationAmount = ko.observable();
    self.pro_VariationAmount_tran = ko.observable();
    self.pro_ClosureDate = ko.observable();
    self.Bond_ClosureDate = ko.observable();
    self.pro_ClosureAmount = ko.observable();
    self.pro_Remarks = ko.observable();
    //LoggedIn_userId

    //if (LoggedIn_userId != null && _appid != null) {
    //    self.getPimsUsersData(LoggedIn_userId, _appid);
    //}
    self.getDropDownData = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            url: APIUrl + 'Project/GetAllProjects?logedInUserId=' + LoggedIn_userId,
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.DropDownvalues);
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
    }
    self.getDropDownData();

    self.selectedValue.subscribe(function (value) {
        self.pro_ProjectId = value;
        var ddlselectedvalue = value != "" ? value : 0;
        if (ddlselectedvalue>=0) {
            $.ajax({
                type: "POST",
                dataType: "json",
                contentType: 'application/json;',
                url: '/Project/Project/SetSessionVariable?projectId=' + ddlselectedvalue,
                success: function (msg) {
                    var result = msg.data;
                    if (result == "success") { } else { window.location.href = MvcURL + 'Home/Index'; }
                },
                error: function (textStatus, errorThrown) {
                    alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
                }
            });
        }
        else {
            self.pro_StackholderName(null);
            self.pro_StartDate('');
            self.pro_EndDate('');
            self.pro_Job(null);
            self.cbNumber(null);
            self.pro_EstimatedCost(null);
            self.pro_TenderDate(null);
            self.TranPro_ContractorBondAmount(null);
            self.pro_ContractorName(null);
            self.pro_status(null);
            self.pro_VariationAmount(null);
            self.pro_VariationAmount_tran(null);
            self.pro_ClosureDate('');
            self.Bond_ClosureDate('');
            self.pro_ClosureAmount(null);
        }
    });
}