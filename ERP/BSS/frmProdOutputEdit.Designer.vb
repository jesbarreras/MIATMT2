<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProdOutputEdit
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
        Me.CrystalDarkTheme1 = New Telerik.WinControls.Themes.CrystalDarkTheme()
        Me.rpProdEdit = New Telerik.WinControls.UI.RadPanel()
        CType(Me.rpProdEdit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'rpProdEdit
        '
        Me.rpProdEdit.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rpProdEdit.Location = New System.Drawing.Point(0, 0)
        Me.rpProdEdit.Name = "rpProdEdit"
        Me.rpProdEdit.Size = New System.Drawing.Size(374, 477)
        Me.rpProdEdit.TabIndex = 0
        Me.rpProdEdit.ThemeName = "CrystalDark"
        '
        'FrmProdOutputEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(374, 477)
        Me.Controls.Add(Me.rpProdEdit)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProdOutputEdit"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmProdOutputEdit"
        Me.ThemeName = "CrystalDark"
        CType(Me.rpProdEdit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents rpProdEdit As Telerik.WinControls.UI.RadPanel
End Class

