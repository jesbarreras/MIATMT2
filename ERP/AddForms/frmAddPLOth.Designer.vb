<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAddPLOth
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
        Me.txtDesc = New Telerik.WinControls.UI.RadTextBox()
        Me.txtCustomerPartNo = New Telerik.WinControls.UI.RadTextBox()
        Me.txtPartName = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.chkEnablePalletNo = New Telerik.WinControls.UI.RadCheckBox()
        Me.RadLabel15 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbPalletNo = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.seNetWeight = New Telerik.WinControls.UI.RadSpinEditor()
        Me.seGrossWight = New Telerik.WinControls.UI.RadSpinEditor()
        Me.seNoOfBox = New Telerik.WinControls.UI.RadSpinEditor()
        Me.seQtyPerBox = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.txtNote = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel9 = New Telerik.WinControls.UI.RadLabel()
        Me.ddUOM = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadLabel10 = New Telerik.WinControls.UI.RadLabel()
        Me.btnAdd = New Telerik.WinControls.UI.RadButton()
        Me.txtId = New Telerik.WinControls.UI.RadTextBox()
        CType(Me.txtDesc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustomerPartNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPartName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkEnablePalletNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletNo.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletNo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seNetWeight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seGrossWight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seNoOfBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seQtyPerBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNote, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddUOM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAdd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtDesc
        '
        Me.txtDesc.Enabled = False
        Me.txtDesc.Location = New System.Drawing.Point(117, 15)
        Me.txtDesc.Name = "txtDesc"
        Me.txtDesc.Size = New System.Drawing.Size(290, 24)
        Me.txtDesc.TabIndex = 0
        Me.txtDesc.Text = "NCV"
        '
        'txtCustomerPartNo
        '
        Me.txtCustomerPartNo.Location = New System.Drawing.Point(117, 40)
        Me.txtCustomerPartNo.Name = "txtCustomerPartNo"
        Me.txtCustomerPartNo.Size = New System.Drawing.Size(290, 24)
        Me.txtCustomerPartNo.TabIndex = 1
        '
        'txtPartName
        '
        Me.txtPartName.Location = New System.Drawing.Point(117, 65)
        Me.txtPartName.Name = "txtPartName"
        Me.txtPartName.Size = New System.Drawing.Size(290, 24)
        Me.txtPartName.TabIndex = 3
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(45, 18)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(66, 18)
        Me.RadLabel1.TabIndex = 4
        Me.RadLabel1.Text = "Description:"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(10, 43)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(101, 18)
        Me.RadLabel2.TabIndex = 5
        Me.RadLabel2.Text = "Customer Part No.:"
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(50, 68)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(62, 18)
        Me.RadLabel4.TabIndex = 7
        Me.RadLabel4.Text = "Part Name:"
        '
        'chkEnablePalletNo
        '
        Me.chkEnablePalletNo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkEnablePalletNo.Location = New System.Drawing.Point(117, 123)
        Me.chkEnablePalletNo.Margin = New System.Windows.Forms.Padding(6)
        Me.chkEnablePalletNo.Name = "chkEnablePalletNo"
        Me.chkEnablePalletNo.Size = New System.Drawing.Size(108, 18)
        Me.chkEnablePalletNo.TabIndex = 5
        Me.chkEnablePalletNo.Text = "Enable Pallet No."
        '
        'RadLabel15
        '
        Me.RadLabel15.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel15.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel15.Location = New System.Drawing.Point(31, 157)
        Me.RadLabel15.Margin = New System.Windows.Forms.Padding(6)
        Me.RadLabel15.Name = "RadLabel15"
        Me.RadLabel15.Size = New System.Drawing.Size(80, 18)
        Me.RadLabel15.TabIndex = 41
        Me.RadLabel15.Text = "Pallet Number:"
        Me.RadLabel15.ThemeName = "Office2013Light"
        '
        'mcbPalletNo
        '
        Me.mcbPalletNo.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        '
        'mcbPalletNo.NestedRadGridView
        '
        Me.mcbPalletNo.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbPalletNo.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbPalletNo.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbPalletNo.EditorControl.Location = New System.Drawing.Point(0, 0)
        Me.mcbPalletNo.EditorControl.Margin = New System.Windows.Forms.Padding(4)
        '
        '
        '
        Me.mcbPalletNo.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbPalletNo.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbPalletNo.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbPalletNo.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbPalletNo.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbPalletNo.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbPalletNo.EditorControl.Name = "NestedRadGridView"
        Me.mcbPalletNo.EditorControl.ReadOnly = True
        Me.mcbPalletNo.EditorControl.ShowGroupPanel = False
        Me.mcbPalletNo.EditorControl.Size = New System.Drawing.Size(360, 225)
        Me.mcbPalletNo.EditorControl.TabIndex = 0
        Me.mcbPalletNo.Location = New System.Drawing.Point(117, 153)
        Me.mcbPalletNo.Margin = New System.Windows.Forms.Padding(6)
        Me.mcbPalletNo.Name = "mcbPalletNo"
        Me.mcbPalletNo.NullText = "-- Select Pallet No. --"
        Me.mcbPalletNo.Size = New System.Drawing.Size(290, 24)
        Me.mcbPalletNo.TabIndex = 6
        Me.mcbPalletNo.TabStop = False
        Me.mcbPalletNo.Text = "-- Select Pallet No. --"
        '
        'seNetWeight
        '
        Me.seNetWeight.DecimalPlaces = 2
        Me.seNetWeight.Location = New System.Drawing.Point(513, 12)
        Me.seNetWeight.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seNetWeight.Name = "seNetWeight"
        Me.seNetWeight.Size = New System.Drawing.Size(174, 24)
        Me.seNetWeight.TabIndex = 7
        Me.seNetWeight.ThousandsSeparator = True
        '
        'seGrossWight
        '
        Me.seGrossWight.DecimalPlaces = 2
        Me.seGrossWight.Location = New System.Drawing.Point(513, 37)
        Me.seGrossWight.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seGrossWight.Name = "seGrossWight"
        Me.seGrossWight.Size = New System.Drawing.Size(174, 24)
        Me.seGrossWight.TabIndex = 8
        Me.seGrossWight.ThousandsSeparator = True
        '
        'seNoOfBox
        '
        Me.seNoOfBox.DecimalPlaces = 2
        Me.seNoOfBox.Location = New System.Drawing.Point(513, 62)
        Me.seNoOfBox.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seNoOfBox.Name = "seNoOfBox"
        Me.seNoOfBox.Size = New System.Drawing.Size(174, 24)
        Me.seNoOfBox.TabIndex = 9
        Me.seNoOfBox.ThousandsSeparator = True
        '
        'seQtyPerBox
        '
        Me.seQtyPerBox.DecimalPlaces = 2
        Me.seQtyPerBox.Location = New System.Drawing.Point(513, 87)
        Me.seQtyPerBox.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seQtyPerBox.Name = "seQtyPerBox"
        Me.seQtyPerBox.Size = New System.Drawing.Size(174, 24)
        Me.seQtyPerBox.TabIndex = 10
        Me.seQtyPerBox.ThousandsSeparator = True
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(78, 94)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(34, 18)
        Me.RadLabel5.TabIndex = 9
        Me.RadLabel5.Text = "Note:"
        '
        'txtNote
        '
        Me.txtNote.Location = New System.Drawing.Point(117, 90)
        Me.txtNote.Name = "txtNote"
        Me.txtNote.Size = New System.Drawing.Size(290, 24)
        Me.txtNote.TabIndex = 4
        '
        'RadLabel6
        '
        Me.RadLabel6.Location = New System.Drawing.Point(441, 16)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(66, 18)
        Me.RadLabel6.TabIndex = 45
        Me.RadLabel6.Text = "Net Weight:"
        '
        'RadLabel7
        '
        Me.RadLabel7.Location = New System.Drawing.Point(431, 41)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(76, 18)
        Me.RadLabel7.TabIndex = 46
        Me.RadLabel7.Text = "Gross Weight:"
        '
        'RadLabel8
        '
        Me.RadLabel8.Location = New System.Drawing.Point(449, 66)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(58, 18)
        Me.RadLabel8.TabIndex = 47
        Me.RadLabel8.Text = "No of Box:"
        '
        'RadLabel9
        '
        Me.RadLabel9.Location = New System.Drawing.Point(439, 91)
        Me.RadLabel9.Name = "RadLabel9"
        Me.RadLabel9.Size = New System.Drawing.Size(68, 18)
        Me.RadLabel9.TabIndex = 48
        Me.RadLabel9.Text = "Qty per Box:"
        '
        'ddUOM
        '
        Me.ddUOM.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        Me.ddUOM.Location = New System.Drawing.Point(513, 113)
        Me.ddUOM.Name = "ddUOM"
        Me.ddUOM.Size = New System.Drawing.Size(174, 24)
        Me.ddUOM.TabIndex = 11
        '
        'RadLabel10
        '
        Me.RadLabel10.Location = New System.Drawing.Point(472, 116)
        Me.RadLabel10.Name = "RadLabel10"
        Me.RadLabel10.Size = New System.Drawing.Size(35, 18)
        Me.RadLabel10.TabIndex = 50
        Me.RadLabel10.Text = "UOM:"
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(577, 218)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(110, 24)
        Me.btnAdd.TabIndex = 12
        Me.btnAdd.Text = "Add"
        '
        'txtId
        '
        Me.txtId.Location = New System.Drawing.Point(117, 253)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(36, 24)
        Me.txtId.TabIndex = 51
        Me.txtId.Visible = False
        '
        'FrmAddPLOth
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(711, 289)
        Me.Controls.Add(Me.txtId)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.RadLabel10)
        Me.Controls.Add(Me.ddUOM)
        Me.Controls.Add(Me.RadLabel9)
        Me.Controls.Add(Me.txtDesc)
        Me.Controls.Add(Me.RadLabel8)
        Me.Controls.Add(Me.txtCustomerPartNo)
        Me.Controls.Add(Me.RadLabel7)
        Me.Controls.Add(Me.RadLabel6)
        Me.Controls.Add(Me.txtPartName)
        Me.Controls.Add(Me.RadLabel5)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.seQtyPerBox)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.txtNote)
        Me.Controls.Add(Me.seNoOfBox)
        Me.Controls.Add(Me.RadLabel4)
        Me.Controls.Add(Me.seGrossWight)
        Me.Controls.Add(Me.mcbPalletNo)
        Me.Controls.Add(Me.seNetWeight)
        Me.Controls.Add(Me.RadLabel15)
        Me.Controls.Add(Me.chkEnablePalletNo)
        Me.Name = "FrmAddPLOth"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Add NCV"
        CType(Me.txtDesc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustomerPartNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPartName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkEnablePalletNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletNo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletNo.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seNetWeight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seGrossWight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seNoOfBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seQtyPerBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNote, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddUOM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAdd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtPartName As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtCustomerPartNo As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtDesc As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents chkEnablePalletNo As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents RadLabel15 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbPalletNo As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seQtyPerBox As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents txtNote As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents seNoOfBox As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents seGrossWight As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents seNetWeight As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel10 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents ddUOM As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadLabel9 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnAdd As Telerik.WinControls.UI.RadButton
    Friend WithEvents txtId As Telerik.WinControls.UI.RadTextBox
End Class

