<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmShiftReqEditor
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
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmShiftReqEditor))
        Me.gvReq = New Telerik.WinControls.UI.RadGridView()
        Me.txtSourceId = New Telerik.WinControls.UI.RadTextBox()
        Me.dtpTo = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.dtpFrom = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.txtId = New Telerik.WinControls.UI.RadTextBox()
        Me.VisualStudio2012DarkTheme1 = New Telerik.WinControls.Themes.VisualStudio2012DarkTheme()
        Me.VisualStudio2012LightTheme1 = New Telerik.WinControls.Themes.VisualStudio2012LightTheme()
        Me.Windows8Theme1 = New Telerik.WinControls.Themes.Windows8Theme()
        Me.DesertTheme1 = New Telerik.WinControls.Themes.DesertTheme()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbbExportData = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbSave = New Telerik.WinControls.UI.CommandBarButton()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRec = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadProgressBarElement1 = New Telerik.WinControls.UI.RadProgressBarElement()
        CType(Me.gvReq, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvReq.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gvReq.SuspendLayout()
        CType(Me.txtSourceId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gvReq
        '
        Me.gvReq.Controls.Add(Me.txtSourceId)
        Me.gvReq.Controls.Add(Me.dtpTo)
        Me.gvReq.Controls.Add(Me.dtpFrom)
        Me.gvReq.Controls.Add(Me.txtId)
        Me.gvReq.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvReq.Location = New System.Drawing.Point(0, 54)
        '
        '
        '
        Me.gvReq.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.gvReq.Name = "gvReq"
        Me.gvReq.Padding = New System.Windows.Forms.Padding(1)
        Me.gvReq.Size = New System.Drawing.Size(1077, 481)
        Me.gvReq.TabIndex = 1
        Me.gvReq.ThemeName = "VisualStudio2012Light"
        '
        'txtSourceId
        '
        Me.txtSourceId.Location = New System.Drawing.Point(369, 294)
        Me.txtSourceId.Name = "txtSourceId"
        Me.txtSourceId.Size = New System.Drawing.Size(53, 24)
        Me.txtSourceId.TabIndex = 3
        Me.txtSourceId.Visible = False
        '
        'dtpTo
        '
        Me.dtpTo.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtpTo.Location = New System.Drawing.Point(598, 236)
        Me.dtpTo.Name = "dtpTo"
        Me.dtpTo.Size = New System.Drawing.Size(164, 24)
        Me.dtpTo.TabIndex = 2
        Me.dtpTo.TabStop = False
        Me.dtpTo.Text = "Wednesday, December 13, 2023"
        Me.dtpTo.Value = New Date(2023, 12, 13, 12, 16, 25, 79)
        Me.dtpTo.Visible = False
        '
        'dtpFrom
        '
        Me.dtpFrom.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtpFrom.Location = New System.Drawing.Point(428, 236)
        Me.dtpFrom.Name = "dtpFrom"
        Me.dtpFrom.Size = New System.Drawing.Size(164, 24)
        Me.dtpFrom.TabIndex = 1
        Me.dtpFrom.TabStop = False
        Me.dtpFrom.Text = "Wednesday, December 13, 2023"
        Me.dtpFrom.Value = New Date(2023, 12, 13, 12, 16, 24, 82)
        Me.dtpFrom.Visible = False
        '
        'txtId
        '
        Me.txtId.Location = New System.Drawing.Point(369, 236)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(53, 24)
        Me.txtId.TabIndex = 0
        Me.txtId.Visible = False
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(1077, 54)
        Me.RadCommandBar1.TabIndex = 2
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Name = "CommandBarRowElement1"
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1})
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisplayName = "CommandBarStripElement1"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbExportData, Me.cbbSave})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        '
        'cbbExportData
        '
        Me.cbbExportData.DisplayName = "Export Data"
        Me.cbbExportData.DrawText = True
        Me.cbbExportData.Image = CType(resources.GetObject("cbbExportData.Image"), System.Drawing.Image)
        Me.cbbExportData.Name = "cbbExportData"
        Me.cbbExportData.Text = "Export Data"
        Me.cbbExportData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbSave
        '
        Me.cbbSave.DisplayName = "Save"
        Me.cbbSave.DrawText = True
        Me.cbbSave.Image = CType(resources.GetObject("cbbSave.Image"), System.Drawing.Image)
        Me.cbbSave.Name = "cbbSave"
        Me.cbbSave.Text = "Save"
        Me.cbbSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRec, Me.RadProgressBarElement1})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 535)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(1077, 24)
        Me.RadStatusStrip1.TabIndex = 3
        '
        'RadLabelElement1
        '
        Me.RadLabelElement1.Name = "RadLabelElement1"
        Me.RadStatusStrip1.SetSpring(Me.RadLabelElement1, False)
        Me.RadLabelElement1.Text = "Rows Count:"
        Me.RadLabelElement1.TextWrap = True
        '
        'leCountRec
        '
        Me.leCountRec.Name = "leCountRec"
        Me.RadStatusStrip1.SetSpring(Me.leCountRec, True)
        Me.leCountRec.Text = "0"
        Me.leCountRec.TextWrap = True
        '
        'RadProgressBarElement1
        '
        Me.RadProgressBarElement1.AutoSize = False
        Me.RadProgressBarElement1.Bounds = New System.Drawing.Rectangle(0, 0, 100, 18)
        Me.RadProgressBarElement1.Name = "RadProgressBarElement1"
        Me.RadProgressBarElement1.SeparatorColor1 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorColor2 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorColor3 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorColor4 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorGradientAngle = 0
        Me.RadProgressBarElement1.SeparatorGradientPercentage1 = 0.4!
        Me.RadProgressBarElement1.SeparatorGradientPercentage2 = 0.6!
        Me.RadProgressBarElement1.SeparatorNumberOfColors = 2
        Me.RadStatusStrip1.SetSpring(Me.RadProgressBarElement1, False)
        Me.RadProgressBarElement1.StepWidth = 14
        Me.RadProgressBarElement1.SweepAngle = 90
        Me.RadProgressBarElement1.Text = ""
        '
        'frmShiftReqEditor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1077, 559)
        Me.Controls.Add(Me.gvReq)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.Name = "frmShiftReqEditor"
        Me.ShowIcon = False
        Me.Text = "Shift Requirements"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.gvReq.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvReq, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gvReq.ResumeLayout(False)
        Me.gvReq.PerformLayout()
        CType(Me.txtSourceId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents gvReq As Telerik.WinControls.UI.RadGridView
    Friend WithEvents VisualStudio2012DarkTheme1 As Telerik.WinControls.Themes.VisualStudio2012DarkTheme
    Friend WithEvents VisualStudio2012LightTheme1 As Telerik.WinControls.Themes.VisualStudio2012LightTheme
    Friend WithEvents Windows8Theme1 As Telerik.WinControls.Themes.Windows8Theme
    Friend WithEvents DesertTheme1 As Telerik.WinControls.Themes.DesertTheme
    Friend WithEvents txtId As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents dtpTo As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents dtpFrom As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents txtSourceId As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents cbbExportData As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents leCountRec As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RadProgressBarElement1 As Telerik.WinControls.UI.RadProgressBarElement
    Friend WithEvents cbbSave As Telerik.WinControls.UI.CommandBarButton
End Class

