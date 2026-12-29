/// <reference path="../../../../scripts/knockout-3.4.2.js" />

// Project Status View Model
var ProjectStatusKOVM = function () {

    var self = this;
    self.ProjectStatusList = ko.observableArray([]); // Updated data List
    self.ProjectStatusList_Old = ko.observableArray([]);// Old/Previous data List
    self.ProjectStatusList_deleted = ko.observableArray([]); //Deleted/Removed data List
    self.mil_pro_ProjectId_selected = ko.observable(); // Selected Project Id

    self.TotalProjectStatusList = ko.observableArray([]);// Insert data to send to server data List

    self.MilestoneCompletionPercentageList = ko.observableArray([]);
    self.MilestoneInspectedStatusList = ko.observableArray([]);
    self.MilestoneInspectedBy = ko.observableArray([]);

    // Get Project Status data on change of Project Dropdown
    //projectPMSPartialKOVM.selectedValue.subscribe(function (data) {
    //    if (data != "") {
    //        self.mil_pro_ProjectId_selected(data);
    //        self.ProjectStatusList([]); // Empty Prevoius data/List
    //        self.ProjectStatusList_Old([]); // Empty Prevoius data/List
    //        self.load_data(data);
    //    } else {
    //        self.mil_pro_ProjectId_selected(data);
    //        self.ProjectStatusList([]); // Empty Prevoius data/List
    //        self.ProjectStatusList_Old([]); // Empty Prevoius data/List
    //        drawChartPieChart([], milestonePercentage_Id);
    //        drawDifferenceChart([], [], milestoneTimeProgress_Id);
    //        drawMultSeries([], milestoneProgress_Id, 'Values', 'Milestone', 'Milestone Progress', 0);
    //        $("#projectStatus_Charts").hide();
    //    }

    //}, this);

    self.load_data = function (data) {
        if (data > 0) {
            // $("#loader").show();//start loader
            $.ajax({
                type: "GET",
                dataType: "json",
                contentType: 'application/json; charset=UTF-8',
                url: api + 'ProjectMilestone/FetchAllMilestonesById?projectId=' + data,
                success: function (result) {
                    var chart_MilestoneProgress = [];
                    var chart_MilestoneTimeDurationProgress = [];
                    var chart_MilestonePercentage = [];
                    var chart_MilestoneTimeDurationProgress_Old = [];
                    var chart_MilestoneTimeDurationProgress_New = [];
                    $("#projectStatus_Charts").show();
                    //  chart_MilestoneProgress.push(['', 'Milestone', 'Progress']);
                    // chart_MilestoneTimeDurationProgress.push(['', 'Milestone', 'Progress']);
                    if (result != null && result.length > 0) {

                        for (var i = 0; i < result.length; i++) {

                            var totalWorkPercentage = parseInt(result[i].mil_TotalWorkPercentage);
                            var totalcompletionpercentage = (result[i].mil_CompletionPercentage_Name) != '' ? parseInt(result[i].mil_CompletionPercentage_Name) : 0;

                            var calculation = (totalWorkPercentage * totalcompletionpercentage) / 100;
                            var completionPercentage = totalcompletionpercentage > 0 ? calculation : 0;

                            chart_MilestoneProgress.push([result[i].mil_Name, totalWorkPercentage, result[i].mil_Name + ' \n Milestone: ' + totalWorkPercentage + '% of total', completionPercentage, 'Progress: ' + totalcompletionpercentage + '% Project Milestone Completed']);

                            var startDate = result[i].mil_StartDate != null ? new Date(result[i].mil_StartDate) : new Date();
                            var endDate = result[i].mil_EndDate != null ? new Date(result[i].mil_EndDate) : new Date();
                            var inspectedDate = result[i].mil_InspectedDate != null ? new Date(result[i].mil_InspectedDate) : new Date();
                            var currentDate = result[i].mil_InspectedStatus == inpectedStatus_Completed ? inspectedDate : new Date();

                            var startnEndDiff = new Date(endDate - startDate);
                            var totalDays = startnEndDiff / 1000 / 60 / 60 / 24;

                            var actualDiff = new Date(currentDate - startDate);
                            var actualTotalDays = actualDiff / 1000 / 60 / 60 / 24;

                            var currentDaysDuration = parseInt(actualTotalDays.toFixed());

                            chart_MilestoneTimeDurationProgress.push([result[i].mil_Name, parseInt(totalDays.toFixed()), result[i].mil_Name + ' \n Milestone: ' + parseInt(totalDays.toFixed()) + ' days', currentDaysDuration, 'Progress: ' + currentDaysDuration + ' days']);
                            chart_MilestonePercentage.push([result[i].mil_Name, totalWorkPercentage]);

                            chart_MilestoneTimeDurationProgress_New.push([result[i].mil_Name, parseInt(totalDays.toFixed())]);
                            chart_MilestoneTimeDurationProgress_Old.push([result[i].mil_Name, currentDaysDuration]);
                        }

                        drawDifferenceChart(chart_MilestoneTimeDurationProgress_Old, chart_MilestoneTimeDurationProgress_New, milestoneTimeProgress_Id)

                        drawChartPieChart(chart_MilestonePercentage, milestonePercentage_Id);
                        drawMultSeries(chart_MilestoneProgress, milestoneProgress_Id, 'Values', 'Milestone', 'Milestone Progress', 0);
                        // drawMultSeries(chart_MilestoneTimeDurationProgress, milestoneTimeProgress_Id, 'Days', 'Milestone', 'Time Duration', 1);


                        ko.mapping.fromJS(result, {}, self.ProjectStatusList);//mapped data to list
                        ko.mapping.fromJS(result, {}, self.ProjectStatusList_Old);// mapped data to list                          

                    } else {
                        drawChartPieChart(chart_MilestonePercentage, milestonePercentage_Id);
                        drawDifferenceChart(chart_MilestoneTimeDurationProgress_Old, chart_MilestoneTimeDurationProgress_New, milestoneTimeProgress_Id)
                        drawMultSeries(chart_MilestoneProgress, milestoneProgress_Id, 'Values', 'Milestone', 'Milestone Progress', 0);
                        //drawMultSeries(chart_MilestoneTimeDurationProgress, milestoneTimeProgress_Id, 'Months', 'Milestone', 'Time Duration', 1);
                        $("#projectStatus_Charts").hide();
                        alertify.error("please add project milestone for this project");
                    }
                    $("#loader").hide();
                }
            });
        }
    }

    //Get Project Milestone Inspected Status
    self.load_MilestoneInspectedStatus = function () {

        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: api + 'General/GetConfigValuesListByTypeName?masterDataType=' + mil_IStatus_MasterType,
            success: function (milestoneInspectedStatus) {
                if (milestoneInspectedStatus != null && milestoneInspectedStatus.length > 0) {
                    self.MilestoneInspectedStatusList(milestoneInspectedStatus);
                } else {
                    alertify.error("please add milestone inspected status");
                }
            }
        });
    }

    //Get Project Milestone Completion Percentage
    self.load_MilestoneCompletionPercentage = function () {

        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: api + 'General/GetConfigValuesListByTypeName?masterDataType=' + mil_Completion_Percentage_MasterType,
            success: function (milestoneCompletionPercentage) {
                if (milestoneCompletionPercentage != null && milestoneCompletionPercentage.length > 0) {
                    self.MilestoneCompletionPercentageList(milestoneCompletionPercentage);
                } else {
                    alertify.error("please add milestone completion percentage.");
                }
            }
        });
    }

    //Get Project Inspected By
    self.load_ProjectInspectedBy = function () {

        $.ajax({
            type: "GET",
            dataType: "json",
            contentType: 'application/json; charset=UTF-8',
            url: api + 'General/GetConfigValuesListByTypeName?masterDataType=' + assignedTo_MasterType,
            success: function (projectInspectedBy) {
                if (projectInspectedBy != null && projectInspectedBy.length > 0) {
                    self.MilestoneInspectedBy(projectInspectedBy);
                } else {
                    alertify.error("please add inspected by.");
                }
            }
        });
    }

    ko.observableArray.fn.pushAll = function (valuesToPush) {
        var underlyingArray = this();
        this.valueWillMutate();
        ko.utils.arrayPushAll(underlyingArray, valuesToPush);
        this.valueHasMutated();
        return this;
    };

    self.load_MilestoneInspectedStatus();
    self.load_MilestoneCompletionPercentage();
    self.load_ProjectInspectedBy();

    //On Edit click
    self.savetask = function (data) {

        if (self.ProjectStatusList().length > 0) {
            if (data != null) {
                var flag = false;
                flag = !data.mil_IsDone();

                data.mil_IsDone(flag);// to handle visibility of input and label           

                if (data.mil_Id() > 0) {
                    data.data_Type('updated');
                }
            }
        } /*else { alertify.error("No data found"); }*/
    }

    //On cancel/Delete
    self.removeTask = function (data) {
        if (self.ProjectStatusList().length > 0) {

            if (data.mil_Id() > 0) {
                if (data.data_Type() == 'updated') {
                    data.data_Type(null);
                    Arrayfilter(data);

                } else if (data.mil_IsDone() == true) {

                    data.data_Type('deleted');
                    self.ProjectStatusList_deleted.push(data);
                }
            } else {
                self.ProjectStatusList.remove(data);
            }
            MoveToPreviousPage('projectStatusGrid');
        } /*else { alertify.error("No data found"); }*/
    }

    //On Cancel [bottom]
    self.btnCancel = function () {
        window.location.href = "/";
    }

    //On Delete
    self.deletetTask = function (data) {
        if (self.ProjectStatusList().length > 0) {

            if (data.mil_Id() > 0) {
                data.data_Type('deleted');
                self.ProjectStatusList.remove(data);
                self.ProjectStatusList_deleted.push(data);
                MoveToPreviousPage('projectStatusGrid');
            }
        } else { alertify.error("No data found"); }
    }

    // final Submit [bottom]
    self.btnSubmit = function () {

        var projectId = self.mil_pro_ProjectId_selected();
        if (projectId > 0) {
            var valid = $("#projectStatusFormID").validationEngine("validate", { validateNonVisibleFields: true });

            if (valid == true) {

                self.TotalProjectStatusList([]);
                $("#loader").show();

                //  Re-check validation for un saved rows
                var reCheck = checkValidation();
                if (reCheck) {
                    $('#ErrorMsg').validationEngine('showPrompt', 'Please fill all fields.', "updatePromptsPosition");
                    $("#loader").hide();
                    return;
                }

                self.TotalProjectStatusList.pushAll(self.ProjectStatusList());

                self.TotalProjectStatusList.remove(
                    function (item) {                       
                            return item.data_Type() == null;                        
                    }
                )

                self.TotalProjectStatusList.pushAll(self.ProjectStatusList_deleted());


                $.each(self.TotalProjectStatusList(), function (index, item) {
                    item.mil_InspectedDate = CorrectDate(item.mil_InspectedDate());
                })
                var data = ko.toJSON(self.TotalProjectStatusList());
                if (self.TotalProjectStatusList().length > 0) {

                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        contentType: 'application/json; charset=UTF-8',
                        url: api + 'ProjectMilestone/UpdateProjectStatus',
                        data: data,
                        success: function (result) {
                            if (result == true) {
                                alertify.success("data saved successfully.");
                                self.load_data(self.mil_pro_ProjectId_selected());
                                projectPMSPartialKOVM.selectedValue(self.mil_pro_ProjectId_selected());
                            } else {
                                self.load_data(self.mil_pro_ProjectId_selected());
                                alertify.error("data not saved.");
                            }
                            $("#loader").hide();
                        }
                    });

                } else {
                    $("#loader").hide();
                    alertify.error("No changes in data");
                }

            } else {
                $("#loader").hide();
                $("#projectStatusFormID").validationEngine();
            }

        } else {
            alertify.error("Create a project to proceed.");
        }
    }
}

