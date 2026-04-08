Imports System.Text.RegularExpressions
Imports Telerik.WinControls.UI

Public Class ForProdOutBSS
    Public dt As DataTable
    Public Sub ReloadTable(ByVal HourType As String, ByVal rgv As RadGridView, ByVal index As Integer,
                           ByVal query As String)
        Slipknot.addParameter("parID", globalVariables.ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourType)
        rgv.DataSource = Slipknot.dbSelect(query)
        'MessageBox.Show(index.ToString)
        rgv.CurrentRow = rgv.Rows(index)
    End Sub

    Public Sub LoadStock(ByVal rgv As RadGridView, ByVal rgv2 As RadGridView)
        Slipknot.addParameter("parID", rgv.CurrentRow.Cells("fldTmtHourlyId").Value)
        rgv2.DataSource = Slipknot.dbSelect("SP_SelectHourlyStock")
    End Sub
    Public Sub countOverTime(ByVal rlOvertimeCount As RadLabel)
        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        dt = Slipknot.dbSelect("SP_SelectProdOvertimeCount")
        rlOvertimeCount.Text = dt.Rows(0).Item("countme")
    End Sub

    Public Sub loaddll(ByVal dropDownList As RadDropDownList, ByVal con As Integer)
        dropDownList.Items.Clear()
        Dim TlQualify As String() = New String() {"Qualified", "Transferred", "Trainee"}
        Dim fourM As String() = New String() {"", "Man", "Machine", "Material", "Others"}
        dropDownList.Items.AddRange(If(con = 0, fourM, TlQualify))
    End Sub
    Public Sub addStat(ByVal txtActual As RadTextBox, ByVal rgv As RadGridView, ByVal checkby As String,
                       ByVal barcode As String, ByVal remarks As String, ByVal stock As String)
        If txtActual.Text <> "" Then

            If txtActual.Text >= PreviousValue Then

                Slipknot.addParameter("parID", rgv.CurrentRow.Cells("fldTmtHourlyId").Value)
                Slipknot.addParameter("parActual", txtActual.Text)
                Slipknot.addParameter("parHourlyType", HourlyStatType)
                Slipknot.addParameter("parCheckedBy", checkby.ToUpper)
                Slipknot.addParameter("parBarcode", barcode)
                Slipknot.addParameter("parRemarks", remarks.ToUpper)
                Slipknot.addParameter("parStockNum", stock.ToUpper)
                Slipknot.dbAED("SP_UpdateProdOutputHourlyStat")

                txtActual.Text = ""


                rgv.CurrentRow = If(rgv.Rows.Count - 1 < rgv.CurrentRow.Index + 1, rgv.Rows(0), rgv.Rows(rgv.CurrentRow.Index + 1))
                ReloadTable(HourlyStatType, rgv, rgv.CurrentRow.Index, "SP_SelectProdOutputHourlyStat")
                txtActual.Select()

            End If

        End If


    End Sub

    Public Sub HourlyEdit(ByVal txtActual As RadTextBox, ByVal ddlCheckedBy As RadDropDownList, ByVal txtRemarks As RadTextBox,
                          ByVal txtBarcode As String, ByVal txtStockNumber As RadTextBox)
        If txtActual.Text <> "" Then

            Slipknot.addParameter("parID", hourlyId)
            Slipknot.addParameter("parActual", txtActual.Text)
            Slipknot.addParameter("parHourlyType", HourlyStatType)
            Slipknot.addParameter("parCheckedBy", ddlCheckedBy.Text.ToUpper)
            Slipknot.addParameter("parBarcode", txtBarcode)
            Slipknot.addParameter("parRemarks", txtRemarks.Text)
            Slipknot.addParameter("parStockNum", txtStockNumber.Text)
            Slipknot.dbAED("SP_UpdateProdOutputHourlyStat")

            Slipknot.addParameter("parStockId", StockId)
            Slipknot.addParameter("parStockNum", txtStockNumber.Text)
            Slipknot.dbAED("SP_UpdateProdOutputStock")
        End If
    End Sub

    Public Sub ReloadNewPlan(ByVal rgv As RadGridView)

        For i As Integer = 0 To rgv.Rows.Count - 1

            'Slipknot.addParameter("parID", i + 1)
            'Slipknot.addParameter("parHourlyID", rgv.Rows(i).Cells("fldTmtHourlyId").Value)
            'Slipknot.dbAED("SP_UpdateProdNewPlan")

            Slipknot.addParameter("parHourlyID", rgv.Rows(i).Cells("fldTmtHourlyId").Value)
            Slipknot.dbAED("SP_UpdateProdDeviation")

        Next

        ReloadTable(HourlyStatType, rgv, rgv.CurrentRow.Index, "SP_SelectProdOutputHourlyStat")

    End Sub

    Public Function GetValueOrDefault(dataRow As DataTable, columnName As String, defaultValue As Object) As String
        Return If(Not IsDBNull(dataRow.Rows(0).Item(columnName)), dataRow.Rows(0).Item(columnName), defaultValue)
    End Function
