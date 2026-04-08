<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProdOutPutNewLineForLotCopy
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
        Dim TableViewDefinition3 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition4 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.CrystalDarkTheme1 = New Telerik.WinControls.Themes.CrystalDarkTheme()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.btnOk = New Telerik.WinControls.UI.RadButton()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbTo = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbFrom = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.bwCopy = New System.ComponentModel.BackgroundWorker()
        Me.rpbLotCopy = New Telerik.WinControls.UI.RadProgressBar()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTo.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbFrom.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbFrom.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rpbLotCopy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadLabel1
        '
        Me.RadLabel1.Font = New System.Drawing.Font("Calibri", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel1.Location = New System.Drawing.Point(111, 17)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(112, 38)
        Me.RadLabel1.TabIndex = 18
        Me.RadLabel1.Text = "Lot Copy"
        Me.RadLabel1.ThemeName = "CrystalDark"
        '
        'btnOk
        '
        Me.btnOk.Location = New System.Drawing.Point(116, 132)
        Me.btnOk.Name = "btnOk"
        Me.btnOk.Size = New System.Drawing.Size(133, 24)
        Me.btnOk.TabIndex = 3
        Me.btnOk.Text = "OK"
        Me.btnOk.ThemeName = "CrystalDark"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(69, 75)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(49, 20)
        Me.RadLabel2.TabIndex = 204
        Me.RadLabel2.Text = "From : "
        Me.RadLabel2.ThemeName = "CrystalDark"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(83, 103)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(30, 20)
        Me.RadLabel3.TabIndex = 205
        Me.RadLabel3.Text = "To :"
        Me.RadLabel3.ThemeName = "CrystalDark"
        '
        'mcbTo
        '
        '
        'mcbTo.NestedRadGridView
        '
        Me.mcbTo.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbTo.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbTo.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbTo.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbTo.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbTo.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbTo.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbTo.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbTo.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbTo.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition3
        Me.mcbTo.EditorControl.Name = "NestedRadGridView"
        Me.mcbTo.EditorControl.ReadOnly = True
        Me.mcbTo.EditorControl.ShowGroupPanel = False
        Me.mcbTo.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbTo.EditorControl.TabIndex = 0
        Me.mcbTo.Location = New System.Drawing.Point(116, 102)
        Me.mcbTo.Name = "mcbTo"
        Me.mcbTo.Size = New System.Drawing.Size(151, 24)
        Me.mcbTo.TabIndex = 2
        Me.mcbTo.TabStop = False
        Me.mcbTo.ThemeName = "CrystalDark"
        '
        'mcbFrom
        '
        '
        'mcbFrom.NestedRadGridView
        '
        Me.mcbFrom.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbFrom.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbFrom.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbFrom.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbFrom.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbFrom.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbFrom.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbFrom.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbFrom.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbFrom.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition4
        Me.mcbFrom.EditorControl.Name = "NestedRadGridView"
        Me.mcbFrom.EditorControl.ReadOnly = True
        Me.mcbFrom.EditorControl.ShowGroupPanel = False
        Me.mcbFrom.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbFrom.EditorControl.TabIndex = 0
        Me.mcbFrom.Location = New System.Drawing.Point(116, 74)
        Me.mcbFrom.Name = "mcbFrom"
        Me.mcbFrom.Size = New System.Drawing.Size(151, 24)
        Me.mcbFrom.TabIndex = 1
        Me.mcbFrom.TabStop = False
        Me.mcbFrom.ThemeName = "CrystalDark"
        '
        'bwCopy
        '
        '
        'rpbLotCopy
        '
        Me.rpbLotCopy.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.rpbLotCopy.Location = New System.Drawing.Point(0, 185)
        Me.rpbLotCopy.Name = "rpbLotCopy"
        Me.rpbLotCopy.Size = New System.Drawing.Size(366, 42)
        Me.rpbLotCopy.TabIndex = 206
        '
        'FrmProdOutPutNewLineForLotCopy
        '
        Me.AcceptButton = Me.btnOk
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(366, 227)
        Me.Controls.Add(Me.rpbLotCopy)
        Me.Controls.Add(Me.mcbTo)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.btnOk)
        Me.Controls.Add(Me.mcbFrom)
        Me.Controls.Add(Me.RadLabel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProdOutPutNewLineForLotCopy"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "For Copy Lot"
        Me.ThemeName = "CrystalDark"
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnOk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTo.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbFrom.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbFrom.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rpbLotCopy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnOk As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbTo As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbFrom As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents bwCopy As System.ComponentModel.BackgroundWorker
    Friend WithEvents rpbLotCopy As Telerik.WinControls.UI.RadProgressBar
End Class

