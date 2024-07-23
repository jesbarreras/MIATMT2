Imports System.ComponentModel
Imports Telerik.Pivot.Core.Fields
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export
Imports Telerik.Windows.Documents.Fixed.Model.Navigation
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased

Public Class frmPL

    Private myData As DataTable
    Private rowIndex As Integer
    Private Sub FrmPackingList_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        dtpDate.Format = DateTimePickerFormat.Custom
        dtpDate.CustomFormat = "MMM dd, yyyy"
        dtpDate.Value = Today

        dtpETD.Format = DateTimePickerFormat.Custom
        dtpETD.CustomFormat = "MMM dd, yyyy"
        dtpETD.Value = Today

        loadCustomer()
        readyGrid()

    End Sub

    Private Sub loadCustomer()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblCustomer ORDER BY fldCustomerName")

        Dim fldCustomerCode As New GridViewTextBoxColumn("Code")
        fldCustomerCode.IsVisible = False
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        Dim fldCustomerName As New GridViewTextBoxColumn("Customer")
        fldCustomerName.FieldName = "fldCustomerName"
        fldCustomerName.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerName)

        Dim fldDescription As New GridViewTextBoxColumn("Description")
        fldDescription.IsVisible = False
        fldDescription.FieldName = "fldDescription"
        fldDescription.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldDescription)

        Dim fldDestination As New GridViewTextBoxColumn("Destination")
        fldDestination.IsVisible = False
        fldDestination.FieldName = "fldDestination"
        fldDestination.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldDestination)

        Dim fldLocation As New GridViewTextBoxColumn("Location")
        fldLocation.IsVisible = False
        fldLocation.FieldName = "fldLocation"
        fldLocation.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldLocation)

        Dim fldTradeTerms As New GridViewTextBoxColumn("Trade Terms")
        fldTradeTerms.IsVisible = False
        fldTradeTerms.FieldName = "fldTradeTerms"
        fldTradeTerms.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldTradeTerms)

        Dim fldPaymentTerms As New GridViewTextBoxColumn("Payment Terms")
        fldPaymentTerms.IsVisible = False
        fldPaymentTerms.FieldName = "fldPaymentTerms"
        fldPaymentTerms.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldPaymentTerms)

        Dim fldBusinessType As New GridViewTextBoxColumn("Business Type")
        fldBusinessType.IsVisible = False
        fldBusinessType.FieldName = "fldBusinessType"
        fldBusinessType.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldBusinessType)

        mcbCustomer.DataSource = dt
        mcbCustomer.DisplayMember = "fldCustomerName"
        mcbCustomer.ValueMember = "fldCustomerCode"
        mcbCustomer.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbCustomer.AutoFilter = True
        mcbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim filterName As New FilterDescriptor()
        filterName.PropertyName = "fldCustomerName"
        filterName.Operator = FilterOperator.Contains
        mcbCustomer.EditorControl.MasterTemplate.FilterDescriptors.Add(filterName)

    End Sub

    Public Sub readyGrid()

        Dim fldID As New GridViewTextBoxColumn("ID")
        fldID.FieldName = "fldID"
        fldID.MinWidth = 60
        fldID.IsVisible = False
        fldID.TextAlignment = ContentAlignment.MiddleCenter
        fldID.ReadOnly = True
        gvData.Columns.Add(fldID)

        Dim status As New GridViewTextBoxColumn("Status")
        status.FieldName = "status"
        status.MinWidth = 70
        status.IsVisible = False
        status.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(status)

        Dim fldName As New GridViewComboBoxColumn("Name")
        fldName.FieldName = "fldName"
        fldName.MinWidth = 400
        fldName.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDown
        fldName.ReadOnly = True
        gvData.Columns.Add(fldName)

        Dim customer As New GridViewTextBoxColumn("Customer")
        customer.FieldName = "customer"
        customer.MinWidth = 150
        customer.ReadOnly = True
        gvData.Columns.Add(customer)

        Dim destination As New GridViewTextBoxColumn("Destination")
        destination.FieldName = "fldDestination"
        destination.MinWidth = 150
        gvData.Columns.Add(destination)

        Dim fldContainerNo As New GridViewTextBoxColumn("Container No")
        fldContainerNo.FieldName = "fldContainerNo"
        fldContainerNo.MinWidth = 150
        gvData.Columns.Add(fldContainerNo)

        Dim fldDate As New GridViewDateTimeColumn("Date")
        fldDate.FieldName = "fldDate"
        fldDate.MinWidth = 100
        fldDate.Format = DateTimePickerFormat.Custom
        gvData.Columns.Add(fldDate)
        gvData.Columns("fldDate").FormatString = "{0:MMM dd, yyyy}"

        Dim fldETD As New GridViewDateTimeColumn("ETD")
        fldETD.FieldName = "fldETD"
        fldETD.MinWidth = 100
        fldETD.Format = DateTimePickerFormat.Custom
        gvData.Columns.Add(fldETD)
        gvData.Columns("fldETD").FormatString = "{0:MMM dd, yyyy}"

        Dim etaDestination As New GridViewTextBoxColumn("ETA Destination")
        etaDestination.FieldName = "fldETADestination"
        etaDestination.MinWidth = 150
        gvData.Columns.Add(etaDestination)

        Dim shippedVia As New GridViewTextBoxColumn("Shipped Via")
        shippedVia.FieldName = "fldShippedVia"
        shippedVia.MinWidth = 150
        gvData.Columns.Add(shippedVia)

        Dim fldInspector As New GridViewTextBoxColumn("Inspector")
        fldInspector.FieldName = "fldInspector"
        fldInspector.MinWidth = 150
        gvData.Columns.Add(fldInspector)

        Dim fldAddedBy As New GridViewTextBoxColumn("Added By")
        fldAddedBy.FieldName = "fldAddedBy"
        fldAddedBy.MinWidth = 150
        fldAddedBy.ReadOnly = True
        gvData.Columns.Add(fldAddedBy)

        Dim dateAdded As New GridViewDateTimeColumn("Date Added")
        dateAdded.FieldName = "fldDateAdded"
        dateAdded.MinWidth = 150
        dateAdded.FormatString = "{0:MM/dd/yy - hh:mm tt}"
        dateAdded.ReadOnly = True
        gvData.Columns.Add(dateAdded)

        gvData.ShowFilteringRow = False
        gvData.EnableFiltering = True
        gvData.ShowGroupPanel = False
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False

    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click

        If txtPLName.Text.TrimStart.TrimEnd = String.Empty Then

            txtPLName.Focus()
            RadMessageBox.Show("Invalid PO number", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Exit Sub
        End If

        If mcbCustomer.SelectedIndex = -1 Then

            mcbCustomer.Select()
            RadMessageBox.Show("Invalid Customer", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Exit Sub
        End If

        If dtpDate.Value = Nothing Then
            RadMessageBox.Show("Please put date", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            dtpDate.Focus()

            Exit Sub
        End If

        If ddShippedVia.Text = String.Empty Then
            RadMessageBox.Show("Please select shipped via properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            ddShippedVia.Focus()

            Exit Sub
        End If

        If KillSwitch.addHeaderPL(txtPLName.Text, mcbCustomer.SelectedValue, txtDestination.Text, txtContainer.Text, dtpDate.Value, dtpETD.Value, txtETADestination.Text, ddShippedVia.Text, txtInspector.Text) Then

            If bwLoadData.IsBusy = False Then
                bwLoadData.RunWorkerAsync()
            End If

            clearTexts()

        End If

    End Sub

    Private Sub clearTexts()

        txtPLName.Clear()
        txtDestination.Clear()
        txtContainer.Clear()
        txtETADestination.Clear()
        txtInspector.Clear()

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT 
                                        T0.fldID,                                        
                                        T0.fldName,
                                        T0.fldCustomerCode,
                                        T0.fldDestination,
                                        T0.fldContainerNo,
                                        T0.fldDate,                                        
                                        T0.fldETD,
                                        T0.fldETADestination,
                                        T0.fldShippedVia,
                                        T0.fldInspector,
                                        T0.fldAddedBy,
                                        T0.fldDateAdded,
                                        (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = T0.fldCustomerCode) AS customer
                                        FROM 
                                        tblHeaderPL T0")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData
    End Sub

    Private Sub FrmPackingList_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub miEnableFiltering_Click(sender As Object, e As EventArgs) Handles miEnableFiltering.Click
        If miEnableFiltering.IsChecked Then
            gvData.ShowFilteringRow = True
        Else
            gvData.ShowFilteringRow = False
        End If
    End Sub

    Private Sub miEnableGrouping_Click(sender As Object, e As EventArgs) Handles miEnableGrouping.Click
        If miEnableGrouping.IsChecked Then
            gvData.ShowGroupPanel = True
        Else
            gvData.ShowGroupPanel = False
        End If
    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    'Private Sub cbbClose_Click(sender As Object, e As EventArgs) Handles cbbClose.Click

    '    If gvData.SelectedRows.Count > 0 Then

    '        If KillSwitch.isPackingListOpen(gvData.CurrentRow.Cells("fldID").Value) Then

    '            If RadMessageBox.Show("WARNING! Closing a packing list is irreversable, it can never be re-open again once closed. Are you sure you want to continue?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
    '                Slipknot.addParameter("parId", Convert.ToString(gvData.CurrentRow.Cells("fldID").Value))

    '                If Slipknot.dbAED("SP_UpdateCloseHeaderPL") Then
    '                    gvData.CurrentRow.Cells("fldStatus").Value = "CLOSED"
    '                End If
    '            End If

    '        Else
    '            RadMessageBox.Show("This item is already closed, no futher editing can be perform to this item", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
    '        End If

    '    End If

    'End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If Me.gvData.SelectedRows.Count > 0 Then

            Dim id As Integer = Me.gvData.SelectedRows(0).Cells("fldID").Value

            If RadMessageBox.Show(Me, "Please confirm to delete packing list.", "Warning", MessageBoxButtons.YesNo, RadMessageIcon.Question, MessageBoxDefaultButton.Button2) Then

                KillSwitch.deleteHeaderPL(id)

                If bwLoadData.IsBusy = False Then
                    bwLoadData.RunWorkerAsync()
                End If

            End If

        End If

    End Sub

    Private Sub cbbAsignPallet_Click(sender As Object, e As EventArgs) Handles cbbAsignPallet.Click

        If gvData.SelectedRows.Count > 0 Then

            If Slipknot.IsFormOpen(FrmAssignPalletNo) Then
                FrmAssignPalletNo.Focus()
            Else
                FrmAssignPalletNo.txtId.Text = Convert.ToString(gvData.CurrentRow.Cells("fldID").Value)
                FrmAssignPalletNo.Show(Me)
            End If

            'If KillSwitch.isPackingListOpen(gvData.CurrentRow.Cells("fldID").Value) Then
            '    If Slipknot.IsFormOpen(FrmAssignPalletNo) Then
            '        FrmAssignPalletNo.Focus()
            '    Else
            '        FrmAssignPalletNo.txtId.Text = Convert.ToString(gvData.CurrentRow.Cells("fldID").Value)
            '        FrmAssignPalletNo.Show(Me)
            '    End If
            'Else
            '    RadMessageBox.Show("This item is already closed, no futher editing can be perform to this item", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            'End If

        End If

    End Sub

    Private Sub cbbItems_Click(sender As Object, e As EventArgs) Handles cbbItems.Click

        If gvData.SelectedRows.Count > 0 Then

            If Slipknot.IsFormOpen(frmAddPackingList) Then
                frmAddPackingList.Focus()
            Else
                frmAddPackingList.Show(Me)
            End If

            'If Slipknot.IsFormOpen(FrmPackingListD) Then
            '    FrmPackingListD.Focus()
            'Else
            '    FrmPackingListD.txtID.Text = Convert.ToString(gvData.CurrentRow.Cells("fldID").Value)
            '    FrmPackingListD.txtPLID.Text = Convert.ToString(gvData.CurrentRow.Cells("fldPLID").Value)
            '    FrmPackingListD.Show(Me)
            'End If

        End If

    End Sub

    Private Sub cbbPathSettings_Click(sender As Object, e As EventArgs) Handles cbbPathSettings.Click

        If Slipknot.IsFormOpen(frmCSVPathSettings) Then
            frmCSVPathSettings.Focus()
        Else
            frmCSVPathSettings.Show(Me)
        End If

    End Sub

    Private Sub cbbEdit_Click(sender As Object, e As EventArgs) Handles cbbEdit.Click

        If gvData.SelectedRows.Count > 0 Then

            If Slipknot.IsFormOpen(frmAddPackingList) Then
                frmAddPackingList.Focus()
            Else
                frmAddPackingList.txtID.Text = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)
                frmAddPackingList.Show(Me)
            End If

        End If

    End Sub

    Private Sub cbbExportData_Click(sender As Object, e As EventArgs) Handles cbbExportData.Click

        If gvData.ChildRows.Count > 0 Then

            Dim spreadStreamExport As New GridViewSpreadStreamExport(Me.gvData)
            spreadStreamExport.HiddenColumnOption = HiddenOption.DoNotExport
            spreadStreamExport.HiddenRowOption = HiddenOption.DoNotExport
            spreadStreamExport.ExportVisualSettings = My.Settings.setExportVisualSettings

            SaveFileDialog1.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*"
            SaveFileDialog1.FilterIndex = 1
            SaveFileDialog1.RestoreDirectory = True

            If SaveFileDialog1.ShowDialog = DialogResult.OK Then
                AddHandler spreadStreamExport.AsyncExportProgressChanged, AddressOf SpreadStreamExport_AsyncExportProgressChanged
                AddHandler spreadStreamExport.AsyncExportCompleted, AddressOf SpreadStreamExport_AsyncExportCompleted
                spreadStreamExport.RunExportAsync(SaveFileDialog1.FileName, New SpreadStreamExportRenderer())
            End If

        End If

    End Sub

    Private Sub SpreadStreamExport_AsyncExportCompleted(ByVal sender As Object, ByVal e As AsyncCompletedEventArgs)
        RadMessageBox.Show("Export Completed", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)
    End Sub

    Private Sub SpreadStreamExport_AsyncExportProgressChanged(ByVal sender As Object, ByVal e As ProgressChangedEventArgs)
        RadProgressBarElement1.Text = e.ProgressPercentage & "%"
        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub miOthers_Click(sender As Object, e As EventArgs) Handles miOthers.Click

        If gvData.SelectedRows.Count > 0 Then

            publicText = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)

            reportType = "110"

            Dim frm As New FrmReport
            frm.Show()

        End If

    End Sub

    Private Sub miFASDetailed_Click(sender As Object, e As EventArgs) Handles miFASDetailed.Click

        If gvData.SelectedRows.Count > 0 Then

            publicText = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)

            reportType = "111"

            Dim frm As New FrmReport
            frm.Show()

        End If

    End Sub

    Private Sub gvData_SelectionChanged(sender As Object, e As EventArgs) Handles gvData.SelectionChanged

        If gvData.SelectedRows.Count > 0 Then

            Dim customer As String = Convert.ToString(gvData.CurrentRow.Cells("customer").Value)

            If customer = "FAS" Then

                miOthers.Enabled = False

                miFASDetailed.Enabled = True
                miFASSummary.Enabled = True
                miFASGrandTotal.Enabled = True

            Else

                miOthers.Enabled = True

                miFASDetailed.Enabled = False
                miFASSummary.Enabled = False
                miFASGrandTotal.Enabled = False

            End If

        End If

    End Sub

    Private Sub miFASSummary_Click(sender As Object, e As EventArgs) Handles miFASSummary.Click

        If gvData.SelectedRows.Count > 0 Then

            publicText = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)

            reportType = "112"

            Dim frm As New FrmReport
            frm.Show()

        End If

    End Sub

    Private Sub miFASGrandTotal_Click(sender As Object, e As EventArgs) Handles miFASGrandTotal.Click

        If gvData.SelectedRows.Count > 0 Then

            publicText = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)

            reportType = "113"

            Dim frm As New FrmReport
            frm.Show()

        End If

    End Sub
End Class
