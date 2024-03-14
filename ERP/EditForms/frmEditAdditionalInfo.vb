Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased

Public Class frmEditAdditionalInfo

    Private Sub FrmEditProcess_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        loadDropDown()
        loadData()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub

    Private Sub loadDropDown()

        'LOAD PART NO. HISTORY

        Dim dtPartNoHistory As DataTable = Slipknot.dbSelect("SP_SelectAllItemCode")

        Dim fldItemCode As New GridViewTextBoxColumn("ITEM CODE")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 160
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        Dim fldPartName As New GridViewTextBoxColumn("PART NAME")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 160
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        mcbItemCode.DataSource = dtPartNoHistory
        mcbItemCode.ValueMember = "fldItemCode"
        mcbItemCode.DisplayMember = "fldItemCode"
        mcbItemCode.MultiColumnComboBoxElement.DropDownWidth = 400

        mcbItemCode.AutoFilter = True
        mcbItemCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim itemCode As New FilterDescriptor()
        itemCode.PropertyName = "fldItemCode"
        itemCode.Operator = FilterOperator.Contains
        mcbItemCode.EditorControl.MasterTemplate.FilterDescriptors.Add(itemCode)

    End Sub

    Private Sub btnContinue_Click(sender As Object, e As EventArgs) Handles btnContinue.Click

        If mcbItemCode.SelectedValue Is Nothing Then
            RadMessageBox.Show("Please select item code properly", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbItemCode.Select()
            Exit Sub
        End If

        If txtDescription.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid description", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtDescription.Focus()
            Exit Sub
        End If

        If txtGrade.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid grade", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtGrade.Focus()
            Exit Sub
        End If

        If txtMadeBy.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid made by", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtMadeBy.Focus()
            Exit Sub
        End If

        If KillSwitch.editAdditionalInfo(txtID.Text, mcbItemCode.SelectedValue, txtDescription.Text, txtGrade.Text, txtMadeBy.Text) Then
            If frmAdditionalInfo.bwLoadData.IsBusy = False Then

                frmAdditionalInfo.bwLoadData.RunWorkerAsync()
            End If
        End If
    End Sub
    Private Sub loadData()

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblItemCodeAdditionalInfo WHERE fldId = '" & txtID.Text & "'")

        If row IsNot Nothing Then

            mcbItemCode.SelectedValue = Convert.ToString(row.Item("fldItemCode"))
            txtDescription.Text = Convert.ToString(row.Item("fldDesc"))
            txtGrade.Text = Convert.ToString(row.Item("fldGrade"))
            txtMadeBy.Text = Convert.ToString(row.Item("fldMade"))

        End If

    End Sub

End Class
