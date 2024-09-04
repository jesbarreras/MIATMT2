Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class FrmEditCustomer

    Private myData As DataTable
    Private Sub FrmEditCustomer_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        loadCustomer()

        readyGrid()
    End Sub

    Private Sub loadCustomer()

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblCustomer WHERE fldId = '" & txtId.Text & "'")

        If row IsNot Nothing Then

            txtCode.Text = Convert.ToString(row.Item("fldCustomerCode"))
            txtName.Text = Convert.ToString(row.Item("fldCustomerName"))
            txtCompanyName.Text = Convert.ToString(row.Item("fldDescription"))
            txtTIN.Text = Convert.ToString(row.Item("fldTIN"))
            txtLocation.Text = Convert.ToString(row.Item("fldLocation"))
            txtDestination.Text = Convert.ToString(row.Item("fldDestination"))
            txtTradeTerms.Text = Convert.ToString(row.Item("fldTradeTerms"))
            txtPaymentTerms.Text = Convert.ToString(row.Item("fldPaymentTerms"))
            txtBusinessType.Text = Convert.ToString(row.Item("fldBusinessType"))

        End If

    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldFirstName As New GridViewTextBoxColumn("First Name")
        fldFirstName.FieldName = "fldFirstName"
        fldFirstName.Width = 100
        gvData.Columns.Add(fldFirstName)

        Dim fldMiddleName As New GridViewTextBoxColumn("Middle Name")
        fldMiddleName.FieldName = "fldMiddleName"
        fldMiddleName.Width = 100
        gvData.Columns.Add(fldMiddleName)

        Dim fldLastName As New GridViewTextBoxColumn("Last Name")
        fldLastName.FieldName = "fldLastName"
        fldLastName.Width = 100
        gvData.Columns.Add(fldLastName)

        Dim fldAddress As New GridViewTextBoxColumn("Address")
        fldAddress.FieldName = "fldAddress"
        fldAddress.Width = 200
        gvData.Columns.Add(fldAddress)

        Dim fldDepartment As New GridViewTextBoxColumn("Department")
        fldDepartment.FieldName = "fldDepartment"
        fldDepartment.Width = 150
        gvData.Columns.Add(fldDepartment)

        Dim fldGroup As New GridViewTextBoxColumn("Group")
        fldGroup.FieldName = "fldGroup"
        fldGroup.Width = 150
        gvData.Columns.Add(fldGroup)

        Dim fldDesignation As New GridViewTextBoxColumn("Designation")
        fldDesignation.FieldName = "fldDesignation"
        fldDesignation.Width = 150
        gvData.Columns.Add(fldDesignation)

        Dim fldTelNo As New GridViewTextBoxColumn("Tel No.")
        fldTelNo.FieldName = "fldTelNo"
        fldTelNo.Width = 100
        gvData.Columns.Add(fldTelNo)

        Dim fldFaxNo As New GridViewTextBoxColumn("Fax No.")
        fldFaxNo.FieldName = "fldFaxNo"
        fldFaxNo.Width = 100
        gvData.Columns.Add(fldFaxNo)

        Dim fldEmailAddress As New GridViewTextBoxColumn("Email")
        fldEmailAddress.FieldName = "fldEmailAddress"
        fldEmailAddress.Width = 100
        gvData.Columns.Add(fldEmailAddress)

        Dim updatePic As New GridViewCommandColumn("")
        updatePic.HeaderText = ""
        updatePic.FieldName = "updatePic"
        updatePic.Width = 150
        updatePic.DefaultText = "Update Signature"
        updatePic.UseDefaultText = True
        updatePic.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(updatePic)

        Dim delete As New GridViewCommandColumn("")
        delete.HeaderText = ""
        delete.FieldName = "delete"
        delete.Width = 100
        delete.DefaultText = "Delete"
        delete.UseDefaultText = True
        delete.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(delete)

        gvData.ReadOnly = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25

    End Sub

    Private Sub deleteContact()

        If gvData.SelectedRows.Count > 0 Then

            If RadMessageBox.Show("Are you sure you want to delete the selected record?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                Dim id As String = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)

                If KillSwitch.deleteContactPerson(id) Then

                    If bwLoadData.IsBusy = False Then

                        bwLoadData.RunWorkerAsync()

                    End If

                End If

            End If

        End If

    End Sub

    Private Sub btnSaveGeneral_Click(sender As Object, e As EventArgs) Handles btnSaveGeneral.Click

        If KillSwitch.editCustomer(txtId.Text, txtCompanyName.Text, txtTIN.Text, txtLocation.Text, txtDestination.Text, txtTradeTerms.Text, txtPaymentTerms.Text, txtBusinessType.Text) Then

            RadMessageBox.Show("Record updated successfully", "Error", MessageBoxButtons.OK, RadMessageIcon.Info)

        End If

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT * FROM tblContactPersons WHERE fldCustCode = '" & txtCode.Text & "' ")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted

        gvData.DataSource = myData

    End Sub

    Private Sub FrmEditCustomer_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub btnAddContactPerson_Click(sender As Object, e As EventArgs) Handles btnAddContactPerson.Click

        If txtFirstName.Text = String.Empty Then
            RadMessageBox.Show("Invalid first name", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)

            Exit Sub
        End If

        If txtLastName.Text = String.Empty Then
            RadMessageBox.Show("Invalid last name", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)

            Exit Sub
        End If

        If KillSwitch.addContactPerson(txtCode.Text, txtFirstName.Text, txtMiddleName.Text, txtLastName.Text, txtAddress.Text, txtDept.Text, txtGroup.Text, txtTelNo.Text, txtFaxNo.Text, txtEmail.Text, txtDesignation.Text) Then

            If bwLoadData.IsBusy = False Then

                bwLoadData.RunWorkerAsync()

            End If

            txtFirstName.Clear()
            txtMiddleName.Clear()
            txtLastName.Clear()
            txtDept.Clear()
            txtGroup.Clear()
            txtDesignation.Clear()
            txtAddress.Clear()
            txtTelNo.Clear()
            txtFaxNo.Clear()
            txtEmail.Clear()

            txtFirstName.Focus()

        End If

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles gvData.CommandCellClick

        If gvData.CurrentColumn.FieldName = "delete" Then
            deleteContact()
        Else
            If Slipknot.IsFormOpen(FrmContactSignature) Then
                FrmContactSignature.Focus()
            Else
                FrmContactSignature.txtId.Text = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)
                FrmContactSignature.Show(Me)
            End If

        End If

    End Sub
End Class