// function to replace data/item/object in Array
function Arrayfilter(projectStatus) {

    if (projectStatusKOVM.ProjectStatusList_Old().length > 0) {

        ko.utils.arrayForEach(projectStatusKOVM.ProjectStatusList_Old(), function (projectStatus_Old) {

            if (projectStatus_Old.mil_Id() == projectStatus.mil_Id()) {

                var unmapped = ko.mapping.toJS(projectStatus_Old);// unmapped object form old array 
                var objprojectStatusOld = ko.mapping.fromJS(unmapped); // mapped or convert object to observable object
                projectStatusKOVM.ProjectStatusList.replace(projectStatus, objprojectStatusOld); // replace that observable object in that array/list

            }
        });
    }
}

function checkValidation() {
    for (var i = 0; i < projectStatusKOVM.ProjectStatusList().length; i++) {
        var milestone = projectStatusKOVM.ProjectStatusList()[i];
        if (milestone.mil_IsDone() == true) {
            if (milestone.mil_InspectedBy() == undefined || milestone.mil_InspectedStatus() == undefined || milestone.mil_CompletionPercentage() == undefined) {
                var gridR = $("#projectStatusGrid").data("kendoGrid");
                KendoGrid_Pagination(gridR, i);
                return true;
            }
        }
    }
    return false;
}

function KendoGrid_Pagination(gridR, i) {
    var dataSource = gridR.dataSource;
    var items = dataSource.data().length;
    var pageSize = dataSource.pageSize();
    var pageNum = parseInt((i + 1) / pageSize) + 1;
    dataSource.page(pageNum);
}