@Code
    ViewBag.Title = "Withholding-Tax Lists"
    Dim dbSource = ViewBag.AccDatabase
    If Not Request.QueryString("SRC") Is Nothing Then
        dbSource = Request.QueryString("SRC")
    End If
    Dim dbname = ViewBag.JobDatabase
    If Not Request.QueryString("DB") Is Nothing Then
        dbname = Request.QueryString("DB").ToString()
    End If
    Dim debug As Boolean = False
    If Not Request.QueryString("MODE") Is Nothing Then
        debug = Request.QueryString("MODE").Equals("DEBUG")
    End If
    Dim yy As String = DateTime.Now.Year.ToString("yyyy")
    If Not Request.Form("TaxYear") Is Nothing Then
        yy = Request.Form("TaxYear").ToString
    End If
    Dim mm As String = DateTime.Now.Month.ToString()
    If Not Request.Form("TaxMonth") Is Nothing Then
        mm = Request.Form("TaxMonth").ToString
    End If
    Dim tx As String = ""
    If Not Request.Form("TaxCode") Is Nothing Then
        tx = Request.Form("TaxCode").ToString
    End If
    Dim frm As String = "7"
    If Not Request.Form("FormType") Is Nothing Then
        frm = Request.Form("FormType").ToString
    End If
    Dim ty As String = ""
    If Not Request.Form("TaxType") Is Nothing Then
        ty = Request.Form("TaxType").ToString
    End If
    Dim ta As String = ""
    If Not Request.Form("TaxAgent") Is Nothing Then
        ta = Request.Form("TaxAgent").ToString
    End If
    Dim tu As String = ""
    If Not Request.Form("TaxUser") Is Nothing Then
        tu = Request.Form("TaxUser").ToString
    End If
    Dim tr As String = "0000"
    If Not Request.Form("TaxRegister") Is Nothing Then
        tr = Request.Form("TaxRegister").ToString
    End If
    Dim tln As String = "1"
    If Not Request.Form("TaxLawNo") Is Nothing Then
        tln = Request.Form("TaxLawNo").ToString
    End If
    Dim strTaxNo As String = ""
    Dim strTaxBranch As String = "0"
    Dim strHeader As String = ""
    Dim strDetail As String = ""
    Dim strAll As String = ""
    Dim sqlH As String = ""
    Dim sqlD As String = ""
    Dim sql = "select * from Mas_AccConfig where ConfigCode='PROFILE_CONFIG'"
    Dim dt = New AccReport.CUtil(ViewBag.WebIP, dbSource).GetDataFromSQL(sql)
    If dt.Rows.Count > 0 Then
        For Each dr As Data.DataRow In dt.Rows
            If dr("ConfigKey").Equals("COMPANY_TAXNUMBER") Then
                If dr("ConfigValue").ToString() <> "" Then
                    strTaxNo = dr("ConfigValue").ToString()
                End If
            End If
            If dr("ConfigKey").Equals("COMPANY_TAXBRANCH") Then
                If dr("ConfigValue").ToString() <> "" Then
                    strTaxBranch = dr("ConfigValue").ToString()
                End If
            End If
        Next
    End If
    If Request.Form("Submit") = "" Then
    Else

        If sqlH = "" Then
            sqlH = "
select h.TaxNumber1,Convert(numeric,'0'+h.Branch1) as Branch1,h.TaxNumber2,Convert(numeric,'0'+h.Branch2) as Branch2,
count(d.DocNo) as TotalDoc,
CAST(SUM(d.PayAmount) AS DECIMAL(18, 2)) AS TotalPayAmount,
CAST(SUM(d.PayTax) AS DECIMAL(18, 2)) AS TotalPayTax,
h.TaxLawNo,h.SeqInForm
from Acc_WHTax h inner join Acc_WHTaxDetail d
on h.DocNo=d.DocNo
where not isnull(h.CancelProve,'')<>'' AND h.FormType=" & frm & " AND Year(h.DocDate)={0} AND Month(h.DocDate)={1} AND h.TaxNumber1='{2}' " & IIf(ty = "2", String.Format(" AND h.TaxNumber2='{0}' ", ta), "") & "
and h.TaxLawNo=" & tln & "
group by h.TaxNumber1,Convert(numeric,'0'+h.Branch1),h.TaxNumber2,Convert(numeric,'0'+h.Branch2),h.TaxLawNo,h.SeqInForm
"
        End If

        If sqlD = "" Then
            sqlD = "
