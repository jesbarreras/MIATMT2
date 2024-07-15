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
        Dim TableViewDefinition5 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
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
        Me.gvCSV = New Telerik.WinControls.UI.RadGridView()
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
        Me.RadPageView1 = New Telerik.WinControls.UI.RadPageView()
        Me.pvpCsv = New Telerik.WinControls.UI.RadPageViewPage()
        Me.pvpTemplate = New Telerik.WinControls.UI.RadPageViewPage()
        Me.gvTemplate = New Telerik.WinControls.UI.RadGridView()
        Me.RadCommandBar2 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement2 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement2 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.CommandBarButton1 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarButton2 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator4 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.CommandBarButton3 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator5 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.CommandBarButton4 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarLabel1 = New Telerik.WinControls.UI.CommandBarLabel()
        Me.CommandBarSeparator6 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.CommandBarButton5 = New Telerik.WinControls.UI.CommandBarButton()
        Me.RadStatusStrip2 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement2 = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadLabelElement3 = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadProgressBarElement2 = New Telerik.WinControls.UI.RadProgressBarElement()
        Me.txtId = New Telerik.WinControls.UI.RadTextBox()
        Me.txtCustomer = New Telerik.WinControls.UI.RadTextBox()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvCSV, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvCSV.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gvCSV.SuspendLayout()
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
        CType(Me.RadPageView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPageView1.SuspendLayout()
        Me.pvpCsv.SuspendLayout()
        Me.pvpTemplate.SuspendLayout()
        CType(Me.gvTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvTemplate.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(1101, 58)
        Me.RadCommandBar1.TabIndex = 0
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
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbLoadCSVData, Me.cbbStartImport, Me.CommandBarSeparator1, Me.cbbDeleteSelected, Me.CommandBarSeparator2, Me.cbbClearList, Me.lblError, Me.CommandBarSeparator3, Me.cbbPutPONumber})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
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
        Me.CommandBarSeparator1.DisplayName = "Separator 1"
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
        Me.CommandBarSeparator2.DisplayName = "Separator 2"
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
        Me.CommandBarSeparator3.DisplayName = "Separator 3"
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
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 505)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(1101, 24)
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
        'gvCSV
        '
        Me.gvCSV.Controls.Add(Me.txtCustomer)
        Me.gvCSV.Controls.Add(Me.txtId)
        Me.gvCSV.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvCSV.Location = New System.Drawing.Point(0, 296)
        '
        '
        '
        Me.gvCSV.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.gvCSV.Name = "gvCSV"
        Me.gvCSV.Size = New System.Drawing.Size(1101, 209)
        Me.gvCSV.TabIndex = 2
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
        Me.RadPanel1.Location = New System.Drawing.Point(0, 101)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(1101, 195)
        Me.RadPanel1.TabIndex = 36
        '
        'mcbPalletSizePreset
        '
        Me.mcbPalletSizePreset.AutoSize = False
        Me.mcbPalletSizePreset.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        '
        'mcbPalletSizePreset.NestedRadGridView
        '
        Me.mcbPalletSizePreset.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbPalletSizePreset.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbPalletSizePreset.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbPalletSizePreset.EditorControl.Location = New System.Drawing.Point(0, 0)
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
        Me.mcbPalletSizePreset.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbPalletSizePreset.EditorControl.TabIndex = 0
        Me.mcbPalletSizePreset.Location = New System.Drawing.Point(97, 159)
        Me.mcbPalletSizePreset.Name = "mcbPalletSizePreset"
        Me.mcbPalletSizePreset.NullText = "-- Select Pallet No. --"
        Me.mcbPalletSizePreset.Size = New System.Drawing.Size(241, 27)
        Me.mcbPalletSizePreset.TabIndex = 5
        Me.mcbPalletSizePreset.TabStop = False
        Me.mcbPalletSizePreset.Text = "-- Select Preset --"
        '
        'RadLabel1
        '
        Me.RadLabel1.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel1.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel1.Location = New System.Drawing.Point(-2, 164)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(93, 18)
        Me.RadLabel1.TabIndex = 42
        Me.RadLabel1.Text = "Pallet Size Preset:"
        Me.RadLabel1.ThemeName = "Office2013Light"
        '
        'chkEnablePalletNo
        '
        Me.chkEnablePalletNo.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkEnablePalletNo.Location = New System.Drawing.Point(97, 9)
        Me.chkEnablePalletNo.Name = "chkEnablePalletNo"
        Me.chkEnablePalletNo.Size = New System.Drawing.Size(108, 18)
        Me.chkEnablePalletNo.TabIndex = 0
        Me.chkEnablePalletNo.Text = "Enable Pallet No."
        '
        'RadLabel15
        '
        Me.RadLabel15.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel15.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel15.Location = New System.Drawing.Point(11, 39)
        Me.RadLabel15.Name = "RadLabel15"
        Me.RadLabel15.Size = New System.Drawing.Size(80, 18)
        Me.RadLabel15.TabIndex = 38
        Me.RadLabel15.Text = "Pallet Number:"
        Me.RadLabel15.ThemeName = "Office2013Light"
        '
        'mcbPalletNo
        '
        Me.mcbPalletNo.AutoSize = False
        Me.mcbPalletNo.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        '
        'mcbPalletNo.NestedRadGridView
        '
        Me.mcbPalletNo.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbPalletNo.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbPalletNo.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbPalletNo.EditorControl.Location = New System.Drawing.Point(0, 0)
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
        Me.mcbPalletNo.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbPalletNo.EditorControl.TabIndex = 0
        Me.mcbPalletNo.Location = New System.Drawing.Point(97, 36)
        Me.mcbPalletNo.Name = "mcbPalletNo"
        Me.mcbPalletNo.NullText = "-- Select Pallet No. --"
        Me.mcbPalletNo.Size = New System.Drawing.Size(148, 24)
        Me.mcbPalletNo.TabIndex = 1
        Me.mcbPalletNo.TabStop = False
        Me.mcbPalletNo.Text = "-- Select Pallet No. --"
        '
        'ddBoxType
        '
        Me.ddBoxType.AutoSize = False
        Me.ddBoxType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        Me.ddBoxType.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ddBoxType.Location = New System.Drawing.Point(97, 66)
        Me.ddBoxType.Name = "ddBoxType"
        Me.ddBoxType.Size = New System.Drawing.Size(148, 24)
        Me.ddBoxType.TabIndex = 2
        '
        'RadLabel14
        '
        Me.RadLabel14.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel14.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel14.Location = New System.Drawing.Point(38, 69)
        Me.RadLabel14.Name = "RadLabel14"
        Me.RadLabel14.Size = New System.Drawing.Size(54, 18)
        Me.RadLabel14.TabIndex = 39
        Me.RadLabel14.Text = "Box Type:"
        Me.RadLabel14.ThemeName = "Office2013Light"
        '
        'mcbBoxSizePreset
        '
        Me.mcbBoxSizePreset.AutoSize = False
        Me.mcbBoxSizePreset.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        '
        'mcbBoxSizePreset.NestedRadGridView
        '
        Me.mcbBoxSizePreset.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbBoxSizePreset.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbBoxSizePreset.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbBoxSizePreset.EditorControl.Location = New System.Drawing.Point(0, 0)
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
        Me.mcbBoxSizePreset.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbBoxSizePreset.EditorControl.TabIndex = 0
        Me.mcbBoxSizePreset.Location = New System.Drawing.Point(97, 96)
        Me.mcbBoxSizePreset.Name = "mcbBoxSizePreset"
        Me.mcbBoxSizePreset.NullText = "-- Select Pallet No. --"
        Me.mcbBoxSizePreset.Size = New System.Drawing.Size(241, 27)
        Me.mcbBoxSizePreset.TabIndex = 3
        Me.mcbBoxSizePreset.TabStop = False
        Me.mcbBoxSizePreset.Text = "-- Select Preset --"
        '
        'RadLabel12
        '
        Me.RadLabel12.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel12.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel12.Location = New System.Drawing.Point(8, 100)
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
        Me.RadLabel13.Location = New System.Drawing.Point(28, 132)
        Me.RadLabel13.Name = "RadLabel13"
        Me.RadLabel13.Size = New System.Drawing.Size(63, 18)
        Me.RadLabel13.TabIndex = 40
        Me.RadLabel13.Text = "Pallet Type:"
        Me.RadLabel13.ThemeName = "Office2013Light"
        '
        'ddPalletType
        '
        Me.ddPalletType.AutoSize = False
        Me.ddPalletType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        Me.ddPalletType.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ddPalletType.Location = New System.Drawing.Point(97, 129)
        Me.ddPalletType.Name = "ddPalletType"
        Me.ddPalletType.Size = New System.Drawing.Size(148, 24)
        Me.ddPalletType.TabIndex = 4
        '
        'panelPath
        '
        Me.panelPath.BackColor = System.Drawing.Color.Silver
        Me.panelPath.Controls.Add(Me.bePath)
        Me.panelPath.Controls.Add(Me.lblPath)
        Me.panelPath.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelPath.Location = New System.Drawing.Point(0, 58)
        Me.panelPath.Name = "panelPath"
        Me.panelPath.Size = New System.Drawing.Size(1101, 43)
        Me.panelPath.TabIndex = 37
        Me.panelPath.Visible = False
        '
        'bePath
        '
        Me.bePath.Location = New System.Drawing.Point(68, 9)
        Me.bePath.Name = "bePath"
        Me.bePath.Size = New System.Drawing.Size(758, 24)
        Me.bePath.TabIndex = 2
        '
        'lblPath
        '
        Me.lblPath.Location = New System.Drawing.Point(11, 12)
        Me.lblPath.Name = "lblPath"
        Me.lblPath.Size = New System.Drawing.Size(51, 18)
        Me.lblPath.TabIndex = 1
        Me.lblPath.Text = "File Path:"
        '
        'RadPageView1
        '
        Me.RadPageView1.Controls.Add(Me.pvpCsv)
        Me.RadPageView1.Controls.Add(Me.pvpTemplate)
        Me.RadPageView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RadPageView1.Location = New System.Drawing.Point(0, 0)
        Me.RadPageView1.Name = "RadPageView1"
        Me.RadPageView1.SelectedPage = Me.pvpCsv
        Me.RadPageView1.Size = New System.Drawing.Size(1113, 570)
        Me.RadPageView1.TabIndex = 38
        CType(Me.RadPageView1.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).StripButtons = Telerik.WinControls.UI.StripViewButtons.None
        '
        'pvpCsv
        '
        Me.pvpCsv.Controls.Add(Me.gvCSV)
        Me.pvpCsv.Controls.Add(Me.RadPanel1)
        Me.pvpCsv.Controls.Add(Me.RadStatusStrip1)
        Me.pvpCsv.Controls.Add(Me.panelPath)
        Me.pvpCsv.Controls.Add(Me.RadCommandBar1)
        Me.pvpCsv.ItemSize = New System.Drawing.SizeF(109.0!, 29.0!)
        Me.pvpCsv.Location = New System.Drawing.Point(6, 35)
        Me.pvpCsv.Name = "pvpCsv"
        Me.pvpCsv.Size = New System.Drawing.Size(1101, 529)
        Me.pvpCsv.Text = "Upload from CSV"
        '
        'pvpTemplate
        '
        Me.pvpTemplate.Controls.Add(Me.gvTemplate)
        Me.pvpTemplate.Controls.Add(Me.RadCommandBar2)
        Me.pvpTemplate.Controls.Add(Me.RadStatusStrip2)
        Me.pvpTemplate.ItemSize = New System.Drawing.SizeF(183.0!, 29.0!)
        Me.pvpTemplate.Location = New System.Drawing.Point(6, 35)
        Me.pvpTemplate.Name = "pvpTemplate"
        Me.pvpTemplate.Size = New System.Drawing.Size(1101, 529)
        Me.pvpTemplate.Text = "Upload from Custom Template"
        '
        'gvTemplate
        '
        Me.gvTemplate.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvTemplate.Location = New System.Drawing.Point(0, 58)
        '
        '
        '
        Me.gvTemplate.MasterTemplate.ViewDefinition = TableViewDefinition5
        Me.gvTemplate.Name = "gvTemplate"
        Me.gvTemplate.Size = New System.Drawing.Size(1101, 447)
        Me.gvTemplate.TabIndex = 4
        '
        'RadCommandBar2
        '
        Me.RadCommandBar2.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar2.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar2.Name = "RadCommandBar2"
        Me.RadCommandBar2.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement2})
        Me.RadCommandBar2.Size = New System.Drawing.Size(1101, 58)
        Me.RadCommandBar2.TabIndex = 3
        '
        'CommandBarRowElement2
        '
        Me.CommandBarRowElement2.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement2.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement2.Name = "CommandBarRowElement1"
        Me.CommandBarRowElement2.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement2})
        Me.CommandBarRowElement2.Text = ""
        Me.CommandBarRowElement2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement2.UseCompatibleTextRendering = False
        '
        'CommandBarStripElement2
        '
        Me.CommandBarStripElement2.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement2.DisplayName = "Tool Bar"
        Me.CommandBarStripElement2.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.CommandBarButton1, Me.CommandBarButton2, Me.CommandBarSeparator4, Me.CommandBarButton3, Me.CommandBarSeparator5, Me.CommandBarButton4, Me.CommandBarLabel1, Me.CommandBarSeparator6, Me.CommandBarButton5})
        Me.CommandBarStripElement2.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement2.StretchHorizontally = True
        Me.CommandBarStripElement2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement2.UseCompatibleTextRendering = False
        '
        'CommandBarButton1
        '
        Me.CommandBarButton1.AutoSize = False
        Me.CommandBarButton1.Bounds = New System.Drawing.Rectangle(0, 0, 86, 52)
        Me.CommandBarButton1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton1.DisplayName = "Load CSV Data"
        Me.CommandBarButton1.DrawText = True
        Me.CommandBarButton1.Image = CType(resources.GetObject("CommandBarButton1.Image"), System.Drawing.Image)
        Me.CommandBarButton1.Name = "CommandBarButton1"
        Me.CommandBarButton1.Text = "Load CSV Data"
        Me.CommandBarButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton1.UseCompatibleTextRendering = False
        '
        'CommandBarButton2
        '
        Me.CommandBarButton2.AutoSize = False
        Me.CommandBarButton2.Bounds = New System.Drawing.Rectangle(0, 0, 86, 52)
        Me.CommandBarButton2.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton2.DisplayName = "Start Import"
        Me.CommandBarButton2.DrawText = True
        Me.CommandBarButton2.Image = CType(resources.GetObject("CommandBarButton2.Image"), System.Drawing.Image)
        Me.CommandBarButton2.Name = "CommandBarButton2"
        Me.CommandBarButton2.Text = "Start Import"
        Me.CommandBarButton2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton2.UseCompatibleTextRendering = False
        '
        'CommandBarSeparator4
        '
        Me.CommandBarSeparator4.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator4.DisplayName = "Separator 1"
        Me.CommandBarSeparator4.Name = "CommandBarSeparator4"
        Me.CommandBarSeparator4.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator4.UseCompatibleTextRendering = False
        Me.CommandBarSeparator4.VisibleInOverflowMenu = False
        '
        'CommandBarButton3
        '
        Me.CommandBarButton3.AutoSize = False
        Me.CommandBarButton3.Bounds = New System.Drawing.Rectangle(0, 0, 90, 52)
        Me.CommandBarButton3.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton3.DisplayName = "Delete Selected"
        Me.CommandBarButton3.DrawText = True
        Me.CommandBarButton3.Image = CType(resources.GetObject("CommandBarButton3.Image"), System.Drawing.Image)
        Me.CommandBarButton3.Name = "CommandBarButton3"
        Me.CommandBarButton3.Text = "Delete Selected"
        Me.CommandBarButton3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton3.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton3.UseCompatibleTextRendering = False
        '
        'CommandBarSeparator5
        '
        Me.CommandBarSeparator5.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator5.DisplayName = "Separator 2"
        Me.CommandBarSeparator5.Name = "CommandBarSeparator5"
        Me.CommandBarSeparator5.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator5.UseCompatibleTextRendering = False
        Me.CommandBarSeparator5.VisibleInOverflowMenu = False
        '
        'CommandBarButton4
        '
        Me.CommandBarButton4.AutoSize = False
        Me.CommandBarButton4.Bounds = New System.Drawing.Rectangle(0, 0, 86, 52)
        Me.CommandBarButton4.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton4.DisplayName = "Clear List"
        Me.CommandBarButton4.DrawText = True
        Me.CommandBarButton4.Image = CType(resources.GetObject("CommandBarButton4.Image"), System.Drawing.Image)
        Me.CommandBarButton4.Name = "CommandBarButton4"
        Me.CommandBarButton4.Text = "Clear List"
        Me.CommandBarButton4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton4.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton4.UseCompatibleTextRendering = False
        '
        'CommandBarLabel1
        '
        Me.CommandBarLabel1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarLabel1.DisplayName = "Error Label"
        Me.CommandBarLabel1.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.CommandBarLabel1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(211, Byte), Integer), CType(CType(27, Byte), Integer), CType(CType(27, Byte), Integer))
        Me.CommandBarLabel1.Name = "CommandBarLabel1"
        Me.CommandBarLabel1.Text = ""
        Me.CommandBarLabel1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarLabel1.UseCompatibleTextRendering = False
        '
        'CommandBarSeparator6
        '
        Me.CommandBarSeparator6.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator6.DisplayName = "Separator 3"
        Me.CommandBarSeparator6.Name = "CommandBarSeparator6"
        Me.CommandBarSeparator6.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator6.UseCompatibleTextRendering = False
        Me.CommandBarSeparator6.VisibleInOverflowMenu = False
        '
        'CommandBarButton5
        '
        Me.CommandBarButton5.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton5.DisplayName = "Put PO Number"
        Me.CommandBarButton5.DrawText = True
        Me.CommandBarButton5.Image = CType(resources.GetObject("CommandBarButton5.Image"), System.Drawing.Image)
        Me.CommandBarButton5.Name = "CommandBarButton5"
        Me.CommandBarButton5.Text = "Put PO Number"
        Me.CommandBarButton5.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton5.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton5.UseCompatibleTextRendering = False
        '
        'RadStatusStrip2
        '
        Me.RadStatusStrip2.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement2, Me.RadLabelElement3, Me.RadProgressBarElement2})
        Me.RadStatusStrip2.Location = New System.Drawing.Point(0, 505)
        Me.RadStatusStrip2.Name = "RadStatusStrip2"
        Me.RadStatusStrip2.Size = New System.Drawing.Size(1101, 24)
        Me.RadStatusStrip2.TabIndex = 2
        '
        'RadLabelElement2
        '
        Me.RadLabelElement2.Name = "RadLabelElement2"
        Me.RadStatusStrip2.SetSpring(Me.RadLabelElement2, False)
        Me.RadLabelElement2.Text = "Records Found:"
        Me.RadLabelElement2.TextWrap = True
        Me.RadLabelElement2.UseCompatibleTextRendering = False
        '
        'RadLabelElement3
        '
        Me.RadLabelElement3.Name = "RadLabelElement3"
        Me.RadStatusStrip2.SetSpring(Me.RadLabelElement3, True)
        Me.RadLabelElement3.Text = "0"
        Me.RadLabelElement3.TextWrap = True
        Me.RadLabelElement3.UseCompatibleTextRendering = False
        '
        'RadProgressBarElement2
        '
        Me.RadProgressBarElement2.AutoSize = False
        Me.RadProgressBarElement2.Bounds = New System.Drawing.Rectangle(0, 0, 100, 18)
        Me.RadProgressBarElement2.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.RadProgressBarElement2.Name = "RadProgressBarElement2"
        Me.RadProgressBarElement2.SeparatorColor1 = System.Drawing.Color.White
        Me.RadProgressBarElement2.SeparatorColor2 = System.Drawing.Color.White
        Me.RadProgressBarElement2.SeparatorColor3 = System.Drawing.Color.White
        Me.RadProgressBarElement2.SeparatorColor4 = System.Drawing.Color.White
        Me.RadProgressBarElement2.SeparatorGradientAngle = 0
        Me.RadProgressBarElement2.SeparatorGradientPercentage1 = 0.4!
        Me.RadProgressBarElement2.SeparatorGradientPercentage2 = 0.6!
        Me.RadProgressBarElement2.SeparatorNumberOfColors = 2
        Me.RadStatusStrip2.SetSpring(Me.RadProgressBarElement2, False)
        Me.RadProgressBarElement2.StepWidth = 14
        Me.RadProgressBarElement2.SweepAngle = 90
        Me.RadProgressBarElement2.Text = ""
        Me.RadProgressBarElement2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.RadProgressBarElement2.UseCompatibleTextRendering = False
        '
        'txtId
        '
        Me.txtId.Location = New System.Drawing.Point(28, 24)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(100, 24)
        Me.txtId.TabIndex = 0
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(28, 54)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(100, 24)
        Me.txtCustomer.TabIndex = 1
        '
        'frmImportItemPL
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1113, 570)
        Me.Controls.Add(Me.RadPageView1)
        Me.Name = "frmImportItemPL"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Import Packing List Item"
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvCSV.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvCSV, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gvCSV.ResumeLayout(False)
        Me.gvCSV.PerformLayout()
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
        CType(Me.RadPageView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPageView1.ResumeLayout(False)
        Me.pvpCsv.ResumeLayout(False)
        Me.pvpCsv.PerformLayout()
        Me.pvpTemplate.ResumeLayout(False)
        Me.pvpTemplate.PerformLayout()
        CType(Me.gvTemplate.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents gvCSV As Telerik.WinControls.UI.RadGridView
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
    Friend WithEvents RadPageView1 As Telerik.WinControls.UI.RadPageView
    Friend WithEvents pvpCsv As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents pvpTemplate As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents RadCommandBar2 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement2 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement2 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents CommandBarButton1 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarButton2 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator4 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents CommandBarButton3 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator5 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents CommandBarButton4 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarLabel1 As Telerik.WinControls.UI.CommandBarLabel
    Friend WithEvents CommandBarSeparator6 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents CommandBarButton5 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents RadStatusStrip2 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents RadLabelElement2 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RadLabelElement3 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RadProgressBarElement2 As Telerik.WinControls.UI.RadProgressBarElement
    Friend WithEvents gvTemplate As Telerik.WinControls.UI.RadGridView
    Friend WithEvents txtCustomer As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtId As Telerik.WinControls.UI.RadTextBox
End Class

