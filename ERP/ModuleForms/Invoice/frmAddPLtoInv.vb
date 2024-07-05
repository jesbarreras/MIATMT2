Imports System.ComponentModel
Imports System.Diagnostics.PerformanceData
Imports System.Net.Configuration
Imports System.Net.Mime.MediaTypeNames
Imports System.Text.RegularExpressions
Imports System.Xml.Xsl
Imports MySql.Data.MySqlClient
Imports Telerik.Pdf
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.SyntaxEditor.UI
Imports Telerik.WinControls.UI
Public Class frmAddPLtoInv

    Private tempTable As New DataTable
    Private idForDelete As Integer
    Private Sub FrmAddPL_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        tempTable.Columns.Add("fldStatus", GetType(String))
        tempTable.Columns.Add("fldPONumber", GetType(String))
        tempTable.Columns.Add("fldModelName", GetType(String))
        tempTable.Columns.Add("fldCustomerPartNumber", GetType(String))
        tempTable.Columns.Add("fldPartNo", GetType(String))
        tempTable.Columns.Add("fldPartName", GetType(String))
        tempTable.Columns.Add("fldUnitPrice", GetType(Decimal))
        tempTable.Columns.Add("fldQty", GetType(Decimal))
        tempTable.Columns.Add("fldUOM", GetType(String))
        tempTable.Columns.Add("fldErrorMessage", GetType(String))
        tempTable.Columns.Add("rowIndex", GetType(Integer))
        tempTable.Columns.Add("counter", GetType(Integer))

        loadHeaderPLMaster()
        readyGrid()
    End Sub

    Public Sub loadHeaderPLMaster()

        Dim myDataTable As DataTable = Slipknot.dbSelectLCS_SP("SP_SelectHeaderPLMaster")

        'Dim myDataTable As DataTable = Slipknot.dbSelectLCS_Sql("SELECT headerPL.fldID,
        '                                                      headerPL.fldStatus,
        '                                                      headerPL.fldPLID,
        '                                                            headerPL.fldCustomerID,
        '                                                      customer.fldCode,
        '                                                            headerPL.fldDestination,
        '                                                            headerPL.fldContainerNumber,
        '                                                            headerPL.fldDate,
        '                                                            headerPL.fldInvoiceNumber,
        '                                                            headerPL.fldETD,
        '                                                            headerPL.fldETADestination,
        '                                                            headerPL.fldShippedVia,
        '                                                            headerPL.fldQCInspector,
        '                                                            headerPL.fldEmpAdded,
        '                                                            headerPL.fldDateAdded
        '                                                        FROM dbLotProducer.tblHeaderPL headerPL
        '                                                        LEFT JOIN dbLotProducer.tblCustomer customer
        '                                                      ON headerPL.fldCustomerID = customer.fldID
        '                                                        ORDER BY headerPL.fldID DESC
        '                                                        LIMIT 500")

        Dim dtLinq = (From T0 In myDataTable.AsEnumerable()
                      Where T0.Field(Of String)("fldCode") = txtCustomer.Text
                      Select New With
                              {
                                  .fldID = T0("fldID"),
                                  .fldPLID = T0("fldPLID"),
                                  .fldCode = T0("fldCode"),
                                  .fldDestination = T0("fldDestination"),
                                  .fldContainerNumber = T0("fldContainerNumber"),
                                  .fldDate = T0("fldDate"),
                                  .fldInvoiceNumber = T0("fldInvoiceNumber"),
                                  .fldETD = T0("fldETD"),
                                  .fldETADestination = T0("fldETADestination"),
                                  .fldShippedVia = T0("fldShippedVia"),
                                  .fldEmpAdded = T0("fldEmpAdded"),
                                  .fldDateAdded = T0("fldDateAdded")
                              }).ToList

        mcbPL.DataSource = Slipknot.convertToDatatable(dtLinq)
        mcbPL.ValueMember = "fldID"
        mcbPL.DisplayMember = "fldPLID"

        mcbPL.EditorControl.Columns("fldID").HeaderText = "ID"
        mcbPL.EditorControl.Columns("fldPLID").HeaderText = "PL ID"
        mcbPL.EditorControl.Columns("fldCode").HeaderText = "Customer"
        mcbPL.EditorControl.Columns("fldDestination").HeaderText = "Destination"
        mcbPL.EditorControl.Columns("fldContainerNumber").HeaderText = "Container Number"
        mcbPL.EditorControl.Columns("fldDate").HeaderText = "Date"
        mcbPL.EditorControl.Columns("fldDate").FormatString = "{0:MM/dd/yy}"
        mcbPL.EditorControl.Columns("fldInvoiceNumber").HeaderText = "Invoice Number"
        mcbPL.EditorControl.Columns("fldETD").HeaderText = "ETD"
        mcbPL.EditorControl.Columns("fldETD").FormatString = "{0:MM/dd/yy}"
        mcbPL.EditorControl.Columns("fldETADestination").HeaderText = "ETA Destination"
        mcbPL.EditorControl.Columns("fldShippedVia").HeaderText = "Shipped Via"
        mcbPL.EditorControl.Columns("fldEmpAdded").HeaderText = "Emp Added"
        mcbPL.EditorControl.Columns("fldDateAdded").HeaderText = "Date Added"

        mcbPL.EditorControl.Columns("fldEmpAdded").IsVisible = False
        mcbPL.EditorControl.Columns("fldDateAdded").IsVisible = False

        mcbPL.EditorControl.BestFitColumns()
        mcbPL.AutoSizeDropDownToBestFit = True
        mcbPL.EditorControl.AllowSearchRow = True

        Me.mcbPL.AutoFilter = True
        Dim compositeFilter As New CompositeFilterDescriptor()
        Dim name1 As New FilterDescriptor("fldPLID", FilterOperator.Contains, "")
        Dim customer As New FilterDescriptor("fldCode", FilterOperator.Contains, "")
        compositeFilter.FilterDescriptors.Add(name1)
        compositeFilter.FilterDescriptors.Add(customer)
        compositeFilter.LogicalOperator = FilterLogicalOperator.[Or]
        Me.mcbPL.EditorControl.FilterDescriptors.Add(compositeFilter)

    End Sub

    Private Sub readyGrid()

        Dim fldStatColumn As New GridViewTextBoxColumn("Status")
        fldStatColumn.FieldName = "fldStatus"
        fldStatColumn.MinWidth = 60
        fldStatColumn.TextAlignment = ContentAlignment.MiddleCenter
        fldStatColumn.IsPinned = True
        fldStatColumn.PinPosition = PinnedColumnPosition.Left
        fldStatColumn.ReadOnly = True
        gvData.Columns.Add(fldStatColumn)

        Dim fldReferenceNo As New GridViewTextBoxColumn("Reference No.")
        fldReferenceNo.FieldName = "fldPONumber"
        fldReferenceNo.MinWidth = 150
        fldReferenceNo.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldReferenceNo)

        Dim fldModelName As New GridViewTextBoxColumn("Model")
        fldModelName.FieldName = "fldModelName"
        fldModelName.MinWidth = 120
        fldModelName.IsVisible = False
        fldModelName.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldModelName)

        Dim fldCustomerPartNo As New GridViewTextBoxColumn("Customer Part No.")
        fldCustomerPartNo.FieldName = "fldCustomerPartNumber"
        fldCustomerPartNo.MinWidth = 130
        fldCustomerPartNo.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldCustomerPartNo)

        Dim fldPartNo As New GridViewTextBoxColumn("Part No.")
        fldPartNo.FieldName = "fldPartNo"
        fldPartNo.MinWidth = 120
        fldPartNo.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldPartNo)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartname"
        fldPartName.MinWidth = 200
        gvData.Columns.Add(fldPartName)

        Dim fldUnitPrice As New GridViewDecimalColumn("Unit Price")
        fldUnitPrice.FieldName = "fldUnitPriceNew"
        fldUnitPrice.MinWidth = 100
        fldUnitPrice.TextAlignment = ContentAlignment.MiddleRight
        gvData.Columns.Add(fldUnitPrice)

        Dim fldQuantity As New GridViewDecimalColumn("Quantity")
        fldQuantity.FieldName = "fldQty"
        fldQuantity.MinWidth = 100
        fldQuantity.TextAlignment = ContentAlignment.MiddleRight
        gvData.Columns.Add(fldQuantity)

        Dim fldUnit As New GridViewTextBoxColumn("Unit")
        fldUnit.FieldName = "fldUOM"
        fldUnit.MinWidth = 100
        fldUnit.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldUnit)

        Dim fldCurrency As New GridViewTextBoxColumn("Currency")
        fldCurrency.FieldName = "fldCurrencyUnit"
        fldCurrency.Width = 80
        fldCurrency.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldCurrency)

        Dim fldErrorColumn As New GridViewTextBoxColumn("Error Message")
        fldErrorColumn.FieldName = "fldErrorMessage"
        fldErrorColumn.MinWidth = 200
        fldErrorColumn.ReadOnly = True
        gvData.Columns.Add(fldErrorColumn)

        Dim fldIndex As New GridViewDecimalColumn("Index")
        fldIndex.FieldName = "rowIndex"
        fldIndex.MinWidth = 200
        fldIndex.ReadOnly = True
        gvData.Columns.Add(fldIndex)

        gvData.ReadOnly = True
        gvData.ShowFilteringRow = False
        gvData.EnableFiltering = True
        gvData.MultiSelect = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.ShowGroupPanel = False

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click

        If mcbPL.SelectedIndex <> -1 Then

            Dim headerID As Integer = Convert.ToInt32(mcbPL.SelectedValue)

            Dim dt As DataTable = Slapshock.SelectItemPLByHeader(headerID, txtCustomer.Text, chkFilterCurrency.Checked, ddCurrency.Text, ddFilterActivity.Text)

            gvData.DataSource = dt

        End If

        'If mcbPL.SelectedIndex <> -1 Then

        '    Dim headerID As String = Convert.ToString(mcbPL.SelectedValue)

        '    Dim dt As DataTable = Slipknot.dbSelectLCS_Sql("(SELECT 
        '                                                   fldPONumber, 
        '                                                   fldCustomerPartNumber,                                                            
        '                                                   fldQty, 
        '                                                   fldUOM 
        '                                                   FROM 
        '                                                   tblItemPL 
        '                                                   WHERE 
        '                                                   fldHeaderID = '" & headerID & "')

        '                                                   UNION ALL

        '                                                   (SELECT 
        '                                                   fldReference AS fldPONumber, 
        '                                                   fldCustomerPartNumber,                                                            
        '                                                   fldQtyPerBox AS fldQty, 
        '                                                   fldUOM 
        '                                                   FROM 
        '                                                   tblNCV 
        '                                                   WHERE 
        '                                                   fldHeaderID = '" & headerID & "')

        '                                                   UNION ALL

        '                                                   (SELECT 
        '                                                   '' AS fldPONumber,
        '                                                   fldCustomerPartNumber,                                                            
        '                                                   fldQtyPerBox AS fldQty, 
        '                                                   fldUOM 
        '                                                   FROM 
        '                                                   tblOthersPL 
        '                                                   WHERE 
        '                                                   fldHeaderID = '" & headerID & "')

        '                                                   UNION ALL

        '                                                   (SELECT 
        '                                                   fldPONumber, 
        '                                                   fldCustomerPartNumber,                                                            
        '                                                   fldQtyPerBox AS fldQty, 
        '                                                   fldUOM 
        '                                                   FROM 
        '                                                   tblTPOPL 
        '                                                   WHERE 
        '                                                   fldHeaderID = '" & headerID & "') ")

        '    Dim dtLinq = (From T0 In dt.AsEnumerable()
        '                  Select New With
        '                      {
        '                          .fldPONumber = T0("fldPONumber"),
        '                          .fldCustomerPartNumber = T0("fldCustomerPartNumber"),
        '                          .fldQty = T0("fldQty"),
        '                          .fldUOM = T0("fldUOM"),
        '                          .fldModelName = getModel(Convert.ToString(.fldCustomerPartNumber)),
        '                          .fldPartNo = getItemCode(Convert.ToString(.fldCustomerPartNumber)),
        '                          .fldPartName = getPartname(Convert.ToString(.fldCustomerPartNumber)),
        '                          .fldUnitPrice = getUnitPrice(Convert.ToString(.fldCustomerPartNumber))
        '                      }).ToList

        '    For Each row As DataRow In Slipknot.convertToDatatable(dtLinq).Rows

        '        gvData.Rows.Add(
        '             "",
        '             Convert.ToString(row.Item("fldPONumber")),
        '             Convert.ToString(row.Item("fldModelName")),
        '             Convert.ToString(row.Item("fldCustomerPartNumber")),
        '             Convert.ToString(row.Item("fldPartNo")),
        '             Convert.ToString(row.Item("fldPartName")),
        '             Convert.ToDecimal(row.Item("fldUnitPrice")),
        '             Convert.ToDecimal(row.Item("fldQty")),
        '             Convert.ToString(row.Item("fldUOM"))
        '        )

        '    Next


        '    For i As Integer = 0 To gvData.Rows.Count - 1

        '        gvData.Rows(i).Cells("rowIndex").Value = i

        '    Next

        'End If

    End Sub

    Private Function getModel(ByVal customerPartNo As String) As String

        getModel = String.Empty

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldModel FROM tblItemPerModel WHERE fldItemCode = (SELECT fldItemCode FROM tblItemMasterPerCustomer WHERE fldCustomerPartNo = '" & customerPartNo & "' OR fldPartLevel = '" & customerPartNo & "' LIMIT 1)  LIMIT 1")

        If row IsNot Nothing Then
            getModel = Convert.ToString(row.Item("fldModel"))
        End If

        Return getModel
    End Function

    Private Function getItemCode(ByVal customerPartNo As String) As String

        getItemCode = String.Empty

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldItemCode FROM tblItemMasterPerCustomer WHERE fldCustomerPartNo = '" & customerPartNo & "' OR fldPartLevel = '" & customerPartNo & "' LIMIT 1 ")

        If row IsNot Nothing Then

            getItemCode = Convert.ToString(row.Item("fldItemCode")) & "-" & txtCustomer.Text

        End If

        Return getItemCode
    End Function

    Private Function getPartname(ByVal customerPartNo As String) As String

        getPartname = String.Empty

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT 
                                                       T0.fldItemCode 
                                                       FROM 
                                                       tblItemMasterPerCustomer T0
                                                       LEFT JOIN tblCustomer T1 ON T0.fldCustomerCode = T1.fldCustomerCode
                                                       WHERE 
                                                       (T0.fldCustomerPartNo = '" & customerPartNo & "' 
                                                       OR 
                                                       T0.fldPartLevel = '" & customerPartNo & "')
                                                       AND
                                                       T1.fldCustomerName = '" & txtCustomer.Text & "'
                                                       LIMIT 1")

        If row IsNot Nothing Then

            Dim itemCode As String = Convert.ToString(row.Item("fldItemCode"))

            Dim row2 As DataRow = Slipknot.rowSelectManual("SELECT fldPartName FROM tblItemMasterData WHERE fldItemCode = '" & itemCode & "'")

            If row2 IsNot Nothing Then
                getPartname = Convert.ToString(row2.Item("fldPartName"))
            End If

        End If

        Return getPartname
    End Function

    Private Function getUnitPrice(ByVal customerPartNo As String) As Decimal

        getUnitPrice = 0

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT 
                                                       T0.fldItemCode 
                                                       FROM 
                                                       tblItemMasterPerCustomer T0
                                                       LEFT JOIN tblCustomer T1 ON T0.fldCustomerCode = T1.fldCustomerCode
                                                       WHERE 
                                                       (T0.fldCustomerPartNo = '" & customerPartNo & "' 
                                                       OR 
                                                       T0.fldPartLevel = '" & customerPartNo & "')
                                                       AND
                                                       T1.fldCustomerName = '" & txtCustomer.Text & "'
                                                       LIMIT 1 ")

        If row IsNot Nothing Then

            Dim itemCode As String = Convert.ToString(row.Item("fldItemCode"))

            Dim row2 As DataRow = Slipknot.rowSelectManual("SELECT 
                                                            T1.fldPrice
                                                            FROM 
                                                            dbUnitPriceMonitoring.tblSellingPriceMaster T0 
                                                            LEFT JOIN 
                                                            dbUnitPriceMonitoring.tblSellingPrice T1 ON T0.fldID = T1.fldPartID
                                                            WHERE 
                                                            T0.fldPartNo = '" & itemCode & "' ORDER BY T1.fldEffDateFrom DESC LIMIT 1")

            If row2 IsNot Nothing Then
                getUnitPrice = Convert.ToDecimal(row2.Item("fldPrice"))
            End If

        End If

        Return getUnitPrice
    End Function

    Private Sub test()

        For counter As Integer = 0 To gvData.Rows.Count - 1

            errorMessage = Nothing

            'Slipknot.addParameter("parInvoiceID", txtInvHeaderID.Text)
            'Slipknot.addParameter("parReferenceNo", Convert.ToString(gvData.Rows(counter).Cells("fldPONumber").Value).TrimStart.TrimEnd)
            'Slipknot.addParameter("parModel", Convert.ToString(gvData.Rows(counter).Cells("fldModelName").Value).TrimStart.TrimEnd)
            'Slipknot.addParameter("parCustomerPartNo", Convert.ToString(gvData.Rows(counter).Cells("fldCustomerPartNumber").Value).TrimStart.TrimEnd)
            'Slipknot.addParameter("parPartNo", Convert.ToString(gvData.Rows(counter).Cells("fldPartNo").Value).TrimStart.TrimEnd)
            'Slipknot.addParameter("parPartName", Convert.ToString(gvData.Rows(counter).Cells("fldPartname").Value).TrimStart.TrimEnd)
            'Slipknot.addParameter("parQuantity", Convert.ToDecimal(gvData.Rows(counter).Cells("fldQty").Value))
            'Slipknot.addParameter("parUnitPrice", Convert.ToDecimal(gvData.Rows(counter).Cells("fldUnitPriceNew").Value))
            'Slipknot.addParameter("parUnit", Convert.ToString(gvData.Rows(counter).Cells("fldUOM").Value).TrimStart.TrimEnd)
            'Slipknot.addParameter("parAddedBy", currentUser.Item("fldUsername"))

            'If Slipknot.dbAED("SP_P_InsertActual") Then
            '    linestat = "OK"
            'Else
            '    linestat = "NG"
            'End If

            'Dim percent As Double = counter / gvData.Rows.Count * 100
            'lineNo = counter
            'RadProgressBarElement1.Text = "Saving..."
            'bwUpload.ReportProgress(Convert.ToInt32(percent))
            'Threading.Thread.Sleep(50)

        Next

    End Sub

    Private linestat As String = String.Empty
    Private lineNo As Integer
    Private Sub bwUpload_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwUpload.DoWork


        For counter As Integer = 0 To gvData.Rows.Count - 1

            errorMessage = Nothing

            Slipknot.addParameter("parInvoiceID", txtInvHeaderID.Text)
            Slipknot.addParameter("parReferenceNo", Convert.ToString(gvData.Rows(counter).Cells("fldPONumber").Value).TrimStart.TrimEnd)
            Slipknot.addParameter("parModel", Convert.ToString(gvData.Rows(counter).Cells("fldModelName").Value).TrimStart.TrimEnd)
            Slipknot.addParameter("parCustomerPartNo", Convert.ToString(gvData.Rows(counter).Cells("fldCustomerPartNumber").Value).TrimStart.TrimEnd)
            Slipknot.addParameter("parPartNo", Convert.ToString(gvData.Rows(counter).Cells("fldPartNo").Value).TrimStart.TrimEnd)
            Slipknot.addParameter("parPartName", Convert.ToString(gvData.Rows(counter).Cells("fldPartName").Value).TrimStart.TrimEnd)
            Slipknot.addParameter("parQuantity", Convert.ToDecimal(gvData.Rows(counter).Cells("fldQty").Value))
            Slipknot.addParameter("parUnitPrice", Convert.ToDecimal(gvData.Rows(counter).Cells("fldUnitPriceNew").Value))
            Slipknot.addParameter("parUnit", Convert.ToString(gvData.Rows(counter).Cells("fldUOM").Value).TrimStart.TrimEnd)
            Slipknot.addParameter("parAddedBy", currentUser.Item("fldUsername"))

            If Slipknot.dbAED("SP_P_InsertActual") Then
                linestat = "OK"
            Else
                linestat = "NG"
            End If

            Dim percent As Double = counter / gvData.Rows.Count * 100
            lineNo = counter
            RadProgressBarElement1.Text = "Saving..."
            bwUpload.ReportProgress(Convert.ToInt32(percent))
            Threading.Thread.Sleep(50)

        Next

    End Sub

    Private Sub bwUpload_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwUpload.ProgressChanged
        gvData.CurrentRow = gvData.Rows(lineNo)
        gvData.CurrentRow.Cells(0).Value = linestat
        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwUpload_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwUpload.RunWorkerCompleted
        RadProgressBarElement1.Text = "Done"
        RadProgressBarElement1.Value1 = 100

        'RadMessageBox.Show("Successfully Uploaded", "Information", MessageBoxButtons.OK, RadMessageIcon.Info)
    End Sub

    Private Sub cbbUpload_Click(sender As Object, e As EventArgs) Handles cbbUpload.Click

        If gvData.ChildRows.Count > 0 Then

            If RadMessageBox.Show("Are you sure you want to continue to uploading?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                'test()

                If bwUpload.IsBusy = False Then
                    bwUpload.RunWorkerAsync()
                End If
            End If

        End If

    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If gvData.SelectedRows.Count > 0 Then

            If RadMessageBox.Show("Are you sure you want to delete " & gvData.SelectedRows.Count & " selected row(s)?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                Dim count As Integer = addCounter()

                Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(Me.gvData.SelectedRows.Count - 1) {}
                Me.gvData.SelectedRows.CopyTo(rows, 0)

                For i As Integer = 0 To rows.Length - 1
                    Me.gvData.Rows.Remove(rows(i))
                Next

            End If

        End If

    End Sub

    Private Sub cbbUndo_Click(sender As Object, e As EventArgs)

        If deductCounter() IsNot Nothing Then

            For Each row As DataRow In deductCounter.Rows

                Dim dataRowInfo As New GridViewDataRowInfo(gvData.MasterView)

                Dim rowIndex As Integer = Convert.ToInt32(row.Item("rowIndex"))

                dataRowInfo.Cells("fldStatus").Value = ""
                dataRowInfo.Cells("fldPONumber").Value = Convert.ToString(row.Item("fldPONumber"))
                dataRowInfo.Cells("fldModelName").Value = Convert.ToString(row.Item("fldModelName"))
                dataRowInfo.Cells("fldCustomerPartNumber").Value = Convert.ToString(row.Item("fldCustomerPartNumber"))
                dataRowInfo.Cells("fldPartNo").Value = Convert.ToString(row.Item("fldPartNo"))
                dataRowInfo.Cells("fldPartName").Value = Convert.ToString(row.Item("fldPartName"))
                dataRowInfo.Cells("fldUnitPrice").Value = Convert.ToDecimal(row.Item("fldUnitPrice"))
                dataRowInfo.Cells("fldQty").Value = Convert.ToDecimal(row.Item("fldQty"))
                dataRowInfo.Cells("fldUOM").Value = Convert.ToString(row.Item("fldUOM"))
                dataRowInfo.Cells("fldErrorMessage").Value = Convert.ToString(row.Item("fldErrorMessage"))
                dataRowInfo.Cells("rowIndex").Value = Convert.ToInt32(row.Item("rowIndex"))

                If deleteUnduableItems(rowIndex) Then
                    'gvData.Rows.Insert(rowIndex, dataRowInfo)
                    gvData.Rows.Add(dataRowInfo)
                End If

            Next

            RadGridView1.DataSource = tempTable

        End If

    End Sub

    Private Function addCounter() As Integer

        Dim result = (From T0 In tempTable.AsEnumerable() Order By T0("counter") Descending
                      Select New With
                          {
                             .counter = T0("counter")
                          }
                     ).Take(1).ToList

        Dim dt As DataTable = Slipknot.convertToDatatable(result)

        If dt.Rows.Count > 0 Then

            addCounter = Convert.ToInt32(dt.Rows(0).Item("counter")) + 1

        End If

        Return addCounter
    End Function

    Private Function deductCounter() As DataTable

        deductCounter = Nothing

        Dim result = (From T0 In tempTable.AsEnumerable() Order By T0("counter") Descending
                      Select New With
                          {
                             .counter = T0("counter")
                          }
                     ).Take(1).ToList

        Dim dt As DataTable = Slipknot.convertToDatatable(result)

        If dt.Rows.Count > 0 Then

            idForDelete = dt.Rows(0).Item("counter")

            Dim resultLinq = (From T0 In tempTable.AsEnumerable()
                              Where T0.Field(Of Integer)("counter") = idForDelete
                              Select New With
                                  {
                                      .fldPONumber = T0("fldPONumber"),
                                      .fldModelName = T0("fldModelName"),
                                      .fldCustomerPartNumber = T0("fldCustomerPartNumber"),
                                      .fldPartNo = T0("fldPartNo"),
                                      .fldPartName = T0("fldPartName"),
                                      .fldUnitPrice = T0("fldUnitPrice"),
                                      .fldQty = T0("fldQty"),
                                      .fldUOM = T0("fldUOM"),
                                      .fldErrorMessage = T0("fldErrorMessage"),
                                      .rowIndex = T0("rowIndex")
                                  }
                             ).ToList

            deductCounter = Slipknot.convertToDatatable(resultLinq)

        End If

        Return deductCounter
    End Function

    Private Function deleteUnduableItems(ByVal rowIndex As Integer) As Boolean

        For Each row As DataRow In tempTable.Rows

            If Convert.ToInt32(row.Item("rowIndex")) = rowIndex Then
                row.Delete()

                Return True
                Exit Function
            End If

        Next

        Return False
    End Function

    Private Sub chkFilterCurrency_Click(sender As Object, e As EventArgs) Handles chkFilterCurrency.Click

        If chkFilterCurrency.Checked Then
            ddCurrency.Enabled = False
        Else
            ddCurrency.Enabled = True
        End If

    End Sub
End Class
