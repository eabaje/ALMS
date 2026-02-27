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
var modelName='QHSE.Web.Models.Entities.Setting';
//List possible row td variabales/values




var jQuery = jQuery.noConflict();



jQuery(function () {

   
 getRole("ddlRole");
 getRoleAll();
  
    jQuery("#btnSearch").click(function () {

        var from = jQuery("#txtStartDate").val(); var to = jQuery("#txtEndDate").val();
        loadTblBySearch('/Action/GetActionByQueryReport', from, to);

    });

    //Add Record
   

    jQuery("#btnSubmit").click(function () {
       
        //jQuery("form").validate({

        //    onsubmit: false
        //});

        var RoleName = jQuery("#RoleName").val(); 
       



        var dataString = "{"
        dataString += " 'RoleName': '" + RoleName + "'"
     

        dataString += "}";


        //   alert(dataString);
        jQuery.ajax({
            url: '/Setting/SetRole/',
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: dataString,
            dataType: "json",
            success: function (data) {
                alert(data);
                getRoleAll();
            },
            error: function (xhr, ajaxOptions) {
                alert(xhr.status);
                // alert("Error with AJAX callback");
            }
        });

   

      //  submitForm("form", "Do you want to save the information?");
        
       

    });

    jQuery("#btnSubmit1").click(function () {

        //jQuery("form").validate({

        //    onsubmit: false
        //});
        submitForm("#tblchdGlobal", "Do you want to save the information?"); 
      
       // getGlobalVariables();
    });

    jQuery("#btnEdit").click(function () {

        //jQuery("form").validate({

        //    onsubmit: false
        //});
        submitForm("#tblGlobal", "Do you want to Edit the information?");  //

    });

     jQuery("#btnEdit1").click(function () {

        //jQuery("form").validate({

        //    onsubmit: false
        //});
        submitForm("#tblchdGlobal", "Do you want to Edit the information?");  //

    });

    jQuery("#btnReport").click(function () {

        //jQuery("form").validate({

        //    onsubmit: false
        //});

        createReport('tblAction', '');  //

    });


  jQuery("#ddlAction").bind('change', function (){

        if (jQuery(this).val() == "edit") {
            callEditPage();
           
          //  myJsFunc("ddlRole");
          

        }

        if  (jQuery(this).val() == "delete"){

            delRoles();

          //  del('tblAction', 'id');

        }
       
      if (jQuery(this).val() == "add") {
          addNewRecord(addURL);

      }


    });
   
   


})
function delRoles() {

    var RoleName = jQuery("input.del:checked").closest('td').next('td').find('a').attr("rel");
   




    var dataString = "{"
    dataString += " 'roleName': '" + RoleName + "'"


    dataString += "}";


    //   alert(dataString);
    jQuery.ajax({
        url: '/Setting/deleteRoles/',
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: dataString,
        dataType: "json",
        success: function (data) {
            alert(data);
            getRoleAll();
        },
        error: function (xhr, ajaxOptions) {
            alert(xhr.status);
            // alert("Error with AJAX callback");
        }
    });




}

function callEditPage() {

    //  var page = jQuery(this).attr("href");
    var ID = new Array()
    a = 0;
    jQuery("input.del:checked").each(function () {
        ID[a] = jQuery(this).val();
        a++;
    })

    if (a < 1) {
        alert("Select checkbox for this operation!");
        return false;
    }

    if (a > 1) {
        alert("Check only one box for this operation!");
        return false;
    }
    var url = jQuery("input.del:checked").closest('td').next('td').find('a').attr("rel");
    var cVal = jQuery("input.del:checked").val();

  //  jQuery.colorbox({ iframe: true, innerWidth: innerWidth, innerHeight: innerHeight, maxWidth: innerWidth, maxHeight: innerHeight, scrolling: false, top: 10, href: url });
    myJsFunc(url, cVal);
}

