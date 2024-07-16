<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProcessAllocation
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmProcessAllocation))
        Dim TableViewDefinition2 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.v = New Telerik.WinControls.UI.RadPanel()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.dtpMonthYear = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.c = New Telerik.WinControls.UI.RadLabel()
        Me.seEndInvQty = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.seSalesQty = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.seProdAmt = New Telerik.WinControls.UI.RadSpinEditor()
        Me.seProdQty = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbAmountType = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRec = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadLabelElement3 = New Telerik.WinControls.UI.RadLabelElement()
        Me.lePermission = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadProgressBarElement1 = New Telerik.WinControls.UI.RadProgressBarElement()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbbRefresh = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator1 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbAddRecord = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbDeleteRecord = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator2 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbImport = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbExport = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator3 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbOptions = New Telerik.WinControls.UI.CommandBarDropDownButton()
        Me.miEnableFiltering = New Telerik.WinControls.UI.RadMenuItem()
        Me.miEnableGrouping = New Telerik.WinControls.UI.RadMenuItem()
        Me.gvData = New Telerik.WinControls.UI.RadGridView()
        Me.bwLoadData = New System.ComponentModel.BackgroundWorker()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        CType(Me.v, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.v.SuspendLayout()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpMonthYear, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.c, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seEndInvQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seSalesQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seProdAmt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seProdQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbAmountType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbAmountType.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbAmountType.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'v
        '
        Me.v.BackColor = System.Drawing.Color.Silver
        Me.v.Controls.Add(Me.RadLabel5)
        Me.v.Controls.Add(Me.dtpMonthYear)
        Me.v.Controls.Add(Me.c)
        Me.v.Controls.Add(Me.seEndInvQty)
        Me.v.Controls.Add(Me.RadLabel4)
        Me.v.Controls.Add(Me.seSalesQty)
        Me.v.Controls.Add(Me.RadLabel3)
        Me.v.Controls.Add(Me.RadLabel2)
        Me.v.Controls.Add(Me.seProdAmt)
        Me.v.Controls.Add(Me.seProdQty)
        Me.v.Controls.Add(Me.RadLabel1)
        Me.v.Controls.Add(Me.mcbAmountType)
        Me.v.Dock = System.Windows.Forms.DockStyle.Top
        Me.v.Location = New System.Drawing.Point(0, 0)
        Me.v.Name = "v"
        Me.v.Size = New System.Drawing.Size(868, 138)
        Me.v.TabIndex = 0
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(376, 72)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(68, 18)
        Me.RadLabel5.TabIndex = 14
        Me.RadLabel5.Text = "Month/Year:"
        '
        'dtpMonthYear
        '
        Me.dtpMonthYear.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtpMonthYear.Location = New System.Drawing.Point(450, 69)
        Me.dtpMonthYear.Name = "dtpMonthYear"
        Me.dtpMonthYear.Size = New System.Drawing.Size(164, 24)
        Me.dtpMonthYear.TabIndex = 13
        Me.dtpMonthYear.TabStop = False
        Me.dtpMonthYear.Text = "Tuesday, September 6, 2022"
        Me.dtpMonthYear.Value = New Date(2022, 9, 6, 10, 11, 16, 132)
        '
        'c
        '
        Me.c.Location = New System.Drawing.Point(378, 41)
        Me.c.Name = "c"
        Me.c.Size = New System.Drawing.Size(66, 18)
        Me.c.TabIndex = 12
        Me.c.Text = "End Inv Qty:"
        '
        'seEndInvQty
        '
        Me.seEndInvQty.DecimalPlaces = 2
        Me.seEndInvQty.Location = New System.Drawing.Point(450, 39)
        Me.seEndInvQty.Name = "seEndInvQty"
        Me.seEndInvQty.ShowUpDownButtons = False
        Me.seEndInvQty.Size = New System.Drawing.Size(116, 24)
        Me.seEndInvQty.TabIndex = 11
        Me.seEndInvQty.ThousandsSeparator = True
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(62, 104)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(55, 18)
        Me.RadLabel4.TabIndex = 10
        Me.RadLabel4.Text = "Sales Qty:"
        '
        'seSalesQty
        '
        Me.seSalesQty.DecimalPlaces = 2
        Me.seSalesQty.Location = New System.Drawing.Point(123, 101)
        Me.seSalesQty.Name = "seSalesQty"
        Me.seSalesQty.ShowUpDownButtons = False
        Me.seSalesQty.Size = New System.Drawing.Size(116, 24)
        Me.seSalesQty.TabIndex = 9
        Me.seSalesQty.ThousandsSeparator = True
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(10, 75)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(107, 18)
        Me.RadLabel3.TabIndex = 8
        Me.RadLabel3.Text = "Production Amount:"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(33, 45)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(84, 18)
        Me.RadLabel2.TabIndex = 7
        Me.RadLabel2.Text = "Production Qty:"
        '
        'seProdAmt
        '
        Me.seProdAmt.DecimalPlaces = 2
        Me.seProdAmt.Location = New System.Drawing.Point(123, 71)
        Me.seProdAmt.Name = "seProdAmt"
        Me.seProdAmt.ShowUpDownButtons = False
        Me.seProdAmt.Size = New System.Drawing.Size(116, 24)
        Me.seProdAmt.TabIndex = 6
        Me.seProdAmt.ThousandsSeparator = True
        '
        'seProdQty
        '
        Me.seProdQty.DecimalPlaces = 2
        Me.seProdQty.Location = New System.Drawing.Point(123, 41)
        Me.seProdQty.Name = "seProdQty"
        Me.seProdQty.ShowUpDownButtons = False
        Me.seProdQty.Size = New System.Drawing.Size(116, 24)
        Me.seProdQty.TabIndex = 5
        Me.seProdQty.ThousandsSeparator = True
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(51, 13)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(66, 18)
        Me.RadLabel1.TabIndex = 4
        Me.RadLabel1.Text = "Description:"
        '
        'mcbAmountType
        '
        '
        'mcbAmountType.NestedRadGridView
        '
        Me.mcbAmountType.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbAmountType.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbAmountType.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbAmountType.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbAmountType.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbAmountType.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbAmountType.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbAmountType.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbAmountType.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbAmountType.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbAmountType.EditorControl.Name = "NestedRadGridView"
        Me.mcbAmountType.EditorControl.ReadOnly = True
        Me.mcbAmountType.EditorControl.ShowGroupPanel = False
        Me.mcbAmountType.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbAmountType.EditorControl.TabIndex = 0
        Me.mcbAmountType.Location = New System.Drawing.Point(123, 11)
        Me.mcbAmountType.Name = "mcbAmountType"
        Me.mcbAmountType.Size = New System.Drawing.Size(225, 24)
        Me.mcbAmountType.TabIndex = 3
        Me.mcbAmountType.TabStop = False
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRec, Me.RadLabelElement3, Me.lePermission, Me.RadProgressBarElement1})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 452)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(868, 24)
        Me.RadStatusStrip1.TabIndex = 1
        '
        'RadLabelElement1
        '
        Me.RadLabelElement1.Name = "RadLabelElement1"
        Me.RadStatusStrip1.SetSpring(Me.RadLabelElement1, False)
        Me.RadLabelElement1.Text = "Records Found:"
        Me.RadLabelElement1.TextWrap = True
        '
        'leCountRec
        '
        Me.leCountRec.Name = "leCountRec"
        Me.RadStatusStrip1.SetSpring(Me.leCountRec, True)
        Me.leCountRec.Text = "0"
        Me.leCountRec.TextWrap = True
        '
        'RadLabelElement3
        '
        Me.RadLabelElement3.Name = "RadLabelElement3"
        Me.RadStatusStrip1.SetSpring(Me.RadLabelElement3, False)
        Me.RadLabelElement3.Text = "Permission:"
        Me.RadLabelElement3.TextWrap = True
        '
        'lePermission
        '
        Me.lePermission.Name = "lePermission"
        Me.RadStatusStrip1.SetSpring(Me.lePermission, False)
        Me.lePermission.Text = "lePermission"
        Me.lePermission.TextWrap = True
        '
        'RadProgressBarElement1
        '
        Me.RadProgressBarElement1.AutoSize = False
        Me.RadProgressBarElement1.Bounds = New System.Drawing.Rectangle(0, 0, 100, 18)
        Me.RadProgressBarElement1.Name = "RadProgressBarElement1"
        Me.RadProgressBarElement1.SeparatorColor1 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorColor2 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorColor3 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorColor4 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorGradientAngle = 0
        Me.RadProgressBarElement1.SeparatorGradientPercentage1 = 0.4!
        Me.RadProgressBarElement1.SeparatorGradientPercentage2 = 0.6!
        Me.RadProgressBarElement1.SeparatorNumberOfColors = 2
        Me.RadStatusStrip1.SetSpring(Me.RadProgressBarElement1, True)
        Me.RadProgressBarElement1.StepWidth = 14
        Me.RadProgressBarElement1.SweepAngle = 90
        Me.RadProgressBarElement1.Text = ""
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 138)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(868, 79)
        Me.RadCommandBar1.TabIndex = 2
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Name = "CommandBarRowElement1"
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1})
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisplayName = "Tool Bar"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbRefresh, Me.CommandBarSeparator1, Me.cbbAddRecord, Me.cbbDeleteRecord, Me.CommandBarSeparator2, Me.cbbImport, Me.cbbExport, Me.CommandBarSeparator3, Me.cbbOptions})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        '
        'cbbRefresh
        '
        Me.cbbRefresh.DisplayName = "Refresh"
        Me.cbbRefresh.DrawText = True
        Me.cbbRefresh.Image = CType(resources.GetObject("cbbRefresh.Image"), System.Drawing.Image)
        Me.cbbRefresh.Name = "cbbRefresh"
        Me.cbbRefresh.Text = "Refresh"
        Me.cbbRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'CommandBarSeparator1
        '
        Me.CommandBarSeparator1.DisplayName = "Separator 1"
        Me.CommandBarSeparator1.Name = "CommandBarSeparator1"
        Me.CommandBarSeparator1.VisibleInOverflowMenu = False
        '
        'cbbAddRecord
        '
        Me.cbbAddRecord.DisplayName = "Add Record"
        Me.cbbAddRecord.DrawText = True
        Me.cbbAddRecord.Image = CType(resources.GetObject("cbbAddRecord.Image"), System.Drawing.Image)
        Me.cbbAddRecord.Name = "cbbAddRecord"
        Me.cbbAddRecord.Text = "Add Record"
        Me.cbbAddRecord.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbDeleteRecord
        '
        Me.cbbDeleteRecord.DisplayName = "Delete Record"
        Me.cbbDeleteRecord.DrawText = True
        Me.cbbDeleteRecord.Image = CType(resources.GetObject("cbbDeleteRecord.Image"), System.Drawing.Image)
        Me.cbbDeleteRecord.Name = "cbbDeleteRecord"
        Me.cbbDeleteRecord.Text = "Delete Record"
        Me.cbbDeleteRecord.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'CommandBarSeparator2
        '
        Me.CommandBarSeparator2.DisplayName = "Separator 2"
        Me.CommandBarSeparator2.Name = "CommandBarSeparator2"
        Me.CommandBarSeparator2.VisibleInOverflowMenu = False
        '
        'cbbImport
        '
        Me.cbbImport.DisplayName = "Import Data"
        Me.cbbImport.DrawText = True
        Me.cbbImport.Image = CType(resources.GetObject("cbbImport.Image"), System.Drawing.Image)
        Me.cbbImport.Name = "cbbImport"
        Me.cbbImport.Text = "Import Data"
        Me.cbbImport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbExport
        '
        Me.cbbExport.DisplayName = "Export Data"
        Me.cbbExport.DrawText = True
        Me.cbbExport.Image = CType(resources.GetObject("cbbExport.Image"), System.Drawing.Image)
        Me.cbbExport.Name = "cbbExport"
        Me.cbbExport.Text = "Export Data"
        Me.cbbExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'CommandBarSeparator3
        '
        Me.CommandBarSeparator3.DisplayName = "Separator 3"
        Me.CommandBarSeparator3.Name = "CommandBarSeparator3"
        Me.CommandBarSeparator3.VisibleInOverflowMenu = False
        '
        'cbbOptions
        '
        Me.cbbOptions.DisplayName = "Options"
        Me.cbbOptions.DrawText = True
        Me.cbbOptions.Image = CType(resources.GetObject("cbbOptions.Image"), System.Drawing.Image)
        Me.cbbOptions.Items.AddRange(New Telerik.WinControls.RadItem() {Me.miEnableFiltering, Me.miEnableGrouping})
        Me.cbbOptions.Name = "cbbOptions"
        Me.cbbOptions.Text = "Options"
        Me.cbbOptions.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'miEnableFiltering
        '
        Me.miEnableFiltering.CheckOnClick = True
        Me.miEnableFiltering.Name = "miEnableFiltering"
        Me.miEnableFiltering.Text = "Enable Filtering"
        '
        'miEnableGrouping
        '
        Me.miEnableGrouping.CheckOnClick = True
        Me.miEnableGrouping.Name = "miEnableGrouping"
        Me.miEnableGrouping.Text = "Enable Grouping"
        '
        'gvData
        '
        Me.gvData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvData.Location = New System.Drawing.Point(0, 217)
        '
        '
        '
        Me.gvData.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.gvData.Name = "gvData"
        Me.gvData.Size = New System.Drawing.Size(868, 235)
        Me.gvData.TabIndex = 3
        '
        'bwLoadData
        '
        Me.bwLoadData.WorkerReportsProgress = True
        '
        'FrmProcessAllocation
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(868, 476)
        Me.Controls.Add(Me.gvData)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.v)
        Me.Name = "FrmProcessAllocation"
        Me.ShowIcon = False
        Me.Text = "Process Allocation"
        CType(Me.v, System.ComponentModel.ISupportInitialize).EndInit()
        Me.v.ResumeLayout(False)
        Me.v.PerformLayout()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpMonthYear, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.c, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seEndInvQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seSalesQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seProdAmt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seProdQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbAmountType.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbAmountType.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbAmountType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents v As Telerik.WinControls.UI.RadPanel
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents gvData As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents leCountRec As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RadLabelElement3 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents lePermission As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RadProgressBarElement1 As Telerik.WinControls.UI.RadProgressBarElement
    Friend WithEvents cbbRefresh As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator1 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbAddRecord As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbDeleteRecord As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator2 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbImport As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbExport As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator3 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbOptions As Telerik.WinControls.UI.CommandBarDropDownButton
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbAmountType As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents seProdAmt As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents seProdQty As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seSalesQty As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents c As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seEndInvQty As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents dtpMonthYear As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents miEnableFiltering As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents miEnableGrouping As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents bwLoadData As System.ComponentModel.BackgroundWorker
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
End Class

