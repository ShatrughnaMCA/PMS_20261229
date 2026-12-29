var ProjectClosurePartialViewKOVM = function () {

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
    self.pro_EstimatedCostNegotiated = ko.observable();


    self.pro_Closure_ActualCompletionDate = ko.observable();
    self.pro_Closure_PanaltyTimeExtention = ko.observable();
    self.pro_Closure_DefaultMemo = ko.observable();
    self.pro_Closure_AnyOtherRecovery = ko.observable();
    self.pro_Closure_JuniorManager = ko.observable();
    self.pro_Closure_Manager = ko.observable();
    self.pro_Closure_SeniorManager = ko.observable();
    self.pro_Closure_SecurityWithHeldAmount = ko.observable();
    // To get Percentage DropDown Data that is shown in mil_TotalWorkPercentage------------
    //self.getDropDownData = function () {
    //    $.ajax({
    //        type: "GET",
    //        dataType: "Json",
    //        url: APIUrl + 'Project/GetAllProjects',
    //        success: function (response) {
    //            ko.mapping.fromJS(response, {}, self.DropDownvalues);
    //        },
    //        error: function (textStatus, errorThrown) {
    //            alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
    //        }
    //    });
    //}
    //self.getDropDownData();

    self.selectedValue.subscribe(function (value) {
        self.pro_ProjectId = value;

        // load your grid data using specific functions

        //if (self.CurrentPage() == "closure") {
        //    projectClosureModel.ProjectMilestoneDetails();
        //}
        if (value) {
            $.ajax({
                type: "GET",
                dataType: "json",
                contentType: 'application/json;',
                url: APIUrl + 'Project/GetProjectDetailsByProjectId?projectId=' + self.pro_ProjectId(),

                success: function (data) {
                    if (data != null) {
                        self.pro_StackholderName(data.pro_StackholderName);
                        self.pro_StartDate(data.pro_StartDate);
                        self.pro_EndDate(data.pro_EndDate);
                        self.pro_Job(data.pro_Job);
                        self.cbNumber(data.cbNumber);
                        self.pro_EstimatedCost(data.pro_EstimatedCost);
                        self.pro_TenderDate(data.pro_TenderDate);
                        self.TranPro_ContractorBondAmount(data.TranPro_ContractorBondAmount);
                        self.pro_ContractorName(data.pro_ContractorName);
                        self.pro_status(data.pro_status);
                        self.pro_VariationAmount(data.pro_VariationAmount);
                        self.pro_VariationAmount_tran(data.pro_VariationAmount_tran);
                        self.pro_ClosureDate(data.pro_ClosureDate);
                        self.Bond_ClosureDate(data.Bond_ClosureDate);
                        self.pro_ClosureAmount(data.pro_ClosureAmount);
                        self.pro_Remarks(data.pro_Remarks);
                        self.pro_EstimatedCostNegotiated(data.pro_EstimatedCostNegotiated);


                        self.pro_Closure_ActualCompletionDate(data.pro_Closure_ActualCompletionDate);;
                        self.pro_Closure_PanaltyTimeExtention(data.pro_Closure_PanaltyTimeExtention);;
                        self.pro_Closure_DefaultMemo(data.pro_Closure_DefaultMemo);;
                        self.pro_Closure_AnyOtherRecovery(data.pro_Closure_AnyOtherRecovery);;
                        self.pro_Closure_JuniorManager(data.pro_Closure_JuniorManager);;
                        self.pro_Closure_Manager(data.pro_Closure_Manager);;
                        self.pro_Closure_SeniorManager(data.pro_Closure_SeniorManager);;
                        self.pro_Closure_SecurityWithHeldAmount(data.pro_Closure_SecurityWithHeldAmount);;

                    }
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
            self.pro_EstimatedCostNegotiated(null);
        }
    });

    self.GetPartialHeaderData = function (ProjectId) {
        if (ProjectId != undefined && ProjectId != 0) {
            $.ajax({
                type: "GET",
                dataType: "json",
                contentType: 'application/json;',
                url: APIUrl + 'Project/GetProjectDetailsByProjectId?projectId=' + self.pro_ProjectId(),

                success: function (data) {
                    if (data != null) {
                        self.pro_StackholderName(data.pro_StackholderName);
                        self.pro_StartDate(data.pro_StartDate);
                        self.pro_EndDate(data.pro_EndDate);
                        self.pro_Job(data.pro_Job);
                        self.cbNumber(data.cbNumber);
                        self.pro_EstimatedCost(data.pro_EstimatedCost);
                        self.pro_TenderDate(data.pro_TenderDate);
                        self.TranPro_ContractorBondAmount(data.TranPro_ContractorBondAmount);
                        self.pro_ContractorName(data.pro_ContractorName);
                        self.pro_status(data.pro_status);
                        self.pro_VariationAmount(data.pro_VariationAmount);
                        self.pro_VariationAmount_tran(data.pro_VariationAmount_tran);
                        self.pro_ClosureDate(data.pro_ClosureDate);
                        self.Bond_ClosureDate(data.Bond_ClosureDate);
                        self.pro_ClosureAmount(data.pro_ClosureAmount);
                        self.pro_Remarks(data.pro_Remarks);
                        self.pro_EstimatedCostNegotiated(data.pro_EstimatedCostNegotiated);

                        self.pro_Closure_ActualCompletionDate(data.pro_Closure_ActualCompletionDate);
                        self.pro_Closure_PanaltyTimeExtention(data.pro_Closure_PanaltyTimeExtention);
                        self.pro_Closure_DefaultMemo(data.pro_Closure_DefaultMemo);
                        self.pro_Closure_AnyOtherRecovery(data.pro_Closure_AnyOtherRecovery);
                        self.pro_Closure_JuniorManager(data.pro_Closure_JuniorManager);
                        self.pro_Closure_Manager(data.pro_Closure_Manager);
                        self.pro_Closure_SeniorManager(data.pro_Closure_SeniorManager);
                        self.pro_Closure_SecurityWithHeldAmount(data.pro_Closure_SecurityWithHeldAmount);
                    }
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
            self.pro_EstimatedCostNegotiated(null);
        }
    }

    //$(document).ready(function () {
    //    self.pro_ProjectId($("#hdnProjectId").val());
    //    var ProjectId = self.pro_ProjectId;
    //    if (ProjectId != undefined && ProjectId != 0) {
    //        self.GetProjectDetailsByProjectId(ProjectId);
    //    }
    //});

    self.GetProjectDetailsByProjectId = function (ProjectId) {
        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json;',
            url: APIUrl + 'Project/GetProjectDetailsByProjectId?projectId=' + ProjectId,

            success: function (data) {
                if (data != null) {
                    self.pro_StackholderName(data.pro_StackholderName);
                    self.pro_StartDate(data.pro_StartDate);
                    self.pro_EndDate(data.pro_EndDate);
                    self.pro_Job(data.pro_Job);
                    self.cbNumber(data.cbNumber);
                    self.pro_EstimatedCost(data.pro_EstimatedCost);
                    self.pro_TenderDate(data.pro_TenderDate);
                    self.TranPro_ContractorBondAmount(data.TranPro_ContractorBondAmount);
                    self.pro_ContractorName(data.pro_ContractorName);
                    self.pro_status(data.pro_status);
                    self.pro_VariationAmount(data.pro_VariationAmount);
                    self.pro_VariationAmount_tran(data.pro_VariationAmount_tran);
                    self.pro_ClosureDate(data.pro_ClosureDate);
                    self.Bond_ClosureDate(data.Bond_ClosureDate);
                    self.pro_ClosureAmount(data.pro_ClosureAmount);
                    self.pro_Remarks(data.pro_Remarks);
                    self.pro_EstimatedCostNegotiated(data.pro_EstimatedCostNegotiated);

                    self.pro_Closure_ActualCompletionDate(data.pro_Closure_ActualCompletionDate);
                    self.pro_Closure_PanaltyTimeExtention(data.pro_Closure_PanaltyTimeExtention);
                    self.pro_Closure_DefaultMemo(data.pro_Closure_DefaultMemo);
                    self.pro_Closure_AnyOtherRecovery(data.pro_Closure_AnyOtherRecovery);
                    self.pro_Closure_JuniorManager(data.pro_Closure_JuniorManager);
                    self.pro_Closure_Manager(data.pro_Closure_Manager);
                    self.pro_Closure_SeniorManager(data.pro_Closure_SeniorManager);
                    self.pro_Closure_SecurityWithHeldAmount(data.pro_Closure_SecurityWithHeldAmount);
                }
            },
            error: function (textStatus, errorThrown) {
                alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
            }
        });
    }
}