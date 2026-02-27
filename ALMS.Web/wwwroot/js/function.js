var tableData = null;
var getVal = "";
var vals = [];
var textvals = [];
var val = [];


//****************Query database Tables (GET ALL,FIND BY ID) CRUD FUNCTIONS*********************************************

function LoadToDataTable(tbl,table, modelName, fromDate, toDate) {

  



    var dataString = "{"
    dataString += " 'item': '" + modelName + "',"
    dataString += " 'tbl': '" + table + "',"
    dataString += " 'dateField': '',"
    dataString += " 'FromDate': '" + fromDate + "',"
    dataString += " 'ToDate': '" + toDate + "',"
    dataString += " 'FieldVar': '',"
    dataString += " 'FilterVar': '',"
    dataString += " 'OrderByVar': '',"
    dataString += " 'OrderType': '',"
    dataString += " 'list': '" + true + "'"
    dataString += "}";

  //  jQuery("#tbl tbody").html("Loading...");
    //   alert(dataString);
    jQuery.ajax({
        url: '/Report/CreateReport/',
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: dataString,
        dataType: "json",
        success: function (data) {
            // alert(data[0][0]);
            if (data == "0") {

                jQuery("#tbl tbody").html("<b>No Records Found</b>");
                jQuery('#divReport').fadeToggle();
                jQuery('#divReportResult').show();
            } else {
                tableData = JSON.parse(data);


                var Columns = [];
                var tableData = JSON.parse(data);
                var TableHeader = '<thead  class="bg-blue-tdhead"><tr>';
                jQuery.each(tableData[0], function (key, value) {
                    
                    Columns.push({ "data": key })
                    TableHeader += "<th>" + key + "</th>"
                });
                TableHeader += "</thead></tr>";
                jQuery(tbl).append(TableHeader);
                jQuery(tbl).dataTable({
                    "data": tableData,
                    "columns": Columns                  
                });           

            }

        },
        error: function (xhr, ajaxOptions) {
            alert(xhr.status);
            // alert("Error with AJAX callback");
        }
    });

}

function LoadDataTable(tbl,url) {

   
        jQuery.getJSON(url, { /*id: n, fromDate: from, toDate: to */}, function (data) {
           
           
            //Check Data Table has if already initialize then need to destroy first!

            //if (jQuery.fn.DataTable.isDataTable(tbl)) {
            //    jQuery(tbl).DataTable().destroy();
            //    jQuery(tbl).empty();
            //}

            //Listing Columns (Table Header) from json ajax response
           var Columns = [];
           var  tableData = JSON.parse(data);
            var TableHeader = '<thead  class="bg-blue-tdhead"><tr>';
            jQuery.each(tableData[0], function (key, value) {
               // alert(key);
                Columns.push({ "data": key })
                TableHeader += "<th>" + key + "</th>"
            });
            TableHeader += "</thead></tr>";
            jQuery(tbl).append(TableHeader);
            jQuery(tbl).DataTable({
                "data": tableData,
                "columns": Columns,
                "JQueryUI": true,
                dom: 'Bfrtip',
                dom: 'lBfrtip',
            });           



           
        }).fail(function (jqXHR, textStatus, errorThrown) {
            // Ajax fail callback function.
            alert('Error getting data!');
        });
    }













function loadTblBySearch(url, from, to) {


    jQuery.getJSON(url, { /*id: n,*/ fromDate: from, toDate: to }, function (data) {

        // Populate table from Json data returned from server.

        //  PopulateTable(data, 1);
        PopulateTable(data[0], data, 1, true, field, editURL, table, colArray, rowArray, sortArray);
        tableData = data.slice(0);
    }).fail(function (jqXHR, textStatus, errorThrown) {
        // Ajax fail callback function.
        alert('Error getting data!');
    });
}


function loadTbl(url, table, field, editURL, colArray = [], rowArray = [], sortArray = [], header, hFlag) {
    //var jQuerybody = jQuery('body');
    //jQuerybody.showLoading();
    //  fnBlockUI('..loading');
    //jQuery("#tbl tbody").html("Loading...");
    jQuery.getJSON(url, true, function (data) {
       
        if (data=="0") {
            
            jQuery("#tbl tbody").html("<b>No Records Found</b>");
        } else {
            PopulateTable(data[0], data, 1, true, field, editURL, table, colArray, rowArray, sortArray, header, hFlag);
            tableData = data.slice(0);

    }
      
            
    }).fail(function (jqXHR, textStatus, errorThrown) {
        // Ajax fail callback function.
        alert(errorThrown);
    });


}
// Link Product ID click event handler
jQuery('#lnkID').click(function (e) {
    e.preventDefault();
    if (tableData != null) {
        // Sort data
        tableData.sort(function (a, b) {
            return a.id <= b.id ? -1 : 1;
        });
        PopulateTable(tableData, rowData, 1);
    }
});

// Link Product Name click event handler
jQuery('#lnkName').click(function (e) {
    e.preventDefault();
    if (tableData != null) {
        // Sort data
        tableData.sort(function (a, b) {
            return a.AcctNum <= b.accountNo ? -1 : 1;
        });
        PopulateTable(tableData, rowData, 1);
    }
});

function myJsFunc(e, innerWidth, innerHeight) {

    var id = e.id;
  
    var url = jQuery("#" + id).attr("rel");


    //  jQuery.colorbox({ iframe: true, innerWidth: 500, innerHeight: 600, maxWidth: 500, maxHeight: 650, scrolling: false, top: 10, href: url });
    jQuery.colorbox({ iframe: true, innerWidth: innerWidth, innerHeight: innerHeight, maxWidth: innerWidth, maxHeight: innerHeight, scrolling: false, top: 10, href: url });
}


function addNewRecord(addURL) {

    var s = new Array()
    var $this = null;
    var url = "";
    var a = 0;
   
    location.href = addURL;


}

