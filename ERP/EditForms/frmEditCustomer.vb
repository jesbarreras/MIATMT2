Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class FrmEditCustomer
    Private Sub FrmEditCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        loadCustomer()
    End Sub

    Private Sub loadCustomer()

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblCustomer WHERE fldId = '" & txtId.Text & "'")

        If row IsNot Nothing Then

            txtCode.Text = Convert.ToString(row.Item("fldCustomerCode"))
            txtName.Text = Convert.ToString(row.Item("fldCustomerName"))
            txtCompanyName.Text = Convert.ToString(row.Item("fldDescription"))
            txtLocation.Text = Convert.ToString(row.Item("fldLocation"))
            txtAddress.Text = Convert.ToString(row.Item("fldAddress"))
            txtTelNo.Text = Convert.ToString(row.Item("fldTelNo"))
            txtFaxNo.Text = Convert.ToString(row.Item("fldFaxNo"))
            txtBusinessType.Text = Convert.ToString(row.Item("fldBusinessType"))
            txtContactPerson.Text = Convert.ToString(row.Item("fldContactPerson"))

        End If

    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        If KillSwitch.editCustomer(txtId.Text, txtCompanyName.Text, txtLocation.Text, txtAddress.Text, txtTelNo.Text, txtFaxNo.Text, txtBusinessType.Text, txtContactPerson.Text) Then
            RadMessageBox.Show("Record added successfully", "Info", MessageBoxButtons.OK, RadMessageIcon.Info)

            If FrmCustomerList.bwLoadData.IsBusy = False Then
                FrmCustomerList.bwLoadData.RunWorkerAsync()
            End If

            Exit Sub
        End If

    End Sub
End Class
