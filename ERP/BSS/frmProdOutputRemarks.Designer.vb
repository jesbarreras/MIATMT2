<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProdOutputRemarks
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
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.txtRemarks = New Telerik.WinControls.UI.RadTextBox()
        Me.btnSubmit = New Telerik.WinControls.UI.RadButton()
        Me.txtIdRemarks = New Telerik.WinControls.UI.RadTextBox()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSubmit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtIdRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadLabel8
        '
        Me.RadLabel8.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel8.ForeColor = System.Drawing.Color.White
        Me.RadLabel8.Location = New System.Drawing.Point(29, 53)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(70, 21)
        Me.RadLabel8.TabIndex = 125
        Me.RadLabel8.Text = "REMARKS"
        '
        'txtRemarks
        '
        Me.txtRemarks.AutoSize = False
        Me.txtRemarks.Location = New System.Drawing.Point(29, 80)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(332, 153)
        Me.txtRemarks.TabIndex = 126
        Me.txtRemarks.ThemeName = "CrystalDark"
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(63, 266)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(266, 24)
        Me.btnSubmit.TabIndex = 127
        Me.btnSubmit.Text = "SUBMIT"
        Me.btnSubmit.ThemeName = "CrystalDark"
        '
        'txtIdRemarks
        '
        Me.txtIdRemarks.Location = New System.Drawing.Point(285, 36)
        Me.txtIdRemarks.Name = "txtIdRemarks"
        Me.txtIdRemarks.Size = New System.Drawing.Size(100, 24)
        Me.txtIdRemarks.TabIndex = 128
        Me.txtIdRemarks.Visible = False
        '
        'FrmProdOutputRemarks
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(397, 349)
        Me.Controls.Add(Me.txtIdRemarks)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.txtRemarks)
        Me.Controls.Add(Me.RadLabel8)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProdOutputRemarks"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "REMARKS"
        Me.ThemeName = "CrystalDark"
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSubmit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtIdRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtRemarks As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents btnSubmit As Telerik.WinControls.UI.RadButton
    Friend WithEvents txtIdRemarks As Telerik.WinControls.UI.RadTextBox
End Class

