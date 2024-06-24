<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmProdNewLineEdit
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
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition2 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition3 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition4 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.CrystalDarkTheme1 = New Telerik.WinControls.Themes.CrystalDarkTheme()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel19 = New Telerik.WinControls.UI.RadLabel()
        Me.dtpDate = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.txtMaterialHandler = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.ddlSubLeader = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel17 = New Telerik.WinControls.UI.RadLabel()
        Me.ddlTeamLeader = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel18 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbWarehouse = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.lblFrom = New Telerik.WinControls.UI.RadLabel()
        Me.mcbLine = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.lblTo = New Telerik.WinControls.UI.RadLabel()
        Me.btnSubmit = New Telerik.WinControls.UI.RadButton()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel19, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMaterialHandler, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddlSubLeader, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddlSubLeader.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddlSubLeader.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel17, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddlTeamLeader, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddlTeamLeader.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddlTeamLeader.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel18, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbWarehouse, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbWarehouse.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbWarehouse.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbLine, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbLine.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbLine.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSubmit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadLabel6
        '
        Me.RadLabel6.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel6.ForeColor = System.Drawing.Color.White
        Me.RadLabel6.Location = New System.Drawing.Point(125, 30)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(231, 33)
        Me.RadLabel6.TabIndex = 128
        Me.RadLabel6.Text = "PROD NEW LINE EDIT"
        '
        'RadLabel19
        '
        Me.RadLabel19.Location = New System.Drawing.Point(67, 112)
        Me.RadLabel19.Name = "RadLabel19"
        Me.RadLabel19.Size = New System.Drawing.Size(39, 20)
        Me.RadLabel19.TabIndex = 130
        Me.RadLabel19.Text = "Date:"
        Me.RadLabel19.ThemeName = "CrystalDark"
        '
        'dtpDate
        '
        Me.dtpDate.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtpDate.Location = New System.Drawing.Point(116, 110)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(254, 24)
        Me.dtpDate.TabIndex = 129
        Me.dtpDate.TabStop = False
        Me.dtpDate.Text = "Monday, January 25, 2021"
        Me.dtpDate.ThemeName = "CrystalDark"
        Me.dtpDate.Value = New Date(2021, 1, 25, 9, 53, 50, 80)
        '
        'txtMaterialHandler
        '
        Me.txtMaterialHandler.Location = New System.Drawing.Point(116, 140)
        Me.txtMaterialHandler.Name = "txtMaterialHandler"
        Me.txtMaterialHandler.Size = New System.Drawing.Size(254, 24)
        Me.txtMaterialHandler.TabIndex = 131
        Me.txtMaterialHandler.ThemeName = "CrystalDark"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(7, 141)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(112, 20)
        Me.RadLabel3.TabIndex = 132
        Me.RadLabel3.Text = "Material Handler:"
        Me.RadLabel3.ThemeName = "CrystalDark"
        '
        'ddlSubLeader
        '
        '
        'ddlSubLeader.NestedRadGridView
        '
        Me.ddlSubLeader.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.ddlSubLeader.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ddlSubLeader.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ddlSubLeader.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.ddlSubLeader.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.ddlSubLeader.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.ddlSubLeader.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.ddlSubLeader.EditorControl.MasterTemplate.EnableGrouping = False
        Me.ddlSubLeader.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.ddlSubLeader.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.ddlSubLeader.EditorControl.Name = "NestedRadGridView"
        Me.ddlSubLeader.EditorControl.ReadOnly = True
        Me.ddlSubLeader.EditorControl.ShowGroupPanel = False
        Me.ddlSubLeader.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.ddlSubLeader.EditorControl.TabIndex = 0
        Me.ddlSubLeader.Location = New System.Drawing.Point(116, 170)
        Me.ddlSubLeader.Name = "ddlSubLeader"
        Me.ddlSubLeader.NullText = "--- Sub Leader --"
        Me.ddlSubLeader.Size = New System.Drawing.Size(254, 24)
        Me.ddlSubLeader.TabIndex = 133
        Me.ddlSubLeader.TabStop = False
        Me.ddlSubLeader.ThemeName = "CrystalDark"
        '
        'RadLabel17
        '
        Me.RadLabel17.Location = New System.Drawing.Point(35, 170)
        Me.RadLabel17.Name = "RadLabel17"
        Me.RadLabel17.Size = New System.Drawing.Size(79, 20)
        Me.RadLabel17.TabIndex = 134
        Me.RadLabel17.Text = "Sub Leader:"
        Me.RadLabel17.ThemeName = "CrystalDark"
        '
        'ddlTeamLeader
        '
        '
        'ddlTeamLeader.NestedRadGridView
        '
        Me.ddlTeamLeader.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.ddlTeamLeader.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ddlTeamLeader.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ddlTeamLeader.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.ddlTeamLeader.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.ddlTeamLeader.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.ddlTeamLeader.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.ddlTeamLeader.EditorControl.MasterTemplate.EnableGrouping = False
        Me.ddlTeamLeader.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.ddlTeamLeader.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.ddlTeamLeader.EditorControl.Name = "NestedRadGridView"
        Me.ddlTeamLeader.EditorControl.ReadOnly = True
        Me.ddlTeamLeader.EditorControl.ShowGroupPanel = False
        Me.ddlTeamLeader.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.ddlTeamLeader.EditorControl.TabIndex = 0
        Me.ddlTeamLeader.Location = New System.Drawing.Point(116, 200)
        Me.ddlTeamLeader.Name = "ddlTeamLeader"
        Me.ddlTeamLeader.NullText = "--Team Leader --"
        Me.ddlTeamLeader.Size = New System.Drawing.Size(254, 24)
        Me.ddlTeamLeader.TabIndex = 135
        Me.ddlTeamLeader.TabStop = False
        Me.ddlTeamLeader.ThemeName = "CrystalDark"
        '
        'RadLabel18
        '
        Me.RadLabel18.Location = New System.Drawing.Point(26, 200)
        Me.RadLabel18.Name = "RadLabel18"
        Me.RadLabel18.Size = New System.Drawing.Size(90, 20)
        Me.RadLabel18.TabIndex = 140
        Me.RadLabel18.Text = "Team Leader:"
        Me.RadLabel18.ThemeName = "CrystalDark"
        '
        'mcbWarehouse
        '
        '
        'mcbWarehouse.NestedRadGridView
        '
        Me.mcbWarehouse.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbWarehouse.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbWarehouse.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbWarehouse.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbWarehouse.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbWarehouse.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbWarehouse.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbWarehouse.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbWarehouse.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbWarehouse.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition3
        Me.mcbWarehouse.EditorControl.Name = "NestedRadGridView"
        Me.mcbWarehouse.EditorControl.ReadOnly = True
        Me.mcbWarehouse.EditorControl.ShowGroupPanel = False
        Me.mcbWarehouse.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbWarehouse.EditorControl.TabIndex = 0
        Me.mcbWarehouse.Location = New System.Drawing.Point(116, 230)
        Me.mcbWarehouse.Name = "mcbWarehouse"
        Me.mcbWarehouse.NullText = "-- Select Warehouse --"
        Me.mcbWarehouse.Size = New System.Drawing.Size(254, 24)
        Me.mcbWarehouse.TabIndex = 136
        Me.mcbWarehouse.TabStop = False
        Me.mcbWarehouse.ThemeName = "CrystalDark"
        '
        'lblFrom
        '
        Me.lblFrom.Location = New System.Drawing.Point(34, 232)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Size = New System.Drawing.Size(79, 20)
        Me.lblFrom.TabIndex = 138
        Me.lblFrom.Text = "Warehouse:"
        Me.lblFrom.ThemeName = "CrystalDark"
        '
        'mcbLine
        '
        '
        'mcbLine.NestedRadGridView
        '
        Me.mcbLine.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbLine.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbLine.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbLine.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbLine.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbLine.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbLine.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbLine.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbLine.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbLine.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition4
        Me.mcbLine.EditorControl.Name = "NestedRadGridView"
        Me.mcbLine.EditorControl.ReadOnly = True
        Me.mcbLine.EditorControl.ShowGroupPanel = False
        Me.mcbLine.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbLine.EditorControl.TabIndex = 0
        Me.mcbLine.Location = New System.Drawing.Point(116, 260)
        Me.mcbLine.Name = "mcbLine"
        Me.mcbLine.NullText = "-- Select Line --"
        Me.mcbLine.Size = New System.Drawing.Size(254, 24)
        Me.mcbLine.TabIndex = 137
        Me.mcbLine.TabStop = False
        Me.mcbLine.ThemeName = "CrystalDark"
        '
        'lblTo
        '
        Me.lblTo.Location = New System.Drawing.Point(70, 262)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(36, 20)
        Me.lblTo.TabIndex = 139
        Me.lblTo.Text = "Line:"
        Me.lblTo.ThemeName = "CrystalDark"
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(116, 290)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(254, 24)
        Me.btnSubmit.TabIndex = 141
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.ThemeName = "CrystalDark"
        '
        'frmProdNewLineEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(456, 347)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.ddlTeamLeader)
        Me.Controls.Add(Me.RadLabel18)
        Me.Controls.Add(Me.mcbWarehouse)
        Me.Controls.Add(Me.lblFrom)
        Me.Controls.Add(Me.mcbLine)
        Me.Controls.Add(Me.lblTo)
        Me.Controls.Add(Me.ddlSubLeader)
        Me.Controls.Add(Me.RadLabel17)
        Me.Controls.Add(Me.txtMaterialHandler)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.RadLabel19)
        Me.Controls.Add(Me.dtpDate)
        Me.Controls.Add(Me.RadLabel6)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmProdNewLineEdit"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Prod New Line Edit"
        Me.ThemeName = "CrystalDark"
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel19, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMaterialHandler, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddlSubLeader.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddlSubLeader.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddlSubLeader, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel17, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddlTeamLeader.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddlTeamLeader.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddlTeamLeader, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel18, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbWarehouse.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbWarehouse.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbWarehouse, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbLine.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbLine.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbLine, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSubmit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel19 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents dtpDate As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents txtMaterialHandler As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents ddlSubLeader As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel17 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents ddlTeamLeader As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel18 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbWarehouse As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents lblFrom As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbLine As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents lblTo As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnSubmit As Telerik.WinControls.UI.RadButton
End Class

