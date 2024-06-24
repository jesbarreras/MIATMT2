Public Class FrmProdOutPutNewLineForLotCopy

    Private employeeLeader As EmployeeLoader
    Private forMessage As MsgBoxInfo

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


    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        forDropList()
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

            forMessage.GetSuccessMsg("Copied")
            Me.Close()
        Else
            forMessage.GetErrorMsg("Please fill the data needed")
        End If
    End Sub

    Private Sub mcbTo_KeyDown(sender As Object, e As KeyEventArgs) Handles mcbTo.KeyDown, mcbFrom.KeyDown, btnOk.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
End Class
