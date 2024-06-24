<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProdNewLineBaseLine3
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
        Me.spPCB = New Telerik.WinControls.UI.RadScrollablePanel()
        Me.sp = New Telerik.WinControls.UI.RadPageView()
        Me.btnPCB = New Telerik.WinControls.UI.RadPageViewPage()
        Me.btnUrethane = New Telerik.WinControls.UI.RadPageViewPage()
        Me.spUrethane = New Telerik.WinControls.UI.RadScrollablePanel()
        Me.btnXray = New Telerik.WinControls.UI.RadPageViewPage()
        Me.spXray = New Telerik.WinControls.UI.RadScrollablePanel()
        Me.btnMiddle = New Telerik.WinControls.UI.RadPageViewPage()
        Me.spMiddle = New Telerik.WinControls.UI.RadScrollablePanel()
        Me.btnPost = New Telerik.WinControls.UI.RadPageViewPage()
        Me.spPost = New Telerik.WinControls.UI.RadScrollablePanel()
        Me.CrystalDarkTheme1 = New Telerik.WinControls.Themes.CrystalDarkTheme()
        CType(Me.spPCB, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.spPCB.SuspendLayout()
        CType(Me.sp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.sp.SuspendLayout()
        Me.btnPCB.SuspendLayout()
        Me.btnUrethane.SuspendLayout()
        CType(Me.spUrethane, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.spUrethane.SuspendLayout()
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
        'spPCB
        '
        Me.spPCB.Dock = System.Windows.Forms.DockStyle.Fill
        Me.spPCB.Location = New System.Drawing.Point(0, 0)
        Me.spPCB.Name = "spPCB"
        '
        'spPCB.PanelContainer
        '
        Me.spPCB.PanelContainer.Size = New System.Drawing.Size(1062, 636)
        Me.spPCB.Size = New System.Drawing.Size(1064, 638)
        Me.spPCB.TabIndex = 1
        Me.spPCB.ThemeName = "CrystalDark"
        '
        'sp
        '
        Me.sp.Controls.Add(Me.btnPCB)
        Me.sp.Controls.Add(Me.btnUrethane)
        Me.sp.Controls.Add(Me.btnXray)
        Me.sp.Controls.Add(Me.btnMiddle)
        Me.sp.Controls.Add(Me.btnPost)
        Me.sp.DefaultPage = Me.btnPCB
        Me.sp.Dock = System.Windows.Forms.DockStyle.Fill
        Me.sp.Location = New System.Drawing.Point(0, 0)
        Me.sp.Name = "sp"
        Me.sp.SelectedPage = Me.btnPCB
        Me.sp.Size = New System.Drawing.Size(1076, 678)
        Me.sp.TabIndex = 3
        Me.sp.ThemeName = "CrystalDark"
        CType(Me.sp.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).StripButtons = Telerik.WinControls.UI.StripViewButtons.None
        CType(Me.sp.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).ItemFitMode = Telerik.WinControls.UI.StripViewItemFitMode.Fill
        CType(Me.sp.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).ShowItemCloseButton = False
        CType(Me.sp.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).ItemSpacing = 0
        '
        'btnPCB
        '
        Me.btnPCB.Controls.Add(Me.spPCB)
        Me.btnPCB.ItemSize = New System.Drawing.SizeF(243.0!, 28.0!)
        Me.btnPCB.Location = New System.Drawing.Point(6, 33)
        Me.btnPCB.Name = "btnPCB"
        Me.btnPCB.Size = New System.Drawing.Size(1064, 638)
        Me.btnPCB.Text = "PCB Preparation"
        '
        'btnUrethane
        '
        Me.btnUrethane.Controls.Add(Me.spUrethane)
        Me.btnUrethane.ItemSize = New System.Drawing.SizeF(197.0!, 28.0!)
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
        'btnXray
        '
        Me.btnXray.Controls.Add(Me.spXray)
        Me.btnXray.ItemSize = New System.Drawing.SizeF(169.0!, 28.0!)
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
        Me.btnMiddle.ItemSize = New System.Drawing.SizeF(237.0!, 28.0!)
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
        Me.btnPost.ItemSize = New System.Drawing.SizeF(223.0!, 28.0!)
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
        'FrmProdNewLineBaseLine3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer), CType(CType(52, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1076, 678)
        Me.Controls.Add(Me.sp)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!)
        Me.ForeColor = System.Drawing.Color.White
        Me.Name = "FrmProdNewLineBaseLine3"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmProdNewLineBaseLine3"
        Me.ThemeName = "CrystalDark"
        CType(Me.spPCB, System.ComponentModel.ISupportInitialize).EndInit()
        Me.spPCB.ResumeLayout(False)
        CType(Me.sp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.sp.ResumeLayout(False)
        Me.btnPCB.ResumeLayout(False)
        Me.btnUrethane.ResumeLayout(False)
        CType(Me.spUrethane, System.ComponentModel.ISupportInitialize).EndInit()
        Me.spUrethane.ResumeLayout(False)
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

    Friend WithEvents spPCB As Telerik.WinControls.UI.RadScrollablePanel
    Friend WithEvents sp As Telerik.WinControls.UI.RadPageView
    Friend WithEvents btnPCB As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents btnUrethane As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents spUrethane As Telerik.WinControls.UI.RadScrollablePanel
    Friend WithEvents btnXray As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents spXray As Telerik.WinControls.UI.RadScrollablePanel
    Friend WithEvents btnMiddle As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents spMiddle As Telerik.WinControls.UI.RadScrollablePanel
    Friend WithEvents btnPost As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents spPost As Telerik.WinControls.UI.RadScrollablePanel
    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
End Class