function cascadingdropdown() {
          
            jQuery("#globalID").empty();
            jQuery("#globalID").append("<option value='0'>--Select --</option>");
            jQuery.getJSON('/Setting/GetGlobal', function (data) {
                // Populate table from Json data returned from server.
                // alert(data.global);
               jQuery("#globalID").empty();
                    jQuery("#globalID").append("<option value='0'>--Select --</option>");
                    jQuery.each(data, function (index, optiondata) {
                        jQuery("#globalID").append("<option value='" + optiondata.id + "'>" + optiondata.global + "</option>");
                    });

            }).fail(function (jqXHR, textStatus, errorThrown) {
                // Ajax fail callback function.
                alert('Error getting data!');
            });
           
        }





function getRole(ele) {

    jQuery.getJSON('/Setting/getRole', function (data) {

        jQuery("#" + ele).append("<option value=''>--Select--</option>");

        jQuery.each(data, function (index, optiondata) {

          
            jQuery("#" + ele).append("<option value='" + optiondata.Value + "'>" + optiondata.Text + "</option>");
        });
      
    }).fail(function (jqXHR, textStatus, errorThrown) {
        // Ajax fail callback function.
        alert('Error getting data!');
    });
}


function getRoleAll() {

    jQuery.getJSON('/Setting/getRoleAll', function (data) {


        RolesTbl(data, 1);
        tableData = data.slice(0);
    }).fail(function (jqXHR, textStatus, errorThrown) {
        // Ajax fail callback function.
        alert('Error getting data!');
    });
}


 function getGlobalbyId(id, ele) {
            var g = "";
          
 jQuery("#" + ele).text(id);
            
            jQuery.getJSON('/Setting/GetGlobalById', { id: id }, function (data) {
                // Populate table from Json data returned from server.
                // alert(data.global);    g = data.global; alert(g);
               
               
                 jQuery.each(data, function (index, optiondata) {
                       
 jQuery("#" + ele).text(id);
                      //  jQuery("#globalID").append("<option value='" + optiondata.id + "'>" + optiondata.global + "</option>");
                    });
            


            }).fail(function (jqXHR, textStatus, errorThrown) {
                // Ajax fail callback function.
                alert('Error getting data!');
            });


        }

 function getGlobalVariables() {

            jQuery.getJSON('/Setting/GetGlobalVariables', function (data) {

                // Populate table from Json data returned from server.

                PopulateTableGlobalVariables(data, 1);
                tableData = data.slice(0);
            }).fail(function (jqXHR, textStatus, errorThrown) {
                // Ajax fail callback function.
                alert('Error getting data!');
            });
        }

function EditRole() {

    submitForm("#role", "Do you want to save the information?"); 
    getRoleAll();
   



}

function RolesTbl(arrData, pageNum) {

    var rowsPerPage = 10;
    var pages;
    var i;
    var pager = '';
    var startIndex;
    var endIndex;
    var row;

    jQuery('#tbl tr:gt(0)').remove();
    if (arrData != null) {
        // Populate table with data in the current page.  onclick="myJsFunc(this);"
        startIndex = (pageNum - 1) * rowsPerPage;
        endIndex = pageNum * rowsPerPage > arrData.length ?
            arrData.length - 1 : pageNum * rowsPerPage - 1;
        for (i = startIndex; i <= endIndex; i++) {
            var url = "" + arrData[i].id + '" class="task"';
            var r = arrData[i].Name;
            row = "<tr><td><input  type='checkbox' id='chkdel" + arrData[i].Id + "' value='" + arrData[i].Id + "' class='del' /></td>"
                + '<td><a  id="' + arrData[i].Id + '"  rel="' + r + '" href="#">' + arrData[i].Name + '</a> </td>'
               

                ;
            jQuery('#tbl').append(row);
        }

        // Show pager row if there is more than one page
        pages = Math.floor(arrData.length / rowsPerPage);
        if (pages < arrData.length / rowsPerPage) {
            pages += 1;
        }
        if (pages > 1) {
            for (i = 0; i < pages; i++) {
                if (i == pageNum - 1) {
                    pager += '<span>' + (i + 1) + '</span>';
                }
                else {
                    pager += '<span><a href="#">' + (i + 1) + '</a></span>'
                }
            }
            pager = '<tr><td colspan="5" class="pagerRow">' +
                pager + '</td></tr>';
            jQuery('#tbl').append(pager);

            // Pager link event handler
            jQuery('#tbl tr td.pagerRow a').click(function (e) {
                e.preventDefault();
                var pNum = parseInt(jQuery(this).text());
                RolesTbl(tableData, pNum);
            });
        }
    }
}


