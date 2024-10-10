Imports System.ComponentModel
Imports System.IO
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export
Public Class frmAddPL

    Private myData As DataTable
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

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.Width = 120
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvData.Columns.Add(fldId)

        Dim fldType As New GridViewTextBoxColumn("Type")
        fldType.FieldName = "fldType"
        fldType.Width = 150
        fldType.ReadOnly = True
        gvData.Columns.Add(fldType)

        Dim fldPONumber As New GridViewTextBoxColumn("PO Number")
        fldPONumber.FieldName = "fldPONumber"
        fldPONumber.Width = 120
        fldPONumber.ReadOnly = True
        gvData.Columns.Add(fldPONumber)

        Dim category As New GridViewTextBoxColumn("Activity")
        category.FieldName = "fldDescription"
        category.Width = 100
        gvData.Columns.Add(category)

        Dim customer As New GridViewTextBoxColumn("Customer")
        customer.FieldName = "customer"
        customer.Width = 100
        customer.IsVisible = False
        customer.ReadOnly = True
        gvData.Columns.Add(customer)

        Dim fldCustomerPartNumber As New GridViewTextBoxColumn("Customer Part No.")
        fldCustomerPartNumber.FieldName = "fldCustomerPartNumber"
        fldCustomerPartNumber.Width = 140
        fldCustomerPartNumber.ReadOnly = True
        gvData.Columns.Add(fldCustomerPartNumber)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        fldPartName.ReadOnly = True
        gvData.Columns.Add(fldPartName)

        Dim fldModelCode As New GridViewTextBoxColumn("Note")
        fldModelCode.FieldName = "fldModelCode"
        fldModelCode.Width = 80
        fldModelCode.ReadOnly = True
        gvData.Columns.Add(fldModelCode)

        Dim fldLotNumber As New GridViewTextBoxColumn("Lot No.")
        fldLotNumber.FieldName = "fldLotNumber"
        fldLotNumber.Width = 120
        fldLotNumber.ReadOnly = True
        gvData.Columns.Add(fldLotNumber)

        Dim fldLCSID As New GridViewTextBoxColumn("Record ID")
        fldLCSID.FieldName = "fldLCSID"
        fldLCSID.Width = 160
        fldLCSID.ReadOnly = True
        gvData.Columns.Add(fldLCSID)

        Dim fldQty As New GridViewDecimalColumn("Quantity")
        fldQty.FieldName = "fldQty"
        fldQty.Width = 80
        fldQty.ReadOnly = True
        fldQty.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldQty)

        Dim fldCSVFileName As New GridViewTextBoxColumn("CSV File Name")
        fldCSVFileName.FieldName = "fldCSVFileName"
        fldCSVFileName.Width = 160
        fldCSVFileName.ReadOnly = True
        gvData.Columns.Add(fldCSVFileName)

        Dim fldDateUploadedToFSIB As New GridViewDateTimeColumn("Date Uploaded")
        fldDateUploadedToFSIB.FieldName = "fldDateUploadedToFSIB"
        fldDateUploadedToFSIB.Width = 140
        fldDateUploadedToFSIB.ReadOnly = True
        fldDateUploadedToFSIB.Format = DateTimePickerFormat.Custom
        fldDateUploadedToFSIB.CustomFormat = "MM/dd/yyyy HH:mm:ss"
        gvData.Columns.Add(fldDateUploadedToFSIB)
        gvData.Columns("fldDateUploadedToFSIB").FormatString = "{0:MM/dd/yyyy HH:mm:ss}"

        Dim fldUOM As New GridViewTextBoxColumn("UOM")
        fldUOM.FieldName = "fldUOM"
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
        fldNetWeight.FieldName = "fldNetWeight"
        fldNetWeight.Width = 90
        fldNetWeight.ReadOnly = True
        gvData.Columns.Add(fldNetWeight)

        Dim fldGrossWeight As New GridViewDecimalColumn("Gross Weight")
        fldGrossWeight.FieldName = "fldGrossWeight"
        fldGrossWeight.Width = 100
        fldGrossWeight.ReadOnly = True
        gvData.Columns.Add(fldGrossWeight)

        Dim fldM3 As New GridViewDecimalColumn("M3")
        fldM3.FieldName = "fldM3"
        fldM3.Width = 70
        fldM3.ReadOnly = True
        gvData.Columns.Add(fldM3)

        Dim fldL As New GridViewDecimalColumn("L")
        fldL.FieldName = "fldL"
        fldL.Width = 70
        fldL.ReadOnly = True
        gvData.Columns.Add(fldL)

        Dim fldW As New GridViewDecimalColumn("W")
        fldW.FieldName = "fldW"
        fldW.Width = 70
        fldW.ReadOnly = True
        gvData.Columns.Add(fldW)

        Dim fldH As New GridViewDecimalColumn("H")
        fldH.FieldName = "fldH"
        fldH.Width = 70
        fldH.ReadOnly = True
        gvData.Columns.Add(fldH)

        Dim fldNoOfInitialDelivery As New GridViewTextBoxColumn("No. of Initial Delivery")
        fldNoOfInitialDelivery.FieldName = "noOfInitialDelivery"
        fldNoOfInitialDelivery.Width = 180
        gvData.Columns.Add(fldNoOfInitialDelivery)

        Dim fldECINumber As New GridViewTextBoxColumn("ECI No.")
        fldECINumber.FieldName = "fldECINumber"
        fldECINumber.Width = 80
        gvData.Columns.Add(fldECINumber)

        Dim fldECIDescription As New GridViewTextBoxColumn("ECI Description")
        fldECIDescription.FieldName = "fldECIDescription"
        fldECIDescription.Width = 180
        gvData.Columns.Add(fldECIDescription)

        Dim palletNo As New GridViewTextBoxColumn("Pallet No.")
        palletNo.FieldName = "palletNo"
        palletNo.Width = 110
        gvData.Columns.Add(palletNo)

        Dim fldRemarks As New GridViewTextBoxColumn("Remarks")
        fldRemarks.FieldName = "fldRemarks"
        fldRemarks.Width = 180
        gvData.Columns.Add(fldRemarks)

        gvData.ReadOnly = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25

    End Sub

    Private Sub cbbPaste_Click(sender As Object, e As EventArgs) Handles cbbAddNormalItems.Click

        If BulletForMyValentine.isRW("fldModPL") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        Dim checkOngoing As DataRow = Slipknot.rowSelectManual("SELECT fldCustCode FROM tblOngoingPL WHERE fldCustCode = '" & Convert.ToString(mcbCustomer.SelectedValue) & "' LIMIT 1")

        If checkOngoing IsNot Nothing Then
            RadMessageBox.Show("There's an ongoing packing list preparation for this customer", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            Exit Sub
        End If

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

        If BulletForMyValentine.isRW("fldModPL") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If chkClosed.Checked Then
            If RadMessageBox.Show("You are about to close this packing list, after closing no further editing is allowed are you sure you want to continue?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                updatePL()
                disableControls()
            End If
        Else
            updatePL()
        End If

    End Sub

    Private Sub disableControls()

        txtPLName.Enabled = False
        mcbCustomer.Enabled = False
        txtDestination.Enabled = False
        txtContainer.Enabled = False
        dtpDate.Enabled = False
        dtpETD.Enabled = False
        txtETADestination.Enabled = False
        ddShippedVia.Enabled = False
        txtInspector.Enabled = False
        chkClosed.Enabled = False
        cbbAddNormalItems.Enabled = False
        cbbAddNVC.Enabled = False
        cbbDeleteRow.Enabled = False
        cbbEdit.Enabled = False

    End Sub

    Private Sub updatePL()
        If KillSwitch.editHeaderPL(txtID.Text, txtPLName.Text, mcbCustomer.SelectedValue, txtDestination.Text, txtContainer.Text, dtpDate.Value, dtpETD.Value, txtETADestination.Text, ddShippedVia.Text, txtInspector.Text, chkClosed.Checked) Then

            If frmPL.bwLoadData.IsBusy = False Then
                frmPL.bwLoadData.RunWorkerAsync()
            End If

            RadMessageBox.Show("Data updated successfully", "Info", MessageBoxButtons.OK, RadMessageIcon.Info)
        End If
    End Sub

    Private Sub cbbDeleteRow_Click(sender As Object, e As EventArgs) Handles cbbDeleteRow.Click

        If BulletForMyValentine.isRW("fldModPL") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        Dim checkOngoing As DataRow = Slipknot.rowSelectManual("SELECT fldCustCode FROM tblOngoingPL WHERE fldCustCode = '" & Convert.ToString(mcbCustomer.SelectedValue) & "' LIMIT 1")

        If checkOngoing IsNot Nothing Then
            RadMessageBox.Show("There's an ongoing packing list preparation for this customer", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then

            If RadMessageBox.Show("Are you sure you want to delete " & gvData.SelectedRows.Count & " selected row(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(Me.gvData.SelectedRows.Count - 1) {}
                Me.gvData.SelectedRows.CopyTo(rows, 0)

                Dim id As String
                Dim POno As String
                Dim customerPartNo As String
                Dim qty As Decimal

                For i As Integer = 0 To rows.Length - 1

                    id = Convert.ToString(rows(i).Cells("fldId").Value)
                    POno = Convert.ToString(rows(i).Cells("fldPONumber").Value)
                    customerPartNo = Convert.ToString(rows(i).Cells("fldCustomerPartNumber").Value)
                    qty = Convert.ToDecimal(rows(i).Cells("fldQty").Value)

                    KillSwitch.deletePLItem(id, POno, customerPartNo, qty)

                Next

                bwLoadData.RunWorkerAsync()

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
            chkClosed.Checked = Convert.ToBoolean(row.Item("fldClosed"))

            bwLoadData.RunWorkerAsync()

            If chkClosed.Checked Then
                disableControls()
            End If

        End If

    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT 
                                          T0.fldID,
                                          T0.fldType,
                                          T0.fldHeaderID,
                                          T0.fldPONumber,
                                          T0.fldDescription,
                                          T0.fldItemID,
                                          T0.fldCustomerPartNumber,
                                          T0.fldPartName,
                                          T0.fldModelCode,
                                          T0.fldQtyPerBoxID,
                                          T0.fldNetWeight,
                                          T0.fldGrossWeight,
                                          T0.fldM3,
                                          T0.fldL,
                                          T0.fldW,
                                          T0.fldH,
                                          T0.fldNoOfBox,
                                          T0.fldLotNumber,
                                          IF(LENGTH(T0.fldPalletNumber) < 3, LPAD(T0.fldPalletNumber, 2, 1), T0.fldPalletNumber) AS fldPalletNumber,
                                          T0.fldPalletNumberYear,
                                          T0.fldPalletID,
                                          T0.fldContainerID,
                                          T0.fldQty,
                                          T0.fldUOM,
                                          T0.fldContainerPalletNumber,
                                          T0.fldECINumber,
                                          T0.fldTimesDelivered,
                                          T0.fldECIDescription,
                                          T0.fldRemarks,
                                          T0.fldLCSID,
                                          T0.fldCSVFileName,
                                          T0.fldDateUploadedToFSIB,
                                          T0.fldCustCode,
                                          T0.fldEmpAdded,
                                          T0.fldDateAdded,
                                          CONCAT(IF(LENGTH(T0.fldPalletNumber) < 3, LPAD(T0.fldPalletNumber, 2, 1), T0.fldPalletNumber), ' / ', T0.fldPalletNumberYear) AS palletNo
                                          FROM tblItemPL T0 WHERE fldHeaderID = '" & txtID.Text & "'                                                         
                                          ")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData

        If gvData.Rows.Count > 0 Then
            mcbCustomer.ReadOnly = True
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

    Private Sub cbbAddNVC_Click(sender As Object, e As EventArgs) Handles cbbAddNVC.Click

        If BulletForMyValentine.isRW("fldModPL") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(FrmAddPLOth) Then
            FrmAddPLOth.Focus()
        Else
            FrmAddPLOth.txtId.Text = txtID.Text
            'FrmAddPLOth.txtCustomer.Text = mcbCustomer.SelectedValue
            FrmAddPLOth.Show(Me)
        End If

    End Sub

End Class
