<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmAndonReport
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
        Dim TableViewDefinition6 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition7 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition8 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition9 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim RadListDataItem3 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem4 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim TableViewDefinition10 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAndonReport))
        Me.RadPanel1 = New Telerik.WinControls.UI.RadPanel()
        Me.mcbQc = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbLineLead = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbIncharge = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbModelType = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.dtpTime = New Telerik.WinControls.UI.RadTimePicker()
        Me.ddMachineNo = New Telerik.WinControls.UI.RadDropDownList()
        Me.ddProblems = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel10 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.dtpDate = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.RadTextBox1 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadPanel2 = New Telerik.WinControls.UI.RadPanel()
        Me.rgvAndonReport = New Telerik.WinControls.UI.RadGridView()
        Me.CommandBarStripElement2 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbbRefresh = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator2 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbAddRecord = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbEditRecord = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbDeleteRecord = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbclose = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator3 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbExport = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbb = New Telerik.WinControls.UI.CommandBarDropDownButton()
        Me.rmiByMachine = New Telerik.WinControls.UI.RadMenuItem()
        Me.rmiByModelType = New Telerik.WinControls.UI.RadMenuItem()
        Me.CommandBarStripElement3 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement2 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CrystalDarkTheme1 = New Telerik.WinControls.Themes.CrystalDarkTheme()
        Me.CommandBarRowElement3 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRec = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadLabelElement2 = New Telerik.WinControls.UI.RadLabelElement()
        Me.lePermission = New Telerik.WinControls.UI.RadLabelElement()
        Me.CommandBarSeparator4 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.RadProgressBarElement1 = New Telerik.WinControls.UI.RadProgressBarElement()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel1.SuspendLayout()
        CType(Me.mcbQc, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbQc.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbQc.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbLineLead, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbLineLead.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbLineLead.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbIncharge, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbIncharge.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbIncharge.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbModelType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbModelType.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbModelType.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddMachineNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddProblems, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.dtpDate.SuspendLayout()
        CType(Me.RadTextBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel2.SuspendLayout()
        CType(Me.rgvAndonReport, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rgvAndonReport.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadPanel1
        '
        Me.RadPanel1.BackColor = System.Drawing.Color.Silver
        Me.RadPanel1.Controls.Add(Me.mcbQc)
        Me.RadPanel1.Controls.Add(Me.mcbLineLead)
        Me.RadPanel1.Controls.Add(Me.mcbIncharge)
        Me.RadPanel1.Controls.Add(Me.mcbModelType)
        Me.RadPanel1.Controls.Add(Me.dtpTime)
        Me.RadPanel1.Controls.Add(Me.ddMachineNo)
        Me.RadPanel1.Controls.Add(Me.ddProblems)
        Me.RadPanel1.Controls.Add(Me.RadLabel5)
        Me.RadPanel1.Controls.Add(Me.RadLabel10)
        Me.RadPanel1.Controls.Add(Me.RadLabel8)
        Me.RadPanel1.Controls.Add(Me.RadLabel7)
        Me.RadPanel1.Controls.Add(Me.RadLabel6)
        Me.RadPanel1.Controls.Add(Me.RadLabel3)
        Me.RadPanel1.Controls.Add(Me.RadLabel2)
        Me.RadPanel1.Controls.Add(Me.RadLabel1)
        Me.RadPanel1.Controls.Add(Me.dtpDate)
        Me.RadPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadPanel1.Location = New System.Drawing.Point(0, 0)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(1036, 137)
        Me.RadPanel1.TabIndex = 1
        '
        'mcbQc
        '
        Me.mcbQc.AutoFilter = True
        '
        'mcbQc.NestedRadGridView
        '
        Me.mcbQc.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbQc.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbQc.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbQc.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbQc.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbQc.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbQc.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbQc.EditorControl.MasterTemplate.EnableFiltering = True
        Me.mcbQc.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbQc.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbQc.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition6
        Me.mcbQc.EditorControl.Name = "NestedRadGridView"
        Me.mcbQc.EditorControl.ReadOnly = True
        Me.mcbQc.EditorControl.ShowGroupPanel = False
        Me.mcbQc.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbQc.EditorControl.TabIndex = 0
        Me.mcbQc.Location = New System.Drawing.Point(767, 53)
        Me.mcbQc.Margin = New System.Windows.Forms.Padding(10)
        Me.mcbQc.Name = "mcbQc"
        Me.mcbQc.Size = New System.Drawing.Size(239, 24)
        Me.mcbQc.TabIndex = 24
        Me.mcbQc.TabStop = False
        '
        'mcbLineLead
        '
        Me.mcbLineLead.AutoFilter = True
        '
        'mcbLineLead.NestedRadGridView
        '
        Me.mcbLineLead.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbLineLead.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbLineLead.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbLineLead.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbLineLead.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbLineLead.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbLineLead.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbLineLead.EditorControl.MasterTemplate.EnableFiltering = True
        Me.mcbLineLead.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbLineLead.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbLineLead.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition7
        Me.mcbLineLead.EditorControl.Name = "NestedRadGridView"
        Me.mcbLineLead.EditorControl.ReadOnly = True
        Me.mcbLineLead.EditorControl.ShowGroupPanel = False
        Me.mcbLineLead.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbLineLead.EditorControl.TabIndex = 0
        Me.mcbLineLead.Location = New System.Drawing.Point(767, 23)
        Me.mcbLineLead.Margin = New System.Windows.Forms.Padding(10)
        Me.mcbLineLead.Name = "mcbLineLead"
        Me.mcbLineLead.Size = New System.Drawing.Size(239, 24)
        Me.mcbLineLead.TabIndex = 23
        Me.mcbLineLead.TabStop = False
        '
        'mcbIncharge
        '
        Me.mcbIncharge.AutoFilter = True
        '
        'mcbIncharge.NestedRadGridView
        '
        Me.mcbIncharge.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbIncharge.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbIncharge.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbIncharge.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbIncharge.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbIncharge.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbIncharge.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbIncharge.EditorControl.MasterTemplate.EnableFiltering = True
        Me.mcbIncharge.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbIncharge.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbIncharge.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition8
        Me.mcbIncharge.EditorControl.Name = "NestedRadGridView"
        Me.mcbIncharge.EditorControl.ReadOnly = True
        Me.mcbIncharge.EditorControl.ShowGroupPanel = False
        Me.mcbIncharge.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbIncharge.EditorControl.TabIndex = 0
        Me.mcbIncharge.Location = New System.Drawing.Point(116, 83)
        Me.mcbIncharge.Margin = New System.Windows.Forms.Padding(10)
        Me.mcbIncharge.Name = "mcbIncharge"
        Me.mcbIncharge.Size = New System.Drawing.Size(239, 24)
        Me.mcbIncharge.TabIndex = 2
        Me.mcbIncharge.TabStop = False
        '
        'mcbModelType
        '
        Me.mcbModelType.AutoFilter = True
        '
        'mcbModelType.NestedRadGridView
        '
        Me.mcbModelType.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbModelType.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbModelType.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbModelType.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbModelType.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbModelType.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbModelType.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbModelType.EditorControl.MasterTemplate.EnableFiltering = True
        Me.mcbModelType.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbModelType.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbModelType.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition9
        Me.mcbModelType.EditorControl.Name = "NestedRadGridView"
        Me.mcbModelType.EditorControl.ReadOnly = True
        Me.mcbModelType.EditorControl.ShowGroupPanel = False
        Me.mcbModelType.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbModelType.EditorControl.TabIndex = 0
        Me.mcbModelType.Location = New System.Drawing.Point(115, 23)
        Me.mcbModelType.Margin = New System.Windows.Forms.Padding(10)
        Me.mcbModelType.Name = "mcbModelType"
        Me.mcbModelType.Size = New System.Drawing.Size(239, 24)
        Me.mcbModelType.TabIndex = 1
        Me.mcbModelType.TabStop = False
        '
        'dtpTime
        '
        Me.dtpTime.Location = New System.Drawing.Point(467, 83)
        Me.dtpTime.MaxValue = New Date(9999, 12, 31, 23, 59, 59, 0)
        Me.dtpTime.MinValue = New Date(CType(0, Long))
        Me.dtpTime.Name = "dtpTime"
        Me.dtpTime.Size = New System.Drawing.Size(242, 24)
        Me.dtpTime.TabIndex = 5
        Me.dtpTime.TabStop = False
        Me.dtpTime.Value = New Date(2022, 10, 27, 8, 15, 11, 387)
        '
        'ddMachineNo
        '
        Me.ddMachineNo.Location = New System.Drawing.Point(467, 20)
        Me.ddMachineNo.Name = "ddMachineNo"
        Me.ddMachineNo.Size = New System.Drawing.Size(242, 24)
        Me.ddMachineNo.TabIndex = 3
        Me.ddMachineNo.Tag = "1"
        '
        'ddProblems
        '
        RadListDataItem3.Text = "PREPROCESS"
        RadListDataItem4.Text = "LOWERCASE"
        Me.ddProblems.Items.Add(RadListDataItem3)
        Me.ddProblems.Items.Add(RadListDataItem4)
        Me.ddProblems.Location = New System.Drawing.Point(467, 52)
        Me.ddProblems.Name = "ddProblems"
        Me.ddProblems.Size = New System.Drawing.Size(242, 24)
        Me.ddProblems.TabIndex = 4
        Me.ddProblems.Tag = "1"
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(401, 57)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(60, 18)
        Me.RadLabel5.TabIndex = 8
        Me.RadLabel5.Text = "Problem/s:"
        '
        'RadLabel10
        '
        Me.RadLabel10.Location = New System.Drawing.Point(43, 29)
        Me.RadLabel10.Name = "RadLabel10"
        Me.RadLabel10.Size = New System.Drawing.Size(66, 18)
        Me.RadLabel10.TabIndex = 22
        Me.RadLabel10.Text = "Model type:"
        '
        'RadLabel8
        '
        Me.RadLabel8.Location = New System.Drawing.Point(737, 57)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(24, 18)
        Me.RadLabel8.TabIndex = 15
        Me.RadLabel8.Text = "QC:"
        '
        'RadLabel7
        '
        Me.RadLabel7.Location = New System.Drawing.Point(742, 29)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(19, 18)
        Me.RadLabel7.TabIndex = 13
        Me.RadLabel7.Text = "LL:"
        '
        'RadLabel6
        '
        Me.RadLabel6.Location = New System.Drawing.Point(1, 85)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(108, 18)
        Me.RadLabel6.TabIndex = 11
        Me.RadLabel6.Text = "Operator-In-Charge:"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(371, 87)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(90, 18)
        Me.RadLabel3.TabIndex = 7
        Me.RadLabel3.Text = "Andon Time ON:"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(389, 26)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(72, 18)
        Me.RadLabel2.TabIndex = 6
        Me.RadLabel2.Text = "Machine No.:"
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(77, 58)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(32, 18)
        Me.RadLabel1.TabIndex = 5
        Me.RadLabel1.Text = "Date:"
        '
        'dtpDate
        '
        Me.dtpDate.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtpDate.Controls.Add(Me.RadTextBox1)
        Me.dtpDate.Enabled = False
        Me.dtpDate.Location = New System.Drawing.Point(116, 53)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(238, 24)
        Me.dtpDate.TabIndex = 2
        Me.dtpDate.TabStop = False
        Me.dtpDate.Text = "Wednesday, September 21, 2022"
        Me.dtpDate.Value = New Date(2022, 9, 21, 7, 41, 11, 229)
        '
        'RadTextBox1
        '
        Me.RadTextBox1.Location = New System.Drawing.Point(0, 28)
        Me.RadTextBox1.Name = "RadTextBox1"
        Me.RadTextBox1.Size = New System.Drawing.Size(204, 24)
        Me.RadTextBox1.TabIndex = 5
        '
        'RadPanel2
        '
        Me.RadPanel2.Controls.Add(Me.rgvAndonReport)
        Me.RadPanel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RadPanel2.Location = New System.Drawing.Point(0, 224)
        Me.RadPanel2.Name = "RadPanel2"
        Me.RadPanel2.Size = New System.Drawing.Size(1036, 332)
        Me.RadPanel2.TabIndex = 5
        '
        'rgvAndonReport
        '
        Me.rgvAndonReport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rgvAndonReport.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.rgvAndonReport.MasterTemplate.AllowAddNewRow = False
        Me.rgvAndonReport.MasterTemplate.AllowDragToGroup = False
        Me.rgvAndonReport.MasterTemplate.AllowRowHeaderContextMenu = False
        Me.rgvAndonReport.MasterTemplate.AllowRowResize = False
        Me.rgvAndonReport.MasterTemplate.ViewDefinition = TableViewDefinition10
        Me.rgvAndonReport.Name = "rgvAndonReport"
        Me.rgvAndonReport.Size = New System.Drawing.Size(1036, 332)
        Me.rgvAndonReport.TabIndex = 0
        '
        'CommandBarStripElement2
        '
        Me.CommandBarStripElement2.DisplayName = "CommandBarStripElement2"
        Me.CommandBarStripElement2.Name = "CommandBarStripElement2"
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Name = "CommandBarRowElement1"
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1, Me.CommandBarStripElement3})
        Me.CommandBarRowElement1.Text = ""
        Me.CommandBarRowElement1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement1.UseCompatibleTextRendering = False
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement1.DisplayName = "Tool Bar"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbRefresh, Me.CommandBarSeparator2, Me.cbbAddRecord, Me.cbbEditRecord, Me.cbbDeleteRecord, Me.cbbclose, Me.CommandBarSeparator3, Me.cbbExport, Me.cbb})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        Me.CommandBarStripElement1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement1.UseCompatibleTextRendering = False
        '
        'cbbRefresh
        '
        Me.cbbRefresh.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbRefresh.DisplayName = "Refresh"
        Me.cbbRefresh.DrawText = True
        Me.cbbRefresh.Image = CType(resources.GetObject("cbbRefresh.Image"), System.Drawing.Image)
        Me.cbbRefresh.Name = "cbbRefresh"
        Me.cbbRefresh.Text = "Refresh"
        Me.cbbRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbRefresh.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbRefresh.UseCompatibleTextRendering = False
        '
        'CommandBarSeparator2
        '
        Me.CommandBarSeparator2.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator2.DisplayName = "Separator 1"
        Me.CommandBarSeparator2.Name = "CommandBarSeparator2"
        Me.CommandBarSeparator2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator2.UseCompatibleTextRendering = False
        Me.CommandBarSeparator2.VisibleInOverflowMenu = False
        '
        'cbbAddRecord
        '
        Me.cbbAddRecord.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbAddRecord.DisplayName = "Add Record"
        Me.cbbAddRecord.DrawText = True
        Me.cbbAddRecord.Image = CType(resources.GetObject("cbbAddRecord.Image"), System.Drawing.Image)
        Me.cbbAddRecord.Name = "cbbAddRecord"
        Me.cbbAddRecord.Text = "Add Record"
        Me.cbbAddRecord.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbAddRecord.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbAddRecord.UseCompatibleTextRendering = False
        '
        'cbbEditRecord
        '
        Me.cbbEditRecord.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbEditRecord.DisplayName = "Edit Record"
        Me.cbbEditRecord.DrawText = True
        Me.cbbEditRecord.Image = CType(resources.GetObject("cbbEditRecord.Image"), System.Drawing.Image)
        Me.cbbEditRecord.Name = "cbbEditRecord"
        Me.cbbEditRecord.Text = "Engineer Action"
        Me.cbbEditRecord.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbEditRecord.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbEditRecord.UseCompatibleTextRendering = False
        '
        'cbbDeleteRecord
        '
        Me.cbbDeleteRecord.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbDeleteRecord.DisplayName = "Delete Record"
        Me.cbbDeleteRecord.DrawText = True
        Me.cbbDeleteRecord.Image = CType(resources.GetObject("cbbDeleteRecord.Image"), System.Drawing.Image)
        Me.cbbDeleteRecord.Name = "cbbDeleteRecord"
        Me.cbbDeleteRecord.Text = "Delete Record"
        Me.cbbDeleteRecord.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbDeleteRecord.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbDeleteRecord.UseCompatibleTextRendering = False
        '
        'cbbclose
        '
        Me.cbbclose.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbclose.DisplayName = "CommandBarButton1"
        Me.cbbclose.DrawText = True
        Me.cbbclose.Image = CType(resources.GetObject("cbbclose.Image"), System.Drawing.Image)
        Me.cbbclose.Name = "cbbclose"
        Me.cbbclose.Text = "Close Report"
        Me.cbbclose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbclose.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbclose.UseCompatibleTextRendering = False
        '
        'CommandBarSeparator3
        '
        Me.CommandBarSeparator3.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator3.DisplayName = "Separator 2"
        Me.CommandBarSeparator3.Name = "CommandBarSeparator3"
        Me.CommandBarSeparator3.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator3.UseCompatibleTextRendering = False
        Me.CommandBarSeparator3.VisibleInOverflowMenu = False
        '
        'cbbExport
        '
        Me.cbbExport.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbExport.DisplayName = "Export Data"
        Me.cbbExport.DrawText = True
        Me.cbbExport.Image = CType(resources.GetObject("cbbExport.Image"), System.Drawing.Image)
        Me.cbbExport.Name = "cbbExport"
        Me.cbbExport.Text = "Export Data"
        Me.cbbExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbExport.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbExport.UseCompatibleTextRendering = False
        '
        'cbb
        '
        Me.cbb.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbb.DisplayName = "View Report"
        Me.cbb.DrawText = True
        Me.cbb.Image = CType(resources.GetObject("cbb.Image"), System.Drawing.Image)
        Me.cbb.Items.AddRange(New Telerik.WinControls.RadItem() {Me.rmiByMachine, Me.rmiByModelType})
        Me.cbb.Name = "cbb"
        Me.cbb.Text = "View Report"
        Me.cbb.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbb.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbb.UseCompatibleTextRendering = False
        '
        'rmiByMachine
        '
        Me.rmiByMachine.ClickMode = Telerik.WinControls.ClickMode.Press
        Me.rmiByMachine.Name = "rmiByMachine"
        Me.rmiByMachine.Text = "By Machine"
        Me.rmiByMachine.UseCompatibleTextRendering = False
        '
        'rmiByModelType
        '
        Me.rmiByModelType.Name = "rmiByModelType"
        Me.rmiByModelType.Text = "By Model Type"
        Me.rmiByModelType.UseCompatibleTextRendering = False
        '
        'CommandBarStripElement3
        '
        Me.CommandBarStripElement3.DisplayName = "CommandBarStripElement3"
        Me.CommandBarStripElement3.Name = "CommandBarStripElement3"
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 137)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1, Me.CommandBarRowElement2})
        Me.RadCommandBar1.Size = New System.Drawing.Size(1036, 87)
        Me.RadCommandBar1.TabIndex = 4
        Me.RadCommandBar1.ThemeName = "CrystalDark"
        '
        'CommandBarRowElement2
        '
        Me.CommandBarRowElement2.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement2.Name = "CommandBarRowElement2"
        '
        'CommandBarRowElement3
        '
        Me.CommandBarRowElement3.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement3.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement3.Name = "CommandBarRowElement3"
        Me.CommandBarRowElement3.Text = ""
        Me.CommandBarRowElement3.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement3.UseCompatibleTextRendering = False
        '
        'RadLabelElement1
        '
        Me.RadLabelElement1.Name = "RadLabelElement1"
        Me.RadStatusStrip1.SetSpring(Me.RadLabelElement1, False)
        Me.RadLabelElement1.Text = "Records Found:"
        Me.RadLabelElement1.TextWrap = True
        Me.RadLabelElement1.UseCompatibleTextRendering = False
        '
        'leCountRec
        '
        Me.leCountRec.Name = "leCountRec"
        Me.RadStatusStrip1.SetSpring(Me.leCountRec, True)
        Me.leCountRec.Text = "0"
        Me.leCountRec.TextWrap = True
        Me.leCountRec.UseCompatibleTextRendering = False
        '
        'RadLabelElement2
        '
        Me.RadLabelElement2.Name = "RadLabelElement2"
        Me.RadStatusStrip1.SetSpring(Me.RadLabelElement2, False)
        Me.RadLabelElement2.Text = "Permission:"
        Me.RadLabelElement2.TextWrap = True
        Me.RadLabelElement2.UseCompatibleTextRendering = False
        '
        'lePermission
        '
        Me.lePermission.Name = "lePermission"
        Me.RadStatusStrip1.SetSpring(Me.lePermission, False)
        Me.lePermission.Text = "lePermission"
        Me.lePermission.TextWrap = True
        Me.lePermission.UseCompatibleTextRendering = False
        '
        'CommandBarSeparator4
        '
        Me.CommandBarSeparator4.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator4.Name = "CommandBarSeparator4"
        Me.RadStatusStrip1.SetSpring(Me.CommandBarSeparator4, False)
        Me.CommandBarSeparator4.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator4.UseCompatibleTextRendering = False
        Me.CommandBarSeparator4.VisibleInOverflowMenu = False
        '
        'RadProgressBarElement1
        '
        Me.RadProgressBarElement1.AutoSize = False
        Me.RadProgressBarElement1.Bounds = New System.Drawing.Rectangle(0, 0, 100, 21)
        Me.RadProgressBarElement1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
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
        Me.RadProgressBarElement1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.RadProgressBarElement1.UseCompatibleTextRendering = False
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRec, Me.RadLabelElement2, Me.lePermission, Me.CommandBarSeparator4, Me.RadProgressBarElement1})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 556)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(1036, 27)
        Me.RadStatusStrip1.TabIndex = 6
        Me.RadStatusStrip1.ThemeName = "CrystalDark"
        '
        'FrmAndonReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1036, 583)
        Me.Controls.Add(Me.RadPanel2)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.Controls.Add(Me.RadPanel1)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Name = "FrmAndonReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Andon Action Report"
        Me.ThemeName = "CrystalDark"
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel1.ResumeLayout(False)
        Me.RadPanel1.PerformLayout()
        CType(Me.mcbQc.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbQc.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbQc, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbLineLead.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbLineLead.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbLineLead, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbIncharge.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbIncharge.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbIncharge, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbModelType.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbModelType.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbModelType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddMachineNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddProblems, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).EndInit()
        Me.dtpDate.ResumeLayout(False)
        Me.dtpDate.PerformLayout()
        CType(Me.RadTextBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel2.ResumeLayout(False)
        CType(Me.rgvAndonReport.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rgvAndonReport, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RadPanel1 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents RadLabel10 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents dtpDate As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents ddProblems As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadTextBox1 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadPanel2 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents rgvAndonReport As Telerik.WinControls.UI.RadGridView
    Friend WithEvents CommandBarStripElement2 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents ddMachineNo As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents dtpTime As Telerik.WinControls.UI.RadTimePicker
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents cbbRefresh As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator2 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbAddRecord As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbEditRecord As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbDeleteRecord As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbclose As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator3 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbExport As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbb As Telerik.WinControls.UI.CommandBarDropDownButton
    Friend WithEvents rmiByMachine As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents rmiByModelType As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents mcbModelType As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents CommandBarStripElement3 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents CommandBarRowElement2 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents CommandBarRowElement3 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents mcbIncharge As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbLineLead As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbQc As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents leCountRec As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RadLabelElement2 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents lePermission As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents CommandBarSeparator4 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents RadProgressBarElement1 As Telerik.WinControls.UI.RadProgressBarElement
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
End Class

