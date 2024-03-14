<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDRAddManpower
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
        Me.btnAddManpower = New Telerik.WinControls.UI.RadButton()
        Me.RadLabel11 = New Telerik.WinControls.UI.RadLabel()
        Me.seSample2A = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel10 = New Telerik.WinControls.UI.RadLabel()
        Me.seSample1A = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel9 = New Telerik.WinControls.UI.RadLabel()
        Me.seAssyScrapA = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.seGoodQtyA = New Telerik.WinControls.UI.RadSpinEditor()
        Me.seInterruptionTimeA = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.seNoOfPersonsA = New Telerik.WinControls.UI.RadSpinEditor()
        Me.seOperationTimeA = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.tpTimeToA = New Telerik.WinControls.UI.RadTimePicker()
        Me.tpTimeFromA = New Telerik.WinControls.UI.RadTimePicker()
        Me.chkStatusA = New Telerik.WinControls.UI.RadCheckBox()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbShiftA = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbEmpA = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        CType(Me.btnAddManpower, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seSample2A, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seSample1A, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seAssyScrapA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seGoodQtyA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seInterruptionTimeA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seNoOfPersonsA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seOperationTimeA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tpTimeToA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.tpTimeFromA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkStatusA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbShiftA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbShiftA.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbShiftA.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbEmpA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbEmpA.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbEmpA.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnAddManpower
        '
        Me.btnAddManpower.Location = New System.Drawing.Point(115, 376)
        Me.btnAddManpower.Name = "btnAddManpower"
        Me.btnAddManpower.Size = New System.Drawing.Size(100, 24)
        Me.btnAddManpower.TabIndex = 30
        Me.btnAddManpower.Text = "Add"
        '
        'RadLabel11
        '
        Me.RadLabel11.Location = New System.Drawing.Point(28, 339)
        Me.RadLabel11.Name = "RadLabel11"
        Me.RadLabel11.Size = New System.Drawing.Size(81, 18)
        Me.RadLabel11.TabIndex = 29
        Me.RadLabel11.Text = "Sample (Eng'r):"
        '
        'seSample2A
        '
        Me.seSample2A.DecimalPlaces = 2
        Me.seSample2A.Location = New System.Drawing.Point(115, 336)
        Me.seSample2A.Name = "seSample2A"
        Me.seSample2A.Size = New System.Drawing.Size(100, 24)
        Me.seSample2A.TabIndex = 28
        Me.seSample2A.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seSample2A.ThousandsSeparator = True
        '
        'RadLabel10
        '
        Me.RadLabel10.Location = New System.Drawing.Point(18, 312)
        Me.RadLabel10.Name = "RadLabel10"
        Me.RadLabel10.Size = New System.Drawing.Size(91, 18)
        Me.RadLabel10.TabIndex = 27
        Me.RadLabel10.Text = "Sample (QA/QC):"
        '
        'seSample1A
        '
        Me.seSample1A.DecimalPlaces = 2
        Me.seSample1A.Location = New System.Drawing.Point(115, 306)
        Me.seSample1A.Name = "seSample1A"
        Me.seSample1A.Size = New System.Drawing.Size(100, 24)
        Me.seSample1A.TabIndex = 26
        Me.seSample1A.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seSample1A.ThousandsSeparator = True
        '
        'RadLabel9
        '
        Me.RadLabel9.Location = New System.Drawing.Point(22, 279)
        Me.RadLabel9.Name = "RadLabel9"
        Me.RadLabel9.Size = New System.Drawing.Size(87, 18)
        Me.RadLabel9.TabIndex = 24
        Me.RadLabel9.Text = "Assembly Scrap:"
        '
        'seAssyScrapA
        '
        Me.seAssyScrapA.DecimalPlaces = 2
        Me.seAssyScrapA.Location = New System.Drawing.Point(115, 276)
        Me.seAssyScrapA.Name = "seAssyScrapA"
        Me.seAssyScrapA.Size = New System.Drawing.Size(100, 24)
        Me.seAssyScrapA.TabIndex = 22
        Me.seAssyScrapA.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seAssyScrapA.ThousandsSeparator = True
        '
        'RadLabel8
        '
        Me.RadLabel8.Location = New System.Drawing.Point(52, 249)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(57, 18)
        Me.RadLabel8.TabIndex = 25
        Me.RadLabel8.Text = "Good Qty:"
        '
        'seGoodQtyA
        '
        Me.seGoodQtyA.DecimalPlaces = 2
        Me.seGoodQtyA.Location = New System.Drawing.Point(115, 246)
        Me.seGoodQtyA.Name = "seGoodQtyA"
        Me.seGoodQtyA.Size = New System.Drawing.Size(100, 24)
        Me.seGoodQtyA.TabIndex = 23
        Me.seGoodQtyA.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seGoodQtyA.ThousandsSeparator = True
        '
        'seInterruptionTimeA
        '
        Me.seInterruptionTimeA.DecimalPlaces = 2
        Me.seInterruptionTimeA.Location = New System.Drawing.Point(115, 186)
        Me.seInterruptionTimeA.Name = "seInterruptionTimeA"
        Me.seInterruptionTimeA.Size = New System.Drawing.Size(100, 24)
        Me.seInterruptionTimeA.TabIndex = 17
        Me.seInterruptionTimeA.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seInterruptionTimeA.ThousandsSeparator = True
        '
        'RadLabel6
        '
        Me.RadLabel6.Location = New System.Drawing.Point(13, 188)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(96, 18)
        Me.RadLabel6.TabIndex = 19
        Me.RadLabel6.Text = "Interruption Time:"
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(22, 158)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(87, 18)
        Me.RadLabel5.TabIndex = 18
        Me.RadLabel5.Text = "Operation Time:"
        '
        'seNoOfPersonsA
        '
        Me.seNoOfPersonsA.DecimalPlaces = 2
        Me.seNoOfPersonsA.Location = New System.Drawing.Point(115, 216)
        Me.seNoOfPersonsA.Name = "seNoOfPersonsA"
        Me.seNoOfPersonsA.Size = New System.Drawing.Size(100, 24)
        Me.seNoOfPersonsA.TabIndex = 20
        Me.seNoOfPersonsA.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seNoOfPersonsA.ThousandsSeparator = True
        '
        'seOperationTimeA
        '
        Me.seOperationTimeA.DecimalPlaces = 2
        Me.seOperationTimeA.Location = New System.Drawing.Point(115, 156)
        Me.seOperationTimeA.Name = "seOperationTimeA"
        Me.seOperationTimeA.Size = New System.Drawing.Size(100, 24)
        Me.seOperationTimeA.TabIndex = 16
        Me.seOperationTimeA.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seOperationTimeA.ThousandsSeparator = True
        '
        'RadLabel7
        '
        Me.RadLabel7.Location = New System.Drawing.Point(29, 218)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(81, 18)
        Me.RadLabel7.TabIndex = 21
        Me.RadLabel7.Text = "No. of Persons:"
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(88, 129)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(21, 18)
        Me.RadLabel4.TabIndex = 13
        Me.RadLabel4.Text = "To:"
        '
        'tpTimeToA
        '
        Me.tpTimeToA.Location = New System.Drawing.Point(115, 126)
        Me.tpTimeToA.MaxValue = New Date(9999, 12, 31, 23, 59, 59, 0)
        Me.tpTimeToA.MinValue = New Date(CType(0, Long))
        Me.tpTimeToA.Name = "tpTimeToA"
        Me.tpTimeToA.Size = New System.Drawing.Size(100, 24)
        Me.tpTimeToA.TabIndex = 12
        Me.tpTimeToA.TabStop = False
        Me.tpTimeToA.Value = New Date(2022, 9, 21, 11, 30, 9, 237)
        '
        'tpTimeFromA
        '
        Me.tpTimeFromA.Location = New System.Drawing.Point(115, 96)
        Me.tpTimeFromA.MaxValue = New Date(9999, 12, 31, 23, 59, 59, 0)
        Me.tpTimeFromA.MinValue = New Date(CType(0, Long))
        Me.tpTimeFromA.Name = "tpTimeFromA"
        Me.tpTimeFromA.Size = New System.Drawing.Size(100, 24)
        Me.tpTimeFromA.TabIndex = 10
        Me.tpTimeFromA.TabStop = False
        Me.tpTimeFromA.Value = New Date(2022, 9, 21, 11, 30, 9, 237)
        '
        'chkStatusA
        '
        Me.chkStatusA.Location = New System.Drawing.Point(115, 72)
        Me.chkStatusA.Name = "chkStatusA"
        Me.chkStatusA.Size = New System.Drawing.Size(54, 18)
        Me.chkStatusA.TabIndex = 9
        Me.chkStatusA.Text = "Status"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(75, 98)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(34, 18)
        Me.RadLabel3.TabIndex = 11
        Me.RadLabel3.Text = "From:"
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(78, 15)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(31, 18)
        Me.RadLabel1.TabIndex = 6
        Me.RadLabel1.Text = "Shift:"
        '
        'mcbShiftA
        '
        '
        'mcbShiftA.NestedRadGridView
        '
        Me.mcbShiftA.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbShiftA.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbShiftA.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbShiftA.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbShiftA.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbShiftA.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbShiftA.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbShiftA.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbShiftA.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbShiftA.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbShiftA.EditorControl.Name = "NestedRadGridView"
        Me.mcbShiftA.EditorControl.ReadOnly = True
        Me.mcbShiftA.EditorControl.ShowGroupPanel = False
        Me.mcbShiftA.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbShiftA.EditorControl.TabIndex = 0
        Me.mcbShiftA.Location = New System.Drawing.Point(115, 12)
        Me.mcbShiftA.Name = "mcbShiftA"
        Me.mcbShiftA.Size = New System.Drawing.Size(136, 24)
        Me.mcbShiftA.TabIndex = 4
        Me.mcbShiftA.TabStop = False
        '
        'mcbEmpA
        '
        '
        'mcbEmpA.NestedRadGridView
        '
        Me.mcbEmpA.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbEmpA.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbEmpA.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbEmpA.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbEmpA.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbEmpA.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbEmpA.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbEmpA.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbEmpA.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbEmpA.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.mcbEmpA.EditorControl.Name = "NestedRadGridView"
        Me.mcbEmpA.EditorControl.ReadOnly = True
        Me.mcbEmpA.EditorControl.ShowGroupPanel = False
        Me.mcbEmpA.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbEmpA.EditorControl.TabIndex = 0
        Me.mcbEmpA.Location = New System.Drawing.Point(115, 42)
        Me.mcbEmpA.Name = "mcbEmpA"
        Me.mcbEmpA.Size = New System.Drawing.Size(211, 24)
        Me.mcbEmpA.TabIndex = 5
        Me.mcbEmpA.TabStop = False
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(52, 44)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(57, 18)
        Me.RadLabel2.TabIndex = 7
        Me.RadLabel2.Text = "Employee:"
        '
        'frmDRAddManpower
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(337, 416)
        Me.Controls.Add(Me.btnAddManpower)
        Me.Controls.Add(Me.RadLabel11)
        Me.Controls.Add(Me.mcbShiftA)
        Me.Controls.Add(Me.seSample2A)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.RadLabel10)
        Me.Controls.Add(Me.mcbEmpA)
        Me.Controls.Add(Me.seSample1A)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.RadLabel9)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.seAssyScrapA)
        Me.Controls.Add(Me.chkStatusA)
        Me.Controls.Add(Me.RadLabel8)
        Me.Controls.Add(Me.tpTimeFromA)
        Me.Controls.Add(Me.seGoodQtyA)
        Me.Controls.Add(Me.tpTimeToA)
        Me.Controls.Add(Me.seInterruptionTimeA)
        Me.Controls.Add(Me.RadLabel4)
        Me.Controls.Add(Me.RadLabel6)
        Me.Controls.Add(Me.RadLabel7)
        Me.Controls.Add(Me.RadLabel5)
        Me.Controls.Add(Me.seOperationTimeA)
        Me.Controls.Add(Me.seNoOfPersonsA)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(345, 449)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(345, 449)
        Me.Name = "frmDRAddManpower"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.RootElement.MaxSize = New System.Drawing.Size(345, 449)
        Me.RootElement.MinSize = New System.Drawing.Size(345, 449)
        Me.ShowIcon = False
        Me.Text = "Add Entry"
        CType(Me.btnAddManpower, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seSample2A, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seSample1A, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seAssyScrapA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seGoodQtyA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seInterruptionTimeA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seNoOfPersonsA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seOperationTimeA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tpTimeToA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.tpTimeFromA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkStatusA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbShiftA.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbShiftA.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbShiftA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbEmpA.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbEmpA.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbEmpA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btnAddManpower As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadLabel11 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seSample2A As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel10 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seSample1A As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel9 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seAssyScrapA As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seGoodQtyA As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents seInterruptionTimeA As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seNoOfPersonsA As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents seOperationTimeA As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents tpTimeToA As Telerik.WinControls.UI.RadTimePicker
    Friend WithEvents tpTimeFromA As Telerik.WinControls.UI.RadTimePicker
    Friend WithEvents chkStatusA As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbShiftA As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbEmpA As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
End Class