End Class

Public Class GetRgvData
    Public Property GridView As RadGridView

    Public Sub New(rgv As RadGridView)
        Me.GridView = rgv
    End Sub

    Public Function getRgvRow(ByVal currentRow As String) As String
        If IsDBNull(GridView.CurrentRow.Cells(currentRow).Value) Then
            Return ""
        Else
            Return GridView.CurrentRow.Cells(currentRow).Value
        End If
    End Function

End Class

Public Class ForOverTime

    Private forMessage As New MsgBoxInfo
    Private ForBSS As New ForProdOutBSS

    Function deleteOverTime(ByVal getValue As String, ByVal rowCount As Integer) As Integer

        If forMessage.GetConfirmMsg("delete Over Time") = DialogResult.Yes Then

            Slipknot.addParameter("parId", ProdOutputId)
            Slipknot.addParameter("parHourlyType", HourlyStatType)
            Slipknot.addParameter("parType", getValue)
            Slipknot.dbAED("SP_DeleteOverTime")

            Slipknot.addParameter("parID", ProdOutputId)
            Slipknot.addParameter("parHourlyType", HourlyStatType)
            Slipknot.dbAED("SP_UpdateProdTotalDefects2")

            Return If(getValue = "1", rowCount, rowCount - 1)
        End If

        Return rowCount

    End Function

    Function addOverTime(ByVal getValue As String, ByVal rowCount As Integer, ByVal rgv As RadGridView) As Integer

        If forMessage.GetConfirmMsg("add Over Time") = DialogResult.Yes Then

            Slipknot.addParameter("parshiftId", rgv.Rows(rowCount).Cells("fldSID").Value)
            Slipknot.addParameter("parId", ProdOutputId)
            Slipknot.addParameter("parHourlyStatType", HourlyStatType)
            Slipknot.addParameter("parOvertimeType", getValue)
            Slipknot.addParameter("parPlanId", rowCount)
            Slipknot.dbAED("SP_InsertProdOverTime")

            Return If(getValue = "3", rowCount, rowCount + 1)

            'need to call the rgvstat
        End If

        Return rowCount

    End Function


    Public Sub overTime(ByVal getValue As String, ByVal rowCount As Integer,
                        ByVal index As Integer, ByVal rgv As RadGridView,
                        ByVal con As String, ByVal rlOvertimeCount As RadLabel)

        rgv.CurrentRow = rgv.Rows(If(con = "add", addOverTime(getValue, rowCount, rgv), deleteOverTime(getValue, rowCount)))
        ForBSS.ReloadTable(HourlyStatType, rgv, index, "SP_SelectProdOutputHourlyStat")
        ForBSS.countOverTime(rlOvertimeCount)
    End Sub

End Class

Public Class InputEnabler
    Private ReadOnly grid As RadGridView
    Private ReadOnly txtActual As RadTextBox
    Private ReadOnly txtMagazine As RadTextBox
    Private ReadOnly ddlRemarks As Object
    Private ReadOnly ddlCheckedBy As RadDropDownList
    Private ReadOnly btnAdd As RadButton
    Private ReadOnly cbddbEdit As CommandBarDropDownButton

    Public Sub New(grid As RadGridView, txtActual As RadTextBox, txtMagazine As RadTextBox,
                   ddlRemarks As Object, ddlCheckedBy As RadDropDownList, btnAdd As RadButton,
                   cbddbEdit As CommandBarDropDownButton)

        Me.grid = grid
        Me.txtActual = txtActual
        Me.txtMagazine = txtMagazine
        Me.ddlRemarks = ddlRemarks
        Me.ddlCheckedBy = ddlCheckedBy
        Me.btnAdd = btnAdd
        Me.cbddbEdit = cbddbEdit
    End Sub
    Public Sub EnableInputs()
        If Not IsDBNull(grid.CurrentRow.Cells("fldActual").Value) Then
            SetInputState(False, True)
        Else
            SetInputState(True, False)
        End If
    End Sub

    Private Sub SetInputState(enabled As Boolean, enabled2 As Boolean)
        txtActual.Enabled = enabled
        txtMagazine.Enabled = enabled
        ddlRemarks.Enabled = enabled
        ddlCheckedBy.Enabled = enabled
        btnAdd.Enabled = enabled
        cbddbEdit.Enabled = enabled2

    End Sub
