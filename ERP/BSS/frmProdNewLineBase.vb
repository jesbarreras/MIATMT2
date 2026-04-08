Imports System.Management
Imports Telerik.WinControls.UI

Public Class FrmProdNewLineBase
    Dim dataSplit2 As String()
    Dim ovencuring As New UserControl
    Dim xray = New UserControl()
    Dim urethane = New UserControl()
    Dim middle = New UserControl()
    Dim post = New UserControl()
    'Dim xray = New ucProdXray()
    'Dim urethane = New ucUrethane()
    'Dim middle = New ucMiddleProcess()
    'Dim post = New ucPostProcess()
    Private Sub FrmProdNewLineBase_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'spPCB.Controls.Clear()
        'spUrethane.Controls.Clear()
        'spOvenCuring.Controls.Clear()
        'spXray.Controls.Clear()
        'spMiddle.Controls.Clear()
        'spPost.Controls.Clear()
        'BackgroundWorker1.RunWorkerAsync()
        Dim data As String
        ovencuring = New ucOvenCurring()
        xray = New ucProdXray()
        urethane = New ucUrethane()
        middle = New ucMiddleProcess()
        post = New ucPostProcess()

        Slipknot.addParameter("parID", ProdOutputId)
        Dim dtData As DataTable = Slipknot.dbSelect("SP_SelectProdHourlyNeededv2")
        For i As Integer = 0 To dtData.Rows.Count - 1

            If data = "" Then

                data = dtData.Rows(i).Item("fldHourlyStatType")

            Else
                data = String.Format("{0},{1}", data, dtData.Rows(i).Item("fldHourlyStatType"))

            End If
        Next
        Dim dataSplit As String() = data.Split(",")
        spPCB.Controls.Clear()
        spUrethane.Controls.Clear()
        spOvenCuring.Controls.Clear()
        spXray.Controls.Clear()
        spMiddle.Controls.Clear()
        spPost.Controls.Clear()


        If sp.Pages.Contains(btnPCB) Then
            sp.SelectedPage = btnPCB
        End If

        If dataSplit.Contains("PCB") Then
            Dim pcb = New ucPCBPreperation()
            spPCB.Controls.Add(pcb)
            pcb.Dock = DockStyle.Fill
        End If

        CheckLine()
    End Sub

    Private Sub FrmProdNewLineBase_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Slipknot.addParameter("parID", globalVariables.tmtId)
        Slipknot.addParameter("parDate", globalVariables.lastDateEdited)
        Slipknot.dbAED("SP_TMT_UpdateLastDateEdit")
        Me.Close()
        FrmProdOutputGroupNewLine.ReloadTable()
    End Sub

    'Private Sub CheckLine()

    '    Dim line As String = globalVariables.tmtLine.Trim().ToUpper()

    '    If line.Contains("Line 3") OrElse line.Contains("Line 4") Then
    '        btnOvenCuring.Visible = False
    '    Else
    '        btnOvenCuring.Visible = True
    '    End If

    'End Sub

    Private Sub CheckLine()

        Dim line As String = globalVariables.tmtLine.Trim()

        If line.IndexOf("Line 3", StringComparison.OrdinalIgnoreCase) >= 0 _
        OrElse line.IndexOf("Line 4", StringComparison.OrdinalIgnoreCase) >= 0 Then

            btnOvenCuring.Enabled = False
        Else
            btnOvenCuring.Enabled = True
        End If

    End Sub



    Private Sub sp_Click(sender As Object, e As EventArgs) Handles sp.Click
        If sp.SelectedPage.Equals(btnUrethane) Then
            spUrethane.Controls.Add(urethane)
            urethane.Dock = DockStyle.Fill
        End If
        If sp.SelectedPage.Equals(btnOvenCuring) Then
            spOvenCuring.Controls.Add(ovencuring)
            ovencuring.Dock = DockStyle.Fill
        End If
        If sp.SelectedPage.Equals(btnXray) Then
            spXray.Controls.Add(xray)
            xray.Dock = DockStyle.Fill
        End If
        If sp.SelectedPage.Equals(btnMiddle) Then
            spMiddle.Controls.Add(middle)
            middle.Dock = DockStyle.Fill
        End If
        If sp.SelectedPage.Equals(btnPost) Then
            spPost.Controls.Add(post)
            post.Dock = DockStyle.Fill

        End If
    End Sub

    Private Sub FrmProdNewLineBase_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Dim data As String
        Slipknot.addParameter("parFGNo", globalVariables.FgNo)
        Dim dtData As DataTable = Slipknot.dbSelect("SP_SelectProdHourlyNeeded")
        For i As Integer = 0 To dtData.Rows.Count - 1

            If data = "" Then

                data = dtData.Rows(i).Item("fldHourlyStatType")

            Else
                data = String.Format("{0},{1}", data, dtData.Rows(i).Item("fldHourlyStatType"))

            End If
        Next

        e.Result = data
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        ovencuring = New ucOvenCurring()
        xray = New ucProdXray()
        urethane = New ucUrethane()
        middle = New ucMiddleProcess()
        post = New ucPostProcess()

        Dim data As String = e.Result.ToString()
        Dim dataSplit As String() = data.Split(",")


        If sp.Pages.Contains(btnPCB) Then
            sp.SelectedPage = btnPCB
        End If

        If dataSplit.Contains("PCB") Then
            Dim pcb = New ucPCBPreperation()
            spPCB.Controls.Add(pcb)
            pcb.Dock = DockStyle.Fill
        End If

        CheckLine()
    End Sub
End Class
