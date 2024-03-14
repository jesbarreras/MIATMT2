Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports Telerik.Reporting
Imports Telerik.Reporting.Drawing

Partial Public Class rptTPOKanban
    Inherits Telerik.Reporting.Report
    Public Sub New()
        InitializeComponent()

        txtPartNo.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(Convert.ToDouble(My.Settings.partNoFont))
        txtPartname.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(Convert.ToDouble(My.Settings.partNameFont))
        txtCustomer.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(Convert.ToDouble(My.Settings.customerFont))
        txtPartition.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(Convert.ToDouble(My.Settings.partitionFont))
        txtQty.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(Convert.ToDouble(My.Settings.qtyFont))
        txtLocation.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(Convert.ToDouble(My.Settings.locationFont))
        txtRemarks.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(Convert.ToDouble(My.Settings.remarksFont))
        txtPurpose.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(Convert.ToDouble(My.Settings.purposeFont))
        txtPONo.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(Convert.ToDouble(My.Settings.POFont))
        txtProcess.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(Convert.ToDouble(My.Settings.processFont))

        'If kanbanType = "REGULAR" Then

        '    txtTitle.Value = "SRC Assembly Process Production Ordering Kanban"

        '    If poBase Then
        '        txtTitle.Value = "SRC Assembly Process Production Ordering Kanban - PO Base"
        '    End If

        'ElseIf kanbanType = "EXPORT" Then
        '    txtTitle.Value = "EXPORT PARTS ORDERING KANBAN"
        'Else

        '    txtTitle.Value = "Special Kanban"

        '    If poBase Then
        '        txtTitle.Value = "Special Kanban - PO Base"
        '    End If

        'End If

        Me.DataSource = dtReportData
    End Sub
End Class