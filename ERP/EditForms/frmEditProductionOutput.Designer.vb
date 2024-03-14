<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmEditProductionOutput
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
        Dim TableViewDefinition2 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition3 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition4 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition5 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadPanel1 = New Telerik.WinControls.UI.RadPanel()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.txtRemarks = New Telerik.WinControls.UI.RadTextBox()
        Me.txtId = New Telerik.WinControls.UI.RadTextBox()
        Me.lblReceivedQty = New Telerik.WinControls.UI.RadLabel()
        Me.seOutputQty = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbOutputCategory = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.lblItemCode = New Telerik.WinControls.UI.RadLabel()
        Me.mcbItemCode = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbShift = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.lblTo = New Telerik.WinControls.UI.RadLabel()
        Me.mcbLine = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.lblFrom = New Telerik.WinControls.UI.RadLabel()
        Me.mcbWarehouse = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.btnContinue = New Telerik.WinControls.UI.RadButton()
        Me.btnCancel = New Telerik.WinControls.UI.RadButton()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel1.SuspendLayout()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblReceivedQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seOutputQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbOutputCategory, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbOutputCategory.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbOutputCategory.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblItemCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbItemCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbItemCode.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbItemCode.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbShift, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbShift.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbShift.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbLine, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbLine.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbLine.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbWarehouse, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbWarehouse.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbWarehouse.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnContinue, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadPanel1
        '
        Me.RadPanel1.AutoScroll = True
        Me.RadPanel1.BackColor = System.Drawing.Color.Silver
        Me.RadPanel1.Controls.Add(Me.RadLabel3)
        Me.RadPanel1.Controls.Add(Me.txtRemarks)
        Me.RadPanel1.Controls.Add(Me.txtId)
        Me.RadPanel1.Controls.Add(Me.lblReceivedQty)
        Me.RadPanel1.Controls.Add(Me.seOutputQty)
        Me.RadPanel1.Controls.Add(Me.RadLabel2)
        Me.RadPanel1.Controls.Add(Me.mcbOutputCategory)
        Me.RadPanel1.Controls.Add(Me.lblItemCode)
        Me.RadPanel1.Controls.Add(Me.mcbItemCode)
        Me.RadPanel1.Controls.Add(Me.mcbShift)
        Me.RadPanel1.Controls.Add(Me.RadLabel1)
        Me.RadPanel1.Controls.Add(Me.lblTo)
        Me.RadPanel1.Controls.Add(Me.mcbLine)
        Me.RadPanel1.Controls.Add(Me.lblFrom)
        Me.RadPanel1.Controls.Add(Me.mcbWarehouse)
        Me.RadPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadPanel1.Location = New System.Drawing.Point(0, 0)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(354, 211)
        Me.RadPanel1.TabIndex = 0
        CType(Me.RadPanel1.GetChildAt(0).GetChildAt(1), Telerik.WinControls.Primitives.BorderPrimitive).SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None
        CType(Me.RadPanel1.GetChildAt(0).GetChildAt(1), Telerik.WinControls.Primitives.BorderPrimitive).Visibility = Telerik.WinControls.ElementVisibility.Hidden
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(60, 175)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(51, 18)
        Me.RadLabel3.TabIndex = 44
        Me.RadLabel3.Text = "Remarks:"
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(117, 173)
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(216, 24)
        Me.txtRemarks.TabIndex = 6
        '
        'txtId
        '
        Me.txtId.Location = New System.Drawing.Point(12, 14)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(15, 24)
        Me.txtId.TabIndex = 40
        Me.txtId.Visible = False
        '
        'lblReceivedQty
        '
        Me.lblReceivedQty.Location = New System.Drawing.Point(46, 149)
        Me.lblReceivedQty.Name = "lblReceivedQty"
        Me.lblReceivedQty.Size = New System.Drawing.Size(65, 18)
        Me.lblReceivedQty.TabIndex = 39
        Me.lblReceivedQty.Text = "Output Qty:"
        '
        'seOutputQty
        '
        Me.seOutputQty.DecimalPlaces = 2
        Me.seOutputQty.Location = New System.Drawing.Point(117, 147)
        Me.seOutputQty.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seOutputQty.Name = "seOutputQty"
        Me.seOutputQty.ShowUpDownButtons = False
        Me.seOutputQty.Size = New System.Drawing.Size(100, 24)
        Me.seOutputQty.TabIndex = 5
        Me.seOutputQty.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seOutputQty.ThousandsSeparator = True
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(18, 119)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(93, 18)
        Me.RadLabel2.TabIndex = 37
        Me.RadLabel2.Text = "Output Category:"
        '
        'mcbOutputCategory
        '
        '
        'mcbOutputCategory.NestedRadGridView
        '
        Me.mcbOutputCategory.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbOutputCategory.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbOutputCategory.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbOutputCategory.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbOutputCategory.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbOutputCategory.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbOutputCategory.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbOutputCategory.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbOutputCategory.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbOutputCategory.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbOutputCategory.EditorControl.Name = "NestedRadGridView"
        Me.mcbOutputCategory.EditorControl.ReadOnly = True
        Me.mcbOutputCategory.EditorControl.ShowGroupPanel = False
        Me.mcbOutputCategory.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbOutputCategory.EditorControl.TabIndex = 0
        Me.mcbOutputCategory.Location = New System.Drawing.Point(117, 117)
        Me.mcbOutputCategory.Name = "mcbOutputCategory"
        Me.mcbOutputCategory.NullText = "-- Select Item Code --"
        Me.mcbOutputCategory.Size = New System.Drawing.Size(216, 24)
        Me.mcbOutputCategory.TabIndex = 4
        Me.mcbOutputCategory.TabStop = False
        '
        'lblItemCode
        '
        Me.lblItemCode.Location = New System.Drawing.Point(50, 93)
        Me.lblItemCode.Name = "lblItemCode"
        Me.lblItemCode.Size = New System.Drawing.Size(61, 18)
        Me.lblItemCode.TabIndex = 35
        Me.lblItemCode.Text = "Item Code:"
        '
        'mcbItemCode
        '
        '
        'mcbItemCode.NestedRadGridView
        '
        Me.mcbItemCode.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbItemCode.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbItemCode.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbItemCode.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbItemCode.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbItemCode.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbItemCode.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbItemCode.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbItemCode.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbItemCode.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.mcbItemCode.EditorControl.Name = "NestedRadGridView"
        Me.mcbItemCode.EditorControl.ReadOnly = True
        Me.mcbItemCode.EditorControl.ShowGroupPanel = False
        Me.mcbItemCode.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbItemCode.EditorControl.TabIndex = 0
        Me.mcbItemCode.Location = New System.Drawing.Point(117, 91)
        Me.mcbItemCode.Name = "mcbItemCode"
        Me.mcbItemCode.NullText = "-- Select Item Code --"
        Me.mcbItemCode.Size = New System.Drawing.Size(216, 24)
        Me.mcbItemCode.TabIndex = 3
        Me.mcbItemCode.TabStop = False
        '
        'mcbShift
        '
        '
        'mcbShift.NestedRadGridView
        '
        Me.mcbShift.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbShift.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbShift.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbShift.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbShift.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbShift.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbShift.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbShift.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbShift.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbShift.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition3
        Me.mcbShift.EditorControl.Name = "NestedRadGridView"
        Me.mcbShift.EditorControl.ReadOnly = True
        Me.mcbShift.EditorControl.ShowGroupPanel = False
        Me.mcbShift.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbShift.EditorControl.TabIndex = 0
        Me.mcbShift.Location = New System.Drawing.Point(117, 65)
        Me.mcbShift.Name = "mcbShift"
        Me.mcbShift.NullText = "-- Select Shift --"
        Me.mcbShift.Size = New System.Drawing.Size(216, 24)
        Me.mcbShift.TabIndex = 2
        Me.mcbShift.TabStop = False
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(80, 66)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(31, 18)
        Me.RadLabel1.TabIndex = 33
        Me.RadLabel1.Text = "Shift:"
        '
        'lblTo
        '
        Me.lblTo.Location = New System.Drawing.Point(82, 41)
        Me.lblTo.Name = "lblTo"
        Me.lblTo.Size = New System.Drawing.Size(29, 18)
        Me.lblTo.TabIndex = 31
        Me.lblTo.Text = "Line:"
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
        Me.mcbLine.Location = New System.Drawing.Point(117, 39)
        Me.mcbLine.Name = "mcbLine"
        Me.mcbLine.NullText = "-- Select Line --"
        Me.mcbLine.Size = New System.Drawing.Size(216, 24)
        Me.mcbLine.TabIndex = 1
        Me.mcbLine.TabStop = False
        '
        'lblFrom
        '
        Me.lblFrom.Location = New System.Drawing.Point(46, 15)
        Me.lblFrom.Name = "lblFrom"
        Me.lblFrom.Size = New System.Drawing.Size(65, 18)
        Me.lblFrom.TabIndex = 29
        Me.lblFrom.Text = "Warehouse:"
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
        Me.mcbWarehouse.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition5
        Me.mcbWarehouse.EditorControl.Name = "NestedRadGridView"
        Me.mcbWarehouse.EditorControl.ReadOnly = True
        Me.mcbWarehouse.EditorControl.ShowGroupPanel = False
        Me.mcbWarehouse.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbWarehouse.EditorControl.TabIndex = 0
        Me.mcbWarehouse.Location = New System.Drawing.Point(117, 13)
        Me.mcbWarehouse.Name = "mcbWarehouse"
        Me.mcbWarehouse.NullText = "-- Select Warehouse --"
        Me.mcbWarehouse.Size = New System.Drawing.Size(216, 24)
        Me.mcbWarehouse.TabIndex = 0
        Me.mcbWarehouse.TabStop = False
        '
        'btnContinue
        '
        Me.btnContinue.Location = New System.Drawing.Point(113, 227)
        Me.btnContinue.Name = "btnContinue"
        Me.btnContinue.Size = New System.Drawing.Size(110, 24)
        Me.btnContinue.TabIndex = 7
        Me.btnContinue.Text = "Continue"
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(232, 227)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(110, 24)
        Me.btnCancel.TabIndex = 8
        Me.btnCancel.Text = "Cancel"
        '
        'FrmEditProductionOutput
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(354, 264)
        Me.Controls.Add(Me.RadPanel1)
        Me.Controls.Add(Me.btnContinue)
        Me.Controls.Add(Me.btnCancel)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmEditProductionOutput"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Edit Production Output"
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel1.ResumeLayout(False)
        Me.RadPanel1.PerformLayout()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblReceivedQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seOutputQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbOutputCategory.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbOutputCategory.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbOutputCategory, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblItemCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbItemCode.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbItemCode.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbItemCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbShift.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbShift.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbShift, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbLine.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbLine.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbLine, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbWarehouse.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbWarehouse.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbWarehouse, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnContinue, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnCancel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents RadPanel1 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents lblReceivedQty As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seOutputQty As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbOutputCategory As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents lblItemCode As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbItemCode As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbShift As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblTo As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbLine As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents lblFrom As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbWarehouse As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents txtId As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents btnCancel As Telerik.WinControls.UI.RadButton
    Friend WithEvents btnContinue As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtRemarks As Telerik.WinControls.UI.RadTextBox
End Class