function PopulateTableGlobalVariables(arrData, pageNum) {

            var rowsPerPage = 10;
            var pages;
            var i;
            var pager = '';
            var startIndex;
            var endIndex;
            var row;

            jQuery('#tableGlobal tr:gt(0)').remove();
            if (arrData != null) {
                // Populate table with data in the current page.
                startIndex = (pageNum - 1) * rowsPerPage;
                endIndex = pageNum * rowsPerPage > arrData.length ?
                    arrData.length - 1 : pageNum * rowsPerPage - 1;
                for (i = startIndex; i <= endIndex; i++) {
                   // getGlobalbyId(arrData[i].globalID, arrData[i].id);
                    var url = "" + arrData[i].id + '" class="task"';
                    var r = arrData[i].id + "," + arrData[i].Label + "," + arrData[i].value;
                    row = "<tr><td><input  type='checkbox' id='chkdel" + arrData[i].id + "' value='" + arrData[i].id + "' class='chkclass1' />"
                        + '<td id="' + arrData[i].globalID + '">' + arrData[i].globalID + '</td>'
                        + '<td><a  id="' + arrData[i].id + '"  onclick="myJsFunc1(this);" rel="' + r + '" href="#">' + arrData[i].Label + '</a> </td>'
                        + '<td>' + arrData[i].value + '</td>'
                        + '<td>' + arrData[i].comment + '</td>'
                        ;
                    jQuery('#tableGlobal').append(row);
                }

                // Show pager row if there is more than one page
                pages = Math.floor(arrData.length / rowsPerPage);
                if (pages < arrData.length / rowsPerPage) {
                    pages += 1;
                }
                if (pages > 1) {
                    for (i = 0; i < pages; i++) {
                        if (i == pageNum - 1) {
                            pager += '<span>' + (i + 1) + '</span>';
                        }
                        else {
                            pager += '<span><a href="#">' + (i + 1) + '</a></span>'
                        }
                    }
                    pager = '<tr><td colspan="5" class="pagerRow">' +
                        pager + '</td></tr>';
                    jQuery('#tableGlobal').append(pager);

                    // Pager link event handler
                    jQuery('#tableGlobal tr td.pagerRow a').click(function (e) {
                        e.preventDefault();
                        var pNum = parseInt(jQuery(this).text());
                        PopulateTableGlobalVariables(tableData, pNum);
                    });
                }
            }
        }


function myJsFunc(v,id) {
//  var  e = jQuery("#" + ele);
    var ddl = '<h3>Edit Role</h3><form id="role" name="role" class="" action="/Setting/EditRoles" method="post" enctype="multipart/form-data">';
    ddl += '<input id="Name" name="Name" type="text" value="' + v + '"/><br/><input id="Id" name="Id" type="hidden" value="' + id + '"/> </form>';
   
    showPrompt1(ddl, EditRole);
    //  $.prompt(ddl, { buttons: { Submit: 0 }, submit: EditGlobal });
    //  jQuery.prompt(ddl, { buttons: { Submit: 0 }, submit: EditGlobal });

    //jQuery.colorbox({ iframe: true, innerWidth: 700, innerHeight: 550, href: url });
}

function showPrompt1(ddl, a) {
   
    $.prompt(ddl, { buttons: { Submit: 0 }, submit: a });


}

 




