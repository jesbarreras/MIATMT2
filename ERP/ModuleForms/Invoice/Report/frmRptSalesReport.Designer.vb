<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRptSalesReport
    Inherits Telerik.WinControls.UI.RadForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.rvSalesInvoice = New Telerik.ReportViewer.WinForms.ReportViewer()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'rvSalesInvoice
        '
        Me.rvSalesInvoice.AccessibilityKeyMap = Nothing
        Me.rvSalesInvoice.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rvSalesInvoice.Location = New System.Drawing.Point(0, 0)
        Me.rvSalesInvoice.Name = "rvSalesInvoice"
        Me.rvSalesInvoice.Size = New System.Drawing.Size(569, 436)
        Me.rvSalesInvoice.TabIndex = 4
        Me.rvSalesInvoice.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
        '
        'FrmRptSalesReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(569, 436)
        Me.Controls.Add(Me.rvSalesInvoice)
        Me.Name = "FrmRptSalesReport"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.Text = "FrmRptSalesReport"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents rvSalesInvoice As Telerik.ReportViewer.WinForms.ReportViewer
End Class

