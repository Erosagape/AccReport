<style>
    #topMenu {
        display: none;
    }
</style>
@Code
    Layout = "~/Views/Shared/A4.vbhtml"
    ViewData("Title") = "FormGL"
    Dim docno As String = ""
    If Not Request.QueryString("Code") Is Nothing Then
        docno = Request.QueryString("Code")
    End If
    Dim dbName = ViewBag.JobDatabase
    If Not Request.QueryString("DB") Is Nothing Then
        dbName = Request.QueryString("DB")
    End If
    Dim dbSource = ViewBag.AccDatabase
    If Not Request.QueryString("SRC") Is Nothing Then
        dbSource = Request.QueryString("SRC")
    End If
    Dim obj = New AccReport.CUtil(ViewBag.WebIP, dbSource)
    Dim sql = "
select * from vJournal_All where JournalNo='{0}' order by Debit DESC,AccName,ItemNo
"

    Dim dt = obj.GetDataFromSQL(String.Format(sql, docno))
    Dim voucherNo As String = ""
    Dim effectiveDate As String = ""
    Dim description As String = ""
    Dim entryBy As String = ""
    Dim totalDebit As Double = 0
    Dim totalCredit As Double = 0
    Dim totalRows As Integer = 10
    If dt.Rows.Count > 0 Then
        voucherNo = dt.Rows(0)("JournalNo").ToString()
        effectiveDate = Convert.ToDateTime(dt.Rows(0)("EffectiveDate")).ToString("dd/MM/yyyy")
        description = dt.Rows(0)("Description").ToString()
        entryBy = dt.Rows(0)("EntryBy").ToString()
    End If
End Code
<h2>Journal Voucher / ใบลงบันทึกบัญชี</h2>
<div style="display:flex;flex-direction:row;">
    <div style="text-align: left;flex: 60%;">
        <table style="width:100%">
            <tr>
                <td><b>Description / คำอธิบาย : </b><br>@description</td>
            </tr>
        </table>
    </div>
    <div style="text-align:right;flex:40%;">
        <table style="width:100%">
            <tr>
                <td><b>Voucher No / เลขที่เอกสาร :</b><br><a href="?Form=Journal&SRC=@dbSource&DB=@dbName&Code=@voucherNo">@voucherNo</a></td>
            </tr>
            <tr>                
                <td><b>Effective Date / วันที่ลงบัญชี :</b><br>@effectiveDate</td>
            </tr>
        </table>
    </div>
</div>
@If voucherNo <> "" Then
    Dim chk As String=""
    Dim irow As Integer=0
    @<table border="1" style="border-width:thin;border-collapse:collapse;width:100%;">
        <thead>
            <tr>
                <th>Seq</th>
                <th>Account Code</th>
                <th>Account Name</th>
                <th>Debit</th>
                <th>Credit</th>
            </tr>
        </thead>
        <tbody>
            @If dt.Rows.Count > 0 Then
                For Each dr As Data.DataRow In dt.Rows
                    irow += 1
                    totalDebit += Convert.ToDouble(dr("Debit"))
                    totalCredit += Convert.ToDouble(dr("Credit"))                    
                    @<tr>
                        <td>
                            @irow
                        </td>
                        <td>
                            @dr("AccCode").ToString()
                        </td>
                        <td>
                            @dr("AccName").ToString() / @dr("AccRemark").ToString()
                        </td>
                        <td class="colnum">
                            @Convert.ToDouble(dr("Debit")).ToString("#,###,##0.00")
                        </td>
                        <td class="colnum">
                            @Convert.ToDouble(dr("Credit")).ToString("#,###,##0.00")
                        </td>
                    </tr>
                    Next
            End If
            @For i As Integer = 1 To totalRows - dt.Rows.Count
                @<tr>
                    <td><br /></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                </tr>
            Next
        </tbody>
        <tfoot>
            <tr>
		<td colspan="3">
    			<div style="display:flex; align-items:center;">
        			<span>TOTAL</span>
        			<label id="totalText" style="flex:1; text-align:center;"></label>
    			</div>
		</td>
                <td Class="colnum">@totalDebit.ToString("#,###,##0.00")</td>
                <td Class="colnum">@totalCredit.ToString("#,###,##0.00")</td>
            </tr>
        </tfoot>
    </table>
    @<table border="1" style="border-width:thin;width:100%;border-collapse:collapse;text-align:center;">
         <tr>
             <td> ผู้บันทึกบัญชี / Entry By</td>
             <td> ผู้ตรวจสอบ / Check By</td>
             <td> ผู้อนุมัติ / Approve By</td>
         </tr>
        <tr>
            <td> <br /><br /><br /></td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td>@entryBy</td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td></td>
            <td> พนักงานบัญชี / Accountant</td>
            <td> ผู้จัดการฝ่ายบัญชี / Account Manager</td>
        </tr>
    </table>
End If

<script src="~/Scripts/Util.js"></script>
<script>
     (function () {
        var total = @totalDebit.ToString("0.00");
        var text = CNumThai(total);
        document.getElementById("totalText").innerText =text;
     })();
</script>