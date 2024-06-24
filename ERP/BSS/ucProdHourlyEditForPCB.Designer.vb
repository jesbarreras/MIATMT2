<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucProdHourlyEditForPCB
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim TableViewDefinition2 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.txtActual = New Telerik.WinControls.UI.RadTextBox()
        Me.ddlCheckedBy = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.btnSubmit = New Telerik.WinControls.UI.RadButton()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.lblForChanging = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbTime = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.txtMagazineNum = New Telerik.WinControls.UI.RadTextBox()
        Me.txtRemarks = New Telerik.WinControls.UI.RadTextBox()
        CType(Me.txtActual, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddlCheckedBy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSubmit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblForChanging, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTime.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTime.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMagazineNum, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtActual
        '
        Me.txtActual.Location = New System.Drawing.Point(60, 144)
        Me.txtActual.Name = "txtActual"
        Me.txtActual.Size = New System.Drawing.Size(250, 24)
        Me.txtActual.TabIndex = 1
        Me.txtActual.ThemeName = "CrystalDark"
        '
        'ddlCheckedBy
        '
        Me.ddlCheckedBy.DropDownAnimationEnabled = True
        Me.ddlCheckedBy.Location = New System.Drawing.Point(60, 197)
        Me.ddlCheckedBy.Name = "ddlCheckedBy"
        Me.ddlCheckedBy.Size = New System.Drawing.Size(250, 24)
        Me.ddlCheckedBy.TabIndex = 2
        Me.ddlCheckedBy.ThemeName = "CrystalDark"
        '
        'RadLabel1
        '
        Me.RadLabel1.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel1.Location = New System.Drawing.Point(60, 170)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(78, 21)
        Me.RadLabel1.TabIndex = 114
        Me.RadLabel1.Text = "Checked By"
        Me.RadLabel1.ThemeName = "CrystalDark"
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(60, 360)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(250, 28)
        Me.btnSubmit.TabIndex = 5
        Me.btnSubmit.Text = "EDIT HOULY DATA"
        Me.btnSubmit.ThemeName = "CrystalDark"
        '
        'RadLabel4
        '
        Me.RadLabel4.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel4.Location = New System.Drawing.Point(60, 283)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(59, 21)
        Me.RadLabel4.TabIndex = 116
        Me.RadLabel4.Text = "Remarks"
        Me.RadLabel4.ThemeName = "CrystalDark"
        '
        'lblForChanging
        '
        Me.lblForChanging.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblForChanging.Location = New System.Drawing.Point(60, 227)
        Me.lblForChanging.Name = "lblForChanging"
        Me.lblForChanging.Size = New System.Drawing.Size(120, 21)
        Me.lblForChanging.TabIndex = 115
        Me.lblForChanging.Text = "Magazine Number"
        Me.lblForChanging.ThemeName = "CrystalDark"
        '
        'RadLabel2
        '
        Me.RadLabel2.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel2.Location = New System.Drawing.Point(60, 117)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(45, 21)
        Me.RadLabel2.TabIndex = 113
        Me.RadLabel2.Text = "Actual"
        Me.RadLabel2.ThemeName = "CrystalDark"
        '
        'RadLabel6
        '
        Me.RadLabel6.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel6.Location = New System.Drawing.Point(60, 60)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(68, 21)
        Me.RadLabel6.TabIndex = 112
        Me.RadLabel6.Text = "Shift Time"
        Me.RadLabel6.ThemeName = "CrystalDark"
        '
        'mcbTime
        '
        '
        'mcbTime.NestedRadGridView
        '
        Me.mcbTime.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbTime.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbTime.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbTime.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbTime.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbTime.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbTime.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbTime.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbTime.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbTime.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.mcbTime.EditorControl.Name = "NestedRadGridView"
        Me.mcbTime.EditorControl.ReadOnly = True
        Me.mcbTime.EditorControl.ShowGroupPanel = False
        Me.mcbTime.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbTime.EditorControl.TabIndex = 0
        Me.mcbTime.Enabled = False
        Me.mcbTime.Location = New System.Drawing.Point(60, 87)
        Me.mcbTime.Name = "mcbTime"
        Me.mcbTime.NullText = "-------Select Time--------"
        Me.mcbTime.Size = New System.Drawing.Size(250, 24)
        Me.mcbTime.TabIndex = 107
        Me.mcbTime.TabStop = False
        Me.mcbTime.ThemeName = "CrystalDark"
        '
        'txtMagazineNum
        '
        Me.txtMagazineNum.Location = New System.Drawing.Point(60, 253)
        Me.txtMagazineNum.Name = "txtMagazineNum"
        Me.txtMagazineNum.Size = New System.Drawing.Size(250, 24)
        Me.txtMagazineNum.TabIndex = 117
        Me.txtMagazineNum.ThemeName = "CrystalDark"
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(60, 319)
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(250, 24)
        Me.txtRemarks.TabIndex = 118
        Me.txtRemarks.ThemeName = "CrystalDark"
        '
        'ucProdHourlyEditForPCB
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(44, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.Controls.Add(Me.txtRemarks)
        Me.Controls.Add(Me.txtMagazineNum)
        Me.Controls.Add(Me.txtActual)
        Me.Controls.Add(Me.ddlCheckedBy)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.RadLabel4)
        Me.Controls.Add(Me.lblForChanging)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.RadLabel6)
        Me.Controls.Add(Me.mcbTime)
        Me.Name = "ucProdHourlyEditForPCB"
        Me.Size = New System.Drawing.Size(374, 471)
        CType(Me.txtActual, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddlCheckedBy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSubmit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblForChanging, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTime.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTime.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMagazineNum, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtActual As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents ddlCheckedBy As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnSubmit As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblForChanging As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbTime As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents txtMagazineNum As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtRemarks As Telerik.WinControls.UI.RadTextBox
End Class
