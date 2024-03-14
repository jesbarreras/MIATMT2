<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmFGKanbanReportViewer
    Inherits Telerik.WinControls.UI.RadForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFGKanbanReportViewer))
        Me.rptViewer = New Telerik.ReportViewer.WinForms.ReportViewer()
        Me.seCustomer = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblCustomer = New Telerik.WinControls.UI.RadLabel()
        Me.seLocation = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblLocation = New Telerik.WinControls.UI.RadLabel()
        Me.seBoxQty = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblQty = New Telerik.WinControls.UI.RadLabel()
        Me.sePartition = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblPartition = New Telerik.WinControls.UI.RadLabel()
        Me.seSRCLine = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblSRCLine = New Telerik.WinControls.UI.RadLabel()
        Me.sePartName = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblPartName = New Telerik.WinControls.UI.RadLabel()
        Me.btnApply = New Telerik.WinControls.UI.RadButton()
        Me.sePartNumber = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblPartNo = New Telerik.WinControls.UI.RadLabel()
        Me.RadCollapsiblePanel1 = New Telerik.WinControls.UI.RadCollapsiblePanel()
        Me.seProcess = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblProcess = New Telerik.WinControls.UI.RadLabel()
        Me.sePONo = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblPONo = New Telerik.WinControls.UI.RadLabel()
        Me.sePurpose = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblPurpose = New Telerik.WinControls.UI.RadLabel()
        Me.seRemarks = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblRemarks = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        CType(Me.seCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seLocation, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblLocation, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seBoxQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.sePartition, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPartition, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seSRCLine, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblSRCLine, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.sePartName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPartName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnApply, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.sePartNumber, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPartNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCollapsiblePanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadCollapsiblePanel1.PanelContainer.SuspendLayout()
        Me.RadCollapsiblePanel1.SuspendLayout()
        CType(Me.seProcess, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblProcess, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.sePONo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPONo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.sePurpose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPurpose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'rptViewer
        '
        Me.rptViewer.AccessibilityKeyMap = Nothing
        Me.rptViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rptViewer.Location = New System.Drawing.Point(0, 0)
        Me.rptViewer.Name = "rptViewer"
        Me.rptViewer.Size = New System.Drawing.Size(932, 546)
        Me.rptViewer.TabIndex = 0
        '
        'seCustomer
        '
        Me.seCustomer.DecimalPlaces = 2
        Me.seCustomer.Location = New System.Drawing.Point(98, 218)
        Me.seCustomer.Name = "seCustomer"
        Me.seCustomer.Size = New System.Drawing.Size(54, 24)
        Me.seCustomer.TabIndex = 7
        Me.seCustomer.TabStop = False
        '
        'lblCustomer
        '
        Me.lblCustomer.Location = New System.Drawing.Point(22, 222)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(57, 18)
        Me.lblCustomer.TabIndex = 13
        Me.lblCustomer.Text = "Customer:"
        '
        'seLocation
        '
        Me.seLocation.DecimalPlaces = 2
        Me.seLocation.Location = New System.Drawing.Point(98, 188)
        Me.seLocation.Name = "seLocation"
        Me.seLocation.Size = New System.Drawing.Size(54, 24)
        Me.seLocation.TabIndex = 6
        Me.seLocation.TabStop = False
        '
        'lblLocation
        '
        Me.lblLocation.Location = New System.Drawing.Point(21, 192)
        Me.lblLocation.Name = "lblLocation"
        Me.lblLocation.Size = New System.Drawing.Size(51, 18)
        Me.lblLocation.TabIndex = 11
        Me.lblLocation.Text = "Location:"
        '
        'seBoxQty
        '
        Me.seBoxQty.DecimalPlaces = 2
        Me.seBoxQty.Location = New System.Drawing.Point(98, 158)
        Me.seBoxQty.Name = "seBoxQty"
        Me.seBoxQty.Size = New System.Drawing.Size(54, 24)
        Me.seBoxQty.TabIndex = 5
        Me.seBoxQty.TabStop = False
        '
        'lblQty
        '
        Me.lblQty.Location = New System.Drawing.Point(21, 162)
        Me.lblQty.Name = "lblQty"
        Me.lblQty.Size = New System.Drawing.Size(48, 18)
        Me.lblQty.TabIndex = 9
        Me.lblQty.Text = "Box Qty:"
        '
        'sePartition
        '
        Me.sePartition.DecimalPlaces = 2
        Me.sePartition.Location = New System.Drawing.Point(98, 128)
        Me.sePartition.Name = "sePartition"
        Me.sePartition.Size = New System.Drawing.Size(54, 24)
        Me.sePartition.TabIndex = 4
        Me.sePartition.TabStop = False
        '
        'lblPartition
        '
        Me.lblPartition.Location = New System.Drawing.Point(21, 132)
        Me.lblPartition.Name = "lblPartition"
        Me.lblPartition.Size = New System.Drawing.Size(51, 18)
        Me.lblPartition.TabIndex = 7
        Me.lblPartition.Text = "Partition:"
        '
        'seSRCLine
        '
        Me.seSRCLine.DecimalPlaces = 2
        Me.seSRCLine.Location = New System.Drawing.Point(98, 98)
        Me.seSRCLine.Name = "seSRCLine"
        Me.seSRCLine.Size = New System.Drawing.Size(54, 24)
        Me.seSRCLine.TabIndex = 2
        Me.seSRCLine.TabStop = False
        '
        'lblSRCLine
        '
        Me.lblSRCLine.Location = New System.Drawing.Point(20, 102)
        Me.lblSRCLine.Name = "lblSRCLine"
        Me.lblSRCLine.Size = New System.Drawing.Size(52, 18)
        Me.lblSRCLine.TabIndex = 5
        Me.lblSRCLine.Text = "SRC Line:"
        '
        'sePartName
        '
        Me.sePartName.DecimalPlaces = 2
        Me.sePartName.Location = New System.Drawing.Point(98, 68)
        Me.sePartName.Name = "sePartName"
        Me.sePartName.Size = New System.Drawing.Size(54, 24)
        Me.sePartName.TabIndex = 1
        Me.sePartName.TabStop = False
        '
        'lblPartName
        '
        Me.lblPartName.Location = New System.Drawing.Point(19, 72)
        Me.lblPartName.Name = "lblPartName"
        Me.lblPartName.Size = New System.Drawing.Size(62, 18)
        Me.lblPartName.TabIndex = 3
        Me.lblPartName.Text = "Part Name:"
        '
        'btnApply
        '
        Me.btnApply.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnApply.Location = New System.Drawing.Point(46, 427)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(106, 24)
        Me.btnApply.TabIndex = 9
        Me.btnApply.Text = "Apply"
        '
        'sePartNumber
        '
        Me.sePartNumber.DecimalPlaces = 2
        Me.sePartNumber.Location = New System.Drawing.Point(98, 38)
        Me.sePartNumber.Name = "sePartNumber"
        Me.sePartNumber.Size = New System.Drawing.Size(54, 24)
        Me.sePartNumber.TabIndex = 0
        Me.sePartNumber.TabStop = False
        '
        'lblPartNo
        '
        Me.lblPartNo.Location = New System.Drawing.Point(19, 41)
        Me.lblPartNo.Name = "lblPartNo"
        Me.lblPartNo.Size = New System.Drawing.Size(73, 18)
        Me.lblPartNo.TabIndex = 0
        Me.lblPartNo.Text = "Part Number:"
        '
        'RadCollapsiblePanel1
        '
        Me.RadCollapsiblePanel1.AnimationFrames = 1
        Me.RadCollapsiblePanel1.AnimationInterval = 5
        Me.RadCollapsiblePanel1.AnimationType = Telerik.WinControls.UI.CollapsiblePanelAnimationType.Slide
        Me.RadCollapsiblePanel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.RadCollapsiblePanel1.ExpandDirection = Telerik.WinControls.UI.RadDirection.Left
        Me.RadCollapsiblePanel1.Location = New System.Drawing.Point(932, 0)
        Me.RadCollapsiblePanel1.Name = "RadCollapsiblePanel1"
        '
        'RadCollapsiblePanel1.PanelContainer
        '
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.seProcess)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblProcess)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.sePONo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblPONo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.sePurpose)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblPurpose)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.seRemarks)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblRemarks)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel8)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.btnApply)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.seCustomer)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblCustomer)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.sePartNumber)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblPartNo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.seLocation)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblLocation)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.sePartName)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblPartName)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.seBoxQty)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblQty)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.seSRCLine)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblSRCLine)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.sePartition)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblPartition)
        Me.RadCollapsiblePanel1.PanelContainer.Size = New System.Drawing.Size(181, 544)
        Me.RadCollapsiblePanel1.Size = New System.Drawing.Size(206, 546)
        Me.RadCollapsiblePanel1.TabIndex = 2
        '
        'seProcess
        '
        Me.seProcess.DecimalPlaces = 2
        Me.seProcess.Location = New System.Drawing.Point(98, 338)
        Me.seProcess.Name = "seProcess"
        Me.seProcess.Size = New System.Drawing.Size(54, 24)
        Me.seProcess.TabIndex = 11
        Me.seProcess.TabStop = False
        '
        'lblProcess
        '
        Me.lblProcess.Location = New System.Drawing.Point(24, 342)
        Me.lblProcess.Name = "lblProcess"
        Me.lblProcess.Size = New System.Drawing.Size(46, 18)
        Me.lblProcess.TabIndex = 22
        Me.lblProcess.Text = "Process:"
        '
        'sePONo
        '
        Me.sePONo.DecimalPlaces = 2
        Me.sePONo.Location = New System.Drawing.Point(98, 308)
        Me.sePONo.Name = "sePONo"
        Me.sePONo.Size = New System.Drawing.Size(54, 24)
        Me.sePONo.TabIndex = 10
        Me.sePONo.TabStop = False
        '
        'lblPONo
        '
        Me.lblPONo.Location = New System.Drawing.Point(24, 313)
        Me.lblPONo.Name = "lblPONo"
        Me.lblPONo.Size = New System.Drawing.Size(44, 18)
        Me.lblPONo.TabIndex = 20
        Me.lblPONo.Text = "PO No.:"
        '
        'sePurpose
        '
        Me.sePurpose.DecimalPlaces = 2
        Me.sePurpose.Location = New System.Drawing.Point(98, 278)
        Me.sePurpose.Name = "sePurpose"
        Me.sePurpose.Size = New System.Drawing.Size(54, 24)
        Me.sePurpose.TabIndex = 9
        Me.sePurpose.TabStop = False
        '
        'lblPurpose
        '
        Me.lblPurpose.Location = New System.Drawing.Point(24, 283)
        Me.lblPurpose.Name = "lblPurpose"
        Me.lblPurpose.Size = New System.Drawing.Size(49, 18)
        Me.lblPurpose.TabIndex = 18
        Me.lblPurpose.Text = "Purpose:"
        '
        'seRemarks
        '
        Me.seRemarks.DecimalPlaces = 2
        Me.seRemarks.Location = New System.Drawing.Point(98, 248)
        Me.seRemarks.Name = "seRemarks"
        Me.seRemarks.Size = New System.Drawing.Size(54, 24)
        Me.seRemarks.TabIndex = 8
        Me.seRemarks.TabStop = False
        '
        'lblRemarks
        '
        Me.lblRemarks.Location = New System.Drawing.Point(23, 252)
        Me.lblRemarks.Name = "lblRemarks"
        Me.lblRemarks.Size = New System.Drawing.Size(51, 18)
        Me.lblRemarks.TabIndex = 16
        Me.lblRemarks.Text = "Remarks:"
        '
        'RadLabel8
        '
        Me.RadLabel8.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadLabel8.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.RadLabel8.Location = New System.Drawing.Point(0, 0)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(110, 18)
        Me.RadLabel8.TabIndex = 15
        Me.RadLabel8.Text = "Label Font Options:"
        Me.RadLabel8.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage
        '
        'frmFGKanbanReportViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1138, 546)
        Me.Controls.Add(Me.rptViewer)
        Me.Controls.Add(Me.RadCollapsiblePanel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmFGKanbanReportViewer"
        Me.Text = "Report"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.seCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seLocation, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblLocation, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seBoxQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.sePartition, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPartition, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seSRCLine, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblSRCLine, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.sePartName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPartName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnApply, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.sePartNumber, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPartNo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadCollapsiblePanel1.PanelContainer.ResumeLayout(False)
        Me.RadCollapsiblePanel1.PanelContainer.PerformLayout()
        CType(Me.RadCollapsiblePanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadCollapsiblePanel1.ResumeLayout(False)
        CType(Me.seProcess, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblProcess, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.sePONo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPONo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.sePurpose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPurpose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents rptViewer As Telerik.ReportViewer.WinForms.ReportViewer
    Friend WithEvents sePartNumber As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblPartNo As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnApply As Telerik.WinControls.UI.RadButton
    Friend WithEvents sePartName As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblPartName As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seSRCLine As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblSRCLine As Telerik.WinControls.UI.RadLabel
    Friend WithEvents sePartition As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblPartition As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seBoxQty As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblQty As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seLocation As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblLocation As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seCustomer As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblCustomer As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadCollapsiblePanel1 As Telerik.WinControls.UI.RadCollapsiblePanel
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seRemarks As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblRemarks As Telerik.WinControls.UI.RadLabel
    Friend WithEvents sePurpose As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblPurpose As Telerik.WinControls.UI.RadLabel
    Friend WithEvents sePONo As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblPONo As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seProcess As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblProcess As Telerik.WinControls.UI.RadLabel
End Class

