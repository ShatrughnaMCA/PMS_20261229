
var DashboardChartsKOVM = function () {
    var self = this;
    self.FinancialYearList = ko.observableArray([]);
    self.BudgetDepartmentList = ko.observableArray([
        { Text: 'Type', Value: 1 },
        { Text: 'Category', Value: 2 },
        { Text: 'Division', Value: 3 },
        { Text: 'Work Circle', Value: 4 }
    ])
    self.FinancialYear = ko.observable();
//    self.UserId = ko.observable();
    self.BudgetDepartment = ko.observable();

    self.InitializeBasicData = function () {

    }

    self.loadProjectFinancialYear = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: APIUrl + 'General/GetProjectYears',
            success: function (response) {
                ko.mapping.fromJS(response, {}, self.FinancialYearList);
                dashboardChartsKOVM.FinancialYear(2019);
            }
        });
    }
    self.loadProjectFinancialYear();

    self.FinancialYearText = function () {
        var sFinancialYear = '';
        $.each(self.FinancialYearList(), function (index, item) {
            if (item.Value() == self.FinancialYear()) {
                sFinancialYear = item.Text();
                return false;
            }
        });
        return sFinancialYear;
    }

    self.BudgetDepartment.subscribe(function (data) {
        $("#loader").show();
        if (data != "") {
            if (data == "1") {
                $("#type").show();
                $("#category").hide();
                $("#workCircle").hide();
                $("#division").hide();
                $("#loader").hide();
            }
            else if (data == "2") {
                $("#type").hide();
                $("#category").show();
                $("#workCircle").hide();
                $("#division").hide();
                $("#loader").hide();
            }
            else if (data == "3") {
                $("#type").hide();
                $("#category").hide();
                $("#workCircle").hide();
                $("#division").show();
                $("#loader").hide();
            }
            else if (data == "4") {
                $("#type").hide();
                $("#category").hide();
                $("#workCircle").show();
                $("#division").hide();
                $("#loader").hide();
            }
            else {
                $("#type").show();
                $("#category").hide();
                $("#workCircle").hide();
                $("#division").hide();
                $("#loader").hide();
            }
        } else {
            $("#loader").hide();
        }


    }, this);
    
    self.FinancialYear.subscribe(function (data) {
        if (data != "") {
            self.loadCharts(data);
        } else {

        }
        $("#loader").hide();
    }, this);

    self.loadCharts = function (data) {
        if (data > 0) {
            $("#loader").show();//start loader
            $.ajax({
                type: "GET",
                dataType: "json",
                contentType: 'application/json; charset=UTF-8',
                url: APIUrl + 'General/GetDashboardCharts?financialYear=' + data,
                success: function (result) {
                    if (result.length > 0) {
                        var chart_projectType = [];
                        var chart_projectCategory = [];
                        var chart_workcircle = [];
                        var chart_projectTypeActive = [];
                        var chart_projectTypeCompleted = [];
                        if (result != null && result.length > 0) {
                            for (var i = 0; i < result.length; i++) {

                                if (result[i].FilterType == s_projectType) {
                                    chart_projectType.push([result[i].Name, result[i].CountFirst, result[i].Name + " " + result[i].CountFirst]);
                                }

                                if (result[i].FilterType == s_projectCategory) {
                                    chart_projectCategory.push([result[i].Name, result[i].CountFirst, result[i].Name + " " + result[i].CountFirst]);
                                }

                                if (result[i].FilterType == s_workcircle) {
                                    chart_workcircle.push([result[i].Name, result[i].CountFirst, result[i].Name + " " + result[i].CountFirst]);
                                }                               

                                if (result[i].FilterType == s_projectTypeActive) {
                                    chart_projectTypeActive.push([result[i].CountSecond, result[i].Name + " " + result[i].CountSecond]);
                                }
                                //if (result[i].FilterType == s_projectTypeActive) {
                                //    chart_projectTypeActive.push([result[i].Name, result[i].CountFirst, result[i].Name + " \n No. of Projects " + result[i].CountFirst, result[i].CountSecond, result[i].Name + " \n Active " + result[i].CountSecond]);
                                //}
                                if (result[i].FilterType == s_projectTypeCompleted) {
                                    chart_projectTypeCompleted.push([result[i].Name, result[i].CountFirst, result[i].Name + " \n No. of Projects " + result[i].CountFirst, result[i].CountSecond, result[i].Name + " \n Completed " + result[i].CountSecond]);
                                }
                            }

                            drawChartPieChart(chart_projectType, 'piechart_ProjectType', 'Project Type', 'No. of Projects');
                            drawChartPieChart(chart_projectCategory, 'piechart_ProjectCategory', 'Project Category', 'No. of Projects');
                            drawChartPieChart(chart_workcircle, 'piechart_WorkCircle', 'Work Circle', 'No. of Projects');

                            drawChartPieChart(chart_projectTypeActive, 'barchart_Active', 'Property Type', 'No. of Projects', 'Active');

                            //drawChartBarChart(chart_projectTypeActive, 'barchart_Active', 'Property Type', 'No. of Projects', 'Active');
                            drawChartBarChart(chart_projectTypeCompleted, 'barchart_Completed', 'Property Type', 'No. of Projects', 'Completed');

                            $("#loader").hide();
                            $("#NoDashboardData").hide();
                            $("#DashboardData").show();
                        }
                    } else {
                        $("#NoDashboardData").show();
                        $("#DashboardData").hide();
                        $("#loader").hide();
                    }
                }
            });
        }
    }
}