//Put page variables
var tableData = null;
var mrow = "";

//Put datatable variables for initialization
var table = "#tbl";
var tblReport = "#tblReport";
var pageNum = "1";
var editURL = "";
var arrData = [];
var i = 0;

var innerWidth = "600";
var innerHeight = "600";
var colArray = [''];
var rowArray = [''];
var sortArray = [''];
var colArrayReport = null;
var rowArrayReport = null;
var sortArrayReport = null;
var t = "";
var modelName='QHSE.Web.Models.Entities.';
//List possible row td variabales/values


var jQuery = jQuery.noConflict();



jQuery(function () {




    jQuery("#ddlTable").bind('change', function () {
        if (jQuery(this).val() != null && jQuery(this).val() != '') {
            var tblStr = jQuery(this).val();
           //  t = tblStr.split("|");
           

            //jQuery('#divFilter').show();
            //jQuery('#divOrder').show();
            //jQuery('#divReportType').show();
           

            ReportColumnsDDL("ddlFilter", tblStr);
            ReportColumnsDDL("ddlOrderBy", tblStr);
           // showColumnsDDL("ddlOrderBy", tblStr);

       

        }

      

    });

    jQuery("#btnReport").click(function () {

        var startTime = jQuery('#txtStartDate').val();
        var endTime = jQuery('#txtEndDate').val();
        var dateStr = "";
        if (startTime == "") { } else { dateStr = startTime + " and  " + endTime }
        
        jQuery("#hReport").text(jQuery("#ddlTable :selected").text() + " Report");
        jQuery("#dReport").text(dateStr);

        createReport(t[1], modelName + t[0], '');  //

    });
   
})







jQuery(document).ready(function () {


    jQuery('.datepicker').datepicker({
        format: "mm/dd/yyyy"
    });

    jQuery('#searchBox').hide();
    jQuery('#divFilter').hide();
    jQuery('#divOrder').hide();
    jQuery('#divReportType').hide();
    jQuery('#divReportResult').hide();
    jQuery('#txtSQL').hide();
    jQuery('#lnkShowDIV').click(function () {
        jQuery('#searchBox').fadeToggle();
        jQuery('#addProjectCollapse3').fadeToggle();

      

    });
    jQuery('#lnkShowReport').click(function () {
        jQuery('#divReport').fadeToggle();
        jQuery('#divReportResult').fadeToggle();

      

    });
    jQuery("#RdlSummary_1").click(function () {
        showColumns(modelName + jQuery("#ddlTable").val(), jQuery("#ddlTable").val());


    });
   


    var varpdfFontSize = '7';
    jQuery('#exportExcelReport').bind('click', function (e) {
       
        tableToExcel('tblReport', jQuery("#ddlTable :selected").text() +' Report');
      

    });
    jQuery('#printtblReport').bind('click', function (e) {
        printReportData('tblReport');

        //  jQuery('#activity').tableExport({ type: 'pdf', escape: 'false' });


    });



});
