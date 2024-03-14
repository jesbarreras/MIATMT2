<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProdOutputPass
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
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.txtUserPermission = New Telerik.WinControls.UI.RadTextBox()
        Me.txtPassPermission = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.btnSubmit = New Telerik.WinControls.UI.RadButton()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtUserPermission, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPassPermission, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSubmit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadLabel1
        '
        Me.RadLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.RadLabel1.Location = New System.Drawing.Point(26, 31)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(101, 22)
        Me.RadLabel1.TabIndex = 0
        Me.RadLabel1.Text = "USERNAME"
        Me.RadLabel1.ThemeName = "CrystalDark"
        '
        'txtUserPermission
        '
        Me.txtUserPermission.Enabled = False
        Me.txtUserPermission.Location = New System.Drawing.Point(26, 59)
        Me.txtUserPermission.Name = "txtUserPermission"
        Me.txtUserPermission.Size = New System.Drawing.Size(266, 24)
        Me.txtUserPermission.TabIndex = 1
        Me.txtUserPermission.ThemeName = "CrystalDark"
        '
        'txtPassPermission
        '
        Me.txtPassPermission.Location = New System.Drawing.Point(26, 130)
        Me.txtPassPermission.Name = "txtPassPermission"
        Me.txtPassPermission.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassPermission.Size = New System.Drawing.Size(266, 24)
        Me.txtPassPermission.TabIndex = 2
        Me.txtPassPermission.ThemeName = "CrystalDark"
        '
        'RadLabel2
        '
        Me.RadLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.RadLabel2.Location = New System.Drawing.Point(26, 102)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(104, 22)
        Me.RadLabel2.TabIndex = 2
        Me.RadLabel2.Text = "PASSWORD"
        Me.RadLabel2.ThemeName = "CrystalDark"
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(26, 175)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(266, 24)
        Me.btnSubmit.TabIndex = 3
        Me.btnSubmit.Text = "SUBMIT"
        Me.btnSubmit.ThemeName = "CrystalDark"
        '
        'FrmProdOutputPass
        '
        Me.AcceptButton = Me.btnSubmit
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(321, 221)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.txtPassPermission)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.txtUserPermission)
        Me.Controls.Add(Me.RadLabel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProdOutputPass"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmProdOutputPass"
        Me.ThemeName = "CrystalDark"
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtUserPermission, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPassPermission, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSubmit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtUserPermission As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtPassPermission As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnSubmit As Telerik.WinControls.UI.RadButton
End Class

