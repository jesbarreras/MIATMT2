Imports System.ComponentModel
Imports Telerik.Pivot.Core.Fields
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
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

        Dim id As New GridViewTextBoxColumn("ID")
        id.FieldName = "fldID"
        id.MinWidth = 60
        id.TextAlignment = ContentAlignment.MiddleCenter
        id.ReadOnly = True
        gvData.Columns.Add(id)

        Dim status As New GridViewTextBoxColumn("Status")
        status.FieldName = "status"
        status.MinWidth = 70
        status.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(status)

        Dim fldName As New GridViewComboBoxColumn("Name")
        fldName.FieldName = "fldName"
        fldName.MinWidth = 200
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

        Dim containerNo As New GridViewTextBoxColumn("Container No")
        containerNo.FieldName = "fldContainerNumber"
        containerNo.MinWidth = 150
        gvData.Columns.Add(containerNo)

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

        Dim empAdded As New GridViewTextBoxColumn("Emp. Added")
        empAdded.FieldName = "fldEmpAdded"
        empAdded.MinWidth = 150
        empAdded.ReadOnly = True
        gvData.Columns.Add(empAdded)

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

        'If cbbAdd.Text = "Add" Then

        '    Slipknot.addParameter("plID", txtPackingListName.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("customerID", mcbCustomer.SelectedValue)
        '    Slipknot.addParameter("destination", txtDestination.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("containerNo", txtContainerNo.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("_date", dtDate.Value)
        '    Slipknot.addParameter("invoiceNo", txtInvoiceNo.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("etd", ETD)
        '    Slipknot.addParameter("etaDestination", txtETADestination.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("shippedVia", drpShippedVia.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("qcInspector", txtQCInspector.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("empAdded", currentUser.Item("fldUsername"))
        '    Slipknot.addParameter("dateAdded", Now)

        '    If Slipknot.dbAED("SP_InsertHeaderPL") Then

        '        If bwLoadData.IsBusy = False Then

        '            clearFields()

        '            bwLoadData.RunWorkerAsync()
        '        End If

        '    End If

        'Else

        '    Slipknot.addParameter("parID", txtId.Text)
        '    Slipknot.addParameter("parPLID", txtPackingListName.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("parCustomerID", mcbCustomer.SelectedValue)
        '    Slipknot.addParameter("parDestination", txtDestination.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("parContainerNumber", txtContainerNo.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("parDate", dtDate.Value)
        '    Slipknot.addParameter("parInvoiceNumber", txtInvoiceNo.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("parETD", ETD)
        '    Slipknot.addParameter("parETADestination", txtETADestination.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("parShippedVia", drpShippedVia.Text.TrimStart.TrimEnd)
        '    Slipknot.addParameter("parQCInspector", txtQCInspector.Text.TrimStart.TrimEnd)

        '    If Slipknot.dbAED("SP_UpdatePakingList") Then

        '    End If

        'End If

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

    Private Sub cbbClose_Click(sender As Object, e As EventArgs) Handles cbbClose.Click

        If gvData.SelectedRows.Count > 0 Then

            If KillSwitch.isPackingListOpen(gvData.CurrentRow.Cells("fldID").Value) Then

                If RadMessageBox.Show("WARNING! Closing a packing list is irreversable, it can never be re-open again once closed. Are you sure you want to continue?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                    Slipknot.addParameter("parId", Convert.ToString(gvData.CurrentRow.Cells("fldID").Value))

                    If Slipknot.dbAED("SP_UpdateCloseHeaderPL") Then
                        gvData.CurrentRow.Cells("fldStatus").Value = "CLOSED"
                    End If
                End If

            Else
                RadMessageBox.Show("This item is already closed, no futher editing can be perform to this item", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            End If

        End If

    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If Me.gvData.SelectedRows.Count > 0 Then

            If KillSwitch.isPackingListOpen(gvData.CurrentRow.Cells("fldID").Value) Then

                Dim id As Integer = Me.gvData.SelectedRows(0).Cells("fldID").Value

                Dim result As DialogResult = RadMessageBox.Show(Me, "Please confirm to delete packing list header.", "Deleting PL Header",
                                                                MessageBoxButtons.YesNo, RadMessageIcon.Question, MessageBoxDefaultButton.Button2)

                If result = DialogResult.Yes Then

                    Try

                        Slipknot.addParameter("id", id)
                        If Slipknot.dbAED("SP_DeleteHeaderPL") Then
                            Me.gvData.SelectedRows(0).Delete()
                        End If

                    Catch ex As Exception

                        RadMessageBox.Show(Me, ex.Message, "System Error", MessageBoxButtons.OK, RadMessageIcon.Error)

                    End Try

                End If

            Else
                RadMessageBox.Show("This item is already closed, no futher editing can be perform to this item", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            End If

        End If


    End Sub

    Private Sub cbtbEdit_Click(sender As Object, e As EventArgs) Handles ctbEdit.Click

        If gvData.SelectedRows.Count > 0 Then

            If KillSwitch.isPackingListOpen(gvData.CurrentRow.Cells("fldID").Value) Then

                If Me.ctbEdit.CheckState = CheckState.Unchecked Then

                    rowIndex = gvData.CurrentRow.Index

                    ctbEdit.Text = "Cancel Editting"
                    cbbAdd.Text = "Save"
                    cbbAdd.Image = My.Resources._001_floppy_disk

                Else

                    ctbEdit.Text = "Edit"
                    cbbAdd.Text = "Add"
                    cbbAdd.Image = My.Resources._001_add
                    gvData.ReadOnly = True

                End If
            Else
                ctbEdit.CheckState = CheckState.Checked
                RadMessageBox.Show("This item is already closed, no futher editing can be perform to this item", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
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

            If Slipknot.IsFormOpen(FrmPackingListD) Then
                FrmPackingListD.Focus()
            Else
                FrmPackingListD.txtID.Text = Convert.ToString(gvData.CurrentRow.Cells("fldID").Value)
                FrmPackingListD.txtPLID.Text = Convert.ToString(gvData.CurrentRow.Cells("fldPLID").Value)
                FrmPackingListD.Show(Me)
            End If

        End If

    End Sub

    Private Sub cbbPathSettings_Click(sender As Object, e As EventArgs) Handles cbbPathSettings.Click

        If Slipknot.IsFormOpen(frmCSVPathSettings) Then
            frmCSVPathSettings.Focus()
        Else
            frmCSVPathSettings.Show(Me)
        End If

    End Sub
End Class
