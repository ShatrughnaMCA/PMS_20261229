function MoveToPreviousPage(gridId) {
	var grid = $("#" + gridId).data("kendoGrid");
	grid.one("dataBound", function (e) {
		var dataSource = e.sender.dataSource;
		if (this.dataSource.view().length == 0) {
			var currentPage = this.dataSource.page();
			if (currentPage > 1) {
				this.dataSource.page(currentPage - 1);
			}
		}
	});
}

function MoveToLastPage(gridId) {
	var grid = $("#" + gridId).data("kendoGrid");
	grid.one("dataBound", function (e) {
		var dataSource = e.sender.dataSource;
		var items = dataSource.data().length;
		var pageSize = dataSource.pageSize();
		var pageNum = parseInt(items / pageSize) + 1;
		dataSource.page(pageNum);
	});
}

function MoveToFirstPage(gridId) {
	var grid = $("#" + gridId).data("kendoGrid");
	grid.one("dataBound", function (e) {
		var dataSource = e.sender.dataSource;
		dataSource.page(1);
	});
}


function CorrectDate(date) {

    if (date != null || date != '') {

        var curDate = new Date(date);
        return new Date(curDate.getTime() - (curDate.getTimezoneOffset() * 60000)).toJSON();
    }


}

// This function is used to remove the validation if data is correct for DATE field.
function checkDateValue(item) {
    $(".dateFocus").focus();
}