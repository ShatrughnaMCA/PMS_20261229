
// Google Multi Series Chart
function drawMultSeries(chartData, Id, htitle, vtitle, chartTitle, type) {
    //var data = google.visualization.arrayToDataTable(chartData);
    var data = new google.visualization.DataTable();
    data.addColumn('string', '');
    data.addColumn('number', 'Milestone');
    data.addColumn({ type: 'string', role: 'tooltip' });
    data.addColumn('number', 'Progress');
    data.addColumn({ type: 'string', role: 'tooltip' });

    data.addRows(chartData);

    var color = ['#3366cc', '#39b54a'];
    if (type == 1) {
        color = ['#39b54a', '#ff0000'];
    }

    var options = {
        //  title: chartTitle,
        chartArea: {
            width: '55%',
            height: "72%",
            left: 5,
            top: 20
        },
        legend: {
            left: 0,
            textStyle: {
                fontSize:10
            }
        },

        hAxis: {
           // title: htitle,
            minValue: 0
        },
        vAxis: {
           // title: vtitle
        },

        colors: color
      //  ,is3D: true
    };

    var chart = new google.visualization.BarChart(document.getElementById(Id));
    chart.draw(data, options);
}

function drawChartPieChart(chartData, Id) {
    var data = new google.visualization.DataTable();

    data.addColumn('string', 'Milestone Name');
    data.addColumn('number', 'Work Percentage');

    data.addRows(chartData);

    var options = {
        legend: {
            position:'right',
            alignment:'center',
           // spacing: 100
            
        },
        pieSliceText: ['none'],
     //   title: 'Milestone Percentage',
        chartArea: {
            width: "95%",
            height: "75%",
            left:'8',
            top: 10
        },
        //, height: 300
         width: 320,
        // legend: 'none',
        //pieSliceText: 'label',
        pieHole: 0.4,
        is3D: true
    };

    var chart = new google.visualization.PieChart(document.getElementById(Id));
    chart.draw(data, options);
}

function drawDifferenceChart(oldChartData, newChartData, Id) {

    var oldData = new google.visualization.DataTable();

    oldData.addColumn('string', 'Milestone Name');
    oldData.addColumn('number', 'Work Percentage');

    oldData.addRows(oldChartData);


    var newData = new google.visualization.DataTable();

    newData.addColumn('string', 'Milestone Name');
    newData.addColumn('number', 'Work Percentage');

    newData.addRows(newChartData);


    //var oldData = google.visualization.arrayToDataTable(oldData);

    //var newData = google.visualization.arrayToDataTable(newData);

    //var colChartBefore = new google.visualization.ColumnChart(document.getElementById('colchart_before'));
    //var colChartAfter = new google.visualization.ColumnChart(document.getElementById('colchart_after'));

    //var barChartDiff = new google.visualization.BarChart(document.getElementById(Id));

    var options = {
        legend: {
         //   position: 'bottom',
         //  alignment: 'start',
            textStyle: {
                fontSize: 10
            }
        },

        chartArea: {
            width: "46%", 
            height:"72%",
            left:5,
            top:20
        },
        // height: 300
        // width: 430,
        //hAxis: {
        //    title: 'asd',
        //    minValue: 0
        //},
        //vAxis: {
        //    title: 'asd'
        //},

        //colors: ['#39b54a', '#ff0000'],
        //is3D: true,
        diff: {
          //  oldData: { opacity: 1, color: '#dc3912' },
         //   newData: { opacity: 1 }
        }
    };

    //colChartBefore.draw(oldData, options);
    //colChartAfter.draw(newData, options);

    var colChartDiff = new google.visualization.BarChart(document.getElementById(Id));
    var diffData = colChartDiff.computeDiff(oldData, newData);
    colChartDiff.draw(diffData, options);

    //chart.draw(oldData, options);
}