@Code
    Layout = "~/Views/Shared/Report.vbhtml"
    ViewData("Title") = "Report Purchase Confirmation"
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
        sqlW &= String.Format(" AND AccBatchDate>='{0}'", dateFrom)
    End If
    Dim dateTo = DateAdd("d",-1,DateAdd("m", 1, New Date(DateTime.Now.Year, Now.Month, 1)))
    If Not Request.QueryString("DateTo") Is Nothing Then
        dateTo = Request.QueryString("DateTo")
        sqlW &= String.Format(" AND AccBatchDate<='{0}'", dateTo)
    End If
    Dim custCode = ""
    If Not Request.QueryString("Code") Is Nothing Then
        custCode = Request.QueryString("Code")
        custCode = "'" & custCode.Replace(",", "','") & "'"
        sqlW &= String.Format(" AND PartyCode IN({0})", custCode)
    End If
    Dim qry As String = ""
    If Not Request.QueryString("Query") Is Nothing Then
        qry = Request.QueryString("Query")
        sqlW &= String.Format(" AND EXISTS(select 1 from vTransaction_All where AccDocNo=a.AccDocNo and (SalesDescription like '%{0}%'  OR PartyName like '%{0}%' OR DocRefNo like '%{0}%'))", qry)
    End If
    Dim obj = New AccReport.CUtil(ViewBag.WebIP, dbSource)

    Dim dh = obj.GetDataFromSQL(String.Format("SELECT * FROM vTransaction_H a WHERE DocStatus<>99 and AccDocType='PC' AND TotalAmount is not null {0} ORDER BY AccDocNo", sqlW))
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
    <h2 onclick="ShowCliteria()"><u>Purchase Confirm Report</u></h2>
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
                <br />
                <input type="button" id="btnSubmit" value="Print" onclick="PrintData()" class="btn btn-success" />
            </div>
        </div>
    </div>    
    @Code
        If custCode <> "" Then
            @<b>Supplier Code :@custCode</b>
        End If
        If qry <> "" Then
            @<b>Filter :*@qry*</b>
        End If
        Dim totalVat As Double = 0
        Dim totalWht As Double = 0
        Dim totalNet As Double = 0
        Dim totalAmt As Double = 0
        @<table>
            <thead>
                <tr>
                    <th>Bill No</th>
                    <th>Bill Date</th>
                    <th>Due Date</th>
                    <th>Supplier Name</th>
                    <th>Ref No</th>
                    <th>Amount</th>
                    <th>Vat</th>
                    <th>Wht</th>
                    <th>Net</th>
                </tr>
            </thead>
            <tbody>
                @For each rh As Data.DataRow In dh.Rows
                    totalVat += obj.GetDouble(rh("TotalVat"))
                    totalWht += obj.GetDouble(rh("TotalWht"))
                    totalNet += obj.GetDouble(rh("TotalNet"))
                    totalAmt += obj.GetDouble(rh("TotalAmount"))
                    @<tr style="font-weight:bold;">
                        <td>@rh("AccDocNo")</td>
                        <td>
                            @Convert.ToDateTime(rh("AccBatchDate")).ToString("dd/MM/yyyy")
                        </td>
                        <td>
                            @Convert.ToDateTime(rh("AccEffectiveDate")).ToString("dd/MM/yyyy")
                        </td>
                        <td>@rh("PartyName")</td>
                        <td>@rh("DocRefNo")</td>
                        <td style="text-align:right">@Convert.ToDouble(rh("TotalAmount")).ToString("#,##0.00") </td>
                        <td style="text-align:right">@Convert.ToDouble(rh("TotalVat")).ToString("#,##0.00") </td>
                        <td style="text-align:right">@Convert.ToDouble(rh("TotalWht")).ToString("#,##0.00") </td>
                        <td style="text-align:right">@Convert.ToDouble(rh("TotalNet")).ToString("#,##0.00") </td>
                    </tr>
                Next
            </tbody>
            <tfoot>
                <tr style="font-weight:bold;text-decoration:underline">
                    <td colspan="5">TOTAL</td>
                    <td style="text-align:right">@totalAmt.ToString("#,##0.00")</td>
                    <td style="text-align:right">@totalVat.ToString("#,##0.00")</td>
                    <td style="text-align:right">@totalWht.ToString("#,##0.00")</td>
                    <td style="text-align:right">@totalNet.ToString("#,##0.00")</td>
                </tr>
            </tfoot>
        </table>
    End Code
</div>
<script type="text/javascript">
    function PrintData() {
        var dateFrom = document.getElementById("txtDateFrom").value;
        var dateTo = document.getElementById("txtDateTo").value;
        var url = "?Form=ReportPC&DB=@dbname&SRC=@dbSource&DateFrom=" + dateFrom + "&DateTo=" + dateTo;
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
