Imports System.ComponentModel
Imports System.IO
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Public Class frmAddPackingList

    Private Sub FrmEditPO_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        readyGrid()
        loadCustomer()

        If txtID.Text <> String.Empty Then
            loadData()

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

    Private Sub readyGrid()

        Dim fldStatColumn As New GridViewTextBoxColumn("Status")
        fldStatColumn.FieldName = "Status"
        fldStatColumn.Width = 60
        fldStatColumn.TextAlignment = ContentAlignment.MiddleCenter
        fldStatColumn.ReadOnly = True
        fldStatColumn.IsPinned = True
        fldStatColumn.PinPosition = PinnedColumnPosition.Left
        gvData.Columns.Add(fldStatColumn)

        Dim PONumber As New GridViewTextBoxColumn("PO Number")
        PONumber.FieldName = "PONumber"
        PONumber.Width = 120
        PONumber.ReadOnly = True
        gvData.Columns.Add(PONumber)

        Dim category As New GridViewComboBoxColumn("Activity")
        category.FieldName = "activity"
        category.Width = 100
        category.DataSource = New [String]() {"RM", "WP", "NCV", "For Repair", "For Return", "Replacement", "Others"}
        gvData.Columns.Add(category)

        Dim customer As New GridViewTextBoxColumn("Customer")
        customer.FieldName = "customer"
        customer.Width = 100
        customer.IsVisible = False
        customer.ReadOnly = True
        gvData.Columns.Add(customer)

        Dim partNo As New GridViewTextBoxColumn("Customer Part No.")
        partNo.FieldName = "partNo"
        partNo.Width = 140
        partNo.ReadOnly = True
        gvData.Columns.Add(partNo)

        Dim partName As New GridViewTextBoxColumn("Part Name")
        partName.FieldName = "partName"
        partName.Width = 200
        partName.ReadOnly = True
        gvData.Columns.Add(partName)

        Dim note As New GridViewTextBoxColumn("Note")
        note.FieldName = "note"
        note.Width = 80
        note.ReadOnly = True
        gvData.Columns.Add(note)

        Dim lotNo As New GridViewTextBoxColumn("Lot No.")
        lotNo.FieldName = "lotNo"
        lotNo.Width = 120
        lotNo.ReadOnly = True
        gvData.Columns.Add(lotNo)

        Dim recordID As New GridViewTextBoxColumn("Record ID")
        recordID.FieldName = "recordId"
        recordID.Width = 160
        recordID.ReadOnly = True
        gvData.Columns.Add(recordID)

        Dim quantity As New GridViewDecimalColumn("Quantity")
        quantity.FieldName = "quantity"
        quantity.Width = 80
        quantity.ReadOnly = True
        quantity.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(quantity)

        Dim fldCSVFileName As New GridViewTextBoxColumn("CSV File Name")
        fldCSVFileName.FieldName = "CSVFileName"
        fldCSVFileName.Width = 160
        fldCSVFileName.ReadOnly = True
        gvData.Columns.Add(fldCSVFileName)

        Dim dateUploaded As New GridViewDateTimeColumn("Date Uploaded")
        dateUploaded.FieldName = "dateUploaded"
        dateUploaded.Width = 140
        dateUploaded.ReadOnly = True
        dateUploaded.Format = DateTimePickerFormat.Custom
        dateUploaded.CustomFormat = "MM/dd/yyyy HH:mm:ss"
        gvData.Columns.Add(dateUploaded)
        gvData.Columns("dateUploaded").FormatString = "{0:MM/dd/yyyy HH:mm:ss}"

        Dim fldUOM As New GridViewTextBoxColumn("UOM")
        fldUOM.FieldName = "uom"
        fldUOM.Width = 70
        fldUOM.ReadOnly = True
        gvData.Columns.Add(fldUOM)

        Dim fldBoxType As New GridViewTextBoxColumn("Box Type")
        fldBoxType.FieldName = "boxType"
        fldBoxType.Width = 70
        fldBoxType.IsVisible = False
        fldBoxType.ReadOnly = True
        gvData.Columns.Add(fldBoxType)

        Dim fldNetWeight As New GridViewDecimalColumn("Net Weight")
        fldNetWeight.FieldName = "netWeight"
        fldNetWeight.Width = 90
        fldNetWeight.ReadOnly = True
        gvData.Columns.Add(fldNetWeight)

        Dim fldGrossWeight As New GridViewDecimalColumn("Gross Weight")
        fldGrossWeight.FieldName = "grossWeight"
        fldGrossWeight.Width = 100
        fldGrossWeight.ReadOnly = True
        gvData.Columns.Add(fldGrossWeight)

        Dim fldM3 As New GridViewDecimalColumn("M3")
        fldM3.FieldName = "M3"
        fldM3.Width = 70
        fldM3.ReadOnly = True
        gvData.Columns.Add(fldM3)

        Dim fldL As New GridViewDecimalColumn("L")
        fldL.FieldName = "L"
        fldL.Width = 70
        fldL.ReadOnly = True
        gvData.Columns.Add(fldL)

        Dim fldW As New GridViewDecimalColumn("W")
        fldW.FieldName = "W"
        fldW.Width = 70
        fldW.ReadOnly = True
        gvData.Columns.Add(fldW)

        Dim fldH As New GridViewDecimalColumn("H")
        fldH.FieldName = "H"
        fldH.Width = 70
        fldH.ReadOnly = True
        gvData.Columns.Add(fldH)

        Dim fldNoOfInitialDelivery As New GridViewComboBoxColumn("No. of Initial Delivery")
        fldNoOfInitialDelivery.FieldName = "noOfInitialDelivery"
        fldNoOfInitialDelivery.Width = 180
        fldNoOfInitialDelivery.DataSource = New String() {"INITIAL", "2ND", "3RD"}
        gvData.Columns.Add(fldNoOfInitialDelivery)

        Dim fldECINo As New GridViewTextBoxColumn("ECI No.")
        fldECINo.FieldName = "eciNo"
        fldECINo.Width = 80
        gvData.Columns.Add(fldECINo)

        Dim fldECIDescription As New GridViewTextBoxColumn("ECI Description")
        fldECIDescription.FieldName = "eciDescription"
        fldECIDescription.Width = 180
        gvData.Columns.Add(fldECIDescription)

        Dim fldRemarks As New GridViewTextBoxColumn("Remarks")
        fldRemarks.FieldName = "remarks"
        fldRemarks.Width = 180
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

    Private Sub cbbPaste_Click(sender As Object, e As EventArgs) Handles cbbAddItems.Click

        If Slipknot.IsFormOpen(frmImportItemPL) Then
            frmImportItemPL.Focus()
        Else
            frmImportItemPL.txtId.Text = txtID.Text
            frmImportItemPL.txtCustomer.Text = mcbCustomer.SelectedValue
            frmImportItemPL.Show(Me)
        End If

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub cbbUpload_Click(sender As Object, e As EventArgs) Handles cbbEdit.Click

        If KillSwitch.editHeaderPL(txtID.Text, txtPLName.Text, mcbCustomer.SelectedValue, txtDestination.Text, txtContainer.Text, dtpDate.Value, dtpETD.Value, txtETADestination.Text, ddShippedVia.Text, txtInspector.Text) Then

            If frmPL.bwLoadData.IsBusy = False Then
                frmPL.bwLoadData.RunWorkerAsync()
            End If

            RadMessageBox.Show("Data updated successfully", "Info", MessageBoxButtons.OK, RadMessageIcon.Info)
        End If

    End Sub

    Private Sub cbbDeleteRow_Click(sender As Object, e As EventArgs) Handles cbbDeleteRow.Click

        If gvData.SelectedRows.Count > 0 Then

            If RadMessageBox.Show("Are you sure you want to delete " & gvData.SelectedRows.Count & " selected row(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(Me.gvData.SelectedRows.Count - 1) {}
                Me.gvData.SelectedRows.CopyTo(rows, 0)

                Dim id As String

                For i As Integer = 0 To rows.Length - 1

                    id = Convert.ToString(rows(i).Cells("fldId").Value)

                    KillSwitch.deletePLItem(id)

                Next

                loadItems()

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
            fldQty = Convert.ToDecimal(gvData.Rows(counter).Cells("fldStdLot").Value)
            fldRemarks = Convert.ToString(gvData.Rows(counter).Cells("fldRemarks").Value)

            'If KillSwitch.addPOItem(txtPLName.Text, fldItemNo, fldCustomerPartNo, fldUnitPrice1, fldUnitPrice2, fldStdLot, fldQty, fldRemarks) Then
            '    lineStat = "OK"
            'Else
            '    lineStat = "NG"

            'End If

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
    End Sub

    Private Sub loadData()

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblHeaderPL WHERE fldID = '" & txtID.Text & "' ")

        If row IsNot Nothing Then

            txtPLName.Text = Convert.ToString(row.Item("fldName"))
            mcbCustomer.SelectedValue = Convert.ToString(row.Item("fldCustomerCode"))
            txtDestination.Text = Convert.ToString(row.Item("fldDestination"))
            txtContainer.Text = Convert.ToString(row.Item("fldContainerNo"))
            dtpDate.Value = Convert.ToDateTime(row.Item("fldDate"))
            dtpETD.Value = Convert.ToDateTime(row.Item("fldETD"))
            txtETADestination.Text = Convert.ToString(row.Item("fldETADestination"))
            ddShippedVia.Text = Convert.ToString(row.Item("fldShippedVia"))
            txtInspector.Text = Convert.ToString(row.Item("fldInspector"))

        End If

    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        loadItems()

    End Sub

    Private Sub loadItems()

        'Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblPOD WHERE fldPONo = '" & txtPLName.Text & "' ")

        'gvData.DataSource = dt

    End Sub


End Class
