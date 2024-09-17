Imports System.ComponentModel
Imports System.IO
Imports Google.Protobuf.WellKnownTypes
Imports MySql.Data.MySqlClient
Imports Telerik.WinControls
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export
Imports Telerik.WinControls.UI.Export.ExcelML
Imports Telerik.Windows.Documents.Fixed.FormatProviders.Pdf.Model.Elements.Fonts
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased
Public Class frmImportItemPL

    Private polyItemWeight As Decimal
    Private boxWeight As Decimal
    Private airlineMeasurement As Decimal
    Private containerComputation As Decimal
    Private LotNo As String = Nothing
    Private Note As String = Nothing
    Private UOM As String = Nothing
    Private fileToCopy As String
    Private dtPOAssignment As DataTable
    Private Sub frmImportItemSpecs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        readyGridCSV()
        readyGridChecking()

        loadBoxType()
        loadPalletType()
        loadPallet()
        loadBoxSizePreset()
        loadPalletSizePreset()

        Dim settings As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblSettings")

        If settings IsNot Nothing Then
            polyItemWeight = Convert.ToDecimal(settings.Item("fldPolyItemWeight"))
            boxWeight = Convert.ToDecimal(settings.Item("fldBoxWeight"))
            airlineMeasurement = Convert.ToDecimal(settings.Item("fldAirlineMeasurement"))
            containerComputation = Convert.ToDecimal(settings.Item("fldContainerComputation"))
        End If

        CommandBarStripElement1.Items.RemoveAt(4)
        CommandBarStripElement1.Items.RemoveAt(5)
    End Sub

    Private Sub readyGridCSV()

        Dim status As New GridViewTextBoxColumn("Status")
        status.FieldName = "status"
        status.Width = 60
        status.ReadOnly = True
        status.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(status)

        Dim type As New GridViewTextBoxColumn("Type")
        type.FieldName = "type"
        type.Width = 150
        type.ReadOnly = True
        gvData.Columns.Add(type)

        Dim PONumber As New GridViewTextBoxColumn("PO Number")
        PONumber.FieldName = "PONumber"
        PONumber.Width = 120
        PONumber.ReadOnly = True
        gvData.Columns.Add(PONumber)

        Dim category As New GridViewTextBoxColumn("Category")
        category.FieldName = "category"
        category.Width = 100
        gvData.Columns.Add(category)

        Dim customer As New GridViewTextBoxColumn("Customer Code")
        customer.FieldName = "customer"
        customer.Width = 120
        customer.ReadOnly = True
        gvData.Columns.Add(customer)

        Dim customerName As New GridViewTextBoxColumn("Customer Name")
        customerName.FieldName = "customerName"
        customerName.Width = 120
        customerName.ReadOnly = True
        gvData.Columns.Add(customerName)

        Dim partNo As New GridViewTextBoxColumn("Part No.")
        partNo.FieldName = "partNo"
        partNo.Width = 140
        partNo.ReadOnly = True
        gvData.Columns.Add(partNo)

        Dim partName As New GridViewTextBoxColumn("Part Name")
        partName.FieldName = "partName"
        partName.Width = 210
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

        Dim fldNoOfBox As New GridViewTextBoxColumn("No. of Box")
        fldNoOfBox.FieldName = "noOfBox"
        fldNoOfBox.Width = 70
        fldNoOfBox.IsVisible = False
        fldNoOfBox.ReadOnly = True
        gvData.Columns.Add(fldNoOfBox)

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

        Dim warning As New GridViewTextBoxColumn("Warning")
        warning.FieldName = "warning"
        warning.Width = 350
        warning.ReadOnly = True
        gvData.Columns.Add(warning)

        gvData.ReadOnly = True
        gvData.EnableCustomSorting = False
        gvData.EnableSorting = False
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.AllowColumnReorder = False
        gvData.AllowRowReorder = False
        gvData.ShowGroupPanel = False
        gvData.ShowFilteringRow = False
        gvData.MultiSelect = True

        Dim qtySum As New GridViewSummaryItem("quantity", "{0:N2}", GridAggregateFunction.Sum)
        Dim netWeightSum As New GridViewSummaryItem("netWeight", "{0:N2}", GridAggregateFunction.Sum)
        Dim grossWeightSum As New GridViewSummaryItem("grossWeight", "{0:N2}", GridAggregateFunction.Sum)
        Dim M3Sum As New GridViewSummaryItem("M3", "{0:N2}", GridAggregateFunction.Sum)
        Dim LSum As New GridViewSummaryItem("L", "{0:N2}", GridAggregateFunction.Sum)
        Dim WSum As New GridViewSummaryItem("W", "{0:N2}", GridAggregateFunction.Sum)
        Dim HSum As New GridViewSummaryItem("H", "{0:N2}", GridAggregateFunction.Sum)

        Dim summaryRowItem As New GridViewSummaryRowItem

        summaryRowItem.Add(qtySum)
        summaryRowItem.Add(netWeightSum)
        summaryRowItem.Add(grossWeightSum)
        summaryRowItem.Add(M3Sum)
        summaryRowItem.Add(LSum)
        summaryRowItem.Add(WSum)
        summaryRowItem.Add(HSum)

        gvData.SummaryRowsBottom.Add(summaryRowItem)

    End Sub

    Private Sub readyGridChecking()

        Dim rowIndex As New GridViewDecimalColumn("Row Index")
        rowIndex.FieldName = "rowIndex"
        rowIndex.IsVisible = False
        gvChecking.Columns.Add(rowIndex)

        Dim ID As New GridViewTextBoxColumn("ID")
        ID.FieldName = "ID"
        ID.Width = 70
        ID.IsVisible = False
        gvChecking.Columns.Add(ID)

        Dim PONo As New GridViewTextBoxColumn("PO Number")
        PONo.FieldName = "PONo"
        PONo.Width = 120
        gvChecking.Columns.Add(PONo)

        Dim partNo As New GridViewTextBoxColumn("Customer Part No.")
        partNo.FieldName = "partNo"
        partNo.Width = 200
        gvChecking.Columns.Add(partNo)

        Dim POQty As New GridViewDecimalColumn("PO Qty")
        POQty.FieldName = "POQty"
        POQty.ReadOnly = True
        POQty.Width = 80
        gvChecking.Columns.Add(POQty)

        Dim usedQty As New GridViewDecimalColumn("Used Qty")
        usedQty.FieldName = "usedQty"
        usedQty.Width = 100
        gvChecking.Columns.Add(usedQty)

        Dim remQty As New GridViewDecimalColumn("Remaining Qty")
        remQty.FieldName = "remQty"
        remQty.Width = 100
        remQty.ReadOnly = True
        gvChecking.Columns.Add(remQty)

        Dim status As New GridViewTextBoxColumn("Status")
        status.FieldName = "status"
        status.Width = 120
        status.IsPinned = True
        status.PinPosition = PinnedColumnPosition.Right
        gvChecking.Columns.Add(status)

        Dim dateAdded As New GridViewDateTimeColumn("Date Added")
        dateAdded.FieldName = "dateAdded"
        dateAdded.Width = 150
        dateAdded.Format = DateTimePickerFormat.Custom
        dateAdded.CustomFormat = "MMM dd, yyyy HH:mm"
        dateAdded.IsPinned = True
        dateAdded.PinPosition = PinnedColumnPosition.Right
        gvChecking.Columns.Add(dateAdded)
        gvChecking.Columns("dateAdded").FormatString = "{0:MMM dd, yyyy HH:mm}"

        gvChecking.ReadOnly = True
        gvChecking.EnableCustomSorting = False
        gvChecking.EnableSorting = False
        gvChecking.AllowAddNewRow = False
        gvChecking.AllowDeleteRow = False
        gvChecking.AllowColumnReorder = False
        gvChecking.AllowRowReorder = False
        gvChecking.EnableGrouping = True
        gvChecking.ShowGroupPanel = False
        gvChecking.EnableFiltering = True
        gvChecking.ShowFilteringRow = False
        gvChecking.MultiSelect = False

    End Sub

    Private Sub miEnableFiltering_Click(sender As Object, e As EventArgs) Handles miEnableFiltering.Click
        If miEnableFiltering.IsChecked Then
            gvChecking.ShowFilteringRow = True
        Else
            gvChecking.ShowFilteringRow = False
        End If
    End Sub

    Private Sub miEnableGrouping_Click(sender As Object, e As EventArgs) Handles miEnableGrouping.Click
        If miEnableGrouping.IsChecked Then
            gvChecking.ShowGroupPanel = True
        Else
            gvChecking.ShowGroupPanel = False
        End If
    End Sub

    Private Sub cbbPaste_Click(sender As Object, e As EventArgs) Handles cbbLoadCSVData.Click

        If cbtgCustom.ToggleState = Enumerations.ToggleState.On Then

            Try

                gvData.DataSource = Nothing

                Dim table As DataTable = Slipknot.getClipboard

                Dim joinResult As IEnumerable = (From T0 In table.AsEnumerable()
                                                 Select New With
                                                 {
                                                   .type = T0.Item(0),
                                                   .PONumber = T0.Item(1),
                                                   .partNo = T0.Item(2),
                                                   .partName = getPartNameFromMaster(.partNo),
                                                   .note = getModelCodeFromMaster(txtCustomer.Text, .partNo),
                                                   .category = GetActivity(.partNo),
                                                   .customer = txtCustomer.Text,
                                                   .customerName = getCustomerName(.customer),
                                                   .quantity = T0.Item(3),
                                                   .noOfBox = T0.Item(4),
                                                   .lotNo = T0.Item(5),
                                                   .uom = T0.Item(6),
                                                   .noOfInitialDelivery = T0.Item(7),
                                                   .eciNo = T0.Item(8),
                                                   .eciDescription = T0.Item(9),
                                                   .boxType = ddBoxType.Text,
                                                   .warning = validateItemOnPaste(.type, .partNo, .PONumber, txtCustomer.Text),
                                                   .status = If(.warning = String.Empty, String.Empty, "NG")
                                                 }).ToList

                gvData.DataSource = joinResult

                changeNetGrossWeight()
                changeBoxPreset()
                changePalletPreset()

            Catch ex As Exception
                RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            End Try


        Else

            If checkPathIfExists(My.Settings.setCSVSourcePath) = False Then
                RadMessageBox.Show("Source CSV path doesn't exists", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

                Exit Sub
            End If

            If checkPathIfExists(My.Settings.setOldCSVPath) = False Then
                RadMessageBox.Show("Where to copy path doesn't exists", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

                Exit Sub
            End If

            If panelPath.Visible = False Then

                If countCSVFiles(My.Settings.setCSVSourcePath) > 1 Then
                    panelPath.Visible = True

                    RadMessageBox.Show("There are more than 1 CSV files in source directory, please select the specific file that you want to upload", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                    Exit Sub
                ElseIf countCSVFiles(My.Settings.setCSVSourcePath) = 0 Then
                    RadMessageBox.Show("There is no CSV file in source directory, please make sure the data is transferred from handy to PC in source computer", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                    Exit Sub
                End If

                If loadCSVFile(My.Settings.setCSVSourcePath & "\" & getCSVFileName(My.Settings.setCSVSourcePath)) Then
                    fileToCopy = My.Settings.setCSVSourcePath & "\" & getCSVFileName(My.Settings.setCSVSourcePath)
                End If

            Else

                If loadCSVFile(bePath.Value) Then
                    fileToCopy = bePath.Value
                End If

            End If

        End If

        makeCheckingHistory()

        assignPO()

    End Sub

    Function countCSVFiles(ByVal path As String) As Integer

        Dim fileCount As Integer = IO.Directory.GetFiles(path, "*SHNSYK*.CSV").Length

        Return fileCount
    End Function

    Function getCSVFileName(ByVal path As String) As String

        Dim fileName As String = String.Empty

        Dim Folder As New IO.DirectoryInfo(path)

        For Each File As IO.FileInfo In Folder.GetFiles("*.CSV", IO.SearchOption.AllDirectories)
            fileName = File.Name
        Next

        Return fileName
    End Function

    Function checkPathIfExists(ByVal path As String) As Boolean

        Dim result As Boolean = True

        If (Not System.IO.Directory.Exists(path)) Then
            result = False
        End If

        Return result
    End Function


    Private Function GetPartNameFromScannedCSV(ByVal id As String) As String

        GetPartNameFromScannedCSV = Nothing
        LotNo = Nothing
        Note = Nothing

        id = Convert.ToInt32(id.Replace("XAA3", ""))

        Dim row As DataRow = Slipknot.rowSelectManual_LCS("SELECT fldPartname, fldNote, fldLotNo FROM tblLotContainerFSIB WHERE fldId = '" & id & "' LIMIT 1")

        If row IsNot Nothing Then
            GetPartNameFromScannedCSV = Convert.ToString(row.Item("fldPartname"))
            Note = Convert.ToString(row.Item("fldNote"))
            LotNo = Convert.ToString(row.Item("fldLotNo"))
        End If

        Return GetPartNameFromScannedCSV
    End Function

    Private Function getPartNameFromMaster(ByVal customerPartNo As String) As String

        getPartNameFromMaster = Nothing

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT 
                                                           (SELECT fldPartName FROM tblItemMasterData WHERE fldItemCode = tblItemMasterPerCustomer.fldItemCode) AS partName 
                                                       FROM tblItemMasterPerCustomer WHERE fldCustomerPartNo = '" & customerPartNo & "' LIMIT 1 ")

        If row IsNot Nothing Then
            getPartNameFromMaster = Convert.ToString(row.Item("partName"))
        End If

        Return getPartNameFromMaster
    End Function

    Private Function getModelCodeFromMaster(ByVal customerCode As String, ByVal customerPartNo As String) As String

        getModelCodeFromMaster = Nothing

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldModelCode FROM tblItemMasterPerCustomer WHERE fldCustomerCode = '" & customerCode & "' AND fldCustomerPartNo = '" & customerPartNo & "' ")

        If row IsNot Nothing Then
            getModelCodeFromMaster = Convert.ToString(row.Item("fldModelCode"))
        End If

        Return getModelCodeFromMaster
    End Function

    Private Function GetActivity(ByVal customerPartNo As String) As String

        GetActivity = Nothing
        UOM = Nothing

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT 
                                                       (SELECT fldCategory FROM tblItemMasterData WHERE fldItemCode = T0.fldItemCode LIMIT 1) AS category,
                                                       (SELECT fldUOM FROM tblItemMasterData WHERE fldItemCode = T0.fldItemCode LIMIT 1) AS uom
                                                       FROM 
                                                       tblItemMasterPerCustomer T0 WHERE (T0.fldCustomerPartNo = '" & customerPartNo & "' OR T0.fldPartLevel = '" & customerPartNo & "' ) LIMIT 1")

        If row IsNot Nothing Then
            GetActivity = Convert.ToString(row.Item("category"))
            UOM = Convert.ToString(row.Item("uom"))
        End If

        Return GetActivity
    End Function

    Function checkItemCode(ByVal itemCode As String) As Boolean

        Dim getCode As DataRow

        getCode = Slipknot.rowSelectManual("SELECT fldItemCode FROM tblItemMasterData WHERE fldItemCode = '" & itemCode & "' LIMIT 1")

        If getCode Is Nothing Then
            getCode = Slipknot.rowSelectManual("SELECT fldNewItemCode FROM tblPartNoHistory WHERE fldNewItemCode = '" & itemCode & "' LIMIT 1")
        End If

        If getCode IsNot Nothing Then
            Return True

            Exit Function
        End If

        Return False
    End Function

    Function checkNG(ByVal itemCodeOk1 As Boolean) As String

        If itemCodeOk1 = False Then
            Return "NG"

            Exit Function
        End If

        Return String.Empty

    End Function

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString

        countGridError()
    End Sub

    'TEMPORARY COMMENT
    'Private Sub cbbDeleteSelected_Click(sender As Object, e As EventArgs) Handles cbbDeleteSelected.Click
    '    If RadMessageBox.Show("Are you sure you want to delete " & gvData.SelectedRows.Count & " selected row(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
    '        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(Me.gvData.SelectedRows.Count - 1) {}
    '        Me.gvData.SelectedRows.CopyTo(rows, 0)

    '        For i As Integer = 0 To rows.Length - 1
    '            Me.gvData.Rows.Remove(rows(i))
    '        Next

    '    End If
    'End Sub

    'TEMPORARY COMMENT
    'Private Sub cbbClearList_Click(sender As Object, e As EventArgs) Handles cbbClearList.Click

    '    If RadMessageBox.Show("Are you sure you want to clear the list?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
    '        gvData.DataSource = Nothing

    '    End If

    'End Sub

    Private Sub gvData_CellFormatting(sender As Object, e As Telerik.WinControls.UI.CellFormattingEventArgs) Handles gvData.CellFormatting

        If (e.CellElement.ColumnInfo.Name = "status" And Convert.ToString(e.CellElement.RowInfo.Cells("status").Value) = "OK") Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.BackColor = Color.LimeGreen
            e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
        ElseIf e.CellElement.ColumnInfo.Name = "status" And Convert.ToString(e.CellElement.RowInfo.Cells("status").Value) = "NG" Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.BackColor = Color.Red
            e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
        Else
            e.CellElement.DrawFill = False
            e.CellElement.BackColor = DefaultBackColor

        End If

    End Sub

    Private PLID As String
    Private rowType As String
    Private CustomerID As Integer
    Private CustomerCode As String
    Private CustomerName As String
    Private Destination As String
    Private ContainerNo As String
    Private PLdate As Date
    Private InvoiceNo As String
    Private ETD As Date
    Private ETADestination As String
    Private ShippedVia As String
    Private PONumber As String
    Private Activity As String
    Private PalletType As String
    Private ContainerType As String
    Private NETWeight As Decimal
    Private GrossWeight As Decimal
    Private M3 As Decimal
    Private PLLength As Decimal
    Private PLWidth As Decimal
    Private PLHeight As Decimal
    Private NoOfInitialDelivery As String
    Private ECINo As String
    Private ECIDestination As String
    Private Remarks As String
    Private LCSID As String
    Private CSVFileName As String
    Private DateUploadedToFSIB As Nullable(Of DateTime)

    Private PalletNo As String
    Private PalletNoYear As String
    Private PalletID As String

    Private PartNo As String
    Private PartName As String
    Private ModelCode As String

    Private Qty As Decimal
    Private SumQty As Decimal
    Private CountBox As Decimal

    Private lineNo As Integer
    Private lineStat As String
    Private lineWarning As String

    Private Sub test()

        For counter As Integer = 0 To gvData.Rows.Count - 1

            PLID = txtId.Text
            rowType = Convert.ToString(gvData.Rows(counter).Cells("type").Value)
            PONumber = Convert.ToString(gvData.Rows(counter).Cells("PONumber").Value)
            Activity = Convert.ToString(gvData.Rows(counter).Cells("category").Value)
            PartNo = Convert.ToString(gvData.Rows(counter).Cells("partNo").Value)
            PartName = Convert.ToString(gvData.Rows(counter).Cells("partName").Value)
            ModelCode = Convert.ToString(gvData.Rows(counter).Cells("ModelCode").Value)

            If Convert.ToString(gvData.Rows(counter).Cells("netWeight").Value).TrimStart.TrimEnd = String.Empty Then
                NETWeight = 0
            Else
                NETWeight = Convert.ToDecimal(gvData.Rows(counter).Cells("netWeight").Value)
            End If

            If Convert.ToString(gvData.Rows(counter).Cells("grossWeight").Value).TrimStart.TrimEnd = String.Empty Then
                GrossWeight = 0
            Else
                GrossWeight = Convert.ToDecimal(gvData.Rows(counter).Cells("grossWeight").Value)
            End If

            If Convert.ToString(gvData.Rows(counter).Cells("M3").Value).TrimStart.TrimEnd = String.Empty Then
                M3 = 0
            Else
                M3 = Convert.ToDecimal(gvData.Rows(counter).Cells("M3").Value)
            End If

            If Convert.ToString(gvData.Rows(counter).Cells("L").Value).TrimStart.TrimEnd = String.Empty Then
                PLLength = 0
            Else
                PLLength = Convert.ToDecimal(gvData.Rows(counter).Cells("L").Value)
            End If

            If Convert.ToString(gvData.Rows(counter).Cells("W").Value).TrimStart.TrimEnd = String.Empty Then
                PLWidth = 0
            Else
                PLWidth = Convert.ToDecimal(gvData.Rows(counter).Cells("W").Value)
            End If

            If Convert.ToString(gvData.Rows(counter).Cells("H").Value).TrimStart.TrimEnd = String.Empty Then
                PLHeight = 0
            Else
                PLHeight = Convert.ToDecimal(gvData.Rows(counter).Cells("H").Value)
            End If

            LotNo = Convert.ToString(gvData.Rows(counter).Cells("lotNo").Value)

            If Convert.ToString(gvData.Rows(counter).Cells("quantity").Value).TrimStart.TrimEnd = String.Empty Then
                Qty = 0
            Else
                Qty = Convert.ToDecimal(gvData.Rows(counter).Cells("quantity").Value)
            End If

            UOM = Convert.ToString(gvData.Rows(counter).Cells("uom").Value)
            NoOfInitialDelivery = Convert.ToString(gvData.Rows(counter).Cells("noOfInitialDelivery").Value)
            ECINo = Convert.ToString(gvData.Rows(counter).Cells("ECINo").Value).TrimStart.TrimEnd
            ECIDestination = Convert.ToString(gvData.Rows(counter).Cells("eciDescription").Value).TrimStart.TrimEnd
            Remarks = Convert.ToString(gvData.Rows(counter).Cells("remarks").Value).TrimStart.TrimEnd
            LCSID = Convert.ToString(gvData.Rows(counter).Cells("recordId").Value).TrimStart.TrimEnd
            CSVFileName = Convert.ToString(gvData.Rows(counter).Cells("CSVFileName").Value).TrimStart.TrimEnd

            If Convert.ToString(gvData.Rows(counter).Cells("dateUploaded").Value).TrimStart.TrimEnd = String.Empty Then
                DateUploadedToFSIB = Nothing
            Else
                DateUploadedToFSIB = Convert.ToDateTime(gvData.Rows(counter).Cells("dateUploaded").Value)
            End If

            CustomerCode = Convert.ToString(gvData.Rows(counter).Cells("customer").Value)

            If chkEnablePalletNo.Checked Then

                PalletNo = Convert.ToString(mcbPalletNo.SelectedValue)
                PalletNoYear = Convert.ToString(mcbPalletNo.EditorControl.CurrentRow.Cells("fldYear").Value)
                PalletID = Convert.ToString(ddPalletType.SelectedValue)

            Else

                PalletNo = 0
                PalletNoYear = 0
                PalletID = 0

            End If

            Dim success As Boolean = KillSwitch.addItemPL(
                                        PLID,
                                        rowType,
                                        PONumber,
                                        Activity,
                                        PartNo,
                                        PartName,
                                        ModelCode,
                                        NETWeight,
                                        GrossWeight,
                                        M3,
                                        PLLength,
                                        PLWidth,
                                        PLHeight,
                                        LotNo,
                                        PalletNo,
                                        PalletNoYear,
                                        PalletID,
                                        If(ddBoxType.SelectedIndex = -1, 0, Convert.ToString(ddBoxType.SelectedValue)),
                                        Qty,
                                        UOM,
                                        setMaxContainerPalletNo(PLID, PONumber, PartNo) + 1,
                                        NoOfInitialDelivery,
                                        ECINo,
                                        ECIDestination,
                                        Remarks,
                                        LCSID,
                                        CSVFileName,
                                        DateUploadedToFSIB,
                                        CustomerCode)

        Next

    End Sub

    Private Sub bwSave_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwSave.DoWork

        For counter As Integer = 0 To gvData.Rows.Count - 1

            PLID = txtId.Text
            rowType = Convert.ToString(gvData.Rows(counter).Cells("type").Value)
            PONumber = Convert.ToString(gvData.Rows(counter).Cells("PONumber").Value)
            Activity = Convert.ToString(gvData.Rows(counter).Cells("category").Value)
            PartNo = Convert.ToString(gvData.Rows(counter).Cells("partNo").Value)
            PartName = Convert.ToString(gvData.Rows(counter).Cells("partName").Value)
            ModelCode = Convert.ToString(gvData.Rows(counter).Cells("note").Value)

            If Convert.ToString(gvData.Rows(counter).Cells("netWeight").Value).TrimStart.TrimEnd = String.Empty Then
                NETWeight = 0
            Else
                NETWeight = Convert.ToDecimal(gvData.Rows(counter).Cells("netWeight").Value)
            End If

            If Convert.ToString(gvData.Rows(counter).Cells("grossWeight").Value).TrimStart.TrimEnd = String.Empty Then
                GrossWeight = 0
            Else
                GrossWeight = Convert.ToDecimal(gvData.Rows(counter).Cells("grossWeight").Value)
            End If

            If Convert.ToString(gvData.Rows(counter).Cells("M3").Value).TrimStart.TrimEnd = String.Empty Then
                M3 = 0
            Else
                M3 = Convert.ToDecimal(gvData.Rows(counter).Cells("M3").Value)
            End If

            If Convert.ToString(gvData.Rows(counter).Cells("L").Value).TrimStart.TrimEnd = String.Empty Then
                PLLength = 0
            Else
                PLLength = Convert.ToDecimal(gvData.Rows(counter).Cells("L").Value)
            End If

            If Convert.ToString(gvData.Rows(counter).Cells("W").Value).TrimStart.TrimEnd = String.Empty Then
                PLWidth = 0
            Else
                PLWidth = Convert.ToDecimal(gvData.Rows(counter).Cells("W").Value)
            End If

            If Convert.ToString(gvData.Rows(counter).Cells("H").Value).TrimStart.TrimEnd = String.Empty Then
                PLHeight = 0
            Else
                PLHeight = Convert.ToDecimal(gvData.Rows(counter).Cells("H").Value)
            End If

            LotNo = Convert.ToString(gvData.Rows(counter).Cells("lotNo").Value)

            If Convert.ToString(gvData.Rows(counter).Cells("quantity").Value).TrimStart.TrimEnd = String.Empty Then
                Qty = 0
            Else
                Qty = Convert.ToDecimal(gvData.Rows(counter).Cells("quantity").Value)
            End If

            UOM = Convert.ToString(gvData.Rows(counter).Cells("uom").Value)
            NoOfInitialDelivery = Convert.ToString(gvData.Rows(counter).Cells("noOfInitialDelivery").Value)
            ECINo = Convert.ToString(gvData.Rows(counter).Cells("ECINo").Value).TrimStart.TrimEnd
            ECIDestination = Convert.ToString(gvData.Rows(counter).Cells("eciDescription").Value).TrimStart.TrimEnd
            Remarks = Convert.ToString(gvData.Rows(counter).Cells("remarks").Value).TrimStart.TrimEnd
            LCSID = Convert.ToString(gvData.Rows(counter).Cells("recordId").Value).TrimStart.TrimEnd
            CSVFileName = Convert.ToString(gvData.Rows(counter).Cells("CSVFileName").Value).TrimStart.TrimEnd

            If Convert.ToString(gvData.Rows(counter).Cells("dateUploaded").Value).TrimStart.TrimEnd = String.Empty Then
                DateUploadedToFSIB = Nothing
            Else
                DateUploadedToFSIB = Convert.ToDateTime(gvData.Rows(counter).Cells("dateUploaded").Value)
            End If

            CustomerCode = Convert.ToString(gvData.Rows(counter).Cells("customer").Value)

            If chkEnablePalletNo.Checked Then

                PalletNo = Convert.ToString(mcbPalletNo.SelectedValue)
                PalletNoYear = Convert.ToString(mcbPalletNo.EditorControl.CurrentRow.Cells("fldYear").Value)
                PalletID = Convert.ToString(ddPalletType.SelectedValue)

            Else

                PalletNo = 0
                PalletNoYear = 0
                PalletID = 0

            End If

            If KillSwitch.checkPOitem(PONumber, PartNo) Then
                Dim success As Boolean = KillSwitch.addItemPL(
                                        PLID,
                                        rowType,
                                        PONumber,
                                        Activity,
                                        PartNo,
                                        PartName,
                                        ModelCode,
                                        NETWeight,
                                        GrossWeight,
                                        M3,
                                        PLLength,
                                        PLWidth,
                                        PLHeight,
                                        LotNo,
                                        PalletNo,
                                        PalletNoYear,
                                        PalletID,
                                        If(ddBoxType.SelectedIndex = -1, 0, Convert.ToString(ddBoxType.SelectedValue)),
                                        Qty,
                                        UOM,
                                        setMaxContainerPalletNo(PLID, PONumber, PartNo) + 1,
                                        NoOfInitialDelivery,
                                        ECINo,
                                        ECIDestination,
                                        Remarks,
                                        LCSID,
                                        CSVFileName,
                                        DateUploadedToFSIB,
                                        CustomerCode)

                If success Then
                    lineStat = "OK"
                Else
                    lineStat = "NG"
                End If
            Else
                lineStat = "NG"
            End If

            Dim percent As Double = counter / gvData.Rows.Count * 100
            lineNo = counter
            RadProgressBarElement1.Text = "Saving..."
            bwSave.ReportProgress(Convert.ToInt32(percent))
            Threading.Thread.Sleep(20)

        Next

    End Sub

    Private Sub bwSave_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwSave.ProgressChanged
        gvData.CurrentRow = gvData.Rows(lineNo)
        gvData.CurrentRow.Cells(0).Value = lineStat
        gvData.CurrentRow.Cells("warning").Value = errorMessage

        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwSave_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwSave.RunWorkerCompleted
        RadProgressBarElement1.Value1 = 100
        RadProgressBarElement1.Text = "Done"

    End Sub

    Public Function setMaxContainerPalletNo(headerID As Integer, poNo As String, custPartNo As String) As String

        Dim maxContainerPalletNo As String = 0

        Dim con As New MySqlConnection(ConnString)
        Dim myDBConnection As New MySqlConnection
        myDBConnection = con

        Dim mySP As String = "SP_GetMaxContainerPalletNo"
        Dim myCommand As New MySqlCommand(mySP, myDBConnection)
        myCommand.CommandType = CommandType.StoredProcedure
        myCommand.Parameters.AddWithValue("headerID", headerID)
        myCommand.Parameters.AddWithValue("poNo", poNo)
        myCommand.Parameters.AddWithValue("custPartNo", custPartNo)
        myCommand.Parameters.AddWithValue("maxContainerPalletNo", maxContainerPalletNo)
        myCommand.Parameters("maxContainerPalletNo").Direction = ParameterDirection.Output

        myDBConnection.Open()

        myCommand.ExecuteScalar()
        maxContainerPalletNo = myCommand.Parameters("maxContainerPalletNo").Value

        myDBConnection.Close()

        Return maxContainerPalletNo

    End Function

    Private Sub cbbStartImport_Click(sender As Object, e As EventArgs) Handles cbbStartImport.Click

        If chkEnablePalletNo.Checked Then
            If mcbPalletNo.SelectedValue Is Nothing Then
                RadMessageBox.Show("Select the pallet number properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Error)

                Exit Sub
            End If
        End If

        If countError() > 0 Then
            RadMessageBox.Show("Please fix the error first before you proceed", "Warning", MessageBoxButtons.OK, RadMessageIcon.Error)

            Exit Sub
        End If


        If RadMessageBox.Show("Are you sure you want to continue?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            If bwSave.IsBusy = False Then

                aedType = 1

                mcbPalletNo.Enabled = False
                ddBoxType.Enabled = False
                mcbBoxSizePreset.Enabled = False
                ddPalletType.Enabled = False
                mcbPalletSizePreset.Enabled = False
                bePath.Enabled = False
                cbbStartImport.Enabled = False
                cbbLoadCSVData.Enabled = False
                'cbbClearList.Enabled = False
                'cbbDeleteSelected.Enabled = False
                cbbPutPONumber.Enabled = False
                cbtgCustom.Enabled = False

                bwSave.RunWorkerAsync()

                'test()

            End If

        End If

    End Sub

    Shared Function getCustomerName(ByVal customerCode As String) As String

        getCustomerName = Nothing

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = '" & customerCode & "' ")

        If row IsNot Nothing Then

            getCustomerName = Convert.ToString(row.Item("fldCustomerName"))

        End If

        Return getCustomerName

    End Function

    Public Function validateItemOnPaste(ByVal type As String, ByVal customerPartNo As String, ByVal poNo As String, ByVal customerCode As String) As String

        validateItemOnPaste = Nothing

        If type = "NORMAL" And cbtgCustom.ToggleState = Enumerations.ToggleState.Off Then

            Dim row As DataRow = Nothing

            row = Slipknot.rowSelectManual("SELECT fldId FROM tblItemMasterPerCustomer WHERE (fldCustomerPartNo = '" & customerPartNo & "' OR fldPartLevel = '" & customerPartNo & "') AND fldCustomerCode = '" & txtCustomer.Text & "' ")

            If row Is Nothing Then

                validateItemOnPaste = "Customer Part No. not found in Masterlist"

                Return validateItemOnPaste
                Exit Function

            End If

            row = Slipknot.rowSelectManual("SELECT T0.fldId FROM tblPOD T0 WHERE T0.fldCustomerPartNo = '" & customerPartNo & "' AND T0.fldPONo = '" & poNo & "' ")

            If row Is Nothing Then

                validateItemOnPaste = "No Purchase Order (PO) exits for this Part Number"

                Return validateItemOnPaste
                Exit Function

            End If

            If txtCustomer.Text <> customerCode Then

                validateItemOnPaste = "Wrong customer"

                Return validateItemOnPaste
                Exit Function

            End If

        ElseIf type = "NORMAL" And cbtgCustom.ToggleState = Enumerations.ToggleState.On Then

            Dim row As DataRow = Nothing

            row = Slipknot.rowSelectManual("SELECT fldId FROM tblItemMasterPerCustomer WHERE (fldCustomerPartNo = '" & customerPartNo & "' OR fldPartLevel = '" & customerPartNo & "') AND fldCustomerCode = '" & txtCustomer.Text & "' ")

            If row Is Nothing Then

                validateItemOnPaste = "Customer Part No. not found in Masterlist"

                Return validateItemOnPaste
                Exit Function

            End If

            row = Slipknot.rowSelectManual("SELECT T0.fldId FROM tblPOD T0 WHERE T0.fldCustomerPartNo = '" & customerPartNo & "' AND T0.fldPONo = '" & poNo & "' ")

            If row Is Nothing Then

                validateItemOnPaste = "No Purchase Order (PO) exits for this Part Number"

                Return validateItemOnPaste
                Exit Function

            End If

            'If txtCustomer.Text <> customerCode Then

            '    validateItemOnPaste = "Wrong customer"

            '    Return validateItemOnPaste
            '    Exit Function

            'End If

        End If

        Return validateItemOnPaste
    End Function

    Function countError() As Integer

        countError = 0

        For i As Integer = 0 To gvData.Rows.Count - 1

            If Convert.ToString(gvData.Rows(i).Cells("status").Value) = "NG" Then
                countError = countError + 1
            End If

        Next

        Return countError
    End Function

    Private Sub countGridError()

        Dim errorCount As Integer = 0

        For Each row As GridViewRowInfo In gvData.Rows

            If row.Cells("status").Value <> String.Empty Then
                errorCount = errorCount + 1
            End If

        Next

        If errorCount < 1 And gvData.Rows.Count > 0 Then
            cbbStartImport.Enabled = True
        Else
            cbbStartImport.Enabled = False
        End If

    End Sub

    Function loadCSVFile(ByVal filePath As String) As Boolean

        Try

            Dim fileInfo As New FileInfo(filePath)
            Dim fileName As String = fileInfo.Name

            Dim items = (From line In IO.File.ReadAllLines(filePath)
                         Select Array.ConvertAll(line.Split(","c), Function(v) _
                         v.ToString.TrimStart(""" ".ToCharArray).TrimEnd(""" ".ToCharArray))).ToArray

            Dim Your_DT As New DataTable
            For x As Integer = 0 To items(0).GetUpperBound(0)
                Your_DT.Columns.Add()
            Next

            For Each a In items
                Dim dr As DataRow = Your_DT.NewRow
                dr.ItemArray = a
                Your_DT.Rows.Add(dr)
            Next

            Dim result = (From T0 In Your_DT.AsEnumerable()
                          Select New With
                              {
                              .type = "NORMAL",
                              .customer = T0("Column1"),
                              .customerName = getCustomerName(.customer),
                              .partNo = T0("Column2"),
                              .recordId = T0("Column3"),
                              .quantity = T0("Column5"),
                              .dateUploaded = T0("Column6"),
                              .partName = GetPartNameFromScannedCSV(.recordId),
                              .category = GetActivity(.partNo),
                              .lotNo = LotNo,
                              .note = Note,
                              .activity = GetActivity(.partNo),
                              .uom = UOM,
                              .CSVFileName = fileName,
                              .boxType = ddBoxType.Text,
                              .netWeight = computeNetWeight(.boxType),
                              .grossWeight = computeGrossWeight(.boxType),
                              .warning = validateItemOnPaste(.type, .partNo, "", .customer),
                              .status = If(.warning = String.Empty, String.Empty, "NG")
            }).ToList

            Dim dt As DataTable = Slipknot.convertToDatatable(result)

            If dt.Rows.Count > My.Settings.setMaxBoxPerPallet Then
                RadMessageBox.Show("CSV file contains records that is more than the maximum boxes per pallet threshold which is " & My.Settings.setMaxBoxPerPallet & " ", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

                Return False
                Exit Function
            End If

            gvData.DataSource = result

            changeNetGrossWeight()
            changeBoxPreset()
            changePalletPreset()

        Catch ex As Exception

            RadMessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK, RadMessageIcon.Error)

            Return False
            Exit Function
        End Try

        Return True
    End Function

    Function makeCustomerWarning(ByVal custCode As String) As String

        Dim warning As String = String.Empty

        Dim dr As DataRow = Slipknot.rowSelectManual("SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = '" & custCode & "' LIMIT 1")

        If dr IsNot Nothing Then

            If Not (
                (txtCustomer.Text = "MINDA") AndAlso
                (Convert.ToString(dr.Item("fldCustomerName")) = "FME")
                ) Then

                If txtCustomer.Text <> Convert.ToString(dr.Item("fldCustomerName")) Then
                    warning = "This LCS is not for customer " & txtCustomer.Text & ""
                End If

            End If

        Else
            warning = "Customer is LCS not found in masterlist"
        End If

        Return warning
    End Function

    Function computeNetWeight(ByVal boxType As String) As Decimal

        If boxType = "Polytainer" Then
            computeNetWeight = polyItemWeight
        Else
            computeNetWeight = 0
        End If

        Return computeNetWeight

    End Function

    Function computeGrossWeight(ByVal boxType As String) As Decimal

        If boxType = "Polytainer" Then

            Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldWeight FROM tblContainer WHERE fldID = '" & ddPalletType.SelectedValue & "'")

            If row IsNot Nothing Then
                computeGrossWeight = polyItemWeight + Convert.ToDecimal(row.Item("fldWeight"))
            Else
                computeGrossWeight = 0
            End If
        Else
            computeGrossWeight = 0
        End If

        Return computeGrossWeight

    End Function

    Private Sub chkEnablePalletNo_Click(sender As Object, e As EventArgs) Handles chkEnablePalletNo.Click

        If chkEnablePalletNo.Checked Then

            mcbPalletNo.Enabled = False
            ddBoxType.Enabled = False
            ddPalletType.Enabled = False

            mcbPalletNo.SelectedIndex = -1
            ddBoxType.SelectedIndex = -1
            ddPalletType.SelectedIndex = -1

        Else

            mcbPalletNo.Enabled = True
            ddBoxType.Enabled = True
            ddPalletType.Enabled = True

        End If

    End Sub

    Private Sub loadBoxType()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblContainer")

        ddBoxType.DataSource = dt
        ddBoxType.ValueMember = "fldID"
        ddBoxType.DisplayMember = "fldType"

        ddBoxType.SelectedIndex = -1

    End Sub

    Private Sub loadPalletType()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblPallet")

        ddPalletType.DataSource = dt
        ddPalletType.ValueMember = "fldID"
        ddPalletType.DisplayMember = "fldType"

        ddPalletType.SelectedIndex = -1

    End Sub

    Private Sub loadPallet()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(fldId)

        Dim fldPLID As New GridViewTextBoxColumn("PL ID")
        fldPLID.FieldName = "fldPLID"
        fldPLID.IsVisible = False
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(fldPLID)

        Dim fldPalletNo As New GridViewTextBoxColumn("PALLET NO.")
        fldPalletNo.FieldName = "fldPalletNo"
        fldPalletNo.IsVisible = False
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(fldPalletNo)

        Dim fldYear As New GridViewTextBoxColumn("YEAR")
        fldYear.FieldName = "fldYear"
        fldYear.IsVisible = False
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(fldYear)

        Dim palletNoYear As New GridViewTextBoxColumn("PALLET NO. / YEAR")
        palletNoYear.FieldName = "palletNoYear"
        palletNoYear.TextAlignment = ContentAlignment.MiddleCenter
        palletNoYear.Width = 120
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(palletNoYear)

        Dim used As New GridViewCheckBoxColumn("USED")
        used.FieldName = "used"
        used.Width = 50
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(used)

        Dim dtPallet As DataTable = Slipknot.dbSelectManual("SELECT 
                                                             fldId, 
                                                             fldPLID,
                                                             IF(LENGTH(fldPalletNo) < 3,    LPAD(fldPalletNo, 2, 0), fldPalletNo) AS fldPalletNo, 
                                                             fldYear, 
                                                             CONCAT(IF(LENGTH(fldPalletNo) < 3, LPAD(fldPalletNo, 2, 0), fldPalletNo), ' / ' , fldYear) AS palletNoYear,
                                                             IF((SELECT fldID FROM tblItemPL WHERE fldPalletNumber = tblPalletNoPerPL.fldPalletNo AND fldPalletNumberYear = tblPalletNoPerPL.fldYear AND fldHeaderID = '" & txtId.Text & "' LIMIT 1) IS NULL, 0, 1) AS used
                                                             FROM 
                                                             tblPalletNoPerPL 
                                                             WHERE 
                                                             fldPLID = '" & txtId.Text & "' 
                                                             ORDER BY 
                                                             fldYear, fldPalletNo ASC")

        mcbPalletNo.DataSource = dtPallet

        mcbPalletNo.ValueMember = "fldPalletNo"
        mcbPalletNo.DisplayMember = "palletNoYear"
        mcbPalletNo.MultiColumnComboBoxElement.DropDownWidth = 220

        mcbPalletNo.SelectedIndex = -1

    End Sub

    Private Sub loadBoxSizePreset()

        Dim fldPresetName As New GridViewTextBoxColumn("NAME")
        fldPresetName.FieldName = "fldPresetName"
        fldPresetName.Width = 230
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns.Add(fldPresetName)

        Dim fldLength As New GridViewDecimalColumn("LENGTH (cm)")
        fldLength.FieldName = "fldLength"
        fldLength.Width = 90
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns.Add(fldLength)
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns("fldLength").FormatString = "{0:N2}"

        Dim fldWidth As New GridViewDecimalColumn("WIDTH (cm)")
        fldWidth.FieldName = "fldWidth"
        fldWidth.Width = 90
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns.Add(fldWidth)
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns("fldWidth").FormatString = "{0:N2}"

        Dim fldHeight As New GridViewDecimalColumn("HEIGHT (cm)")
        fldHeight.FieldName = "fldHeight"
        fldHeight.Width = 90
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns.Add(fldHeight)
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns("fldHeight").FormatString = "{0:N2}"

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblBoxSizePreset WHERE fldPresetType = 'Box'")

        mcbBoxSizePreset.DataSource = dt
        mcbBoxSizePreset.ValueMember = "fldId"
        mcbBoxSizePreset.DisplayMember = "fldPresetName"
        mcbBoxSizePreset.MultiColumnComboBoxElement.DropDownWidth = 560

        mcbBoxSizePreset.SelectedIndex = -1
    End Sub

    Private Sub loadPalletSizePreset()

        Dim fldPresetName As New GridViewTextBoxColumn("NAME")
        fldPresetName.FieldName = "fldPresetName"
        fldPresetName.Width = 230
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns.Add(fldPresetName)

        Dim fldLength As New GridViewDecimalColumn("LENGTH (cm)")
        fldLength.FieldName = "fldLength"
        fldLength.Width = 90
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns.Add(fldLength)
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns("fldLength").FormatString = "{0:N2}"

        Dim fldWidth As New GridViewDecimalColumn("WIDTH (cm)")
        fldWidth.FieldName = "fldWidth"
        fldWidth.Width = 90
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns.Add(fldWidth)
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns("fldWidth").FormatString = "{0:N2}"

        Dim fldHeight As New GridViewDecimalColumn("HEIGHT (cm)")
        fldHeight.FieldName = "fldHeight"
        fldHeight.Width = 90
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns.Add(fldHeight)
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns("fldHeight").FormatString = "{0:N2}"

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblBoxSizePreset WHERE fldPresetType = 'Pallet'")

        mcbPalletSizePreset.DataSource = dt
        mcbPalletSizePreset.ValueMember = "fldId"
        mcbPalletSizePreset.DisplayMember = "fldPresetName"
        mcbPalletSizePreset.MultiColumnComboBoxElement.DropDownWidth = 560

        mcbPalletSizePreset.SelectedIndex = -1

    End Sub

    Private Sub ddBoxType_SelectedIndexChanged(sender As Object, e As UI.Data.PositionChangedEventArgs) Handles ddBoxType.SelectedIndexChanged

        changeNetGrossWeight()

    End Sub

    Private Sub changeNetGrossWeight()

        For i As Integer = 0 To gvData.Rows.Count - 1

            gvData.Rows(i).Cells("boxType").Value = ddBoxType.Text

            If ddBoxType.Text = "Polytainer" Then
                gvData.Rows(i).Cells("netWeight").Value = polyItemWeight

                Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldWeight FROM tblContainer WHERE fldID = '" & Convert.ToString(ddPalletType.SelectedValue) & "'")

                If row IsNot Nothing Then
                    gvData.Rows(i).Cells("grossWeight").Value = polyItemWeight + Convert.ToDecimal(row.Item("fldWeight"))
                Else
                    gvData.Rows(i).Cells("grossWeight").Value = 0
                End If

            Else
                gvData.Rows(i).Cells("netWeight").Value = 0
                gvData.Rows(i).Cells("grossWeight").Value = 0
            End If

        Next

        If ddBoxType.Text = "Polytainer" Then

            mcbBoxSizePreset.SelectedIndex = -1
            mcbBoxSizePreset.Enabled = False

        Else
            mcbBoxSizePreset.Enabled = True
            mcbBoxSizePreset.Select()

            mcbBoxSizePreset.MultiColumnComboBoxElement.Columns.Clear()

            loadBoxSizePreset()

        End If

    End Sub

    Private Sub mcbBoxSizePreset_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbBoxSizePreset.SelectedIndexChanged
        changeBoxPreset()
    End Sub

    Private Sub changeBoxPreset()

        If ddBoxType.Text = "Carton" Then

            If mcbBoxSizePreset.SelectedIndex <> -1 Then

                Dim length As Decimal = Convert.ToDecimal(mcbBoxSizePreset.EditorControl.CurrentRow.Cells("fldLength").Value)
                Dim width As Decimal = Convert.ToDecimal(mcbBoxSizePreset.EditorControl.CurrentRow.Cells("fldWidth").Value)
                Dim Height As Decimal = Convert.ToDecimal(mcbBoxSizePreset.EditorControl.CurrentRow.Cells("fldHeight").Value)

                Dim grossWeight As Decimal = (length * width * Height) / airlineMeasurement
                Dim netWeight As Decimal = grossWeight - boxWeight

                For i As Integer = 0 To gvData.Rows.Count - 1

                    gvData.Rows(i).Cells("netWeight").Value = netWeight
                    gvData.Rows(i).Cells("grossWeight").Value = grossWeight

                Next

            End If

        End If

    End Sub

    Private Sub mcbPalletSizePreset_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbPalletSizePreset.SelectedIndexChanged
        changePalletPreset()
    End Sub

    Private Sub changePalletPreset()

        If mcbPalletSizePreset.SelectedIndex <> -1 Then

            Dim length As Double = Convert.ToDouble(mcbPalletSizePreset.EditorControl.CurrentRow.Cells("fldLength").Value)
            Dim width As Double = Convert.ToDouble(mcbPalletSizePreset.EditorControl.CurrentRow.Cells("fldWidth").Value)
            Dim Height As Double = Convert.ToDouble(mcbPalletSizePreset.EditorControl.CurrentRow.Cells("fldHeight").Value)

            Dim m3 As Double = (length * width * Height) / containerComputation

            For i As Integer = 0 To gvData.Rows.Count - 1

                gvData.Rows(i).Cells("M3").Value = m3
                gvData.Rows(i).Cells("L").Value = length
                gvData.Rows(i).Cells("W").Value = width
                gvData.Rows(i).Cells("H").Value = Height

            Next

        End If

    End Sub

    Private Sub cbbPutPONumber_Click(sender As Object, e As EventArgs) Handles cbbPutPONumber.Click

        If gvData.SelectedRows.Count > 0 Then

            Dim frm As New FrmPONumber()

            frm.txtCustomerCode.Text = txtCustomer.Text

            frm.ShowDialog()
            frm.Dispose()

        End If

    End Sub

    Private Sub cbtgCustom_Click(sender As Object, e As EventArgs) Handles cbtgCustom.Click

        panelPath.Visible = False
        gvData.DataSource = Nothing

        If cbtgCustom.ToggleState = Enumerations.ToggleState.Off Then
            cbbLoadCSVData.Text = "Paste"
            cbbLoadCSVData.Image = My.Resources.paste_plain
        Else
            cbbLoadCSVData.Text = "Load CSV Data"
            cbbLoadCSVData.Image = My.Resources.export_excel
        End If

    End Sub

    Private Sub makeCheckingHistory()

        Dim tempTable As New DataTable
        tempTable.Columns.Add("rowIndex", GetType(Integer))
        tempTable.Columns.Add("ID", GetType(String))
        tempTable.Columns.Add("PONo", GetType(String))
        tempTable.Columns.Add("partNo", GetType(String))
        tempTable.Columns.Add("POQty", GetType(Decimal))
        tempTable.Columns.Add("usedQty", GetType(Decimal))
        tempTable.Columns.Add("remQty", GetType(Decimal))
        tempTable.Columns.Add("status", GetType(String))
        tempTable.Columns.Add("ETDFEAP", GetType(DateTime))

        Dim dtPOD As DataTable = Slipknot.dbSelectManual("SELECT T0.fldID, T0.fldPONo, T0.fldCustomerPartNo, T0.fldQty, T1.fldETDFEAP FROM tblPOD T0 LEFT JOIN tblPOH T1 ON T0.fldPONo = T1.fldPONo WHERE T1.fldCustomer = '" & txtCustomer.Text & "' AND T1.fldETDFEAP IS NOT NULL ORDER BY T1.fldETDFEAP ")

        Dim dtItemPL As DataTable = Slipknot.dbSelectManual("SELECT fldPONumber, fldCustomerPartNumber, fldQty FROM tblItemPL WHERE fldPONumber IS NOT NULL AND fldCustCode = '" & txtCustomer.Text & "'")

        Dim origQty As Integer
        Dim usedQty As Integer
        Dim remQty As Integer
        Dim qtyStatus As String
        Dim rowIndex As Integer = 0

        For Each row As DataRow In dtPOD.Rows

            origQty = Convert.ToInt32(row.Item("fldQty"))

            Dim result = (From T0 In dtItemPL.AsEnumerable
                          Where T0("fldPONumber") = Convert.ToString(row.Item("fldPONo")) And T0("fldCustomerPartNumber") = Convert.ToString(row.Item("fldCustomerPartNo"))
                          Group By Keys = New With {
                                  Key .fldPONumber = T0.Field(Of String)("fldPONumber")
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

            tempTable.Rows.Add(rowIndex, Convert.ToString(row.Item("fldID")), Convert.ToString(row.Item("fldPONo")), Convert.ToString(row.Item("fldCustomerPartNo")), origQty, usedQty, remQty, qtyStatus, Convert.ToDateTime(row.Item("fldETDFEAP")))

            rowIndex = rowIndex + 1

        Next

        gvChecking.DataSource = tempTable

        Dim r2 = (From T0 In tempTable.AsEnumerable Where T0("status") = "Pending" Or T0("status") = "Incomplete"
                  Select New With {
                      .rowIndex = T0("rowIndex"),
                      .ID = T0("ID"),
                      .PONo = T0("PONo"),
                      .partNo = T0("partNo"),
                      .POQty = T0("POQty"),
                      .usedQty = T0("usedQty"),
                      .remQty = T0("remQty"),
                      .status = T0("status")
                  }).ToList

        dtPOAssignment = Slipknot.convertToDatatable(r2)

        'RadGridView1.DataSource = dtPOAssignment
    End Sub

    Private Sub assignPO()

        Dim foundRowIndex As Integer
        Dim foundID As String = Nothing
        Dim foundPO As String = Nothing

        Dim partNo As String
        Dim qty As Decimal

        For Each row As GridViewRowInfo In gvData.Rows

            partNo = Convert.ToString(row.Cells("partNo").Value)
            qty = Convert.ToDecimal(row.Cells("quantity").Value)

            Dim res = (From T0 In dtPOAssignment.AsEnumerable Where T0("partNo") = partNo And (T0("status") = "Pending" Or T0("status") = "Incomplete")
                       Select New With {
                        .rowIndex = T0("rowIndex"),
                        .ID = T0("ID"),
                        .PONo = T0("PONo")
                    }).Take(1).ToList

            If res.Count > 0 Then

                For Each r In res
                    foundRowIndex = r.rowIndex
                    foundID = r.ID
                    foundPO = r.PONo
                Next

                'UPDATE VALUE TO HISTORY CHECKING GRID
                '---<
                row.Cells("PONumber").Value = foundPO

                If Convert.ToString(row.Cells("warning").Value) = "No Purchase Order (PO) exits for this Part Number" Then
                    row.Cells("status").Value = String.Empty
                    row.Cells("warning").Value = String.Empty
                End If

                Dim newStatus As String = Nothing
                Dim newUsedQty As Decimal = Convert.ToDecimal(gvChecking.Rows(foundRowIndex).Cells("usedQty").Value) + qty
                Dim newRemQty As Decimal = Convert.ToDecimal(gvChecking.Rows(foundRowIndex).Cells("POQty").Value) - newUsedQty

                gvChecking.Rows(foundRowIndex).Cells("usedQty").Value = newUsedQty
                gvChecking.Rows(foundRowIndex).Cells("remQty").Value = newRemQty

                If Convert.ToDecimal(gvChecking.Rows(foundRowIndex).Cells("usedQty").Value) <= 0 Then

                    newStatus = "Pending"

                ElseIf Convert.ToDecimal(gvChecking.Rows(foundRowIndex).Cells("usedQty").Value) < Convert.ToDecimal(gvChecking.Rows(foundRowIndex).Cells("POQty").Value) Then

                    newStatus = "Incomplete"

                ElseIf Convert.ToDecimal(gvChecking.Rows(foundRowIndex).Cells("usedQty").Value) = Convert.ToDecimal(gvChecking.Rows(foundRowIndex).Cells("POQty").Value) Then

                    newStatus = "Completed"

                ElseIf Convert.ToDecimal(gvChecking.Rows(foundRowIndex).Cells("usedQty").Value) > Convert.ToDecimal(gvChecking.Rows(foundRowIndex).Cells("POQty").Value) Then

                    newStatus = "Exceeded"

                Else

                    newStatus = ""

                End If

                gvChecking.Rows(foundRowIndex).Cells("status").Value = newStatus

                '>---

                'UPDATE VALUE TO dtPOAssignment DATATABLE

                For i As Integer = 0 To dtPOAssignment.Rows.Count - 1

                    If dtPOAssignment.Rows(i).Item("rowIndex") = foundRowIndex Then
                        dtPOAssignment.Rows(i).Item("usedQty") = newUsedQty
                        dtPOAssignment.Rows(i).Item("remQty") = newRemQty
                        dtPOAssignment.Rows(i).Item("status") = newStatus
                    End If

                Next

            End If

        Next

        'RadGridView1.DataSource = dtPOAssignment

    End Sub

    Private Sub gvChecking_CellFormatting(sender As Object, e As Telerik.WinControls.UI.CellFormattingEventArgs) Handles gvChecking.CellFormatting

        If e.CellElement.RowInfo.Cells("status").Value = "Pending" And e.CellElement.ColumnInfo.Name = "status" Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.BackColor = Color.Red
            e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
        ElseIf e.CellElement.RowInfo.Cells("status").Value = "Incomplete" And e.CellElement.ColumnInfo.Name = "status" Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.BackColor = Color.Orange
            e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
        ElseIf e.CellElement.RowInfo.Cells("status").Value = "Completed" And e.CellElement.ColumnInfo.Name = "status" Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.BackColor = Color.Green
            e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
        ElseIf e.CellElement.RowInfo.Cells("status").Value = "Exceeded" And e.CellElement.ColumnInfo.Name = "status" Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.BackColor = Color.Blue
            e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
        Else
            e.CellElement.DrawFill = False
            e.CellElement.BackColor = DefaultBackColor
        End If

    End Sub

    Private Sub cbbExport_Click(sender As Object, e As EventArgs) Handles cbbExport.Click

        If gvChecking.ChildRows.Count > 0 Then

            Dim spreadStreamExport As New GridViewSpreadStreamExport(Me.gvChecking)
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

    'Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

    '    makeCheckingHistory()

    'End Sub

    Private Sub frmImportItemPL_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        If KillSwitch.addOnGoingPL(txtCustomer.Text) Then
            ongoingPL = txtCustomer.Text
        End If
    End Sub

    Private Sub frmImportItemPL_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If KillSwitch.deleteOnGoingPL(txtCustomer.Text) Then
            ongoingPL = Nothing
        End If
    End Sub

End Class
