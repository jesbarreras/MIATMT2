Imports Telerik.WinControls
Imports Telerik.WinControls.UI



Partial Class FrmTest
    Private Sub FrmTest_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        gvData.DataSource = Slipknot.dbSelectManual("SELECT fldItemCode, fldDescription FROM tblTest")

    End Sub

    Private Sub RadButton1_Click(sender As Object, e As EventArgs) Handles RadButton1.Click

        For Each row As GridViewRowInfo In gvData.Rows

            KillSwitch.updateTemp(Convert.ToString(row.Cells("fldItemCode").Value), Convert.ToString(row.Cells("fldDescription").Value))

        Next

    End Sub
End Class


