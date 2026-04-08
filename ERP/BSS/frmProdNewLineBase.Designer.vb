<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProdNewLineBase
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
        Me.sp = New Telerik.WinControls.UI.RadPageView()
        Me.btnPCB = New Telerik.WinControls.UI.RadPageViewPage()
        Me.spPCB = New Telerik.WinControls.UI.RadScrollablePanel()
        Me.btnUrethane = New Telerik.WinControls.UI.RadPageViewPage()
        Me.spUrethane = New Telerik.WinControls.UI.RadScrollablePanel()
        Me.btnOvenCuring = New Telerik.WinControls.UI.RadPageViewPage()
        Me.spOvenCuring = New Telerik.WinControls.UI.RadScrollablePanel()
        Me.btnXray = New Telerik.WinControls.UI.RadPageViewPage()
        Me.spXray = New Telerik.WinControls.UI.RadScrollablePanel()
        Me.btnMiddle = New Telerik.WinControls.UI.RadPageViewPage()
        Me.spMiddle = New Telerik.WinControls.UI.RadScrollablePanel()
        Me.btnPost = New Telerik.WinControls.UI.RadPageViewPage()
        Me.spPost = New Telerik.WinControls.UI.RadScrollablePanel()
        Me.CrystalDarkTheme1 = New Telerik.WinControls.Themes.CrystalDarkTheme()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        CType(Me.sp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.sp.SuspendLayout()
        Me.btnPCB.SuspendLayout()
        CType(Me.spPCB, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.spPCB.SuspendLayout()
        Me.btnUrethane.SuspendLayout()
        CType(Me.spUrethane, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.spUrethane.SuspendLayout()
        Me.btnOvenCuring.SuspendLayout()
        CType(Me.spOvenCuring, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.spOvenCuring.SuspendLayout()
        Me.btnXray.SuspendLayout()
        CType(Me.spXray, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.spXray.SuspendLayout()
        Me.btnMiddle.SuspendLayout()
        CType(Me.spMiddle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.spMiddle.SuspendLayout()
        Me.btnPost.SuspendLayout()
        CType(Me.spPost, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.spPost.SuspendLayout()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'sp
        '
        Me.sp.Controls.Add(Me.btnPCB)
        Me.sp.Controls.Add(Me.btnUrethane)
        Me.sp.Controls.Add(Me.btnOvenCuring)
        Me.sp.Controls.Add(Me.btnXray)
        Me.sp.Controls.Add(Me.btnMiddle)
        Me.sp.Controls.Add(Me.btnPost)
        Me.sp.DefaultPage = Me.btnPCB
        Me.sp.Dock = System.Windows.Forms.DockStyle.Fill
        Me.sp.Location = New System.Drawing.Point(0, 0)
        Me.sp.Name = "sp"
        Me.sp.SelectedPage = Me.btnMiddle
        Me.sp.Size = New System.Drawing.Size(1076, 676)
        Me.sp.TabIndex = 2
        Me.sp.ThemeName = "CrystalDark"
        CType(Me.sp.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).StripButtons = Telerik.WinControls.UI.StripViewButtons.None
        CType(Me.sp.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).ItemFitMode = Telerik.WinControls.UI.StripViewItemFitMode.Fill
        CType(Me.sp.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).ShowItemCloseButton = False
        CType(Me.sp.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).ItemSpacing = 0
        '
        'btnPCB
        '
        Me.btnPCB.Controls.Add(Me.spPCB)
        Me.btnPCB.ItemSize = New System.Drawing.SizeF(207.0!, 28.0!)
        Me.btnPCB.Location = New System.Drawing.Point(6, 33)
        Me.btnPCB.Name = "btnPCB"
        Me.btnPCB.Size = New System.Drawing.Size(1064, 636)
        Me.btnPCB.Text = "PCB Preparation"
        '
        'spPCB
        '
        Me.spPCB.Dock = System.Windows.Forms.DockStyle.Fill
        Me.spPCB.Location = New System.Drawing.Point(0, 0)
        Me.spPCB.Name = "spPCB"
        '
        'spPCB.PanelContainer
        '
        Me.spPCB.PanelContainer.Size = New System.Drawing.Size(1062, 634)
        Me.spPCB.Size = New System.Drawing.Size(1064, 636)
        Me.spPCB.TabIndex = 1
        Me.spPCB.ThemeName = "CrystalDark"
        '
        'btnUrethane
        '
        Me.btnUrethane.Controls.Add(Me.spUrethane)
        Me.btnUrethane.ItemSize = New System.Drawing.SizeF(161.0!, 28.0!)
        Me.btnUrethane.Location = New System.Drawing.Point(6, 33)
        Me.btnUrethane.Name = "btnUrethane"
        Me.btnUrethane.Size = New System.Drawing.Size(1064, 636)
        Me.btnUrethane.Text = "Urethane"
        '
        'spUrethane
        '
        Me.spUrethane.Dock = System.Windows.Forms.DockStyle.Fill
        Me.spUrethane.Location = New System.Drawing.Point(0, 0)
        Me.spUrethane.Name = "spUrethane"
        '
        'spUrethane.PanelContainer
        '
        Me.spUrethane.PanelContainer.Size = New System.Drawing.Size(1062, 634)
        Me.spUrethane.Size = New System.Drawing.Size(1064, 636)
        Me.spUrethane.TabIndex = 1
        Me.spUrethane.ThemeName = "CrystalDark"
        '
        'btnOvenCuring
        '
        Me.btnOvenCuring.Controls.Add(Me.spOvenCuring)
        Me.btnOvenCuring.ItemSize = New System.Drawing.SizeF(180.0!, 28.0!)
        Me.btnOvenCuring.Location = New System.Drawing.Point(6, 33)
        Me.btnOvenCuring.Name = "btnOvenCuring"
        Me.btnOvenCuring.Size = New System.Drawing.Size(1064, 636)
        Me.btnOvenCuring.Text = "Oven Curing"
        '
        'spOvenCuring
        '
        Me.spOvenCuring.Dock = System.Windows.Forms.DockStyle.Fill
        Me.spOvenCuring.Location = New System.Drawing.Point(0, 0)
        Me.spOvenCuring.Name = "spOvenCuring"
        '
        'spOvenCuring.PanelContainer
        '
        Me.spOvenCuring.PanelContainer.Size = New System.Drawing.Size(1062, 634)
        Me.spOvenCuring.Size = New System.Drawing.Size(1064, 636)
        Me.spOvenCuring.TabIndex = 1
        Me.spOvenCuring.ThemeName = "CrystalDark"
        '
        'btnXray
        '
        Me.btnXray.Controls.Add(Me.spXray)
        Me.btnXray.ItemSize = New System.Drawing.SizeF(133.0!, 28.0!)
        Me.btnXray.Location = New System.Drawing.Point(6, 33)
        Me.btnXray.Name = "btnXray"
        Me.btnXray.Size = New System.Drawing.Size(1064, 636)
        Me.btnXray.Text = "Xray"
        '
        'spXray
        '
        Me.spXray.Dock = System.Windows.Forms.DockStyle.Fill
        Me.spXray.Location = New System.Drawing.Point(0, 0)
        Me.spXray.Name = "spXray"
        '
        'spXray.PanelContainer
        '
        Me.spXray.PanelContainer.Size = New System.Drawing.Size(1062, 634)
        Me.spXray.Size = New System.Drawing.Size(1064, 636)
        Me.spXray.TabIndex = 1
        Me.spXray.ThemeName = "CrystalDark"
        '
        'btnMiddle
        '
        Me.btnMiddle.Controls.Add(Me.spMiddle)
        Me.btnMiddle.ItemSize = New System.Drawing.SizeF(201.0!, 28.0!)
        Me.btnMiddle.Location = New System.Drawing.Point(6, 33)
        Me.btnMiddle.Name = "btnMiddle"
        Me.btnMiddle.Size = New System.Drawing.Size(1064, 636)
        Me.btnMiddle.Text = "Middle Process"
        '
        'spMiddle
        '
        Me.spMiddle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.spMiddle.Location = New System.Drawing.Point(0, 0)
        Me.spMiddle.Name = "spMiddle"
        '
        'spMiddle.PanelContainer
        '
        Me.spMiddle.PanelContainer.Size = New System.Drawing.Size(1062, 634)
        Me.spMiddle.Size = New System.Drawing.Size(1064, 636)
        Me.spMiddle.TabIndex = 0
        Me.spMiddle.ThemeName = "CrystalDark"
        '
        'btnPost
        '
        Me.btnPost.Controls.Add(Me.spPost)
        Me.btnPost.ItemSize = New System.Drawing.SizeF(187.0!, 28.0!)
        Me.btnPost.Location = New System.Drawing.Point(6, 33)
        Me.btnPost.Name = "btnPost"
        Me.btnPost.Size = New System.Drawing.Size(1064, 636)
        Me.btnPost.Text = "Post Process"
        '
        'spPost
        '
        Me.spPost.Dock = System.Windows.Forms.DockStyle.Fill
        Me.spPost.Location = New System.Drawing.Point(0, 0)
        Me.spPost.Name = "spPost"
        '
        'spPost.PanelContainer
        '
        Me.spPost.PanelContainer.Size = New System.Drawing.Size(1062, 634)
        Me.spPost.Size = New System.Drawing.Size(1064, 636)
        Me.spPost.TabIndex = 1
        Me.spPost.ThemeName = "CrystalDark"
        '
        'BackgroundWorker1
        '
        '
        'FrmProdNewLineBase
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1076, 676)
        Me.Controls.Add(Me.sp)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProdNewLineBase"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmProdNewLineBase"
        Me.ThemeName = "CrystalDark"
        CType(Me.sp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.sp.ResumeLayout(False)
        Me.btnPCB.ResumeLayout(False)
        CType(Me.spPCB, System.ComponentModel.ISupportInitialize).EndInit()
        Me.spPCB.ResumeLayout(False)
        Me.btnUrethane.ResumeLayout(False)
        CType(Me.spUrethane, System.ComponentModel.ISupportInitialize).EndInit()
        Me.spUrethane.ResumeLayout(False)
        Me.btnOvenCuring.ResumeLayout(False)
        CType(Me.spOvenCuring, System.ComponentModel.ISupportInitialize).EndInit()
        Me.spOvenCuring.ResumeLayout(False)
        Me.btnXray.ResumeLayout(False)
        CType(Me.spXray, System.ComponentModel.ISupportInitialize).EndInit()
        Me.spXray.ResumeLayout(False)
        Me.btnMiddle.ResumeLayout(False)
        CType(Me.spMiddle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.spMiddle.ResumeLayout(False)
        Me.btnPost.ResumeLayout(False)
        CType(Me.spPost, System.ComponentModel.ISupportInitialize).EndInit()
        Me.spPost.ResumeLayout(False)
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents sp As Telerik.WinControls.UI.RadPageView
    Friend WithEvents btnMiddle As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents spMiddle As Telerik.WinControls.UI.RadScrollablePanel
    Friend WithEvents btnPost As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents spPost As Telerik.WinControls.UI.RadScrollablePanel
    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents btnPCB As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents btnUrethane As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents btnOvenCuring As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents btnXray As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents spPCB As Telerik.WinControls.UI.RadScrollablePanel
    Friend WithEvents spUrethane As Telerik.WinControls.UI.RadScrollablePanel
    Friend WithEvents spOvenCuring As Telerik.WinControls.UI.RadScrollablePanel
    Friend WithEvents spXray As Telerik.WinControls.UI.RadScrollablePanel
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
End Class

