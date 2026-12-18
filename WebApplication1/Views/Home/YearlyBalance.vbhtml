<style>
    #topMenu {
        display: none;
    }

    table {
        font-size: 10px;
    }
</style>
@Code
    Layout = "~/Views/Shared/A4_Landscape.vbhtml"
    ViewData("Title") = "Monthly Balance"
    Dim dbName = ViewBag.JobDatabase
    If Not Request.QueryString("DB") Is Nothing Then
        dbName = Request.QueryString("DB")
    End If
    Dim dbSource = ViewBag.AccDatabase
    If Not Request.QueryString("SRC") Is Nothing Then
        dbSource = Request.QueryString("SRC")
    End If
    Dim lang = "TH"
    If Not Request.QueryString("LANG") Is Nothing Then
        lang = Request.QueryString("LANG")
    End If
    Dim filter As String = ""
    If Not Request.QueryString("FILTER") Is Nothing Then
        filter = Request.QueryString("FILTER")
    End If
    Dim sql As String = ""

    sql = "
select distinct Period from vSum_BalanceMonthly
order by Period DESC
"
    Dim obj = New AccReport.CUtil(ViewBag.WebIP, dbSource)
    Dim dt = obj.GetDataFromSQL(sql)
    Dim period = ""
    Dim nextpage = ""
    If Not Request.QueryString("Period") Is Nothing Then
        period = Request.QueryString("Period")
    Else
        If dt.Rows.Count > 0 Then
            period = dt.Rows(0)(0).ToString()
        End If
    End If
    Dim dateFrom = New Date(period, 1, 1).ToString("yyyy-MM-dd")
    Dim dateTo = DateAdd("d", -1, New Date(Convert.ToInt32(period) + 1, 1, 1)).ToString("yyyy-MM-dd")

