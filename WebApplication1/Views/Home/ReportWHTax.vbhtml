@Code
    Layout = "~/Views/Shared/Report.vbhtml"
    ViewData("Title") = "Report WH-Tax"
    Dim dbname = ViewBag.JobDatabase
    If Not Request.QueryString("DB") Is Nothing Then
        dbname = Request.QueryString("DB").ToString()
    End If

    Dim dbSource = ViewBag.AccDatabase
    If Not Request.QueryString("SRC") Is Nothing Then
        dbSource = Request.QueryString("SRC")
    End If

    Dim sqlW As String = ""
    Dim dateFrom = New Date(DateTime.Now.Year, Now.Month, 1)
    If Not Request.QueryString("DateFrom") Is Nothing Then
        dateFrom = Request.QueryString("DateFrom")
        sqlW &= String.Format(" AND DocDate>='{0}'", dateFrom)
    End If
    Dim dateTo = DateAdd("d",-1,DateAdd("m", 1, New Date(DateTime.Now.Year, Now.Month, 1)))
    If Not Request.QueryString("DateTo") Is Nothing Then
        dateTo = Request.QueryString("DateTo")
        sqlW &= String.Format(" AND DocDate<='{0}'", dateTo)
    End If
    Dim custCode = ""
    If Not Request.QueryString("Code") Is Nothing Then
        custCode = Request.QueryString("Code")
        If custCode <> "" Then
            custCode = "'" & custCode.Replace(",", "','") & "'"
            sqlW &= String.Format(" AND TaxNumber1 in({0})", custCode)
        End If
    End If
    Dim ftype = ""
    If Not Request.QueryString("Type") Is Nothing Then
        ftype = Request.QueryString("Type")
        If ftype > "0" Then
            sqlW &= String.Format(" AND FormType ={0}", ftype)
        End If
    End If
    Dim qry As String = ""
    If Not Request.QueryString("Query") Is Nothing Then
        qry = Request.QueryString("Query")
        sqlW &= String.Format(" AND (EXISTS(select 1 from Acc_WHTaxDetail where DocNo=a.DocNo and PayTaxDesc like '%{0}%')  OR TName3 like '%{0}%' OR DocNo like '%{0}%' OR FormTypeName like '%{0}%' OR TaxLawName like '%{0}%')", qry)
    End If
    Dim obj = New AccReport.CUtil(ViewBag.WebIP, dbSource)
    Dim sql = "SELECT a.* FROM (
  select *, 
  (case when FormType=4 then 'PND3' else
  (case when FormType=7 then 'PND53' else 
  (case when FormType=1 then 'PND1A' else
  (case when FormType=2 then 'PND1AS' else
  (case when FormType=3 then 'PND2' else
  (case when FormType=5 then 'PND2A' else
  (case when FormType=6 then 'PND3A' else 'N/A'
  end)  end)  end)  end)  end)  end) end) as FormTypeName,
  (case when TaxLawNo=1 then '3' else 
  (case when TaxLawNo=2 then '65' else 
  (case when TaxLawNo=3 then '69' else 
  (case when TaxLawNo=4 then '48' else 
  (case when TaxLawNo=5 then '50' else 'N/A' 
  end)  end)  end)  end)  end) as TaxLawName
  from Acc_WHTax
) a"
    Dim dh = obj.GetDataFromSQL(String.Format(sql & " WHERE CancelProve='' {0} ORDER BY DocNo", sqlW))
    Dim tb As New Data.DataTable
    Dim id As String = ""
End Code
<style>
    #reportArea {
        font-size: 10px;
    }

    td {
        padding-left: 2px;
    }
