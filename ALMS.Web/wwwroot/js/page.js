var ModelName = 'ALMS.Web.Models.Entities.';










function addRow(e) {

    var mytable = document.getElementById(e);


    var rowCount = mytable.rows.length;
    var nextIndex = mytable.rows.length;

 //   document.getElementById('hdCount').value = rowCount;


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


// ADD SUBSEQUENT TABLE ROWS


function addRow2(index, myvalue, mytable) {
    var mytable = document.getElementById(mytable);

    var rowCount = mytable.rows.length;
    var nextIndex = mytable.rows.length;

    index = index + 1;
    // alert(index);
    //               alert(rowCount);
    //rowCount=rowCount-1;
    if (index == rowCount) {
        //rowCount=rowCount+1;

        //   document.getElementById('hdCount').value = rowCount;
        var nextIndex = mytable.rows.length;

        nextIndex = nextIndex + 1;
        var nRow = mytable.insertRow(rowCount)
        nRow.style.backgroundColor = "#eeeeee";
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
            + "  class='datepicker1'/>"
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



        $('.paramCode').each(function () {
            setVirtualddl(this.id);
        });

        var $j = jQuery.noConflict();

        jQuery('.datepicker1').live('focus', function () {
            jQuery('.datepicker1').datepicker({
                format: "mm/dd/yyyy"
            });
        });
    }


}

function showColumnsDDL(ele,txt,val) {
   

    jQuery.getJSON('/Setting/GetGlobalVariablesById', { criteria:'Parameter' }, function (data) {

        // alert(data);

        jQuery("#" + ele).append("<option value=''>--Select --</option>");
        jQuery.each(data, function (index, opt) {

            jQuery("#" + ele).append("<option value='" + opt[val] + "'>" + opt[txt] + "</option>");
        });




    })

}
function ReportColumnsDDL(ele, dataTable) {

    var ddl = "";
   
    jQuery("#" + ele).empty();
    jQuery.getJSON('/Report/GetTableColumnName/', { tbl: dataTable }, function (data) {



        jQuery("#" + ele).append("<option value=''>--Select --</option>");
        jQuery.each(data, function (index, opt) {

            //   var f = []; f = opt.split(",");

            jQuery("#" + ele).append("<option value='" + opt + "'>" + opt + "</option>");
        });




    })
}
function ddlGlobalbyID(ddl, tbl, field, id, value, flag) {

    var se = "";
    var count;
    var getResult = new Array();
    var getResult1 = new Array();


    //  try {

    var el = document.getElementById(ddl);
    //alert(el.options.length);
    el.options.length = 0;
    //alert(el.options.length);

    while (el.options.length > 0) {
        el.options[0] = null;
    }



    if (flag == undefined) {
        strEmail = "../ajaxCall/loadDDL1.ashx?tbl=" + tbl + "&field=" + field + "&id=" + id + "&value=" + value + "&random" + Math.random() * 99999;

    }
    else {
        strEmail = "../ajaxCall/loadDDL1.ashx?tbl=" + tbl + "&field=" + field + "&id=" + id + "&value=" + value + "&flag=" + flag + "&random" + Math.random() * 99999;


    }








    //send to generic handler
    //send to generic handler
    //alert(idPrefix+f)
    var req = getXMLHTTP();

    if (req) {

        req.onreadystatechange = function () {
            if (req.readyState == 4) {
                // only if "OK"
                if (req.status == 200) {
                    var getPerson = req.responseText;

                    getResult = getPerson.split("|");



                    getResult = getPerson.split("|");

                    for (count = 0; count < getResult.length - 1; count++) {

                        var opt = document.createElement("option");

                        getResult1 = getResult[count].split(":");
                        var opt = new Option(getResult1[0], getResult1[1]);
                        // alert(opt)  
                        document.getElementById(ddl).options.add(opt);
                        //                 



                    }







                } else {
                    alert("Network Congestion,Please try again.:\n" + req.responseText);
                }



            }
        }
        req.open("GET", strEmail, true);

        req.setRequestHeader("Content-type", "application/x-www-form-urlencoded");
        req.setRequestHeader("Content-lenght", "500");
        // req.setRequestHeader("IsLookup", "true");
        req.send(null);

    }

    //   }



    //  catch (err) {

}

function showColumns(modelName, dataTable) {
    var ddl = "";
    
    jQuery.getJSON('/Report/GetTableColumn/', { tbl: dataTable, m: modelName }, function (data) {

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
                ddl += "<td><input type='text'  readonly ='readonly' class='txtFieldID'  id='txtFieldID" + i + "' value='" + d[1] + "' ></input></td>"
                ddl += "<td><input type='text'  readonly ='readonly' class='txtFieldName' id='txtFieldName" + i + "' value=' As " + d[0] + "'></input></td>"

                ddl += "</tr>"

            } else {


                ddl += "<tr>"

                ddl += " <td><input type='checkbox'  class='chk'   id='chk-" + i + "' ></input></td>"
                ddl += "<td><input type='text' class='txtFieldID'  id='txtFieldID" + i + "' value='" + d[1] + "' ></input></td>"
                ddl += "<td><input type='text'  class='txtFieldName' id='txtFieldName" + i + "' value=' As " + d[0] + "'></input></td>"

                ddl += "</tr>"



            }
            i++;
           
        });
        ddl += "</table>";
      
       $.prompt(ddl, { buttons: { Submit: 0 }, submit: addFieldsList });
        // showPrompt(ddl, addFieldsList);
        // $.blockUI(ddl, { buttons: { Submit: 0 }, submit: addFieldsList });
    })





    //jQuery.colorbox({ iframe: true, innerWidth: 700, innerHeight: 550, href: url });
}

function showPrompt(s, a) {

    $.prompt(s, { buttons: { Submit: 0 }, submit: a });


}

function addFieldsList() {
    var fld = "";
    var cnt = jQuery("#hdCount").val();
    var id = "";
    var i = 0;
    var chkID = "";
    var numberChecked = jQuery('input:checkbox:checked').length
    jQuery("input.chk:checked").each(function () {

        i++;

        if (i < numberChecked) {
            fld += jQuery(this).closest("tr").find("input.txtFieldID").val() /*+ "" + jQuery(this).closest("tr").find("input.txtFieldName").val() */+ ",";

        } else if (i == numberChecked) {

            fld += jQuery(this).closest("tr").find("input.txtFieldID").val() /*+ "" + jQuery(this).closest("tr").find("input.txtFieldName").val()*/;


        }


        jQuery("#hdSQL").val(fld); jQuery("#txtSQL").val(fld);
       // jQuery("#txtSQL").show();


    })


    //loop thru the fieldlist and select if checkbox is checked.


}




