<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmProdPlanTemplate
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmProdPlanTemplate))
        Me.CrystalDarkTheme1 = New Telerik.WinControls.Themes.CrystalDarkTheme()
        Me.RadPanel3 = New Telerik.WinControls.UI.RadPanel()
        Me.rgvPlan = New Telerik.WinControls.UI.RadGridView()
        Me.CommandBarRowElement3 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement10 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.btnRefresh = New Telerik.WinControls.UI.CommandBarButton()
        Me.btnAdd = New Telerik.WinControls.UI.CommandBarButton()
        Me.btnSave = New Telerik.WinControls.UI.CommandBarButton()
        Me.ButtonBar = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarButton1 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarButton2 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        CType(Me.RadPanel3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel3.SuspendLayout()
        CType(Me.rgvPlan, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rgvPlan.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ButtonBar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadPanel3
        '
        Me.RadPanel3.Controls.Add(Me.rgvPlan)
        Me.RadPanel3.Location = New System.Drawing.Point(29, 130)
        Me.RadPanel3.Name = "RadPanel3"
        Me.RadPanel3.Size = New System.Drawing.Size(383, 346)
        Me.RadPanel3.TabIndex = 122
        Me.RadPanel3.ThemeName = "CrystalDark"
        '
        'rgvPlan
        '
        Me.rgvPlan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rgvPlan.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.rgvPlan.MasterTemplate.AllowAddNewRow = False
        Me.rgvPlan.MasterTemplate.AllowDragToGroup = False
        Me.rgvPlan.MasterTemplate.AllowRowHeaderContextMenu = False
        Me.rgvPlan.MasterTemplate.AllowRowResize = False
        Me.rgvPlan.MasterTemplate.EnableSorting = False
        Me.rgvPlan.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.rgvPlan.Name = "rgvPlan"
        Me.rgvPlan.Size = New System.Drawing.Size(383, 346)
        Me.rgvPlan.TabIndex = 2
        Me.rgvPlan.ThemeName = "CrystalDark"
        '
        'CommandBarRowElement3
        '
        Me.CommandBarRowElement3.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement3.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement3.Name = "CommandBarRowElement1"
        Me.CommandBarRowElement3.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement10})
        Me.CommandBarRowElement3.Text = ""
        Me.CommandBarRowElement3.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement3.UseCompatibleTextRendering = False
        '
        'CommandBarStripElement10
        '
        Me.CommandBarStripElement10.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement10.DisplayName = "Control Bar"
        Me.CommandBarStripElement10.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.btnRefresh, Me.btnAdd, Me.btnSave})
        Me.CommandBarStripElement10.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement10.StretchHorizontally = True
        Me.CommandBarStripElement10.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement10.UseCompatibleTextRendering = False
        '
        'btnRefresh
        '
        Me.btnRefresh.AutoSize = False
        Me.btnRefresh.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.btnRefresh.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnRefresh.DisplayName = "Refresh"
        Me.btnRefresh.DrawText = True
        Me.btnRefresh.Image = CType(resources.GetObject("btnRefresh.Image"), System.Drawing.Image)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.ShouldPaint = True
        Me.btnRefresh.Text = "Refresh"
        Me.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btnRefresh.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnRefresh.UseCompatibleTextRendering = False
        '
        'btnAdd
        '
        Me.btnAdd.AutoSize = False
        Me.btnAdd.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.btnAdd.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnAdd.DisplayName = "Edit Record"
        Me.btnAdd.DrawText = True
        Me.btnAdd.Image = CType(resources.GetObject("btnAdd.Image"), System.Drawing.Image)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Text = "Add Plan"
        Me.btnAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btnAdd.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnAdd.UseCompatibleTextRendering = False
        '
        'btnSave
        '
        Me.btnSave.AutoSize = False
        Me.btnSave.BorderDrawMode = Telerik.WinControls.BorderDrawModes.RightOverTop
        Me.btnSave.Bounds = New System.Drawing.Rectangle(0, 0, 80, 51)
        Me.btnSave.DisplayName = "Save Plan"
        Me.btnSave.DrawText = True
        Me.btnSave.Image = CType(resources.GetObject("btnSave.Image"), System.Drawing.Image)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Text = "Save Plan"
        Me.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'ButtonBar
        '
        Me.ButtonBar.Dock = System.Windows.Forms.DockStyle.Top
        Me.ButtonBar.Location = New System.Drawing.Point(0, 0)
        Me.ButtonBar.Name = "ButtonBar"
        Me.ButtonBar.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement3, Me.CommandBarRowElement1})
        Me.ButtonBar.Size = New System.Drawing.Size(438, 82)
        Me.ButtonBar.TabIndex = 121
        Me.ButtonBar.ThemeName = "CrystalDark"
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Name = "CommandBarRowElement1"
        '
        'CommandBarButton1
        '
        Me.CommandBarButton1.AutoSize = False
        Me.CommandBarButton1.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.CommandBarButton1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton1.DisplayName = "Refresh"
        Me.CommandBarButton1.DrawText = True
        Me.CommandBarButton1.Image = CType(resources.GetObject("CommandBarButton1.Image"), System.Drawing.Image)
        Me.CommandBarButton1.Name = "CommandBarButton1"
        Me.CommandBarButton1.ShouldPaint = True
        Me.CommandBarButton1.Text = "Refresh"
        Me.CommandBarButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton1.UseCompatibleTextRendering = False
        '
        'CommandBarButton2
        '
        Me.CommandBarButton2.AutoSize = False
        Me.CommandBarButton2.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.CommandBarButton2.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton2.DisplayName = "Refresh"
        Me.CommandBarButton2.DrawText = True
        Me.CommandBarButton2.Image = CType(resources.GetObject("CommandBarButton2.Image"), System.Drawing.Image)
        Me.CommandBarButton2.Name = "CommandBarButton2"
        Me.CommandBarButton2.ShouldPaint = True
        Me.CommandBarButton2.Text = "Refresh"
        Me.CommandBarButton2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton2.UseCompatibleTextRendering = False
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisplayName = "CommandBarStripElement1"
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        '
        'RadLabel7
        '
        Me.RadLabel7.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel7.ForeColor = System.Drawing.Color.White
        Me.RadLabel7.Location = New System.Drawing.Point(29, 103)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(133, 21)
        Me.RadLabel7.TabIndex = 123
        Me.RadLabel7.Text = "DEFAULT PLAN LIST"
        '
        'frmProdPlanTemplate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(438, 508)
        Me.Controls.Add(Me.RadLabel7)
        Me.Controls.Add(Me.RadPanel3)
        Me.Controls.Add(Me.ButtonBar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmProdPlanTemplate"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FOR PLAN TEMPLATE"
        Me.ThemeName = "CrystalDark"
        CType(Me.RadPanel3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel3.ResumeLayout(False)
        CType(Me.rgvPlan.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rgvPlan, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ButtonBar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents RadPanel3 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents rgvPlan As Telerik.WinControls.UI.RadGridView
    Friend WithEvents CommandBarRowElement3 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement10 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents btnRefresh As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents btnAdd As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents ButtonBar As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarButton1 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarButton2 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents btnSave As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
End Class

