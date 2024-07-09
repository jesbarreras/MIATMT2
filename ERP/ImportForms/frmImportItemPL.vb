Imports System.ComponentModel
Imports System.IO
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased
Public Class frmImportItemPL

    Private LotNo As String = Nothing
    Private Note As String = Nothing
    Private UOM As String = Nothing
    Private fileToCopy As String
    Private Sub frmImportItemSpecs_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        readyGrid()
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

    Private Sub cbbPaste_Click(sender As Object, e As EventArgs) Handles cbbLoadCSVData.Click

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

                RadMessageBox.Show("There are more than 1 CSV files in source directory, please browse the specific file that you want to upload", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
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

        'Try

        '    gvData.DataSource = Nothing

        '    Dim table As DataTable = Slipknot.getClipboard

        '    Dim joinResult As IEnumerable = (From T0 In table.AsEnumerable()
        '                                     Select New With
        '                                         {
        '                                           .fldItemNo = T0.Item(0),
        '                                           .fldCustomerPartNo = T0.Item(1),
        '                                           .fldUnitPrice1 = T0.Item(2),
        '                                           .fldUnitPrice2 = T0.Item(3),
        '                                           .fldStdLot = T0.Item(4),
        '                                           .fldQty = T0.Item(5),
        '                                           .fldRemarks = T0.Item(6),
        '                                           .fldWarning = validateItemOnPaste(.fldCustomerPartNo),
        '                                           .Status = If(.fldWarning = String.Empty, String.Empty, "NG")
        '                                         }).ToList

        '    gvData.DataSource = joinResult

        'Catch ex As Exception
        '    RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        'End Try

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

    Private Function GetPartName(ByVal id As String) As String

        GetPartName = Nothing
        LotNo = Nothing
        Note = Nothing

        id = Convert.ToInt32(id.Replace("XAA3", ""))

        Dim row As DataRow = Slipknot.rowSelectManual_LCS("SELECT fldPartname, fldNote, fldLotNo FROM tblLotContainerFSIB WHERE fldId = '" & id & "' LIMIT 1")

        If row IsNot Nothing Then
            GetPartName = Convert.ToString(row.Item("fldPartname"))
            Note = Convert.ToString(row.Item("fldNote"))
            LotNo = Convert.ToString(row.Item("fldLotNo"))
        End If

        Return GetPartName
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

    Private Sub cbbDeleteSelected_Click(sender As Object, e As EventArgs) Handles cbbDeleteSelected.Click
        If RadMessageBox.Show("Are you sure you want to delete " & gvData.SelectedRows.Count & " selected row(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
            Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(Me.gvData.SelectedRows.Count - 1) {}
            Me.gvData.SelectedRows.CopyTo(rows, 0)

            For i As Integer = 0 To rows.Length - 1
                Me.gvData.Rows.Remove(rows(i))
            Next

        End If
    End Sub

    Private Sub cbbClearList_Click(sender As Object, e As EventArgs) Handles cbbClearList.Click

        If RadMessageBox.Show("Are you sure you want to clear the list?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
            gvData.DataSource = Nothing

        End If

    End Sub

    Private Sub gvData_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvData.CellFormatting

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
        gvData.CurrentRow.Cells(0).Value = lineStat
        gvData.CurrentRow.Cells("fldWarning").Value = errorMessage

        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwSave_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwSave.RunWorkerCompleted
        RadProgressBarElement1.Value1 = 100
        RadProgressBarElement1.Text = "Done"

    End Sub

    Private Sub cbbStartImport_Click(sender As Object, e As EventArgs) Handles cbbStartImport.Click
        If bwSave.IsBusy = False Then
            If RadMessageBox.Show("Are you sure want to upload the data?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                bwSave.RunWorkerAsync()
            End If
        End If
    End Sub

    Private Function validateItemOnPaste(ByVal customerPartNo As String) As String

        validateItemOnPaste = Nothing

        Dim row As DataRow = Nothing

        row = Slipknot.rowSelectManual("SELECT fldId FROM tblItemMasterPerCustomer WHERE (fldCustomerPartNo = '" & customerPartNo & "' OR fldPartLevel = '" & customerPartNo & "') AND fldCustomerCode = '" & txtCustomer.Text & "' ")

        If row Is Nothing Then

            validateItemOnPaste = "Customer Part No. not found in Masterlist"

            Return validateItemOnPaste
            Exit Function

        End If

        Return validateItemOnPaste
    End Function

    Private Sub countGridError()

        Dim errorCount As Integer = 0

        For Each row As GridViewRowInfo In gvData.Rows

            If row.Cells("Status").Value <> String.Empty Then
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

            'Dim result = (From T0 In Your_DT.AsEnumerable()
            '              Select New With
            '                  {
            '                  .customer = T0("Column1"),
            '                  .partNo = T0("Column2"),
            '                  .recordId = T0("Column3"),
            '                  .quantity = T0("Column5"),
            '                  .dateUploaded = T0("Column6"),
            '                  .partName = GetPartName(.recordId),
            '                  .lotNo = LotNo,
            '                  .note = Note,
            '                  .activity = GetActivity(.partNo),
            '                  .uom = UOM,
            '                  .CSVFileName = fileName,
            '                  .boxType = ddBoxType.Text,
            '                  .netWeight = computeNetWeight(.boxType),
            '                  .grossWeight = computeGrossWeight(.boxType),
            '                  .warning = makeCustomerWarning(.customer),
            '                  .status = setStatus(.warning)
            '}).ToList

            Dim result = (From T0 In Your_DT.AsEnumerable()
                          Select New With
                              {
                              .customer = T0("Column1"),
                              .partNo = T0("Column2"),
                              .recordId = T0("Column3"),
                              .quantity = T0("Column5"),
                              .dateUploaded = T0("Column6"),
                              .partName = GetPartName(.recordId),
                              .lotNo = LotNo,
                              .note = Note,
                              .activity = GetActivity(.partNo),
                              .uom = UOM,
                              .CSVFileName = fileName
            }).ToList

            Dim dt As DataTable = Slipknot.convertToDatatable(result)

            'If dt.Rows.Count > My.Settings.setMaxBoxPerPallet Then
            '    RadMessageBox.Show("CSV file contains records that is more than the maximum boxes per pallet threshold which is " & My.Settings.setMaxBoxPerPallet & " ", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            '    Return False
            '    Exit Function
            'End If

            gvData.DataSource = result

        Catch ex As Exception

            RadMessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK, RadMessageIcon.Error)

            Return False
            Exit Function
        End Try

        Return True
    End Function

    Private Sub chkEnablePalletNo_Click(sender As Object, e As EventArgs) Handles chkEnablePalletNo.Click

        If chkEnablePalletNo.Checked Then

            mcbPalletNo.Enabled = False
            ddBoxType.Enabled = False
            ddPalletType.Enabled = False

        Else

            mcbPalletNo.Enabled = True
            ddBoxType.Enabled = True
            ddPalletType.Enabled = True

        End If

    End Sub

End Class
