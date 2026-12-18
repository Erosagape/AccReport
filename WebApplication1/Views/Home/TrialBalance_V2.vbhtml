<style>
    #topMenu {
        display: none;
    }
</style>
@Code
    Layout = "~/Views/Shared/Report.vbhtml"
    ViewData("Title") = "Trial Balance"
    Dim dbName = ViewBag.JobDatabase
    If Not Request.QueryString("DB") Is Nothing Then
        dbName = Request.QueryString("DB")
    End If
    Dim dbSource = ViewBag.AccDatabase
    If Not Request.QueryString("SRC") Is Nothing Then
        dbSource = Request.QueryString("SRC")
    End If
    Dim obj = New AccReport.CUtil(ViewBag.WebIP, dbSource)
    Dim yy = DateTime.Now.Year
    Dim dateFrom = New Date(yy, 1, 1).ToString("yyyy-MM-dd")
    Dim dateStart = DateAdd("d", -1, New Date(yy, 1, 1)).ToString("yyyy-MM-dd")
    Dim dateTo = DateAdd("d", -1, New Date(yy + 1, 1, 1)).ToString("yyyy-MM-dd")
    If Not Request.QueryString("DateStart") Is Nothing Then
        dateStart = Request.QueryString("DateStart")
    End If
    If Not Request.QueryString("DateFrom") Is Nothing Then
        dateFrom = Request.QueryString("dateFrom")
    End If
    If Not Request.QueryString("DateTo") Is Nothing Then
        dateTo = Request.QueryString("dateTo")
    End If
    Dim fromCode As String = "1"
    If Not Request.QueryString("FromCode") Is Nothing Then
        fromCode = Request.QueryString("FromCode")
    End If
    Dim toCode As String = "9"
    If Not Request.QueryString("ToCode") Is Nothing Then
        toCode = Request.QueryString("ToCode")
    End If
    'Dim sql = "EXEC dbo.GetTrialBalance_ByDate '{0}','{1}','{2}','{3}','{4}'"
    Dim sql = "EXEC dbo.GetTrialBalance_ByDate_Nosum '{0}','{1}','{2}','{3}','{4}'"
    sql = String.Format(sql, dateStart, dateFrom, dateTo, fromCode, toCode)
    Dim dt = obj.GetDataFromSQL(sql)
    Dim msg As String = "Ready"
    If obj.Message = "" Then
        msg = dt.Rows.Count
    Else
        msg = obj.Message
    End If
    Dim sumDebit As Double = 0
    Dim sumCredit As Double = 0
    Dim sumPDebit As Double = 0
    Dim sumPCredit As Double = 0
    Dim sumNDebit As Double = 0
    Dim sumNCredit As Double = 0
    Dim sumBSDebit As Double = 0
    Dim sumBSCredit As Double = 0
    Dim sumPLDebit As Double = 0
    Dim sumPLCredit As Double = 0
    Dim sumAsset(3, 2) As Double
    Dim sumLiability(3, 2) As Double
    Dim sumCapital(3, 2) As Double
    Dim sumIncome(3, 2) As Double
    Dim sumExpense(3, 2) As Double
    Dim tmp As Double = 0
End Code
<h3 onclick="ShowCliteria()"><u>งบทดลองสะสม</u></h3>
<b>เริ่มต้น @dateStart</b>
<b>ตั้งแต่วันที่ @dateFrom ถึงวันที่ @dateTo</b>
<b>ตั้งแต่รหัส @fromCode ถึง @toCode</b>
<div id="criteriaArea" style="display:none;">
    Journal Date <input type="date" id="txtDateFrom" value="@dateFrom" />-<input type="date" id="txtDateTo" value="@dateTo" />
    <input type="button" id="btnPrint" onclick="PrintJournal()" value="Print Journal"/>
    <br />
    Start Date <input type="date" id="txtDateStart" value="@dateStart" />
    <br />
    Account Code <input type="text" id="txtFromCode" value="@fromCode" />-<input type="text" id="txtToCode" value="@toCode" />
    <br />
    <button id="btnRun" onclick="RefreshPage()">Refresh</button>