</style>
<div id="reportArea">
    <h2 onclick="ShowCliteria()"><u><u>WH-Tax Report</u></u></h2>
    <b>Date From : @Convert.ToDateTime(dateFrom).ToString("dd/MM/yyyy") To : @Convert.ToDateTime(dateTo).ToString("dd/MM/yyyy")</b>
    <div class="container-fluid" id="dvCliteria" style="display:none">
        <div class="row">
            <div class="col-sm-2">
                Date From:<br />
                <input type="date" id="txtDateFrom" value="@dateFrom.ToString("yyyy-MM-dd")" class="form-control" />
            </div>
            <div class="col-sm-2">
                Date To:<br />
                <input type="date" id="txtDateTo" value="@dateTo.ToString("yyyy-MM-dd")" class="form-control" />
            </div>
            <div class="col-sm-2">
                Type:
                <br />
                <select id="txtType" class="form-control dropdown">
                    <option value="">ALL</option>
                    <option value="1">PND1</option>
                    <option value="2">PND1A</option>
                    <option value="3">PND2</option>
                    <option value="4">PND3</option>
                    <option value="5">PND2A</option>
                    <option value="6">PND3A</option>
                    <option value="7">PND53</option>
                </select>
            </div>
            <div class="col-sm-2">
                Tax Payer:
                <br />
                <input type="text" id="txtCode" class="form-control" />
            </div>
            <div class="col-sm-2">
                <br />
                <input type="button" id="btnSubmit" value="Print" onclick="PrintData()" class="btn btn-success" />
            </div>
        </div>
    </div>
    @Code
        If custCode <> "" Then
            @<b>TaxNumber :@custCode</b>
        End If
        If qry <> "" Then
            @<b>Filter :*@qry*</b>
        End If
        If ftype <> "" Then
            @<b>Type :*@ftype*</b>
        End If
        @<table>
            <thead>
                <tr>
                    <th>Doc No</th>
                    <th>Doc Date</th>
                    <th>Tax Author</th>
                    <th>Tax Agent</th>
                    <th>Tax Payer</th>
                    <th>Amount</th>
                    <th>Tax</th>
                    <th>Form.Type</th>
                    <th>Law.No</th>
                </tr>
            </thead>
            <tbody>
                @For each rh As Data.DataRow In dh.Rows
                    @<tr style="font-weight:bold;">
                        <td>
                            <a class="btn btn-success" href="~/Form?Form=FormWHTax&SRC=@dbSource&DB=@dbname&Code=@rh("DocNo")">@rh("DocNo")</a>
                        </td>
                        <td>
                            @Convert.ToDateTime(rh("DocDate")).ToString("dd/MM/yyyy")
                        </td>
                        <td>@rh("TaxNumber1")/@rh("Branch1") @rh("TName1")</td>
                        <td>@rh("TaxNumber2")/@rh("Branch2") @rh("TName2")</td>
                        <td>@rh("TaxNumber3")/@rh("Branch3") @rh("TName3")</td>
                        <td style="text-align:right">@Convert.ToDouble(rh("TotalPayAmount")).ToString("#,##0.00") </td>
                        <td style="text-align:right">@Convert.ToDouble(rh("TotalPayTax")).ToString("#,##0.00") </td>
                        <td>@rh("FormTypeName")</td>
                        <td>@rh("TaxLawName")</td>
                    </tr>
                Next
            </tbody>

        </table>
    End Code
</div>

<script type="text/javascript">
    function PrintData() {
        var dateFrom = document.getElementById("txtDateFrom").value;
        var dateTo = document.getElementById("txtDateTo").value;
        var taxcode = document.getElementById("txtCode").value;
        var taxtype = document.getElementById("txtType").value;
        var url = "?Form=ReportWHTax&DB=@dbname&SRC=@dbSource&DateFrom=" + dateFrom + "&DateTo=" + dateTo + '&Code=' + taxcode + '&Type=' + taxtype;
        window.location.href = url;
    }
    function ShowCliteria() {
        var dv = document.getElementById("dvCliteria");
        if (dv.style.display === "none") {
            dv.style.display = "block";
        } else {
            dv.style.display = "none";
        }
    }
</script>