<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProdAllLotNo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmProdAllLotNo))
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition2 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbbRefresh = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbAdd = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbEdit = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbDelete = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbExport = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbOptions = New Telerik.WinControls.UI.CommandBarDropDownButton()
        Me.btnLotNo = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbSample = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbDuplicate = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarRowElement2 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement2 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.CommandBarButton1 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarButton2 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarButton3 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarButton4 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarButton5 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarDropDownButton1 = New Telerik.WinControls.UI.CommandBarDropDownButton()
        Me.CommandBarButton6 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarButton7 = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarButton8 = New Telerik.WinControls.UI.CommandBarButton()
        Me.gvData = New Telerik.WinControls.UI.RadGridView()
        Me.gvRm = New Telerik.WinControls.UI.RadGridView()
        Me.CrystalDarkTheme1 = New Telerik.WinControls.Themes.CrystalDarkTheme()
        Me.CommandBarRowElement3 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement3 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.btnDuplicate = New Telerik.WinControls.UI.CommandBarButton()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRm, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRm.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Name = "CommandBarRowElement1"
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1})
        Me.CommandBarRowElement1.Text = ""
        Me.CommandBarRowElement1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement1.UseCompatibleTextRendering = False
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement1.DisplayName = "Control Bar"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbRefresh, Me.cbbAdd, Me.cbbEdit, Me.cbbDelete, Me.cbbExport, Me.cbbOptions, Me.btnLotNo, Me.cbSample, Me.cbDuplicate})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        Me.CommandBarStripElement1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement1.UseCompatibleTextRendering = False
        '
        'cbbRefresh
        '
        Me.cbbRefresh.AutoSize = False
        Me.cbbRefresh.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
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
        'cbbAdd
        '
        Me.cbbAdd.AutoSize = False
        Me.cbbAdd.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.cbbAdd.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbAdd.DisplayName = "Add Record"
        Me.cbbAdd.DrawText = True
        Me.cbbAdd.Image = CType(resources.GetObject("cbbAdd.Image"), System.Drawing.Image)
        Me.cbbAdd.Name = "cbbAdd"
        Me.cbbAdd.Text = "Add Record"
        Me.cbbAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbAdd.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbAdd.UseCompatibleTextRendering = False
        '
        'cbbEdit
        '
        Me.cbbEdit.AutoSize = False
        Me.cbbEdit.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.cbbEdit.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbEdit.DisplayName = "Edit Record"
        Me.cbbEdit.DrawText = True
        Me.cbbEdit.Image = CType(resources.GetObject("cbbEdit.Image"), System.Drawing.Image)
        Me.cbbEdit.Name = "cbbEdit"
        Me.cbbEdit.Text = "Edit Record"
        Me.cbbEdit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbEdit.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbEdit.UseCompatibleTextRendering = False
        '
        'cbbDelete
        '
        Me.cbbDelete.AutoSize = False
        Me.cbbDelete.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.cbbDelete.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbDelete.DisplayName = "Delete Record"
        Me.cbbDelete.DrawText = True
        Me.cbbDelete.Image = CType(resources.GetObject("cbbDelete.Image"), System.Drawing.Image)
        Me.cbbDelete.Name = "cbbDelete"
        Me.cbbDelete.Text = "Delete Record"
        Me.cbbDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbDelete.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbDelete.UseCompatibleTextRendering = False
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
        'cbbOptions
        '
        Me.cbbOptions.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbOptions.DisplayName = "Options"
        Me.cbbOptions.DrawText = True
        Me.cbbOptions.Image = CType(resources.GetObject("cbbOptions.Image"), System.Drawing.Image)
        Me.cbbOptions.Name = "cbbOptions"
        Me.cbbOptions.Text = "Options"
        Me.cbbOptions.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbOptions.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbOptions.UseCompatibleTextRendering = False
        '
        'btnLotNo
        '
        Me.btnLotNo.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnLotNo.DisplayName = "CommandBarButton1"
        Me.btnLotNo.DrawText = True
        Me.btnLotNo.Image = CType(resources.GetObject("btnLotNo.Image"), System.Drawing.Image)
        Me.btnLotNo.Name = "btnLotNo"
        Me.btnLotNo.Text = "Lot No."
        Me.btnLotNo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btnLotNo.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnLotNo.UseCompatibleTextRendering = False
        '
        'cbSample
        '
        Me.cbSample.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbSample.DisplayName = "CommandBarButton1"
        Me.cbSample.DrawText = True
        Me.cbSample.Image = CType(resources.GetObject("cbSample.Image"), System.Drawing.Image)
        Me.cbSample.Name = "cbSample"
        Me.cbSample.Text = " Sample"
        Me.cbSample.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbSample.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbSample.UseCompatibleTextRendering = False
        '
        'cbDuplicate
        '
        Me.cbDuplicate.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbDuplicate.DisplayName = "Duplicate"
        Me.cbDuplicate.DrawText = True
        Me.cbDuplicate.Image = CType(resources.GetObject("cbDuplicate.Image"), System.Drawing.Image)
        Me.cbDuplicate.Name = "cbDuplicate"
        Me.cbDuplicate.Text = "Duplicate lot no."
        Me.cbDuplicate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbDuplicate.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbDuplicate.UseCompatibleTextRendering = False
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
        Me.CommandBarStripElement2.DisplayName = "Control Bar"
        Me.CommandBarStripElement2.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.CommandBarButton1, Me.CommandBarButton2, Me.CommandBarButton3, Me.CommandBarButton4, Me.CommandBarButton5, Me.CommandBarDropDownButton1, Me.CommandBarButton6, Me.CommandBarButton7, Me.CommandBarButton8})
        Me.CommandBarStripElement2.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement2.StretchHorizontally = True
        Me.CommandBarStripElement2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement2.UseCompatibleTextRendering = False
        '
        'CommandBarButton1
        '
        Me.CommandBarButton1.AutoSize = False
        Me.CommandBarButton1.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.CommandBarButton1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton1.DisplayName = "Refresh"
        Me.CommandBarButton1.DrawText = True
        Me.CommandBarButton1.Image = CType(resources.GetObject("CommandBarButton1.Image"), System.Drawing.Image)
        Me.CommandBarButton1.Name = "CommandBarButton1"
        Me.CommandBarButton1.Text = "Refresh"
        Me.CommandBarButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton1.UseCompatibleTextRendering = False
        '
        'CommandBarButton2
        '
        Me.CommandBarButton2.AutoSize = False
        Me.CommandBarButton2.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.CommandBarButton2.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton2.DisplayName = "Add Record"
        Me.CommandBarButton2.DrawText = True
        Me.CommandBarButton2.Image = CType(resources.GetObject("CommandBarButton2.Image"), System.Drawing.Image)
        Me.CommandBarButton2.Name = "CommandBarButton2"
        Me.CommandBarButton2.Text = "Add Record"
        Me.CommandBarButton2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton2.UseCompatibleTextRendering = False
        '
        'CommandBarButton3
        '
        Me.CommandBarButton3.AutoSize = False
        Me.CommandBarButton3.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.CommandBarButton3.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton3.DisplayName = "Edit Record"
        Me.CommandBarButton3.DrawText = True
        Me.CommandBarButton3.Image = CType(resources.GetObject("CommandBarButton3.Image"), System.Drawing.Image)
        Me.CommandBarButton3.Name = "CommandBarButton3"
        Me.CommandBarButton3.Text = "Edit Record"
        Me.CommandBarButton3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton3.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton3.UseCompatibleTextRendering = False
        '
        'CommandBarButton4
        '
        Me.CommandBarButton4.AutoSize = False
        Me.CommandBarButton4.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.CommandBarButton4.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton4.DisplayName = "Delete Record"
        Me.CommandBarButton4.DrawText = True
        Me.CommandBarButton4.Image = CType(resources.GetObject("CommandBarButton4.Image"), System.Drawing.Image)
        Me.CommandBarButton4.Name = "CommandBarButton4"
        Me.CommandBarButton4.Text = "Delete Record"
        Me.CommandBarButton4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton4.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton4.UseCompatibleTextRendering = False
        '
        'CommandBarButton5
        '
        Me.CommandBarButton5.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton5.DisplayName = "Export Data"
        Me.CommandBarButton5.DrawText = True
        Me.CommandBarButton5.Image = CType(resources.GetObject("CommandBarButton5.Image"), System.Drawing.Image)
        Me.CommandBarButton5.Name = "CommandBarButton5"
        Me.CommandBarButton5.Text = "Export Data"
        Me.CommandBarButton5.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton5.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton5.UseCompatibleTextRendering = False
        '
        'CommandBarDropDownButton1
        '
        Me.CommandBarDropDownButton1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarDropDownButton1.DisplayName = "Options"
        Me.CommandBarDropDownButton1.DrawText = True
        Me.CommandBarDropDownButton1.Image = CType(resources.GetObject("CommandBarDropDownButton1.Image"), System.Drawing.Image)
        Me.CommandBarDropDownButton1.Name = "CommandBarDropDownButton1"
        Me.CommandBarDropDownButton1.Text = "Options"
        Me.CommandBarDropDownButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarDropDownButton1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarDropDownButton1.UseCompatibleTextRendering = False
        '
        'CommandBarButton6
        '
        Me.CommandBarButton6.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton6.DisplayName = "CommandBarButton1"
        Me.CommandBarButton6.DrawText = True
        Me.CommandBarButton6.Image = CType(resources.GetObject("CommandBarButton6.Image"), System.Drawing.Image)
        Me.CommandBarButton6.Name = "CommandBarButton6"
        Me.CommandBarButton6.Text = "Lot No."
        Me.CommandBarButton6.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton6.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton6.UseCompatibleTextRendering = False
        '
        'CommandBarButton7
        '
        Me.CommandBarButton7.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton7.DisplayName = "CommandBarButton1"
        Me.CommandBarButton7.DrawText = True
        Me.CommandBarButton7.Image = CType(resources.GetObject("CommandBarButton7.Image"), System.Drawing.Image)
        Me.CommandBarButton7.Name = "CommandBarButton7"
        Me.CommandBarButton7.Text = " Sample"
        Me.CommandBarButton7.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton7.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton7.UseCompatibleTextRendering = False
        '
        'CommandBarButton8
        '
        Me.CommandBarButton8.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton8.DisplayName = "Duplicate"
        Me.CommandBarButton8.DrawText = True
        Me.CommandBarButton8.Image = CType(resources.GetObject("CommandBarButton8.Image"), System.Drawing.Image)
        Me.CommandBarButton8.Name = "CommandBarButton8"
        Me.CommandBarButton8.Text = "Duplicate lot no."
        Me.CommandBarButton8.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.CommandBarButton8.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarButton8.UseCompatibleTextRendering = False
        '
        'gvData
        '
        Me.gvData.Dock = System.Windows.Forms.DockStyle.Left
        Me.gvData.Location = New System.Drawing.Point(0, 82)
        '
        '
        '
        Me.gvData.MasterTemplate.AllowAddNewRow = False
        Me.gvData.MasterTemplate.AllowColumnReorder = False
        Me.gvData.MasterTemplate.AllowDragToGroup = False
        Me.gvData.MasterTemplate.AllowRowHeaderContextMenu = False
        Me.gvData.MasterTemplate.AllowRowResize = False
        Me.gvData.MasterTemplate.EnableSorting = False
        Me.gvData.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.gvData.Name = "gvData"
        Me.gvData.Size = New System.Drawing.Size(367, 485)
        Me.gvData.TabIndex = 17
        Me.gvData.ThemeName = "CrystalDark"
        '
        'gvRm
        '
        Me.gvRm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvRm.Location = New System.Drawing.Point(367, 82)
        '
        '
        '
        Me.gvRm.MasterTemplate.AllowAddNewRow = False
        Me.gvRm.MasterTemplate.AllowDragToGroup = False
        Me.gvRm.MasterTemplate.AllowRowHeaderContextMenu = False
        Me.gvRm.MasterTemplate.AllowRowResize = False
        Me.gvRm.MasterTemplate.EnableSorting = False
        Me.gvRm.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.gvRm.Name = "gvRm"
        Me.gvRm.Size = New System.Drawing.Size(816, 485)
        Me.gvRm.TabIndex = 1
        Me.gvRm.TabStop = False
        Me.gvRm.ThemeName = "CrystalDark"
        '
        'CommandBarRowElement3
        '
        Me.CommandBarRowElement3.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement3.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement3.Name = "CommandBarRowElement1"
        Me.CommandBarRowElement3.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement3})
        Me.CommandBarRowElement3.Text = ""
        Me.CommandBarRowElement3.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement3.UseCompatibleTextRendering = False
        '
        'CommandBarStripElement3
        '
        Me.CommandBarStripElement3.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement3.DisplayName = "Control Bar"
        Me.CommandBarStripElement3.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.btnDuplicate})
        Me.CommandBarStripElement3.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement3.StretchHorizontally = True
        Me.CommandBarStripElement3.Text = ""
        Me.CommandBarStripElement3.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement3.UseCompatibleTextRendering = False
        '
        'btnDuplicate
        '
        Me.btnDuplicate.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnDuplicate.DisplayName = "Duplicate"
        Me.btnDuplicate.DrawText = True
        Me.btnDuplicate.Image = CType(resources.GetObject("btnDuplicate.Image"), System.Drawing.Image)
        Me.btnDuplicate.Name = "btnDuplicate"
        Me.btnDuplicate.Text = "Duplicate lot no."
        Me.btnDuplicate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.btnDuplicate.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.btnDuplicate.UseCompatibleTextRendering = False
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement3})
        Me.RadCommandBar1.Size = New System.Drawing.Size(1183, 82)
        Me.RadCommandBar1.TabIndex = 15
        Me.RadCommandBar1.ThemeName = "CrystalDark"
        '
        'FrmProdAllLotNo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1183, 567)
        Me.Controls.Add(Me.gvRm)
        Me.Controls.Add(Me.gvData)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProdAllLotNo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmProdAllLotNo"
        Me.ThemeName = "CrystalDark"
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRm.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRm, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents cbbRefresh As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbAdd As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbEdit As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbDelete As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbExport As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbOptions As Telerik.WinControls.UI.CommandBarDropDownButton
    Friend WithEvents btnLotNo As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbSample As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbDuplicate As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarRowElement2 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement2 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents CommandBarButton1 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarButton2 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarButton3 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarButton4 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarButton5 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarDropDownButton1 As Telerik.WinControls.UI.CommandBarDropDownButton
    Friend WithEvents CommandBarButton6 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarButton7 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarButton8 As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents gvData As Telerik.WinControls.UI.RadGridView
    Friend WithEvents gvRm As Telerik.WinControls.UI.RadGridView
    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents CommandBarRowElement3 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement3 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents btnDuplicate As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
End Class