select h.DocNo,h.TaxNumber3,Convert(numeric, '0' + h.Branch3) AS Branch3,MAX(h.TName3) AS TName3,
CAST(d.PayRate AS DECIMAL(18, 2)) AS PayRate,d.PayDate,d.PayTaxDesc,h.PayTaxType,
CAST(SUM(d.PayAmount) AS DECIMAL(18, 2)) AS PayAmount,
CAST(SUM(d.PayTax) AS DECIMAL(18, 2)) AS PayTax,h.IDCard3,d.IncType
,MAX(dbo.ProcessAddressSingle(h.TAddress3)) as Address3
FROM Acc_WHTax h
inner JOIN Acc_WHTaxDetail d ON h.DocNo = d.DocNo
WHERE NOT isnull(h.CancelProve, '') <> '' AND h.FormType = " & frm & " AND h.TaxLawNo = " & tln & " AND Year(h.DocDate) = {0}
AND Month(h.DocDate) = {1}
AND h.TaxNumber1 = '{2}'
" & IIf(ty = "2", " AND h.TaxNumber2='" & ta & "' ", "") & "
GROUP BY h.TaxNumber3,Convert(numeric, '0' + h.Branch3),h.DocNo,CAST(d.PayRate AS DECIMAL(18, 2)),
d.PayDate,d.PayTaxDesc,h.IDCard3,d.IncType,h.PayTaxType,h.TAddress3"

        End If

        Dim th = New AccReport.CUtil(ViewBag.WebIP, dbSource).GetDataFromSQL(String.Format(sqlH, yy, mm, tx))
        For Each rh As System.Data.DataRow In th.Rows
            If frm <> "1" Then
                strHeader = "H" & "|"   '#1 HEADER
                strHeader &= tr & "|"   '#2 รหัสผู้นำส่ง
                If rh("TaxNumber2").ToString <> "" Then
                    strHeader &= rh("TaxNumber2").ToString & "|"    '#3 เลขประจำตัวผู้เสียภาษีอากรผู้นำส่ง
                    strHeader &= CInt("0" & rh("Branch2").ToString).ToString("000000") & "|"    '#4 สาขาที่ผู้นำส่ง
                    strHeader &= "3" & "|"   '#5 ประเภทการนำส่ง (1=ผู้หักภาษี 2=ตัวแทน 3=ตัวกลาง 4=ยื่นรวม)
                Else
                    strHeader &= rh("TaxNumber1").ToString & "|"    '#3 เลขประจำตัวผู้เสียภาษีอากรผู้นำส่ง
                    strHeader &= CInt("0" & rh("Branch1").ToString).ToString("000000") & "|"    '#4 สาขาที่ผู้นำส่ง
                    strHeader &= "1" & "|"   '#5 ประเภทการนำส่ง (1=ผู้หักภาษี 2=ตัวแทน 3=ตัวกลาง 4=ยื่นรวม)
                End If
                If frm = "0" Then
                    strHeader &= "PND1" & "|"   '#6 ประเภทแบบภาษี PND
                End If
                If frm = "1" Then
                    strHeader &= "PND1A" & "|"   '#6 ประเภทแบบภาษี PND
                End If
                If frm = "3" Then
                    strHeader &= "PND2" & "|"   '#6 ประเภทแบบภาษี PND
                End If
                If frm = "7" Then
                    strHeader &= "PND53" & "|"   '#6 ประเภทแบบภาษี PND
                End If
                If frm = "4" Then
                    strHeader &= "PND3" & "|"   '#6 ประเภทแบบภาษี PND
                End If
                strHeader &= rh("TaxNumber1").ToString & "|"    '#7 เลขประจำตัวผู้เสียภาษีอากรผู้มีหน้าที่หักภาษี
                strHeader &= CInt("0" & rh("Branch1").ToString).ToString("000000") & "|"    '#8 สาขาที่ผู้มีหน้าที่หักภาษี
                strHeader &= "สำนักงานใหญ่" & "|"    '#9 ชื่อแผนก/ส่วน/ฝ่าย (สํานักงานใหญ่ กรณีไม่ แยกนําส่งเป็นแผนก)
	     If frm <> "3" Then
                If CInt("0" & rh("TaxLawNo").ToString) = 1 Then
                    strHeader &= "1" & "|"    '#10 มาตรา 3 เตรส
                Else
                    strHeader &= "0" & "|"    '#10 มาตรา 3 เตรส
                End If
                If CInt("0" & rh("TaxLawNo").ToString) = 2 Then
                    strHeader &= "1" & "|"    '#11 มาตรา 48 ทวิ
                Else
                    strHeader &= "0" & "|"    '#11 มาตรา 48 ทวิ
                End If
                If CInt("0" & rh("TaxLawNo").ToString) = 3 Then
                    strHeader &= "1" & "|"    '#12 มาตรา 50(3)(4)(5)
                Else
                    strHeader &= "0" & "|"    '#12 มาตรา 50(3)(4)(5)
                End If
	     End If
                strHeader &= "0" & "|"    '#13 สถานะผู้ประกอบการรายใหญ่
                If frm = "1" Then
                    strHeader &= "00|"    '#14 เดือนภาษี
                Else
                    strHeader &= CInt("0" & mm).ToString("00") & "|"    '#14 เดือนภาษี
                End If
                strHeader &= CInt("0" & yy).ToString("0000") + 543 & "|"    '#15 ปีภาษี
                strHeader &= "V" & "|"    '#16 ประเภทสาขา (V=สาขาภาษีมูลค่าเพิ่ม( S=สาขาภาษีธุรกิจเฉพาะ กรณีเป็นทั้งสอง ระบุ “V” กรณียื่นสื่อฯ ถ้าไม่มีค่าให้ระบุเป็น Null หรือ Pipe “|” ติดกัน)
                strHeader &= CInt("0" & rh("SeqInForm").ToString).ToString("00") & "|"    '#17 ประเภทการยื่นแบบ
                strHeader &= rh("TotalDoc") & "|"    '#18 รวมจำนวนราย
                strHeader &= rh("TotalPayAmount") & "|"    '#19 รวมจำนวนเงินได้ทั้งสิ้น
                strHeader &= rh("TotalPayTax") & "|"    '#20 รวมจำนวนเงินภาษีนำส่งทั้งสิ้น
                strHeader &= "0.00" & "|"    '#21 จำนวนเงินเพิ่ม
                strHeader &= rh("TotalPayTax") & "|"    '#22 จำนวนเงินยอดรวมภาษีนำส่งทั้งสิ้นและเงินเพิ่ม
                strHeader &= "0.00" & "|"    '#23 จำนวนเงินโอนผ่านธนาคาร
                strHeader &= tu & "|"    '#24 รหัส user
                strHeader &= "1" & ""    '#25 ช่องทางการยื่นแบบ
            Else

            End If

            strDetail = ""
            Dim lastDoc = ""
            Dim lastAddr = ""
            Dim rc As Integer = 0
            Dim td = New AccReport.CUtil(ViewBag.WebIP, dbSource).GetDataFromSQL(String.Format(sqlD, yy, mm, tx))
            For Each rd As System.Data.DataRow In td.Rows
                rc += 1
                Dim pDate = ""
                Try
                    Dim pDayMonth = String.Concat(CDate(rd("PayDate").ToString()).Day.ToString("00"), CDate(rd("PayDate").ToString()).Month.ToString("00"))
                    Dim pYear = CDate(rd("PayDate").ToString()).Year
                    pDate = String.Concat(pDayMonth, pYear + 543)
                Catch ex As Exception
                    pDate = rd("PayDate").ToString()
                End Try

                If strHeader <> "" Then
                    strDetail &= vbCrLf
                End If
                strDetail &= "D" & "|"  '#1 DETAIL ต้องระบุเป็น D (ตัวพิมพ์ใหญ่)
                strDetail &= rc & "|"  '#2 ลำดับที่
                strDetail &= CInt("0" & rd("Branch3").ToString).ToString("000000") & "|"    '#3 สาขาผู้หักภาษี
                If rd("TaxNumber3").ToString.Length = 13 Then
                    strDetail &= rd("TaxNumber3").ToString() & "|"    '#4 เลขประจำตัวประชาชนผู้มีเงินได้
                Else
                    strDetail &= "|"    '#4 เลขประจำตัวประชาชนผู้มีเงินได้
                End If
                If rd("TaxNumber3").ToString.Length < 13 Then
                    strDetail &= CInt("0" & rd("TaxNumber3").ToString).ToString("0000000000") & "|"    '#5 เลขประจำตัวผู้เสียภาษีอากรผู้มีเงินได้
                Else
                    strDetail &= "0000000000|"    '#5 เลขประจำตัวผู้เสียภาษีอากรผู้มีเงินได้
                End If
		If frm = "3" Then
		    strDetail &= rd("IDCard3").ToString().Trim() & "|"    '#6 เลขที่บัญชีเงินฝาก (ACC_NO) สำหรับ ภ.ง.ด.2
		End If

