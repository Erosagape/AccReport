<style>
    #topMenu {
        display: none;
    }
</style>
@Code
    Layout = "~/Views/Shared/A4.vbhtml"
    ViewData("Title") = "Profit and Loss"
    Dim dbName = ViewBag.JobDatabase
    If Not Request.QueryString("DB") Is Nothing Then
        dbName = Request.QueryString("DB")
    End If
    Dim dbSource = ViewBag.AccDatabase
    If Not Request.QueryString("SRC") Is Nothing Then
        dbSource = Request.QueryString("SRC")
    End If
    Dim obj = New AccReport.CUtil(ViewBag.WebIP, dbSource)
    Dim yy As String = DateTime.Now.Year().ToString()
    Dim lang = "TH"
    If Not Request.QueryString("LANG") Is Nothing Then
        lang = Request.QueryString("LANG")
    End If
    Dim dateFrom = New Date(yy, 1, 1).ToString("yyyy-MM-dd")
    If Request.QueryString("DateFrom") IsNot Nothing Then
        dateFrom = Request.QueryString("DateFrom")
    End If
    Dim dateTo = DateAdd("d", -1, New Date(yy + 1, 1, 1)).ToString("yyyy-MM-dd")
    If Request.QueryString("DateTo") IsNot Nothing Then
        dateTo = Request.QueryString("DateTo")
    End If
    Dim sql = "select * from (
select 0 as Lvl,AccCode,AccName,AccMainCode,AccMainName,
(case when sum(Debit)>=sum(credit) then sum(Debit)-sum(Credit) else 0 end) as Dr,
(case when sum(Debit)<sum(Credit) then sum(Credit)-sum(Debit) else 0 end) as Cr
from vProfitLoss_ByDate where AccCode not like '3%' {0}
group by AccCode,AccName,AccMainCode,AccMainName
union all
select 1 as Lvl,AccCode,AccName,AccMainCode,AccMainName,
(case when sum(Debit)>=sum(credit) then sum(Debit)-sum(Credit) else 0 end) as Dr,
(case when sum(Debit)<sum(Credit) then sum(Credit)-sum(Debit) else 0 end) as Cr
from vProfitLoss_ByDate where AccCode like '3%' {0}
group by AccCode,AccName,AccMainCode,AccMainName
) t ORDER BY Lvl,AccCode
"
    Dim sqlw = ""
    sqlw += String.Format(" AND EntryDate>='{0}' AND EntryDate<='{1}'", dateFrom, dateTo)
    Dim sumDebit As Double = 0
    Dim sumCredit As Double = 0
    Dim sumTotal As Double = 0
    Dim groupCode As String = ""
    Dim dt = obj.GetDataFromSQL(String.Format(sql, sqlw))
    Dim msg As String = "Ready"
    If obj.Message = "" Then
        msg = dt.Rows.Count
    Else
        msg = obj.Message
    End If
End Code
<h3 onclick="ShowCliteria()"><u>งบกำไรขาดทุน</u></h3>
<br />
<b>ตั้งแต่วันที่ @dateFrom ถึงวันที่ @dateTo</b>
<div id="criteriaArea" style="display:none;">
    Journal Date <input type="date" id="txtDateFrom" value="@dateFrom" />-<input type="date" id="txtDateTo" value="@dateTo" />
    <br />
    <button id="btnRun" onclick="RefreshPage()">Refresh</button>
</div>
<div id="reportArea">
    <table border="1" style="border-collapse:collapse;border-style:solid;">
        <thead>
            <tr>
                <th>รหัสบัญชี</th>
                <th>ชื่อบัญชี</th>
                <th>ยอดคงเหลือ</th>
                <th>ยอดรวม</th>
            </tr>
        </thead>
        <tbody>
            @For Each dr In dt.Rows
                If dr("lvl") = 0 Then
                    If groupCode <> dr("AccMainCode") & " - " & dr("AccMainName") Then
                        If groupCode <> "" Then
                            sumTotal = sumDebit + sumCredit
                            @<tr style="text-align:right;background-color:lightyellow;font-weight:bold;">
                                <td colspan="2">@groupCode</td>
                                <td></td>
                                <td style="text-align:right;">@sumTotal.ToString("#,##0.00")</td>
                            </tr>
                        End If
                        groupCode = dr("AccMainCode") & " - " & dr("AccMainName")
                        sumDebit = 0
                        sumCredit = 0
                        @<tr>
                            <td colspan="4" style="text-align:left;background-color:aqua;font-weight:bold;color:blue">@groupCode</td>                        ;
                        </tr>
                    End If
                    sumDebit += obj.GetDouble(dr("Dr"))
                    sumCredit += obj.GetDouble(dr("Cr"))
                    sumTotal = obj.GetDouble(dr("Dr")) + obj.GetDouble(dr("Cr"))
                    @<tr>
                        <td>
                            <a href="#" onclick="PrintGL('@dr("AccCode").ToString()')">@dr("AccCode").ToString()</a>
                        </td>
                        <td>@dr("AccName").ToString().Replace(dr("AccMainName").ToString() & "-", "")</td>
                        <td style="text-align:right;">@sumTotal.ToString("#,##0.00")</td>
                        <td></td>
                    </tr>
                Else
                    sumTotal = sumDebit + sumCredit
                    @<tr style="text-align:right;background-color:lightyellow;font-weight:bold;">
                        <td colspan="2">@groupCode</td>
                        <td style="text-align:right;"></td>
                        <td style="text-align:right;">@sumTotal.ToString("#,##0.00")</td>
                    </tr>
                    sumTotal = obj.GetDouble(dr("Dr")) + obj.GetDouble(dr("Cr"))
                    @<tr>
                        <td>
                            <a href="#">@dr("AccCode").ToString()</a>
                        </td>
                        <td>@dr("AccName").ToString()</td>
                        <td style="text-align:right;"></td>
                        <td style="text-align:right;">@sumTotal.ToString("#,##0.00")</td>
                    </tr>
                End If
            Next
        </tbody>
    </table>
</div>
@msg
<script type="text/javascript">
    function ShowCliteria() {
        document.getElementById("criteriaArea").style.display = "block";
    }
    function RefreshPage() {
        var dateFrom = document.getElementById("txtDateFrom").value;
        var dateTo = document.getElementById("txtDateTo").value;

        var url = "?Form=ProfitLoss_V2&gDB=@dbName&SRC=@dbSource&DateFrom=" + dateFrom + "&DateTo=" + dateTo;
        window.location.href = url;
    }
    function PrintGL(accCode) {
        window.location.href = "?Form=GeneralLedger&SRC=@dbSource&DB=@dbName&Code=" + accCode + "&DateFrom=@dateFrom&DateTo=@dateTo";
    }
</script>