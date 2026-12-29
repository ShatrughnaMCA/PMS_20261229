// check date range between two dates
var checkDateRange = function (field, rules, i, options) {
    var _SecondDate = rules[i + 2];
    var name = (field.context.id).split('_');
    if (name != '' && name.length > 0) {
        var datename = name[1]; // Get ID
        if (datename != '') {
            var endDate = ConvertToDate(jQuery("#" + _SecondDate + "_" + datename).val());
            var startDate = ConvertToDate(field.val());


            startDate = moment(startDate, "YYYY-MM-DD").utcOffset(0, true).format();
            endDate = moment(endDate, "YYYY-MM-DD").utcOffset(0, true).format();


            // YYYY-MM-DD
            if (Date.parse(startDate) > Date.parse(endDate)) {
                //return "Value is smaller than start date, and should be greater than or equal to it."
                return "Start Date should be less then end date."
            }
        }
    }
};

var checkTaskDateRangeOnly_End = function (field, rules, i, options) {
    var _SecondDate = rules[i + 2];
    var name = (field.context.id).split('_');
    if (name != '' && name.length > 0) {
        var datename = name[1]; // Get ID
        if (datename != '') {

            var startDate = ConvertToDate(jQuery("#" + _SecondDate + "_" + datename).val());
            var endDate = ConvertToDate(field.val());


            startDate = moment(startDate, "YYYY-MM-DD").utcOffset(0, true).format();
            endDate = moment(endDate, "YYYY-MM-DD").utcOffset(0, true).format();
            // YYYY-MM-DD
            if (Date.parse(startDate) > Date.parse(endDate)) {
                return "End date should be greater than or equal to start date."
            }
        }
    }
};


var checkTaskDateRange_Start = function (field, rules, i, options) {
    var _SecondDate = rules[i + 2];
    var name = (field.context.id).split('_');
    if (name != '' && name.length > 0) {
        var taskId = name[1]; // Get ID
        var milId = name[2]; // Get ID
        if (taskId != '') {
            var endDate = ConvertToDate(jQuery("#" + _SecondDate + "_" + taskId + "_" + milId).val());
            var startDate = ConvertToDate(field.val());

            startDate = moment(startDate, "YYYY-MM-DD").utcOffset(0, true).format();
            endDate = moment(endDate, "YYYY-MM-DD").utcOffset(0, true).format();

            if (Date.parse(startDate) > Date.parse(endDate)) {
                return "Start date should be smaller than or equal to end date.."
            }
        }
    }
};

var checkTaskDateRange_End = function (field, rules, i, options) {
    var _SecondDate = rules[i + 2];
    var name = (field.context.id).split('_');
    if (name != '' && name.length > 0) {
        var taskId = name[1]; // Get ID
        var milId = name[2]; // Get ID
        if (taskId != '') {
            var startDate = ConvertToDate(jQuery("#" + _SecondDate + "_" + taskId + "_" + milId).val());
            var endDate = ConvertToDate(field.val());
            // YYYY-MM-DD
            if (Date.parse(startDate) > Date.parse(endDate)) {
                return "End date should be greater than or equal to start date."
            }
        }
    }
};


var checkDateRangeWithMile_start = function (field, rules, i, options) {
    var _SecondDate = rules[i + 2];
    var name = (field.context.id).split('_');
    if (name != '' && name.length > 0) {
        var taskId = name[1]; // Get ID
        var milId = name[2]; // Get ID
        if (taskId != '') {
            var endDate = ConvertToDate(jQuery("#" + _SecondDate + "_" + taskId + "_" + milId).val());
            var startDate = ConvertToDate(field.val());
            var milestoneEndDate = ConvertToDate(jQuery("#EndDate_" + milId).val());
            var milestoneStartDate = ConvertToDate(jQuery("#StartDate_" + milId).val());

            startDate = moment(startDate, "YYYY-MM-DD").utcOffset(0, true).format();
            endDate = moment(endDate, "YYYY-MM-DD").utcOffset(0, true).format();

            milestoneEndDate = moment(milestoneEndDate, "YYYY-MM-DD").utcOffset(0, true).format();
            milestoneStartDate = moment(milestoneStartDate, "YYYY-MM-DD").utcOffset(0, true).format();


            if (Date.parse(startDate) > Date.parse(milestoneEndDate)) {
                return "Task start date should be smaller than or equal to milestone end date."
            }

            // YYYY-MM-DD
            if (Date.parse(startDate) < Date.parse(milestoneStartDate)) {
                return "Task start date should be greater than or equal to milestone start date."
            }
        }
    }
};


var checkDateRangeWithMile_end = function (field, rules, i, options) {
    var _SecondDate = rules[i + 2];
    var name = (field.context.id).split('_');
    if (name != '' && name.length > 0) {
        var taskId = name[1]; // Get ID
        var milId = name[2]; // Get ID
        if (taskId != '') {
            var milestoneEndDate = ConvertToDate(jQuery("#EndDate_" + milId).val());
            var milestoneStartDate = ConvertToDate(jQuery("#StartDate_" + milId).val());
            var startDate = ConvertToDate(jQuery("#" + _SecondDate + "_" + taskId + "_" + milId).val());
            var endDate = ConvertToDate(field.val());


            startDate = moment(startDate, "YYYY-MM-DD").utcOffset(0, true).format();
            endDate = moment(endDate, "YYYY-MM-DD").utcOffset(0, true).format();

            milestoneEndDate = moment(milestoneEndDate, "YYYY-MM-DD").utcOffset(0, true).format();
            milestoneStartDate = moment(milestoneStartDate, "YYYY-MM-DD").utcOffset(0, true).format();


            if (Date.parse(endDate) > Date.parse(milestoneEndDate)) {
                return "Task end date should be smaller than or equal to milestone end date."
            }

            // YYYY-MM-DD
            if (Date.parse(endDate) < Date.parse(milestoneStartDate)) {
                return "Task end date should be greater than or equal to milestone start date."
            }
        }
    }
};


var checkDateRange_date = function (field, rules, i, options) {
    var _SecondDate = rules[i + 2];
    var name = (field.context.id).split('_');
    if (name != '' && name.length > 0) {
        var datename = name[1]; // Get ID
        if (datename != '') {
            var endDate = ConvertToDate(jQuery("#" + _SecondDate + "_" + datename).val());
            var startDate = ConvertToDate(field.val());
            // YYYY-MM-DD
            if (Date.parse(endDate) > Date.parse(startDate)) {
                return "Value is smaller than start date, and should be greater than or equal to it."
            }
        }
    }
};

//Format date
function ConvertToDate(OldDate) {
    // DD- MM --YYYY
    var pattern = new RegExp(/^(0?[1-9]|[12][0-9]|3[01])[\/\-\.](0?[1-9]|1[012])[\/\-\.](\d{4})$/);
    var match = pattern.exec(OldDate);
    if (match == null)
        return false;

    var year = match[3];
    var month = match[2] * 1;
    var day = match[1] * 1;
    var date = new Date(year, month - 1, day); // because months starts from 0.
    return date;
}


function SetMenuAsSelected(menuName) {
    if (menuName != '' && menuName != 'NULL' && menuName != undefined) {

        //$($("ul#navlist li[parentlititle] a").each(function () {
        //    if ($(this).hasClass("selected")) 
        //    {
        //        $(this).removeClass("selected");
        //    }
        //}));
        $("ul#navlist li[parentlititle] a").removeClass("selected");
        $("ul#navlist li[parentlititle='" + menuName + "'] a").addClass("selected");//.css("background-color","#7ec34c")
    }
}