End Class

Public Class forAutoStock

    Private txtMagStock, txtActual As RadTextBox
    Dim previousRow As Integer
    Private fld As String

    Public Sub New(txtMagazine As RadTextBox, txtActual As RadTextBox)
        Me.txtMagStock = txtMagazine
        Me.txtActual = txtActual
    End Sub

    Public Sub GetPreviousActual(ByVal rgv As RadGridView, ByVal fld As String)
        previousRow = rgv.CurrentRow.Index - 1
        If previousRow < 0 OrElse IsDBNull(rgv.Rows(previousRow).Cells("fldActual").Value) Then
            ProdBSS.previousAct = 0
            ProdBSS.PreviousStocks = "0"
        Else
            Slipknot.addParameter("parID", ProdOutputId)
            Slipknot.addParameter("parHourlyType", HourlyStatType)
            Dim magnum As DataTable = Slipknot.dbSelect("SP_SelectStockCountPerID")


            ProdBSS.previousAct = rgv.Rows(previousRow).Cells("fldActual").Value
            ProdBSS.PreviousStocks = If(rgv.Rows(previousRow).Cells(fld).Value = "",
                rgv.Rows(previousRow).Cells(fld).Value, magnum.Rows(0).Item(fld).ToString())

        End If
    End Sub

    Public Sub txtactualChanged(ByVal e As EventArgs, ByVal id As Integer, ByVal fld As String, ByVal con As String)
        If txtActual.Text.Length >= 0 And txtActual.Text.Length <= 4 Then
            If IsNumeric(txtActual.Text) Then
                If Convert.ToInt64(txtActual.Text) - ProdBSS.previousAct >= 0 Or ProdBSS.previousAct < Convert.ToInt64(txtActual.Text) Then
                    GetMagazineConcat(id, fld, con)
                Else
                    txtMagStock.Text = ""
                End If
            Else
                txtMagStock.Text = ""
            End If
        End If
    End Sub

    Public Sub GetMagazineConcat(ByVal id As Integer, ByVal fld As String, ByVal con As String)
        Slipknot.addParameter("parID", ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Dim stocknum As DataTable = Slipknot.dbSelect("SP_SelectStockCountPerID")

        Dim magazineValue As Integer = GetFirstNumericValue(If(con = "edit", PreviousStocks, stocknum.Rows(0).Item(fld).ToString()))

        If magazineValue >= 0 Then

            Slipknot.addParameter("parID", id)
            Slipknot.addParameter("parMagazineCount", If(con = "edit", magazineValue - 1, magazineValue))
            Dim getValue As DataTable = Slipknot.dbSelect("SP_SelectHourlyConcatMagazine1")

            Dim magazine As String = String.Format("{0}{1})", If(con = "edit", PreviousStocks, getValue.Rows(0).Item("Magazine")),
                                                   Convert.ToInt32(txtActual.Text) - ProdBSS.previousAct)
            txtMagStock.Text = magazine
        Else
            txtMagStock.Text = "0"
        End If
    End Sub

    Private Function GetFirstNumericValue(input As String) As Integer
        Dim numericValue As Integer = 0
        Dim match = Regex.Match(input, "\d+")
        If match.Success AndAlso Integer.TryParse(match.Value, numericValue) Then
            Return numericValue
        Else
            Return 0
        End If
    End Function

End Class

Public Class BoxNumberCalculator
    Private Function GetLastBoxInfo(ByVal lastItem As String, ByRef boxCount As Integer, ByRef excess As Integer) As Boolean
        Dim startIndex As Integer = lastItem.IndexOf("(")
        If startIndex > 0 AndAlso lastItem.EndsWith(")") Then
            Dim numStr As String = lastItem.Substring(startIndex + 1, lastItem.Length - startIndex - 2)
            If Integer.TryParse(numStr, excess) AndAlso Integer.TryParse(lastItem.Substring(0, startIndex), boxCount) Then
                Return True
            End If
        End If
        Return False
    End Function

    Private Function GetBoxNumbers(ByVal startBox As Integer, ByVal numBoxes As Integer, ByVal extra As Integer, ByVal actual As Integer, ByVal value As Integer) As String
        Dim boxNum As String = ""
        Dim startBoxNum As String = ""

        For i As Integer = 1 To numBoxes
            Dim boxCount As Integer = startBox + i
            If boxNum = "" Then
                boxNum = $", {boxCount}"
            Else
                boxNum &= $", {boxCount}"
            End If
        Next
        If extra > 0 And startBox <> 0 Then
            boxNum &= $", {startBox + numBoxes + 1}({extra})"
        End If

        If (startBox = 0 And previousAct = 0) Then
            'If extra > 0 And actual > value Then
            '    startBoxNum = $", {startBox + numBoxes + 1}({extra})"
            'Else
            '    startBoxNum = $"{startBox + numBoxes + 1}({extra})"
            'End If
            startBoxNum = $", {startBox + numBoxes + 1}({extra})"
        End If

        Return boxNum + startBoxNum
    End Function

    Public Function CalculateBoxNumbers(ByVal actualValue As Integer, ByVal value As Integer) As String
        Dim actual, actual2 As Integer
        Dim myStock As String
        actual = actualValue - previousAct
        actual2 = actualValue
        If actualValue > 0 Then
            actualValue -= previousAct
            If actualValue <= 0 Then
                Return ""
            Else
                Dim boxNum As String = ""
                Dim boxCount As Integer = 0
                Dim excess As Integer = 0


                Dim strArr() As String = PreviousStocks.Split(",")

                If GetLastBoxInfo(strArr(strArr.Length - 1), boxCount, excess) Then
                    Dim diff As Integer = actualValue - (value - excess)
                    boxNum = If(previousAct = 0, $"{boxCount}({If(actual < value - excess, actual, value - excess)})", $"{boxCount}({If(actual < value - excess, actual, value - excess)})")
                    myStock = boxNum + GetBoxNumbers(boxCount, diff \ value, diff Mod value, actual2, value)
                    Return If(myStock.Length > 0 AndAlso myStock(0) = ",", myStock.Substring(1), myStock)
                Else
                    boxCount = Integer.Parse(If(strArr(strArr.Length - 1) = "", 0, strArr(strArr.Length - 1)))
                    myStock = GetBoxNumbers(boxCount, actualValue \ value, actualValue Mod value, actual2, value)
                    Return If(myStock.Length > 0 AndAlso myStock(0) = ",", myStock.Substring(1), myStock)
                End If
            End If
        Else
            Return ""
        End If
    End Function
End Class

Public Class EdiyHourly

    Private forStat, forStock As GetRgvData

    Private rgv, rgv2 As RadGridView

    Public Sub New(rgv As RadGridView, rgv2 As RadGridView)
        Me.rgv = rgv
        Me.rgv2 = rgv2
    End Sub

    Public Sub Edithourly()

        Dim cnt As Integer = 1

        forStat = New GetRgvData(rgv)
        forStock = New GetRgvData(rgv2)

        shiftId = forStat.getRgvRow("fldSID")
        shift2 = forStat.getRgvRow("fldShift")
        actuall = forStat.getRgvRow("fldActual")
        previousAct = If(rgv.CurrentRow.Index - 1 < 0, 0, If(IsDBNull(rgv.Rows(rgv.CurrentRow.Index - 1).Cells("fldActual").Value), 0, rgv.Rows(rgv.CurrentRow.Index - 1).Cells("fldActual").Value))
        checkby2 = forStat.getRgvRow("fldCheckedBy")
        remarks = forStat.getRgvRow("fldRemarks")
        hourlyId = forStat.getRgvRow("fldTmtHourlyId")
        While True
            If rgv.CurrentRow.Index - cnt < 0 Then
                PreviousStocks = If(HourlyStatType = "POST", 2000, 0)
                Exit While
            Else
                If rgv.Rows(If(rgv.CurrentRow.Index - cnt < 0, 0, rgv.CurrentRow.Index - cnt)).Cells("fldStockNum").Value.ToString = "" Then
                    cnt += 1
                Else
                    PreviousStocks = rgv.Rows(rgv.CurrentRow.Index - cnt).Cells("fldStockNum").Value
                    Exit While
                End If
            End If

        End While
        'PreviousStocks = If(rgv.CurrentRow.Index - cnt < 0, 0, rgv.Rows(rgv.CurrentRow.Index - cnt).Cells("fldStockNum").Value)
        CurrentStock = rgv.Rows(rgv.CurrentRow.Index).Cells("fldStockNum").Value
        StockId = forStock.getRgvRow("fldId")

    End Sub
End Class

Public Module ProdBSS
    Public previousAct As Integer
    Public actuall As Integer
    Public PreviousStocks As String
    Public CurrentStock As String
    Public StockId As String
    Public hourlyId As String
    Public remarks As String
    Public checkby2 As String
    Public shift2 As String
    Public shiftId As String
    Public barcode As String
    Public idReports As String
    Public flditemCode As String
End Module







