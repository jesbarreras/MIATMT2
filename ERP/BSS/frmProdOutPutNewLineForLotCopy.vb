Imports System.ComponentModel
Imports Telerik.Pivot.Core.Totals
Imports Telerik.WinControls

Public Class FrmProdOutPutNewLineForLotCopy

    Private employeeLeader As EmployeeLoader
    Private forMessage As MsgBoxInfo
    Private copyFromValue As Integer
    Private copyToValue As Integer
    Private totalRows As Integer

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()
        employeeLeader = New EmployeeLoader
        forMessage = New MsgBoxInfo

        Slipknot.addParameter("parID", ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Dim dtlist As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineTimeStock")

        Slipknot.addParameter("parID", ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Dim dtlist2 As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineTimeStock")

        employeeLeader.LoadMultiColumnComboBox(mcbFrom, dtlist, "fldTime", "COUNT", 350, True, "TIME", "COUNT")
        employeeLeader.LoadMultiColumnComboBox(mcbTo, dtlist2, "fldTime", "COUNT", 350, True, "TIME", "COUNT")

        bwCopy.WorkerReportsProgress = True
        bwCopy.WorkerSupportsCancellation = True

        rpbLotCopy.Text = ""


    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        If bwCopy.IsBusy Then
            RadMessageBox.Show("Copy Lot is ongoing!", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Return
        End If

        ' Validate
        If String.IsNullOrWhiteSpace(mcbTo.Text) OrElse String.IsNullOrWhiteSpace(mcbFrom.Text) Then
            forMessage.GetErrorMsg("Please fill the data needed")
            Return
        End If

        ' Store values
        copyFromValue = mcbFrom.SelectedValue
        copyToValue = mcbTo.SelectedValue
        totalRows = copyToValue - copyFromValue + 1

        ' Disable UI
        btnOk.Enabled = False
        mcbFrom.Enabled = False
        mcbTo.Enabled = False

        ' Show progress (if you have a progress bar)
        'ProgressBar1.Visible = True
        'ProgressBar1.Value = 0

        bwCopy.RunWorkerAsync()

    End Sub

    Private Sub forDropList()

        If mcbTo.Text <> "" And mcbFrom.Text <> "" Then

            Slipknot.addParameter("parID", ProdOutputId)
            Slipknot.addParameter("parHourlyType", HourlyStatType)
            Dim dtlist As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineTimeStock")

            Dim start As Integer = mcbFrom.SelectedValue

            For i As Integer = 0 To FrmProdAllLotNo.gvData.Rows.Count - 1

                If start <= mcbTo.SelectedValue Then

                    If i + 1 = start Then

                        Dim LinqTime = (From T1 In dtlist.AsEnumerable
                                        Where T1("COUNT") = start
                                        Select New With {
                                                .fldId = T1("fldId"),
                                                .COUNT = T1("COUNT")
                                                }).ToList

                        If Not IsDBNull(FrmProdAllLotNo.gvData.Rows(i).Cells("fldId").Value) Then

                            Slipknot.addParameter("parStockId", CopyLotId)
                            Slipknot.addParameter("parId", ProdOutputId)
                            Slipknot.addParameter("parHourlyType", HourlyStatType)
                            Dim dtLot As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineLot")

                            Dim LinqColumn = (From T1 In dtLot.AsEnumerable
                                              Select New With {
                                                .fldColumnId = T1("fldColumnId")
                                                }).ToList


                            For j As Integer = 0 To LinqColumn.Count - 1

                                Dim LinqLot = (From T1 In dtLot.AsEnumerable
                                               Where T1("fldColumnId") = LinqColumn.Item(j).fldColumnId.ToString
                                               Select New With {
                                                .fldLot = T1("fldLot")
                                                }).ToList
                                Slipknot.addParameter("parColumnId", LinqColumn.Item(j).fldColumnId.ToString)
                                Slipknot.addParameter("parStockId", LinqTime.Item(0).fldId.ToString)
                                Slipknot.addParameter("parLot", LinqLot.Item(0).fldLot.ToString)
                                Slipknot.dbAED("SP_UpdateProdNewLineLot")

                            Next
                        End If
                        start = start + 1
                    End If
                End If
            Next


        Else
            forMessage.GetErrorMsg("Please fill the data needed")
        End If
    End Sub

    Private Sub forDropList2()

        If mcbTo.Text <> "" And mcbFrom.Text <> "" Then

            Slipknot.addParameter("parID", ProdOutputId)
            Slipknot.addParameter("parHourlyType", HourlyStatType)
            Dim dtlist As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineTimeStock")

            Dim start As Integer = mcbFrom.SelectedValue

            For i As Integer = 0 To FrmProdAllLotNo.gvData.Rows.Count - 1

                If start <= mcbTo.SelectedValue Then

                    If i + 1 = start Then

                        Dim LinqTime = (From T1 In dtlist.AsEnumerable
                                        Where T1("COUNT") = start
                                        Select New With {
                                                .fldId = T1("fldId"),
                                                .COUNT = T1("COUNT")
                                                }).ToList

                        If Not IsDBNull(FrmProdAllLotNo.gvData.Rows(i).Cells("fldId").Value) Then

                            Slipknot.addParameter("parStockId", CopyLotId)
                            Slipknot.addParameter("parId", ProdOutputId)
                            Slipknot.addParameter("parHourlyType", HourlyStatType)
                            Dim dtLot As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineLot")


                            For j As Integer = 0 To dtLot.Rows.Count - 1

                                Dim LinqLot = (From T1 In dtLot.AsEnumerable
                                               Where T1("fldColumnId") = dtLot.Rows(j).Item("fldColumnId").ToString
                                               Select New With {
                                                .fldLot = T1("fldLot"),
                                                .fldId = T1("fldId")
                                                }).ToList
                                Slipknot.addParameter("parColumnId", dtLot.Rows(j).Item("fldColumnId").ToString)
                                Slipknot.addParameter("parStockId", LinqTime.Item(0).fldId.ToString)
                                Slipknot.addParameter("parLot", LinqLot.Item(0).fldLot.ToString)
                                Slipknot.dbAED("SP_UpdateProdNewLineLot")

                            Next
                        End If
                        start = start + 1
                    End If
                End If
            Next
        End If
    End Sub



    Private Sub mcbTo_KeyDown(sender As Object, e As KeyEventArgs) Handles mcbTo.KeyDown, mcbFrom.KeyDown, btnOk.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub bwCopy_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwCopy.DoWork
        Dim worker As BackgroundWorker = DirectCast(sender, BackgroundWorker)


        Try
            Slipknot.addParameter("parID", ProdOutputId)
            Slipknot.addParameter("parHourlyType", HourlyStatType)

            Dim dtlist As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineTimeStock")

            Dim processedRows As Integer = 0

            For start As Integer = copyFromValue To copyToValue

                Dim LinqTime = (From T1 In dtlist.AsEnumerable
                                Where T1("COUNT") = start
                                Select T1).ToList()

                If LinqTime.Count > 0 Then

                    Slipknot.addParameter("parStockId", CopyLotId)
                    Slipknot.addParameter("parId", ProdOutputId)
                    Slipknot.addParameter("parHourlyType", HourlyStatType)

                    Dim dtLot As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineLot")

                    For j As Integer = 0 To dtLot.Rows.Count - 1

                        Dim columnId = dtLot.Rows(j)("fldColumnId").ToString()

                        Dim LinqLot = (From T1 In dtLot.AsEnumerable
                                       Where T1("fldColumnId").ToString = columnId
                                       Select T1).FirstOrDefault()

                        If LinqLot IsNot Nothing Then
                            Slipknot.addParameter("parColumnId", columnId)
                            Slipknot.addParameter("parStockId", LinqTime(0)("fldId").ToString())
                            Slipknot.addParameter("parLot", LinqLot("fldLot").ToString())

                            Slipknot.dbAED("SP_UpdateProdNewLineLot")

                        End If

                    Next

                End If

                processedRows += 1

                Dim percent As Integer = CInt((processedRows * 100) / totalRows)
                worker.ReportProgress(percent, $"Processing {processedRows}/{totalRows}")

            Next

            e.Result = True


        Catch ex As Exception
            e.Result = ex
        End Try
    End Sub

    Private Sub bwCopy_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwCopy.RunWorkerCompleted
        btnOk.Enabled = True
        mcbFrom.Enabled = True
        mcbTo.Enabled = True

        If e.Error IsNot Nothing Then
            forMessage.GetErrorMsg("Error: " & e.Error.Message)
            Return
        End If

        ' Check result
        If TypeOf e.Result Is Exception Then
            Dim ex As Exception = DirectCast(e.Result, Exception)
            forMessage.GetErrorMsg("Error: " & ex.Message)
        ElseIf e.Result IsNot Nothing AndAlso CBool(e.Result) Then
            forMessage.GetSuccessMsg("Copied successfully")
            Me.Close()
        Else
            forMessage.GetErrorMsg("Copy operation failed")
        End If

        rpbLotCopy.Text = "COPIED SUCCESSFULLY!"
    End Sub

    Private Sub bwCopy_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwCopy.ProgressChanged
        rpbLotCopy.Value1 = e.ProgressPercentage
        rpbLotCopy.Text = e.ProgressPercentage.ToString + "%"
    End Sub
End Class
