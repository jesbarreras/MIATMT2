<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReportGen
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
        Dim RadListDataItem1 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem2 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim TableViewDefinition3 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim RadListDataItem3 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem4 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim TableViewDefinition4 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.mcbItems = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.gvItems = New Telerik.WinControls.UI.RadGridView()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.btnAdd = New Telerik.WinControls.UI.RadButton()
        Me.btnGenerate = New Telerik.WinControls.UI.RadButton()
        Me.seUSDBudget = New Telerik.WinControls.UI.RadSpinEditor()
        Me.seUSDActual = New Telerik.WinControls.UI.RadSpinEditor()
        Me.sePHPBudget = New Telerik.WinControls.UI.RadSpinEditor()
        Me.sePHPActual = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadGroupBox1 = New Telerik.WinControls.UI.RadGroupBox()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.btnDelete = New Telerik.WinControls.UI.RadButton()
        Me.bwGenerate = New System.ComponentModel.BackgroundWorker()
        Me.RadProgressBar1 = New Telerik.WinControls.UI.RadProgressBar()
        Me.btnAddAll = New Telerik.WinControls.UI.RadButton()
        Me.btnClearAll = New Telerik.WinControls.UI.RadButton()
        Me.bwAdder = New System.ComponentModel.BackgroundWorker()
        Me.RadGroupBox2 = New Telerik.WinControls.UI.RadGroupBox()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.seSRCBudget = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel9 = New Telerik.WinControls.UI.RadLabel()
        Me.seSRCActual = New Telerik.WinControls.UI.RadSpinEditor()
        Me.seBSSActual = New Telerik.WinControls.UI.RadSpinEditor()
        Me.seBSSBudget = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadGroupBox3 = New Telerik.WinControls.UI.RadGroupBox()
        Me.ddCat = New Telerik.WinControls.UI.RadDropDownList()
        Me.btnApply = New Telerik.WinControls.UI.RadButton()
        Me.mcbFilter = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.btnShowReport = New Telerik.WinControls.UI.RadButton()
        Me.ddReportName = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadLabel10 = New Telerik.WinControls.UI.RadLabel()
        Me.RadGridView1 = New Telerik.WinControls.UI.RadGridView()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.dtpAsOf = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.RadLabel12 = New Telerik.WinControls.UI.RadLabel()
        Me.dtpCutOffYear = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.RadLabel11 = New Telerik.WinControls.UI.RadLabel()
        CType(Me.mcbItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbItems.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbItems.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvItems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvItems.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAdd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnGenerate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seUSDBudget, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seUSDActual, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.sePHPBudget, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.sePHPActual, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox1.SuspendLayout()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnDelete, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadProgressBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAddAll, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnClearAll, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox2.SuspendLayout()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seSRCBudget, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seSRCActual, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seBSSActual, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seBSSBudget, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox3.SuspendLayout()
        CType(Me.ddCat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnApply, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbFilter, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbFilter.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbFilter.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnShowReport, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddReportName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGridView1.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpAsOf, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpCutOffYear, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'mcbItems
        '
        '
        'mcbItems.NestedRadGridView
        '
        Me.mcbItems.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbItems.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbItems.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbItems.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbItems.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbItems.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbItems.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbItems.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbItems.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbItems.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbItems.EditorControl.Name = "NestedRadGridView"
        Me.mcbItems.EditorControl.ReadOnly = True
        Me.mcbItems.EditorControl.ShowGroupPanel = False
        Me.mcbItems.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbItems.EditorControl.TabIndex = 0
        Me.mcbItems.Location = New System.Drawing.Point(43, 169)
        Me.mcbItems.Name = "mcbItems"
        Me.mcbItems.Size = New System.Drawing.Size(322, 24)
        Me.mcbItems.TabIndex = 2
        Me.mcbItems.TabStop = False
        '
        'gvItems
        '
        Me.gvItems.Location = New System.Drawing.Point(43, 292)
        '
        '
        '
        Me.gvItems.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.gvItems.Name = "gvItems"
        Me.gvItems.Size = New System.Drawing.Size(617, 205)
        Me.gvItems.TabIndex = 6
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(6, 171)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(31, 18)
        Me.RadLabel1.TabIndex = 2
        Me.RadLabel1.Text = "Item:"
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(44, 199)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(59, 24)
        Me.btnAdd.TabIndex = 3
        Me.btnAdd.Text = "Add"
        '
        'btnGenerate
        '
        Me.btnGenerate.Location = New System.Drawing.Point(44, 513)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(110, 24)
        Me.btnGenerate.TabIndex = 7
        Me.btnGenerate.Text = "Collect Data"
        '
        'seUSDBudget
        '
        Me.seUSDBudget.DecimalPlaces = 2
        Me.seUSDBudget.Location = New System.Drawing.Point(108, 21)
        Me.seUSDBudget.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seUSDBudget.Minimum = New Decimal(New Integer() {999999, 0, 0, -2147483648})
        Me.seUSDBudget.Name = "seUSDBudget"
        Me.seUSDBudget.ShowUpDownButtons = False
        Me.seUSDBudget.Size = New System.Drawing.Size(75, 24)
        Me.seUSDBudget.TabIndex = 0
        Me.seUSDBudget.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seUSDBudget.ThousandsSeparator = True
        '
        'seUSDActual
        '
        Me.seUSDActual.DecimalPlaces = 2
        Me.seUSDActual.Location = New System.Drawing.Point(108, 51)
        Me.seUSDActual.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seUSDActual.Minimum = New Decimal(New Integer() {999999, 0, 0, -2147483648})
        Me.seUSDActual.Name = "seUSDActual"
        Me.seUSDActual.ShowUpDownButtons = False
        Me.seUSDActual.Size = New System.Drawing.Size(75, 24)
        Me.seUSDActual.TabIndex = 1
        Me.seUSDActual.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seUSDActual.ThousandsSeparator = True
        '
        'sePHPBudget
        '
        Me.sePHPBudget.DecimalPlaces = 2
        Me.sePHPBudget.Location = New System.Drawing.Point(108, 81)
        Me.sePHPBudget.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.sePHPBudget.Minimum = New Decimal(New Integer() {999999, 0, 0, -2147483648})
        Me.sePHPBudget.Name = "sePHPBudget"
        Me.sePHPBudget.ShowUpDownButtons = False
        Me.sePHPBudget.Size = New System.Drawing.Size(75, 24)
        Me.sePHPBudget.TabIndex = 2
        Me.sePHPBudget.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.sePHPBudget.ThousandsSeparator = True
        '
        'sePHPActual
        '
        Me.sePHPActual.DecimalPlaces = 2
        Me.sePHPActual.Location = New System.Drawing.Point(108, 111)
        Me.sePHPActual.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.sePHPActual.Minimum = New Decimal(New Integer() {999999, 0, 0, -2147483648})
        Me.sePHPActual.Name = "sePHPActual"
        Me.sePHPActual.ShowUpDownButtons = False
        Me.sePHPActual.Size = New System.Drawing.Size(75, 24)
        Me.sePHPActual.TabIndex = 3
        Me.sePHPActual.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.sePHPActual.ThousandsSeparator = True
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(33, 24)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(69, 18)
        Me.RadLabel2.TabIndex = 10
        Me.RadLabel2.Text = "USD Budget:"
        '
        'RadGroupBox1
        '
        Me.RadGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox1.Controls.Add(Me.RadLabel5)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel4)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel3)
        Me.RadGroupBox1.Controls.Add(Me.seUSDBudget)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel2)
        Me.RadGroupBox1.Controls.Add(Me.seUSDActual)
        Me.RadGroupBox1.Controls.Add(Me.sePHPActual)
        Me.RadGroupBox1.Controls.Add(Me.sePHPBudget)
        Me.RadGroupBox1.HeaderMargin = New System.Windows.Forms.Padding(1)
        Me.RadGroupBox1.HeaderText = "Forex Rate:"
        Me.RadGroupBox1.Location = New System.Drawing.Point(43, 6)
        Me.RadGroupBox1.Name = "RadGroupBox1"
        Me.RadGroupBox1.Size = New System.Drawing.Size(203, 148)
        Me.RadGroupBox1.TabIndex = 0
        Me.RadGroupBox1.Text = "Forex Rate:"
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(38, 115)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(64, 18)
        Me.RadLabel5.TabIndex = 13
        Me.RadLabel5.Text = "PHP Actual:"
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(34, 85)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(68, 18)
        Me.RadLabel4.TabIndex = 12
        Me.RadLabel4.Text = "PHP Budget:"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(37, 54)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(65, 18)
        Me.RadLabel3.TabIndex = 11
        Me.RadLabel3.Text = "USD Actual:"
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(174, 199)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(59, 24)
        Me.btnDelete.TabIndex = 5
        Me.btnDelete.Text = "Delete"
        '
        'bwGenerate
        '
        Me.bwGenerate.WorkerReportsProgress = True
        '
        'RadProgressBar1
        '
        Me.RadProgressBar1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.RadProgressBar1.Location = New System.Drawing.Point(0, 559)
        Me.RadProgressBar1.Name = "RadProgressBar1"
        Me.RadProgressBar1.Size = New System.Drawing.Size(696, 24)
        Me.RadProgressBar1.TabIndex = 9
        '
        'btnAddAll
        '
        Me.btnAddAll.Location = New System.Drawing.Point(109, 199)
        Me.btnAddAll.Name = "btnAddAll"
        Me.btnAddAll.Size = New System.Drawing.Size(59, 24)
        Me.btnAddAll.TabIndex = 4
        Me.btnAddAll.Text = "Add All"
        '
        'btnClearAll
        '
        Me.btnClearAll.Location = New System.Drawing.Point(239, 199)
        Me.btnClearAll.Name = "btnClearAll"
        Me.btnClearAll.Size = New System.Drawing.Size(59, 24)
        Me.btnClearAll.TabIndex = 6
        Me.btnClearAll.Text = "Clear All"
        '
        'bwAdder
        '
        Me.bwAdder.WorkerReportsProgress = True
        '
        'RadGroupBox2
        '
        Me.RadGroupBox2.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox2.Controls.Add(Me.RadLabel6)
        Me.RadGroupBox2.Controls.Add(Me.RadLabel7)
        Me.RadGroupBox2.Controls.Add(Me.RadLabel8)
        Me.RadGroupBox2.Controls.Add(Me.seSRCBudget)
        Me.RadGroupBox2.Controls.Add(Me.RadLabel9)
        Me.RadGroupBox2.Controls.Add(Me.seSRCActual)
        Me.RadGroupBox2.Controls.Add(Me.seBSSActual)
        Me.RadGroupBox2.Controls.Add(Me.seBSSBudget)
        Me.RadGroupBox2.HeaderMargin = New System.Windows.Forms.Padding(1)
        Me.RadGroupBox2.HeaderText = "Fixed Expense Percentage:"
        Me.RadGroupBox2.Location = New System.Drawing.Point(273, 6)
        Me.RadGroupBox2.Name = "RadGroupBox2"
        Me.RadGroupBox2.Size = New System.Drawing.Size(203, 148)
        Me.RadGroupBox2.TabIndex = 1
        Me.RadGroupBox2.Text = "Fixed Expense Percentage:"
        '
        'RadLabel6
        '
        Me.RadLabel6.Location = New System.Drawing.Point(40, 114)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(62, 18)
        Me.RadLabel6.TabIndex = 13
        Me.RadLabel6.Text = "BSS Actual:"
        '
        'RadLabel7
        '
        Me.RadLabel7.Location = New System.Drawing.Point(36, 85)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(66, 18)
        Me.RadLabel7.TabIndex = 12
        Me.RadLabel7.Text = "BSS Budget:"
        '
        'RadLabel8
        '
        Me.RadLabel8.Location = New System.Drawing.Point(39, 55)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(63, 18)
        Me.RadLabel8.TabIndex = 11
        Me.RadLabel8.Text = "SRC Actual:"
        '
        'seSRCBudget
        '
        Me.seSRCBudget.DecimalPlaces = 4
        Me.seSRCBudget.Location = New System.Drawing.Point(108, 21)
        Me.seSRCBudget.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seSRCBudget.Minimum = New Decimal(New Integer() {999999, 0, 0, -2147483648})
        Me.seSRCBudget.Name = "seSRCBudget"
        Me.seSRCBudget.ShowUpDownButtons = False
        Me.seSRCBudget.Size = New System.Drawing.Size(75, 24)
        Me.seSRCBudget.TabIndex = 0
        Me.seSRCBudget.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seSRCBudget.ThousandsSeparator = True
        '
        'RadLabel9
        '
        Me.RadLabel9.Location = New System.Drawing.Point(34, 24)
        Me.RadLabel9.Name = "RadLabel9"
        Me.RadLabel9.Size = New System.Drawing.Size(68, 18)
        Me.RadLabel9.TabIndex = 10
        Me.RadLabel9.Text = "SRC Budget:"
        '
        'seSRCActual
        '
        Me.seSRCActual.DecimalPlaces = 4
        Me.seSRCActual.Location = New System.Drawing.Point(108, 51)
        Me.seSRCActual.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seSRCActual.Minimum = New Decimal(New Integer() {999999, 0, 0, -2147483648})
        Me.seSRCActual.Name = "seSRCActual"
        Me.seSRCActual.ShowUpDownButtons = False
        Me.seSRCActual.Size = New System.Drawing.Size(75, 24)
        Me.seSRCActual.TabIndex = 1
        Me.seSRCActual.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seSRCActual.ThousandsSeparator = True
        '
        'seBSSActual
        '
        Me.seBSSActual.DecimalPlaces = 4
        Me.seBSSActual.Location = New System.Drawing.Point(108, 111)
        Me.seBSSActual.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seBSSActual.Minimum = New Decimal(New Integer() {999999, 0, 0, -2147483648})
        Me.seBSSActual.Name = "seBSSActual"
        Me.seBSSActual.ShowUpDownButtons = False
        Me.seBSSActual.Size = New System.Drawing.Size(75, 24)
        Me.seBSSActual.TabIndex = 3
        Me.seBSSActual.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seBSSActual.ThousandsSeparator = True
        '
        'seBSSBudget
        '
        Me.seBSSBudget.DecimalPlaces = 4
        Me.seBSSBudget.Location = New System.Drawing.Point(108, 81)
        Me.seBSSBudget.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seBSSBudget.Minimum = New Decimal(New Integer() {999999, 0, 0, -2147483648})
        Me.seBSSBudget.Name = "seBSSBudget"
        Me.seBSSBudget.ShowUpDownButtons = False
        Me.seBSSBudget.Size = New System.Drawing.Size(75, 24)
        Me.seBSSBudget.TabIndex = 2
        Me.seBSSBudget.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.seBSSBudget.ThousandsSeparator = True
        '
        'RadGroupBox3
        '
        Me.RadGroupBox3.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox3.Controls.Add(Me.ddCat)
        Me.RadGroupBox3.Controls.Add(Me.btnApply)
        Me.RadGroupBox3.Controls.Add(Me.mcbFilter)
        Me.RadGroupBox3.HeaderMargin = New System.Windows.Forms.Padding(1)
        Me.RadGroupBox3.HeaderText = "Filter"
        Me.RadGroupBox3.Location = New System.Drawing.Point(381, 169)
        Me.RadGroupBox3.Name = "RadGroupBox3"
        Me.RadGroupBox3.Size = New System.Drawing.Size(279, 85)
        Me.RadGroupBox3.TabIndex = 10
        Me.RadGroupBox3.Text = "Filter"
        '
        'ddCat
        '
        Me.ddCat.DropDownAnimationEnabled = True
        Me.ddCat.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        RadListDataItem1.Text = "FG"
        RadListDataItem2.Text = "WP"
        Me.ddCat.Items.Add(RadListDataItem1)
        Me.ddCat.Items.Add(RadListDataItem2)
        Me.ddCat.Location = New System.Drawing.Point(16, 23)
        Me.ddCat.Name = "ddCat"
        Me.ddCat.Size = New System.Drawing.Size(181, 24)
        Me.ddCat.TabIndex = 12
        Me.ddCat.Text = "FG"
        '
        'btnApply
        '
        Me.btnApply.Location = New System.Drawing.Point(208, 53)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(62, 24)
        Me.btnApply.TabIndex = 11
        Me.btnApply.Text = "Apply"
        '
        'mcbFilter
        '
        Me.mcbFilter.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        '
        'mcbFilter.NestedRadGridView
        '
        Me.mcbFilter.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbFilter.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbFilter.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbFilter.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbFilter.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbFilter.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbFilter.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbFilter.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbFilter.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbFilter.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition3
        Me.mcbFilter.EditorControl.Name = "NestedRadGridView"
        Me.mcbFilter.EditorControl.ReadOnly = True
        Me.mcbFilter.EditorControl.ShowGroupPanel = False
        Me.mcbFilter.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbFilter.EditorControl.TabIndex = 0
        Me.mcbFilter.Location = New System.Drawing.Point(16, 53)
        Me.mcbFilter.Name = "mcbFilter"
        Me.mcbFilter.Size = New System.Drawing.Size(181, 24)
        Me.mcbFilter.TabIndex = 0
        Me.mcbFilter.TabStop = False
        '
        'btnShowReport
        '
        Me.btnShowReport.Location = New System.Drawing.Point(550, 513)
        Me.btnShowReport.Name = "btnShowReport"
        Me.btnShowReport.Size = New System.Drawing.Size(110, 24)
        Me.btnShowReport.TabIndex = 11
        Me.btnShowReport.Text = "Show Report"
        '
        'ddReportName
        '
        Me.ddReportName.DropDownAnimationEnabled = True
        Me.ddReportName.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        RadListDataItem3.Text = "All"
        RadListDataItem4.Text = "Summary"
        Me.ddReportName.Items.Add(RadListDataItem3)
        Me.ddReportName.Items.Add(RadListDataItem4)
        Me.ddReportName.Location = New System.Drawing.Point(381, 513)
        Me.ddReportName.Name = "ddReportName"
        Me.ddReportName.Size = New System.Drawing.Size(163, 24)
        Me.ddReportName.TabIndex = 12
        Me.ddReportName.Text = "Summary"
        '
        'RadLabel10
        '
        Me.RadLabel10.Location = New System.Drawing.Point(333, 516)
        Me.RadLabel10.Name = "RadLabel10"
        Me.RadLabel10.Size = New System.Drawing.Size(42, 18)
        Me.RadLabel10.TabIndex = 13
        Me.RadLabel10.Text = "Report:"
        '
        'RadGridView1
        '
        Me.RadGridView1.Location = New System.Drawing.Point(5, 235)
        '
        '
        '
        Me.RadGridView1.MasterTemplate.MultiSelect = True
        Me.RadGridView1.MasterTemplate.ViewDefinition = TableViewDefinition4
        Me.RadGridView1.Name = "RadGridView1"
        Me.RadGridView1.Size = New System.Drawing.Size(32, 19)
        Me.RadGridView1.TabIndex = 14
        Me.RadGridView1.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(546, 72)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 15
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'dtpAsOf
        '
        Me.dtpAsOf.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtpAsOf.Location = New System.Drawing.Point(536, 262)
        Me.dtpAsOf.Name = "dtpAsOf"
        Me.dtpAsOf.Size = New System.Drawing.Size(124, 24)
        Me.dtpAsOf.TabIndex = 17
        Me.dtpAsOf.TabStop = False
        Me.dtpAsOf.Text = "Tuesday, May 30, 2023"
        Me.dtpAsOf.Value = New Date(2023, 5, 30, 8, 18, 21, 703)
        '
        'RadLabel12
        '
        Me.RadLabel12.Location = New System.Drawing.Point(380, 266)
        Me.RadLabel12.Name = "RadLabel12"
        Me.RadLabel12.Size = New System.Drawing.Size(146, 18)
        Me.RadLabel12.TabIndex = 19
        Me.RadLabel12.Text = "Actual Effectivity Date As of:"
        '
        'dtpCutOffYear
        '
        Me.dtpCutOffYear.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtpCutOffYear.Location = New System.Drawing.Point(174, 262)
        Me.dtpCutOffYear.Name = "dtpCutOffYear"
        Me.dtpCutOffYear.Size = New System.Drawing.Size(106, 24)
        Me.dtpCutOffYear.TabIndex = 20
        Me.dtpCutOffYear.TabStop = False
        Me.dtpCutOffYear.Text = "Tuesday, May 30, 2023"
        Me.dtpCutOffYear.Value = New Date(2023, 5, 30, 8, 18, 21, 703)
        '
        'RadLabel11
        '
        Me.RadLabel11.Location = New System.Drawing.Point(44, 265)
        Me.RadLabel11.Name = "RadLabel11"
        Me.RadLabel11.Size = New System.Drawing.Size(125, 18)
        Me.RadLabel11.TabIndex = 21
        Me.RadLabel11.Text = "Item Code Cut Off Year:"
        '
        'FrmReportGen
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(696, 583)
        Me.Controls.Add(Me.RadLabel11)
        Me.Controls.Add(Me.dtpCutOffYear)
        Me.Controls.Add(Me.RadLabel12)
        Me.Controls.Add(Me.dtpAsOf)
        Me.Controls.Add(Me.RadGridView1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.RadLabel10)
        Me.Controls.Add(Me.ddReportName)
        Me.Controls.Add(Me.btnShowReport)
        Me.Controls.Add(Me.RadGroupBox3)
        Me.Controls.Add(Me.RadGroupBox2)
        Me.Controls.Add(Me.btnClearAll)
        Me.Controls.Add(Me.btnAddAll)
        Me.Controls.Add(Me.RadProgressBar1)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.RadGroupBox1)
        Me.Controls.Add(Me.btnGenerate)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.gvItems)
        Me.Controls.Add(Me.mcbItems)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmReportGen"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Report Generator"
        CType(Me.mcbItems.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbItems.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvItems.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvItems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAdd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnGenerate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seUSDBudget, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seUSDActual, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.sePHPBudget, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.sePHPActual, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox1.ResumeLayout(False)
        Me.RadGroupBox1.PerformLayout()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnDelete, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadProgressBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAddAll, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnClearAll, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox2.ResumeLayout(False)
        Me.RadGroupBox2.PerformLayout()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seSRCBudget, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seSRCActual, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seBSSActual, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seBSSBudget, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox3.ResumeLayout(False)
        Me.RadGroupBox3.PerformLayout()
        CType(Me.ddCat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnApply, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbFilter.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbFilter.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbFilter, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnShowReport, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddReportName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGridView1.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpAsOf, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpCutOffYear, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents mcbItems As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents gvItems As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnAdd As Telerik.WinControls.UI.RadButton
    Friend WithEvents btnGenerate As Telerik.WinControls.UI.RadButton
    Friend WithEvents seUSDBudget As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents seUSDActual As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents sePHPBudget As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents sePHPActual As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadGroupBox1 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnDelete As Telerik.WinControls.UI.RadButton
    Friend WithEvents bwGenerate As System.ComponentModel.BackgroundWorker
    Friend WithEvents RadProgressBar1 As Telerik.WinControls.UI.RadProgressBar
    Friend WithEvents btnAddAll As Telerik.WinControls.UI.RadButton
    Friend WithEvents btnClearAll As Telerik.WinControls.UI.RadButton
    Friend WithEvents bwAdder As System.ComponentModel.BackgroundWorker
    Friend WithEvents RadGroupBox2 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seSRCBudget As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel9 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seSRCActual As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents seBSSActual As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents seBSSBudget As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadGroupBox3 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents btnApply As Telerik.WinControls.UI.RadButton
    Friend WithEvents mcbFilter As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents btnShowReport As Telerik.WinControls.UI.RadButton
    Friend WithEvents ddReportName As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadLabel10 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadGridView1 As Telerik.WinControls.UI.RadGridView
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents Button1 As Button
    Friend WithEvents ddCat As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents dtpAsOf As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents RadLabel12 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents dtpCutOffYear As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents RadLabel11 As Telerik.WinControls.UI.RadLabel
End Class

