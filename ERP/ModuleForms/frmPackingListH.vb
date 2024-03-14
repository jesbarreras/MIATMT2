Imports System.ComponentModel
Imports FEAPNS.MRPI
Imports Telerik.Pivot.Core.Fields
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.Windows.Documents.Fixed.Model.Navigation
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased

Public Class frmPackingListH

    Private myData As DataTable
    Private rowIndex As Integer
    Private Sub FrmPackingList_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        dtDate.Format = DateTimePickerFormat.Custom
        dtDate.CustomFormat = "MMM dd, yyyy"
        dtDate.Value = Today

        dtETD.Format = DateTimePickerFormat.Custom
        dtETD.CustomFormat = "MMM dd, yyyy"
        dtETD.Value = Today

        loadCustomer()

        readyGrid()

    End Sub

    Private Sub loadCustomer()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldId)

        Dim fldCode As New GridViewTextBoxColumn("Code")
        fldCode.FieldName = "fldCustomerCode"
        fldCode.Width = 80
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCode)

        Dim fldName As New GridViewTextBoxColumn("Name")
        fldName.FieldName = "fldCustomerName"
        fldName.Width = 350
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldName)

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblCustomer")  'PalletRelated.CallSP("SP_SelectCustomer")

        mcbCustomer.DataSource = dt
        mcbCustomer.ValueMember = "fldCustomerCode"
        mcbCustomer.DisplayMember = "fldCustomerName"
        mcbCustomer.MultiColumnComboBoxElement.DropDownWidth = 500

        mcbCustomer.AutoFilter = True
        mcbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim compositeFilter As New CompositeFilterDescriptor
        Dim code As New FilterDescriptor("fldCustomerCode", FilterOperator.Contains, "")
        Dim name As New FilterDescriptor("fldCustomerName", FilterOperator.Contains, "")

        compositeFilter.FilterDescriptors.Add(code)
        compositeFilter.FilterDescriptors.Add(name)

        compositeFilter.LogicalOperator = FilterLogicalOperator.Or
        mcbCustomer.EditorControl.FilterDescriptors.Add(compositeFilter)

    End Sub

    Public Sub readyGrid()

        Dim id As New GridViewTextBoxColumn("ID")
        id.FieldName = "fldID"
        id.MinWidth = 60
        id.TextAlignment = ContentAlignment.MiddleCenter
        id.ReadOnly = True
        gvData.Columns.Add(id)

        Dim fldStatus As New GridViewComboBoxColumn("Status")
        fldStatus.FieldName = "fldStatus"
        fldStatus.MinWidth = 70
        fldStatus.TextAlignment = ContentAlignment.MiddleCenter
        fldStatus.DataSource = New String() {"CLOSED", "OPEN"}
        gvData.Columns.Add(fldStatus)

        Dim poNo As New GridViewComboBoxColumn("PL ID")
        poNo.FieldName = "fldPLID"
        poNo.MinWidth = 150
        poNo.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDown
        'poNo.DataSource = Me.loadHeaderPL("SP_SelectHeaderPLMaster")
        'poNo.ValueMember = "fldID"
        'poNo.DisplayMember = "fldPONumber"
        poNo.ReadOnly = True
        gvData.Columns.Add(poNo)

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

        Dim _date As New GridViewDateTimeColumn("Date")
        _date.FieldName = "fldDate"
        _date.MinWidth = 150
        _date.FormatString = "{0:MM/dd/yy}"
        gvData.Columns.Add(_date)

        Dim invoiceNo As New GridViewTextBoxColumn("Invoice No")
        invoiceNo.FieldName = "fldInvoiceNumber"
        invoiceNo.MinWidth = 150
        gvData.Columns.Add(invoiceNo)

        Dim etd As New GridViewDateTimeColumn("ETD")
        etd.FieldName = "fldETD"
        etd.MinWidth = 150
        etd.FormatString = "{0:MM/dd/yy}"
        gvData.Columns.Add(etd)

        Dim etaDestination As New GridViewTextBoxColumn("ETA Destination")
        etaDestination.FieldName = "fldETADestination"
        etaDestination.MinWidth = 150
        gvData.Columns.Add(etaDestination)

        Dim shippedVia As New GridViewComboBoxColumn("Shipped Via")
        shippedVia.FieldName = "fldShippedVia"
        shippedVia.MinWidth = 150
        shippedVia.DataSource = New String() {"SEA", "AIR", "FEDEX", "DHL"}
        gvData.Columns.Add(shippedVia)

        Dim qcInspector As New GridViewTextBoxColumn("QC Inspector")
        qcInspector.FieldName = "fldQCInspector"
        qcInspector.MinWidth = 150
        gvData.Columns.Add(qcInspector)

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

        If txtPackingListName.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid packing list name", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            txtPackingListName.Focus()

            Exit Sub
        End If

        If mcbCustomer.SelectedValue Is Nothing Then
            RadMessageBox.Show("Please select customer properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            mcbCustomer.Select()

            Exit Sub
        End If

        If dtDate.Value = Nothing Then
            RadMessageBox.Show("Please put date", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            dtDate.Focus()

            Exit Sub
        End If

        'If dtETD.Value = Nothing Then
        '    RadMessageBox.Show("Please put ETD Date", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
        '    dtETD.Focus()

        '    Exit Sub
        'End If


        If drpShippedVia.Text = String.Empty Then
            RadMessageBox.Show("Please select shipped via properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            drpShippedVia.Focus()
            Exit Sub
        End If

        Dim ETD As Nullable(Of Date)

        If dtETD.Checked Then
            ETD = dtETD.Value
        Else
            ETD = Nothing
        End If

        If cbbAdd.Text = "Add" Then

            Slipknot.addParameter("plID", txtPackingListName.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("customerID", mcbCustomer.SelectedValue)
            Slipknot.addParameter("destination", txtDestination.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("containerNo", txtContainerNo.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("_date", dtDate.Value)
            Slipknot.addParameter("invoiceNo", txtInvoiceNo.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("etd", ETD)
            Slipknot.addParameter("etaDestination", txtETADestination.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("shippedVia", drpShippedVia.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("qcInspector", txtQCInspector.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("empAdded", currentUser.Item("fldUsername"))
            Slipknot.addParameter("dateAdded", Now)

            If Slipknot.dbAED("SP_InsertHeaderPL") Then

                If bwLoadData.IsBusy = False Then

                    clearFields()

                    bwLoadData.RunWorkerAsync()
                End If

            End If

        Else

            Slipknot.addParameter("parID", txtId.Text)
            Slipknot.addParameter("parPLID", txtPackingListName.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("parCustomerID", mcbCustomer.SelectedValue)
            Slipknot.addParameter("parDestination", txtDestination.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("parContainerNumber", txtContainerNo.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("parDate", dtDate.Value)
            Slipknot.addParameter("parInvoiceNumber", txtInvoiceNo.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("parETD", ETD)
            Slipknot.addParameter("parETADestination", txtETADestination.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("parShippedVia", drpShippedVia.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("parQCInspector", txtQCInspector.Text.TrimStart.TrimEnd)

            If Slipknot.dbAED("SP_UpdatePakingList") Then

            End If

        End If

    End Sub

    Private Sub clearFields()

        txtPackingListName.Clear()
        mcbCustomer.SelectedIndex = -1
        txtDestination.Clear()
        txtContainerNo.Clear()
        dtDate.SetToNullValue()
        txtInvoiceNo.Clear()
        dtETD.SetToNullValue()
        txtETADestination.Clear()
        drpShippedVia.Text = String.Empty
        txtQCInspector.Clear()

        txtPackingListName.Focus()
    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT 
                                        T0.fldID,
                                        T0.fldStatus,
                                        T0.fldPLID,
                                        T0.fldCustomerID,
                                        T0.fldDestination,
                                        T0.fldContainerNumber,
                                        T0.fldDate,
                                        T0.fldInvoiceNumber,
                                        T0.fldETD,
                                        T0.fldETADestination,
                                        T0.fldShippedVia,
                                        T0.fldQCInspector,
                                        T0.fldEmpAdded,
                                        T0.fldDateAdded,
                                        (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = T0.fldCustomerID) AS customer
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
                    GetRowForEditting()

                Else

                    ctbEdit.Text = "Edit"
                    cbbAdd.Text = "Add"
                    cbbAdd.Image = My.Resources._001_add
                    gvData.ReadOnly = True

                    clearFields()

                End If
            Else
                ctbEdit.CheckState = CheckState.Checked
                RadMessageBox.Show("This item is already closed, no futher editing can be perform to this item", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            End If

        End If

    End Sub

    Private Sub GetRowForEditting()

        If gvData.SelectedRows.Count > 0 Then

            Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblHeaderPL WHERE fldID = '" & gvData.CurrentRow.Cells("fldID").Value & "' ")

            If row IsNot Nothing Then

                txtId.Text = Convert.ToString(row.Item("fldId"))
                txtPackingListName.Text = Convert.ToString(row.Item("fldPLID"))
                mcbCustomer.SelectedValue = Convert.ToString(row.Item("fldCustomerID"))
                txtDestination.Text = Convert.ToString(row.Item("fldDestination"))
                txtContainerNo.Text = Convert.ToString(row.Item("fldContainerNumber"))
                dtDate.Value = Convert.ToDateTime(row.Item("fldDate"))
                txtInvoiceNo.Text = Convert.ToString(row.Item("fldInvoiceNumber"))

                If IsDBNull(row.Item("fldETD")) Then
                    dtETD.Value = Nothing
                    dtETD.Checked = False
                Else
                    dtETD.Value = Convert.ToDateTime(row.Item("fldETD"))
                    dtETD.Checked = True
                End If

                txtETADestination.Text = Convert.ToString(row.Item("fldETADestination"))
                drpShippedVia.Text = Convert.ToString(row.Item("fldShippedVia"))
                txtQCInspector.Text = Convert.ToString(row.Item("fldQCInspector"))

            End If

        End If

    End Sub

    Private Sub cbbAsignPallet_Click(sender As Object, e As EventArgs) Handles cbbAsignPallet.Click

        If gvData.SelectedRows.Count > 0 Then

            If KillSwitch.isPackingListOpen(gvData.CurrentRow.Cells("fldID").Value) Then
                If Slipknot.IsFormOpen(FrmAssignPalletNo) Then
                    FrmAssignPalletNo.Focus()
                Else
                    FrmAssignPalletNo.txtId.Text = Convert.ToString(gvData.CurrentRow.Cells("fldID").Value)
                    FrmAssignPalletNo.Show(Me)
                End If
            Else
                RadMessageBox.Show("This item is already closed, no futher editing can be perform to this item", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            End If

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
End Class
