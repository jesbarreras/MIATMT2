Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export
Public Class FrmAddDemandGroup

    Private Sub FrmAddDemandGroup_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        readyGrid()

        loadSource()
        loadData()
    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.ReadOnly = True
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim demand As New GridViewTextBoxColumn("Demand")
        demand.FieldName = "fldName"
        demand.Width = 300
        gvData.Columns.Add(demand)

        Dim fldDateAdded As New GridViewDateTimeColumn("Date Added")
        fldDateAdded.FieldName = "fldDateAdded"
        fldDateAdded.ReadOnly = True
        fldDateAdded.Width = 150
        fldDateAdded.Format = DateTimePickerFormat.Custom
        fldDateAdded.CustomFormat = "MMM dd, yyyy hh:mm tt"
        gvData.Columns.Add(fldDateAdded)
        gvData.Columns("fldDateAdded").FormatString = "{0:MMM dd, yyyy hh:mm tt}"
        gvData.Columns("fldDateAdded").ExcelExportType = DisplayFormatType.LongDateTime
        gvData.Columns("fldDateAdded").ExcelExportFormatString = "{0:MMM dd, yyyy hh:mm tt}"

        Dim fldAddedBy As New GridViewTextBoxColumn("Added By")
        fldAddedBy.FieldName = "fldAddedBy"
        fldAddedBy.ReadOnly = True
        fldAddedBy.Width = 100
        gvData.Columns.Add(fldAddedBy)

        Dim delete As New GridViewCommandColumn()
        delete.HeaderText = ""
        delete.UseDefaultText = True
        delete.DefaultText = "Delete"
        delete.Width = 100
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

    Private Sub loadSource()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldId, fldName FROM tblPPDSH")

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.Width = 160
        mcbSource.MultiColumnComboBoxElement.Columns.Add(fldId)

        Dim fldName As New GridViewTextBoxColumn("Name")
        fldName.FieldName = "fldName"
        fldName.Width = 160
        mcbSource.MultiColumnComboBoxElement.Columns.Add(fldName)

        mcbSource.DataSource = dt
        mcbSource.ValueMember = "fldId"
        mcbSource.DisplayMember = "fldName"
        mcbSource.MultiColumnComboBoxElement.DropDownWidth = 400

        mcbSource.AutoFilter = True
        mcbSource.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim FilterName As New FilterDescriptor()
        FilterName.PropertyName = "fldName"
        FilterName.Operator = FilterOperator.Contains
        mcbSource.EditorControl.MasterTemplate.FilterDescriptors.Add(FilterName)

    End Sub

    Private Sub loadData()

        Dim dr As DataRow = Slipknot.rowSelectManual("SELECT fldGroupName FROM tblDemandGroup WHERE fldId = '" & txtId.Text & "' ")

        If dr IsNot Nothing Then

            txtGroupName.Text = Convert.ToString(dr.Item("fldGroupName"))

            Dim dt As DataTable = Slipknot.dbSelectManual("SELECT
                                                           T0.fldId,
                                                           T0.fldDateAdded,
                                                           T0.fldAddedBy,
                                                           T1.fldName
                                                           FROM tblDemandGroupItems T0
                                                           LEFT JOIN tblPPDSH T1 ON T0.fldItemId = T1.fldId
                                                           WHERE T0.fldMainId = '" & txtId.Text & "' ")

            gvData.DataSource = dt

        End If

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If mcbSource.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select demand properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Exit Sub
        End If

        If KillSwitch.addDemandGroupItem(txtId.Text, Convert.ToString(mcbSource.SelectedValue)) Then
            loadData()
        End If

    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles gvData.CommandCellClick

        If RadMessageBox.Show("Are you you want to delete the selected record?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            If KillSwitch.deleteDemandGroupItem(Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)) Then

                loadData()

            End If

        End If

    End Sub
End Class
