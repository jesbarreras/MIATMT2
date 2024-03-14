Public Class frmFGKanbanReportViewer

    Private Sub FrmReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        sePartNumber.Value = My.Settings.partNoFont
        sePartName.Value = My.Settings.partNameFont
        seSRCLine.Value = My.Settings.srcLineFont
        sePartition.Value = My.Settings.partitionFont
        seBoxQty.Value = My.Settings.qtyFont
        seLocation.Value = My.Settings.locationFont
        seCustomer.Value = My.Settings.customerFont
        seRemarks.Value = My.Settings.remarksFont
        sePurpose.Value = My.Settings.purposeFont
        sePONo.Value = My.Settings.POFont
        seProcess.Value = My.Settings.processFont

        viewReport()
    End Sub

    Private Sub viewReport()
        Try
            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource()

            'instanceReportSource.ReportDocument = New FG_KANBAN_QRCode_Creator.rptQrCode

            Select Case reportType
                Case 0
                    instanceReportSource.ReportDocument = New MIA.rptFGKanban

                    lblPartNo.Enabled = True
                    lblPartName.Enabled = True
                    lblSRCLine.Enabled = True
                    lblPartition.Enabled = True
                    lblQty.Enabled = True
                    lblLocation.Enabled = True
                    lblCustomer.Enabled = True

                    sePartNumber.Enabled = True
                    sePartName.Enabled = True
                    seSRCLine.Enabled = True
                    sePartition.Enabled = True
                    seBoxQty.Enabled = True
                    seLocation.Enabled = True
                    seCustomer.Enabled = True

                    lblRemarks.Enabled = False
                    lblPurpose.Enabled = False
                    lblPONo.Enabled = False
                    lblProcess.Enabled = False

                    seRemarks.Enabled = False
                    sePurpose.Enabled = False
                    sePONo.Enabled = False
                    seProcess.Enabled = False

                    lblSRCLine.Text = "SCR Line:"
                    lblPartition.Text = "Partition.:"
                    lblQty.Text = "Box Qty:"

                Case 1
                    instanceReportSource.ReportDocument = New MIA.rptFFCKanban

                    lblPartNo.Enabled = True
                    lblPartName.Enabled = True
                    lblSRCLine.Enabled = True
                    lblPartition.Enabled = True
                    lblQty.Enabled = True
                    lblLocation.Enabled = True
                    lblCustomer.Enabled = True

                    sePartNumber.Enabled = True
                    sePartName.Enabled = True
                    seSRCLine.Enabled = True
                    sePartition.Enabled = True
                    seBoxQty.Enabled = True
                    seLocation.Enabled = True
                    seCustomer.Enabled = True

                    lblRemarks.Enabled = False
                    lblPurpose.Enabled = False
                    lblPONo.Enabled = False
                    lblProcess.Enabled = False

                    seRemarks.Enabled = False
                    sePurpose.Enabled = False
                    sePONo.Enabled = False
                    seProcess.Enabled = False

                    lblSRCLine.Text = "Model:"
                    lblPartition.Text = "Machine No.:"
                    lblQty.Text = "PC / Reel:"

                Case 2
                    instanceReportSource.ReportDocument = New MIA.rptTPOKanban

                    lblPartNo.Enabled = True
                    lblPartName.Enabled = True
                    lblSRCLine.Enabled = False
                    lblPartition.Enabled = False
                    lblQty.Enabled = True
                    lblLocation.Enabled = False
                    lblCustomer.Enabled = True

                    sePartNumber.Enabled = True
                    sePartName.Enabled = True
                    seSRCLine.Enabled = False
                    sePartition.Enabled = False
                    seBoxQty.Enabled = True
                    seLocation.Enabled = False
                    seCustomer.Enabled = True

                    lblRemarks.Enabled = True
                    lblPurpose.Enabled = True
                    lblPONo.Enabled = True
                    lblProcess.Enabled = True

                    seRemarks.Enabled = True
                    sePurpose.Enabled = True
                    sePONo.Enabled = True
                    seProcess.Enabled = True

                Case 3
                    instanceReportSource.ReportDocument = New MIA.rptBSSKanban

                    lblPartNo.Enabled = True
                    lblPartName.Enabled = True
                    lblSRCLine.Enabled = True
                    lblPartition.Enabled = True
                    lblQty.Enabled = True
                    lblLocation.Enabled = True
                    lblCustomer.Enabled = True

                    sePartNumber.Enabled = True
                    sePartName.Enabled = True
                    seSRCLine.Enabled = True
                    sePartition.Enabled = True
                    seBoxQty.Enabled = True
                    seLocation.Enabled = True
                    seCustomer.Enabled = True

                    lblRemarks.Enabled = False
                    lblPurpose.Enabled = False
                    lblPONo.Enabled = False
                    lblProcess.Enabled = False

                    seRemarks.Enabled = False
                    sePurpose.Enabled = False
                    sePONo.Enabled = False
                    seProcess.Enabled = False

                    lblSRCLine.Text = "Equipment:"
                    lblPartition.Text = "Next Process.:"
                    lblQty.Text = "Box Qty:"
            End Select

            rptViewer.ReportSource = instanceReportSource
            rptViewer.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            rptViewer.ZoomPercent = 100

            rptViewer.RefreshReport()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        My.Settings.partNoFont = sePartNumber.Value
        My.Settings.partNameFont = sePartName.Value
        My.Settings.srcLineFont = seSRCLine.Value
        My.Settings.partitionFont = sePartition.Value
        My.Settings.qtyFont = seBoxQty.Value
        My.Settings.locationFont = seLocation.Value
        My.Settings.customerFont = seCustomer.Value
        My.Settings.remarksFont = seRemarks.Value
        My.Settings.purposeFont = sePurpose.Value
        My.Settings.POFont = sePONo.Value
        My.Settings.processFont = seProcess.Value

        My.Settings.Save()

        viewReport()
    End Sub
End Class
