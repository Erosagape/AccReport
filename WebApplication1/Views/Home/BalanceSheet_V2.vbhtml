<style>
    .container {
        width: 100%;
    }

    #topMenu {
        display: none;
    }
</style>
@Code
    Layout = "~/Views/Shared/A4.vbhtml"
    ViewData("Title") = "Balance Sheet"
    Dim dbName = ViewBag.JobDatabase
    If Not Request.QueryString("DB") Is Nothing Then
        dbName = Request.QueryString("DB")
    End If
    Dim dbSource = ViewBag.AccDatabase
    If Not Request.QueryString("SRC") Is Nothing Then
        dbSource = Request.QueryString("SRC")
    End If
    Dim obj = New AccReport.CUtil(ViewBag.WebIP, dbSource)
    Dim lang = "TH"
    Dim dt As New Data.DataTable
    Dim cliteria As String = ""
    Dim sql As String = ""
    Dim yy = DateTime.Now.Year
    Dim dateFrom = New Date(yy, 1, 1).ToString("yyyy-MM-dd")
    Dim dateStart = DateAdd("d", -1, New Date(yy, 1, 1)).ToString("yyyy-MM-dd")
    Dim dateTo = DateAdd("d", -1, New Date(yy + 1, 1, 1)).ToString("yyyy-MM-dd")
    Dim typReport As Integer = 0
    If Request.QueryString("DateFrom") IsNot Nothing Then
        dateFrom = Request.QueryString("DateFrom")
    End If
    If Request.QueryString("DateTo") IsNot Nothing Then
        dateTo = Request.QueryString("DateTo")
    End If
    If Request.Form("SubmitDate") IsNot Nothing Then
        Dim dateBegin As String = Convert.ToDateTime(Request.Form("DateBegin")).ToString("yyyy-MM-dd")
        Dim dateEnd As String = Convert.ToDateTime(Request.Form("DateEnd")).ToString("yyyy-MM-dd")
        dateStart = Convert.ToDateTime(Request.Form("DateStart")).ToString("yyyy-MM-dd")
        dateFrom = dateBegin
        dateTo = dateEnd
        typReport = Convert.ToInt32(Request.Form("TypeReport"))
        sql = String.Format("EXEC dbo.GetBalance_DateCompare '{2}','{0}','{1}',{3}", dateBegin, dateEnd, dateStart, typReport)
        dt = obj.GetDataFromSQL(sql)
        If lang = "TH" Then
            cliteria = "จากวันที่ " & dateBegin & " ถึงวันที่ " & dateEnd & " เริ่มคำนวณยอดคงเหลือ ณ วันที่ " & dateStart
        Else
            cliteria = "From Date " & dateBegin & " To Date " & dateEnd & " Start Calculate At " & dateStart
        End If
    Else
        sql = String.Format("EXEC dbo.GetBalance_DateCompare '{2}','{0}','{1}'", dateFrom, dateTo, dateStart)
        dt = obj.GetDataFromSQL(sql)
        If lang = "TH" Then
            cliteria = "จากวันที่ " & dateFrom & " ถึงวันที่ " & dateTo & " เริ่มคำนวณยอดคงเหลือ ณ วันที่ " & dateStart
        Else
            cliteria = "From Date " & dateFrom & " To Date " & dateTo & " Start Calculate At " & dateStart
        End If
    End If
    @<a href="#form1" onclick="OpenForm()"><h2>@(IIf(lang = "TH", "งบแสดงสถานะทางการเงิน", "Balance Sheet"))</h2></a>
    @<span>@cliteria</span>
    @<form id="form1" method="post" action="" style="display:none;">
        <div class="row">
            <div class="col-sm-4">
                <label>Start Date</label>
                <br />
                <input type="date" name="DateStart" class="form-control" value="@dateStart" />
            </div>
            <div class="col-sm-4">
                <label>Begin Date</label>
                <br />
                <input type="date" name="DateBegin" class="form-control" value="@dateFrom" />
            </div>
            <div class="col-sm-4">
                <label>End Date</label>
                <br />
                <input type="date" name="DateEnd" class="form-control" value="@dateTo" />
            </div>
        </div>
        <select name="TypeReport" id="TypeReport" class="form-control dropdown">
            <option value="0" @(If(typReport = 0, "selected", ""))>บัญชีย่อย</option>
            <option value="1" @(If(typReport = 1, "selected", ""))>บัญชีหลัก</option>
            <option value="2" @(If(typReport = 2, "selected", ""))>บัญชีคุม</option>
            <option value="3" @(If(typReport = 3, "selected", ""))>บัญชีรวม</option>
        </select>
        <input type="submit" value="Generate Report" name="SubmitDate" class="btn btn-primary" />
    </form>
    If dt.Rows.Count > 0 Then
        Dim sumDebit(4) As Decimal
        Dim sumCredit(4) As Decimal
        Dim sumPDebit(4) As Decimal
        Dim sumPCredit(4) As Decimal
        Dim tmp As String = ""
        Dim mainCode As String = ""
        Dim groupCode As String = ""
        Dim subCode As String = ""
        Dim currentGroup(4) As String
        Dim rs As New Data.DataTable
        @<div id="reportArea">
            <table style="width:100%">
                <thead>
                    <tr>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td class="colnum"><b>@((Convert.ToDateTime(dateTo).Year-1)+543)</b></td>
                        <td class="colnum"><b>@(Convert.ToDateTime(dateTo).Year+543)</b></td>
                    </tr>
                </thead>
                <tbody>
                    @For each dr As Data.DataRow In dt.Rows
                        If mainCode <> dr("MainCode").ToString() And dr("MainCode").ToString() <> "" Then
                            If (sumDebit(3) > 0 Or sumCredit(3) > 0 Or sumPDebit(3) > 0 Or sumPCredit(3) > 0) And currentGroup(3) <> "" Then
                                @<tr>
                                    <td></td>
                                    <td></td>
                                    <td colspan="4" style="text-align:right;font-weight:bold">@currentGroup(3)</td>
                                    @If "1".IndexOf(tmp) >= 0 Then
                                        @<td Class="colnum"><b>@obj.GetDouble(sumPDebit(3) - sumPCredit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                        @<td Class="colnum"><b>@obj.GetDouble(sumDebit(3) - sumCredit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                    Else
                                        @<td Class="colnum"><b>@obj.GetDouble(sumPCredit(3) - sumPDebit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                        @<td Class="colnum"><b>@obj.GetDouble(sumCredit(3) - sumDebit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                    End If
                                </tr>
                            End If
                            sumDebit(3) = 0
                            sumCredit(3) = 0
                            sumPDebit(3) = 0
                            sumPCredit(3) = 0
                            If (sumDebit(2) > 0 Or sumCredit(2) > 0 Or sumPDebit(2) > 0 Or sumPCredit(2) > 0) And currentGroup(2) <> "" Then
                                @<tr>
                                    <td></td>
                                    <td colspan="5" style="text-align:right;font-weight:bold">@currentGroup(2)</td>
                                   @If "1".IndexOf(tmp) >= 0 Then
                                       @<td Class="colnum"><b>@obj.GetDouble(sumPDebit(2) - sumPCredit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                       @<td Class="colnum"><b>@obj.GetDouble(sumDebit(2) - sumCredit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                   Else
                                       @<td Class="colnum"><b>@obj.GetDouble(sumPCredit(2) - sumPDebit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                       @<td Class="colnum"><b>@obj.GetDouble(sumCredit(2) - sumDebit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                   End If  
                                </tr>
                            End If
                            sumDebit(2) = 0
                            sumCredit(2) = 0
                            sumPDebit(2) = 0
                            sumPCredit(2) = 0
                            If (sumDebit(1) > 0 Or sumCredit(1) > 0 Or sumPDebit(1) > 0 Or sumPCredit(1) > 0) And currentGroup(1) <> "" Then
                                @<tr>
                                    <td colspan="6" style="text-align:right;font-weight:bold">@currentGroup(1)</td>
                                   @If "1".IndexOf(tmp) >= 0 Then
                                       @<td Class="colnum"><b>@obj.GetDouble(sumPDebit(1) - sumPCredit(1)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                       @<td Class="colnum"><b>@obj.GetDouble(sumDebit(1) - sumCredit(1)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                   Else
                                       @<td Class="colnum"><b>@obj.GetDouble(sumPCredit(1) - sumPDebit(1)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                       @<td Class="colnum"><b>@obj.GetDouble(sumCredit(1) - sumDebit(1)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                   End If  
                                </tr>
                            End If
                            sumDebit(1) = 0
                            sumCredit(1) = 0
                            sumPDebit(1) = 0
                            sumCredit(1) = 0

                            @<tr>
                                <td colspan="8">
                                    <b>@dr("MainCodeName").ToString()</b>
                                </td>
                            </tr>
                            mainCode = dr("MainCode").ToString
                            currentGroup(1) = "รวม " & dr("MainCodeName").ToString()
                            groupCode = ""
                            subCode = ""
                        End If
                        If groupCode <> dr("GroupCode").ToString() And dr("GroupCode").ToString() <> "" Then
                            If (sumDebit(3) > 0 Or sumCredit(3) > 0 Or sumPDebit(3) > 0 Or sumPCredit(3) > 0) And currentGroup(3) <> "" Then
                                @<tr>
                                    <td></td>
                                    <td></td>
                                    <td colspan="4" style="text-align:right;font-weight:bold">@currentGroup(3)</td>
                                   @If "1".IndexOf(tmp) >= 0 Then
                                       @<td Class="colnum"><b>@obj.GetDouble(sumPDebit(3) - sumPCredit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                       @<td Class="colnum"><b>@obj.GetDouble(sumDebit(3) - sumCredit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                   Else
                                       @<td Class="colnum"><b>@obj.GetDouble(sumPCredit(3) - sumPDebit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                       @<td Class="colnum"><b>@obj.GetDouble(sumCredit(3) - sumDebit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                   End If  
                                </tr>
                            End If
                            sumDebit(3) = 0
                            sumCredit(3) = 0
                            sumPDebit(3) = 0
                            sumPCredit(3) = 0
                            If (sumDebit(2) > 0 Or sumCredit(2) > 0 Or sumPDebit(2) > 0 Or sumPCredit(2) > 0) And currentGroup(2) <> "" Then
                                @<tr>
                                    <td></td>
                                    <td colspan="5" style="text-align:right;font-weight:bold">@currentGroup(2)</td>
                                   @If "1".IndexOf(tmp) >= 0 Then
                                       @<td Class="colnum"><b>@obj.GetDouble(sumPDebit(2) - sumPCredit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                       @<td Class="colnum"><b>@obj.GetDouble(sumDebit(2) - sumCredit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                   Else
                                        @<td Class="colnum"><b>@obj.GetDouble(sumPCredit(2) - sumPDebit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>  
                                       @<td Class="colnum"><b>@obj.GetDouble(sumCredit(2) - sumDebit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                   End If  
                                </tr>
                            End If
                            sumDebit(2) = 0
                            sumCredit(2) = 0
                            sumPDebit(2) = 0
                            sumPCredit(2) = 0
                            @<tr>
                                <td></td>
                                <td colspan="7">
                                    <b>@dr("GroupCodeName").ToString()</b>
                                </td>
                            </tr>
                            currentGroup(2) = "รวม " & dr("GroupCodeName").ToString()
                            groupCode = dr("GroupCode").ToString()
                            subCode = ""
                        End If
                        If subCode <> dr("SubCode").ToString() And dr("SubCode").ToString() <> "" Then
                            If (sumDebit(3) > 0 Or sumCredit(3) > 0 Or sumPDebit(3) > 0 Or sumPCredit(3) > 0) And currentGroup(3) <> "" Then
                                @<tr>
                                    <td></td>
                                    <td></td>
                                    <td colspan="4" style="text-align:right;font-weight:bold">@currentGroup(3)</td>
                                   @If "1".IndexOf(tmp) >= 0 Then
                                       @<td Class="colnum"><b>@obj.GetDouble(sumPDebit(3) - sumPCredit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                       @<td Class="colnum"><b>@obj.GetDouble(sumDebit(3) - sumCredit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                   Else
                                       @<td Class="colnum"><b>@obj.GetDouble(sumPCredit(3) - sumPDebit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                       @<td Class="colnum"><b>@obj.GetDouble(sumCredit(3) - sumDebit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                   End If   
                                </tr>
                            End If
                            sumPDebit(3) = 0
                            sumPCredit(3) = 0
                            sumDebit(3) = 0
                            sumCredit(3) = 0
                            @<tr>
                                <td></td>
                                <td></td>
                                <td colspan="5">
                                    <b>@dr("SubCodeName").ToString()</b>
                                </td>
                            </tr>
                            currentGroup(3) = "รวม " & dr("SubCodeName").ToString()
                            subCode = dr("SubCode").ToString
                        End If
                        tmp = dr("AccCode").ToString().Substring(0, 1)
                        @<tr>
                            <td colspan="5"></td>
                            <td>@dr("AccName")</td>
                            @If "1".IndexOf(tmp) >= 0 Then
                                @<td Class="colnum">@obj.GetDouble(obj.GetDouble(dr("Dr_Before")) - obj.GetDouble(dr("Cr_Before"))).ToString("#,##0.00;(#,##0.00);;")</td>
                                @<td Class="colnum">@obj.GetDouble(obj.GetDouble(dr("Dr_Forward")) - obj.GetDouble(dr("Cr_Forward"))).ToString("#,##0.00;(#,##0.00);;")</td>
                            Else
                                @<td Class="colnum">@obj.GetDouble(obj.GetDouble(dr("Cr_Before")) - obj.GetDouble(dr("Dr_Before"))).ToString("#,##0.00;(#,##0.00);;")</td>
                                @<td Class="colnum">@obj.GetDouble(obj.GetDouble(dr("Cr_Forward")) - obj.GetDouble(dr("Dr_Forward"))).ToString("#,##0.00;(#,##0.00);;")</td>
                            End If  
                        </tr>
                        If dr("AccCode").ToString().Substring(0, 1) = "2" Or dr("AccCode").ToString().Substring(0, 1) = "3" Then
                            sumCredit(0) += obj.GetDouble(dr("Cr_Forward"))
                            sumDebit(0) += obj.GetDouble(dr("Dr_Forward"))
                            sumPCredit(0) += obj.GetDouble(dr("Cr_Before"))
                            sumPDebit(0) += obj.GetDouble(dr("Dr_Before"))
                        End If
                        sumCredit(3) += obj.GetDouble(dr("Cr_Forward"))
                        sumDebit(3) += obj.GetDouble(dr("Dr_Forward"))
                        sumCredit(2) += obj.GetDouble(dr("Cr_Forward"))
                        sumDebit(2) += obj.GetDouble(dr("Dr_Forward"))
                        sumCredit(1) += obj.GetDouble(dr("Cr_Forward"))
                        sumDebit(1) += obj.GetDouble(dr("Dr_Forward"))

                        sumPCredit(3) += obj.GetDouble(dr("Cr_Before"))
                        sumPDebit(3) += obj.GetDouble(dr("Dr_Before"))
                        sumPCredit(2) += obj.GetDouble(dr("Cr_Before"))
                        sumPDebit(2) += obj.GetDouble(dr("Dr_Before"))
                        sumPCredit(1) += obj.GetDouble(dr("Cr_Before"))
                        sumPDebit(1) += obj.GetDouble(dr("Dr_Before"))
                    Next
                </tbody>
                <tfoot>
                    @If (sumDebit(3) > 0 Or sumCredit(3) > 0 Or sumPDebit(3) > 0 Or sumPCredit(3) > 0) And currentGroup(3) <> "" Then
                        @<tr>
                            <td></td>
                            <td></td>
                            <td colspan="4" style="text-align:right;font-weight:bold">@currentGroup(3)</td>
                            @If "1".IndexOf(tmp) >= 0 Then
                                @<td Class="colnum"><b>@obj.GetDouble(sumPDebit(3) - sumPCredit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                @<td Class="colnum"><b>@obj.GetDouble(sumDebit(3) - sumCredit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                            Else
                                @<td Class="colnum"><b>@obj.GetDouble(sumPCredit(3) - sumPDebit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                @<td Class="colnum"><b>@obj.GetDouble(sumCredit(3) - sumDebit(3)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                            End If                                                         
                        </tr>
                    End If
                    @If (sumDebit(2) > 0 Or sumCredit(2) > 0 Or sumPDebit(2) > 0 Or sumPCredit(2) > 0) And currentGroup(2) <> "" Then
                        @<tr>
                            <td></td>
                            <td colspan="5" style="text-align:right;font-weight:bold">@currentGroup(2)</td>
                            @If "1".IndexOf(tmp) >= 0 Then
                                @<td Class="colnum"><b>@obj.GetDouble(sumPDebit(2) - sumPCredit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                @<td Class="colnum"><b>@obj.GetDouble(sumDebit(2) - sumCredit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                            Else
                                @<td Class="colnum"><b>@obj.GetDouble(sumPCredit(2) - sumPDebit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                @<td Class="colnum"><b>@obj.GetDouble(sumCredit(2) - sumDebit(2)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                            End If                                                       
                        </tr>
                    End If
                    @If (sumDebit(1) > 0 Or sumCredit(1) > 0 Or sumPDebit(1) > 0 Or sumPCredit(1) > 0) And currentGroup(1) <> "" Then
                        @<tr>
                            <td colspan="6" style="text-align:right;font-weight:bold">@currentGroup(1)</td>
                            @If "1".IndexOf(tmp) >= 0 Then
                                @<td Class="colnum"><b>@obj.GetDouble(sumPDebit(1) - sumPCredit(1)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                @<td Class="colnum"><b>@obj.GetDouble(sumDebit(1) - sumCredit(1)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                            Else
                                @<td Class="colnum"><b>@obj.GetDouble(sumPCredit(1) - sumPDebit(1)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                                @<td Class="colnum"><b>@obj.GetDouble(sumCredit(1) - sumDebit(1)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                            End If                                                         
                        </tr>
                    End If
                    <tr>
                        <td colspan="6" style="text-align:right;font-weight:bold"><b>รวมหนี้สินและส่วนของผู้ถือห้น</b></td>
                        <td Class="colnum"><b>@obj.GetDouble(sumPCredit(0) - sumPDebit(0)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                        <td Class="colnum"><b>@obj.GetDouble(sumCredit(0) - sumDebit(0)).ToString("#,##0.00;(#,##0.00);;")</b></td>
                    </tr>
                </tfoot>
            </table>
        </div>
    End If
End Code
<script type="text/javascript">
    function OpenForm() {
        $("#form1").css("display", "block");
    }
</script>