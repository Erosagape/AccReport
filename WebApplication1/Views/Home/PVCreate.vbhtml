@Code
    ViewData("Title") = "PV Create"
    Dim dbSource = ViewBag.AccDatabase
    If Not Request.QueryString("SRC") Is Nothing Then
        dbSource = Request.QueryString("SRC")
    End If
    Dim dbname = ViewBag.JobDatabase
    If Not Request.QueryString("DB") Is Nothing Then
        dbname = Request.QueryString("DB").ToString()
    End If
    Dim msg As String = ""
    Dim dt As New Data.DataTable
    Dim obj = New AccReport.CUtil(ViewBag.WebIP, dbSource)
    Dim bConn = obj.IsConnect()
    If Not Request.Form("submit") Is Nothing Then
        Dim sql As String = "
EXEC [dbo].[Insert_QuickBuyService] 
'{0}'
,'{1}'
,'{2}'
,'{3}'
,{4}
,{5}
,'{6}'
,'{7}'
,{8}
,{9}
,'{10}'
,'{11}'
,'{12}'
,'{13}'
,{14}
,'{15}'
,{16}
,{17}
,'{18}'
,'{19}'
"
        sql = String.Format(sql,
            ViewBag.User,
            Request.Form("docdate"),
            Request.Form("jvnote"),
            Request.Form("pjname"),
            Request.Form("price"),
            Request.Form("rate"),
            Request.Form("curr"),
            Request.Form("unit"),
            Request.Form("vatrate"),
            Request.Form("whtrate"),
            Request.Form("taxno"),
            Request.Form("taxbranch"),
            Request.Form("taxname"),
            Request.Form("taxfulladdress"),
            Request.Form("taxpnd"),
            Request.Form("lawno"),
            Request.Form("inctype"),
            Request.Form("taxtype"),
            Request.Form("acc1"),
            Request.Form("acc2")
        )
        dt = obj.GetDataFromSQL(sql)
        msg = obj.Message
        If msg = "" Then
            msg = "Create Voucher [" & dt.Rows(0)(0) & "] Successfully"
        End If
    End If
End Code
<h2>Payment Voucher Create / สร้างใบสำคัญจ่ายแบบด่วน</h2>
<div class="modal fade" id="mdlSelect">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                Select Account Code
            </div>
            <div class="modal-body">
                <table class="table table-responsive" border="1">
                    <thead>
                        <tr>
                            <th>#</th>
                            <th>Code</th>
                            <th>Name</th>
                        </tr>
                    </thead>
                    <tbody>
                        @Code
                            dt = obj.GetDataFromSQL("SELECT * FROM Mas_AccCode")
                            If dt.Rows.Count > 1 Then
                                For Each dr As Data.DataRow In dt.Rows
                                    @<tr>
                                        <td>
                                            <input type="button" class="btn btn-warning" onclick="SetData('@dr("AccCode").ToString()')" value="Select" data-dismiss="modal" />
                                        </td>
                                        <td>
                                            @dr("AccCode").ToString()
                                        </td>
                                        <td>
                                            @dr("AccName").ToString()
                                        </td>
                                    </tr>
                                Next
                            End If
                        End Code
                    </tbody>
                </table>
            </div>
            <div class="modal-footer">
                <input class="btn btn-danger" value="X" data-dismiss="modal" />
            </div>
        </div>
    </div>
