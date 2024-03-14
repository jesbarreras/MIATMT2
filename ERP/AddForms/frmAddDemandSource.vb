Imports System.ComponentModel
Imports System.Text.RegularExpressions
Imports System.Windows.Controls
Imports System.Windows.Controls.Primitives
Imports System.Windows.Interop
Imports Mysqlx.XDevAPI.Relational
Imports Telerik.Pivot.Core
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export
Public Class frmAddDemandSource

    Private thisRecordID As String
    Private oprType As Integer = 0

    Private Sub FrmAddDemanSOurce_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        loadCustomer()
        readyGrid()
    End Sub

    Private Sub readyGrid()

        gvData.ReadOnly = True
        gvData.EnableSorting = False
        gvData.AllowColumnReorder = False
        gvData.AllowRowReorder = False
        gvData.AllowAddNewRow = False
        gvData.ShowFilteringRow = True
        gvData.EnableFiltering = True
        gvData.EnableGrouping = False
        gvData.ShowGroupPanel = False
        gvData.AllowColumnReorder = False
        gvData.AllowRowReorder = False
        gvData.ShowRowHeaderColumn = False
        gvData.AllowAutoSizeColumns = True
        gvData.MultiSelect = True
        gvData.AllowDeleteRow = True

        gvData.TableElement.RowHeight = 25

        gvData.TableElement.TableHeaderHeight = 60

    End Sub

    Private Sub loadCustomer()

        'LOAD CUSTOMER

        Dim dtCustomer As DataTable = Slipknot.dbSelect("SP_SelectAllCustomers")

        Dim fldCustomerName As New GridViewTextBoxColumn("Customer Name")
        fldCustomerName.FieldName = "fldCustomerName"
        fldCustomerName.Width = 150
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerName)

        Dim fldCustomerCode As New GridViewTextBoxColumn("Code")
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.IsVisible = False
        fldCustomerCode.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        Dim fldETD2 As New GridViewTextBoxColumn("ETD2")
        fldETD2.FieldName = "fldETD2"
        fldETD2.Width = 100
        fldETD2.IsVisible = False
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldETD2)

        Dim fldETA As New GridViewTextBoxColumn("ETA")
        fldETA.FieldName = "fldETA"
        fldETA.Width = 100
        fldETA.IsVisible = False
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldETA)

        mcbCustomer.DataSource = dtCustomer
        mcbCustomer.ValueMember = "fldCustomerCode"
        mcbCustomer.DisplayMember = "fldCustomerName"
        mcbCustomer.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbCustomer.AutoFilter = True
        mcbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim customerName As New FilterDescriptor()
        customerName.PropertyName = "fldCustomerName"
        customerName.Operator = FilterOperator.Contains
        mcbCustomer.EditorControl.MasterTemplate.FilterDescriptors.Add(customerName)

    End Sub

    Private Sub cbbPaste_Click(sender As Object, e As EventArgs) Handles cbbPaste.Click

        oprType = 0

        Try
            gvData.DataSource = Nothing

            gvData.Columns.Clear()

            Dim table As DataTable = Slipknot.getClipboard

            If IsDate(table.Rows(0).Item(5)) And IsDate(table.Rows(1).Item(5)) Then

                Dim rowNoHeader As Integer

                Dim dtShipCalendar As DataTable = Nothing

                Select Case ddDist.Text
                    Case "ETD FEAP"
                        rowNoHeader = 0
                    Case "ETD Manila"
                        rowNoHeader = 1
                    Case "ETA Destination"
                        rowNoHeader = 2
                End Select

                Dim tempTable As New DataTable

                For x As Integer = 0 To table.Columns.Count - 1

                    Dim col As String = table.Rows(0).Item(x)

                    If IsDate(col) Then

                        col = table.Rows(rowNoHeader).Item(x)

                        col = Convert.ToDateTime(col).ToString("MMMM-yyyy")
                    End If

                    If isColumnAdded(col, tempTable) = False Then
                        tempTable.Columns.Add(col)
                    End If

                Next

                For Each row As DataRow In table.Rows

                    Dim partName As String = Nothing
                    Dim model As String = Nothing

                    Dim dr As DataRow = Slipknot.rowSelectManual("SELECT 
                                                                  T0.fldPartName,
                                                                  (SELECT fldModelName FROM tblModelList WHERE fldCode = T1.fldModel) AS model
                                                                  FROM 
                                                                  tblItemMasterData T0
                                                                  LEFT JOIN tblItemPerModel T1 ON T0.fldItemCode = T1.fldItemCode
                                                                  WHERE 
                                                                  T0.fldItemCode = '" & Convert.ToString(row.Item(0)) & "' ")

                    If dr IsNot Nothing Then
                        partName = Convert.ToString(dr.Item("fldPartName")).ToUpper
                        model = Convert.ToString(dr.Item("model")).ToUpper
                    End If

                    tempTable.Rows.Add(row.Item(0), partName, model, row.Item(3), row.Item(4))

                Next

                gvData.DataSource = tempTable

                For a As Integer = 0 To gvData.Rows.Count - 1

                    For b As Integer = 5 To gvData.Columns.Count - 1

                        Dim itemCodeGrid As String = Convert.ToString(gvData.Rows(a).Cells(0).Value)
                        Dim headerTextGrid As String = gvData.Columns(b).HeaderText

                        Dim valSum As Decimal = 0

                        For c As Integer = 0 To table.Rows.Count - 1

                            For d As Integer = 5 To table.Columns.Count - 1

                                Dim itemCodeDt As String = Convert.ToString(table.Rows(c).Item(0))
                                Dim headerTextDt As String = Convert.ToDateTime(table.Rows(rowNoHeader).Item(d)).ToString("MMMM-yyyy")

                                If itemCodeGrid = itemCodeDt And headerTextGrid = headerTextDt Then

                                    If IsNumeric(table.Rows(c).Item(d)) Then
                                        valSum = valSum + table.Rows(c).Item(d)
                                    End If

                                End If

                            Next

                        Next

                        gvData.Rows(a).Cells(b).Value = valSum

                    Next

                Next

                Dim labelColumn As New GridViewTextBoxColumn("ETD FEAP" & vbCrLf & "ETD Manila" & vbCrLf & "ETA Destination")
                labelColumn.FieldName = "labelColumn"
                labelColumn.Width = 150
                gvData.Columns.Add(labelColumn)

                For i As Integer = 5 To table.Columns.Count - 1

                    Dim colText As String = Convert.ToDateTime(table.Rows(0).Item(i)).ToString("MM/dd/yyyy") & vbCrLf & Convert.ToDateTime(table.Rows(1).Item(i)).ToString("MM/dd/yyy") & vbCrLf & Convert.ToDateTime(table.Rows(2).Item(i)).ToString("MM/dd/yyyy")

                    Dim col As New GridViewTextBoxColumn(colText)
                    col.FieldName = Convert.ToDateTime(table.Rows(0).Item(i)).ToString("MM/dd/yyyy") & "-Weekly"
                    col.Width = 100
                    gvData.Columns.Add(col)
                    gvData.Columns(Convert.ToDateTime(table.Rows(0).Item(i)).ToString("MM/dd/yyyy") & "-Weekly").FormatString = "{0:N0}"

                    For Each gRow As GridViewRowInfo In gvData.Rows

                        Dim val As Decimal = 0

                        If IsNumeric(table.Rows(gRow.Index).Item(i)) Then
                            val = table.Rows(gRow.Index).Item(i)
                        End If

                        gRow.Cells(Convert.ToDateTime(table.Rows(0).Item(i)).ToString("MM/dd/yyyy") & "-Weekly").Value = val

                    Next

                Next

                Dim blankCol1 As New GridViewTextBoxColumn("......")
                blankCol1.FieldName = "blankCol1"
                blankCol1.Width = 150
                gvData.Columns.Add(blankCol1)

                For x As Integer = 0 To table.Columns.Count - 1

                    Dim colText As String = table.Rows(0).Item(x)

                    If IsDate(colText) Then

                        colText = Convert.ToDateTime(colText).ToString("MMMM-yyyy")

                        If isColAddedToGrid(colText & "-ETDFEAP") = False Then

                            Dim col As New GridViewDecimalColumn(colText)
                            col.Name = colText & "-ETDFEAP"
                            col.FieldName = colText & "-ETDFEAP"
                            col.Width = 100
                            gvData.Columns.Add(col)
                            gvData.Columns(colText & "-ETDFEAP").FormatString = "{0:N0}"

                        End If

                    End If

                Next

                Dim blankCol2 As New GridViewTextBoxColumn("......")
                blankCol2.FieldName = "blankCol2"
                blankCol2.Width = 150
                gvData.Columns.Add(blankCol2)

                For x As Integer = 0 To table.Columns.Count - 1

                    Dim colText As String = table.Rows(1).Item(x)

                    If IsDate(colText) Then

                        colText = Convert.ToDateTime(colText).ToString("MMMM-yyyy")

                        If isColAddedToGrid(colText & "-ETDManila") = False Then

                            Dim col As New GridViewDecimalColumn(colText)
                            col.Name = colText & "-ETDManila"
                            col.FieldName = colText & "-ETDManila"
                            col.Width = 100
                            gvData.Columns.Add(col)
                            gvData.Columns(colText & "-ETDManila").FormatString = "{0:N0}"

                        End If

                    End If

                Next

                Dim blankCol3 As New GridViewTextBoxColumn("......")
                blankCol3.FieldName = "blankCol3"
                blankCol3.Width = 150
                gvData.Columns.Add(blankCol3)

                For x As Integer = 0 To table.Columns.Count - 1

                    Dim colText As String = table.Rows(1).Item(x)

                    If IsDate(colText) Then

                        colText = Convert.ToDateTime(colText).ToString("MMMM-yyyy")

                        If isColAddedToGrid(colText & "~inTransit") = False Then

                            Dim Transit As New GridViewDecimalColumn("In-Transit")
                            Transit.FieldName = colText & "~inTransit"
                            Transit.Width = 100
                            gvData.Columns.Add(Transit)
                            gvData.Columns(colText & "~inTransit").FormatString = "{0:N0}"

                        End If

                        If isColAddedToGrid(colText & "~inTransitBudget") = False Then

                            Dim col As New GridViewDecimalColumn(colText)
                            col.Name = colText & "~inTransitBudget"
                            col.FieldName = colText & "~inTransitBudget"
                            col.Width = 100
                            gvData.Columns.Add(col)
                            gvData.Columns(colText & "~inTransitBudget").FormatString = "{0:N0}"

                        End If

                    End If

                Next

                Dim blankCol4 As New GridViewTextBoxColumn("......")
                blankCol4.FieldName = "blankCol4"
                blankCol4.Width = 150
                gvData.Columns.Add(blankCol4)

                Dim totalETDFEAP As Decimal = 0

                For i As Integer = gvData.Columns("blankCol1").Index + 1 To gvData.Columns("blankCol2").Index - 1

                    Dim etdFeapHeaderText As String = gvData.Columns(i).HeaderText

                    For ii As Integer = 0 To gvData.Rows.Count - 1

                        For iii As Integer = gvData.Columns("labelColumn").Index + 1 To gvData.Columns("blankCol1").Index - 1

                            Dim colTextETDFEAP() As String = gvData.Columns(iii).HeaderText.Split({vbCrLf}, StringSplitOptions.None)

                            Dim etdFeapWeekly As String = Convert.ToDateTime(colTextETDFEAP(0)).ToString("MMMM-yyyy")

                            If etdFeapHeaderText = etdFeapWeekly Then
                                totalETDFEAP = totalETDFEAP + Convert.ToDecimal(gvData.Rows(ii).Cells(iii).Value)
                            End If

                        Next

                        gvData.Rows(ii).Cells(i).Value = totalETDFEAP
                        totalETDFEAP = 0

                    Next

                Next

                Dim totalETDManila As Decimal = 0

                For i As Integer = gvData.Columns("blankCol2").Index + 1 To gvData.Columns("blankCol3").Index - 1

                    Dim etdManilaHeaderText As String = gvData.Columns(i).HeaderText

                    For ii As Integer = 0 To gvData.Rows.Count - 1

                        For iii As Integer = gvData.Columns("labelColumn").Index + 1 To gvData.Columns("blankCol1").Index - 1

                            Dim colTextETDManila() As String = gvData.Columns(iii).HeaderText.Split({vbCrLf}, StringSplitOptions.None)

                            Dim etdManilaWeekly As String = Convert.ToDateTime(colTextETDManila(1)).ToString("MMMM-yyyy")

                            If etdManilaHeaderText = etdManilaWeekly Then
                                totalETDManila = totalETDManila + Convert.ToDecimal(gvData.Rows(ii).Cells(iii).Value)
                            End If

                        Next

                        gvData.Rows(ii).Cells(i).Value = totalETDManila
                        totalETDManila = 0

                    Next

                Next

                Dim totalInTransit As Decimal = 0

                For i As Integer = gvData.Columns("blankCol3").Index + 1 To gvData.Columns("blankCol4").Index - 1

                    Dim inTransitFieldName() As String = gvData.Columns(i).FieldName.Split("~")
                    Dim inTransitHeaderText As String = gvData.Columns(i).HeaderText
                    Dim inTransitMonthYear As String = inTransitFieldName(0)

                    For ii As Integer = 0 To gvData.Rows.Count - 1

                        For iii As Integer = gvData.Columns("labelColumn").Index + 1 To gvData.Columns("blankCol1").Index - 1

                            Dim weeklyHeaderText() As String = gvData.Columns(iii).HeaderText.Split({vbCrLf}, StringSplitOptions.None)

                            Dim etdFEAP As String = Convert.ToDateTime(weeklyHeaderText(0)).ToString("MMMM-yyyy")
                            Dim etdManila As String = Convert.ToDateTime(weeklyHeaderText(1)).ToString("MMMM-yyyy")

                            If inTransitHeaderText = "In-Transit" Then

                                If inTransitMonthYear = etdManila And inTransitMonthYear <> etdFEAP Then
                                    totalInTransit = totalInTransit + Convert.ToDecimal(gvData.Rows(ii).Cells(iii).Value)
                                End If

                            Else

                                If inTransitMonthYear = etdManila And inTransitMonthYear = etdFEAP Then
                                    totalInTransit = totalInTransit + Convert.ToDecimal(gvData.Rows(ii).Cells(iii).Value)
                                End If

                            End If

                        Next

                        gvData.Rows(ii).Cells(i).Value = totalInTransit
                        totalInTransit = 0

                    Next

                Next

                gvData.Rows.RemoveAt(0)
                gvData.Rows.RemoveAt(0)
                gvData.Rows.RemoveAt(0)

            Else

                gvData.DataSource = table

                For i As Integer = 0 To gvData.Columns.Count - 1

                    gvData.Columns(i).HeaderText = gvData.Rows(0).Cells(i).Value

                Next

                gvData.Rows.RemoveAt(0)

                Dim labelColumn As New GridViewTextBoxColumn("ETD FEAP" & vbCrLf & "ETD Manila" & vbCrLf & "ETA Destination")
                labelColumn.FieldName = "labelColumn"
                labelColumn.Width = 150
                gvData.Columns.Add(labelColumn)

                For x As Integer = 5 To gvData.Columns.Count - 2

                    Dim monthYear As Date = Convert.ToDateTime(gvData.Columns(x).HeaderText)

                    Dim dtShipCalendar As DataTable = Nothing

                    Select Case ddDist.Text
                        Case "ETD FEAP"
                            dtShipCalendar = Slipknot.dbSelectManual("SELECT * FROM tblShipmentCalendar WHERE fldCustomer = '" & Convert.ToString(mcbCustomer.SelectedValue) & "' AND DATE_FORMAT(fldETDFEAP , '%M-%Y') = '" & monthYear.ToString("MMMM-yyyy") & "' ORDER BY fldETDFEAP")
                        Case "ETD Manila"
                            dtShipCalendar = Slipknot.dbSelectManual("SELECT * FROM tblShipmentCalendar WHERE fldCustomer = '" & Convert.ToString(mcbCustomer.SelectedValue) & "' AND DATE_FORMAT(fldETDManila , '%M-%Y') = '" & monthYear.ToString("MMMM-yyyy") & "' ORDER BY fldETDFEAP")
                        Case "ETA Destination"
                            dtShipCalendar = Slipknot.dbSelectManual("SELECT * FROM tblShipmentCalendar WHERE fldCustomer = '" & Convert.ToString(mcbCustomer.SelectedValue) & "' AND DATE_FORMAT(fldETADestination , '%M-%Y') = '" & monthYear.ToString("MMMM-yyyy") & "' ORDER BY fldETDFEAP")
                    End Select

                    For Each row As DataRow In dtShipCalendar.Rows

                        Dim etd2 As Integer = Convert.ToInt32(mcbCustomer.EditorControl.CurrentRow.Cells("fldETD2").Value)
                        Dim eta As Integer = Convert.ToInt32(mcbCustomer.EditorControl.CurrentRow.Cells("fldETA").Value)

                        Dim etd2Date As Date = Convert.ToDateTime(row.Item("fldETDFEAP")).AddDays(etd2)
                        Dim etaDate As Date = etd2Date.AddDays(eta)

                        Dim colText As String = Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MM/dd/yyyy") & vbCrLf & etd2Date.ToString("MM/dd/yyy") & vbCrLf & etaDate.ToString("MM/dd/yyyy")

                        Dim col As New GridViewDecimalColumn(colText)
                        col.FieldName = Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MM/dd/yyyy") & "-Weekly"
                        col.Width = 100
                        gvData.Columns.Add(col)
                        gvData.Columns(Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MM/dd/yyyy") & "-Weekly").FormatString = "{0:N0}"

                        For Each gRow As GridViewRowInfo In gvData.Rows

                            gRow.Cells(Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MM/dd/yyyy") & "-Weekly").Value = Convert.ToDecimal(gRow.Cells(x).Value) / dtShipCalendar.Rows.Count

                        Next

                    Next

                Next

                Dim blankCol1 As New GridViewTextBoxColumn("......")
                blankCol1.FieldName = "blankCol1"
                blankCol1.Width = 150
                gvData.Columns.Add(blankCol1)

                Dim dtETDFEAP As DataTable = Slipknot.dbSelectManual("SELECT fldETDFEAP FROM tblShipmentCalendar WHERE fldCustomer = '" & Convert.ToString(mcbCustomer.SelectedValue) & "' GROUP BY DATE_FORMAT(fldETDFEAP, '%M, %Y') ORDER BY fldETDFEAP")

                For Each row As DataRow In dtETDFEAP.Rows

                    Dim colText As String = Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MMMM-yyyy")

                    Dim col As New GridViewDecimalColumn(colText)
                    col.Name = Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MMMM-yyyy") & "-ETDFEAP"
                    col.FieldName = Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MMMM-yyyy") & "-ETDFEAP"
                    col.Width = 100
                    gvData.Columns.Add(col)
                    gvData.Columns(Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MMMM-yyyy") & "-ETDFEAP").FormatString = "{0:N0}"

                Next

                Dim blankCol2 As New GridViewTextBoxColumn("......")
                blankCol2.FieldName = "blankCol2"
                blankCol2.Width = 150
                gvData.Columns.Add(blankCol2)

                Dim dtETDManila As DataTable = Slipknot.dbSelectManual("SELECT fldETDManila FROM tblShipmentCalendar WHERE fldCustomer = '" & Convert.ToString(mcbCustomer.SelectedValue) & "' GROUP BY DATE_FORMAT(fldETDManila, '%M, %Y') ORDER BY fldETDManila")

                For Each row As DataRow In dtETDManila.Rows

                    Dim colText As String = Convert.ToDateTime(row.Item("fldETDManila")).ToString("MMMM-yyyy")

                    Dim col As New GridViewDecimalColumn(colText)
                    col.FieldName = Convert.ToDateTime(row.Item("fldETDManila")).ToString("MMMM-yyyy") & "-ETDManila"
                    col.Width = 100
                    gvData.Columns.Add(col)
                    gvData.Columns(Convert.ToDateTime(row.Item("fldETDManila")).ToString("MMMM-yyyy") & "-ETDManila").FormatString = "{0:N0}"

                Next

                Dim blankCol3 As New GridViewTextBoxColumn("......")
                blankCol3.FieldName = "blankCol3"
                blankCol3.Width = 150
                gvData.Columns.Add(blankCol3)

                For Each row As DataRow In dtETDManila.Rows

                    Dim colText As String = Convert.ToDateTime(row.Item("fldETDManila")).ToString("MMMM-yyyy")

                    Dim Transit As New GridViewDecimalColumn("In-Transit")
                    Transit.FieldName = colText & "~inTransit"
                    Transit.Width = 100
                    gvData.Columns.Add(Transit)
                    gvData.Columns(colText & "~inTransit").FormatString = "{0:N0}"

                    Dim col As New GridViewDecimalColumn(colText)
                    col.FieldName = colText & "~inTransitBudget"
                    col.Width = 100
                    gvData.Columns.Add(col)
                    gvData.Columns(colText & "~inTransitBudget").FormatString = "{0:N0}"

                Next

                Dim blankCol4 As New GridViewTextBoxColumn("......")
                blankCol4.FieldName = "blankCol4"
                blankCol4.Width = 150
                gvData.Columns.Add(blankCol4)

                Dim totalETDFEAP As Decimal = 0

                For i As Integer = gvData.Columns("blankCol1").Index + 1 To gvData.Columns("blankCol2").Index - 1

                    Dim etdFeapHeaderText As String = gvData.Columns(i).HeaderText

                    For ii As Integer = 0 To gvData.Rows.Count - 1

                        For iii As Integer = gvData.Columns("labelColumn").Index + 1 To gvData.Columns("blankCol1").Index - 1

                            Dim colTextETDFEAP() As String = gvData.Columns(iii).HeaderText.Split({vbCrLf}, StringSplitOptions.None)

                            Dim etdFeapWeekly As String = Convert.ToDateTime(colTextETDFEAP(0)).ToString("MMMM-yyyy")

                            If etdFeapHeaderText = etdFeapWeekly Then
                                totalETDFEAP = totalETDFEAP + Convert.ToDecimal(gvData.Rows(ii).Cells(iii).Value)
                            End If

                        Next

                        gvData.Rows(ii).Cells(i).Value = totalETDFEAP
                        totalETDFEAP = 0

                    Next

                Next

                Dim totalETDManila As Decimal = 0

                For i As Integer = gvData.Columns("blankCol2").Index + 1 To gvData.Columns("blankCol3").Index - 1

                    Dim etdManilaHeaderText As String = gvData.Columns(i).HeaderText

                    For ii As Integer = 0 To gvData.Rows.Count - 1

                        For iii As Integer = gvData.Columns("labelColumn").Index + 1 To gvData.Columns("blankCol1").Index - 1

                            Dim colTextETDManila() As String = gvData.Columns(iii).HeaderText.Split({vbCrLf}, StringSplitOptions.None)

                            Dim etdManilaWeekly As String = Convert.ToDateTime(colTextETDManila(1)).ToString("MMMM-yyyy")

                            If etdManilaHeaderText = etdManilaWeekly Then
                                totalETDManila = totalETDManila + Convert.ToDecimal(gvData.Rows(ii).Cells(iii).Value)
                            End If

                        Next

                        gvData.Rows(ii).Cells(i).Value = totalETDManila
                        totalETDManila = 0

                    Next

                Next

                Dim totalInTransit As Decimal = 0

                For i As Integer = gvData.Columns("blankCol3").Index + 1 To gvData.Columns("blankCol4").Index - 1

                    Dim inTransitFieldName() As String = gvData.Columns(i).FieldName.Split("~")
                    Dim inTransitHeaderText As String = gvData.Columns(i).HeaderText
                    Dim inTransitMonthYear As String = inTransitFieldName(0)

                    For ii As Integer = 0 To gvData.Rows.Count - 1

                        For iii As Integer = gvData.Columns("labelColumn").Index + 1 To gvData.Columns("blankCol1").Index - 1

                            Dim weeklyHeaderText() As String = gvData.Columns(iii).HeaderText.Split({vbCrLf}, StringSplitOptions.None)

                            Dim etdFEAP As String = Convert.ToDateTime(weeklyHeaderText(0)).ToString("MMMM-yyyy")
                            Dim etdManila As String = Convert.ToDateTime(weeklyHeaderText(1)).ToString("MMMM-yyyy")

                            If inTransitHeaderText = "In-Transit" Then

                                If inTransitMonthYear = etdManila And inTransitMonthYear <> etdFEAP Then
                                    totalInTransit = totalInTransit + Convert.ToDecimal(gvData.Rows(ii).Cells(iii).Value)
                                End If

                            Else

                                If inTransitMonthYear = etdManila And inTransitMonthYear = etdFEAP Then
                                    totalInTransit = totalInTransit + Convert.ToDecimal(gvData.Rows(ii).Cells(iii).Value)
                                End If

                            End If

                        Next

                        gvData.Rows(ii).Cells(i).Value = totalInTransit
                        totalInTransit = 0

                    Next

                Next

            End If

            gvData.BestFitColumns()

        Catch Ex As Exception

            RadMessageBox.Show(Me, Ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error)

        End Try

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_ViewCellFormatting(sender As Object, e As Telerik.WinControls.UI.CellFormattingEventArgs) Handles gvData.ViewCellFormatting

        If TypeOf e.CellElement Is GridHeaderCellElement Then
            If e.CellElement.ColumnInfo.FieldName.Contains("ETDFEAP") Then
                e.CellElement.DrawBorder = True
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.Yellow
                e.CellElement.ForeColor = Color.Black
            ElseIf e.CellElement.ColumnInfo.FieldName.Contains("ETDManila") Then
                e.CellElement.DrawBorder = True
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.Pink
                e.CellElement.ForeColor = Color.Black
            ElseIf e.CellElement.ColumnInfo.FieldName.Contains("Weekly") Then
                e.CellElement.DrawBorder = True
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.LightBlue
                e.CellElement.ForeColor = Color.Black
            ElseIf e.CellElement.ColumnInfo.FieldName.Contains("Transit") Then
                e.CellElement.DrawBorder = True
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.Orange
                e.CellElement.ForeColor = Color.Black
            Else
                e.CellElement.ResetValue(LightVisualElement.DrawBorderProperty, ValueResetFlags.Local)
                e.CellElement.ResetValue(LightVisualElement.DrawFillProperty, ValueResetFlags.Local)
                e.CellElement.ResetValue(LightVisualElement.GradientStyleProperty, ValueResetFlags.Local)
                e.CellElement.ResetValue(LightVisualElement.BackColorProperty, ValueResetFlags.Local)
                e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
            End If
        End If

    End Sub

    Private Sub cbbStartImport_Click(sender As Object, e As EventArgs) Handles cbbStartImport.Click

        If txtName.Text.TrimStart.TrimEnd = String.Empty Then
            txtName.Focus()

            RadMessageBox.Show("Invalid name", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Exit Sub
        End If

        If mcbCustomer.SelectedIndex = -1 Then
            mcbCustomer.Select()

            RadMessageBox.Show("Please select customer properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Exit Sub
        End If

        Dim rnd = New Random()
        Dim nextValue = rnd.Next(999999)
        thisRecordID = nextValue.ToString

        If KillSwitch.addDemandSourceHeader(thisRecordID, txtName.Text, mcbCustomer.SelectedValue) Then

            insertETA()
            insertWeekly()
            insertETDFEAP()
            insertETDManila()
            insertIntransit()

        End If

    End Sub

    Private Sub insertETA()

        Dim itemCode As String
        Dim qtyPerBox As Decimal
        Dim qtyPerPallet As Decimal
        Dim value As Decimal

        For i As Integer = 0 To gvData.Rows.Count - 1

            itemCode = Convert.ToString(gvData.Rows(i).Cells(0).Value)
            qtyPerBox = Convert.ToDecimal(gvData.Rows(i).Cells(3).Value)
            qtyPerPallet = Convert.ToDecimal(gvData.Rows(i).Cells(4).Value)

            For ii As Integer = 5 To gvData.Columns("labelColumn").Index - 1

                Dim etaDate As Date = Convert.ToDateTime(gvData.Columns(ii).HeaderText)
                value = Convert.ToDecimal(gvData.Rows(i).Cells(ii).Value)

                KillSwitch.addDemandSourceETA(thisRecordID, itemCode, qtyPerBox, qtyPerPallet, etaDate, value, i, ii)

            Next

        Next

    End Sub

    Private Sub insertWeekly()

        Dim itemCode As String
        Dim qtyPerBox As Decimal
        Dim qtyPerPallet As Decimal
        Dim value As Decimal

        For i As Integer = 0 To gvData.Rows.Count - 1

            itemCode = Convert.ToString(gvData.Rows(i).Cells(0).Value)
            qtyPerBox = Convert.ToDecimal(gvData.Rows(i).Cells(3).Value)
            qtyPerPallet = Convert.ToDecimal(gvData.Rows(i).Cells(4).Value)

            For ii As Integer = gvData.Columns("labelColumn").Index + 1 To gvData.Columns("blankCol1").Index - 1

                Dim colHeader() As String = gvData.Columns(ii).HeaderText.Split({vbCrLf}, StringSplitOptions.None)
                Dim etdFEAP As Date = Convert.ToDateTime(colHeader(0))
                Dim etdManila As Date = Convert.ToDateTime(colHeader(1))
                Dim etaCustomer As Date = Convert.ToDateTime(colHeader(2))

                value = Convert.ToDecimal(gvData.Rows(i).Cells(ii).Value)

                KillSwitch.addDemandSourceWeekly(thisRecordID, itemCode, qtyPerBox, qtyPerPallet, etdFEAP, etdManila, etaCustomer, value, i, ii)

            Next

        Next

    End Sub

    Private Sub insertETDFEAP()

        Dim itemCode As String
        Dim qtyPerBox As Decimal
        Dim qtyPerPallet As Decimal
        Dim value As Decimal

        For i As Integer = 0 To gvData.Rows.Count - 1

            itemCode = Convert.ToString(gvData.Rows(i).Cells(0).Value)
            qtyPerBox = Convert.ToDecimal(gvData.Rows(i).Cells(3).Value)
            qtyPerPallet = Convert.ToDecimal(gvData.Rows(i).Cells(4).Value)

            For ii As Integer = gvData.Columns("blankCol1").Index + 1 To gvData.Columns("blankCol2").Index - 1

                Dim etdDate As Date = Convert.ToDateTime(gvData.Columns(ii).HeaderText)
                value = Convert.ToDecimal(gvData.Rows(i).Cells(ii).Value)

                KillSwitch.addDemandSourceETDFEAP(thisRecordID, itemCode, qtyPerBox, qtyPerPallet, etdDate, value, i, ii)

            Next

        Next

    End Sub

    Private Sub insertETDManila()

        Dim itemCode As String
        Dim qtyPerBox As Decimal
        Dim qtyPerPallet As Decimal
        Dim value As Decimal

        For i As Integer = 0 To gvData.Rows.Count - 1

            itemCode = Convert.ToString(gvData.Rows(i).Cells(0).Value)
            qtyPerBox = Convert.ToDecimal(gvData.Rows(i).Cells(3).Value)
            qtyPerPallet = Convert.ToDecimal(gvData.Rows(i).Cells(4).Value)

            For ii As Integer = gvData.Columns("blankCol2").Index + 1 To gvData.Columns("blankCol3").Index - 1

                Dim etdDate As Date = Convert.ToDateTime(gvData.Columns(ii).HeaderText)
                value = Convert.ToDecimal(gvData.Rows(i).Cells(ii).Value)

                KillSwitch.addDemandSourceETDManila(thisRecordID, itemCode, qtyPerBox, qtyPerPallet, etdDate, value, i, ii)

            Next

        Next

    End Sub

    Private Sub insertIntransit()

        Dim itemCode As String
        Dim qtyPerBox As Decimal
        Dim qtyPerPallet As Decimal
        Dim valueIntransit As Decimal
        Dim valueSales As Decimal

        For i As Integer = 0 To gvData.Rows.Count - 1

            itemCode = Convert.ToString(gvData.Rows(i).Cells(0).Value)
            qtyPerBox = Convert.ToDecimal(gvData.Rows(i).Cells(3).Value)
            qtyPerPallet = Convert.ToDecimal(gvData.Rows(i).Cells(4).Value)

            For ii As Integer = gvData.Columns("blankCol3").Index + 1 To gvData.Columns("blankCol4").Index - 1 Step 2

                Dim myDate As Date = Convert.ToDateTime(gvData.Columns(ii + 1).HeaderText)
                valueIntransit = Convert.ToDecimal(gvData.Rows(i).Cells(ii).Value)
                valueSales = Convert.ToDecimal(gvData.Rows(i).Cells(ii + 1).Value)
                KillSwitch.addDemandSourceIntransit(thisRecordID, itemCode, qtyPerBox, qtyPerPallet, myDate, valueIntransit, valueSales, i, ii)

            Next

        Next

    End Sub

    Private Sub loadColumn()

        gvData.ReadOnly = False

        Dim header As DataRow = Slipknot.rowSelectManual("SELECT fldName, fldCustomer FROM tblPPDSH WHERE fldId = '" & txtId.Text & "' ")

        If header IsNot Nothing Then

            txtName.Text = Convert.ToString(header.Item("fldName"))
            mcbCustomer.SelectedValue = Convert.ToString(header.Item("fldCustomer"))

        End If

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvData.Columns.Add(fldId)

        Dim fldItemCode As New GridViewTextBoxColumn("Item Code")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 80
        fldItemCode.ReadOnly = True
        gvData.Columns.Add(fldItemCode)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 300
        fldPartName.ReadOnly = True
        gvData.Columns.Add(fldPartName)

        Dim model As New GridViewTextBoxColumn("Model")
        model.FieldName = "model"
        model.Width = 300
        model.ReadOnly = True
        gvData.Columns.Add(model)

        Dim fldItemPerBox As New GridViewDecimalColumn("Item per Box")
        fldItemPerBox.FieldName = "fldItemPerBox"
        fldItemPerBox.Width = 90
        fldItemPerBox.ShowUpDownButtons = False
        gvData.Columns.Add(fldItemPerBox)

        Dim fldQtyPerBox As New GridViewDecimalColumn("Qty per Box")
        fldQtyPerBox.FieldName = "fldQtyPerBox"
        fldQtyPerBox.Width = 90
        fldQtyPerBox.ShowUpDownButtons = False
        gvData.Columns.Add(fldQtyPerBox)

        Dim etaDestinations As DataTable = Slipknot.dbSelectManual("SELECT fldDate FROM tblPPDSETA WHERE fldParId = '" & txtId.Text & "' GROUP BY fldDate ORDER BY fldDate")

        For Each row As DataRow In etaDestinations.Rows

            'Dim colId As New GridViewTextBoxColumn("ID-A")
            'colId.FieldName = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") & "-ID-A"
            'colId.IsVisible = False
            'gvData.Columns.Add(colId)

            Dim colText As String = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy")

            Dim col As New GridViewDecimalColumn(colText)
            col.Name = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") & "-ETADESTINATION"
            col.FieldName = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") & "-ETADESTINATION"
            col.Width = 100
            col.ShowUpDownButtons = False
            gvData.Columns.Add(col)
            gvData.Columns(Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") & "-ETADESTINATION").FormatString = "{0:N0}"

        Next

        Dim labelColumn As New GridViewTextBoxColumn("ETD FEAP" & vbCrLf & "ETD Manila" & vbCrLf & "ETA Destination")
        labelColumn.FieldName = "labelColumn"
        labelColumn.Width = 150
        gvData.Columns.Add(labelColumn)

        Dim weekly As DataTable = Slipknot.dbSelectManual("SELECT fldETDFEAP, fldETDManila, fldETACustomer FROM tblPPDSW WHERE fldParId = '" & txtId.Text & "' GROUP BY fldETDFEAP ORDER BY fldETDFEAP")

        For Each row As DataRow In weekly.Rows

            Dim etdFeap As Date = Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MM/dd/yyyy")
            Dim etdManila As Date = Convert.ToDateTime(row.Item("fldETDManila")).ToString("MM/dd/yyyy")
            Dim etaDestination As Date = Convert.ToDateTime(row.Item("fldETACustomer")).ToString("MM/dd/yyyy")

            'Dim colId As New GridViewTextBoxColumn("ID-B")
            'colId.FieldName = Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MM/dd/yyyy") & "-ID-B"
            'colId.IsVisible = False
            'gvData.Columns.Add(colId)

            Dim colText As String = etdFeap & vbCrLf & etdManila & vbCrLf & etaDestination

            Dim col As New GridViewDecimalColumn(colText)
            col.Name = Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MM/dd/yyyy") & "-Weekly"
            col.FieldName = Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MM/dd/yyyy") & "-Weekly"
            col.Width = 100
            gvData.Columns.Add(col)
            gvData.Columns(Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MM/dd/yyyy") & "-Weekly").FormatString = "{0:N0}"

        Next

        Dim blankCol1 As New GridViewTextBoxColumn("......")
        blankCol1.FieldName = "blankCol1"
        blankCol1.Width = 150
        gvData.Columns.Add(blankCol1)

        Dim dtEtdFeap As DataTable = Slipknot.dbSelectManual("SELECT fldDate FROM tblPPDSETDFEAP WHERE fldParId = '" & txtId.Text & "' GROUP BY fldDate ORDER BY fldDate")

        For Each row As DataRow In dtEtdFeap.Rows

            'Dim colId As New GridViewTextBoxColumn("ID-C")
            'colId.FieldName = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") & "-ID-C"
            'colId.IsVisible = False
            'gvData.Columns.Add(colId)

            Dim colText As String = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy")

            Dim col As New GridViewDecimalColumn(colText)
            col.Name = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") & "-ETDFEAP"
            col.FieldName = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") & "-ETDFEAP"
            col.Width = 100
            gvData.Columns.Add(col)
            gvData.Columns(Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") & "-ETDFEAP").FormatString = "{0:N0}"

        Next

        Dim blankCol2 As New GridViewTextBoxColumn("......")
        blankCol2.FieldName = "blankCol2"
        blankCol2.Width = 150
        gvData.Columns.Add(blankCol2)

        Dim dtETDManila As DataTable = Slipknot.dbSelectManual("SELECT fldDate FROM tblPPDSETDM WHERE fldParId = '" & txtId.Text & "' GROUP BY fldDate ORDER BY fldDate")

        For Each row As DataRow In dtETDManila.Rows

            'Dim colId As New GridViewTextBoxColumn("ID-D")
            'colId.FieldName = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") & "-ID-D"
            'colId.IsVisible = False
            'gvData.Columns.Add(colId)

            Dim colText As String = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy")

            Dim col As New GridViewDecimalColumn(colText)
            col.FieldName = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") & "-ETDManila"
            col.Width = 100
            gvData.Columns.Add(col)
            gvData.Columns(Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") & "-ETDManila").FormatString = "{0:N0}"

        Next

        Dim blankCol3 As New GridViewTextBoxColumn("......")
        blankCol3.FieldName = "blankCol3"
        blankCol3.Width = 150
        gvData.Columns.Add(blankCol3)

        For Each row As DataRow In dtETDManila.Rows

            Dim colText As String = Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy")

            'Dim colId As New GridViewTextBoxColumn("ID-E")
            'colId.FieldName = colText & "-ID-E"
            'colId.IsVisible = False
            'gvData.Columns.Add(colId)

            Dim Transit As New GridViewDecimalColumn("In-Transit")
            Transit.FieldName = colText & "~inTransit"
            Transit.Width = 100
            gvData.Columns.Add(Transit)
            gvData.Columns(colText & "~inTransit").FormatString = "{0:N0}"

            Dim col As New GridViewDecimalColumn(colText)
            col.FieldName = colText & "~inTransitBudget"
            col.Width = 100
            gvData.Columns.Add(col)
            gvData.Columns(colText & "~inTransitBudget").FormatString = "{0:N0}"

        Next

        Dim blankCol4 As New GridViewTextBoxColumn("......")
        blankCol4.FieldName = "blankCol4"
        blankCol4.Width = 150
        gvData.Columns.Add(blankCol4)

        'LOADING VALUES

        Dim id As String = String.Empty
        Dim itemCode As String = String.Empty
        Dim itemPerBox As Decimal = 0
        Dim qtyPerBox As Decimal = 0
        Dim partName As String = String.Empty
        Dim modelName As String = String.Empty

        Dim dt As DataTable = Nothing

        'dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldItemPerBox, fldQtyPerBox FROM tblPPDSETA WHERE fldParId = '" & txtId.Text & "' GROUP BY fldItemCode ORDER BY fldItemCode")
        dt = Slipknot.dbSelectManual("SELECT 
                                      T0.fldId, 
                                      T0.fldItemCode, 
                                      T0.fldItemPerBox, 
                                      T0.fldQtyPerBox,
                                      T1.fldPartName,
                                      (SELECT fldModelName FROM tblModelList WHERE fldCode = T2.fldModel) AS model
                                      FROM 
                                      tblPPDSETA T0 
                                      LEFT JOIN tblItemMasterData T1 ON T0.fldItemCode = T1.fldItemCode
                                      LEFT JOIN tblItemPerModel T2 ON T0.fldItemCode = T2.fldItemCode
                                      WHERE 
                                      T0.fldParId = '" & txtId.Text & "' GROUP BY T0.fldItemCode")

        For Each row As DataRow In dt.Rows

            id = Convert.ToInt32(row.Item("fldId"))
            itemCode = Convert.ToString(row.Item("fldItemCode"))
            itemPerBox = Convert.ToDecimal(row.Item("fldItemPerBox"))
            qtyPerBox = Convert.ToDecimal(row.Item("fldQtyPerBox"))
            partName = Convert.ToString(row.Item("fldPartName")).ToUpper
            modelName = Convert.ToString(row.Item("model")).ToUpper

            gvData.Rows.Add(id, itemCode, partName, modelName, itemPerBox, qtyPerBox)

        Next

        'dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldDate, fldValue, fldRow, fldCol FROM tblPPDSETA WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode, fldDate")
        dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldDate, fldValue, fldRow, fldCol FROM tblPPDSETA WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode")

        For Each row As DataRow In dt.Rows

            gvData.Rows(row.Item("fldRow")).Cells(row.Item("fldCol") + 1).Value = row.Item("fldValue")

        Next

        'dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldETDFEAP, fldETDManila, fldETACustomer, fldValue, fldRow, fldCol FROM tblPPDSW WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode, fldETDFEAP")
        dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldETDFEAP, fldETDManila, fldETACustomer, fldValue, fldRow, fldCol FROM tblPPDSW WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode")

        For Each row As DataRow In dt.Rows

            gvData.Rows(row.Item("fldRow")).Cells(row.Item("fldCol") + 1).Value = row.Item("fldValue")

        Next

        'dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldValue, fldDate, fldRow, fldCol FROM tblPPDSETDFEAP WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode, fldDate")
        dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldValue, fldDate, fldRow, fldCol FROM tblPPDSETDFEAP WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode")

        For Each row As DataRow In dt.Rows

            gvData.Rows(row.Item("fldRow")).Cells(row.Item("fldCol") + 1).Value = row.Item("fldValue")

        Next

        'dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldValue, fldDate, fldRow, fldCol FROM tblPPDSETDM WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode, fldDate")
        dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldValue, fldDate, fldRow, fldCol FROM tblPPDSETDM WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode")

        For Each row As DataRow In dt.Rows

            gvData.Rows(row.Item("fldRow")).Cells(row.Item("fldCol") + 1).Value = row.Item("fldValue")

        Next

        'dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldValueInTransit, fldValueSales, fldDate, fldRow, fldCol FROM tblPPDSIT WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode, fldDate")
        dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldValueInTransit, fldValueSales, fldDate, fldRow, fldCol FROM tblPPDSIT WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode")

        For Each row As DataRow In dt.Rows

            gvData.Rows(row.Item("fldRow")).Cells(row.Item("fldCol") + 1).Value = row.Item("fldValueInTransit")
            gvData.Rows(row.Item("fldRow")).Cells(row.Item("fldCol") + 2).Value = row.Item("fldValueSales")

            'If gvData.Rows(row.Item("fldRow")).Cells(row.Item("fldCol") + 1).ColumnInfo.HeaderText.Contains("Transit") Then

            '    gvData.Rows(row.Item("fldRow")).Cells(row.Item("fldCol") + 1).Value = row.Item("fldValueInTransit")

            'Else

            '    gvData.Rows(row.Item("fldRow")).Cells(row.Item("fldCol") + 1).Value = row.Item("fldValueSales")

            'End If

        Next

        'For i As Integer = 4 To gvData.Columns("labelColumn").Index - 1

        '    Dim headerText As String = gvData.Columns(i).HeaderText

        '    If headerText.Contains("ID-A") Then

        '        For ii As Integer = 0 To gvData.Rows.Count - 1

        '            For Each row As DataRow In dt.Rows

        '                If gvData.Columns(i).FieldName.Contains(Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy")) And Convert.ToString(row.Item("fldItemCode")) = Convert.ToString(gvData.Rows(ii).Cells(1).Value) Then

        '                    gvData.Rows(ii).Cells(i).Value = Convert.ToInt32(row.Item("fldId"))

        '                End If

        '            Next

        '        Next

        '    Else

        '        For ii As Integer = 0 To gvData.Rows.Count - 1

        '            For Each row As DataRow In dt.Rows

        '                If Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") = headerText And Convert.ToString(row.Item("fldItemCode")) = Convert.ToString(gvData.Rows(ii).Cells(1).Value) Then

        '                    gvData.Rows(ii).Cells(i).Value = Convert.ToDecimal(row.Item("fldValue"))

        '                End If

        '            Next

        '        Next

        '    End If

        'Next

        'dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldETDFEAP, fldETDManila, fldETACustomer, fldValue FROM tblPPDSW WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode, fldETDFEAP")

        'For i As Integer = gvData.Columns("labelColumn").Index + 1 To gvData.Columns("blankCol1").Index - 1

        '    Dim headerText As String = gvData.Columns(i).HeaderText

        '    If headerText.Contains("ID-B") Then

        '        For ii As Integer = 0 To gvData.Rows.Count - 1

        '            For Each row As DataRow In dt.Rows

        '                If gvData.Columns(i).FieldName.Contains(Convert.ToDateTime(row.Item("fldETDFEAP")).ToString("MM/dd/yyyy")) And Convert.ToString(row.Item("fldItemCode")) = Convert.ToString(gvData.Rows(ii).Cells(1).Value) Then

        '                    gvData.Rows(ii).Cells(i).Value = Convert.ToInt32(row.Item("fldId"))

        '                End If

        '            Next

        '        Next

        '    Else

        '        Dim splitHeader() As String = gvData.Columns(i).HeaderText.Split({vbCrLf}, StringSplitOptions.None)
        '        Dim etdFeap As Date = Convert.ToDateTime(splitHeader(0))
        '        Dim etdManila As Date = Convert.ToDateTime(splitHeader(1))
        '        Dim etaCustomer As Date = Convert.ToDateTime(splitHeader(2))

        '        For ii As Integer = 0 To gvData.Rows.Count - 1

        '            For Each row As DataRow In dt.Rows

        '                If Convert.ToDateTime(row.Item("fldETDFEAP")) = etdFeap And Convert.ToDateTime(row.Item("fldETDManila")) = etdManila And Convert.ToDateTime(row.Item("fldETACustomer")) = etaCustomer And Convert.ToString(row.Item("fldItemCode")) = Convert.ToString(gvData.Rows(ii).Cells(1).Value) Then

        '                    gvData.Rows(ii).Cells(i).Value = Convert.ToDecimal(row.Item("fldValue"))

        '                End If

        '            Next

        '        Next

        '    End If


        'Next

        'dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldValue, fldDate FROM tblPPDSETDFEAP WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode, fldDate")

        'For i As Integer = gvData.Columns("blankCol1").Index + 1 To gvData.Columns("blankCol2").Index - 1

        '    Dim headerText As String = gvData.Columns(i).HeaderText

        '    If headerText.Contains("ID-C") Then

        '        For ii As Integer = 0 To gvData.Rows.Count - 1

        '            For Each row As DataRow In dt.Rows

        '                If gvData.Columns(i).FieldName.Contains(Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy")) And Convert.ToString(row.Item("fldItemCode")) = Convert.ToString(gvData.Rows(ii).Cells(1).Value) Then

        '                    gvData.Rows(ii).Cells(i).Value = Convert.ToInt32(row.Item("fldId"))

        '                End If

        '            Next

        '        Next

        '    Else

        '        For ii As Integer = 0 To gvData.Rows.Count - 1

        '            For Each row As DataRow In dt.Rows

        '                If Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") = headerText And Convert.ToString(row.Item("fldItemCode")) = Convert.ToString(gvData.Rows(ii).Cells(1).Value) Then

        '                    gvData.Rows(ii).Cells(i).Value = Convert.ToDecimal(row.Item("fldValue"))

        '                End If

        '            Next

        '        Next

        '    End If

        'Next

        'dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldValue, fldDate FROM tblPPDSETDM WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode, fldDate")

        'For i As Integer = gvData.Columns("blankCol2").Index + 1 To gvData.Columns("blankCol3").Index - 1

        '    Dim headerText As String = gvData.Columns(i).HeaderText

        '    If headerText.Contains("ID-D") Then

        '        For ii As Integer = 0 To gvData.Rows.Count - 1

        '            For Each row As DataRow In dt.Rows

        '                If gvData.Columns(i).FieldName.Contains(Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy")) And Convert.ToString(row.Item("fldItemCode")) = Convert.ToString(gvData.Rows(ii).Cells(1).Value) Then

        '                    gvData.Rows(ii).Cells(i).Value = Convert.ToInt32(row.Item("fldId"))

        '                End If

        '            Next

        '        Next

        '    Else

        '        For ii As Integer = 0 To gvData.Rows.Count - 1

        '            For Each row As DataRow In dt.Rows

        '                If Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") = headerText And Convert.ToString(row.Item("fldItemCode")) = Convert.ToString(gvData.Rows(ii).Cells(1).Value) Then

        '                    gvData.Rows(ii).Cells(i).Value = Convert.ToDecimal(row.Item("fldValue"))

        '                End If

        '            Next

        '        Next

        '    End If

        'Next

        'dt = Slipknot.dbSelectManual("SELECT fldId, fldItemCode, fldValueInTransit, fldValueSales, fldDate FROM tblPPDSIT WHERE fldParId = '" & txtId.Text & "' ORDER BY fldItemCode, fldDate")

        'For i As Integer = gvData.Columns("blankCol3").Index + 1 To gvData.Columns("blankCol4").Index - 1

        '    Dim headerText As String = gvData.Columns(i).HeaderText

        '    If headerText.Contains("ID-E") Then

        '        For ii As Integer = 0 To gvData.Rows.Count - 1

        '            For Each row As DataRow In dt.Rows

        '                If gvData.Columns(i).FieldName.Contains(Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy")) And Convert.ToString(row.Item("fldItemCode")) = Convert.ToString(gvData.Rows(ii).Cells(1).Value) Then

        '                    gvData.Rows(ii).Cells(i).Value = Convert.ToInt32(row.Item("fldId"))

        '                End If

        '            Next

        '        Next

        '    ElseIf headerText.Contains("Transit") Then

        '        For ii As Integer = 0 To gvData.Rows.Count - 1

        '            For Each row As DataRow In dt.Rows

        '                If gvData.Columns(i).FieldName.Contains(Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy")) And Convert.ToString(row.Item("fldItemCode")) = Convert.ToString(gvData.Rows(ii).Cells(1).Value) Then

        '                    gvData.Rows(ii).Cells(i).Value = Convert.ToDecimal(row.Item("fldValueInTransit"))

        '                End If

        '            Next

        '        Next

        '    Else

        '        For ii As Integer = 0 To gvData.Rows.Count - 1

        '            For Each row As DataRow In dt.Rows

        '                If Convert.ToDateTime(row.Item("fldDate")).ToString("MMMM-yyyy") = headerText And Convert.ToString(row.Item("fldItemCode")) = Convert.ToString(gvData.Rows(ii).Cells(1).Value) Then

        '                    gvData.Rows(ii).Cells(i).Value = Convert.ToDecimal(row.Item("fldValueSales"))

        '                End If

        '            Next

        '        Next

        '    End If

        'Next

    End Sub

    'Private Sub changeValue()

    '    For i As Integer = gvData.Columns("blankCol1").Index + 1 To gvData.Columns("blankCol2").Index - 1

    '        Dim etdFeapHeaderText As String = gvData.Columns(i).HeaderText

    '        For ii As Integer = 0 To gvData.Rows.Count - 1

    '            For iii As Integer = gvData.Columns("labelColumn").Index + 1 To gvData.Columns("blankCol1").Index - 1

    '                Dim colTextETDFEAP() As String = gvData.Columns(iii).HeaderText.Split({vbCrLf}, StringSplitOptions.None)

    '                Dim etdFeapWeekly As String = Convert.ToDateTime(colTextETDFEAP(0)).ToString("MMMM-yyyy")

    '                If etdFeapHeaderText = etdFeapWeekly Then
    '                    totalETDFEAP = totalETDFEAP + Convert.ToDecimal(gvData.Rows(ii).Cells(iii).Value)
    '                End If

    '            Next

    '            gvData.Rows(ii).Cells(i).Value = totalETDFEAP
    '            totalETDFEAP = 0

    '        Next

    '    Next

    'End Sub

    Private Sub frmAddDemandSource_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        If txtId.Text <> String.Empty Then
            loadColumn()
        End If

    End Sub

    Private Sub cbbExport_Click(sender As Object, e As EventArgs) Handles cbbExport.Click

        If gvData.ChildRows.Count > 0 Then

            Dim spreadStreamExport As New GridViewSpreadStreamExport(Me.gvData)
            spreadStreamExport.ExportVisualSettings = True
            spreadStreamExport.HiddenColumnOption = HiddenOption.DoNotExport
            spreadStreamExport.HiddenRowOption = HiddenOption.DoNotExport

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

    Private Function isColumnAdded(ByVal colName As String, ByVal tempTable As DataTable) As Boolean

        For Each col As DataColumn In tempTable.Columns

            If colName = col.ColumnName Then
                Return True

                Exit Function
            End If

        Next

        Return False
        Exit Function

    End Function

    Private Function isColAddedToGrid(ByVal colName As String) As Boolean

        For i As Integer = 0 To gvData.Columns.Count - 1

            If colName = Convert.ToString(gvData.Columns(i).FieldName) Then

                Return True
                Exit Function
            End If

        Next

        Return False
        Exit Function
    End Function

End Class