function callEditPage2() {

   
    var ID = new Array()
    var $this = null;
    var url = "";
   var a = 0;
    jQuery("input.del:checked").each(function () {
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
    
    url = jQuery("input.del:checked").closest('td').next('td').find('a').attr("rel");
  
 //  jQuery.colorbox({ iframe: true, innerWidth: 500, innerHeight: 600, maxWidth: 500, maxHeight: 650, scrolling: false, top: 10, href: url });
    jQuery.colorbox({ iframe: true, innerWidth: innerWidth, innerHeight: innerHeight, maxWidth: innerWidth, maxHeight: innerHeight, scrolling: false, top: 10, href: url });

}

function callEditPage(e) {


    var ID = new Array()
    var $this = null;
    var url = "";
    var a = 0;
    var prj ="";

    jQuery(".bs-tooltip").click(function () {
        Id = jQuery(e).attr("id");
        prj = jQuery(e).attr("rel");

    })
    alert(prj);
    //jQuery("input.del:checked").each(function () {
    //    a++;


    //})

    //if (a < 1) {
    //    alert("Select checkbox for this operation!");
    //    return false;
    //}

    //if (a > 1) {    //    alert("Check only one box for this operation!");

    //    return false;
    //}

    //url = jQuery("input.del:checked").closest('td').next('td').find('a').attr("rel");

    ////  jQuery.colorbox({ iframe: true, innerWidth: 500, innerHeight: 600, maxWidth: 500, maxHeight: 650, scrolling: false, top: 10, href: url });
    //jQuery.colorbox({ iframe: true, innerWidth: innerWidth, innerHeight: innerHeight, maxWidth: innerWidth, maxHeight: innerHeight, scrolling: false, top: 10, href: url });

}



function del(tbl, fld) {

    //  var page = jQuery(this).attr("href");
    var ID = new Array()
    a = 0;
    jQuery("input.del:checked").each(function () {
        ID[a] = jQuery(this).val();
        a++;

    })


    if (confirm("Are you sure you want to delete?")) {

        el = jQuery(this)
        jQuery.ajax({
            url: "/Setting/del",
            data: "table=" + tbl + "&field=" + fld + "&fieldVal=" + ID,
            type: "POST",
            success: function (res) {
                //  if (res == 1) {
                jQuery("input.del:checked").each(function () {
                    jQuery(this).parent().parent().remove();
                })



                //  }
            }
        })
    }
    return false;
}


function SetActive(e,m) {

    var strId = jQuery(e).attr("id");
   
    if (confirm(m)) {
        jQuery.ajax({
            url: "/Setting/SetActive",
            data: "Id=" + strId,
            type: "POST",
            success: function (res) {
                if (res == 1) {
                    jQuery("#" + strId).text("Active");
                }
                else {

                    jQuery("#" + strId).text("Inactive");

                }
            }
        })

        //return false;
    }
}



function delbyUrl(e,fld) {

    //  var page = jQuery(this).attr("href");
    var Id = jQuery(e).attr("id");
    var tbl = null;
    //var fld = "Id";
    jQuery(".bs-tooltip").click(function () {
        Id = jQuery(e).attr("id");
        tbl = jQuery(e).attr("rel");
       
    })
   
    if (confirm("Are you sure you want to delete the data?")) {

        el = jQuery(this)
        jQuery.ajax({
            url: "/Setting/del",
            data: "table=" + jQuery(e).attr("rel") + "&field=" + fld + "&fieldVal=" + jQuery(e).attr("id"),
            type: "POST",
            success: function (res) {
                //  if (res == 1) {
                jQuery("#"+Id).each(function () {
                    jQuery(this).parent().parent().parent().remove();
                })



                //  }
            }
        })
    }
    return false;
}


function delbyLink(url,criteria,msg=null) {

    //alert(criteria);
    
    var m = (msg === null) ? "Are you sure you want to delete the data?" : msg;
    if (confirm(m)) {

        
        jQuery.ajax({
            url: url,
            data: criteria,
            type: "POST",
            success: function (res) {
                //  if (res == 1) {
                alert(res);



                //  }
            }
        })
    }
    return false;
}


//function ValidateForm(f) {

//jQuery(f).validate({

//            onsubmit: false
//          });



//}
//jQuery("form").validate({

//    onsubmit: false
//});
function generateNoty(type, text) {
    //4000
    var n = noty({
        text: "" + text + "",
        type: type,// success, error, warning, information, notification
        timeout: false,
        modal: false,
        layout: 'topRight',
        theme: 'metroui',//relax,mint,metroui
        maxVisible: 10,
        closeWith: ['click'],
       
        animation: {
            open: 'animated bounceInRight', // in order to use this you'll need animate.css
            close: 'animated bounceOutRight',
            easing: 'swing',
            speed: 500
        }
    });
    console.log('html: ' + n.options.id);
    return n;
}


function ConfirmDialog123(msg) {

       noty({
        text: msg,
        buttons: [
            {
                addClass: 'btn btn-primary', text: 'Ok', onClick: function ($noty) {
                    // this = button element
                    // $noty = $noty element
                    return true;
                    //console.log($noty.$bar.find('input#example').val());

                    $noty.close();
                    //noty({ text: 'You clicked "Ok" button', type: 'success' });
                }
            },
            {
                addClass: 'btn btn-danger', text: 'Cancel', onClick: function ($noty) {
                    return false;
                    $noty.close();
                  //  noty({ text: 'You clicked "Cancel" button', type: 'error' });
                }
            }
        ]
    });



}

function ConfirmDialog(msg) {
    var self = this;
    self.dfd = $.Deferred();
    var n = noty({
        text: msg,
        type: 'confirm',
        dismissQueue: false,
        layout: 'center',
        theme: 'defaultTheme'
        , modal: true
        , buttons:
            [{
                addClass: 'btn btn-primary', text: 'Ok', onClick: function ($noty) {
                    $noty.close();
                    self.dfd.resolve(true);
                }
            },
            {
                addClass: 'btn btn-danger', text: 'Cancel', onClick: function ($noty) {
                    $noty.close();
                    self.dfd.resolve(false);
                }
            }]
    })

    return self.dfd.promise();
}

// ✅ Simple client-side validation
function validateForm($form) {
    let isValid = true;
    $form.find(".field-error").text("");

    $form.find(".required").each(function () {
        const $input = $(this);
        if (!$input.val().trim()) {
            const fieldName = $input.attr("name");
            const $errorSpan = $form.find(`[data-valmsg-for="${fieldName}"]`);
            $errorSpan.text("This field is required.");
            isValid = false;
        }
    });

    $form.find(".email").each(function () {
        const $input = $(this);
        const val = $input.val().trim();
        if (val && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(val)) {
            const fieldName = $input.attr("name");
            const $errorSpan = $form.find(`[data-valmsg-for="${fieldName}"]`);
            $errorSpan.text("Please enter a valid email address.");
            isValid = false;
        }
    });

    return isValid;
}

// ✅ AJAX form handler
function handleAjaxForm(button) {
    const $btn = $(button);
    const formSelector = $btn.data("form");
    const $form = $(formSelector);
    const actionUrl = $form.attr("action");
    const loadingText = $btn.data("loading-text") || "Processing...";
    const originalText = $btn.html();

    // Hide old messages
    $form.find(".alert").hide();

    const $feedback = $form.find(".form-feedback");

    // Clear old messages
    $feedback.html("").hide();

    // Validate before submit
    if (!validateForm($form)) return;

    // Disable button and show spinner
    $btn.prop("disabled", true).html(`<i class="fa fa-spinner fa-spin"></i> ${loadingText}`);

    $.ajax({
        url: actionUrl,
        type: "POST",
        data: $form.serialize(),
        success: function (response) {

            if (response.success) {
                // ✅ Display success message
                $feedback
                    .html(`<div class="alert alert-success">${response.message || "Action completed successfully!"}</div>`)
                    .fadeIn();

                // ✅ Redirect if redirectUrl is provided
                if (response.redirectUrl) {
                    setTimeout(() => {
                        window.location.href = response.redirectUrl;
                    }, 1500); // slight delay for UX
                }
            } else {
                // ❌ Show error message
                $feedback
                    .html(`<div class="alert alert-danger">${response.message || "An error occurred."}</div>`)
                    .fadeIn();
            }
            //if (response.errors) {
            //    $.each(response.errors, function (field, messages) {
            //        const $errorSpan = $form.find(`[data-valmsg-for="${field}"]`);
            //        $errorSpan.text(messages.join(", "));
            //    });
            //    $form.find(".alert-danger").text("Please correct the highlighted fields.").fadeIn();
            //    return;
            //}

            //const successMsg = response.message ;//|| "Operation completed successfully!"
            //$form.find(".alert-success").text(successMsg).fadeIn();

            //if (response.redirectUrl)
            //    setTimeout(() => window.location.href = response.redirectUrl, 1200);
        },
        error: function (xhr) {
            const msg = xhr.responseText || "An unexpected error occurred.";
            $form.find(".alert-danger").text(msg).fadeIn();
        },
        complete: function () {
            $btn.prop("disabled", false).html(originalText);
        }
    });
}





function submitForm(f, m, validate = true) {

    var isValid = jQuery(f).valid();


    if (validate) {

        if (!isValid) {

            return false;
        } else {
            if (confirm(m)) {

                jQuery.ajax(
                    {
                        url: jQuery(f).attr("action"),
                        dataType: 'json',
                        data: jQuery(f).serialize(),
                        type: 'POST',
                        success: function (result) {
                            alert(result);
                            clear_form_elements(f);

                        },
                        error: function (xhr) {
                            alert(xhr.statusText);
                        }
                    });


                // event.preventDefault();
                //  });
            }


        }



    } else {

        if (confirm(m)) {

            jQuery.ajax(
                {
                    url: jQuery(f).attr("action"),
                    dataType: 'json',
                    data: jQuery(f).serialize(),
                    type: 'POST',
                    success: function (result) {
                        alert(result);
                        clear_form_elements(f);
                    },
                    error: function (xhr) {
                        alert(xhr.statusText);
                    }
                });

            // event.preventDefault();
            //  });
        }



    }




    //}
}

function SubmitForm(f,m,clearform=true,validate=true) {
 
   
    var isValid = jQuery(f).valid();
      
    if (validate) {
      
        if (!isValid) {
            generateNoty("error", "Fill in the required fields");
            return false;
        } else {
            if (confirm(m)) {

             jQuery.ajax(
                {
                    url: jQuery(f).attr("action"),
                    dataType: 'json',
                    data: jQuery(f).serialize(),
                    type: 'POST',
                     success: function (result) {

                         if (result.indexOf("Successfully") > 0) {

                             generateNoty("success", result);

                         } else {


                             generateNoty("error", result);
                         }
                     
                       
                         if (clearform) {
                             clear_form_elements(f);
                         }
                         else {
                             if (confirm("Do you want to clear the form"))
                             {
                                 clear_form_elements(f);
                             }

                         }

                    },
                    error: function (xhr) {
                        var errorMessage = xhr.status + ': ' + xhr.statusText
                        generateNoty("error", errorMessage + " Contact your administrator");
                      //  windows.location.reload();
                    }
                });


                // event.preventDefault();
                //  });
            }
           

        }



    } else {

        if (confirm(m)) {

         jQuery.ajax(
            {
                url: jQuery(f).attr("action"),
                dataType: 'json',
                data: jQuery(f).serialize(),
                type: 'POST',
                 success: function (result) {
                     if (result.indexOf("Successfully") > 0) {

                         generateNoty("success", result);

                     } else {


                         generateNoty("error", result);
                     }
                    //alert(result);
                    if (clearform) {
                        clear_form_elements(f);
                    }
                    else {
                        if (confirm("Do you want to clear the form")) {
                            clear_form_elements(f);
                        }

                    }
                },
                 error: function (xhr) {
                     var errorMessage = xhr.status + ': ' + xhr.statusText
                     generateNoty("error", errorMessage +" Contact your administrator");
                   // alert(xhr.statusText);
                }
            });

            // event.preventDefault();
            //  });
        }
       


    }



  
    //}
}




function SubmitFormUpload(f, m, clearform = true, validate = true) {


    var isValid = jQuery(f).valid();

    if (validate) {

        if (!isValid) {
            generateNoty("alert", "Fill in the required fields");
            return false;
        } else {
            if (confirm(m)) {


                jQuery(f).ajaxSubmit({

                    success: function (result) {
                        //   $.notify(result, { title: 'FLMS!' });
                        if (result.indexOf("Successfully") > 0) {

                            generateNoty("success", result);

                        } else {


                            generateNoty("error", result);
                        }

                        if (clearform) {
                            clear_form_elements(f);
                        }
                        else {
                            if (confirm("Do you want to clear the form")) {
                                clear_form_elements(f);
                            }

                        }

                    },
                    error: function (xhr) {
                        //alert(xhr.statusText);
                        generateNoty("error", xhr.statusText + " Contact your administrator");
                      //  windows.location.reload();
                    }
                });

               


                // event.preventDefault();
                //  });
            }


        }



    } else {

        if (confirm(m)) {

            jQuery(f).ajaxSubmit({

                success: function (result) {
                    //   $.notify(result, { title: 'FLMS!' });
                    if (result.indexOf("Successfully") > 0) {

                        generateNoty("success", result);

                    } else {


                        generateNoty("alert", result);
                    }

                    if (clearform) {
                        clear_form_elements(f);
                    }
                    else {
                        if (confirm("Do you want to clear the form")) {
                            clear_form_elements(f);
                        }

                    }

                },
                error: function (xhr) {
                    //alert(xhr.statusText);
                    generateNoty("alert", xhr.statusText + " Contact your administrator");
                   // windows.location.reload();
                }
            });

        }



    }



   

    //  });

}


function checkall() {
    var checkboxes = document.getElementsByTagName('input'), val = null;
    for (var i = 0; i < checkboxes.length; i++) {
        if (checkboxes[i].type == 'checkbox') {
            if (val === null) val = checkboxes[i].checked;
            checkboxes[i].checked = val;
        }
    }
}

function PopulateTable(colData, rowData, pageNum, editFlag = false, field, editURL, table, colArray = [], rowArray = [], sortArray = [], header,hFlag) {
    var rowsPerPage = 4;
    var pages;
    var i;
    var pager = '';
    var startIndex;
    var endIndex;
    var row;
    var chk = 0;
    
    jQuery(table + ' tr:gt(0)').remove();
    jQuery(table + ' tr:gt(1)').remove();
    var tbl = "";

    if (hFlag == null) {



   

    if (colArray != null && header == true) {

        tbl = " <thead  class='bg-blue-tdhead'> <tr style='background:#e4e4e4'>";

        for (var t = 0; t <= colArray.length - 1; t++) {


            if (colArray[t] == '') {


                tbl += '<th><input id="chk" type="checkbox" class="del" value="" onclick="javascript: checkall();"/></th>';

            } else {

                if (sortArray != null) {
                    for (var p = 0; p <= sortArray.length - 1; p++) {
                        if (sortArray[p] == colArray[t]) {


                            tbl += '<th><a id= "lnkID" href= "#" >' + sortArray[p] + '</a></th>';
                            //break;
                        } else {

                            tbl += "<th>" + colArray[t] + "</th>"
                        }
                    }
                }
                else {
                    alert(colArray[t]);
                    tbl += "<th>" + colArray[t] + "</th>"

                }



            }



        }
        tbl += "</tr></thead>";

        jQuery(table).append(tbl);



    } else {

        tbl = " <thead  class='bg-blue-tdhead'> <tr style='background:#e4e4e4'>";

        var keys = [];
        for (var key in colData) {

            if (colData.hasOwnProperty(key)) {
                if (key.indexOf("id") > -1 || key === "id") {
                    // alert(parseJsonDate(o[key]));

                    tbl += '<th><input id="chk" type="checkbox" class="del" value="" onclick="javascript: checkall();"/></th>';
                } else {




                    tbl += "<th id='cell" + key + "'>" + key + "</th>";


                }

            }



        }
        tbl += "</tr></thead>";

        jQuery(table).append(tbl);
      

    }
    

  }


    if (rowData != null) {

        // Populate table with data in the current page.
        startIndex = (pageNum - 1) * rowsPerPage;
        endIndex = pageNum * rowsPerPage > rowData.length ?
            rowData.length - 1 : pageNum * rowsPerPage - 1;
       
        var FullName = "";
        var colModelsArray = [];

        row = "<tbody>";

        for (i = startIndex; i <= endIndex; i++) {

            row += '<tr>';

            var o = rowData[i];
            // alert(o);
            //  var o = arrData[i];
            // Begin when row array is not null
            if (rowArray !== null) {

              
                var m = 0;
                var counter = rowArray.length - 1;
                for (var key in o) {




                    

                    if (o.hasOwnProperty(key)) {
                      

                        if (rowArray[m] === "ID" || rowArray[m] === "id") {

                        

                            row += '<td><input id="chk' + o[rowArray[m]] + '" type="checkbox" class="del"  value="' + o[rowArray[m]] + '"/></td>';

                           

                        }
                        else if (rowArray[m].indexOf("Date") > -1 || rowArray[m].indexOf("date") > -1) {

                            if (editFlag = true && rowArray[m] == field ) {
                                

                                row += '<td><a  id="' + o["id"] + '"  onclick="myJsFunc(this,innerWidth,innerHeight);" rel="' + editURL + o["id"] + '" href="#">' + parseJsonDate(o[rowArray[m]]) + '</a></td>';

                            } else {


                                row += '<td>' + parseJsonDate(o[rowArray[m]]) + '</td>';

                            }

                          


                        }

                        else if (editFlag = true && rowArray[m] == field) {
                           

                            row += '<td><a  id="' + o["id"] + '"  onclick="myJsFunc(this,innerWidth,innerHeight);" rel="' + editURL + o["id"] + '" href="#">' + o[rowArray[m]] + '</a></td>';

                        }

                        else if ( rowArray[m].indexOf("Amt") > -1) {

                            row += '<td>' + formatNumber(o[rowArray[m]]) + '</td>';
                        }
                        else {

                      
                            row += '<td>' + o[rowArray[m]] + '</td>';
                        }


                    }
                    // }
                    if (m < counter) {
                        m++;
                    }
                    else { break; }





                }
            }
            // End when row array is not null
            else {
               
                //Begin when rowArray is null
                for (var key in o) {


                    if (o.hasOwnProperty(key)) {






                        // alert(key + " -> " + o[key]);|| key.indexOf("Time") > 1
                        if (key.indexOf("Date") > -1 || rowArray[m].indexOf("date") ) {
                            // alert(parseJsonDate(o[key]));
                            row += '<td>' + parseJsonDate(o[key]) + '</td>';
                        }
                        else if (editURL = true || key.indexOf(field) > -1) {
                            var url = editURL + 0["id"] + '" class="task"';

                            row += '<td><a  id="' + i + '" onclick="myJsFunc(this,innerWidth,innerHeight);" rel="' + url + '" href="#">' + o[key] + '</a></td>';
                        }
                        else if (key.indexOf("Fee") > -1 || key.indexOf("Amt") > -1) {

                            row += '<td>' + formatNumber(o[key]) + '</td>';
                        }
                        else {

                            row += '<td>' + o[key] + '</td>';
                        }


                    }





                }
                //End when rowArray is null 
            }






            row += '</tr>';
        }

    }

    jQuery(table).append(row);
    jQuery(table).append("</tbody>");
    // Show pager row if there is more than one page
    pages = Math.floor(rowData.length / rowsPerPage);
    if (pages < rowData.length / rowsPerPage) {
        pages += 1;
    }
    if (pages > 1) {
        for (i = 0; i < pages; i++) {
            if (i == pageNum - 1) {
                pager += '<li class="active"><a href="#" >' + (i + 1) + '</a></li>';
            }
            else {
                pager += '<li><a href="#" >' + (i + 1) + '</a></li>'
            }
        }


        //  pager = '<tr><td colspan="9" class="pagerRow">' +
        //  pager + '</td></tr>';
        // $('#tblProducts').append(pager);
        jQuery('#pager').html(pager);

        // Pager link event handler
        //  $('#tblProducts tr td.pagerRow a').click(function (e) {
        jQuery('#pager li a').click(function (e) {
            e.preventDefault();
            var pNum = parseInt(jQuery(this).text());

            // PopulateTable(tableData, rowData, pNum);
            //  PopulateTable(tableData, rowData, pNum);
            PopulateTable(tableData, rowData, pNum, editFlag, field, editURL, table, colArray, rowArray, sortArray, header, hFlag="yes");
        });

        // Pager link event handler

    }

}
//*******************************END CRUD FUNCTIONS************************************************************************



//***************************REPORT FUNCTIONS********************************************************************************



function getColNames(data) {
    var keys = [];
    for (var key in data) {
        if (data.hasOwnProperty(key)) {
            keys.push(key);
        }
    }

    return keys;
}
function getColModels(data) {
    var colNames = getColNames(data);
    var colModelsArray = [];
    for (var i = 0; i < colNames.length; i++) {
        var str;
        if (i === 0) {

            str = {
                name: colNames[i],
                index: colNames[i],
                key: true,
                editable: true
            };
        } else {
            str = {
                name: colNames[i],
                index: colNames[i],
                editable: true
            };
        }
        colModelsArray.push(str);
    }

    return colModelsArray;
}





function CreateReport(tbl,modelName, dateField) {
 
    var fromDate = jQuery("#txtStartDate").val(); var toDate = jQuery("#txtEndDate").val();
    var fieldVar = jQuery("#hdSQL").val();
    var ddlFilter = jQuery("#ddlFilter").val(); var operand = jQuery("#ddlFilterOperand").val(); var txtFilter = jQuery("#txtFilter").val();
    var ddlOrderBy = jQuery("#ddlOrderBy").val(); var ddlOrderType = jQuery("#ddlOrderType").val();



    var dataString = "{"
    dataString += " 'item': '" + modelName + "',"
    dataString += " 'tbl': '" + tbl + "',"
    dataString += " 'dateField': '" + dateField + "',"
    dataString += " 'FromDate': '" + fromDate + "',"
    dataString += " 'ToDate': '" + toDate + "',"
    dataString += " 'FieldVar': '" + fieldVar + "',"
    dataString += " 'FilterVar': '" + ddlFilter + operand + txtFilter + "',"
    dataString += " 'OrderByVar': '" + ddlOrderBy + "',"
    dataString += " 'OrderType': '" + ddlOrderType + "',"
    dataString += " 'list': '" + true + "'"


    dataString += "}";

   // jQuery("#tbl tbody").html("Loading...");
  
     
    jQuery.ajax({
        url: '/Report/CreateReport/',
        type: "POST",
        contentType: "application/json; charset=utf-8",
        data: dataString,
        dataType: "json",
        success: function (data) {
            // alert(data[0][0]);
            if (data == "0") {

              //  jQuery("#tbl tbody").html("<b>No Records Found</b>");
                jQuery('#divReport').fadeToggle();
                jQuery('#tblReport tr').remove();
               
              //  jQuery('#divReportResult').remove();
                jQuery("#hReport").text("No Records Found");
               // jQuery('#divReportResult ').prepend("<b>No Records Found</b>");
                jQuery('#divReportResult').show();
                
            } else {

                jQuery('#divReportResult').prepend("");
                tableData = JSON.parse(data);
               
                LoadDataTable(tbl, tableData, tableData, 1, "#table", null, null, null, false);
              //  PopulateReportTable(tbl,tableData, tableData, 1, "#table", null, null, null, false);
                jQuery('#divReport').fadeToggle();
                jQuery('#divReportResult').show();
            }
            
        },
        error: function (xhr, ajaxOptions) {
            alert(xhr.status);
            // alert("Error with AJAX callback");
        }
    });

}

function LoadDataTable(tbl, colData, rowData, pageNum, table, colArrayReport = [], rowArrayReport = [], sortArrayReport = [], header = true) {


    var rowsPerPage = 100;
    var pages;
    var i;
    var pager = '';
    var startIndex;
    var endIndex;
    var row;
    var chk = 0;


   // jQuery(table + " tr ").remove();
    // jQuery(table + ' tr:gt(1)').remove();

    var row = "<thead  class='bg-blue-tdhead'> <tr style='background:#e4e4e4'>";



    if (colArrayReport != null && header == true) {

        for (var t = 0; t <= colArrayReport.length - 1; t++) {


            if (sortArrayReport != null) {
                for (var p = 0; p <= sortArray.length - 1; p++) {
                    if (sortArrayReport[p] == colArrayReport[t]) {

                        row += '<th><a id= "lnkID" href= "#" >' + sortArrayReport[p] + '</a></th>';
                        //break;
                    } else {

                        row += "<th data-field='" + colArrayReport[t] + "' >" + colArrayReport[t] + "</th>"
                    }
                }
            }
            else {

                row += "<th data-field='" + colArrayReport[t] + "' >" + colArrayReport[t] + "</th>"

            }


        }
        row += "</tr></thead>";

     //   jQuery(table).append(tabl);



    } else {

        var keys = [];
        for (var key in colData[0]) {

            if (colData[0].hasOwnProperty(key)) {
                if (key.indexOf("Id") > -1 || key == "ID") {

                    row += '';
                } else {


                    row += "<th id='cell" + key + "'>" + key + "</th>"
                }

            }
        }
        row += "</tr></thead>";

       // jQuery(table).append(tabl);

    }


    if (rowData != null) {

        // Populate table with data in the current page.
        startIndex = (pageNum - 1) * rowsPerPage;
        endIndex = pageNum * rowsPerPage > rowData.length ?
            rowData.length - 1 : pageNum * rowsPerPage - 1;
        var colNames = getColNames(colData);
        var FullName = "";
        var colModelsArray = [];

        row += "<tbody>";

        for (i = startIndex; i <= endIndex; i++) {

            row += '<tr>';

            var o = rowData[i];

            // alert(o);
            //  var o = arrData[i];
            // Begin when row array is not null
            if (rowArrayReport != null) {

                var m = 0;
                var counter = rowArrayReport.length - 1;


                for (var key in o) {




                    // for (var m = 0; m <= rowArray.length - 1; m++) {

                    if (o.hasOwnProperty(key)) {
                        //    alert(rowArray[m] + " -> " + o[rowArray[m]])

                        if (rowArrayReport[m].indexOf("Id") > -1 || rowArrayReport[m] === "id" || rowArrayReport[m] === "ID") {

                            //  if (chk == 1) {

                            row += '<td><input id="chk' + o[rowArrayReport[m]] + '" type="checkbox" class="del"  value="' + o[rowArrayReport[m]] + '"/></td>';

                            //  }

                        }

                        else if (editFlag == true && rowArrayReport[m] == field) {
                            // alert(parseJsonDate(o[key]));

                            row += '<td><a  id="' + o["Id"] + '"  onclick="myJsFunc(this,innerWidth,innerHeight);" rel="' + editURL + o["id"] + '" href="#">' + o[rowArrayReport[m]] + '</a></td>';

                        }
                        else if (rowArrayReport[m].indexOf("Date") > -1 || rowArrayReport[m].indexOf("date") > -1) {

                            // alert(parseJsonDate(o[key]));

                            row += '<td>' + parseJsonDate(o[rowArrayReport[m]]) + '</td>';

                        }

                        else if (rowArrayReport[m].indexOf("Fee") > -1 || rowArrayReport[m].indexOf("Amt") > -1) {

                            row += '<td>' + formatNumber(o[rowArrayReport[m]]) + '</td>';
                        }
                        else {

                            row += '<td>' + o[rowArrayReport[m]] + '</td>';
                        }


                    }
                    // }
                    if (m < counter) {
                        m++;
                    }
                    else { break; }





                }
            }
            // End when row array is not null
            else {

                var o = rowData[i];

                //Begin when rowArray is null
                for (var key in o) {


                    if (o.hasOwnProperty(key)) {




                        if (key.indexOf("Id") > -1 || key === "id" || key === "ID") {
                            // alert(parseJsonDate(o[key]));
                            row += '';
                        }

                        // alert(key + " -> " + o[key]);
                        else if (key.indexOf("CreatedOn") > -1 || key.indexOf("UpdatedOn") > -1 || key.indexOf("date") > -1 || key.indexOf("Date") > -1) {

                            row += '<td>' + parseJsonDate(o[key]) + '</td>';
                        }

                        else if (key.indexOf("Fee") > -1 || key.indexOf("Amt") > -1) {

                            row += '<td>' + formatNumber(o[key]) + '</td>';
                        }

                        //else if (key.indexOf("Category") > -1 ) {
                        //    row += '<td>' + o[key] + '</td>';
                        //}
                        //else if (key.indexOf("Sub Category") > -1 ) {

                        //    row += '<td>' + o[key] + '</td>';
                        //}

                        //else if (key.indexOf("Status") > -1) {

                        //    row += '<td>' + o[key] + '</td>';
                        //}

                        //else if (key.indexOf("Sample Recieved") > -1 || key.indexOf("Project Manager") > -1 || key.indexOf("Client Name") > -1) {

                        //    row += '<td>' + o[key] + '</td>';
                        //}
                        else {
                            //  alert(key);

                            row += '<td>' + o[key] + '</td>';
                        }


                    }





                }
                //End when rowArray is null 
            }






            row += '</tr>';


        }

    }
    row += '</body>';
    jQuery(table).html(row);
  //  jQuery(table).append("</tbody>");






    jQuery('#table').dataTable({
        "paging": true,
        "pageLength": 50,
        "ordering": true,
        "lengthChange": false,
        "filter": false,
        "dom": 'Bfrtip',
        "buttons": [
            {
                extend: 'copy',
                className: 'copyButton',
                text: '<i class="fa fa-clone"></i> Copy'
            },
            {
                extend: 'excel',
                text: '<i class="fa fa-file-excel-o"></i> Excel'
            },
            {
                extend: 'pdf',
                text: '<i class="fa fa-file-pdf-o"></i> Pdf'
            },
            {
                extend: 'csv',
                text: '<i class="fa fa-file-excel-o"></i> CSV'
            },
            {
                extend: 'print',
                text: '<i class="fa fa-print"></i> Print',
                customize: function (win) {
                    jQuery(win.document.body)
                        .css('font-size', '10pt')
                        .prepend(
                            '<img src="http://datatables.net/media/images/logo-fade.png" style="position:absolute; top:0; left:0;" />'
                        );

                    jQuery(win.document.body).find('table')
                        .addClass('compact')
                        .css('font-size', 'inherit');
                }
            },
           
        ]
    });  






}



function getColumnNames(modelName, fieldName) {

    jQuery.getJSON("/report/displayName", { item: modelName, field: fieldName }, function (data) {

        // Populate table from Json data returned from server.
       // alert(data);     return 
  jQuery("#cell" + fieldName).innerHTML(data);
      //  alert(data);
    }).fail(function (jqXHR, textStatus, errorThrown) {
        // Ajax fail callback function.
        alert(errorThrown);
    });




}



function exportTableToCSV($table, filename) {

    var $rows = $table.find('tr:has(td)'),

        // Temporary delimiter characters unlikely to be typed by keyboard
        // This is to avoid accidentally splitting the actual contents
        tmpColDelim = String.fromCharCode(11), // vertical tab character
        tmpRowDelim = String.fromCharCode(0), // null character

        // actual delimiter characters for CSV format
        colDelim = '","',
        rowDelim = '"\r\n"',

        // Grab text from table into CSV formatted string
        csv = '"' + $rows.map(function (i, row) {
            var $row = jQuery(row),
                $cols = $row.find('td');

            return $cols.map(function (j, col) {
                var $col = jQuery(col),
                    text = $col.text();

                return text.replace(/"/g, '""'); // escape double quotes

            }).get().join(tmpColDelim);

        }).get().join(tmpRowDelim)
            .split(tmpRowDelim).join(rowDelim)
            .split(tmpColDelim).join(colDelim) + '"',

        // Data URI
        csvData = 'data:application/csv;charset=utf-8,' + encodeURIComponent(csv);

    jQuery(this)
        .attr({
            'download': filename,
            'href': csvData,
            'target': '_blank'
        });
}

var tableToExcel = (function () {
    var uri = 'data:application/vnd.ms-excel;base64,', template = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40"><head><!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet><x:Name>{worksheet}</x:Name><x:WorksheetOptions><x:DisplayGridlines/></x:WorksheetOptions></x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]--></head><body><table>{table}</table></body></html>', base64 = function (s) {
        return window.btoa(unescape(encodeURIComponent(s)));
    },
        format = function (s, c) {
            return s.replace(/{(\w+)}/g, function (m, p) { return c[p]; });
        };
    return function (table, name) {
        if (!table.nodeType) {
            table = document.getElementById(table);
        }
        var ctx =
            {
                worksheet: name || 'Worksheet',
                table: table.innerHTML
            };
        window.location.href = uri + base64(format(template, ctx));
    };
})();


function printReportData(id) {
    

    var stylStr = '<link href="~/bootstrap/css/bootstrap.min.css" rel="stylesheet" type="text/css" /><style type="text/css">.newTable {width: 100%; color: #333;font-family: "Segoe UI",Verdana,Helvetica,Sans-Serif;padding: 0.25em 2em 0.25em 0em;}body {color: #333;font-size: 0.85em;font-family: "Segoe UI",Verdana,Helvetica,Sans-Serif;}'
        + ' .newTable th {width: auto; text-align: left;font-size: 10px;color: #008000;}.newTable tr {color: black;}fieldset {margin: 0px;padding: 0px;border: 1px solid #808080;border-radius: 3px;}.allcontent {margin-left: auto;margin-right: auto;width: 100%;height: auto;min-height: 60%;top: 30%;}'
        + '.tr2{ font-size: 10pt;background-color:green;color:#f9f9f9;}.newTable td {width: auto; text-align: left;font-size: 10px;}.customlegend22 {width: 100%;position: relative;font-weight: bold;font-size: 7pt;padding: 7px 0px 6px 7px;background-color: #008000;color: #F9F9F9;}html {background-color: #E2E2E2;margin: 0px;padding: 0px;}*, *:before, *:after {box-sizing: border-box;}</style> ';

    var xxt = '<script type="text/javascript"> $(document).ready(function (){$("#" + id2).remove();});</script>';

    $('<div id= "ftx" style="width:100%"></div>');

    var winpops = window.open('', "Transaction Voucher", "fullscreen=no,toolbar=no,status=yes, " +
        "menubar=no,scrollbars=yes,resizable=yes,directories=yes,location=no, " +
        "width=1100,height=500,left=100,top=100,screenX=100,screenY=100");
    winpops.document.write(stylStr + jQuery('#' + id).html());

    winpops.print();
    
}
function showColumnsDDL(ele, dataTable, modelName) {

    var ddl = "";

    jQuery("#" + ele).empty();
    jQuery.getJSON('/Report/getTableColumn/', { tbl: dataTable, m: modelName }, function (data) {

     

        jQuery("#" + ele).append("<option value=''>--Select --</option>");
        jQuery.each(data, function (index, opt) {

            var f = []; f = opt.split(",");

            jQuery("#" + ele).append("<option value='" + f[1] + "'>" + f[0] + "</option>");
        });




    })
}
function ReportColumnsDDL1(ele, dataTable) {

    var ddl = "";
   
    jQuery("#" + ele).empty();
    jQuery.getJSON('/Report/getTableColumn/', { tbl: dataTable }, function (data) {



        jQuery("#" + ele).append("<option value=''>--Select --</option>");
        jQuery.each(data, function (index, opt) {

         //   var f = []; f = opt.split(",");

            jQuery("#" + ele).append("<option value='" + opt + "'>" + opt + "</option>");
        });




    })
}

function showColumns(modelName,dataTable) {
    var ddl = "";
    jQuery.getJSON('/Report/getTableColumn/', { tbl: dataTable,m:modelName }, function (data) {

        // Populate table from Json data returned from server.
        //  alert(data.length);
        ddl += "<table><tr><td></td><td>Field</td><td>Alias</td></tr>";
        var i = 1;
        jQuery.each(data, function (index, opt) {
            //  for (var i = 1; i <= data.length - 1; i++) {

            var d = []; d = opt.split(",");
           
            if (d[0].indexOf("Date") > -1) {
                //  alert(data[i]);
                ddl += "<tr>"

                ddl += " <td><input type='checkbox'  class='chk'   id='chk-" + i + "' ></input></td>"
                ddl += "<td><input type='text'  readonly ='readonly' class='txtFieldID'  id='txtFieldID" + i + "' value='outer." + d[1] + "' ></input></td>"
                ddl += "<td><input type='text'  readonly ='readonly' class='txtFieldName' id='txtFieldName" + i + "' value=' As " + d[0] + "'></input></td>"

                ddl += "</tr>"

            } else {


                ddl += "<tr>"

                ddl += " <td><input type='checkbox'  class='chk'   id='chk-" + i + "' ></input></td>"
                ddl += "<td><input type='text' class='txtFieldID'  id='txtFieldID" + i + "' value='outer." + d[1] + "' ></input></td>"
                ddl += "<td><input type='text'  class='txtFieldName' id='txtFieldName" + i + "' value=' As " + d[0] + "'></input></td>"

                ddl += "</tr>"



            }
            i++;
            //if (i == data.length - 1) {
            //    //  alert("hello");
            //    ddl += "<tr>"

            //    ddl += " <td><input type='checkbox'  class='chk'   id='chk-" + i + 1 + "' ></input></td>"
            //    ddl += "<td><input type='text' class='txtFieldID'  id='txtFieldID" + i + 1 + "' value='inner.Name' ></input></td>"
            //    ddl += "<td><input type='text'  class='txtFieldName' id='txtFieldName" + i + 1 + "' value=' As Name'></input></td>"

            //    ddl += "</tr>"

            //}
      //  }
      });
        ddl += "</table>";
      //  jQuery("#hdCount").val(data.length);
        //alert(data[i]); 
         alert(ddl);
       // $.prompt(ddl, { buttons: { Submit: 0 }, submit: addFieldsList });
       // showPrompt(ddl, addFieldsList);
        // $.blockUI(ddl, { buttons: { Submit: 0 }, submit: addFieldsList });
    })





    //jQuery.colorbox({ iframe: true, innerWidth: 700, innerHeight: 550, href: url });
}

function showPrompt(s, a) {
    
    $.prompt(s, { buttons: { Submit: 0 }, submit: a });


}




function PopulateReportTable(tbl,colData, rowData, pageNum, table, colArrayReport = [], rowArrayReport = [], sortArrayReport = [], header = true) {
    var rowsPerPage = 100;
    var pages;
    var i;
    var pager = '';
    var startIndex;
    var endIndex;
    var row;
    var chk = 0;

   
    jQuery(table +" tr ").remove();
   // jQuery(table + ' tr:gt(1)').remove();
   
    var tabl = " <thead  class='bg-blue-tdhead'> <tr style='background:#e4e4e4'>";



    if (colArrayReport != null && header == true) {

        for (var t = 0; t <= colArrayReport.length - 1; t++) {


            if (sortArrayReport != null) {
                for (var p = 0; p <= sortArray.length - 1; p++) {
                    if (sortArrayReport[p] == colArrayReport[t]) {
                        
                        tabl += '<th><a id= "lnkID" href= "#" >' + sortArrayReport[p] + '</a></th>';
                        //break;
                    } else {

                        tabl += "<th data-field='" + colArrayReport[t] +"' >" + colArrayReport[t] + "</th>" 
                    }
                }
            }
            else {

                tabl += "<th data-field='" + colArrayReport[t] + "' >" + colArrayReport[t] + "</th>" 

            }


        }
        tabl += "</tr></thead>";

        jQuery(table).append(tabl);



    } else {
        
        var keys = [];
        for (var key in colData[0]) {
           
            if (colData[0].hasOwnProperty(key)) {
                if (key.indexOf("Id") > -1 || key == "ID") {
                   
                    tabl += '';
                } else {
                                      

                    tabl += "<th id='cell"+key+"'>" + key + "</th>"
                }
               
            }
        }
        tabl += "</tr></thead>";
      
        jQuery(table).append(tabl);

    }
   

    if (rowData != null) {
       
        // Populate table with data in the current page.
        startIndex = (pageNum - 1) * rowsPerPage;
        endIndex = pageNum * rowsPerPage > rowData.length ?
            rowData.length - 1 : pageNum * rowsPerPage - 1;
        var colNames = getColNames(colData);
        var FullName = "";
        var colModelsArray = [];

        row = "<tbody>";
        
        for (i = startIndex; i <= endIndex; i++) {

            row += '<tr>';
           
            var o = rowData[i];
            
            // alert(o);
            //  var o = arrData[i];
            // Begin when row array is not null
            if (rowArrayReport != null) {
              
                var m = 0;
                var counter = rowArrayReport.length - 1;
              

                for (var key in o) {

                   


                    // for (var m = 0; m <= rowArray.length - 1; m++) {

                    if (o.hasOwnProperty(key)) {
                        //    alert(rowArray[m] + " -> " + o[rowArray[m]])

                        if (rowArrayReport[m].indexOf("Id") > -1 || rowArrayReport[m] === "id" || rowArrayReport[m] === "ID") {

                            //  if (chk == 1) {

                            row += '<td><input id="chk' + o[rowArrayReport[m]] + '" type="checkbox" class="del"  value="' + o[rowArrayReport[m]] + '"/></td>';

                            //  }

                        }

                        else if (editFlag == true && rowArrayReport[m] == field) {
                            // alert(parseJsonDate(o[key]));

                            row += '<td><a  id="' + o["Id"] + '"  onclick="myJsFunc(this,innerWidth,innerHeight);" rel="' + editURL + o["id"] + '" href="#">' + o[rowArrayReport[m]] + '</a></td>';

                        }
                        else if (rowArrayReport[m].indexOf("Date") > -1 || rowArrayReport[m].indexOf("date") > -1) {
                            
                            // alert(parseJsonDate(o[key]));

                            row += '<td>' + parseJsonDate(o[rowArrayReport[m]]) + '</td>';

                        }

                        else if (rowArrayReport[m].indexOf("Fee") > -1 || rowArrayReport[m].indexOf("Amt") > -1) {

                            row += '<td>' + formatNumber(o[rowArrayReport[m]]) + '</td>';
                        }
                        else {
                           
                            row += '<td>' + o[rowArrayReport[m]] + '</td>';
                        }


                    }
                    // }
                    if (m < counter) {
                        m++;
                    }
                    else { break; }





                }
            }
            // End when row array is not null
            else {
               
            var o = rowData[i];
              
                //Begin when rowArray is null
                for (var key in o) {
                   

                    if (o.hasOwnProperty(key)) {

                      


                        if (key.indexOf("Id") > -1 || key === "id" || key === "ID" ) {
                            // alert(parseJsonDate(o[key]));
                            row += '';
                        }

                        // alert(key + " -> " + o[key]);
                        else if (key.indexOf("CreatedOn") > -1 || key.indexOf("UpdatedOn") > -1 || key.indexOf("date") > -1 || key.indexOf("Date") > -1){

                            row += '<td>' + parseJsonDate(o[key]) + '</td>';
                        }

                        else if (key.indexOf("Fee") > -1 || key.indexOf("Amt") > -1) {

                            row += '<td>' + formatNumber(o[key]) + '</td>';
                        }

                        //else if (key.indexOf("Category") > -1 ) {
                        //    row += '<td>' + o[key] + '</td>';
                        //}
                        //else if (key.indexOf("Sub Category") > -1 ) {

                        //    row += '<td>' + o[key] + '</td>';
                        //}

                        //else if (key.indexOf("Status") > -1) {

                        //    row += '<td>' + o[key] + '</td>';
                        //}

                        //else if (key.indexOf("Sample Recieved") > -1 || key.indexOf("Project Manager") > -1 || key.indexOf("Client Name") > -1) {
                           
                        //    row += '<td>' + o[key] + '</td>';
                        //}
                        else {
                            //  alert(key);
                          
                            row += '<td>' + o[key] + '</td>';
                        }


                    }





                }
                //End when rowArray is null 
            }






            row += '</tr>';

            
        }

    }
   
    jQuery(table).append(row);
    jQuery(table).append("</tbody>");
    // Show pager row if there is more than one page
    pages = Math.floor(rowData.length / rowsPerPage);
    if (pages < rowData.length / rowsPerPage) {
        pages += 1;
    }
    if (pages > 1) {
        for (i = 0; i < pages; i++) {
            if (i == pageNum - 1) {
                pager += '<li class="active"><a href="#" >' + (i + 1) + '</a></li>';
            }
            else {
                pager += '<li><a href="#" >' + (i + 1) + '</a></li>'
            }
        }


        //  pager = '<tr><td colspan="9" class="pagerRow">' +
        //  pager + '</td></tr>';
        // $('#tblProducts').append(pager);
        jQuery('#pager').html(pager);

        // Pager link event handler
        //  $('#tblProducts tr td.pagerRow a').click(function (e) {
        jQuery('#pager li a').click(function (e) {
            e.preventDefault();
            var pNum = parseInt(jQuery(this).text());

            // PopulateTable(tableData, rowData, pNum);
            //  PopulateTable(tableData, rowData, pNum);
            PopulateReportTable(tbl,tableData, rowData, pNum, table, colArrayReport, rowArrayReport, sortArrayReport, false);
        });

        // Pager link event handler

    }

}



function getUserInfo(tbl,i,fieldName,fieldValue) {
    //line added for the var that will have the result
    var s = "#" + fieldName + i;

 //   var result = false;
    jQuery.ajax({
        url: '/Report/getValByTable/',
        data: ({ tbl: tbl, fieldName: fieldName, fieldValue: fieldValue}),
        type: "POST",
        contentType: "application/json; charset=utf-8",
        //line added to get ajax response in sync
       // async: false,
        success: function (data) {
            //line added to save ajax response in var result
          
          
            jQuery(s).text(data);
        },
        error: function (xhr, ajaxOptions) {
         //   alert(xhr.status);
            // alert("Error with AJAX callback");
        }
    });
    //line added to return ajax response
  //  return result;
}


//************************END REPORT FUNCTIONS**********************************************************************************



//***************GLOBAL FUNCTIONS**********************************************************************************************

function getXMLHTTP() { //fuction to return the xml http object

    var xmlhttp = false;
    try {
        xmlhttp = new XMLHttpRequest();
    }
    catch (e) {
        try {
            xmlhttp = new ActiveXObject("Microsoft.XMLHTTP");

        }
        catch (e) {
            try {
                xmlhttp = new ActiveXObject("Msxml2.XMLHTTP");
            }
            catch (e1) {
                xmlhttp = false;
            }
        }
    }

    return xmlhttp;
}






function ddl(ele, url, tbl, fld, criteria) {
   
    jQuery("#" + ele).empty();
    jQuery("#" + ele).append("<option value='0'>--Select --</option>");

    jQuery.getJSON(url, { tbl: tbl, fldName: fld, criteria: criteria}, function (data) {

        // Populate table from Json data returned from server. 
        jQuery("#" + ele).empty();
        jQuery("#" + ele).append("<option value='0'>--Select --</option>");
        
        jQuery.each(data, function (index, opt) {
            if (tbl == "") { 
            jQuery("#" + ele).append("<option value='" + opt[fld] + "'>" + opt[fld] + "</option>");

            }
            else {


                jQuery("#" + ele).append("<option value='" + opt + "'>" + opt + "</option>");

            }

        });
        
    }).fail(function (jqXHR, textStatus, errorThrown) {
        // Ajax fail callback function.
        alert(errorThrown);
    });
   
}


function ddlById(ele, url, tbl, fld, criteria,sel) {

    jQuery("#" + ele).empty();
    jQuery("#" + ele).append("<option value='0'>--Select --</option>");

    jQuery.getJSON(url, { tbl: tbl, fldName: fld, criteria: criteria }, function (data) {

        // Populate table from Json data returned from server. 
        jQuery("#" + ele).empty();
        jQuery("#" + ele).append("<option value='0'>--Select --</option>");

        jQuery.each(data, function (index, opt) {
            if (tbl == "") {
                if (sel == opt[fld]) { var s = 'selected = selected' }
                jQuery("#" + ele).append("<option value='" + opt[fld] + "'" + s + " >" + opt[fld] + "</option>");

            }
            else {
                if (sel == opt) { var s='selected = selected'}
                
                jQuery("#" + ele).append("<option value='" + opt + "'" + s +" >" + opt + "</option>");

            }

        });

    }).fail(function (jqXHR, textStatus, errorThrown) {
        // Ajax fail callback function.
        alert(errorThrown);
    });

}

function getQuerystring(key, default_) {
    if (default_ == null) default_ = "";
    key = key.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
    var regex = new RegExp("[\\?&]" + key + "=([^&#]*)");
    var qs = regex.exec(window.location.href);
    if (qs == null)
        return default_;
    else
        return qs[1];
}



function parseJsonDate(json) {
    var date = "";

    if (json != null && json != '') {
    var dateString = json.substr(6);
    var currentTime = new Date(parseInt(dateString));
    var month = currentTime.getMonth() + 1;
    var day = currentTime.getDate();
    var year = currentTime.getFullYear();
    date = month + "/" + day + "/" + year;

    }
    return date;
}
function formatNumber(num) {
    return num.toString().replace(/(\d)(?=(\d{3})+(?!\d))/g, "$1,")
}
function parsePotentiallyGroupedFloat(stringValue) {
    stringValue = stringValue.trim();
    var result = stringValue.replace(/[^0-9]/g, '');
    if (/[,\.]\d{2}$/.test(stringValue)) {
        result = result.replace(/(\d{2})$/, '.$1');
    }
    return parseFloat(result);
}




function addApp(e) {

    var se = "";
    var count;
    var getProjectResult = new Array();
    var getProjectResult1 = new Array();
    //  e.style
    var r = $o("#" + e.id).attr("rel");


    var ddl = "";

    jQuery.getJSON("/App/addApp", true, function (data) {

        // Populate table from Json data returned from server.
        getProjectResult = data.split("|");

        //  alert(getResult);
        ddl += "<br/><h4>Select App for User </h4><br/>"
        ddl += "<select id='proddl'  multiple>"
        "<select id='ddl'  multiple>"
        for (count = 0; count < getProjectResult.length - 1; count++) {

            getProjectResult1 = getProjectResult[count].split(":");
            ddl += "<option value='" + getProjectResult1[0] + "'>" + getProjectResult1[1] + "</option>";


            //alert(idPrefix + f)
        }
        ddl += "<input type='hidden'  id='hdProject' value='" + r + "' />"
        //  alert(ddl);

        jQuery.prompt(ddl, { buttons: { Submit: 0 }, submit: getddl });


    }).fail(function (jqXHR, textStatus, errorThrown) {
        // Ajax fail callback function.
        alert(errorThrown);
    });


   

}

function getddl() {

    getMultipleSelectVals('proddl');
    //   alert(selectedValues);
}

function getMultipleSelectVals(id) {
    jQuery('#' + id + ' :selected').each(function (i, selected) {
        vals[i] = $o(selected).val();
        textvals[i] = $o(selected).text();


    });

    var dataString = "{"
    dataString += " 'pList': '" + vals + "',"
    dataString += " 'userID': '" + $o("#hdProject").val() + "'"
    dataString += "}";

   jQuery.ajax({
        type: "POST",
        url: "user.aspx/mapProjectToUser",
        data: dataString,
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: OnSuccess,
        failure: function (response) {
            alert(response.d);
        }
    });
    function OnSuccess(response) {
        jQuery("#tbl").load("userCall.aspx?random=" + Math.random() * 99999);
    }


}



function removeProject(e) {

    var j = e.id.split("_")


    var g = document.getElementById('ListProject_' + j[1]);
    var ID = g.options[g.selectedIndex].value;

    //   alert(ID);

    $o.ajax({
        url: "../ajaxCall_PPM/deltblbySQL.ashx",
        data: "table=tblProjectMap_PPM" + "&criteria= username='" + j[1] + "' and projectID='" + ID + "'",
        type: "GET",
        success: function (res) {
            $o("#tbl").load("userCall.aspx?random=" + Math.random() * 99999);

        }
    });

}


function getMultipleSelection(elementName, array) {
    var selected = new Array();
    var mySelect = document.getElementById(elementName);
    for (j = 0; j < mySelect.options.length; j++) {
        if (mySelect.options[j].selected) {
            selected.push(mySelect.options[j].value);
        }
    }
    if (array != 'true') return selected.toString();
    else return selected;


}
function clear_form_elements(ele) {
    jQuery(ele).find(':input').each(function () {
        switch (this.type) {
            case 'password':
            case 'password':
            case 'select-multiple':
            case 'select-one':
            case 'text':
            case 'textarea':
               jQuery(this).val('');
                break;
            case 'checkbox':
                break;
            case 'checkbox':

                this.checked = false;
        }
    });

}



function validateTime(t) {
    var time = document.getElementById(t).value;
    //alert(time);
    var re = /^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$/;


    if (re.test(time)) {
        //alert(re.test(time));
        document.getElementById(t).innerHTML = "Time is valid";
    } else {
        document.getElementById("result").innerHTML = "Time is invalid";
    }

}


   
function exportTableToCSV($table, filename) {
    var $headers = $table.find('tr:has(th)')
        , $rows = $table.find('tr:has(td)')
        // Temporary delimiter characters unlikely to be typed by keyboard
        // This is to avoid accidentally splitting the actual contents
        , tmpColDelim = String.fromCharCode(11) // vertical tab character
        , tmpRowDelim = String.fromCharCode(0) // null character
        // actual delimiter characters for CSV format
        , colDelim = '","'
        , rowDelim = '"\r\n"';
    // Grab text from table into CSV formatted string
    var csv = '"';
    csv += formatRows($headers.map(grabRow));
    csv += rowDelim;
    csv += formatRows($rows.map(grabRow)) + '"';
    // Data URI
    var csvData = 'data:application/csv;charset=utf-8,' + encodeURIComponent(csv);
    $(this)
        .attr({
            'download': filename
            , 'href': csvData
            //,'target' : '_blank' //if you want it to open in a new window
        });
    //------------------------------------------------------------
    // Helper Functions 
    //------------------------------------------------------------
    // Format the output so it has the appropriate delimiters
    function formatRows(rows) {
        return rows.get().join(tmpRowDelim)
            .split(tmpRowDelim).join(rowDelim)
            .split(tmpColDelim).join(colDelim);
    }
    // Grab and format a row from the table
    function grabRow(i, row) {

        var $row = $(row);
        //for some reason $cols = $row.find('td') || $row.find('th') won't work...
        var $cols = $row.find('td');
        if (!$cols.length) $cols = $row.find('th');
        return $cols.map(grabCol)
            .get().join(tmpColDelim);
    }
    // Grab and format a column from the table 
    function grabCol(j, col) {
        var $col = $(col),
            $text = $col.text();
        return $text.replace('"', '""'); // escape double quotes
    }
}



function addRow(e) {

    var mytable = document.getElementById(e);


    var rowCount = mytable.rows.length;
    var nextIndex = mytable.rows.length;

   

    var nRow = mytable.insertRow(rowCount);
    nRow.style.backgroundColor = "#eeeeee";
    alert(rowCount);
    nextIndex = nextIndex + 1;

    //





    var nCell0 = nRow.insertCell()
    // nCell0.style.display = "none"
    nCell0.innerText = nextIndex - 1


    var nCell1 = nRow.insertCell()
    nCell1.style.textAlign = "center"
    nCell1.style.verticalAlign = "middle"
    var htmlLine = "<input type=text name=" + "clientSample" + nextIndex
        + " id=" + "clientSample" + nextIndex + " onblur=" + "javascript:addRow2(this.parentNode.parentNode.rowIndex,this.value,'sample');"
        + " />"


    nCell1.innerHTML = htmlLine

    var nCell21 = nRow.insertCell()
    nCell21.style.verticalAlign = "middle"
    var htmlLine = "<input type=text name=" + "depth" + nextIndex
        + " id=" + "depth" + nextIndex
        + " />"
    nCell21.innerHTML = htmlLine



    var nCell2 = nRow.insertCell()
    nCell2.style.verticalAlign = "middle"
    var htmlLine = "<input type=text name=" + "paramdate" + nextIndex
        + " id=" + "paramdate" + nextIndex
        + "  class='datepicker'/>"
    nCell2.innerHTML = htmlLine



    var nCell3 = nRow.insertCell()
    nCell2.style.verticalAlign = "middle"
    var htmlLine = "<input type=text name=" + "sampleType" + nextIndex
        + " id=" + "sampleType" + nextIndex + "   style='width:80px'/>"

    nCell3.innerHTML = htmlLine

    //This will be dynamically generated upon click,onblur events

    for (count = 0; count < 10; count++) {

        var nCell8 = nRow.insertCell()
        nCell8.style.verticalAlign = "middle"

        var htmlLine = "<select name=" + "ParamCode_" + count + "_" + nextIndex + " id=" + "ParamCode_" + count + "_" + nextIndex + "  class='paramCode'/></select>"

        nCell8.innerHTML = htmlLine


    }

    //





    var nCell4 = nRow.insertCell()
    nCell4.style.verticalAlign = "middle"
    var htmlLine = "<input type=text name=" + "otherParamCode" + nextIndex
        + " id=" + "otherParamCode" + nextIndex + "   style='width:80px'/>"

    nCell4.innerHTML = htmlLine


    var nCell5 = nRow.insertCell()
    nCell5.style.verticalAlign = "middle"
    var htmlLine = "&nbsp;<input type=text name=" + "sampleCond" + nextIndex
        + " id=" + "sampleCond" + nextIndex
        + " style='width:100px; height:36px'/>"
    nCell5.innerHTML = htmlLine




    var nCell6 = nRow.insertCell()
    nCell6.style.verticalAlign = "middle"
    var htmlLine = "<input type=text name=" + "labMethod" + nextIndex
        + " id=" + "labMethod" + nextIndex
        + " />"
    nCell6.innerHTML = htmlLine


    var nCell7 = nRow.insertCell()
    nCell7.style.verticalAlign = "middle"

    var htmlLine = "<input type=text name=" + "comment" + nextIndex
        + " id=" + "comment" + nextIndex
        + " style='width:100px; height:36px'/>"
    nCell7.innerHTML = htmlLine




}


//Format currency
function CurrencyFormatted(nbr) {
    if (nbr == 0)
        return "0.00";
    if (nbr > 0) {
        var nbrChr = (nbr + 0.005).toString();
    } else {
        nbrChr = (nbr - 0.005).toString();
    }
    var p = nbrChr.indexOf(".");
    if (p == -1) {
        nbrChr += ".00";
    } else {
        if (p == nbrChr.length - 2) {
            nbrChr += "0";
        } else {
            nbrChr = nbrChr.substr(0, p + 3);
        }
    }
    if (nbrChr == "-0.00") {
        nbrChr = "0.00"
    }

    if (nbrChr.length > 6) {
        var p = nbrChr.indexOf(".")
        var dec = nbrChr.substr(p)
        var whole = nbrChr.substring(0, p)
        var l = whole.length
        var chr3Ary = new Array()
        var i = 0
        while (l > 3) {
            l = l - 3
            chr3Ary[i] = whole.substr(l, 3)
            i += 1
        }
        chr3Ary[i] = whole.substr(0, l)

        nbrChr = ""
        for (var n = i; n >= 0; n--) {
            nbrChr += chr3Ary[n]
            if (n > 0) {
                nbrChr += ","
            }
        }
        nbrChr = nbrChr + dec
    }

    return nbrChr;
}

function CommaFormatted(amount) {
    var delimiter = ","; // replace comma if desired
    var a = amount.split('.', 2)
    var d = a[1];
    var i = parseInt(a[0]);
    if (isNaN(i)) { return ''; }
    var minus = '';
    if (i < 0) { minus = '-'; }
    i = Math.abs(i);
    var n = new String(i);
    var a = [];
    while (n.length > 3) {
        var nn = n.substr(n.length - 3);
        a.unshift(nn);
        n = n.substr(0, n.length - 3);
    }
    if (n.length > 0) { a.unshift(n); }
    n = a.join(delimiter);
    if (d.length < 1) { amount = n; }
    else { amount = n + '.' + d; }
    amount = minus + amount;
    return amount;
}


// convert text to number
function toNumber(txt) {
    if (!txt)
        return 0;
    var p = txt.indexOf(",");
    while (p > -1) {
        txt = txt.substr(0, p) + txt.substr(p + 1);
        p = txt.indexOf(",", p);
    }
    return parseFloat(txt);
}


// convert float number to character
function toChar(nbr) {
    if (nbr == 0)
        return "0.00";
    if (nbr > 0) {
        var nbrChr = (nbr + 0.005).toString();
    } else {
        nbrChr = (nbr - 0.005).toString();
    }
    var p = nbrChr.indexOf(".");
    if (p == -1) {
        nbrChr += ".00";
    } else {
        if (p == nbrChr.length - 2) {
            nbrChr += "0";
        } else {
            nbrChr = nbrChr.substr(0, p + 3);
        }
    }
    if (nbrChr == "-0.00") {
        nbrChr = "0.00"
    }

    if (nbrChr.length > 6) {
        var p = nbrChr.indexOf(".")
        var dec = nbrChr.substr(p)
        var whole = nbrChr.substring(0, p)
        var l = whole.length
        var chr3Ary = new Array()
        var i = 0
        while (l > 3) {
            l = l - 3
            chr3Ary[i] = whole.substr(l, 3)
            i += 1
        }
        chr3Ary[i] = whole.substr(0, l)

        nbrChr = ""
        for (var n = i; n >= 0; n--) {
            nbrChr += chr3Ary[n]
            if (n > 0) {
                nbrChr += ","
            }
        }
        nbrChr = nbrChr + dec
    }

    return nbrChr;
}

// express amount in words
function toWords(amt, currency) {
    if (!amt) {
        return ""
    }
    if (!currency) {
        var currency = "Nigeria Naira"
    }

    var nbrAry = new Array("zero",
        "one",
        "two",
        "three",
        "four",
        "five",
        "six",
        "seven",
        "eight",
        "nine",
        "ten",
        "eleven",
        "twelve",
        "thirteen",
        "fourteen",
        "fifteen",
        "sixteen",
        "seventeen",
        "eighteen",
        "nineteen",
        "twenty")
    nbrAry[30] = "thirty"
    nbrAry[40] = "forty"
    nbrAry[50] = "fifty"
    nbrAry[60] = "sixty"
    nbrAry[70] = "seventy"
    nbrAry[80] = "eighty"
    nbrAry[90] = "ninety"
    var bNbrAry = new Array("trillion",
        "billion",
        "million",
        "thousand",
        "")

    if (amt < 0) {
        var isDebit = true
        amt = amt * -1
    } else {
        isDebit = false
    }
    var amt = amt.toString()
    var dec = ""
    var p = amt.indexOf(".")
    if (p > -1) {
        dec = amt.substr(p + 1)
        amt = toNumber(amt.substring(0, p)).toString()
    }
    if (dec.length == 1) {
        dec += "0"
    }
    if (dec.length > 2) {
        dec = dec.substr(0, 2)
    }
    while (amt.length < 15) {
        amt = "0" + amt
    }

    var inWords = ""
    var n = -1
    for (var p = 0; p < 15; p += 3) {
        n += 1
        if (amt.substr(p, 3) == "000") {
            continue
        }
        if (inWords != "") {
            inWords += ", "
        }
        var hDigit = amt.charAt(p)
        var tDigits = amt.substr(p + 1, 2)
        if (hDigit != "0") {
            inWords = inWords + nbrAry[hDigit] + " hundred"
            if (tDigits != "00") {
                inWords += " and "
            }
        }
        if (tDigits != "00") {
            if (nbrAry[parseInt(tDigits, 10)] != null) {
                inWords += nbrAry[parseInt(tDigits, 10)]
            } else {
                var tDigit = parseInt(tDigits.charAt(0), 10)
                var uDigit = parseInt(tDigits.charAt(1), 10)
                inWords += nbrAry[tDigit * 10] + "-" + nbrAry[uDigit]
            }
        }
        inWords += " " + bNbrAry[n]
    }
    if (dec != "" && dec != "00") {
        inWords += " " + dec + "/100"
    }
    inWords += " " + currency
    if (isDebit) {
        inWords += " (debit)"
    }
    return inWords.charAt(0).toUpperCase() + inWords.substr(1)
}



function PrintJsPDF(htmlElement,exportFileName) {
   
    var doc = new jsPDF();
    var elementHTML = $('#' + htmlElement).html();
    alert(elementHTML);
    var specialElementHandlers = {
        '#elementH': function (element, renderer) {
            return true;
        }
    };
    doc.fromHTML(elementHTML, 15, 15, {
        'width': 170,
        'elementHandlers': specialElementHandlers
    });

    // Save the PDF
    doc.save(exportFileName);

    


    //var pdf = new jsPDF('p', 'pt', 'letter');
    //var options = {
    //    background: '#fff' //background is transparent if you don't set it, which turns it black for some reason.
    //};
    //pdf.addHTML($('#' + htmlElement)[0], options, function () {
    //    pdf.save(exportFileName);
    //});





}

function createPDF(exportFileName) {
    getCanvas().then(function (canvas) {
        var
            img = canvas.toDataURL("image/png"),
            doc = new jsPDF({
                unit: 'px',
                format: 'a4'
            });
        alert('hello');
        doc.addImage(img, 'JPEG', 20, 20);
        doc.save(exportFileName);
        form.width(cache_width);
    });
}

// create canvas object
function getCanvas() {
    form.width((a4[0] * 1.33333) - 80).css('max-width', 'none');
    return html2canvas(form, {
        imageTimeout: 2000,
        removeContainer: true
    });
}

function generatePDF(htmlElement, exportFileName = null) {
   
    var pdf = new jsPDF('l', 'pt', 'a4');
    pdf.setFontSize(18);
    pdf.fromHTML(document.getElementById(htmlElement),
        margins.left, // x coord
        margins.top,
        {
            // y coord
            width: margins.width// max width of content on PDF
        }, function (dispose) {
            headerFooterFormatting(pdf, pdf.internal.getNumberOfPages());
        },
        margins);

   

    //var iframe = document.createElement('iframe');
    //iframe.setAttribute('style', 'position:absolute;right:0; top:0; bottom:0; height:100%; width:650px; padding:20px;');
    //document.body.appendChild(iframe);

    //iframe.src = pdf.output('datauristring');
    
    pdf.save(exportFileName);
};

function headerFooterFormatting(doc, totalPages) {
    for (var i = totalPages; i >= 1; i--) {
        doc.setPage(i);
        //header
        header(doc);

        footer(doc, i, totalPages);
        doc.page++;
    }
};

function header(doc) {
    doc.setFontSize(30);
    doc.setTextColor(40);
    doc.setFontStyle('normal');

    //if (base64Img) {
    //    doc.addImage(base64Img, 'JPEG', margins.left, 10, 40, 40);
    //}

    doc.text("Report Header Template", margins.left + 50, 40);
    doc.setLineCap(2);
    doc.line(3, 70, margins.width + 43, 70); // horizontal line
};


function imgToBase64(url, callback, imgVariable) {

    if (!window.FileReader) {
        callback(null);
        return;
    }
    var xhr = new XMLHttpRequest();
    xhr.responseType = 'blob';
    xhr.onload = function () {
        var reader = new FileReader();
        reader.onloadend = function () {
            imgVariable = reader.result.replace('text/xml', 'image/jpeg');
            callback(imgVariable);
        };
        reader.readAsDataURL(xhr.response);
    };
    xhr.open('GET', url);
    xhr.send();
};

function footer(doc, pageNumber, totalPages) {

    var str = "Page " + pageNumber + " of " + totalPages

    doc.setFontSize(10);
    doc.text(str, margins.left, doc.internal.pageSize.height - 20);

};


function printToPDF(htmlElement,exportFileName) {
  
   
    var printableArea = document.getElementById(htmlElement);

    html2canvas(printableArea, {
        useCORS: true,
        onrendered: function (canvas) {

            var pdf = new jsPDF('l', 'pt', 'letter');

            var pageHeight = 980;
            var pageWidth = 900;
            for (var i = 0; i <= printableArea.clientHeight / pageHeight; i++) {
                var srcImg = canvas;
                var sX = 0;
                var sY = pageHeight * i; // start 1 pageHeight down for every new page
                var sWidth = pageWidth;
                var sHeight = pageHeight;
                var dX = 0;
                var dY = 0;
                var dWidth = pageWidth;
                var dHeight = pageHeight;

                window.onePageCanvas = document.createElement("canvas");
                onePageCanvas.setAttribute('width', pageWidth);
                onePageCanvas.setAttribute('height', pageHeight);
                var ctx = onePageCanvas.getContext('2d');
                ctx.drawImage(srcImg, sX, sY, sWidth, sHeight, dX, dY, dWidth, dHeight);

                var canvasDataURL = onePageCanvas.toDataURL("image/png", 1.0);
                var width = onePageCanvas.width;
                var height = onePageCanvas.clientHeight;

                if (i > 0) // if we're on anything other than the first page, add another page
                    pdf.addPage(612, 791); // 8.5" x 11" in pts (inches*72)

                pdf.setPage(i + 1); // now we declare that we're working on that page
               
                pdf.addImage(canvasDataURL, 'PNG', 20, 40, (width * .62), (height * .62)); // add content to the page

            }
            pdf.save(exportFileName);
        }
    });
}

//*****************************END GLOBAL FUNCTIONS***********************************************************