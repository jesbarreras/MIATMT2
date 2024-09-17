Imports Org.BouncyCastle.Asn1.Cmp
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Calculator
Imports Telerik.WinControls.UI.Export

Public Class frmFGKanbanCreator
    Private chkPOBase As New RadCheckBox
    Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        cbhPOBase.HostedItem = chkPOBase.ButtonElement
        AddHandler chkPOBase.ToggleStateChanged, AddressOf checkPOBase

        readyGridMaster()
        readyGrid()
    End Sub

    Private Sub readyGridMaster()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvMasterlist.Columns.Add(fldId)

        Dim fldCustomerPartNo As New GridViewTextBoxColumn("Customer Part No.")
        fldCustomerPartNo.FieldName = "fldCustomerPartNo"
        fldCustomerPartNo.Width = 150
        gvMasterlist.Columns.Add(fldCustomerPartNo)

        Dim fldPartNo As New GridViewTextBoxColumn("FEAP Part No.")
        fldPartNo.FieldName = "fldPartNo"
        fldPartNo.Width = 100
        gvMasterlist.Columns.Add(fldPartNo)

        Dim partName As New GridViewTextBoxColumn("Part Name")
        partName.FieldName = "partName"
        partName.Width = 100
        gvMasterlist.Columns.Add(partName)

        Dim fldStdQty As New GridViewTextBoxColumn("Box Qty")
        fldStdQty.FieldName = "fldStdQty"
        fldStdQty.Width = 70
        gvMasterlist.Columns.Add(fldStdQty)

        Dim codeID As New GridViewTextBoxColumn("Customer Code")
        codeID.FieldName = "codeID"
        codeID.IsVisible = False
        codeID.Width = 60
        gvMasterlist.Columns.Add(codeID)

        Dim fldCustomer As New GridViewTextBoxColumn("FSIB Customer Code")
        fldCustomer.FieldName = "fldCustomer"
        fldCustomer.Width = 130
        fldCustomer.IsVisible = False
        fldCustomer.ReadOnly = True
        gvMasterlist.Columns.Add(fldCustomer)

        Dim customerName As New GridViewTextBoxColumn("Customer")
        customerName.FieldName = "customerName"
        customerName.Width = 80
        gvMasterlist.Columns.Add(customerName)

        Dim fldLocation As New GridViewTextBoxColumn("Location")
        fldLocation.FieldName = "fldLocation"
        fldLocation.Width = 100
        gvMasterlist.Columns.Add(fldLocation)

        Dim fldSRCLine As New GridViewTextBoxColumn("SRC / FFC Line")
        fldSRCLine.FieldName = "fldSRCLine"
        fldSRCLine.Width = 120
        gvMasterlist.Columns.Add(fldSRCLine)

        Dim fldPartition As New GridViewTextBoxColumn("Partition / Machine No.")
        fldPartition.FieldName = "fldPartition"
        fldPartition.Width = 150
        gvMasterlist.Columns.Add(fldPartition)

        Dim fldPurpose As New GridViewTextBoxColumn("Purpose")
        fldPurpose.FieldName = "fldPurpose"
        fldPurpose.Width = 120
        gvMasterlist.Columns.Add(fldPurpose)

        Dim fldPONo As New GridViewTextBoxColumn("PO No.")
        fldPONo.FieldName = "fldPONo"
        fldPONo.Width = 80
        gvMasterlist.Columns.Add(fldPONo)

        Dim fldRemarks As New GridViewTextBoxColumn("Remarks")
        fldRemarks.FieldName = "fldRemarks"
        fldRemarks.Width = 120
        gvMasterlist.Columns.Add(fldRemarks)

        Dim fldDateAddedColumn As New GridViewDateTimeColumn("Date Added")
        fldDateAddedColumn.FieldName = "fldDateAdded"
        fldDateAddedColumn.Width = 130
        fldDateAddedColumn.Format = DateTimePickerFormat.Custom
        fldDateAddedColumn.CustomFormat = "MMM dd, yyyy hh:mm tt"
        gvMasterlist.Columns.Add(fldDateAddedColumn)
        gvMasterlist.Columns("fldDateAdded").FormatString = "{0:MMM dd, yyyy hh:mm tt}"
        gvMasterlist.Columns("fldDateAdded").ExcelExportType = DisplayFormatType.Custom
        gvMasterlist.Columns("fldDateAdded").ExcelExportFormatString = "MMM dd, yyyy hh:mm tt"

        Dim fldAddedByColumn As New GridViewTextBoxColumn("Added By")
        fldAddedByColumn.FieldName = "fldAddedBy"
        fldAddedByColumn.Width = 80
        gvMasterlist.Columns.Add(fldAddedByColumn)

        Dim fldDelete As New GridViewCommandColumn("Delete")
        fldDelete.FieldName = "fldDelete"
        fldDelete.Width = 100
        fldDelete.UseDefaultText = True
        fldDelete.DefaultText = "DELETE"
        fldDelete.TextAlignment = ContentAlignment.MiddleCenter
        fldDelete.IsPinned = True
        fldDelete.PinPosition = PinnedColumnPosition.Right
        gvMasterlist.Columns.Add(fldDelete)
        AddHandler gvMasterlist.CommandCellClick, AddressOf deleteItem

        gvMasterlist.ReadOnly = True
        gvMasterlist.EnableFiltering = True
        gvMasterlist.ShowFilteringRow = True
        gvMasterlist.EnableGrouping = False
        gvMasterlist.EnableSorting = True
        gvMasterlist.AllowAddNewRow = False
        gvMasterlist.AllowColumnReorder = False
        gvMasterlist.AllowRowReorder = False

    End Sub

    Private Sub deleteItem(ByVal sender As Object, ByVal e As EventArgs)

        If BulletForMyValentine.isRW("fldModKanbanCreator") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If RadMessageBox.Show("Are you sure you want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = Windows.Forms.DialogResult.Yes Then

            Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvMasterlist.SelectedRows.Count - 1) {}

            gvMasterlist.SelectedRows.CopyTo(rows, 0)

            Dim id As String = Nothing

            For i As Integer = 0 To rows.Length - 1

                id = id & "," & Convert.ToString(rows(i).Cells("fldId").Value)

            Next

            Slipknot.addParameter("parIdArray", id)
            Slipknot.dbAED("SP_DeleteLabels")

            If bwLoadData.IsBusy = False Then
                bwLoadData.RunWorkerAsync()
            End If
        End If

    End Sub

    Private Sub readyGrid()

        Dim fldCustomerPartNo As New GridViewTextBoxColumn("Customer Part No.")
        fldCustomerPartNo.FieldName = "fldPartNo"
        fldCustomerPartNo.Width = 100
        gvData.Columns.Add(fldCustomerPartNo)

        Dim fldFeapPartNo As New GridViewTextBoxColumn("FEAP Part No.")
        fldFeapPartNo.FieldName = "fldFeapPartNo"
        fldFeapPartNo.Width = 100
        gvData.Columns.Add(fldFeapPartNo)

        Dim fldPartname As New GridViewTextBoxColumn("Part Name")
        fldPartname.FieldName = "fldPartName"
        fldPartname.Width = 100
        gvData.Columns.Add(fldPartname)

        Dim fldStdQty As New GridViewTextBoxColumn("Box Qty")
        fldStdQty.FieldName = "fldStdQty"
        fldStdQty.Width = 70
        gvData.Columns.Add(fldStdQty)

        Dim fldCustomerCode As New GridViewTextBoxColumn("Custome Code")
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.IsVisible = False
        fldCustomerCode.Width = 60
        gvData.Columns.Add(fldCustomerCode)

        Dim FSIBCustomerCode As New GridViewTextBoxColumn("FSIB Customer Code")
        FSIBCustomerCode.FieldName = "FSIBCustomerCode"
        FSIBCustomerCode.Width = 130
        FSIBCustomerCode.IsVisible = False
        FSIBCustomerCode.ReadOnly = True
        gvData.Columns.Add(FSIBCustomerCode)

        Dim fldCustomer As New GridViewTextBoxColumn("Customer")
        fldCustomer.FieldName = "fldCustomerName"
        fldCustomer.Width = 80
        gvData.Columns.Add(fldCustomer)

        Dim fldLocation As New GridViewTextBoxColumn("Location")
        fldLocation.FieldName = "fldLocation"
        fldLocation.Width = 100
        gvData.Columns.Add(fldLocation)

        Dim fldSRCLine As New GridViewTextBoxColumn("SRC Line")
        fldSRCLine.FieldName = "fldSRCLine"
        fldSRCLine.Width = 100
        gvData.Columns.Add(fldSRCLine)

        Dim fldPartition As New GridViewTextBoxColumn("Partition")
        fldPartition.FieldName = "fldPartition"
        fldPartition.Width = 80
        gvData.Columns.Add(fldPartition)

        Dim fldPurpose As New GridViewTextBoxColumn("Purpose")
        fldPurpose.FieldName = "fldPurpose"
        fldPurpose.Width = 120
        gvData.Columns.Add(fldPurpose)

        Dim fldPONo As New GridViewTextBoxColumn("PO No.")
        fldPONo.FieldName = "fldPONo"
        fldPONo.Width = 80
        gvData.Columns.Add(fldPONo)

        Dim fldRemarks As New GridViewTextBoxColumn("Remarks")
        fldRemarks.FieldName = "fldRemarks"
        fldRemarks.Width = 120
        gvData.Columns.Add(fldRemarks)

        gvData.ReadOnly = True
        gvData.AutoSizeColumnsMode = GridViewAutoSizeColumnsMode.Fill
        gvData.EnableFiltering = False
        gvData.ShowFilteringRow = False
        gvData.EnableGrouping = False
        gvData.EnableSorting = False
        gvData.AllowAddNewRow = False
        gvData.AllowColumnReorder = False
        gvData.AllowRowReorder = False
        gvData.AllowDeleteRow = True
        gvData.MultiSelect = True

    End Sub

    Private Sub checkPOBase(ByVal sender As Object, ByVal e As EventArgs)

        If chkPOBase.Checked Then
            poBase = True
        Else
            poBase = False
        End If

    End Sub

    Private myData As DataTable
    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT 
                                          T0.fldId,
                                          T0.fldCustomerPartNo,
                                          T0.fldPartNo,
                                          T0.fldCustomQty AS fldStdQty,
                                          T0.fldCustomer,
                                          T0.fldLocation,
                                          T0.fldSRCLine,
                                          T0.fldPartition,
                                          T0.fldPurpose,
                                          T0.fldPONo,
                                          T0.fldRemarks,
                                          T0.fldDateAdded,
                                          T0.fldAddedBy,
                                          (SELECT fldPartName FROM tblItemMasterData WHERE fldItemCode = T0.fldPartNo LIMIT 1) AS partName,
                                          (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = T0.fldCustomer LIMIT 1) AS customerName,
                                          (SELECT fldCodeID FROM tblCustomer WHERE fldCustomerCode = T0.fldCustomer LIMIT 1) AS codeID
                                          FROM 
                                          tblLabels T0 
                                          WHERE 
                                          T0.fldType = 'FG Kanban'
                                          ")
    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvMasterlist.DataSource = myData
    End Sub

    Private Sub FrmMain_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub gvMasterlist_SelectionChanged(sender As Object, e As EventArgs) Handles gvMasterlist.SelectionChanged
        Try

            txtPartNo.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("fldCustomerPartNo").Value)
            txtFeapPartNo.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("fldPartNo").Value)
            txtPartName.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("partName").Value)
            txtCustomer.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("customerName").Value)
            txtQuantity.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("fldStdQty").Value)
            txtCustomerCode.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("codeID").Value)
            txtFSIBCustomerCode.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("fldCustomer").Value)
            txtLocation.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("fldLocation").Value)
            txtSRCLine.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("fldSRCLine").Value)
            txtPartition.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("fldPartition").Value)
            txtPurpose.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("fldPurpose").Value)
            txtPONumber.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("fldPONo").Value)
            txtRemarks.Text = Convert.ToString(gvMasterlist.CurrentRow.Cells("fldRemarks").Value)

        Catch ex As Exception
            txtPartNo.Clear()
            txtFeapPartNo.Clear()
            txtPartName.Clear()
            txtCustomer.Clear()
            txtQuantity.Clear()
            txtCustomerCode.Clear()
            txtFSIBCustomerCode.Clear()
            txtLocation.Clear()
            txtSRCLine.Clear()
            txtPartition.Clear()
            txtPurpose.Clear()
            txtPONumber.Clear()
            txtRemarks.Clear()
        End Try
    End Sub

    Private Sub addToList()

        gvData.Rows.Add(txtPartNo.Text, txtFeapPartNo.Text, txtPartName.Text, txtQuantity.Text, txtCustomerCode.Text, txtFSIBCustomerCode.Text, txtCustomer.Text, txtLocation.Text, txtSRCLine.Text, txtPartition.Text, txtPurpose.Text, txtPONumber.Text, txtRemarks.Text)

    End Sub

    Private Sub btnAddToList_Click(sender As Object, e As EventArgs) Handles btnAddToList.Click
        addToList()
    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.Rows.Count.ToString
    End Sub

    Private Sub cbbCreateQr_Click(sender As Object, e As EventArgs) Handles cbbCreateQr.Click

        kanbanType = cbddKanbanType.Text

        Dim tempTable As New DataTable

        tempTable.Columns.Add("partNo", GetType(String))
        tempTable.Columns.Add("partName", GetType(String))
        tempTable.Columns.Add("qty", GetType(String))
        tempTable.Columns.Add("customerCode", GetType(String))
        tempTable.Columns.Add("FSIBCustomerCode", GetType(String))
        tempTable.Columns.Add("customerName", GetType(String))
        tempTable.Columns.Add("location", GetType(String))
        tempTable.Columns.Add("srcLine", GetType(String))
        tempTable.Columns.Add("partition", GetType(String))
        tempTable.Columns.Add("purpose", GetType(String))
        tempTable.Columns.Add("PONo", GetType(String))
        tempTable.Columns.Add("remarks", GetType(String))
        tempTable.Columns.Add("kanbanId", GetType(String))
        tempTable.Columns.Add("qrCode", GetType(Object))

        For x As Integer = 0 To gvData.Rows.Count - 1

            Dim partNo As String = Convert.ToString(gvData.Rows(x).Cells("fldPartNo").Value)

            If cbddKanbanType.Text = "FFC" Or cbddKanbanType.Text = "EXPORT" Or partNo = String.Empty Then
                partNo = Convert.ToString(gvData.Rows(x).Cells("fldFeapPartNo").Value)
            End If

            Dim partName As String = Convert.ToString(gvData.Rows(x).Cells("fldPartName").Value)
            Dim qty As String = Convert.ToString(gvData.Rows(x).Cells("fldStdQty").Value)
            Dim customerCode As String = Convert.ToString(gvData.Rows(x).Cells("fldCustomerCode").Value)
            Dim FSIBCustomerCode As String = Convert.ToString(gvData.Rows(x).Cells("FSIBCustomerCode").Value)
            Dim customerName As String = Convert.ToString(gvData.Rows(x).Cells("fldCustomerName").Value)
            Dim location As String = Convert.ToString(gvData.Rows(x).Cells("fldLocation").Value)
            Dim srcLine As String = Convert.ToString(gvData.Rows(x).Cells("fldSRCLine").Value)
            Dim partition As String = Convert.ToString(gvData.Rows(x).Cells("fldPartition").Value)
            Dim purpose As String = Convert.ToString(gvData.Rows(x).Cells("fldPurpose").Value)
            Dim PONumber As String = Convert.ToString(gvData.Rows(x).Cells("fldPONo").Value)
            Dim remarks As String = Convert.ToString(gvData.Rows(x).Cells("fldRemarks").Value)

            partNo = partNo.TrimStart.TrimEnd
            partName = partName.TrimStart.TrimEnd
            qty = qty.TrimStart.TrimEnd
            customerCode = customerCode.TrimStart.TrimEnd
            FSIBCustomerCode = FSIBCustomerCode.TrimStart.TrimEnd
            customerName = customerName.TrimStart.TrimEnd
            location = location.TrimStart.TrimEnd
            srcLine = srcLine.TrimStart.TrimEnd
            partition = partition.TrimStart.TrimEnd

            Dim id As String = Nothing

            Dim partNoQrCode As String
            Dim customerQrCode As String
            Dim FSIBCustomerQrCode As String
            Dim qtyQrCode As String
            Dim idQrCode As String

            If partNo.Length >= 20 Then
                partNoQrCode = partNo.Substring(0, 20)
            Else
                partNoQrCode = partNo & Space(20 - partNo.Length)
            End If

            If customerCode.Length >= 2 Then
                customerQrCode = customerCode.Substring(2 - customerCode.Length)
            Else
                customerQrCode = customerCode & Space(2 - customerCode.Length)
            End If

            If FSIBCustomerCode.Length >= 4 Then
                FSIBCustomerQrCode = FSIBCustomerCode.Substring(4 - FSIBCustomerCode.Length)
            Else
                FSIBCustomerQrCode = FSIBCustomerCode & Space(4 - FSIBCustomerCode.Length)
            End If

            If qty.Length >= 10 Then
                qtyQrCode = qty.Substring(0, 10)
            Else
                qtyQrCode = Space(10 - qty.Length) & qty
            End If

            id = Now.ToString("MMddyyyyHHmmss").TrimStart.TrimEnd & x

            If id.Length >= 20 Then
                idQrCode = id.Substring(0, 20)
            Else
                idQrCode = id & Space(20 - id.Length)
            End If

            'qrCode.Text = partNoQrCode & customerQrCode & FSIBCustomerCode & qtyQrCode & idQrCode

            qrCode.Text = partNoQrCode & customerQrCode & qtyQrCode & idQrCode

            Dim finalQrCodeValue = qrCode.Image

            tempTable.Rows.Add(partNo, partName, qty, customerCode, FSIBCustomerCode, customerName, location, srcLine, partition, purpose, PONumber, remarks, id, finalQrCodeValue)

        Next

        dtReportData = Slipknot.CopyDataTable(tempTable)

        If cbddKanbanType.Text <> "FFC" Then
            reportType = 0
        Else
            reportType = 1
        End If

        If cbddKanbanType.Text = "TPO" Then
            reportType = 2
        End If

        If cbddKanbanType.Text = "BSS" Then
            reportType = 3
        End If

        Dim frm As New frmFGKanbanReportViewer
        frm.Show()
    End Sub

    Private Sub cbbDeleteRow_Click(sender As Object, e As EventArgs) Handles cbbDeleteRow.Click
        gvData.CurrentRow.Delete()
    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click

        If BulletForMyValentine.isRW("fldLabelFGKanbanCreator") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(frmAddFGKanbanRecord) Then
            frmAddFGKanbanRecord.Focus()
        Else
            frmAddFGKanbanRecord.Show(Me)
        End If
    End Sub
End Class
