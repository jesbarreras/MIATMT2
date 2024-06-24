<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProdOutputNewLineForAddLotRow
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
        Me.CrystalDarkTheme1 = New Telerik.WinControls.Themes.CrystalDarkTheme()
        Me.RadLabel13 = New Telerik.WinControls.UI.RadLabel()
        Me.txtFG = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel14 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbPartNameFront = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.btnOk = New Telerik.WinControls.UI.RadButton()
        CType(Me.RadLabel13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPartNameFront, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPartNameFront.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPartNameFront.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadLabel13
        '
        Me.RadLabel13.Location = New System.Drawing.Point(45, 114)
        Me.RadLabel13.Name = "RadLabel13"
        Me.RadLabel13.Size = New System.Drawing.Size(52, 20)
        Me.RadLabel13.TabIndex = 178
        Me.RadLabel13.Text = "FG No.:"
        Me.RadLabel13.ThemeName = "CrystalDark"
        '
        'txtFG
        '
        Me.txtFG.Enabled = False
        Me.txtFG.Location = New System.Drawing.Point(95, 114)
        Me.txtFG.Name = "txtFG"
        Me.txtFG.Size = New System.Drawing.Size(164, 24)
        Me.txtFG.TabIndex = 176
        Me.txtFG.ThemeName = "CrystalDark"
        '
        'RadLabel14
        '
        Me.RadLabel14.Location = New System.Drawing.Point(18, 91)
        Me.RadLabel14.Name = "RadLabel14"
        Me.RadLabel14.Size = New System.Drawing.Size(79, 20)
        Me.RadLabel14.TabIndex = 177
        Me.RadLabel14.Text = "Part Name.:"
        Me.RadLabel14.ThemeName = "CrystalDark"
        '
        'mcbPartNameFront
        '
        '
        'mcbPartNameFront.NestedRadGridView
        '
        Me.mcbPartNameFront.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbPartNameFront.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbPartNameFront.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbPartNameFront.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbPartNameFront.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbPartNameFront.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbPartNameFront.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbPartNameFront.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbPartNameFront.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbPartNameFront.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbPartNameFront.EditorControl.Name = "NestedRadGridView"
        Me.mcbPartNameFront.EditorControl.ReadOnly = True
        Me.mcbPartNameFront.EditorControl.ShowGroupPanel = False
        Me.mcbPartNameFront.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbPartNameFront.EditorControl.TabIndex = 0
        Me.mcbPartNameFront.Location = New System.Drawing.Point(95, 88)
        Me.mcbPartNameFront.Name = "mcbPartNameFront"
        Me.mcbPartNameFront.Size = New System.Drawing.Size(260, 24)
        Me.mcbPartNameFront.TabIndex = 175
        Me.mcbPartNameFront.TabStop = False
        Me.mcbPartNameFront.ThemeName = "CrystalDark"
        '
        'RadLabel1
        '
        Me.RadLabel1.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel1.Location = New System.Drawing.Point(129, 36)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(140, 30)
        Me.RadLabel1.TabIndex = 179
        Me.RadLabel1.Text = "Choose FG No."
        Me.RadLabel1.ThemeName = "CrystalDark"
        '
        'btnOk
        '
        Me.btnOk.Location = New System.Drawing.Point(265, 116)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(90, 22)
        Me.btnOk.TabIndex = 198
        Me.btnOk.Text = "OK"
        Me.btnOk.ThemeName = "CrystalDark"
        '
        'FrmProdOutputNewLineForAddLotRow
        '
        Me.AcceptButton = Me.btnOk
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(394, 171)
        Me.Controls.Add(Me.btnOk)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.RadLabel13)
        Me.Controls.Add(Me.txtFG)
        Me.Controls.Add(Me.RadLabel14)
        Me.Controls.Add(Me.mcbPartNameFront)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProdOutputNewLineForAddLotRow"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmProdOutputNewLineForAddLotRow"
        Me.ThemeName = "CrystalDark"
        CType(Me.RadLabel13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPartNameFront.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPartNameFront.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPartNameFront, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents RadLabel13 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtFG As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel14 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbPartNameFront As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnOk As Telerik.WinControls.UI.RadButton
End Class

