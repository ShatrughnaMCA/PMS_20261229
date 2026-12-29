
var PaymentReportVM = function () {

    var self = this;

    self.StartDate = ko.observable();
    self.EndDate = ko.observable();
  
    //self.PaymentReportData = ko.observableArray();
    self.PaymentReportData = ko.observableArray([]);

    self.GetDefaultData = function () {
        GetPaymentReportData();
    }

    self.GetPaymentReport = function () {
        $("#loader").show();
        if ($("#formReportPayment").validationEngine('validate', { validateNonVisibleFields: false })) {
            GetPaymentReportData();
        }
        else {
            $("#formReportPayment").validationEngine({});
            $("#loader").hide();
        }
    }
}

function GetPaymentReportData() {
    var currentDate = new Date();
    var EndDate = paymentReportVM.EndDate() != null ? CorrectDate(paymentReportVM.EndDate()) : CorrectDate(currentDate);
    var StartDate = paymentReportVM.StartDate() != null ? CorrectDate(paymentReportVM.StartDate()) : CorrectDate(currentDate.setMonth(currentDate.getMonth() - 1));

    paymentReportVM.EndDate(EndDate);
    paymentReportVM.StartDate(StartDate);

    var PaymentReportModel = JSON.stringify({
        'StartDate': StartDate,
        'EndDate': EndDate
    });

    $.ajax({
        url: APIUrl + 'ProjectPayment/GetPaymentReportData',
        type: "POST",
        data: PaymentReportModel,
        dataType: "Json",
        contentType: 'application/json',
        success: function (response) {
            if (response != null) {
                ko.mapping.fromJS(response, {}, paymentReportVM.PaymentReportData);
            }
            $("#loader").hide();
        },
        error: function (textStatus, errorThrown) {
            $("#loader").hide();
            alertify.error("Something went wrong. Please contact ADMIN.").dismissOthers();
        }
    });
}