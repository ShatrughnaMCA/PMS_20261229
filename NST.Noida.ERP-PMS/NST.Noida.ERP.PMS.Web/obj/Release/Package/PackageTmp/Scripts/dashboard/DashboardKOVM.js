
var DashboardChartsVVM = function () {
    var self = this;
    self.FinancialYearDropDownList = ko.observableArray([]);
    self.FinancialYear = ko.observable();
    self.BudgetDepartment = ko.observable();


    self.InitializeBasicData = function () {
        self.BindFinancialYearDropDownList();
        self.FinancialYear("2022-23");
        self.BindChartsData("2022-23");
    };

    self.BindFinancialYearDropDownList = function () {
        jQuery("#FinancialYearDropDownList").kendoDropDownList({
            "dataBound": self.FinancialYearDropDownListDataBoundEvent,
            "change": self.FinancialYearDropDownListChangeEvent,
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
    };

    self.FinancialYearDropDownListDataBoundEvent = function (e) {
        var _FY = e.sender.dataSource.data().find(x=>x.IsActive==true);
        self.FinancialYear(_FY.Text);
        jQuery("#FinancialYearDropDownList").data("kendoDropDownList").text(_FY.Text);
        jQuery("#FinancialYearDropDownList").data("kendoDropDownList").value(_FY.Text);
        self.BindChartsData(_FY.Text);
    };

    self.FinancialYearDropDownListChangeEvent = function (e) {
        if (e.sender._old !== undefined && e.sender._old !== "") {
            var _FY = e.sender.dataSource.data().find(x => x.Text === e.sender._old);
            self.FinancialYear(_FY.Text);
            self.BindChartsData(_FY.Text);
        }
        else {
            var _FY2 = e.sender.dataSource.data().find(x => x.IsActive == true);
            self.FinancialYear(_FY2.Text);
            self.BindChartsData(_FY.Text);
        }
    };

    self.BindFinancialYearDropDownList2 = function () {
        $.ajax({
            type: "GET",
            dataType: "Json",
            contentType: 'application/json;',
            url: '/Authority/Project/GetFinancialYearDropDownAsDataSource',
            success: function (response) {
                ko.mapping.fromJS(response.Data, {}, self.FinancialYearDropDownList);
                self.FinancialYear("2022-23");
            }
        });
    };

    self.FinancialYearText = function () {
        var sFinancialYear = '';
        $.each(self.FinancialYearList(), function (index, item) {
            if (item.Value() == self.FinancialYear()) {
                sFinancialYear = item.Text();
                return false;
            }
        });
        return sFinancialYear;
    };

    self.FinancialYear.subscribe(function (data) {
        if (data != "") {
            self.BindChartsData(data);
        } else {
            //to do
        }
        $("#loader").hide();
    }, this);

    self.BindChartsData = function (data) {
        if (data != '' && data != undefined) {
            $("#loader").show();//start loader
            $.ajax({
                type: "GET",
                dataType: "json",
                contentType: 'application/json; charset=UTF-8',
                url: '/Authority/Report/GetDashboardChartsResult?fy=' + data,
                //url: APIUrl + 'General/GetDashboardCharts?financialYear=' + data,
                success: function (result) {
                    if (result.length > 0) {
                        var chart_projectType = [];
                        var chart_projectCategory = [];
                        var chart_workcircle = [];
                        var chart_projectTypeActive = [];
                        if (result != null && result.length > 0) {
                            for (var i = 0; i < result.length; i++) {

                                if (result[i].FilterType == "ProjectType") {
                                    chart_projectType.push([result[i].Name, result[i].CountFirst, result[i].Name + " " + result[i].CountFirst]);
                                }

                                if (result[i].FilterType == "ProjectCategory") {
                                    chart_projectCategory.push([result[i].Name, result[i].CountFirst, result[i].Name + " " + result[i].CountFirst]);
                                }

                                if (result[i].FilterType == "Division") {
                                    chart_workcircle.push([result[i].Name, result[i].CountFirst, result[i].Name + " " + result[i].CountFirst]);
                                }

                                if (result[i].FilterType == "ProjectTypeActive") {
                                    chart_projectTypeActive.push([result[i].Name, result[i].CountFirst, result[i].Name + " " + result[i].CountFirst]);
                                }
                            }

                            drawChartPieChart(chart_projectType, 'piechart_ByProjectType', 'Project Type', 'No. of Projects');
                            drawChartPieChart(chart_projectCategory, 'piechart_ByDepartment', 'Project Category', 'No. of Projects');
                            drawChartPieChart(chart_workcircle, 'piechart_ByDivision', 'Work Circle', 'No. of Projects');

                            drawChartPieChart(chart_projectTypeActive, 'piechart_AllProjects', 'Property Type', 'No. of Projects');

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
    };

};