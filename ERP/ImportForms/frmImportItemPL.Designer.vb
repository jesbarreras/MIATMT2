<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmImportItemPL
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmImportItemPL))
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition2 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition3 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition4 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition6 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition5 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbtgCustom = New Telerik.WinControls.UI.CommandBarToggleButton()
        Me.CommandBarSeparator4 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbLoadCSVData = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbStartImport = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator1 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbDeleteSelected = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator2 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbClearList = New Telerik.WinControls.UI.CommandBarButton()
        Me.lblError = New Telerik.WinControls.UI.CommandBarLabel()
        Me.CommandBarSeparator3 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbPutPONumber = New Telerik.WinControls.UI.CommandBarButton()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRec = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadProgressBarElement1 = New Telerik.WinControls.UI.RadProgressBarElement()
        Me.gvData = New Telerik.WinControls.UI.RadGridView()
        Me.txtCustomer = New Telerik.WinControls.UI.RadTextBox()
        Me.txtId = New Telerik.WinControls.UI.RadTextBox()
        Me.bwSave = New System.ComponentModel.BackgroundWorker()
        Me.RadPanel1 = New Telerik.WinControls.UI.RadPanel()
        Me.mcbPalletSizePreset = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.chkEnablePalletNo = New Telerik.WinControls.UI.RadCheckBox()
        Me.RadLabel15 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbPalletNo = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.ddBoxType = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadLabel14 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbBoxSizePreset = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel12 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel13 = New Telerik.WinControls.UI.RadLabel()
        Me.ddPalletType = New Telerik.WinControls.UI.RadDropDownList()
        Me.panelPath = New Telerik.WinControls.UI.RadPanel()
        Me.bePath = New Telerik.WinControls.UI.RadBrowseEditor()
        Me.lblPath = New Telerik.WinControls.UI.RadLabel()
        Me.gvChecking = New Telerik.WinControls.UI.RadGridView()
        Me.RadPageView1 = New Telerik.WinControls.UI.RadPageView()
        Me.RadPageViewPage1 = New Telerik.WinControls.UI.RadPageViewPage()
        Me.RadPageViewPage2 = New Telerik.WinControls.UI.RadPageViewPage()
        Me.RadCommandBar2 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement2 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement2 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbbExport = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbddOptions = New Telerik.WinControls.UI.CommandBarDropDownButton()
        Me.miEnableFiltering = New Telerik.WinControls.UI.RadMenuItem()
        Me.miEnableGrouping = New Telerik.WinControls.UI.RadMenuItem()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.cbbRefresh = New Telerik.WinControls.UI.CommandBarButton()
        Me.RadGridView1 = New Telerik.WinControls.UI.RadGridView()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gvData.SuspendLayout()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel1.SuspendLayout()
        CType(Me.mcbPalletSizePreset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletSizePreset.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletSizePreset.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkEnablePalletNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletNo.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletNo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddBoxType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbBoxSizePreset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbBoxSizePreset.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbBoxSizePreset.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddPalletType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.panelPath, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelPath.SuspendLayout()
        CType(Me.bePath, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPath, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvChecking, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvChecking.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gvChecking.SuspendLayout()
        CType(Me.RadPageView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPageView1.SuspendLayout()
        Me.RadPageViewPage1.SuspendLayout()
        Me.RadPageViewPage2.SuspendLayout()
        CType(Me.RadCommandBar2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGridView1.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar1.Margin = New System.Windows.Forms.Padding(6)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(1603, 58)
        Me.RadCommandBar1.TabIndex = 0
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(57, 57)
        Me.CommandBarRowElement1.Name = "CommandBarRowElement1"
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1})
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisplayName = "Tool Bar"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbtgCustom, Me.CommandBarSeparator4, Me.cbbLoadCSVData, Me.cbbStartImport, Me.CommandBarSeparator1, Me.cbbDeleteSelected, Me.CommandBarSeparator2, Me.cbbClearList, Me.lblError, Me.CommandBarSeparator3, Me.cbbPutPONumber})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.OverflowMenuMaxSize = New System.Drawing.Size(608, 0)
        Me.CommandBarStripElement1.OverflowMenuMinSize = New System.Drawing.Size(112, 57)
        Me.CommandBarStripElement1.StretchHorizontally = True
        '
        'cbtgCustom
        '
        Me.cbtgCustom.DisplayName = "Custom"
        Me.cbtgCustom.DrawText = True
        Me.cbtgCustom.Image = CType(resources.GetObject("cbtgCustom.Image"), System.Drawing.Image)
        Me.cbtgCustom.Name = "cbtgCustom"
        Me.cbtgCustom.Text = "Others"
        Me.cbtgCustom.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'CommandBarSeparator4
        '
        Me.CommandBarSeparator4.DisplayName = "Separator 1"
        Me.CommandBarSeparator4.Name = "CommandBarSeparator4"
        Me.CommandBarSeparator4.VisibleInOverflowMenu = False
        '
        'cbbLoadCSVData
        '
        Me.cbbLoadCSVData.AutoSize = False
        Me.cbbLoadCSVData.Bounds = New System.Drawing.Rectangle(0, 0, 86, 52)
        Me.cbbLoadCSVData.DisplayName = "Load CSV Data"
        Me.cbbLoadCSVData.DrawText = True
        Me.cbbLoadCSVData.Image = CType(resources.GetObject("cbbLoadCSVData.Image"), System.Drawing.Image)
        Me.cbbLoadCSVData.Name = "cbbLoadCSVData"
        Me.cbbLoadCSVData.Text = "Load CSV Data"
        Me.cbbLoadCSVData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbStartImport
        '
        Me.cbbStartImport.AutoSize = False
        Me.cbbStartImport.Bounds = New System.Drawing.Rectangle(0, 0, 86, 52)
        Me.cbbStartImport.DisplayName = "Start Import"
        Me.cbbStartImport.DrawText = True
        Me.cbbStartImport.Image = CType(resources.GetObject("cbbStartImport.Image"), System.Drawing.Image)
        Me.cbbStartImport.Name = "cbbStartImport"
        Me.cbbStartImport.Text = "Start Import"
        Me.cbbStartImport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'CommandBarSeparator1
        '
        Me.CommandBarSeparator1.DisplayName = "Separator 2"
        Me.CommandBarSeparator1.Name = "CommandBarSeparator1"
        Me.CommandBarSeparator1.VisibleInOverflowMenu = False
        '
        'cbbDeleteSelected
        '
        Me.cbbDeleteSelected.AutoSize = False
        Me.cbbDeleteSelected.Bounds = New System.Drawing.Rectangle(0, 0, 90, 52)
        Me.cbbDeleteSelected.DisplayName = "Delete Selected"
        Me.cbbDeleteSelected.DrawText = True
        Me.cbbDeleteSelected.Image = CType(resources.GetObject("cbbDeleteSelected.Image"), System.Drawing.Image)
        Me.cbbDeleteSelected.Name = "cbbDeleteSelected"
        Me.cbbDeleteSelected.Text = "Delete Selected"
        Me.cbbDeleteSelected.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'CommandBarSeparator2
        '
        Me.CommandBarSeparator2.DisplayName = "Separator 3"
        Me.CommandBarSeparator2.Name = "CommandBarSeparator2"
        Me.CommandBarSeparator2.VisibleInOverflowMenu = False
        '
        'cbbClearList
        '
        Me.cbbClearList.AutoSize = False
        Me.cbbClearList.Bounds = New System.Drawing.Rectangle(0, 0, 86, 52)
        Me.cbbClearList.DisplayName = "Clear List"
        Me.cbbClearList.DrawText = True
        Me.cbbClearList.Image = CType(resources.GetObject("cbbClearList.Image"), System.Drawing.Image)
        Me.cbbClearList.Name = "cbbClearList"
        Me.cbbClearList.Text = "Clear List"
        Me.cbbClearList.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'lblError
        '
        Me.lblError.DisplayName = "Error Label"
        Me.lblError.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblError.ForeColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.lblError.Name = "lblError"
        Me.lblError.Text = ""
        '
        'CommandBarSeparator3
        '
        Me.CommandBarSeparator3.DisplayName = "Separator 4"
        Me.CommandBarSeparator3.Name = "CommandBarSeparator3"
        Me.CommandBarSeparator3.VisibleInOverflowMenu = False
        '
        'cbbPutPONumber
        '
        Me.cbbPutPONumber.DisplayName = "Put PO Number"
        Me.cbbPutPONumber.DrawText = True
        Me.cbbPutPONumber.Image = CType(resources.GetObject("cbbPutPONumber.Image"), System.Drawing.Image)
        Me.cbbPutPONumber.Name = "cbbPutPONumber"
        Me.cbbPutPONumber.Text = "Put PO Number"
        Me.cbbPutPONumber.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRec, Me.RadProgressBarElement1})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 961)
        Me.RadStatusStrip1.Margin = New System.Windows.Forms.Padding(6)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(1603, 24)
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
        Me.gvData.Controls.Add(Me.txtCustomer)
        Me.gvData.Controls.Add(Me.txtId)
        Me.gvData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvData.Location = New System.Drawing.Point(0, 298)
        Me.gvData.Margin = New System.Windows.Forms.Padding(6)
        '
        '
        '
        Me.gvData.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.gvData.Name = "gvData"
        Me.gvData.Size = New System.Drawing.Size(1603, 663)
        Me.gvData.TabIndex = 2
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(9, 48)
        Me.txtCustomer.Margin = New System.Windows.Forms.Padding(6)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(112, 24)
        Me.txtCustomer.TabIndex = 1
        Me.txtCustomer.Visible = False
        '
        'txtId
        '
        Me.txtId.Location = New System.Drawing.Point(9, 12)
        Me.txtId.Margin = New System.Windows.Forms.Padding(6)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(112, 24)
        Me.txtId.TabIndex = 0
        Me.txtId.Visible = False
        '
        'bwSave
        '
        Me.bwSave.WorkerReportsProgress = True
        '
        'RadPanel1
        '
        Me.RadPanel1.AutoScroll = True
        Me.RadPanel1.BackColor = System.Drawing.Color.Silver
        Me.RadPanel1.Controls.Add(Me.mcbPalletSizePreset)
        Me.RadPanel1.Controls.Add(Me.RadLabel1)
        Me.RadPanel1.Controls.Add(Me.chkEnablePalletNo)
        Me.RadPanel1.Controls.Add(Me.RadLabel15)
        Me.RadPanel1.Controls.Add(Me.mcbPalletNo)
        Me.RadPanel1.Controls.Add(Me.ddBoxType)
        Me.RadPanel1.Controls.Add(Me.RadLabel14)
        Me.RadPanel1.Controls.Add(Me.mcbBoxSizePreset)
        Me.RadPanel1.Controls.Add(Me.RadLabel12)
        Me.RadPanel1.Controls.Add(Me.RadLabel13)
        Me.RadPanel1.Controls.Add(Me.ddPalletType)
        Me.RadPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadPanel1.Location = New System.Drawing.Point(0, 116)
        Me.RadPanel1.Margin = New System.Windows.Forms.Padding(6)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(1603, 182)
        Me.RadPanel1.TabIndex = 36
        '
        'mcbPalletSizePreset
        '
        Me.mcbPalletSizePreset.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        '
        'mcbPalletSizePreset.NestedRadGridView
        '
        Me.mcbPalletSizePreset.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbPalletSizePreset.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbPalletSizePreset.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbPalletSizePreset.EditorControl.Location = New System.Drawing.Point(0, 0)
        Me.mcbPalletSizePreset.EditorControl.Margin = New System.Windows.Forms.Padding(4)
        '
        '
        '
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.mcbPalletSizePreset.EditorControl.Name = "NestedRadGridView"
        Me.mcbPalletSizePreset.EditorControl.ReadOnly = True
        Me.mcbPalletSizePreset.EditorControl.ShowGroupPanel = False
        Me.mcbPalletSizePreset.EditorControl.Size = New System.Drawing.Size(360, 225)
        Me.mcbPalletSizePreset.EditorControl.TabIndex = 0
        Me.mcbPalletSizePreset.Location = New System.Drawing.Point(120, 146)
        Me.mcbPalletSizePreset.Margin = New System.Windows.Forms.Padding(6)
        Me.mcbPalletSizePreset.Name = "mcbPalletSizePreset"
        Me.mcbPalletSizePreset.NullText = "-- Select Pallet No. --"
        Me.mcbPalletSizePreset.Size = New System.Drawing.Size(309, 24)
        Me.mcbPalletSizePreset.TabIndex = 5
        Me.mcbPalletSizePreset.TabStop = False
        Me.mcbPalletSizePreset.Text = "-- Select Preset --"
        '
        'RadLabel1
        '
        Me.RadLabel1.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel1.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel1.Location = New System.Drawing.Point(23, 150)
        Me.RadLabel1.Margin = New System.Windows.Forms.Padding(6)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(93, 18)
        Me.RadLabel1.TabIndex = 42
        Me.RadLabel1.Text = "Pallet Size Preset:"
        Me.RadLabel1.ThemeName = "Office2013Light"
        '
        'chkEnablePalletNo
        '
        Me.chkEnablePalletNo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkEnablePalletNo.Location = New System.Drawing.Point(120, 8)
        Me.chkEnablePalletNo.Margin = New System.Windows.Forms.Padding(6)
        Me.chkEnablePalletNo.Name = "chkEnablePalletNo"
        Me.chkEnablePalletNo.Size = New System.Drawing.Size(108, 18)
        Me.chkEnablePalletNo.TabIndex = 0
        Me.chkEnablePalletNo.Text = "Enable Pallet No."
        '
        'RadLabel15
        '
        Me.RadLabel15.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel15.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel15.Location = New System.Drawing.Point(34, 42)
        Me.RadLabel15.Margin = New System.Windows.Forms.Padding(6)
        Me.RadLabel15.Name = "RadLabel15"
        Me.RadLabel15.Size = New System.Drawing.Size(80, 18)
        Me.RadLabel15.TabIndex = 38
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
        Me.mcbPalletNo.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition3
        Me.mcbPalletNo.EditorControl.Name = "NestedRadGridView"
        Me.mcbPalletNo.EditorControl.ReadOnly = True
        Me.mcbPalletNo.EditorControl.ShowGroupPanel = False
        Me.mcbPalletNo.EditorControl.Size = New System.Drawing.Size(360, 225)
        Me.mcbPalletNo.EditorControl.TabIndex = 0
        Me.mcbPalletNo.Location = New System.Drawing.Point(120, 38)
        Me.mcbPalletNo.Margin = New System.Windows.Forms.Padding(6)
        Me.mcbPalletNo.Name = "mcbPalletNo"
        Me.mcbPalletNo.NullText = "-- Select Pallet No. --"
        Me.mcbPalletNo.Size = New System.Drawing.Size(226, 24)
        Me.mcbPalletNo.TabIndex = 1
        Me.mcbPalletNo.TabStop = False
        Me.mcbPalletNo.Text = "-- Select Pallet No. --"
        '
        'ddBoxType
        '
        Me.ddBoxType.AutoSize = False
        Me.ddBoxType.DropDownHeight = 239
        Me.ddBoxType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        Me.ddBoxType.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ddBoxType.ItemHeight = 54
        Me.ddBoxType.Location = New System.Drawing.Point(120, 65)
        Me.ddBoxType.Margin = New System.Windows.Forms.Padding(6)
        Me.ddBoxType.Name = "ddBoxType"
        Me.ddBoxType.Size = New System.Drawing.Size(226, 24)
        Me.ddBoxType.TabIndex = 2
        '
        'RadLabel14
        '
        Me.RadLabel14.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel14.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel14.Location = New System.Drawing.Point(60, 69)
        Me.RadLabel14.Margin = New System.Windows.Forms.Padding(6)
        Me.RadLabel14.Name = "RadLabel14"
        Me.RadLabel14.Size = New System.Drawing.Size(54, 18)
        Me.RadLabel14.TabIndex = 39
        Me.RadLabel14.Text = "Box Type:"
        Me.RadLabel14.ThemeName = "Office2013Light"
        '
        'mcbBoxSizePreset
        '
        Me.mcbBoxSizePreset.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        '
        'mcbBoxSizePreset.NestedRadGridView
        '
        Me.mcbBoxSizePreset.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbBoxSizePreset.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbBoxSizePreset.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbBoxSizePreset.EditorControl.Location = New System.Drawing.Point(0, 0)
        Me.mcbBoxSizePreset.EditorControl.Margin = New System.Windows.Forms.Padding(4)
        '
        '
        '
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition4
        Me.mcbBoxSizePreset.EditorControl.Name = "NestedRadGridView"
        Me.mcbBoxSizePreset.EditorControl.ReadOnly = True
        Me.mcbBoxSizePreset.EditorControl.ShowGroupPanel = False
        Me.mcbBoxSizePreset.EditorControl.Size = New System.Drawing.Size(360, 225)
        Me.mcbBoxSizePreset.EditorControl.TabIndex = 0
        Me.mcbBoxSizePreset.Location = New System.Drawing.Point(120, 92)
        Me.mcbBoxSizePreset.Margin = New System.Windows.Forms.Padding(6)
        Me.mcbBoxSizePreset.Name = "mcbBoxSizePreset"
        Me.mcbBoxSizePreset.NullText = "-- Select Pallet No. --"
        Me.mcbBoxSizePreset.Size = New System.Drawing.Size(309, 24)
        Me.mcbBoxSizePreset.TabIndex = 3
        Me.mcbBoxSizePreset.TabStop = False
        Me.mcbBoxSizePreset.Text = "-- Select Preset --"
        '
        'RadLabel12
        '
        Me.RadLabel12.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel12.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel12.Location = New System.Drawing.Point(30, 96)
        Me.RadLabel12.Margin = New System.Windows.Forms.Padding(6)
        Me.RadLabel12.Name = "RadLabel12"
        Me.RadLabel12.Size = New System.Drawing.Size(84, 18)
        Me.RadLabel12.TabIndex = 41
        Me.RadLabel12.Text = "Box Size Preset:"
        Me.RadLabel12.ThemeName = "Office2013Light"
        '
        'RadLabel13
        '
        Me.RadLabel13.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel13.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel13.Location = New System.Drawing.Point(51, 123)
        Me.RadLabel13.Margin = New System.Windows.Forms.Padding(6)
        Me.RadLabel13.Name = "RadLabel13"
        Me.RadLabel13.Size = New System.Drawing.Size(63, 18)
        Me.RadLabel13.TabIndex = 40
        Me.RadLabel13.Text = "Pallet Type:"
        Me.RadLabel13.ThemeName = "Office2013Light"
        '
        'ddPalletType
        '
        Me.ddPalletType.AutoSize = False
        Me.ddPalletType.DropDownHeight = 239
        Me.ddPalletType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        Me.ddPalletType.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ddPalletType.ItemHeight = 54
        Me.ddPalletType.Location = New System.Drawing.Point(120, 119)
        Me.ddPalletType.Margin = New System.Windows.Forms.Padding(6)
        Me.ddPalletType.Name = "ddPalletType"
        Me.ddPalletType.Size = New System.Drawing.Size(226, 24)
        Me.ddPalletType.TabIndex = 4
        '
        'panelPath
        '
        Me.panelPath.AutoScroll = True
        Me.panelPath.BackColor = System.Drawing.Color.Silver
        Me.panelPath.Controls.Add(Me.bePath)
        Me.panelPath.Controls.Add(Me.lblPath)
        Me.panelPath.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelPath.Location = New System.Drawing.Point(0, 58)
        Me.panelPath.Margin = New System.Windows.Forms.Padding(6)
        Me.panelPath.Name = "panelPath"
        Me.panelPath.Size = New System.Drawing.Size(1603, 58)
        Me.panelPath.TabIndex = 37
        Me.panelPath.Visible = False
        '
        'bePath
        '
        Me.bePath.Location = New System.Drawing.Point(120, 15)
        Me.bePath.Margin = New System.Windows.Forms.Padding(6)
        Me.bePath.Name = "bePath"
        Me.bePath.Size = New System.Drawing.Size(1338, 24)
        Me.bePath.TabIndex = 2
        '
        'lblPath
        '
        Me.lblPath.Location = New System.Drawing.Point(65, 18)
        Me.lblPath.Margin = New System.Windows.Forms.Padding(6)
        Me.lblPath.Name = "lblPath"
        Me.lblPath.Size = New System.Drawing.Size(51, 18)
        Me.lblPath.TabIndex = 1
        Me.lblPath.Text = "File Path:"
        '
        'gvChecking
        '
        Me.gvChecking.Controls.Add(Me.RadGridView1)
        Me.gvChecking.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvChecking.Location = New System.Drawing.Point(0, 54)
        '
        '
        '
        Me.gvChecking.MasterTemplate.ViewDefinition = TableViewDefinition6
        Me.gvChecking.Name = "gvChecking"
        Me.gvChecking.Size = New System.Drawing.Size(1603, 931)
        Me.gvChecking.TabIndex = 43
        '
        'RadPageView1
        '
        Me.RadPageView1.Controls.Add(Me.RadPageViewPage1)
        Me.RadPageView1.Controls.Add(Me.RadPageViewPage2)
        Me.RadPageView1.DefaultPage = Me.RadPageViewPage1
        Me.RadPageView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RadPageView1.Location = New System.Drawing.Point(0, 0)
        Me.RadPageView1.Name = "RadPageView1"
        Me.RadPageView1.SelectedPage = Me.RadPageViewPage2
        Me.RadPageView1.Size = New System.Drawing.Size(1615, 1026)
        Me.RadPageView1.TabIndex = 38
        CType(Me.RadPageView1.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).StripButtons = Telerik.WinControls.UI.StripViewButtons.None
        '
        'RadPageViewPage1
        '
        Me.RadPageViewPage1.Controls.Add(Me.gvData)
        Me.RadPageViewPage1.Controls.Add(Me.RadPanel1)
        Me.RadPageViewPage1.Controls.Add(Me.panelPath)
        Me.RadPageViewPage1.Controls.Add(Me.RadCommandBar1)
        Me.RadPageViewPage1.Controls.Add(Me.RadStatusStrip1)
        Me.RadPageViewPage1.ItemSize = New System.Drawing.SizeF(71.0!, 29.0!)
        Me.RadPageViewPage1.Location = New System.Drawing.Point(6, 35)
        Me.RadPageViewPage1.Name = "RadPageViewPage1"
        Me.RadPageViewPage1.Size = New System.Drawing.Size(1603, 985)
        Me.RadPageViewPage1.Text = "Uploading"
        '
        'RadPageViewPage2
        '
        Me.RadPageViewPage2.Controls.Add(Me.gvChecking)
        Me.RadPageViewPage2.Controls.Add(Me.RadCommandBar2)
        Me.RadPageViewPage2.ItemSize = New System.Drawing.SizeF(107.0!, 29.0!)
        Me.RadPageViewPage2.Location = New System.Drawing.Point(6, 35)
        Me.RadPageViewPage2.Name = "RadPageViewPage2"
        Me.RadPageViewPage2.Size = New System.Drawing.Size(1603, 985)
        Me.RadPageViewPage2.Text = "History Checking"
        '
        'RadCommandBar2
        '
        Me.RadCommandBar2.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar2.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar2.Name = "RadCommandBar2"
        Me.RadCommandBar2.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement2})
        Me.RadCommandBar2.Size = New System.Drawing.Size(1603, 54)
        Me.RadCommandBar2.TabIndex = 44
        '
        'CommandBarRowElement2
        '
        Me.CommandBarRowElement2.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement2.Name = "CommandBarRowElement2"
        Me.CommandBarRowElement2.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement2})
        '
        'CommandBarStripElement2
        '
        Me.CommandBarStripElement2.DisplayName = "Tool Bar"
        Me.CommandBarStripElement2.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbRefresh, Me.cbbExport, Me.cbddOptions})
        Me.CommandBarStripElement2.Name = "CommandBarStripElement2"
        Me.CommandBarStripElement2.StretchHorizontally = True
        '
        'cbbExport
        '
        Me.cbbExport.DisplayName = "Export"
        Me.cbbExport.DrawText = True
        Me.cbbExport.Image = CType(resources.GetObject("cbbExport.Image"), System.Drawing.Image)
        Me.cbbExport.Name = "cbbExport"
        Me.cbbExport.Text = "Export"
        Me.cbbExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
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
        'cbbRefresh
        '
        Me.cbbRefresh.DisplayName = "Refresh"
        Me.cbbRefresh.DrawText = True
        Me.cbbRefresh.Image = CType(resources.GetObject("cbbRefresh.Image"), System.Drawing.Image)
        Me.cbbRefresh.Name = "cbbRefresh"
        Me.cbbRefresh.Text = "Refresh"
        Me.cbbRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'RadGridView1
        '
        Me.RadGridView1.Location = New System.Drawing.Point(1195, 295)
        '
        '
        '
        Me.RadGridView1.MasterTemplate.ViewDefinition = TableViewDefinition5
        Me.RadGridView1.Name = "RadGridView1"
        Me.RadGridView1.Size = New System.Drawing.Size(391, 400)
        Me.RadGridView1.TabIndex = 39
        '
        'frmImportItemPL
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1615, 1026)
        Me.Controls.Add(Me.RadPageView1)
        Me.Name = "frmImportItemPL"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Import Packing List Item"
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gvData.ResumeLayout(False)
        Me.gvData.PerformLayout()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel1.ResumeLayout(False)
        Me.RadPanel1.PerformLayout()
        CType(Me.mcbPalletSizePreset.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletSizePreset.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletSizePreset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkEnablePalletNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletNo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletNo.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddBoxType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbBoxSizePreset.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbBoxSizePreset.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbBoxSizePreset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddPalletType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.panelPath, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelPath.ResumeLayout(False)
        Me.panelPath.PerformLayout()
        CType(Me.bePath, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPath, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvChecking.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvChecking, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gvChecking.ResumeLayout(False)
        CType(Me.RadPageView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPageView1.ResumeLayout(False)
        Me.RadPageViewPage1.ResumeLayout(False)
        Me.RadPageViewPage1.PerformLayout()
        Me.RadPageViewPage2.ResumeLayout(False)
        Me.RadPageViewPage2.PerformLayout()
        CType(Me.RadCommandBar2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGridView1.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents leCountRec As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RadProgressBarElement1 As Telerik.WinControls.UI.RadProgressBarElement
    Friend WithEvents gvData As Telerik.WinControls.UI.RadGridView
    Friend WithEvents cbbLoadCSVData As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbStartImport As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator1 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbDeleteSelected As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator2 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbClearList As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents bwSave As System.ComponentModel.BackgroundWorker
    Friend WithEvents lblError As Telerik.WinControls.UI.CommandBarLabel
    Friend WithEvents RadPanel1 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents mcbPalletSizePreset As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents chkEnablePalletNo As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents RadLabel15 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbPalletNo As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents ddBoxType As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadLabel14 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbBoxSizePreset As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel12 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel13 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents ddPalletType As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents panelPath As Telerik.WinControls.UI.RadPanel
    Friend WithEvents bePath As Telerik.WinControls.UI.RadBrowseEditor
    Friend WithEvents lblPath As Telerik.WinControls.UI.RadLabel
    Friend WithEvents CommandBarSeparator3 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbPutPONumber As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents txtCustomer As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtId As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents cbtgCustom As Telerik.WinControls.UI.CommandBarToggleButton
    Friend WithEvents CommandBarSeparator4 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents gvChecking As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadPageView1 As Telerik.WinControls.UI.RadPageView
    Friend WithEvents RadPageViewPage1 As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents RadPageViewPage2 As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents RadCommandBar2 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement2 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement2 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents cbbExport As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbddOptions As Telerik.WinControls.UI.CommandBarDropDownButton
    Friend WithEvents miEnableFiltering As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents miEnableGrouping As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents cbbRefresh As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents RadGridView1 As Telerik.WinControls.UI.RadGridView
End Class

