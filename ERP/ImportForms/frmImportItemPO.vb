Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased
Public Class frmImportItemPO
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

        Dim fldItemNo As New GridViewDecimalColumn("Item No.")
        fldItemNo.FieldName = "fldItemNo"
        fldItemNo.Width = 100
        gvData.Columns.Add(fldItemNo)

        Dim fldCustomerPartNo As New GridViewTextBoxColumn("Customer Part No.")
        fldCustomerPartNo.FieldName = "fldCustomerPartNo"
        fldCustomerPartNo.Width = 170
        gvData.Columns.Add(fldCustomerPartNo)

        Dim fldUnitPrice1 As New GridViewDecimalColumn("Unit Price (User to FAS)")
        fldUnitPrice1.FieldName = "fldUnitPrice1"
        fldUnitPrice1.Width = 200
        gvData.Columns.Add(fldUnitPrice1)

        Dim fldUnitPrice2 As New GridViewDecimalColumn("Unit Price (FAS to FEAP)")
        fldUnitPrice2.FieldName = "fldUnitPrice2"
        fldUnitPrice2.Width = 200
        gvData.Columns.Add(fldUnitPrice2)

        Dim fldStdLot As New GridViewDecimalColumn("Std Lot")
        fldStdLot.FieldName = "fldStdLot"
        fldStdLot.Width = 110
        gvData.Columns.Add(fldStdLot)

        Dim fldQty As New GridViewDecimalColumn("Quantity")
        fldQty.FieldName = "fldQty"
        fldQty.Width = 100
        gvData.Columns.Add(fldQty)

        Dim fldRemarks As New GridViewDecimalColumn("Remarks")
        fldRemarks.FieldName = "fldRemarks"
        fldRemarks.Width = 200
        gvData.Columns.Add(fldRemarks)

        Dim fldWarningColumn As New GridViewTextBoxColumn("Warning")
        fldWarningColumn.FieldName = "fldWarning"
        fldWarningColumn.Width = 300
        fldWarningColumn.ReadOnly = True
        gvData.Columns.Add(fldWarningColumn)

        gvData.ReadOnly = True
        gvData.EnableSorting = False
        gvData.AllowColumnReorder = False
        gvData.AllowRowReorder = False
        gvData.AllowAddNewRow = False
        gvData.ShowFilteringRow = False
        gvData.EnableFiltering = False
        gvData.EnableGrouping = False
        gvData.ShowGroupPanel = False
        gvData.AllowColumnReorder = False
        gvData.AllowRowReorder = False
        gvData.ShowRowHeaderColumn = False
        gvData.AllowAutoSizeColumns = True
        gvData.MultiSelect = True
        gvData.AllowDeleteRow = True

        gvData.TableElement.RowHeight = 25

    End Sub

    Private Sub cbbPaste_Click(sender As Object, e As EventArgs) Handles cbbPaste.Click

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

    End Sub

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

        Dim itemCode As String
        Dim cav As Decimal
        Dim partWeight As Decimal
        Dim runnerWeight As Decimal
        Dim loss As Decimal
        Dim collection As Decimal
        Dim cycleTime As Decimal
        Dim effectivityDate As Date

        For counter As Integer = 0 To gvData.Rows.Count

            errorMessage = Nothing

            If Convert.ToString(gvData.Rows(counter).Cells("STATUS").Value) <> "NG" Then

                itemCode = Convert.ToString(gvData.Rows(counter).Cells("fldItemCode").Value)
                cav = Convert.ToDecimal(gvData.Rows(counter).Cells("fldCav").Value)
                partWeight = Convert.ToDecimal(gvData.Rows(counter).Cells("fldPartWeight").Value)
                runnerWeight = Convert.ToDecimal(gvData.Rows(counter).Cells("fldRunnerWeight").Value)
                loss = Convert.ToDecimal(gvData.Rows(counter).Cells("fldLoss").Value)
                collection = Convert.ToDecimal(gvData.Rows(counter).Cells("fldCollection").Value)
                cycleTime = Convert.ToDecimal(gvData.Rows(counter).Cells("fldCycleTime").Value)
                effectivityDate = Convert.ToDateTime(gvData.Rows(counter).Cells("fldEffectivityDate").Value)

                Slipknot.addParameter("parItemCode", itemCode)
                Slipknot.addParameter("parCav", cav)
                Slipknot.addParameter("parPartWeight", partWeight)
                Slipknot.addParameter("parRunnerWeight", runnerWeight)
                Slipknot.addParameter("parLoss", loss)
                Slipknot.addParameter("parCollection", collection)
                Slipknot.addParameter("parCycleTime", cycleTime)
                Slipknot.addParameter("parEffectivityDate", effectivityDate)
                Slipknot.addParameter("parAddedBy", currentUser.Item("fldUsername"))

                If Slipknot.dbAED("SP_InsertItemSpecs") Then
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

        row = Slipknot.rowSelectManual("SELECT fldId FROM tblItemMasterPerCustomer WHERE fldCustomerPartNo = '" & customerPartNo & "' AND fldCustomerCode = '" & txtCustomer.Text & "' ")

        If row Is Nothing Then

            validateItemOnPaste = "Customer Part No. not found in Masterlist"

            Return validateItemOnPaste
            Exit Function

        End If

        Return validateItemOnPaste
    End Function
End Class
