Public Class FrmProdNewLineBase
    Private Sub FrmProdNewLineBase_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.addParameter("parID", ProdOutputId)
        Dim dtData As DataTable = Slipknot.dbSelect("SP_SelectProdHourlyNeeded")

        Dim data As String
        For i As Integer = 0 To dtData.Rows.Count - 1

            If data = "" Then

                data = dtData.Rows(i).Item("fldHourlyStatType")

            Else
                data = String.Format("{0},{1}", data, dtData.Rows(i).Item("fldHourlyStatType"))

            End If


        Next

        spPCB.Controls.Clear()
        spUrethane.Controls.Clear()
        spOvenCuring.Controls.Clear()
        spXray.Controls.Clear()
        spMiddle.Controls.Clear()
        spPost.Controls.Clear()

        Dim dataSplit As String() = data.Split(",")

        If dataSplit.Contains("PCB") Then
            Dim pcb = New ucPCBPreperation()
            spPCB.Controls.Add(pcb)
            pcb.Dock = DockStyle.Fill
        End If

        If dataSplit.Contains("URETHANE") Then
            Dim urethane = New ucUrethane()
            spUrethane.Controls.Add(urethane)
            urethane.Dock = DockStyle.Fill
        End If

        If dataSplit.Contains("OVEN CURING") Then
            Dim ovencuring = New ucOvenCurring()
            spOvenCuring.Controls.Add(ovencuring)
            ovencuring.Dock = DockStyle.Fill
        End If

        If dataSplit.Contains("XRAY") Then
            Dim xray = New ucProdXray()
            spXray.Controls.Add(xray)
            xray.Dock = DockStyle.Fill
        End If

        If dataSplit.Contains("MIDDLE") Then
            Dim middle = New ucMiddleProcess()
            spMiddle.Controls.Add(middle)
            middle.Dock = DockStyle.Fill
        End If

        If dataSplit.Contains("POST") Then
            Dim post = New ucPostProcess()
            spPost.Controls.Add(post)
            post.Dock = DockStyle.Fill
        End If

    End Sub

End Class