Dim cleanName As String = rd("TName3").ToString().Replace("บริษัท", "").Trim()

Select Case frm
    Case "1"    ' ภ.ง.ด.1ก: แยกคำนำหน้า ชื่อ นามสกุล ด้วยช่องว่าง
        Dim array = (rd("TName3").ToString().Trim() & "   ").Split(" "c)
        strDetail &= array(0) & "|"    '#6 คำนำหน้าชื่อ
        strDetail &= array(1) & "|"    '#7 ชื่อผู้มีเงินได้
        strDetail &= array(2) & "|"    '#8 ชื่อสกุลผู้มีเงินได้

    Case "3"    ' ภ.ง.ด.2: เว้นว่างชื่อ แล้วใส่ชื่อเต็มในช่อง SNAME (#8)
        strDetail &= "-|"              '#6 คำนำหน้าชื่อ
        strDetail &= "|"               '#7 ชื่อผู้มีเงินได้ (ว่าง)
        strDetail &= cleanName & "|"   '#8 ชื่อสกุลผู้มีเงินได้ (SNAME)

    Case "7"    ' ภ.ง.ด.53
        strDetail &= "บริษัท|"          '#6 คำนำหน้าชื่อ
        strDetail &= cleanName & "|"   '#7 ชื่อผู้มีเงินได้
        strDetail &= "|"               '#8 ชื่อสกุลผู้มีเงินได้ (ว่าง)

    Case Else   ' ภ.ง.ด.1 ("0") และ ภ.ง.ด.3 ("4")
        strDetail &= "-|"              '#6 คำนำหน้าชื่อ
        strDetail &= cleanName & "|"   '#7 ชื่อผู้มีเงินได้
        strDetail &= "|"               '#8 ชื่อสกุลผู้มีเงินได้ (ว่าง)