</div>
<div id="reportArea">
    <table border="1" style="border-collapse:collapse;border-style:solid;">
        <thead>
            <tr>
                <th rowspan="2"> รหัสบัญชี</th>
                <th rowspan="2"> ชื่อบัญชี</th>
                <th colspan="2"> ยกมา</th>
                <th colspan="2"> เปลี่ยนแปลง</th>
                <th colspan="2"> ยกไป</th>
                @*<th colspan="2"> งบดุล</th>
                <th colspan="2"> งบกำไรขาดทุน</th>*@
            </tr>
            <tr>
                <th>เดบิค</th>
                <th>เครดิต</th>
                <th>เดบิค</th>
                <th>เครดิต</th>
                <th>เดบิค</th>
                <th>เครดิต</th>
                @*<th>เดบิค</th>
                <th>เครดิต</th>
                <th>เดบิค</th>
                <th>เครดิต</th>*@
            </tr>
        </thead>
        <tbody>
            @For Each dr In dt.Rows
                sumDebit += obj.GetDouble(dr("CurrentDr"))
                sumCredit += obj.GetDouble(dr("CurrentCr"))
                sumPDebit += obj.GetDouble(dr("PrevDr"))
                sumPCredit += obj.GetDouble(dr("PrevCr"))
                sumNDebit += obj.GetDouble(dr("NextDr"))
                sumNCredit += obj.GetDouble(dr("NextCr"))
                If obj.GetDouble(dr("PrevDr")) > 0 Or obj.GetDouble(dr("PrevCr")) > 0 Or obj.GetDouble(dr("NextDr")) > 0 Or obj.GetDouble(dr("NextCr")) > 0 Or obj.GetDouble(dr("CurrentDr")) > 0 Or obj.GetDouble(dr("CurrentCr")) > 0 Then
                    @<tr>
                        <td><a href="?Form=GeneralLedger&SRC=@dbSource&DB=@dbName&Code=@dr("AccCode")&DateFrom=@dateFrom&DateTo=@dateTo">@dr("AccCode").ToString()</a></td>
                        <td>@dr("AccName").ToString()</td>
                        <td style="text-align:right;">@Convert.ToDouble(dr("PrevDr")).ToString("#,##0.00;-#,##0.00;#")</td>
                        <td style="text-align:right;">@Convert.ToDouble(dr("PrevCr")).ToString("#,##0.00;-#,##0.00;#")</td>
                        <td style="text-align:right;">@Convert.ToDouble(dr("CurrentDr")).ToString("#,##0.00;-#,##0.00;#")</td>
                        <td style="text-align:right;">@Convert.ToDouble(dr("CurrentCr")).ToString("#,##0.00;-#,##0.00;#")</td>
                        <td style="text-align:right;">@Convert.ToDouble(dr("NextDr")).ToString("#,##0.00;-#,##0.00;#")</td>
                        <td style="text-align:right;">@Convert.ToDouble(dr("NextCr")).ToString("#,##0.00;-#,##0.00;#")</td>
                        @if dr("AccCode").ToString().Substring(0, 1) = "1" Then
                            sumAsset(0, 0) += obj.GetDouble(dr("PrevDr"))
                            sumAsset(0, 1) += obj.GetDouble(dr("PrevCr"))
                            sumAsset(1, 0) += obj.GetDouble(dr("CurrentDr"))
                            sumAsset(1, 1) += obj.GetDouble(dr("CurrentCr"))
                            sumAsset(2, 0) += obj.GetDouble(dr("NextDr"))
                            sumAsset(2, 1) += obj.GetDouble(dr("NextCr"))
                            sumBSDebit += obj.GetDouble(dr("NextDr"))
                            sumBSCredit += obj.GetDouble(dr("NextCr"))

                        End If
                        @if dr("AccCode").ToString().Substring(0, 1) = "2" Then
                            sumLiability(0, 0) += obj.GetDouble(dr("PrevDr"))
                            sumLiability(0, 1) += obj.GetDouble(dr("PrevCr"))
                            sumLiability(1, 0) += obj.GetDouble(dr("CurrentDr"))
                            sumLiability(1, 1) += obj.GetDouble(dr("CurrentCr"))
                            sumLiability(2, 0) += obj.GetDouble(dr("NextDr"))
                            sumLiability(2, 1) += obj.GetDouble(dr("NextCr"))
                            sumBSDebit += obj.GetDouble(dr("NextDr"))
                            sumBSCredit += obj.GetDouble(dr("NextCr"))

                        End If
                        @if dr("AccCode").ToString().Substring(0, 1) = "3" Then
                            sumCapital(0, 0) += obj.GetDouble(dr("PrevDr"))
                            sumCapital(0, 1) += obj.GetDouble(dr("PrevCr"))
                            sumCapital(1, 0) += obj.GetDouble(dr("CurrentDr"))
                            sumCapital(1, 1) += obj.GetDouble(dr("CurrentCr"))
                            sumCapital(2, 0) += obj.GetDouble(dr("NextDr"))
                            sumCapital(2, 1) += obj.GetDouble(dr("NextCr"))
                            sumBSDebit += obj.GetDouble(dr("NextDr"))
                            sumBSCredit += obj.GetDouble(dr("NextCr"))

                        End If
                        @if dr("AccCode").ToString().Substring(0, 1) = "4" Then
                            sumIncome(0, 0) += obj.GetDouble(dr("PrevDr"))
                            sumIncome(0, 1) += obj.GetDouble(dr("PrevCr"))
                            sumIncome(1, 0) += obj.GetDouble(dr("CurrentDr"))
                            sumIncome(1, 1) += obj.GetDouble(dr("CurrentCr"))
                            sumIncome(2, 0) += obj.GetDouble(dr("NextDr"))
                            sumIncome(2, 1) += obj.GetDouble(dr("NextCr"))
                            sumPLDebit += obj.GetDouble(dr("NextDr"))
                            sumPLCredit += obj.GetDouble(dr("NextCr"))
                        End If
                        @if dr("AccCode").ToString().Substring(0, 1) >= "5" Then
                            sumExpense(0, 0) += obj.GetDouble(dr("PrevDr"))
                            sumExpense(0, 1) += obj.GetDouble(dr("PrevCr"))
                            sumExpense(1, 0) += obj.GetDouble(dr("CurrentDr"))
                            sumExpense(1, 1) += obj.GetDouble(dr("CurrentCr"))
                            sumExpense(2, 0) += obj.GetDouble(dr("NextDr"))
                            sumExpense(2, 1) += obj.GetDouble(dr("NextCr"))
                            sumPLDebit += obj.GetDouble(dr("NextDr"))
                            sumPLCredit += obj.GetDouble(dr("NextCr"))

                        End If
                        @*
                        @If dr("AccCode").ToString().Substring(0, 1) = "4" Or dr("AccCode").ToString().Substring(0, 1) = "5" Or dr("AccCode").ToString().Substring(0, 1) = "6" Then
                            @<td style="text-align:right;"></td>
                            @<td style="text-align:right;"></td>
                            @<td style="text-align:right;">@Convert.ToDouble(dr("NextDr")).ToString("#,##0.00")</td>
                            @<td style="text-align:right;">@Convert.ToDouble(dr("NextCr")).ToString("#,##0.00")</td>
                        Else
                            @<td style="text-align:right;">@Convert.ToDouble(dr("NextDr")).ToString("#,##0.00")</td>
                            @<td style="text-align:right;">@Convert.ToDouble(dr("NextCr")).ToString("#,##0.00")</td>
                            @<td style="text-align:right;"></td>
                            @<td style="text-align:right;"></td>
                        End If*@
                    </tr>
                End If
            Next
        </tbody>
        <tfoot>
            <tr style="font-weight:bold;">
                <td colspan="2">TOTAL/ยอดรวม</td>
                <td style="text-align:right;">@sumPDebit.ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumPCredit.ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumDebit.ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumCredit.ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumNDebit.ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumNCredit.ToString("#,##0.00;-#,##0.00;#")</td>
                @*<td style="text-align:right;">@sumBSDebit.ToString("#,##0.00;-#,##0.00;#")</td>
            <td style="text-align:right;">@sumBSCredit.ToString("#,##0.00;-#,##0.00;#")</td>
            <td style="text-align:right;">@sumPLDebit.ToString("#,##0.00;-#,##0.00;#")</td>
            <td style="text-align:right;">@sumPLCredit.ToString("#,##0.00;-#,##0.00;#")</td>*@
            </tr>
            <tr style="font-weight:bold;">
                <td colspan="2">รวมสินทรัพย์</td>
                <td style="text-align:right;">@sumAsset(0, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumAsset(0, 1).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumAsset(1, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumAsset(1, 1).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumAsset(2, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumAsset(2, 1).ToString("#,##0.00;-#,##0.00;#")</td>
            </tr>
            <tr style="font-weight:bold;">
                <td colspan="2">รวมหนี้สิน</td>
                <td style="text-align:right;">@sumLiability(0, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumLiability(0, 1).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumLiability(1, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumLiability(1, 1).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumLiability(2, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumLiability(2, 1).ToString("#,##0.00;-#,##0.00;#")</td>
            </tr>
            <tr style="font-weight:bold;">
                <td colspan="2">รวมส่วนของเผู้ถือหุ้น</td>
                <td style="text-align:right;">@sumCapital(0, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumCapital(0, 1).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumCapital(1, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumCapital(1, 1).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumCapital(2, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumCapital(2, 1).ToString("#,##0.00;-#,##0.00;#")</td>
            </tr>
            <tr style="font-weight:bold;">
                <td colspan="2">รวมรายได้</td>
                <td style="text-align:right;">@sumIncome(0, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumIncome(0, 1).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumIncome(1, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumIncome(1, 1).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumIncome(2, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumIncome(2, 1).ToString("#,##0.00;-#,##0.00;#")</td>
            </tr>
            <tr style="font-weight:bold;">
                <td colspan="2">รวมค่าใช้จ่าย</td>
                <td style="text-align:right;">@sumExpense(0, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumExpense(0, 1).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumExpense(1, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumExpense(1, 1).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumExpense(2, 0).ToString("#,##0.00;-#,##0.00;#")</td>
                <td style="text-align:right;">@sumExpense(2, 1).ToString("#,##0.00;-#,##0.00;#")</td>
            </tr>
            <tr>
                <td colspan="2">สุทธิ</td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
                <td></td>
            </tr>
            <tr style="font-weight:bold;">
                <td colspan="2">สินทรัพย์</td>
                @If sumAsset(0, 0) - sumAsset(0, 1) > 0 Then
                    tmp = sumAsset(0, 0) - sumAsset(0, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumAsset(0, 0) - sumAsset(0, 1) < 0 Then
                        tmp = sumAsset(0, 1) - sumAsset(0, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If sumAsset(1, 0) - sumAsset(1, 1) > 0 Then
                    tmp = sumAsset(1, 0) - sumAsset(1, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumAsset(1, 0) - sumAsset(1, 1) < 0 Then
                        tmp = sumAsset(1, 1) - sumAsset(1, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If sumAsset(2, 0) - sumAsset(2, 1) > 0 Then
                    tmp = sumAsset(2, 0) - sumAsset(2, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumAsset(2, 0) - sumAsset(2, 1) < 0 Then
                        tmp = sumAsset(2, 1) - sumAsset(2, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
            </tr>
            <tr style="font-weight:bold;">
                <td colspan="2">หนี้สิน</td>
                @If sumLiability(0, 0) - sumLiability(0, 1) > 0 Then
                    tmp = sumLiability(0, 0) - sumLiability(0, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumLiability(0, 0) - sumLiability(0, 1) < 0 Then
                        tmp = sumLiability(0, 1) - sumLiability(0, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If sumLiability(1, 0) - sumLiability(1, 1) > 0 Then
                    tmp = sumLiability(1, 0) - sumLiability(1, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumLiability(1, 0) - sumLiability(1, 1) < 0 Then
                        tmp = sumLiability(1, 1) - sumLiability(1, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If sumLiability(2, 0) - sumLiability(2, 1) > 0 Then
                    tmp = sumLiability(2, 0) - sumLiability(2, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumLiability(2, 0) - sumLiability(2, 1) < 0 Then
                        tmp = sumLiability(2, 1) - sumLiability(2, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
            </tr>
            <tr style="font-weight:bold;">
                <td colspan="2">ส่วนของเผู้ถือหุ้น</td>
                @If sumCapital(0, 0) - sumCapital(0, 1) > 0 Then
                    tmp = sumCapital(0, 0) - sumCapital(0, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumCapital(0, 0) - sumCapital(0, 1) < 0 Then
                        tmp = sumCapital(0, 1) - sumCapital(0, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If sumCapital(1, 0) - sumCapital(1, 1) > 0 Then
                    tmp = sumCapital(1, 0) - sumCapital(1, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumCapital(1, 0) - sumCapital(1, 1) < 0 Then
                        tmp = sumCapital(1, 1) - sumCapital(1, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If sumCapital(2, 0) - sumCapital(2, 1) > 0 Then
                    tmp = sumCapital(2, 0) - sumCapital(2, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumCapital(2, 0) - sumCapital(2, 1) < 0 Then
                        tmp = sumCapital(2, 1) - sumCapital(2, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
            </tr>
            <tr style="font-weight:bold;">
                <td colspan="2">รายได้</td>
                @If sumIncome(0, 0) - sumIncome(0, 1) > 0 Then
                    tmp = sumIncome(0, 0) - sumIncome(0, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumIncome(0, 0) - sumIncome(0, 1) < 0 Then
                        tmp = sumIncome(0, 1) - sumIncome(0, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If sumIncome(1, 0) - sumIncome(1, 1) > 0 Then
                    tmp = sumIncome(1, 0) - sumIncome(1, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumIncome(1, 0) - sumIncome(1, 1) < 0 Then
                        tmp = sumIncome(1, 1) - sumIncome(1, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If sumIncome(2, 0) - sumIncome(2, 1) > 0 Then
                    tmp = sumIncome(2, 0) - sumIncome(2, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumIncome(2, 0) - sumIncome(2, 1) < 0 Then
                        tmp = sumIncome(2, 1) - sumIncome(2, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
            </tr>
            <tr style="font-weight:bold;">
                <td colspan="2">ค่าใช้จ่าย</td>
                @If sumExpense(0, 0) - sumExpense(0, 1) > 0 Then
                    tmp = sumExpense(0, 0) - sumExpense(0, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumExpense(0, 0) - sumExpense(0, 1) < 0 Then
                        tmp = sumExpense(0, 1) - sumExpense(0, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If sumExpense(1, 0) - sumExpense(1, 1) > 0 Then
                    tmp = sumExpense(1, 0) - sumExpense(1, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumExpense(1, 0) - sumExpense(1, 1) < 0 Then
                        tmp = sumExpense(1, 1) - sumExpense(1, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If sumExpense(2, 0) - sumExpense(2, 1) > 0 Then
                    tmp = sumExpense(2, 0) - sumExpense(2, 1)
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    If sumExpense(2, 0) - sumExpense(2, 1) < 0 Then
                        tmp = sumExpense(2, 1) - sumExpense(2, 0)
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
            </tr>
            <tr>
                <td colspan="2">กำไร/ขาดทุน</td>
                @If (sumExpense(0, 0) - sumExpense(0, 1)) > (sumIncome(0, 1) - sumIncome(0, 0)) Then
                    tmp = (sumExpense(0, 0) - sumExpense(0, 1)) - (sumIncome(0, 1) - sumIncome(0, 0))
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    tmp = (sumIncome(0, 1) - sumIncome(0, 0)) - (sumExpense(0, 0) - sumExpense(0, 1))
                    If tmp <> 0 Then
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If (sumExpense(1, 0) - sumExpense(1, 1)) > (sumIncome(1, 1) - sumIncome(1, 0)) Then
                    tmp = (sumExpense(1, 0) - sumExpense(1, 1)) - (sumIncome(1, 1) - sumIncome(1, 0))
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    tmp = (sumIncome(1, 1) - sumIncome(1, 0)) - (sumExpense(1, 0) - sumExpense(1, 1))
                    If tmp <> 0 Then
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
                @If (sumExpense(2, 0) - sumExpense(2, 1)) > (sumIncome(2, 1) - sumIncome(2, 0)) Then
                    tmp = (sumExpense(2, 0) - sumExpense(2, 1)) - (sumIncome(2, 1) - sumIncome(2, 0))
                    @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    @<td style="text-align:right;"></td>
                Else
                    tmp = (sumIncome(2, 1) - sumIncome(2, 0)) - (sumExpense(2, 0) - sumExpense(2, 1))
                    If tmp <> 0 Then
                        @<td style="text-align:right;"></td>
                        @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;#")</td>
                    Else
                        @<td></td>
                        @<td></td>
                    End If
                End If
            </tr>
        </tfoot>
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
        var fromCode = document.getElementById("txtFromCode").value;
        var toCode = document.getElementById("txtToCode").value;
        var dateStart = document.getElementById("txtDateStart").value;

        var url = "?Form=TrialBalance_V2&gDB=@dbName&SRC=@dbSource&DateStart=" + dateStart + "&DateFrom=" + dateFrom + "&DateTo=" + dateTo + "&FromCode=" + fromCode + "&ToCode=" + toCode;
        window.location.href = url;
    }
    function PrintJournal() {
        var dateFrom = document.getElementById("txtDateFrom").value;
        var dateTo = document.getElementById("txtDateTo").value;
        var url = "?Form=ReportJournal&DB=@dbName&SRC=@dbSource&DateFrom=" + dateFrom + "&DateTo=" + dateTo;
        window.location.href = url;
    }
</script>
