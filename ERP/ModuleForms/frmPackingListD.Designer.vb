<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPackingListD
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPackingListD))
        Dim RadListDataItem6 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem7 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem8 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem9 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem1 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem2 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem3 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem4 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem5 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Me.RadPanel1 = New Telerik.WinControls.UI.RadPanel()
        Me.mcbPartNo = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.drpPONo = New Telerik.WinControls.UI.RadDropDownList()
        Me.numQty = New Telerik.WinControls.UI.RadSpinEditor()
        Me.drpPartName = New Telerik.WinControls.UI.RadDropDownList()
        Me.txtLotNo = New Telerik.WinControls.UI.RadTextBox()
        Me.numNoOfBox = New Telerik.WinControls.UI.RadSpinEditor()
        Me.drpQtyPerBox = New Telerik.WinControls.UI.RadDropDownList()
        Me.txtID = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.txtPLID = New Telerik.WinControls.UI.RadTextBox()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRec = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadProgressBarElement1 = New Telerik.WinControls.UI.RadProgressBarElement()
        Me.gvData = New Telerik.WinControls.UI.RadGridView()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbbRefresh = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator1 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbAdd = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbDelete = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbEdit = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbAddPallets = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbTransfer = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator2 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbddOptions = New Telerik.WinControls.UI.CommandBarDropDownButton()
        Me.miEnableFiltering = New Telerik.WinControls.UI.RadMenuItem()
        Me.miEnableGrouping = New Telerik.WinControls.UI.RadMenuItem()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.chkEnablePallet = New Telerik.WinControls.UI.RadCheckBox()
        Me.lblECINo = New Telerik.WinControls.UI.RadLabel()
        Me.txtECINo = New Telerik.WinControls.UI.RadTextBox()
        Me.lblECIDescription = New Telerik.WinControls.UI.RadLabel()
        Me.numPalletNo = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblTimesDelivered = New Telerik.WinControls.UI.RadLabel()
        Me.lblWidth = New Telerik.WinControls.UI.RadLabel()
        Me.numNetWeight = New Telerik.WinControls.UI.RadSpinEditor()
        Me.numPalletNoYear = New Telerik.WinControls.UI.RadSpinEditor()
        Me.numGrossWeight = New Telerik.WinControls.UI.RadSpinEditor()
        Me.drpContainerType = New Telerik.WinControls.UI.RadDropDownList()
        Me.txtECIDescription = New Telerik.WinControls.UI.RadTextBox()
        Me.lblLength = New Telerik.WinControls.UI.RadLabel()
        Me.lblNetWeight = New Telerik.WinControls.UI.RadLabel()
        Me.lblUOM = New Telerik.WinControls.UI.RadLabel()
        Me.lblPalletNoYear = New Telerik.WinControls.UI.RadLabel()
        Me.lblHeight = New Telerik.WinControls.UI.RadLabel()
        Me.numHeight = New Telerik.WinControls.UI.RadSpinEditor()
        Me.drpPalletType = New Telerik.WinControls.UI.RadDropDownList()
        Me.lblPalletNo = New Telerik.WinControls.UI.RadLabel()
        Me.lblCubicMeter = New Telerik.WinControls.UI.RadLabel()
        Me.drpTimesDelivered = New Telerik.WinControls.UI.RadDropDownList()
        Me.numCubicMeter = New Telerik.WinControls.UI.RadSpinEditor()
        Me.numWidth = New Telerik.WinControls.UI.RadSpinEditor()
        Me.drpUOM = New Telerik.WinControls.UI.RadDropDownList()
        Me.lblContainerType = New Telerik.WinControls.UI.RadLabel()
        Me.lblGrossWeight = New Telerik.WinControls.UI.RadLabel()
        Me.lblPalletType = New Telerik.WinControls.UI.RadLabel()
        Me.numLength = New Telerik.WinControls.UI.RadSpinEditor()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel1.SuspendLayout()
        CType(Me.mcbPartNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPartNo.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPartNo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.drpPONo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.drpPartName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtLotNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numNoOfBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.drpQtyPerBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPLID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gvData.SuspendLayout()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkEnablePallet, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblECINo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtECINo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblECIDescription, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numPalletNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblTimesDelivered, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblWidth, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numNetWeight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numPalletNoYear, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numGrossWeight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.drpContainerType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtECIDescription, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblLength, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblNetWeight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblUOM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPalletNoYear, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblHeight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numHeight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.drpPalletType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPalletNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblCubicMeter, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.drpTimesDelivered, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numCubicMeter, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numWidth, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.drpUOM, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblContainerType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblGrossWeight, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPalletType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numLength, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadPanel1
        '
        Me.RadPanel1.AutoScroll = True
        Me.RadPanel1.BackColor = System.Drawing.Color.Silver
        Me.RadPanel1.Controls.Add(Me.chkEnablePallet)
        Me.RadPanel1.Controls.Add(Me.RadLabel8)
        Me.RadPanel1.Controls.Add(Me.RadLabel7)
        Me.RadPanel1.Controls.Add(Me.RadLabel6)
        Me.RadPanel1.Controls.Add(Me.RadLabel5)
        Me.RadPanel1.Controls.Add(Me.RadLabel4)
        Me.RadPanel1.Controls.Add(Me.RadLabel3)
        Me.RadPanel1.Controls.Add(Me.RadLabel2)
        Me.RadPanel1.Controls.Add(Me.mcbPartNo)
        Me.RadPanel1.Controls.Add(Me.drpPONo)
        Me.RadPanel1.Controls.Add(Me.numQty)
        Me.RadPanel1.Controls.Add(Me.drpPartName)
        Me.RadPanel1.Controls.Add(Me.txtLotNo)
        Me.RadPanel1.Controls.Add(Me.numNoOfBox)
        Me.RadPanel1.Controls.Add(Me.drpQtyPerBox)
        Me.RadPanel1.Controls.Add(Me.txtID)
        Me.RadPanel1.Controls.Add(Me.RadLabel1)
        Me.RadPanel1.Controls.Add(Me.txtPLID)
        Me.RadPanel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.RadPanel1.Location = New System.Drawing.Point(0, 0)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(322, 720)
        Me.RadPanel1.TabIndex = 0
        '
        'mcbPartNo
        '
        Me.mcbPartNo.AutoSize = False
        '
        'mcbPartNo.NestedRadGridView
        '
        Me.mcbPartNo.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbPartNo.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbPartNo.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbPartNo.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbPartNo.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbPartNo.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbPartNo.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbPartNo.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbPartNo.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbPartNo.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbPartNo.EditorControl.Name = "NestedRadGridView"
        Me.mcbPartNo.EditorControl.ReadOnly = True
        Me.mcbPartNo.EditorControl.ShowGroupPanel = False
        Me.mcbPartNo.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbPartNo.EditorControl.TabIndex = 0
        Me.mcbPartNo.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.mcbPartNo.Location = New System.Drawing.Point(77, 71)
        Me.mcbPartNo.Name = "mcbPartNo"
        Me.mcbPartNo.Size = New System.Drawing.Size(226, 24)
        Me.mcbPartNo.TabIndex = 31
        Me.mcbPartNo.TabStop = False
        '
        'drpPONo
        '
        Me.drpPONo.AutoSize = False
        Me.drpPONo.DropDownAnimationEnabled = True
        Me.drpPONo.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        Me.drpPONo.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.drpPONo.Location = New System.Drawing.Point(77, 46)
        Me.drpPONo.Name = "drpPONo"
        Me.drpPONo.Size = New System.Drawing.Size(226, 24)
        Me.drpPONo.TabIndex = 32
        '
        'numQty
        '
        Me.numQty.AutoSize = False
        Me.numQty.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.numQty.Location = New System.Drawing.Point(77, 177)
        Me.numQty.Maximum = New Decimal(New Integer() {9999999, 0, 0, 0})
        Me.numQty.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numQty.Name = "numQty"
        Me.numQty.NullableValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numQty.Size = New System.Drawing.Size(226, 24)
        Me.numQty.TabIndex = 36
        Me.numQty.TabStop = False
        Me.numQty.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.numQty.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'drpPartName
        '
        Me.drpPartName.AutoSize = False
        Me.drpPartName.DropDownAnimationEnabled = True
        Me.drpPartName.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        Me.drpPartName.Enabled = False
        Me.drpPartName.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.drpPartName.Location = New System.Drawing.Point(77, 97)
        Me.drpPartName.Name = "drpPartName"
        Me.drpPartName.Size = New System.Drawing.Size(226, 24)
        Me.drpPartName.TabIndex = 33
        '
        'txtLotNo
        '
        Me.txtLotNo.AutoSize = False
        Me.txtLotNo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLotNo.Location = New System.Drawing.Point(77, 205)
        Me.txtLotNo.MaxLength = 255
        Me.txtLotNo.Name = "txtLotNo"
        Me.txtLotNo.Size = New System.Drawing.Size(226, 24)
        Me.txtLotNo.TabIndex = 37
        '
        'numNoOfBox
        '
        Me.numNoOfBox.AutoSize = False
        Me.numNoOfBox.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.numNoOfBox.Location = New System.Drawing.Point(77, 149)
        Me.numNoOfBox.Maximum = New Decimal(New Integer() {9999999, 0, 0, 0})
        Me.numNoOfBox.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numNoOfBox.Name = "numNoOfBox"
        Me.numNoOfBox.NullableValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numNoOfBox.Size = New System.Drawing.Size(226, 24)
        Me.numNoOfBox.TabIndex = 35
        Me.numNoOfBox.TabStop = False
        Me.numNoOfBox.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.numNoOfBox.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'drpQtyPerBox
        '
        Me.drpQtyPerBox.AutoSize = False
        Me.drpQtyPerBox.DropDownAnimationEnabled = True
        Me.drpQtyPerBox.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        Me.drpQtyPerBox.Enabled = False
        Me.drpQtyPerBox.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.drpQtyPerBox.Location = New System.Drawing.Point(77, 123)
        Me.drpQtyPerBox.Name = "drpQtyPerBox"
        Me.drpQtyPerBox.Size = New System.Drawing.Size(226, 24)
        Me.drpQtyPerBox.TabIndex = 34
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(3, 3)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(23, 24)
        Me.txtID.TabIndex = 2
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(37, 23)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(34, 18)
        Me.RadLabel1.TabIndex = 1
        Me.RadLabel1.Text = "PL ID:"
        '
        'txtPLID
        '
        Me.txtPLID.Enabled = False
        Me.txtPLID.Location = New System.Drawing.Point(77, 20)
        Me.txtPLID.Name = "txtPLID"
        Me.txtPLID.Size = New System.Drawing.Size(226, 24)
        Me.txtPLID.TabIndex = 0
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRec, Me.RadProgressBarElement1})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(322, 696)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(549, 24)
        Me.RadStatusStrip1.TabIndex = 1
        '
        'RadLabelElement1
        '
        Me.RadLabelElement1.Name = "RadLabelElement1"
        Me.RadStatusStrip1.SetSpring(Me.RadLabelElement1, False)
        Me.RadLabelElement1.Text = "Number of Item(s):"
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
        Me.gvData.Controls.Add(Me.lblECINo)
        Me.gvData.Controls.Add(Me.numLength)
        Me.gvData.Controls.Add(Me.txtECINo)
        Me.gvData.Controls.Add(Me.lblPalletType)
        Me.gvData.Controls.Add(Me.lblECIDescription)
        Me.gvData.Controls.Add(Me.lblGrossWeight)
        Me.gvData.Controls.Add(Me.numPalletNo)
        Me.gvData.Controls.Add(Me.lblContainerType)
        Me.gvData.Controls.Add(Me.lblTimesDelivered)
        Me.gvData.Controls.Add(Me.drpUOM)
        Me.gvData.Controls.Add(Me.lblWidth)
        Me.gvData.Controls.Add(Me.numWidth)
        Me.gvData.Controls.Add(Me.numNetWeight)
        Me.gvData.Controls.Add(Me.numCubicMeter)
        Me.gvData.Controls.Add(Me.numPalletNoYear)
        Me.gvData.Controls.Add(Me.drpTimesDelivered)
        Me.gvData.Controls.Add(Me.numGrossWeight)
        Me.gvData.Controls.Add(Me.lblCubicMeter)
        Me.gvData.Controls.Add(Me.drpContainerType)
        Me.gvData.Controls.Add(Me.lblPalletNo)
        Me.gvData.Controls.Add(Me.txtECIDescription)
        Me.gvData.Controls.Add(Me.drpPalletType)
        Me.gvData.Controls.Add(Me.lblLength)
        Me.gvData.Controls.Add(Me.numHeight)
        Me.gvData.Controls.Add(Me.lblNetWeight)
        Me.gvData.Controls.Add(Me.lblHeight)
        Me.gvData.Controls.Add(Me.lblUOM)
        Me.gvData.Controls.Add(Me.lblPalletNoYear)
        Me.gvData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvData.Location = New System.Drawing.Point(322, 54)
        '
        '
        '
        Me.gvData.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.gvData.Name = "gvData"
        Me.gvData.Size = New System.Drawing.Size(549, 642)
        Me.gvData.TabIndex = 2
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(322, 0)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(549, 54)
        Me.RadCommandBar1.TabIndex = 3
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Name = "CommandBarRowElement1"
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1})
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisplayName = "CommandBarStripElement1"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbRefresh, Me.CommandBarSeparator1, Me.cbbAdd, Me.cbbDelete, Me.cbbEdit, Me.cbbAddPallets, Me.cbbTransfer, Me.CommandBarSeparator2, Me.cbddOptions})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        Me.CommandBarStripElement1.StretchVertically = True
        Me.CommandBarStripElement1.UseDefaultDisabledPaint = False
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
        'cbbAdd
        '
        Me.cbbAdd.DisplayName = "Add Items"
        Me.cbbAdd.DrawText = True
        Me.cbbAdd.Image = CType(resources.GetObject("cbbAdd.Image"), System.Drawing.Image)
        Me.cbbAdd.Name = "cbbAdd"
        Me.cbbAdd.Text = "Add Items"
        Me.cbbAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbDelete
        '
        Me.cbbDelete.DisplayName = "Delete"
        Me.cbbDelete.DrawText = True
        Me.cbbDelete.Image = CType(resources.GetObject("cbbDelete.Image"), System.Drawing.Image)
        Me.cbbDelete.Name = "cbbDelete"
        Me.cbbDelete.Text = "Delete"
        Me.cbbDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbEdit
        '
        Me.cbbEdit.DisplayName = "Edit"
        Me.cbbEdit.DrawText = True
        Me.cbbEdit.Image = CType(resources.GetObject("cbbEdit.Image"), System.Drawing.Image)
        Me.cbbEdit.Name = "cbbEdit"
        Me.cbbEdit.Text = "Edit"
        Me.cbbEdit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbAddPallets
        '
        Me.cbbAddPallets.DisplayName = "AddPallets"
        Me.cbbAddPallets.DrawText = True
        Me.cbbAddPallets.Image = CType(resources.GetObject("cbbAddPallets.Image"), System.Drawing.Image)
        Me.cbbAddPallets.Name = "cbbAddPallets"
        Me.cbbAddPallets.Text = "Add Pallets"
        Me.cbbAddPallets.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbTransfer
        '
        Me.cbbTransfer.DisplayName = "Transfer"
        Me.cbbTransfer.DrawText = True
        Me.cbbTransfer.Image = CType(resources.GetObject("cbbTransfer.Image"), System.Drawing.Image)
        Me.cbbTransfer.Name = "cbbTransfer"
        Me.cbbTransfer.Text = "Transfer"
        Me.cbbTransfer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'CommandBarSeparator2
        '
        Me.CommandBarSeparator2.DisplayName = "Separator 2"
        Me.CommandBarSeparator2.Name = "CommandBarSeparator2"
        Me.CommandBarSeparator2.VisibleInOverflowMenu = False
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
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(29, 50)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(44, 18)
        Me.RadLabel2.TabIndex = 2
        Me.RadLabel2.Text = "PO No.:"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(24, 74)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(49, 18)
        Me.RadLabel3.TabIndex = 39
        Me.RadLabel3.Text = "Part No.:"
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(11, 100)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(62, 18)
        Me.RadLabel4.TabIndex = 40
        Me.RadLabel4.Text = "Part Name:"
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(5, 127)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(68, 18)
        Me.RadLabel5.TabIndex = 41
        Me.RadLabel5.Text = "Qty per box:"
        '
        'RadLabel6
        '
        Me.RadLabel6.Location = New System.Drawing.Point(12, 153)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(61, 18)
        Me.RadLabel6.TabIndex = 42
        Me.RadLabel6.Text = "No. of box:"
        '
        'RadLabel7
        '
        Me.RadLabel7.Location = New System.Drawing.Point(18, 181)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(55, 18)
        Me.RadLabel7.TabIndex = 43
        Me.RadLabel7.Text = "Total Qty:"
        '
        'RadLabel8
        '
        Me.RadLabel8.Location = New System.Drawing.Point(28, 208)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(45, 18)
        Me.RadLabel8.TabIndex = 44
        Me.RadLabel8.Text = "Lot No.:"
        '
        'chkEnablePallet
        '
        Me.chkEnablePallet.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkEnablePallet.Location = New System.Drawing.Point(77, 232)
        Me.chkEnablePallet.Name = "chkEnablePallet"
        Me.chkEnablePallet.Size = New System.Drawing.Size(105, 18)
        Me.chkEnablePallet.TabIndex = 73
        Me.chkEnablePallet.Text = "Enable Pallet No."
        Me.chkEnablePallet.ThemeName = "Office2013Light"
        Me.chkEnablePallet.ToggleState = Telerik.WinControls.Enumerations.ToggleState.[On]
        '
        'lblECINo
        '
        Me.lblECINo.BackColor = System.Drawing.Color.Transparent
        Me.lblECINo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblECINo.Location = New System.Drawing.Point(73, 454)
        Me.lblECINo.Name = "lblECINo"
        Me.lblECINo.Size = New System.Drawing.Size(57, 25)
        Me.lblECINo.TabIndex = 72
        Me.lblECINo.Text = "ECI No"
        Me.lblECINo.ThemeName = "Office2013Light"
        '
        'txtECINo
        '
        Me.txtECINo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtECINo.Location = New System.Drawing.Point(136, 454)
        Me.txtECINo.MaxLength = 255
        Me.txtECINo.Name = "txtECINo"
        Me.txtECINo.Size = New System.Drawing.Size(200, 31)
        Me.txtECINo.TabIndex = 70
        '
        'lblECIDescription
        '
        Me.lblECIDescription.BackColor = System.Drawing.Color.Transparent
        Me.lblECIDescription.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblECIDescription.Location = New System.Drawing.Point(12, 490)
        Me.lblECIDescription.Name = "lblECIDescription"
        Me.lblECIDescription.Size = New System.Drawing.Size(118, 25)
        Me.lblECIDescription.TabIndex = 55
        Me.lblECIDescription.Text = "ECI Description"
        Me.lblECIDescription.ThemeName = "Office2013Light"
        '
        'numPalletNo
        '
        Me.numPalletNo.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.numPalletNo.Location = New System.Drawing.Point(136, 30)
        Me.numPalletNo.Maximum = New Decimal(New Integer() {9999999, 0, 0, 0})
        Me.numPalletNo.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numPalletNo.Name = "numPalletNo"
        Me.numPalletNo.NullableValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.numPalletNo.Size = New System.Drawing.Size(200, 31)
        Me.numPalletNo.TabIndex = 58
        Me.numPalletNo.TabStop = False
        Me.numPalletNo.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.numPalletNo.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'lblTimesDelivered
        '
        Me.lblTimesDelivered.BackColor = System.Drawing.Color.Transparent
        Me.lblTimesDelivered.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTimesDelivered.Location = New System.Drawing.Point(-26, 418)
        Me.lblTimesDelivered.Name = "lblTimesDelivered"
        Me.lblTimesDelivered.Size = New System.Drawing.Size(156, 25)
        Me.lblTimesDelivered.TabIndex = 54
        Me.lblTimesDelivered.Text = "No of Initial Delivery"
        Me.lblTimesDelivered.ThemeName = "Office2013Light"
        '
        'lblWidth
        '
        Me.lblWidth.BackColor = System.Drawing.Color.Transparent
        Me.lblWidth.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWidth.Location = New System.Drawing.Point(78, 349)
        Me.lblWidth.Name = "lblWidth"
        Me.lblWidth.Size = New System.Drawing.Size(52, 25)
        Me.lblWidth.TabIndex = 53
        Me.lblWidth.Text = "Width"
        Me.lblWidth.ThemeName = "Office2013Light"
        '
        'numNetWeight
        '
        Me.numNetWeight.DecimalPlaces = 2
        Me.numNetWeight.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.numNetWeight.Increment = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.numNetWeight.Location = New System.Drawing.Point(136, 208)
        Me.numNetWeight.Maximum = New Decimal(New Integer() {9999999, 0, 0, 0})
        Me.numNetWeight.Name = "numNetWeight"
        Me.numNetWeight.ReadOnly = True
        Me.numNetWeight.Size = New System.Drawing.Size(200, 31)
        Me.numNetWeight.TabIndex = 63
        Me.numNetWeight.TabStop = False
        Me.numNetWeight.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        CType(Me.numNetWeight.GetChildAt(0), Telerik.WinControls.UI.RadSpinElement).BackColor = System.Drawing.SystemColors.ButtonFace
        CType(Me.numNetWeight.GetChildAt(0).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).BackColor2 = System.Drawing.SystemColors.Control
        CType(Me.numNetWeight.GetChildAt(0).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).BackColor = System.Drawing.SystemColors.ButtonFace
        CType(Me.numNetWeight.GetChildAt(0).GetChildAt(0), Telerik.WinControls.Primitives.FillPrimitive).SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None
        '
        'numPalletNoYear
        '
        Me.numPalletNoYear.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.numPalletNoYear.Location = New System.Drawing.Point(136, 66)
        Me.numPalletNoYear.Maximum = New Decimal(New Integer() {9999999, 0, 0, 0})
        Me.numPalletNoYear.Name = "numPalletNoYear"
        Me.numPalletNoYear.Size = New System.Drawing.Size(200, 31)
        Me.numPalletNoYear.TabIndex = 59
        Me.numPalletNoYear.TabStop = False
        Me.numPalletNoYear.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        '
        'numGrossWeight
        '
        Me.numGrossWeight.DecimalPlaces = 2
        Me.numGrossWeight.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.numGrossWeight.Increment = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.numGrossWeight.Location = New System.Drawing.Point(136, 241)
        Me.numGrossWeight.Maximum = New Decimal(New Integer() {9999999, 0, 0, 0})
        Me.numGrossWeight.Name = "numGrossWeight"
        Me.numGrossWeight.ReadOnly = True
        Me.numGrossWeight.Size = New System.Drawing.Size(200, 31)
        Me.numGrossWeight.TabIndex = 64
        Me.numGrossWeight.TabStop = False
        Me.numGrossWeight.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        CType(Me.numGrossWeight.GetChildAt(0), Telerik.WinControls.UI.RadSpinElement).BackColor = System.Drawing.SystemColors.ButtonFace
        '
        'drpContainerType
        '
        Me.drpContainerType.DropDownAnimationEnabled = True
        Me.drpContainerType.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.drpContainerType.Location = New System.Drawing.Point(136, 138)
        Me.drpContainerType.Name = "drpContainerType"
        Me.drpContainerType.Size = New System.Drawing.Size(200, 31)
        Me.drpContainerType.TabIndex = 61
        '
        'txtECIDescription
        '
        Me.txtECIDescription.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtECIDescription.Location = New System.Drawing.Point(136, 490)
        Me.txtECIDescription.MaxLength = 255
        Me.txtECIDescription.Name = "txtECIDescription"
        Me.txtECIDescription.Size = New System.Drawing.Size(200, 31)
        Me.txtECIDescription.TabIndex = 71
        '
        'lblLength
        '
        Me.lblLength.BackColor = System.Drawing.Color.Transparent
        Me.lblLength.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLength.Location = New System.Drawing.Point(72, 313)
        Me.lblLength.Name = "lblLength"
        Me.lblLength.Size = New System.Drawing.Size(58, 25)
        Me.lblLength.TabIndex = 50
        Me.lblLength.Text = "Length"
        Me.lblLength.ThemeName = "Office2013Light"
        '
        'lblNetWeight
        '
        Me.lblNetWeight.BackColor = System.Drawing.Color.Transparent
        Me.lblNetWeight.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNetWeight.Location = New System.Drawing.Point(39, 208)
        Me.lblNetWeight.Name = "lblNetWeight"
        Me.lblNetWeight.Size = New System.Drawing.Size(91, 25)
        Me.lblNetWeight.TabIndex = 49
        Me.lblNetWeight.Text = "Net Weight"
        Me.lblNetWeight.ThemeName = "Office2013Light"
        '
        'lblUOM
        '
        Me.lblUOM.BackColor = System.Drawing.Color.Transparent
        Me.lblUOM.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUOM.Location = New System.Drawing.Point(84, 174)
        Me.lblUOM.Name = "lblUOM"
        Me.lblUOM.Size = New System.Drawing.Size(46, 25)
        Me.lblUOM.TabIndex = 45
        Me.lblUOM.Text = "UOM"
        Me.lblUOM.ThemeName = "Office2013Light"
        '
        'lblPalletNoYear
        '
        Me.lblPalletNoYear.BackColor = System.Drawing.Color.Transparent
        Me.lblPalletNoYear.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPalletNoYear.Location = New System.Drawing.Point(10, 66)
        Me.lblPalletNoYear.Name = "lblPalletNoYear"
        Me.lblPalletNoYear.Size = New System.Drawing.Size(121, 25)
        Me.lblPalletNoYear.TabIndex = 47
        Me.lblPalletNoYear.Text = "Pallet No / Year"
        Me.lblPalletNoYear.ThemeName = "Office2013Light"
        '
        'lblHeight
        '
        Me.lblHeight.BackColor = System.Drawing.Color.Transparent
        Me.lblHeight.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeight.Location = New System.Drawing.Point(73, 382)
        Me.lblHeight.Name = "lblHeight"
        Me.lblHeight.Size = New System.Drawing.Size(57, 25)
        Me.lblHeight.TabIndex = 46
        Me.lblHeight.Text = "Height"
        Me.lblHeight.ThemeName = "Office2013Light"
        '
        'numHeight
        '
        Me.numHeight.DecimalPlaces = 2
        Me.numHeight.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.numHeight.Increment = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.numHeight.Location = New System.Drawing.Point(136, 382)
        Me.numHeight.Maximum = New Decimal(New Integer() {9999999, 0, 0, 0})
        Me.numHeight.Name = "numHeight"
        Me.numHeight.ReadOnly = True
        Me.numHeight.Size = New System.Drawing.Size(200, 31)
        Me.numHeight.TabIndex = 68
        Me.numHeight.TabStop = False
        Me.numHeight.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        CType(Me.numHeight.GetChildAt(0), Telerik.WinControls.UI.RadSpinElement).BackColor = System.Drawing.SystemColors.ButtonFace
        '
        'drpPalletType
        '
        Me.drpPalletType.DropDownAnimationEnabled = True
        Me.drpPalletType.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.drpPalletType.Location = New System.Drawing.Point(136, 102)
        Me.drpPalletType.Name = "drpPalletType"
        Me.drpPalletType.Size = New System.Drawing.Size(200, 31)
        Me.drpPalletType.TabIndex = 60
        '
        'lblPalletNo
        '
        Me.lblPalletNo.BackColor = System.Drawing.Color.Transparent
        Me.lblPalletNo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPalletNo.Location = New System.Drawing.Point(57, 30)
        Me.lblPalletNo.Name = "lblPalletNo"
        Me.lblPalletNo.Size = New System.Drawing.Size(74, 25)
        Me.lblPalletNo.TabIndex = 51
        Me.lblPalletNo.Text = "Pallet No"
        Me.lblPalletNo.ThemeName = "Office2013Light"
        '
        'lblCubicMeter
        '
        Me.lblCubicMeter.BackColor = System.Drawing.Color.Transparent
        Me.lblCubicMeter.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCubicMeter.Location = New System.Drawing.Point(98, 277)
        Me.lblCubicMeter.Name = "lblCubicMeter"
        Me.lblCubicMeter.Size = New System.Drawing.Size(32, 25)
        Me.lblCubicMeter.TabIndex = 52
        Me.lblCubicMeter.Text = "M3"
        Me.lblCubicMeter.ThemeName = "Office2013Light"
        '
        'drpTimesDelivered
        '
        Me.drpTimesDelivered.DropDownAnimationEnabled = True
        Me.drpTimesDelivered.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        Me.drpTimesDelivered.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        RadListDataItem7.Text = "INITIAL"
        RadListDataItem8.Text = "2ND"
        RadListDataItem9.Text = "3RD"
        Me.drpTimesDelivered.Items.Add(RadListDataItem6)
        Me.drpTimesDelivered.Items.Add(RadListDataItem7)
        Me.drpTimesDelivered.Items.Add(RadListDataItem8)
        Me.drpTimesDelivered.Items.Add(RadListDataItem9)
        Me.drpTimesDelivered.Location = New System.Drawing.Point(136, 418)
        Me.drpTimesDelivered.Name = "drpTimesDelivered"
        Me.drpTimesDelivered.Size = New System.Drawing.Size(200, 31)
        Me.drpTimesDelivered.TabIndex = 69
        '
        'numCubicMeter
        '
        Me.numCubicMeter.DecimalPlaces = 2
        Me.numCubicMeter.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.numCubicMeter.Increment = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.numCubicMeter.Location = New System.Drawing.Point(136, 277)
        Me.numCubicMeter.Maximum = New Decimal(New Integer() {9999999, 0, 0, 0})
        Me.numCubicMeter.Name = "numCubicMeter"
        Me.numCubicMeter.ReadOnly = True
        Me.numCubicMeter.Size = New System.Drawing.Size(200, 31)
        Me.numCubicMeter.TabIndex = 65
        Me.numCubicMeter.TabStop = False
        Me.numCubicMeter.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        CType(Me.numCubicMeter.GetChildAt(0), Telerik.WinControls.UI.RadSpinElement).BackColor = System.Drawing.SystemColors.ButtonFace
        '
        'numWidth
        '
        Me.numWidth.DecimalPlaces = 2
        Me.numWidth.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.numWidth.Increment = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.numWidth.Location = New System.Drawing.Point(136, 349)
        Me.numWidth.Maximum = New Decimal(New Integer() {9999999, 0, 0, 0})
        Me.numWidth.Name = "numWidth"
        Me.numWidth.ReadOnly = True
        Me.numWidth.Size = New System.Drawing.Size(200, 31)
        Me.numWidth.TabIndex = 67
        Me.numWidth.TabStop = False
        Me.numWidth.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        CType(Me.numWidth.GetChildAt(0), Telerik.WinControls.UI.RadSpinElement).BackColor = System.Drawing.SystemColors.ButtonFace
        '
        'drpUOM
        '
        Me.drpUOM.DropDownAnimationEnabled = True
        Me.drpUOM.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        RadListDataItem1.Text = "pc"
        RadListDataItem2.Text = "kg"
        RadListDataItem3.Text = "unit"
        RadListDataItem4.Text = "m"
        RadListDataItem5.Text = "set"
        Me.drpUOM.Items.Add(RadListDataItem1)
        Me.drpUOM.Items.Add(RadListDataItem2)
        Me.drpUOM.Items.Add(RadListDataItem3)
        Me.drpUOM.Items.Add(RadListDataItem4)
        Me.drpUOM.Items.Add(RadListDataItem5)
        Me.drpUOM.Location = New System.Drawing.Point(136, 174)
        Me.drpUOM.Name = "drpUOM"
        Me.drpUOM.Size = New System.Drawing.Size(200, 31)
        Me.drpUOM.TabIndex = 62
        '
        'lblContainerType
        '
        Me.lblContainerType.BackColor = System.Drawing.Color.Transparent
        Me.lblContainerType.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblContainerType.Location = New System.Drawing.Point(12, 138)
        Me.lblContainerType.Name = "lblContainerType"
        Me.lblContainerType.Size = New System.Drawing.Size(118, 25)
        Me.lblContainerType.TabIndex = 56
        Me.lblContainerType.Text = "Container Type"
        Me.lblContainerType.ThemeName = "Office2013Light"
        '
        'lblGrossWeight
        '
        Me.lblGrossWeight.BackColor = System.Drawing.Color.Transparent
        Me.lblGrossWeight.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGrossWeight.Location = New System.Drawing.Point(24, 241)
        Me.lblGrossWeight.Name = "lblGrossWeight"
        Me.lblGrossWeight.Size = New System.Drawing.Size(106, 25)
        Me.lblGrossWeight.TabIndex = 57
        Me.lblGrossWeight.Text = "Gross Weight"
        Me.lblGrossWeight.ThemeName = "Office2013Light"
        '
        'lblPalletType
        '
        Me.lblPalletType.BackColor = System.Drawing.Color.Transparent
        Me.lblPalletType.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPalletType.Location = New System.Drawing.Point(42, 102)
        Me.lblPalletType.Name = "lblPalletType"
        Me.lblPalletType.Size = New System.Drawing.Size(87, 25)
        Me.lblPalletType.TabIndex = 48
        Me.lblPalletType.Text = "Pallet Type"
        Me.lblPalletType.ThemeName = "Office2013Light"
        '
        'numLength
        '
        Me.numLength.DecimalPlaces = 2
        Me.numLength.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.numLength.Increment = New Decimal(New Integer() {1, 0, 0, 131072})
        Me.numLength.Location = New System.Drawing.Point(136, 313)
        Me.numLength.Maximum = New Decimal(New Integer() {9999999, 0, 0, 0})
        Me.numLength.Name = "numLength"
        Me.numLength.ReadOnly = True
        Me.numLength.Size = New System.Drawing.Size(200, 31)
        Me.numLength.TabIndex = 66
        Me.numLength.TabStop = False
        Me.numLength.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        CType(Me.numLength.GetChildAt(0), Telerik.WinControls.UI.RadSpinElement).BackColor = System.Drawing.SystemColors.ButtonFace
        '
        'FrmPackingListD
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(871, 720)
        Me.Controls.Add(Me.gvData)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.RadPanel1)
        Me.Name = "FrmPackingListD"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Packing List Items"
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel1.ResumeLayout(False)
        Me.RadPanel1.PerformLayout()
        CType(Me.mcbPartNo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPartNo.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPartNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.drpPONo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.drpPartName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtLotNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numNoOfBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.drpQtyPerBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPLID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gvData.ResumeLayout(False)
        Me.gvData.PerformLayout()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkEnablePallet, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblECINo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtECINo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblECIDescription, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numPalletNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblTimesDelivered, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblWidth, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numNetWeight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numPalletNoYear, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numGrossWeight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.drpContainerType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtECIDescription, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblLength, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblNetWeight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblUOM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPalletNoYear, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblHeight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numHeight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.drpPalletType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPalletNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblCubicMeter, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.drpTimesDelivered, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numCubicMeter, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numWidth, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.drpUOM, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblContainerType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblGrossWeight, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPalletType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numLength, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RadPanel1 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents gvData As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents cbbRefresh As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator1 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbAdd As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbDelete As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbEdit As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbAddPallets As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbTransfer As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtPLID As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents CommandBarSeparator2 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbddOptions As Telerik.WinControls.UI.CommandBarDropDownButton
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents leCountRec As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RadProgressBarElement1 As Telerik.WinControls.UI.RadProgressBarElement
    Friend WithEvents miEnableFiltering As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents miEnableGrouping As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents txtID As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents mcbPartNo As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents drpPONo As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents numQty As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents drpPartName As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents txtLotNo As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents numNoOfBox As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents drpQtyPerBox As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents chkEnablePallet As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents lblECINo As Telerik.WinControls.UI.RadLabel
    Friend WithEvents numLength As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents txtECINo As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents lblPalletType As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblECIDescription As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblGrossWeight As Telerik.WinControls.UI.RadLabel
    Friend WithEvents numPalletNo As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblContainerType As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblTimesDelivered As Telerik.WinControls.UI.RadLabel
    Friend WithEvents drpUOM As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents lblWidth As Telerik.WinControls.UI.RadLabel
    Friend WithEvents numWidth As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents numNetWeight As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents numCubicMeter As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents numPalletNoYear As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents drpTimesDelivered As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents numGrossWeight As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblCubicMeter As Telerik.WinControls.UI.RadLabel
    Friend WithEvents drpContainerType As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents lblPalletNo As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtECIDescription As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents drpPalletType As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents lblLength As Telerik.WinControls.UI.RadLabel
    Friend WithEvents numHeight As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblNetWeight As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblHeight As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblUOM As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblPalletNoYear As Telerik.WinControls.UI.RadLabel
End Class