End Select
                strDetail &= pDate & "|"    '#9 วันเดือนปีที่จ่าย เงินได้รายการที่ 1
                strDetail &= rd("PayRate").ToString() & "|"    '#10 อัตราภาษี
                strDetail &= rd("PayAmount").ToString() & "|"    '#11 จำนวนเงินที่จ่าย
                strDetail &= rd("PayTax").ToString() & "|"    '#12 จำนวนเงินภาษี
                If frm = "1" Then
                    strDetail &= "1|"    '#13 ประเภทเงินได้
		ElseIf frm = "3" Then
    			Dim incTypePnd2 As String = "0"
    			Select Case rd("IncType").ToString().Trim()
        			Case "3"
            				incTypePnd2 = "1"
        			Case "4"
            				incTypePnd2 = "2"
        			Case "5", "6", "7", "8"
            				incTypePnd2 = "3"
        			Case "9", "10", "11"
            				incTypePnd2 = "4"
        			Case "12"
            				incTypePnd2 = "5"
        			Case "1", "2", "13", "14"
            				incTypePnd2 = "0"
        			Case Else
            				incTypePnd2 = "0"
    			End Select
    			strDetail &= incTypePnd2 & "|"    '#14 ประเภทเงินได้ (ภ.ง.ด.2)
		Else
    			strDetail &= rd("PayTaxDesc").ToString() & "|"    '#13 ประเภทเงินได้ (ภ.ง.ด.3/53)
		End If

                strDetail &= rd("PayTaxType").ToString() & "|"    '#14 เงื่อนไขการหักภาษี (1=หัก ณ ที่จ่าย, 2=ออกให้ตลอดไป, 3=ออกให้ครั้งเดียว ถ้าไม่มีค่าให้ระบุเป็น Null หรือ Pipe “|” ติดกัน)

                If frm <> "1" andAlso frm <>"3" Then
                    strDetail &= "00000000|"    '#15 ข้อมูลเปล่าๆ รายการ 2
                    strDetail &= "|"    '#16
                    strDetail &= "|"    '#17
                    strDetail &= "|"    '#18
                    strDetail &= "|"    '#19
                    strDetail &= "|"    '#20

                    strDetail &= "00000000|"    '#21  ข้อมูลเปล่าๆ รายการ 3
                    strDetail &= "|"    '#22
                    strDetail &= "|"    '#23
                    strDetail &= "|"    '#24
                    strDetail &= "|"    '#25
                    strDetail &= "|"    '#26
                End If
                strDetail &= rd("Address3").ToString()

                'strDetail &= "|"    '#27 ชื่ออาคาร
                'strDetail &= "|"    '#28 ห้องเลขที่
                'strDetail &= "|"    '#29 ชั้นที่
                'strDetail &= lastAddr & "|"    '#30 หมู่บ้าน
                'strDetail &= "|"    '#31  เลขที่
                'strDetail &= "|"    '#32 หมู่ที่
                'strDetail &= "|"    '#33 ตรอก/ซอย
                'strDetail &= "|"    '#34  ถนน
                'strDetail &= "|"    '#35 ตำบล/แขวง
                'strDetail &= "|"    '#36 อำเภอ/เขต
                'strDetail &= "|"    '#37  จังหวัด
                'strDetail &= "|"    '#38 รหัสไปรษณีย์
            Next
            Exit For
        Next
        strAll = strHeader & strDetail
        Dim sb As StringBuilder = New StringBuilder()
        sb.Append(strAll)
        Response.Clear()
        Response.ClearContent()
        Response.ClearHeaders()
        Response.Charset = "UTF-8"
        Response.Buffer = True
        Response.ContentType = "application/text"
        Dim fname = ""
        If frm = "7" Then
            fname &= "53"
        End If
        If frm = "4" Then
            fname &= "3"
        End If
	If frm = "3" Then
    		fname &= "2"
	End If
        If frm = "1" Then
            fname &= "1"
        End If
        fname &= "_" & strTaxNo & "_" & CInt(strTaxBranch).ToString("000000") & "_" & CInt(yy) + 543 & "_" & CInt(mm).ToString("00")
        Response.AddHeader("content-disposition", "attachment; filename=PND" & fname & "_00_00.txt")
        Response.Write(sb.ToString())
        Response.End()
    End If