</div>
<form action="" method="post">
    <input type="hidden" name="userid" value="@ViewBag.User" />
    <div class="row">
        <div class="col-sm-6">
            <div class="row">
                <div class="col-sm-4">
                    วันที่ / Date
                </div>
                <div class="col-sm-8">
                    <input type="date" name="docdate" class="form-control" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    วัตถุประสงค์ / Description
                </div>
                <div class="col-sm-8">
                    <input type="text" name="jvnote" class="form-control" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    <a href="#" data-toggle="modal" data-target="#mdlSelect" onclick="SetRowReturn(1)">Debit</a>
                </div>
                <div class="col-sm-8">
                    <input type="text" name="acc1" class="form-control" id="acc1" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    <a href="#" data-toggle="modal" data-target="#mdlSelect" onclick="SetRowReturn(2)">Credit</a>
                </div>
                <div class="col-sm-8">
                    <input type="text" name="acc2" class="form-control" id="acc2" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    ค่าใช้จ่าย / Expense Name
                </div>
                <div class="col-sm-8">
                    <input type="text" name="pjname" class="form-control" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    หน่วยบริการ / Service Unit
                </div>
                <div class="col-sm-8">
                    <input type="text" name="unit" class="form-control" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    ราคา / Unit Price
                </div>
                <div class="col-sm-8">
                    <input type="number" name="price" class="form-control" inputmode="decimal" step="any" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    สกุลเงิน / Currency
                </div>
                <div class="col-sm-8">
                    <input type="text" name="curr" class="form-control" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    อัตราแลกเปลี่ยน / Rate
                </div>
                <div class="col-sm-8">
                    <input type="number" name="rate" class="form-control" inputmode="decimal" step="any" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    อัตราภาษีมูลค่าเพิ่ม / VAT Rate
                </div>
                <div class="col-sm-8">
                    <input type="number" name="vatrate" class="form-control" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    อัตราภาษีหัก ณ ที่จ่าย / WHT Rate
                </div>
                <div class="col-sm-8">
                    <input type="number" name="whtrate" class="form-control" />
                </div>
            </div>
        </div>
        <div class="col-sm-6">
            <div class="row">
                <div class="col-sm-4">
                    เลขผู้เสียภาษี / Tax-Reference
                </div>
                <div class="col-sm-8">
                    <input type="text" name="taxno" class="form-control" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    สาขา / branch
                </div>
                <div class="col-sm-8">
                    <input type="text" name="taxbranch" class="form-control" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    ชื่อผู้เสียภาษี / Name
                </div>
                <div class="col-sm-8">
                    <input type="text" name="taxname" class="form-control" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    ที่อยู่ / Address
                </div>
                <div class="col-sm-8">
                    <input type="text" name="taxfulladdress" class="form-control" />
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    ภ.ง.ด
                </div>
                <div class="col-sm-8">
                    <select id="txtFormType" name="taxpnd" class="form-control dropdown">
                        <option value="1">
                            ภ.ง.ด. 1
                        </option>
                        <option value="2">
                            ภ.ง.ด. 2
                        </option>
                        <option value="3">
                            ภ.ง.ด. 3
                        </option>
                        <option value="53">
                            ภ.ง.ด. 53
                        </option>
                    </select>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    ประเภทเงินได้
                </div>
                <div class="col-sm-8">
                    <select id="txtIncType" name="inctype" class="form-control dropdown">
                        <option value="1">
                            1.เงินเดือน ค่าจ้าง เบี้ยเลี้ยง โบนัส ฯลฯ ตามมาตรา 40(1)
                        </option>
                        <option value="2">
                            2.ค่าธรรมเนียม ค่านายหน้า ฯลฯ ตามมาตรา 40(2)
                        </option>
                        <option value="3">
                            3.ค่าแห่งลิขสิทธิ์ ฯลฯ ตามมาตรา 40(1)
                        </option>
                        <option value="4">
                            4.(ก)ค่าดอกเบี้ย ฯลฯ ตามมาตรา 40(4)(ก)
                        </option>
                        <option value="5">
                            4.(ข)(1)เงินปันผลเงินส่วนแบ่งกำไร (1.1) ร้อยละ 30
                        </option>
                        <option value="6">
                            4.(ข)(1)เงินปันผลเงินส่วนแบ่งกำไร (1.2) ร้อยละ 25
                        </option>
                        <option value="7">
                            4.(ข)(1)เงินปันผลเงินส่วนแบ่งกำไร (1.3) ร้อยละ 20
                        </option>
                        <option value="8">
                            4.(ข)(1)เงินปันผลเงินส่วนแบ่งกำไร (1.4) อัตราอื่นๆ
                        </option>
                        <option value="9">
                            4.(ข)(2)กรณีผู้รับเงินปันผลไม่ได้รับเครดิตภาษีเพราะกิจการได้รับยกเว้น
                        </option>
                        <option value="10">
                            4.(ข)(3)เงินปันผลหรือส่วนแบ่งกำไรที่ได้รับยกเว้นไม่ต้องนำรวมมาคำนวณ
                        </option>
                        <option value="11">
                            4.(ข)(4)กำไรที่รับรู้ทางบัญชีโดยวิธีส่วนได้เสีย
                        </option>
                        <option value="12">
                            4.(ข)(5)อื่นๆ (ระบุ)
                        </option>
                        <option value="13">
                            5.การจ่ายเงินได้ที่ต้องหักภาษี ณ ที่จ่ายตามคำสั่งกรมสรรพากรที่ออกตาม มาตรา 3 เตรส
                        </option>
                        <option value="14">
                            6.อื่นๆ (ระบุ)
                        </option>
                    </select>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    มาตรา
                </div>
                <div class="col-sm-8">
                    <select name="lawno" class="form-control dropdown">
                        <option value="01" selected>3 เตรส</option>
                        <option value="02">65 จัดวา</option>
                        <option value="03">69 ทวิ</option>
                        <option value="04">48 ทวิ</option>
                        <option value="5">50 ทวิ</option>
                    </select>
                </div>
            </div>
            <div class="row">
                <div class="col-sm-4">
                    ประเภทการหัก
                </div>
                <div class="col-sm-8">
                    <select name="taxtype" class="form-control dropdown">
                        <option value="1">หัก ณ ที่จ่าย</option>
                        <option value="2">ออกภาษีให้ตลอดไป</option>
                        <option value="3">ออกภาษีให้ครั้งเดียว</option>
                        <option value="4">อื่นๆ (ระบุ)</option>
                    </select>
                </div>
            </div>
        </div>
    </div>
    <input type="submit" value="Confirm" name="submit" class="btn btn-success" />
</form>
@msg
<script type="text/javascript">
    var msg = '@msg';
    if (msg !== '') {
        alert(msg);
    }
    var rowid = 0;
    function SetRowReturn(id) {
        rowid = id;
    }
    function SetData(code) {        
        document.getElementById("acc" + rowid).value = code;
    }
</script>