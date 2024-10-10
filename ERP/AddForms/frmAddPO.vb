Imports System.ComponentModel
Imports Telerik.Pdf
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export
Public Class frmAddPO

    Private myData As DataTable
    Private dtPL As DataTable
    Private Sub FrmEditPO_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        dtpIssuedDate.Format = DateTimePickerFormat.Custom
        dtpIssuedDate.CustomFormat = "MMM dd, yyyy"
        dtpIssuedDate.Value = Today

        dtpETA.Format = DateTimePickerFormat.Custom
        dtpETA.CustomFormat = "MMM dd, yyyy"
        dtpETA.Value = Today

        dtpETDFEAP.Format = DateTimePickerFormat.Custom
        dtpETDFEAP.CustomFormat = "MMM dd, yyyy"
        dtpETDFEAP.Value = Today

        loadCustomer()
        loadBuyer()
        loadCurrency()
        loadCheckingCurrency()

        readyGrid()

        If txtID.Text <> String.Empty Then

            lblLabel.Text = "Edit PO"

            Dim fldId As New GridViewDecimalColumn("ID")
            fldId.FieldName = "fldId"
            fldId.IsVisible = False
            gvData.Columns.Add(fldId)

            Dim fldUsedQty As New GridViewDecimalColumn("Used Qty")
            fldUsedQty.FieldName = "fldUsedQty"
            fldUsedQty.Width = 100
            'fldUsedQty.ReadOnly = True
            gvData.Columns.Add(fldUsedQty)

            Dim remainingQty As New GridViewDecimalColumn("Remaining Qty")
            remainingQty.FieldName = "remainingQty"
            remainingQty.Width = 100
            remainingQty.ReadOnly = True
            gvData.Columns.Add(remainingQty)

            Dim qtyStatus As New GridViewTextBoxColumn("Quantity Status")
            qtyStatus.FieldName = "qtyStatus"
            qtyStatus.Width = 120
            qtyStatus.IsPinned = True
            qtyStatus.PinPosition = PinnedColumnPosition.Right
            gvData.Columns.Add(qtyStatus)

            cbbUpload.Text = "Edit"
            cbbUpload.Enabled = True
            cbbUpload.Image = My.Resources.sketch

            cbbPaste.Text = "Add Items"
            cbbPaste.Image = My.Resources._001_add

            txtPONo.Enabled = False
            mcbCustomer.Enabled = False

            loadData()

            dtPL = Slipknot.dbSelectManual("SELECT fldPONumber, fldCustomerPartNumber, fldQty FROM tblItemPL WHERE fldPONumber = '" & txtPONo.Text & "'")

        Else

            Dim vendorContact As DataRow = Slipknot.rowSelectManual("SELECT fldVendorContact FROM tblSettings LIMIT 1")

            If vendorContact IsNot Nothing Then
                txtVendor.Text = Convert.ToString(vendorContact.Item("fldVendorContact"))
            End If

            CommandBarStripElement1.Items.RemoveAt(0)
            CommandBarStripElement1.Items.RemoveAt(0)

        End If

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

    Private Sub loadPIC1()

        mcbPIC1.Columns.Clear()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldDesignation, fldDepartment, fldGroup, fldAddress, fldTelNo, fldFaxNo, CONCAT(fldFirstName, ' ', fldLastName) AS contactPerson FROM tblContactPersons WHERE fldCustCode = '" & mcbCustomer.SelectedValue & "' ")

        Dim contactPerson As New GridViewTextBoxColumn("Contacr Person")
        contactPerson.FieldName = "contactPerson"
        contactPerson.Width = 200
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(contactPerson)

        Dim fldDepartment As New GridViewTextBoxColumn("Department")
        fldDepartment.FieldName = "fldDepartment"
        fldDepartment.Width = 150
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldDepartment)

        Dim fldDesignation As New GridViewTextBoxColumn("Designation")
        fldDesignation.FieldName = "fldDesignation"
        fldDesignation.Width = 150
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldDesignation)

        Dim fldGroup As New GridViewTextBoxColumn("Group")
        fldGroup.FieldName = "fldGroup"
        fldGroup.Width = 150
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldGroup)

        Dim fldAddress As New GridViewTextBoxColumn("Address")
        fldAddress.FieldName = "fldAddress"
        fldAddress.Width = 200
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldAddress)

        Dim fldTelNo As New GridViewTextBoxColumn("Tel No.")
        fldTelNo.FieldName = "fldTelNo"
        fldTelNo.Width = 100
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldTelNo)

        Dim fldFaxNo As New GridViewTextBoxColumn("Fax No.")
        fldFaxNo.FieldName = "fldFaxNo"
        fldFaxNo.Width = 100
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldFaxNo)

        mcbPIC1.DataSource = dt
        mcbPIC1.DisplayMember = "contactPerson"
        mcbPIC1.ValueMember = "contactPerson"
        'mcbPIC1.MultiColumnComboBoxElement.DropDownWidth = 500
        mcbPIC1.AutoSizeDropDownToBestFit = True
        mcbPIC1.AutoSizeDropDownColumnMode = BestFitColumnMode.AllCells
        mcbPIC1.AutoSizeDropDownHeight = True

        mcbPIC1.AutoFilter = True
        mcbPIC1.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim filterName As New FilterDescriptor()
        filterName.PropertyName = "contactPerson"
        filterName.Operator = FilterOperator.Contains
        mcbPIC1.EditorControl.MasterTemplate.FilterDescriptors.Add(filterName)

    End Sub

    Private Sub loadPIC2()

        mcbPIC2.Columns.Clear()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldDesignation, fldDepartment, fldGroup, fldAddress, fldTelNo, fldFaxNo, CONCAT(fldFirstName, ' ', fldLastName) AS contactPerson FROM tblContactPersons WHERE fldCustCode = '" & mcbBuyer.SelectedValue & "' ")

        Dim contactPerson As New GridViewTextBoxColumn("Contacr Person")
        contactPerson.FieldName = "contactPerson"
        contactPerson.Width = 200
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(contactPerson)

        Dim fldDepartment As New GridViewTextBoxColumn("Department")
        fldDepartment.FieldName = "fldDepartment"
        fldDepartment.Width = 150
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldDepartment)

        Dim fldDesignation As New GridViewTextBoxColumn("Designation")
        fldDesignation.FieldName = "fldDesignation"
        fldDesignation.Width = 150
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldDesignation)

        Dim fldGroup As New GridViewTextBoxColumn("Group")
        fldGroup.FieldName = "fldGroup"
        fldGroup.Width = 150
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldGroup)

        Dim fldAddress As New GridViewTextBoxColumn("Address")
        fldAddress.FieldName = "fldAddress"
        fldAddress.Width = 200
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldAddress)

        Dim fldTelNo As New GridViewTextBoxColumn("Tel No.")
        fldTelNo.FieldName = "fldTelNo"
        fldTelNo.Width = 100
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldTelNo)

        Dim fldFaxNo As New GridViewTextBoxColumn("Fax No.")
        fldFaxNo.FieldName = "fldFaxNo"
        fldFaxNo.Width = 100
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldFaxNo)

        mcbPIC2.DataSource = dt
        mcbPIC2.DisplayMember = "contactPerson"
        mcbPIC2.ValueMember = "contactPerson"
        'mcbPIC1.MultiColumnComboBoxElement.DropDownWidth = 500
        mcbPIC2.AutoSizeDropDownToBestFit = True
        mcbPIC2.AutoSizeDropDownColumnMode = BestFitColumnMode.AllCells
        mcbPIC2.AutoSizeDropDownHeight = True

        mcbPIC2.AutoFilter = True
        mcbPIC2.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim filterName As New FilterDescriptor()
        filterName.PropertyName = "contactPerson"
        filterName.Operator = FilterOperator.Contains
        mcbPIC2.EditorControl.MasterTemplate.FilterDescriptors.Add(filterName)

        If dt.Rows.Count < 1 Then
            txtDept2.Clear()
            txtAddress2.Clear()
            txtTelNo2.Clear()
            txtFaxNo2.Clear()
        End If

    End Sub

    Private Sub loadBuyer()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblCustomer ORDER BY fldCustomerName")

        Dim fldCustomerCode As New GridViewTextBoxColumn("Code")
        fldCustomerCode.IsVisible = False
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.Width = 100
        mcbBuyer.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        Dim fldDescription As New GridViewTextBoxColumn("Description")
        fldDescription.IsVisible = False
        fldDescription.FieldName = "fldDescription"
        fldDescription.Width = 100
        mcbBuyer.MultiColumnComboBoxElement.Columns.Add(fldDescription)

        Dim fldLocation As New GridViewTextBoxColumn("Location")
        fldLocation.IsVisible = False
        fldLocation.FieldName = "fldLocation"
        fldLocation.Width = 100
        mcbBuyer.MultiColumnComboBoxElement.Columns.Add(fldLocation)

        Dim fldBusinessType As New GridViewTextBoxColumn("Business Type")
        fldBusinessType.IsVisible = False
        fldBusinessType.FieldName = "fldBusinessType"
        fldBusinessType.Width = 100
        mcbBuyer.MultiColumnComboBoxElement.Columns.Add(fldBusinessType)

        Dim fldCustomerName As New GridViewTextBoxColumn("Customer")
        fldCustomerName.FieldName = "fldCustomerName"
        fldCustomerName.Width = 100
        mcbBuyer.MultiColumnComboBoxElement.Columns.Add(fldCustomerName)

        mcbBuyer.DataSource = dt
        mcbBuyer.DisplayMember = "fldCustomerName"
        mcbBuyer.ValueMember = "fldCustomerCode"
        mcbBuyer.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbBuyer.AutoFilter = True
        mcbBuyer.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim filterName As New FilterDescriptor()
        filterName.PropertyName = "fldCustomerName"
        filterName.Operator = FilterOperator.Contains
        mcbBuyer.EditorControl.MasterTemplate.FilterDescriptors.Add(filterName)

    End Sub

    Private Sub readyGrid()

        Dim fldStatColumn As New GridViewTextBoxColumn("Status")
        fldStatColumn.FieldName = "Status"
        fldStatColumn.Width = 60
        fldStatColumn.TextAlignment = ContentAlignment.MiddleCenter
        fldStatColumn.ReadOnly = True
        fldStatColumn.IsPinned = True
        fldStatColumn.PinPosition = PinnedColumnPosition.Left
        gvData.Columns.Add(fldStatColumn)

        Dim fldItemNo As New GridViewDecimalColumn("Item No.")
        fldItemNo.FieldName = "fldItemNo"
        fldItemNo.ReadOnly = True
        fldItemNo.Width = 100
        gvData.Columns.Add(fldItemNo)

        Dim fldCustomerPartNo As New GridViewTextBoxColumn("Customer Part No.")
        fldCustomerPartNo.FieldName = "fldCustomerPartNo"
        fldCustomerPartNo.ReadOnly = True
        fldCustomerPartNo.Width = 170
        gvData.Columns.Add(fldCustomerPartNo)

        Dim fldUnitPrice1 As New GridViewDecimalColumn("Unit Price (User to FAS)")
        fldUnitPrice1.FieldName = "fldUnitPrice1"
        fldUnitPrice1.Width = 200
        fldUnitPrice1.ReadOnly = True
        gvData.Columns.Add(fldUnitPrice1)

        Dim fldUnitPrice2 As New GridViewDecimalColumn("Unit Price (FAS to FEAP)")
        fldUnitPrice2.FieldName = "fldUnitPrice2"
        fldUnitPrice2.Width = 200
        fldUnitPrice2.ReadOnly = True
        gvData.Columns.Add(fldUnitPrice2)

        Dim fldStdLot As New GridViewDecimalColumn("Std Lot")
        fldStdLot.FieldName = "fldStdLot"
        fldStdLot.Width = 110
        fldStdLot.ReadOnly = True
        gvData.Columns.Add(fldStdLot)

        Dim fldQty As New GridViewDecimalColumn("Quantity")
        fldQty.FieldName = "fldQty"
        fldQty.ReadOnly = True
        fldQty.Width = 100
        gvData.Columns.Add(fldQty)

        Dim fldRemarks As New GridViewTextBoxColumn("Remarks")
        fldRemarks.FieldName = "fldRemarks"
        fldRemarks.Width = 200
        fldRemarks.ReadOnly = True
        gvData.Columns.Add(fldRemarks)

        Dim fldWarningColumn As New GridViewTextBoxColumn("Warning")
        fldWarningColumn.FieldName = "fldWarning"
        fldWarningColumn.Width = 300
        fldWarningColumn.ReadOnly = True
        gvData.Columns.Add(fldWarningColumn)

        gvData.ReadOnly = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25

    End Sub

    Private Sub cbbPaste_Click(sender As Object, e As EventArgs) Handles cbbPaste.Click

        If BulletForMyValentine.isRW("fldModPO") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If txtID.Text = String.Empty Then

            Try

                gvData.DataSource = Nothing

                Dim table As DataTable = Slipknot.getClipboard

                Dim joinResult As IEnumerable = (From T0 In table.AsEnumerable()
                                                 Select New With
                                                 {
                                                   .fldItemNo = T0.Item(0),
                                                   .fldCustomerPartNo = T0.Item(1),
                                                   .fldUnitPrice1 = T0.Item(2),
                                                   .fldUnitPrice2 = T0.Item(3),
                                                   .fldStdLot = T0.Item(4),
                                                   .fldQty = T0.Item(5),
                                                   .fldRemarks = T0.Item(6),
                                                   .fldWarning = validateItemOnPaste(.fldCustomerPartNo),
                                                   .Status = If(.fldWarning = String.Empty, String.Empty, "NG")
                                                 }).ToList

                gvData.DataSource = joinResult

            Catch ex As Exception
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            End Try

        Else

            If Slipknot.IsFormOpen(frmImportItemPO) Then
                frmImportItemPO.Focus()
            Else
                frmImportItemPO.txtCustomer.Text = mcbCustomer.SelectedValue
                frmImportItemPO.txtPONo.Text = txtPONo.Text
                frmImportItemPO.Show(Me)
            End If

        End If

    End Sub

    Private Sub gvData_CellFormatting(sender As Object, e As Telerik.WinControls.UI.CellFormattingEventArgs) Handles gvData.CellFormatting

        If txtID.Text = String.Empty Then

            If (e.CellElement.ColumnInfo.Name = "Status" And Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = "OK") Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.LimeGreen
                e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
            ElseIf e.CellElement.ColumnInfo.Name = "Status" And Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = "NG" Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.Red
                e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
            Else
                e.CellElement.DrawFill = False
                e.CellElement.BackColor = DefaultBackColor
            End If

        Else

            If e.CellElement.RowInfo.Cells("qtyStatus").Value = "Pending" And e.CellElement.ColumnInfo.Name = "qtyStatus" Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.Red
                e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
            ElseIf e.CellElement.RowInfo.Cells("qtyStatus").Value = "Incomplete" And e.CellElement.ColumnInfo.Name = "qtyStatus" Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.Orange
                e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
            ElseIf e.CellElement.RowInfo.Cells("qtyStatus").Value = "Completed" And e.CellElement.ColumnInfo.Name = "qtyStatus" Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.Green
                e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
            ElseIf e.CellElement.RowInfo.Cells("qtyStatus").Value = "Exceeded" And e.CellElement.ColumnInfo.Name = "qtyStatus" Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.Blue
                e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
            Else
                e.CellElement.DrawFill = False
                e.CellElement.BackColor = DefaultBackColor
            End If

        End If

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString

        If txtID.Text = String.Empty Then
            countGridError()
        End If

    End Sub

    Private Function validateItemOnPaste(ByVal customerPartNo As String) As String

        validateItemOnPaste = Nothing

        Dim row As DataRow = Nothing

        row = Slipknot.rowSelectManual("SELECT fldId FROM tblItemMasterPerCustomer WHERE (fldCustomerPartNo = '" & customerPartNo & "' OR fldPartLevel = '" & customerPartNo & "') AND fldCustomerCode = '" & mcbCustomer.SelectedValue & "' ")

        If row Is Nothing Then

            validateItemOnPaste = "Customer Part No. not found in Masterlist"

            Return validateItemOnPaste
            Exit Function

        End If

        Return validateItemOnPaste
    End Function

    Private Sub validateItemOnCustomerChange(ByVal customerPartNo As String, ByVal r As GridViewRowInfo)

        r.Cells("Status").Value = ""
        r.Cells("fldWarning").Value = ""

        Dim row As DataRow = Nothing

        row = Slipknot.rowSelectManual("SELECT fldId FROM tblItemMasterPerCustomer WHERE (fldCustomerPartNo = '" & customerPartNo & "' OR fldPartLevel = '" & customerPartNo & "') AND fldCustomerCode = '" & mcbCustomer.SelectedValue & "' ")

        If row Is Nothing Then

            r.Cells("Status").Value = "NG"
            r.Cells("fldWarning").Value = "Customer Part No. not found in Masterlist"

        End If

    End Sub

    Private Sub cbbUpload_Click(sender As Object, e As EventArgs) Handles cbbUpload.Click

        If BulletForMyValentine.isRW("fldModPO") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If txtPONo.Text.TrimStart.TrimEnd = String.Empty Then

            txtPONo.Focus()
            RadMessageBox.Show("Invalid PO number", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Exit Sub
        End If

        If mcbCustomer.SelectedIndex = -1 Then

            mcbCustomer.Select()
            RadMessageBox.Show("Invalid Customer", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Exit Sub
        End If

        If mcbPIC1.SelectedIndex = -1 Then

            mcbPIC1.Select()
            RadMessageBox.Show("Invalid ship to person in charge", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Exit Sub
        End If


        If mcbBuyer.SelectedIndex = -1 Then

            mcbBuyer.Select()
            RadMessageBox.Show("Invalid Buyer", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Exit Sub
        End If

        If mcbPIC2.SelectedIndex = -1 Then

            mcbPIC2.Select()
            RadMessageBox.Show("Invalid buyer person in charge", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Exit Sub
        End If


        If txtID.Text = String.Empty Then

            If bwSave.IsBusy = False Then

                If RadMessageBox.Show("Are you sure want to upload the data?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                    If KillSwitch.addPOHeader(txtPONo.Text,
                                              mcbCustomer.SelectedValue,
                                              dtpIssuedDate.Value,
                                              txtDestination.Text,
                                              dtpETA.Value,
                                              dtpETDFEAP.Value,
                                              txtVendor.Text,
                                              txtTradeTerms.Text,
                                              txtPaymentTerms.Text,
                                              ddCurrency.Text,
                                              txtNote.Text,
                                              Convert.ToString(mcbCustomer.SelectedValue),
                                              txtCompName1.Text,
                                              mcbPIC1.SelectedValue,
                                              Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldDesignation").Value),
                                              txtDept1.Text,
                                              Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldGroup").Value),
                                              txtAddress1.Text,
                                              txtTelNo1.Text,
                                              txtFaxNo1.Text,
                                              Convert.ToString(mcbBuyer.SelectedValue),
                                              txtCompName2.Text,
                                              mcbPIC2.SelectedValue,
                                              Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldDesignation").Value),
                                              txtDept2.Text,
                                              Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldGroup").Value),
                                              txtAddress2.Text,
                                              txtTelNo2.Text,
                                              txtFaxNo2.Text,
                                              ddCurrencyChecking.Text) Then

                        cbbUpload.Enabled = False
                        cbbDeleteRow.Enabled = False
                        cbbPaste.Enabled = False

                        bwSave.RunWorkerAsync()

                    End If

                End If

            End If

        Else

            If KillSwitch.editPOHeader(txtID.Text,
                                       dtpIssuedDate.Value,
                                       txtDestination.Text,
                                       dtpETA.Value,
                                       dtpETDFEAP.Value,
                                       txtVendor.Text,
                                       txtTradeTerms.Text,
                                       txtPaymentTerms.Text,
                                       ddCurrency.Text,
                                       txtNote.Text,
                                       mcbCustomer.SelectedValue,
                                       txtCompName1.Text,
                                       mcbPIC1.SelectedValue,
                                       Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldDesignation").Value),
                                       txtDept1.Text,
                                       Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldGroup").Value),
                                       txtAddress1.Text,
                                       txtTelNo1.Text,
                                       txtFaxNo1.Text,
                                       mcbBuyer.SelectedValue,
                                       txtCompName2.Text,
                                       mcbPIC2.SelectedValue,
                                       Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldDesignation").Value),
                                       txtDept2.Text,
                                       Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldGroup").Value),
                                       txtAddress2.Text,
                                       txtTelNo2.Text,
                                       txtFaxNo2.Text,
                                       ddCurrencyChecking.Text) Then

                Dim id As String
                Dim unitPrice1 As Decimal
                Dim unitPrice2 As Decimal
                Dim stdLot As Decimal
                Dim qty As Decimal
                Dim remarks As String

                For Each row As GridViewRowInfo In gvData.Rows

                    id = Convert.ToString(row.Cells("fldId").Value)
                    unitPrice1 = Convert.ToDecimal(row.Cells("fldUnitPrice1").Value)
                    unitPrice2 = Convert.ToDecimal(row.Cells("fldUnitPrice2").Value)
                    stdLot = Convert.ToDecimal(row.Cells("fldStdLot").Value)
                    qty = Convert.ToDecimal(row.Cells("fldQty").Value)
                    remarks = Convert.ToString(row.Cells("fldRemarks").Value)

                    KillSwitch.editPOItem(id, unitPrice1, unitPrice2, stdLot, qty, remarks)

                Next

                RadMessageBox.Show("Data updated successfully", "Info", MessageBoxButtons.OK, RadMessageIcon.Info)

            End If

        End If

    End Sub

    Private Sub countGridError()

        Dim errorCount As Integer = 0

        For Each row As GridViewRowInfo In gvData.Rows

            If row.Cells("Status").Value <> String.Empty Then
                errorCount = errorCount + 1
            End If

        Next

        If errorCount < 1 And gvData.Rows.Count > 0 Then
            cbbUpload.Enabled = True
        Else
            cbbUpload.Enabled = False
        End If

    End Sub

    Private Sub cbbDeleteRow_Click(sender As Object, e As EventArgs) Handles cbbDeleteRow.Click

        If BulletForMyValentine.isRW("fldModPO") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then

            If txtID.Text = String.Empty Then

                If RadMessageBox.Show("Are you sure you want to delete " & gvData.SelectedRows.Count & " selected row(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                    Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(Me.gvData.SelectedRows.Count - 1) {}
                    Me.gvData.SelectedRows.CopyTo(rows, 0)

                    For i As Integer = 0 To rows.Length - 1
                        Me.gvData.Rows.Remove(rows(i))
                    Next

                    countGridError()
                End If

            Else

                If RadMessageBox.Show("Are you sure you want to delete " & gvData.SelectedRows.Count & " selected row(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                    Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(Me.gvData.SelectedRows.Count - 1) {}
                    Me.gvData.SelectedRows.CopyTo(rows, 0)

                    Dim id As String
                    Dim customerPartNo As String

                    For i As Integer = 0 To rows.Length - 1

                        id = Convert.ToString(rows(i).Cells("fldId").Value)
                        customerPartNo = Convert.ToString(rows(i).Cells("fldCustomerPartNo").Value)

                        KillSwitch.deletePOItem(id, txtPONo.Text, customerPartNo)

                    Next

                    bwLoadData.RunWorkerAsync()

                End If

            End If

        End If

    End Sub

    Private lineNo As Integer
    Private lineStat As String
    Private Sub bwSave_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwSave.DoWork

        aedType = 1

        Dim fldItemNo As Integer
        Dim fldCustomerPartNo As String
        Dim fldUnitPrice1 As Decimal
        Dim fldUnitPrice2 As Decimal
        Dim fldStdLot As Decimal
        Dim fldQty As Decimal
        Dim fldRemarks As String

        For counter As Integer = 0 To gvData.Rows.Count - 1

            fldItemNo = Convert.ToInt32(gvData.Rows(counter).Cells("fldItemNo").Value)
            fldCustomerPartNo = Convert.ToString(gvData.Rows(counter).Cells("fldCustomerPartNo").Value)
            fldUnitPrice1 = Convert.ToDecimal(gvData.Rows(counter).Cells("fldUnitPrice1").Value)
            fldUnitPrice2 = Convert.ToDecimal(gvData.Rows(counter).Cells("fldUnitPrice2").Value)
            fldStdLot = Convert.ToDecimal(gvData.Rows(counter).Cells("fldStdLot").Value)
            fldQty = Convert.ToDecimal(gvData.Rows(counter).Cells("fldQty").Value)
            fldRemarks = Convert.ToString(gvData.Rows(counter).Cells("fldRemarks").Value)

            If KillSwitch.addPOItem(txtPONo.Text, fldItemNo, fldCustomerPartNo, fldUnitPrice1, fldUnitPrice2, fldStdLot, fldQty, fldRemarks) Then
                lineStat = "OK"
            Else
                lineStat = "NG"

            End If

            Dim percent As Double = counter / gvData.Rows.Count * 100
            lineNo = counter
            RadProgressBarElement1.Text = "Saving..."
            bwSave.ReportProgress(Convert.ToInt32(percent))
            Threading.Thread.Sleep(50)

        Next

    End Sub

    Private Sub bwSave_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwSave.ProgressChanged
        gvData.CurrentRow = gvData.Rows(lineNo)
        gvData.CurrentRow.Cells("Status").Value = lineStat
        gvData.CurrentRow.Cells("fldWarning").Value = errorMessage

        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwSave_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwSave.RunWorkerCompleted
        RadProgressBarElement1.Value1 = 100
        RadProgressBarElement1.Text = "Done"

        countGridError()
    End Sub

    Private Sub loadCurrency()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblCurrency")

        ddCurrency.DataSource = dt

        ddCurrency.DisplayMember = "fldCurrency"
        ddCurrency.ValueMember = "fldCurrency"

    End Sub

    Private Sub loadCheckingCurrency()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblCurrency")

        ddCurrencyChecking.DataSource = dt

        ddCurrencyChecking.DisplayMember = "fldCurrency"
        ddCurrencyChecking.ValueMember = "fldCurrency"

    End Sub

    Private Sub mcbCustomer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbCustomer.SelectedIndexChanged

        If mcbCustomer.SelectedIndex <> -1 Then

            cbbPaste.Enabled = True

            txtDestination.Text = Convert.ToString(mcbCustomer.EditorControl.CurrentRow.Cells("fldDestination").Value)
            txtTradeTerms.Text = Convert.ToString(mcbCustomer.EditorControl.CurrentRow.Cells("fldTradeTerms").Value)
            txtPaymentTerms.Text = Convert.ToString(mcbCustomer.EditorControl.CurrentRow.Cells("fldPaymentTerms").Value)
            txtCompName1.Text = Convert.ToString(mcbCustomer.EditorControl.CurrentRow.Cells("fldDescription").Value)

            loadPIC1()

            For Each row As GridViewRowInfo In gvData.Rows

                validateItemOnCustomerChange(Convert.ToString(row.Cells("fldCustomerPartNo").Value), row)

            Next

        Else

            cbbPaste.Enabled = False

            txtDestination.Clear()
            txtTradeTerms.Clear()
            txtPaymentTerms.Clear()
            txtCompName1.Clear()

            mcbPIC1.Columns.Clear()
            mcbPIC1.DataSource = Nothing

        End If

    End Sub

    Private Sub mcbPIC1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbPIC1.SelectedIndexChanged

        If mcbPIC1.SelectedIndex <> -1 Then

            txtDept1.Text = Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldDepartment").Value)
            txtAddress1.Text = Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldAddress").Value)
            txtTelNo1.Text = Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldTelNo").Value)
            txtFaxNo1.Text = Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldFaxNo").Value)

        Else

            txtDept1.Clear()
            txtAddress1.Clear()
            txtTelNo1.Clear()
            txtFaxNo1.Clear()

        End If

    End Sub

    Private Sub mcbBuyer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbBuyer.SelectedIndexChanged

        If mcbBuyer.SelectedIndex <> -1 Then

            txtCompName2.Text = Convert.ToString(mcbBuyer.EditorControl.CurrentRow.Cells("fldDescription").Value)

            loadPIC2()

        Else

            mcbPIC2.DataSource = Nothing

            txtCompName2.Clear()

            mcbPIC2.Columns.Clear()

            txtAddress2.Clear()
            txtDept2.Clear()
            txtTelNo2.Clear()
            txtFaxNo2.Clear()

        End If

    End Sub

    Private Sub mcbPIC2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbPIC2.SelectedIndexChanged

        If mcbPIC2.SelectedIndex <> -1 Then

            txtDept2.Text = Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldDepartment").Value)
            txtAddress2.Text = Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldAddress").Value)
            txtTelNo2.Text = Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldTelNo").Value)
            txtFaxNo2.Text = Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldFaxNo").Value)

        Else

            txtDept2.Clear()
            txtAddress2.Clear()
            txtTelNo2.Clear()
            txtFaxNo2.Clear()

        End If

    End Sub

    Private Sub loadData()

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblPOH WHERE fldId = '" & txtID.Text & "' ")

        If row IsNot Nothing Then

            gvData.Columns.Remove("Status")
            gvData.Columns.Remove("fldWarning")

            gvData.Columns("fldUnitPrice1").ReadOnly = False
            gvData.Columns("fldUnitPrice2").ReadOnly = False
            gvData.Columns("fldStdLot").ReadOnly = False
            gvData.Columns("fldQty").ReadOnly = False
            gvData.Columns("fldRemarks").ReadOnly = False

            txtPONo.Text = Convert.ToString(row.Item("fldPONo"))
            mcbCustomer.SelectedValue = Convert.ToString(row.Item("fldCustomer"))
            dtpIssuedDate.Value = Convert.ToDateTime(row.Item("fldIssuedDate"))
            txtDestination.Text = Convert.ToString(row.Item("fldDestination"))
            dtpETA.Value = Convert.ToDateTime(row.Item("fldETA"))

            If IsDBNull(row.Item("fldETDFEAP")) Then
                dtpETDFEAP.Value = Nothing
            Else
                dtpETDFEAP.Value = Convert.ToDateTime(row.Item("fldETDFEAP"))
            End If

            txtVendor.Text = Convert.ToString(row.Item("fldVendorPIC"))
            txtTradeTerms.Text = Convert.ToString(row.Item("fldTradeTerms"))
            txtPaymentTerms.Text = Convert.ToString(row.Item("fldPaymentTerms"))
            ddCurrency.Text = Convert.ToString(row.Item("fldVendorCurrency"))
            txtNote.Text = Convert.ToString(row.Item("fldNote"))
            txtCompName1.Text = Convert.ToString(row.Item("fldCompName1"))
            mcbPIC1.SelectedValue = Convert.ToString(row.Item("fldPIC1"))
            txtDept1.Text = Convert.ToString(row.Item("fldDept1"))
            txtAddress1.Text = Convert.ToString(row.Item("fldAddress1"))
            txtTelNo1.Text = Convert.ToString(row.Item("fldTelNo1"))
            txtFaxNo1.Text = Convert.ToString(row.Item("fldFaxNo1"))
            mcbBuyer.SelectedValue = Convert.ToString(row.Item("fldCompCode2"))
            txtCompName2.Text = Convert.ToString(row.Item("fldCompName2"))
            mcbPIC2.SelectedValue = Convert.ToString(row.Item("fldPIC2"))
            txtDept2.Text = Convert.ToString(row.Item("fldDept2"))
            txtAddress2.Text = Convert.ToString(row.Item("fldAddress2"))
            txtTelNo2.Text = Convert.ToString(row.Item("fldTelNo2"))
            txtFaxNo2.Text = Convert.ToString(row.Item("fldFaxNo2"))
            ddCurrencyChecking.Text = Convert.ToString(row.Item("fldCheckCurrency"))

            bwLoadData.RunWorkerAsync()

        End If

    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadData.DoWork

        'myData = Slipknot.dbSelectManual("SELECT 
        '                                    fldId, fldItemNo, fldCustomerPartNo, fldUnitPrice1, fldUnitPrice2, fldStdLot, fldQty, fldRemarks, fldUsedQty, (fldQty - fldUsedQty) AS remainingQty,
        '                                    CASE
        '                                        WHEN fldUsedQty <= 0 THEN
        '                                            'Pending'
        '                                        WHEN fldUsedQty < fldQty THEN
        '                                            'Incomplete'
        '                                        WHEN fldUsedQty = fldQty THEN
        '                                            'Completed'
        '                                        WHEN fldUsedQty > fldQty THEN
        '                                            'Exceeded'
        '                                        ELSE
        '                                            ''
        '                                    END AS qtyStatus
        '                                    FROM tblPOD WHERE fldPONo = '" & txtPONo.Text & "' ORDER BY fldItemNo ")

        myData = Slipknot.dbSelectManual("SELECT 
                                          fldId, fldItemNo, fldCustomerPartNo, fldUnitPrice1, fldUnitPrice2, fldStdLot, fldQty, fldRemarks                                            
                                          FROM tblPOD WHERE fldPONo = '" & txtPONo.Text & "' ORDER BY fldItemNo ")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData

        getRemainingBalance()
    End Sub

    Private Sub getRemainingBalance()

        Dim customerPartNo As String
        Dim origQty As Integer
        Dim usedQty As Integer
        Dim remQty As Integer
        Dim qtyStatus As String

        For Each row As GridViewRowInfo In gvData.Rows

            customerPartNo = Convert.ToString(row.Cells("fldCustomerPartNo").Value)
            origQty = Convert.ToInt32(row.Cells("fldQty").Value)

            Dim result = (From T0 In dtPL.AsEnumerable Where T0("fldCustomerPartNumber") = customerPartNo
                          Group By Keys = New With {
                                Key .fldCustomerPartNumber = T0.Field(Of String)("fldCustomerPartNumber")
                              } Into G1 = Group
                          Select New With {
                              .usedQty = G1.Sum(Function(T0) T0.Field(Of Integer)("fldQty"))
                          }).ToList

            If result.Count > 0 Then

                For Each r In result
                    usedQty = r.usedQty
                Next

            Else
                usedQty = 0
            End If

            remQty = origQty - usedQty

            If usedQty <= 0 Then
                qtyStatus = "Pending"
            ElseIf usedQty < origQty Then
                qtyStatus = "Incomplete"
            ElseIf usedQty = origQty Then
                qtyStatus = "Completed"
            ElseIf usedQty > origQty Then
                qtyStatus = "Exceeded"
            Else
                qtyStatus = ""
            End If

            row.Cells("fldUsedQty").Value = usedQty
            row.Cells("remainingQty").Value = remQty
            row.Cells("qtyStatus").Value = qtyStatus

        Next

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

End Class