End Code
<h2>WH-Tax Export</h2>
<form method="post" action="">
    <div class="row">
        <div class="col-sm-4">
            ปี ค.ศ.
        </div>
        <div class="col-sm-6">
            <input type="text" name="TaxYear" value="@yy" />
        </div>
    </div>
    <div class="row">
        <div class="col-sm-4">
            เดือน
        </div>
        <div class="col-sm-6">
            <input type="text" name="TaxMonth" value="@mm" />
        </div>
    </div>
    <div class="row">
        <div class="col-sm-4">
            Tax ID ผู้มีหน้าที่หัก ณ ที่จ่าย
        </div>
        <div class="col-sm-6">
            <input type="text" name="TaxCode" value="@tx" />
        </div>
    </div>
    <div class="row">
        <div class="col-sm-4">
            ภ.ง.ด
        </div>
        <div class="col-sm-6">
            @Code
                @<select name="FormType">
                    <option value="0" @(IIf(frm = "0", Html.AttributeEncode("selected"), ""))>1</option>
                    <option value="1" @(IIf(frm = "1", Html.AttributeEncode("selected"), ""))>1ก</option>
                    <option value="3" @(IIf(frm = "3", Html.AttributeEncode("selected"), ""))>2</option>
                    <option value="4" @(IIf(frm = "4", Html.AttributeEncode("selected"), ""))>3</option>
                    <option value="7" @(IIf(frm = "7", Html.AttributeEncode("selected"), ""))>53</option>
                </select>
            End Code
        </div>
    </div>
    <div class="row">
        <div class="col-sm-4">
            มาตรา
        </div>
        <div class="col-sm-6">
            <select name="TaxLawNo">
                <option value="0" @(IIf(tln = "0", Html.AttributeEncode("selected"), ""))>ไม่ระบุ</option>
                <option value="1" @(IIf(tln = "1", Html.AttributeEncode("selected"), ""))>3 เตรส</option>
                <option value="2" @(IIf(tln = "2", Html.AttributeEncode("selected"), ""))>65 จัดวา</option>
                <option value="3" @(IIf(tln = "3", Html.AttributeEncode("selected"), ""))>69 ทวิ</option>
                <option value="4" @(IIf(tln = "4", Html.AttributeEncode("selected"), ""))>48 ทวิ</option>
                <option value="5" @(IIf(tln = "5", Html.AttributeEncode("selected"), ""))>50 ทวิ</option>
            </select>
        </div>
    </div>
    <div class="row">
        <div class="col-sm-4">
            ประเภทการนำส่ง
        </div>
        <div class="col-sm-6">
            @Code
                If ty = "2" Then
                    @<select name="TaxType">
                        <option value="1">จ่ายตรง</option>
                        <option value="2" selected> ตัวกลาง</option>
                    </select>
                Else
                    @<select name="TaxType">
                        <option value="1" selected>จ่ายตรง</option>
                        <option value="2"> ตัวกลาง</option>
                    </select>
                End If
            End Code
        </div>
    </div>
    <div class="row">
        <div class="col-sm-4">
            Tax ID ผู้กระทำการแทน
        </div>
        <div class="col-sm-6">
            <input type="text" name="TaxAgent" value="@ta" />
        </div>
    </div>
    <div class="row">
        <div class="col-sm-4">
            รหัสลงทะเบียน/UserID
        </div>
        <div class="col-sm-6">
            <input type="text" name="TaxUser" value="@tu" />
        </div>
    </div>
    <div class="row">
        <div class="col-sm-4">
            รหัสผู้นำส่ง/Sender
        </div>
        <div class="col-sm-6">
            <input type="text" name="TaxRegister" value="@tr" />
        </div>
    </div>
    <input type="submit" name="Submit" value="Submit" />
</form>


