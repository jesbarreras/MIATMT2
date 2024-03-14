<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmJournalEntry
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmJournalEntry))
        Dim TableViewDefinition6 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadPanel1 = New Telerik.WinControls.UI.RadPanel()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbCreditAccount = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbDebitAccount = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.txtJournalEntry = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbActivity = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbTypeOfEntry = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbTypeOfAmount = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbbRefresh = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator2 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbAdd = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbDelete = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator3 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbImport = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbExport = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator4 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbddOptions = New Telerik.WinControls.UI.CommandBarDropDownButton()
        Me.miEnableFiltering = New Telerik.WinControls.UI.RadMenuItem()
        Me.miEnableGrouping = New Telerik.WinControls.UI.RadMenuItem()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRec = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadLabelElement3 = New Telerik.WinControls.UI.RadLabelElement()
        Me.lePermission = New Telerik.WinControls.UI.RadLabelElement()
        Me.CommandBarSeparator1 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.RadProgressBarElement1 = New Telerik.WinControls.UI.RadProgressBarElement()
        Me.gvData = New Telerik.WinControls.UI.RadGridView()
        Me.bwLoadData = New System.ComponentModel.BackgroundWorker()
        Me.bwDelete = New System.ComponentModel.BackgroundWorker()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel1.SuspendLayout()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbCreditAccount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbCreditAccount.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbCreditAccount.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbDebitAccount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbDebitAccount.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbDebitAccount.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtJournalEntry, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbActivity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbActivity.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbActivity.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTypeOfEntry, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTypeOfEntry.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTypeOfEntry.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTypeOfAmount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTypeOfAmount.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTypeOfAmount.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadPanel1
        '
        Me.RadPanel1.AutoScroll = True
        Me.RadPanel1.BackColor = System.Drawing.Color.Silver
        Me.RadPanel1.Controls.Add(Me.RadLabel6)
        Me.RadPanel1.Controls.Add(Me.RadLabel5)
        Me.RadPanel1.Controls.Add(Me.mcbCreditAccount)
        Me.RadPanel1.Controls.Add(Me.mcbDebitAccount)
        Me.RadPanel1.Controls.Add(Me.RadLabel4)
        Me.RadPanel1.Controls.Add(Me.txtJournalEntry)
        Me.RadPanel1.Controls.Add(Me.RadLabel3)
        Me.RadPanel1.Controls.Add(Me.RadLabel2)
        Me.RadPanel1.Controls.Add(Me.RadLabel1)
        Me.RadPanel1.Controls.Add(Me.mcbActivity)
        Me.RadPanel1.Controls.Add(Me.mcbTypeOfEntry)
        Me.RadPanel1.Controls.Add(Me.mcbTypeOfAmount)
        Me.RadPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadPanel1.Location = New System.Drawing.Point(0, 0)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(786, 111)
        Me.RadPanel1.TabIndex = 0
        '
        'RadLabel6
        '
        Me.RadLabel6.Location = New System.Drawing.Point(361, 75)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(83, 18)
        Me.RadLabel6.TabIndex = 11
        Me.RadLabel6.Text = "Credit Account:"
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(364, 45)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(80, 18)
        Me.RadLabel5.TabIndex = 10
        Me.RadLabel5.Text = "Debit Account:"
        '
        'mcbCreditAccount
        '
        '
        'mcbCreditAccount.NestedRadGridView
        '
        Me.mcbCreditAccount.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbCreditAccount.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbCreditAccount.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbCreditAccount.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbCreditAccount.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbCreditAccount.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbCreditAccount.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbCreditAccount.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbCreditAccount.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbCreditAccount.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbCreditAccount.EditorControl.Name = "NestedRadGridView"
        Me.mcbCreditAccount.EditorControl.ReadOnly = True
        Me.mcbCreditAccount.EditorControl.ShowGroupPanel = False
        Me.mcbCreditAccount.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbCreditAccount.EditorControl.TabIndex = 0
        Me.mcbCreditAccount.Location = New System.Drawing.Point(450, 72)
        Me.mcbCreditAccount.Name = "mcbCreditAccount"
        Me.mcbCreditAccount.Size = New System.Drawing.Size(248, 24)
        Me.mcbCreditAccount.TabIndex = 9
        Me.mcbCreditAccount.TabStop = False
        '
        'mcbDebitAccount
        '
        '
        'mcbDebitAccount.NestedRadGridView
        '
        Me.mcbDebitAccount.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbDebitAccount.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbDebitAccount.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbDebitAccount.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbDebitAccount.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbDebitAccount.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbDebitAccount.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbDebitAccount.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbDebitAccount.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbDebitAccount.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.mcbDebitAccount.EditorControl.Name = "NestedRadGridView"
        Me.mcbDebitAccount.EditorControl.ReadOnly = True
        Me.mcbDebitAccount.EditorControl.ShowGroupPanel = False
        Me.mcbDebitAccount.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbDebitAccount.EditorControl.TabIndex = 0
        Me.mcbDebitAccount.Location = New System.Drawing.Point(450, 42)
        Me.mcbDebitAccount.Name = "mcbDebitAccount"
        Me.mcbDebitAccount.Size = New System.Drawing.Size(248, 24)
        Me.mcbDebitAccount.TabIndex = 8
        Me.mcbDebitAccount.TabStop = False
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(371, 17)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(73, 18)
        Me.RadLabel4.TabIndex = 7
        Me.RadLabel4.Text = "Journal Entry:"
        '
        'txtJournalEntry
        '
        Me.txtJournalEntry.Location = New System.Drawing.Point(450, 14)
        Me.txtJournalEntry.Name = "txtJournalEntry"
        Me.txtJournalEntry.Size = New System.Drawing.Size(324, 24)
        Me.txtJournalEntry.TabIndex = 6
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(27, 45)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(74, 18)
        Me.RadLabel3.TabIndex = 5
        Me.RadLabel3.Text = "Type of Entry:"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(12, 14)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(89, 18)
        Me.RadLabel2.TabIndex = 4
        Me.RadLabel2.Text = "Type of Amount:"
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(56, 75)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(45, 18)
        Me.RadLabel1.TabIndex = 3
        Me.RadLabel1.Text = "Activity:"
        '
        'mcbActivity
        '
        '
        'mcbActivity.NestedRadGridView
        '
        Me.mcbActivity.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbActivity.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbActivity.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbActivity.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbActivity.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbActivity.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbActivity.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbActivity.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbActivity.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbActivity.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition3
        Me.mcbActivity.EditorControl.Name = "NestedRadGridView"
        Me.mcbActivity.EditorControl.ReadOnly = True
        Me.mcbActivity.EditorControl.ShowGroupPanel = False
        Me.mcbActivity.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbActivity.EditorControl.TabIndex = 0
        Me.mcbActivity.Location = New System.Drawing.Point(107, 72)
        Me.mcbActivity.Name = "mcbActivity"
        Me.mcbActivity.Size = New System.Drawing.Size(248, 24)
        Me.mcbActivity.TabIndex = 2
        Me.mcbActivity.TabStop = False
        '
        'mcbTypeOfEntry
        '
        '
        'mcbTypeOfEntry.NestedRadGridView
        '
        Me.mcbTypeOfEntry.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbTypeOfEntry.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbTypeOfEntry.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbTypeOfEntry.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbTypeOfEntry.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbTypeOfEntry.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbTypeOfEntry.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbTypeOfEntry.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbTypeOfEntry.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbTypeOfEntry.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition4
        Me.mcbTypeOfEntry.EditorControl.Name = "NestedRadGridView"
        Me.mcbTypeOfEntry.EditorControl.ReadOnly = True
        Me.mcbTypeOfEntry.EditorControl.ShowGroupPanel = False
        Me.mcbTypeOfEntry.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbTypeOfEntry.EditorControl.TabIndex = 0
        Me.mcbTypeOfEntry.Location = New System.Drawing.Point(107, 42)
        Me.mcbTypeOfEntry.Name = "mcbTypeOfEntry"
        Me.mcbTypeOfEntry.Size = New System.Drawing.Size(248, 24)
        Me.mcbTypeOfEntry.TabIndex = 1
        Me.mcbTypeOfEntry.TabStop = False
        '
        'mcbTypeOfAmount
        '
        '
        'mcbTypeOfAmount.NestedRadGridView
        '
        Me.mcbTypeOfAmount.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbTypeOfAmount.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbTypeOfAmount.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbTypeOfAmount.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbTypeOfAmount.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbTypeOfAmount.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbTypeOfAmount.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbTypeOfAmount.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbTypeOfAmount.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbTypeOfAmount.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition5
        Me.mcbTypeOfAmount.EditorControl.Name = "NestedRadGridView"
        Me.mcbTypeOfAmount.EditorControl.ReadOnly = True
        Me.mcbTypeOfAmount.EditorControl.ShowGroupPanel = False
        Me.mcbTypeOfAmount.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbTypeOfAmount.EditorControl.TabIndex = 0
        Me.mcbTypeOfAmount.Location = New System.Drawing.Point(107, 12)
        Me.mcbTypeOfAmount.Name = "mcbTypeOfAmount"
        Me.mcbTypeOfAmount.Size = New System.Drawing.Size(248, 24)
        Me.mcbTypeOfAmount.TabIndex = 0
        Me.mcbTypeOfAmount.TabStop = False
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 111)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(786, 54)
        Me.RadCommandBar1.TabIndex = 1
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
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbRefresh, Me.CommandBarSeparator2, Me.cbbAdd, Me.cbbDelete, Me.CommandBarSeparator3, Me.cbbImport, Me.cbbExport, Me.CommandBarSeparator4, Me.cbddOptions})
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
        'CommandBarSeparator2
        '
        Me.CommandBarSeparator2.DisplayName = "Separator 1"
        Me.CommandBarSeparator2.Name = "CommandBarSeparator2"
        Me.CommandBarSeparator2.VisibleInOverflowMenu = False
        '
        'cbbAdd
        '
        Me.cbbAdd.DisplayName = "Add Record"
        Me.cbbAdd.DrawText = True
        Me.cbbAdd.Image = CType(resources.GetObject("cbbAdd.Image"), System.Drawing.Image)
        Me.cbbAdd.Name = "cbbAdd"
        Me.cbbAdd.Text = "Add Record"
        Me.cbbAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbDelete
        '
        Me.cbbDelete.DisplayName = "Delete Record"
        Me.cbbDelete.DrawText = True
        Me.cbbDelete.Image = CType(resources.GetObject("cbbDelete.Image"), System.Drawing.Image)
        Me.cbbDelete.Name = "cbbDelete"
        Me.cbbDelete.Text = "Delete Record"
        Me.cbbDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'CommandBarSeparator3
        '
        Me.CommandBarSeparator3.DisplayName = "Separator 2"
        Me.CommandBarSeparator3.Name = "CommandBarSeparator3"
        Me.CommandBarSeparator3.VisibleInOverflowMenu = False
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
        'CommandBarSeparator4
        '
        Me.CommandBarSeparator4.DisplayName = "Separator 3"
        Me.CommandBarSeparator4.Name = "CommandBarSeparator4"
        Me.CommandBarSeparator4.VisibleInOverflowMenu = False
        '
        'cbddOptions
        '
        Me.cbddOptions.DisplayName = "Options"
        Me.cbddOptions.DrawText = True
        Me.cbddOptions.Image = CType(resources.GetObject("cbddOptions.Image"), System.Drawing.Image)
        Me.cbddOptions.Items.AddRange(New Telerik.WinControls.RadItem() {Me.miEnableFiltering, Me.miEnableGrouping})
        Me.cbddOptions.Name = "cbddOptions"
        Me.cbddOptions.Text = "Options"
        Me.cbddOptions.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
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
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRec, Me.RadLabelElement3, Me.lePermission, Me.CommandBarSeparator1, Me.RadProgressBarElement1})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 428)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(786, 24)
        Me.RadStatusStrip1.TabIndex = 2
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
        'CommandBarSeparator1
        '
        Me.CommandBarSeparator1.Name = "CommandBarSeparator1"
        Me.RadStatusStrip1.SetSpring(Me.CommandBarSeparator1, False)
        Me.CommandBarSeparator1.VisibleInOverflowMenu = False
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
        Me.RadStatusStrip1.SetSpring(Me.RadProgressBarElement1, False)
        Me.RadProgressBarElement1.StepWidth = 14
        Me.RadProgressBarElement1.SweepAngle = 90
        Me.RadProgressBarElement1.Text = ""
        '
        'gvData
        '
        Me.gvData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvData.Location = New System.Drawing.Point(0, 165)
        '
        '
        '
        Me.gvData.MasterTemplate.ViewDefinition = TableViewDefinition6
        Me.gvData.Name = "gvData"
        Me.gvData.Size = New System.Drawing.Size(786, 263)
        Me.gvData.TabIndex = 3
        '
        'bwLoadData
        '
        '
        'bwDelete
        '
        Me.bwDelete.WorkerReportsProgress = True
        '
        'FrmJournalEntry
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(786, 452)
        Me.Controls.Add(Me.gvData)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.Controls.Add(Me.RadPanel1)
        Me.Name = "FrmJournalEntry"
        Me.ShowIcon = False
        Me.Text = "Journal Entry"
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel1.ResumeLayout(False)
        Me.RadPanel1.PerformLayout()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbCreditAccount.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbCreditAccount.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbCreditAccount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbDebitAccount.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbDebitAccount.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbDebitAccount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtJournalEntry, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbActivity.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbActivity.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbActivity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTypeOfEntry.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTypeOfEntry.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTypeOfEntry, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTypeOfAmount.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTypeOfAmount.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTypeOfAmount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RadPanel1 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents gvData As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents leCountRec As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RadLabelElement3 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents lePermission As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents CommandBarSeparator1 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents RadProgressBarElement1 As Telerik.WinControls.UI.RadProgressBarElement
    Friend WithEvents cbbRefresh As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator2 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbAdd As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbDelete As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator3 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbImport As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbExport As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator4 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbddOptions As Telerik.WinControls.UI.CommandBarDropDownButton
    Friend WithEvents mcbActivity As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbTypeOfEntry As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbTypeOfAmount As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbCreditAccount As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbDebitAccount As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtJournalEntry As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents miEnableFiltering As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents miEnableGrouping As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents bwLoadData As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwDelete As System.ComponentModel.BackgroundWorker
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
End Class

