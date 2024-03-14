Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports Telerik.Reporting
Imports Telerik.Reporting.Drawing

Partial Public Class rptLotExport
    Inherits Telerik.Reporting.Report
    Public Sub New()
        InitializeComponent()

        Me.DataSource = dtReportData
    End Sub
End Class