End Code
<div class="container">
    <h2>งบทดลอง 12 เดือน</h2>
    @If dt.Rows.Count > 0 Then
        @<div>
            ปี:
            <select id="cboPeriod" onchange="SetPeriod(this.value)">
                @For each dr In dt.Rows
                    If dr("Period").ToString().Equals(period) Then
                        @<option value="@dr("Period")" selected>@(Convert.ToInt32(dr("Period")) + 543)</option>
                    Else
                        @<option value="@dr("Period")">@(Convert.ToInt32(dr("Period")) + 543)</option>
                    End If
                Next
            </select>
            กรองเอกสาร JV :
            <select id="cboFilter" onchange="SetFilter(this.value)">
                <option value="">ALL</option>
                <option value="PV-A" @IIf(filter = "PV-A", "selected", "")>PV-A / จ่ายเงินตามใบเบิก</option>
                <option value="AJ-A" @IIf(filter = "AJ-A", "selected", "")>AJ-A / ปิดค่าใช้จ่ายจากใบเบิก</option>
                <option value="AJ-C" @IIf(filter = "AJ-C", "selected", "")>AJ-C / ปิดค่าใช้จ่ายที่ไม่มีใบเบิก</option>
                <option value="AJ-P" @IIf(filter = "AJ-P", "selected", "")>AJ-P / ปิดค่าใช้จ่ายจากใบค่าใช้จ่าย</option>
                <option value="PI-" @IIf(filter = "PI-", "selected", "")>PI / ตั้งเจ้าหนี้</option>
                <option value="PV-P" @IIf(filter = "PV-P", "selected", "")>PV-P / จ่ายชำระหนี้</option>
                <option value="SI-" @IIf(filter = "SI-", "selected", "")>SI / ตั้งลูกหนี้</option>
                <option value="RC-" @IIf(filter = "RC-", "selected", "")>RC- / ออกใบเสร็จ</option>
                <option value="PV-R" @IIf(filter = "PV-R", "selected", "")>PV-R / เงินรับล่วงหน้าจากลูกค้า</option>
                <option value="RV-R" @IIf(filter = "RV-R", "selected", "")>RV-R  / รับชำระหนี้จากลูกค้า</option>
                <option value="AJ-R" @IIf(filter = "AJ-R", "selected", "")>AJ-R / เพิ่มหนี้-ลดหนี้</option>
                <option value="RV-A" @IIf(filter = "RV-A", "selected", "")>RV-A / รับคืนเงินทดรองจ่าย</option>
                <option value="PV-CC" @IIf(filter = "PV-CC", "selected", "")>PV-C / จ่ายเงินคืนตามใบเคลียร์</option>
                <option value="RV-CC" @IIf(filter = "RV-CC", "selected", "")>RV-C / รับคืนเงินจากใบเคลียร์</option>
            </select>
        </div>
        sql = String.Format("EXEC dbo.GetWorkSheet_ByHeader_V2 {0},'{1}',{2}", period, filter, 1)
        dt = obj.GetDataFromSQL(sql)
        If dt.Rows.Count > 0 Then
            Dim jan(7) As Double
            Dim feb(7) As Double
            Dim mar(7) As Double
            Dim apr(7) As Double
            Dim may(7) As Double
            Dim jun(7) As Double
            Dim jul(7) As Double
            Dim aug(7) As Double
            Dim sep(7) As Double
            Dim oct(7) As Double
            Dim nov(7) As Double
            Dim dec(7) As Double
            Dim tot(7) As Double
            Dim bal(7) As Double
            Dim tmp As Decimal = 0
            @<table id="myTable" border="1" class="table DataTable" style="border-collapse:collapse;">
                <thead>
                    <tr>
                        <th>รหัส</th>
                        <th>ชื่อบัญชี</th>
                        <th>ม.ค.</th>
                        <th>ก.พ.</th>
                        <th>มี.ค.</th>
                        <th>เม.ย.</th>
                        <th>พ.ค.</th>
                        <th>มิ.ย.</th>
                        <th>ก.ค.</th>
                        <th>ส.ค.</th>
                        <th>ก.ย.</th>
                        <th>ต.ค.</th>
                        <th>พ.ย.</th>
                        <th>ธ.ค.</th>
                        <th>ยกไป</th>
                    </tr>
                </thead>
                <tbody>
                    @For each dr As Data.DataRow In dt.Rows
                        jan(0) += obj.GetDouble(dr("Dr_Jan"))
                        jan(1) += obj.GetDouble(dr("Cr_Jan"))
                        feb(0) += obj.GetDouble(dr("Dr_Feb"))
                        feb(1) += obj.GetDouble(dr("Cr_Feb"))
                        mar(0) += obj.GetDouble(dr("Dr_Mar"))
                        mar(1) += obj.GetDouble(dr("Cr_Mar"))
                        apr(0) += obj.GetDouble(dr("Dr_Apr"))
                        apr(1) += obj.GetDouble(dr("Cr_Apr"))
                        may(0) += obj.GetDouble(dr("Dr_May"))
                        may(1) += obj.GetDouble(dr("Cr_May"))
                        jun(0) += obj.GetDouble(dr("Dr_Jun"))
                        jun(1) += obj.GetDouble(dr("Cr_Jun"))
                        jul(0) += obj.GetDouble(dr("Dr_Jul"))
                        jul(1) += obj.GetDouble(dr("Cr_Jul"))
                        aug(0) += obj.GetDouble(dr("Dr_Aug"))
                        aug(1) += obj.GetDouble(dr("Cr_Aug"))
                        sep(0) += obj.GetDouble(dr("Dr_Sep"))
                        sep(1) += obj.GetDouble(dr("Cr_Sep"))
                        oct(0) += obj.GetDouble(dr("Dr_Oct"))
                        oct(1) += obj.GetDouble(dr("Cr_Oct"))
                        nov(0) += obj.GetDouble(dr("Dr_Nov"))
                        nov(1) += obj.GetDouble(dr("Cr_Nov"))
                        dec(0) += obj.GetDouble(dr("Dr_Dec"))
                        dec(1) += obj.GetDouble(dr("Cr_Dec"))
                        If dr("AccCode").ToString().StartsWith("5") Or dr("AccCode").ToString().StartsWith("6") Then
                            jan(2) += obj.GetDouble(dr("Dr_Jan"))
                            feb(2) += obj.GetDouble(dr("Dr_Feb"))
                            mar(2) += obj.GetDouble(dr("Dr_Mar"))
                            apr(2) += obj.GetDouble(dr("Dr_Apr"))
                            may(2) += obj.GetDouble(dr("Dr_May"))
                            jun(2) += obj.GetDouble(dr("Dr_Jun"))
                            jul(2) += obj.GetDouble(dr("Dr_Jul"))
                            aug(2) += obj.GetDouble(dr("Dr_Aug"))
                            sep(2) += obj.GetDouble(dr("Dr_Sep"))
                            oct(2) += obj.GetDouble(dr("Dr_Oct"))
                            nov(2) += obj.GetDouble(dr("Dr_Nov"))
                            dec(2) += obj.GetDouble(dr("Dr_Dec"))
                        End If
                        If dr("AccCode").ToString().StartsWith("4") Then
                            jan(3) += obj.GetDouble(dr("Cr_Jan"))
                            feb(3) += obj.GetDouble(dr("Cr_Feb"))
                            mar(3) += obj.GetDouble(dr("Cr_Mar"))
                            apr(3) += obj.GetDouble(dr("Cr_Apr"))
                            may(3) += obj.GetDouble(dr("Cr_May"))
                            jun(3) += obj.GetDouble(dr("Cr_Jun"))
                            jul(3) += obj.GetDouble(dr("Cr_Jul"))
                            aug(3) += obj.GetDouble(dr("Cr_Aug"))
                            sep(3) += obj.GetDouble(dr("Cr_Sep"))
                            oct(3) += obj.GetDouble(dr("Cr_Oct"))
                            nov(3) += obj.GetDouble(dr("Cr_Nov"))
                            dec(3) += obj.GetDouble(dr("Cr_Dec"))
                        End If
                        If dr("AccCode").ToString().StartsWith("1") Then
                            jan(4) += obj.GetDouble(dr("Cr_Jan"))
                            feb(4) += obj.GetDouble(dr("Cr_Feb"))
                            mar(4) += obj.GetDouble(dr("Cr_Mar"))
                            apr(4) += obj.GetDouble(dr("Cr_Apr"))
                            may(4) += obj.GetDouble(dr("Cr_May"))
                            jun(4) += obj.GetDouble(dr("Cr_Jun"))
                            jul(4) += obj.GetDouble(dr("Cr_Jul"))
                            aug(4) += obj.GetDouble(dr("Cr_Aug"))
                            sep(4) += obj.GetDouble(dr("Cr_Sep"))
                            oct(4) += obj.GetDouble(dr("Cr_Oct"))
                            nov(4) += obj.GetDouble(dr("Cr_Nov"))
                            dec(4) += obj.GetDouble(dr("Cr_Dec"))
                        End If
                        If dr("AccCode").ToString().StartsWith("2") Then
                            jan(5) += obj.GetDouble(dr("Cr_Jan"))
                            feb(5) += obj.GetDouble(dr("Cr_Feb"))
                            mar(5) += obj.GetDouble(dr("Cr_Mar"))
                            apr(5) += obj.GetDouble(dr("Cr_Apr"))
                            may(5) += obj.GetDouble(dr("Cr_May"))
                            jun(5) += obj.GetDouble(dr("Cr_Jun"))
                            jul(5) += obj.GetDouble(dr("Cr_Jul"))
                            aug(5) += obj.GetDouble(dr("Cr_Aug"))
                            sep(5) += obj.GetDouble(dr("Cr_Sep"))
                            oct(5) += obj.GetDouble(dr("Cr_Oct"))
                            nov(5) += obj.GetDouble(dr("Cr_Nov"))
                            dec(5) += obj.GetDouble(dr("Cr_Dec"))
                        End If
                        If dr("AccCode").ToString().StartsWith("3") Then
                            jan(6) += obj.GetDouble(dr("Cr_Jan"))
                            feb(6) += obj.GetDouble(dr("Cr_Feb"))
                            mar(6) += obj.GetDouble(dr("Cr_Mar"))
                            apr(6) += obj.GetDouble(dr("Cr_Apr"))
                            may(6) += obj.GetDouble(dr("Cr_May"))
                            jun(6) += obj.GetDouble(dr("Cr_Jun"))
                            jul(6) += obj.GetDouble(dr("Cr_Jul"))
                            aug(6) += obj.GetDouble(dr("Cr_Aug"))
                            sep(6) += obj.GetDouble(dr("Cr_Sep"))
                            oct(6) += obj.GetDouble(dr("Cr_Oct"))
                            nov(6) += obj.GetDouble(dr("Cr_Nov"))
                            dec(6) += obj.GetDouble(dr("Cr_Dec"))
                        End If
                        bal(0) += obj.GetDouble(dr("BalDr"))
                        bal(1) += obj.GetDouble(dr("BalCr"))
                        @<tr>
                            <td>@dr("AccCode")</td>
                            <td>@dr("AccName")</td>
                            @If obj.GetDouble(dr("Dr_Jan")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',1)"> @obj.GetDouble(dr("Dr_Jan")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_Jan")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',1)">(@obj.GetDouble(dr("Cr_Jan")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("Dr_Feb")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',2)"> @obj.GetDouble(dr("Dr_Feb")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_Feb")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',2)">(@obj.GetDouble(dr("Cr_Feb")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("Dr_Mar")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',3)"> @obj.GetDouble(dr("Dr_Mar")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_Mar")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',3)">(@obj.GetDouble(dr("Cr_Mar")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("Dr_Apr")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',4)"> @obj.GetDouble(dr("Dr_Apr")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_Apr")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',4)">(@obj.GetDouble(dr("Cr_Apr")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("Dr_May")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',5)"> @obj.GetDouble(dr("Dr_May")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_May")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',5)">(@obj.GetDouble(dr("Cr_May")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("Dr_Jun")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',6)"> @obj.GetDouble(dr("Dr_Jun")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_Jun")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',6)">(@obj.GetDouble(dr("Cr_Jun")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("Dr_Jul")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',7)"> @obj.GetDouble(dr("Dr_Jul")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_Jul")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',7)">(@obj.GetDouble(dr("Cr_Jul")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("Dr_Aug")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',8)"> @obj.GetDouble(dr("Dr_Aug")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_Aug")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',8)">(@obj.GetDouble(dr("Cr_Aug")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("Dr_Sep")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',9)"> @obj.GetDouble(dr("Dr_Sep")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_Sep")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',9)">(@obj.GetDouble(dr("Cr_Sep")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("Dr_Oct")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',10)"> @obj.GetDouble(dr("Dr_Oct")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_Oct")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',10)">(@obj.GetDouble(dr("Cr_Oct")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("Dr_Nov")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',11)"> @obj.GetDouble(dr("Dr_Nov")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_Nov")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',11)">(@obj.GetDouble(dr("Cr_Nov")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("Dr_Dec")) > 0 Then
                                @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',12)"> @obj.GetDouble(dr("Dr_Dec")).ToString("#,##0.00;-#,##0.00;;") </a></td>
                            Else
                                If obj.GetDouble(dr("Cr_Dec")) > 0 Then
                                    @<td style="text-align:right;"><a href="#" onclick="PrintGL('@dr("AccCode")',12)">(@obj.GetDouble(dr("Cr_Dec")).ToString("#,##0.00;-#,##0.00;;"))</a></td>
                                Else
                                    @<td></td>
                                End If
                            End If
                            @If obj.GetDouble(dr("TotalDr")) > 0 Then
                                @<td style="text-align:right;">@obj.GetDouble(dr("TotalDr")).ToString("#,##0.00;-#,##0.00;;")</td>
                            Else
                                If obj.GetDouble(dr("TotalCr")) > 0 Then
                                    @<td style="text-align:right;">(@obj.GetDouble(dr("TotalCr")).ToString("#,##0.00;-#,##0.00;;"))</td>    
                                Else
                                    @<td></td>
                                End If
                            End If
                        </tr>
                    Next
                    @Code
                        tot(0) += (jan(0) + feb(0) + mar(0) + apr(0) + may(0) + jun(0) + jul(0) + aug(0) + sep(0) + oct(0) + nov(0) + dec(0))
                        tot(1) += (jan(1) + feb(1) + mar(1) + apr(1) + may(1) + jun(1) + jul(1) + aug(1) + sep(1) + oct(1) + nov(1) + dec(1))
                        tot(2) += (jan(2) + feb(2) + mar(2) + apr(2) + may(2) + jun(2) + jul(2) + aug(2) + sep(2) + oct(2) + nov(2) + dec(2))
                        tot(3) += (jan(3) + feb(3) + mar(3) + apr(3) + may(3) + jun(3) + jul(3) + aug(3) + sep(3) + oct(3) + nov(3) + dec(3))
                        tot(4) += (jan(4) + feb(4) + mar(4) + apr(4) + may(4) + jun(4) + jul(4) + aug(4) + sep(4) + oct(4) + nov(4) + dec(4))
                        tot(5) += (jan(5) + feb(5) + mar(5) + apr(5) + may(5) + jun(5) + jul(5) + aug(5) + sep(5) + oct(5) + nov(5) + dec(5))
                        tot(6) += (jan(6) + feb(6) + mar(6) + apr(6) + may(6) + jun(6) + jul(6) + aug(6) + sep(6) + oct(6) + nov(6) + dec(6))
                    End Code
                </tbody>
                <tfoot>
                    <tr>
                        <td colspan="2">รวมทรัพย์สิน</td>
                        <td style="text-align:right;">(@IIf(jan(4) <> 0, jan(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(feb(4) <> 0, feb(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(mar(4) <> 0, mar(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(apr(4) <> 0, apr(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(may(4) <> 0, may(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(jun(4) <> 0, jun(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(jul(4) <> 0, jul(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(aug(4) <> 0, aug(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(sep(4) <> 0, sep(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(oct(4) <> 0, oct(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(nov(4) <> 0, nov(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(dec(4) <> 0, dec(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(tot(4) <> 0, tot(4).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                    </tr>
                    <tr>
                        <td colspan="2">รวมหนี้สิน</td>
                        <td style="text-align:right;">@IIf(jan(5) <> 0, jan(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(feb(5) <> 0, feb(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(mar(5) <> 0, mar(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(apr(5) <> 0, apr(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(may(5) <> 0, may(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(jun(5) <> 0, jun(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(jul(5) <> 0, jul(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(aug(5) <> 0, aug(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(sep(5) <> 0, sep(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(oct(5) <> 0, oct(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(nov(5) <> 0, nov(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(dec(5) <> 0, dec(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(tot(5) <> 0, tot(5).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                    </tr>
                    <tr>
                        <td colspan="2">รวมทุน</td>
                        <td style="text-align:right;">@IIf(jan(6) <> 0, jan(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(feb(6) <> 0, feb(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(mar(6) <> 0, mar(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(apr(6) <> 0, apr(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(may(6) <> 0, may(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(jun(6) <> 0, jun(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(jul(6) <> 0, jul(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(aug(6) <> 0, aug(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(sep(6) <> 0, sep(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(oct(6) <> 0, oct(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(nov(6) <> 0, nov(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(dec(6) <> 0, dec(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(tot(6) <> 0, tot(6).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                    </tr>
                    <tr>
                        <td colspan="2">รวมรายได้</td>
                        <td style="text-align:right;">(@IIf(jan(3) <> 0, jan(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(feb(3) <> 0, feb(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(mar(3) <> 0, mar(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(apr(3) <> 0, apr(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(may(3) <> 0, may(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(jun(3) <> 0, jun(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(jul(3) <> 0, jul(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(aug(3) <> 0, aug(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(sep(3) <> 0, sep(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(oct(3) <> 0, oct(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(nov(3) <> 0, nov(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(dec(3) <> 0, dec(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                        <td style="text-align:right;">(@IIf(tot(3) <> 0, tot(3).ToString("#,##0.00;-#,##0.00;;"), ""))</td>
                    </tr>
                    <tr>
                        <td colspan="2">รวมค่าใช้จ่าย</td>
                        <td style="text-align:right;">@IIf(jan(2) <> 0, jan(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(feb(2) <> 0, feb(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(mar(2) <> 0, mar(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(apr(2) <> 0, apr(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(may(2) <> 0, may(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(jun(2) <> 0, jun(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(jul(2) <> 0, jul(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(aug(2) <> 0, aug(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(sep(2) <> 0, sep(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(oct(2) <> 0, oct(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(nov(2) <> 0, nov(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(dec(2) <> 0, dec(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                        <td style="text-align:right;">@IIf(tot(2) <> 0, tot(2).ToString("#,##0.00;-#,##0.00;;"), "")</td>
                    </tr>
                    <tr>
                        <td colspan="2">กำไร/ชาดทุน</td>
                        @If jan(3) > jan(2) Then
                            tmp = jan(3) - jan(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = jan(2) - jan(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If feb(3) > feb(2) Then
                            tmp = feb(3) - feb(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = feb(2) - feb(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If mar(3) > mar(2) Then
                            tmp = mar(3) - mar(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = mar(2) - mar(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If apr(3) > apr(2) Then
                            tmp = apr(3) - apr(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = apr(2) - apr(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If may(3) > may(2) Then
                            tmp = may(3) - may(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = may(2) - may(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If jun(3) > jun(2) Then
                            tmp = jun(3) - jun(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = jun(2) - jun(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If jul(3) > jul(2) Then
                            tmp = jul(3) - jul(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = jul(2) - jul(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If aug(3) > aug(2) Then
                            tmp = aug(3) - aug(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = aug(2) - aug(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If sep(3) > sep(2) Then
                            tmp = sep(3) - sep(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = sep(2) - sep(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If oct(3) > oct(2) Then
                            tmp = oct(3) - oct(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = oct(2) - oct(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If nov(3) > nov(2) Then
                            tmp = nov(3) - nov(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = nov(2) - nov(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If dec(3) > dec(2) Then
                            tmp = dec(3) - dec(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = dec(2) - dec(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                        @If tot(3) > tot(2) Then
                            tmp = tot(3) - tot(2)
                            @<td style="text-align:right;">@tmp.ToString("#,##0.00;-#,##0.00;;")</td>
                        Else
                            tmp = tot(2) - tot(3)
                            If tmp <> 0 Then
                                @<td style="text-align:right;">(@tmp.ToString("#,##0.00;-#,##0.00;;"))</td>
                            Else
                                @<td></td>
                            End If
                        End If
                    </tr>
                </tfoot>
            </table>
        End If
    End If
</div>
<script type="text/javascript">
    function CDate(dt) {
        let d = dt,
            month = '' + (d.getMonth() + 1),
            day = d.getDate(),
            year = d.getFullYear();

        if (month.length < 2) month = '0' + month;
        if (day.length < 2) day = '0' + day;

        return [year, month, day].join('-');
    }
    function PrintGL(accCode, mm) {
        var period = Number("@period");
        if (mm == 12) {
            let dateFrom = new Date(period, m, 1);
            period = period + 1;
            mm = 0;
            let dateTo = new Date(period, m + 1, 0);
            window.location.href = "?Form=GeneralLedger&SRC=@dbSource&DB=@dbName&Code=" + accCode + "&DateFrom=" + CDate(dateFrom) + "&DateTo=" + CDate(dateTo);
        } else {
            let m = mm - 1;
            let dateFrom = new Date(period, m, 1);
            let dateTo = new Date(period, m + 1, 0);
            window.location.href = "?Form=GeneralLedger&SRC=@dbSource&DB=@dbName&Code=" + accCode + "&DateFrom=" + CDate(dateFrom) + "&DateTo=" + CDate(dateTo);
        }
    }
</script>