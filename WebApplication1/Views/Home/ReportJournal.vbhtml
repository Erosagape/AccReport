@Code
    Layout = "~/Views/Shared/Report.vbhtml"
    ViewData("Title") = "Report Receive"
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
        sqlW &= String.Format(" AND EntryDate>='{0}'", dateFrom)
    End If
    Dim dateTo = DateAdd("d",-1,DateAdd("m", 1, New Date(DateTime.Now.Year, Now.Month, 1)))
    If Not Request.QueryString("DateTo") Is Nothing Then
        dateTo = Request.QueryString("DateTo")
        sqlW &= String.Format(" AND EntryDate<='{0}'", dateTo)
    End If
    Dim accCode = ""
    If Not Request.QueryString("Code") Is Nothing Then
        accCode = Request.QueryString("Code")
        If accCode <> "" Then
            accCode = "'" & accCode.Replace(",", "','") & "'"
            sqlW &= String.Format(" AND AccCode IN({0})", accCode)
        End If
    End If
    Dim typeJournal = ""
    If Not Request.QueryString("Type") Is Nothing Then
        typeJournal = Request.QueryString("Type")
    End If
    Dim qry As String = ""
    If Not Request.QueryString("Query") Is Nothing Then
        qry = Request.QueryString("Query")
        sqlW &= String.Format(" AND (EXISTS(select 1 from Acc_JournalDT where EntryID=a.EntryID and AccName like '%{0}%') OR JournalNo like '%{0}%')", qry)
    End If
    Dim obj = New AccReport.CUtil(ViewBag.WebIP, dbSource)

    Dim dh = obj.GetDataFromSQL(String.Format("SELECT * FROM vJournal_All a WHERE JournalNo like '{1}%' and AccCode<>'' {0} ORDER BY JournalNo,ItemNo", sqlW, typeJournal))
    Dim tb As New Data.DataTable
    Dim id As String = ""
    If typeJournal = "" Then
        typeJournal = "ALL"
    End If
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
    <h2 onclick="ShowCliteria()"><u>Journal Daily Report (รายงานสมุดรายวัน)</u></h2>
    <b>Type : @typeJournal</b>
    <b>Date From : @Convert.ToDateTime(dateFrom).ToString("dd/MM/yyyy") To : @Convert.ToDateTime(dateTo).ToString("dd/MM/yyyy")</b>
    <div class="container-fluid" style="display:none;" id="dvCliteria">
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
                Type Ledger:<br />
                <select id="txtTypeGL" class="form-control dropdown">
                    <option value="">ALL</option>
                    <option value="PI">A/P เจ้าหนี้</option>
                    <option value="SI">A/R ลุกหนี้</option>
                    <option value="PV">P/V จ่าย</option>
                    <option value="RV">R/V รับ</option>
                </select>
            </div>
            <div class="col-sm-2">
                Acc.Code:
                <br />
                <input type="text" id="txtAccCode" class="form-control" />
            </div>
            <div class="col-sm-2">
                <br />
                <input type="button" id="btnSubmit" value="Print" onclick="PrintData()" class="btn btn-success" />
            </div>
        </div>
    </div>
    @Code
        If accCode <> "" Then
            @<b>Account Code :@accCode</b>
        End If
        If qry <> "" Then
            @<b>Filter :*@qry*</b>
        End If
        @<table>
            <thead>
                <tr>
                    <th>RV#</th>
                    <th>Trans.Date</th>
                    <th>Remark</th>
                    <th>Ref#</th>
                    <th>Debit</th>
                    <th>Credit</th>
                </tr>
            </thead>
            <tbody>
                @For each rh As Data.DataRow In dh.Rows
                    If Not id.ToString().Equals(rh("JournalNo")) Then
                        id = rh("JournalNo")
                        @<tr style="font-weight:bold;background-color:lightyellow;">
                            <td>@rh("JournalNo")</td>
                            <td>
                                @Convert.ToDateTime(rh("EffectiveDate")).ToString("dd/MM/yyyy")
                            </td>
                            <td>@rh("Description")</td>
                            <td>@rh("EntryBy") @Convert.ToDateTime(rh("EntryDate")).ToString("dd/MM/yyyy")</td>
                            <td style="text-align:right">@Convert.ToDouble(rh("TotalDebit")).ToString("#,##0.00") </td>
                            <td style="text-align:right">@Convert.ToDouble(rh("TotalCredit")).ToString("#,##0.00") </td>
                        </tr>
                    End If
                    If rh("Credit") > 0 Then
                        @<tr style="font-style:italic;">
                            <td>@rh("ItemNo")</td>
                            <td colspan="2">@rh("AccCode") / @rh("AccName")</td>
                            <td>@rh("AccDesc") - @rh("AccRemark")</td>
                            <td></td>
                            <td style="text-align:right">@Convert.ToDouble(rh("Credit")).ToString("#,##0.00") </td>
                        </tr>
                    End If
                    If rh("Debit") > 0 Then
                        @<tr style="font-style:italic;">
                            <td>@rh("ItemNo")</td>
                            <td colspan="2">@rh("AccCode") / @rh("AccName")</td>
                            <td>@rh("AccDesc") - @rh("AccRemark")</td>
                            <td style="text-align:right">@Convert.ToDouble(rh("Debit")).ToString("#,##0.00") </td>
                            <td></td>
                        </tr>
                    End If
                Next
            </tbody>
        </table>
    End Code
</div>
<script type="text/javascript">
    function PrintData() {
        var dateFrom = document.getElementById("txtDateFrom").value;
        var dateTo = document.getElementById("txtDateTo").value;
        var accCode = document.getElementById("txtAccCode").value;
        var typereport = document.getElementById("txtTypeGL").value;
        var url = "?Form=ReportJournal&DB=@dbname&SRC=@dbSource&DateFrom=" + dateFrom + "&DateTo=" + dateTo + '&Code=' + accCode + '&Type=' + typereport;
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
