<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLineInitialSetup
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
        Dim TableViewDefinition5 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition6 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition7 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition8 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadSplitContainer1 = New Telerik.WinControls.UI.RadSplitContainer()
        Me.SplitPanel1 = New Telerik.WinControls.UI.SplitPanel()
        Me.gvH = New Telerik.WinControls.UI.RadGridView()
        Me.RadPanel1 = New Telerik.WinControls.UI.RadPanel()
        Me.btnAddH = New Telerik.WinControls.UI.RadButton()
        Me.txtLine = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.seWorkingHrs = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRec = New Telerik.WinControls.UI.RadLabelElement()
        Me.SplitPanel2 = New Telerik.WinControls.UI.SplitPanel()
        Me.gvD = New Telerik.WinControls.UI.RadGridView()
        Me.RadPanel2 = New Telerik.WinControls.UI.RadPanel()
        Me.btnPick = New Telerik.WinControls.UI.RadButton()
        Me.gvModels = New Telerik.WinControls.UI.RadGridView()
        Me.btnAddD = New Telerik.WinControls.UI.RadButton()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.seOA = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.seCT = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbModel = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        CType(Me.RadSplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadSplitContainer1.SuspendLayout()
        CType(Me.SplitPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitPanel1.SuspendLayout()
        CType(Me.gvH, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvH.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel1.SuspendLayout()
        CType(Me.btnAddH, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtLine, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seWorkingHrs, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SplitPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitPanel2.SuspendLayout()
        CType(Me.gvD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvD.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel2.SuspendLayout()
        CType(Me.btnPick, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvModels, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvModels.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAddD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seOA, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seCT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbModel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbModel.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbModel.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadSplitContainer1
        '
        Me.RadSplitContainer1.Controls.Add(Me.SplitPanel1)
        Me.RadSplitContainer1.Controls.Add(Me.SplitPanel2)
        Me.RadSplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RadSplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.RadSplitContainer1.Name = "RadSplitContainer1"
        '
        '
        '
        Me.RadSplitContainer1.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.RadSplitContainer1.Size = New System.Drawing.Size(1108, 607)
        Me.RadSplitContainer1.SplitterWidth = 8
        Me.RadSplitContainer1.TabIndex = 1
        Me.RadSplitContainer1.TabStop = False
        '
        'SplitPanel1
        '
        Me.SplitPanel1.Controls.Add(Me.gvH)
        Me.SplitPanel1.Controls.Add(Me.RadPanel1)
        Me.SplitPanel1.Controls.Add(Me.RadStatusStrip1)
        Me.SplitPanel1.Location = New System.Drawing.Point(0, 0)
        Me.SplitPanel1.Name = "SplitPanel1"
        '
        '
        '
        Me.SplitPanel1.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.SplitPanel1.Size = New System.Drawing.Size(536, 607)
        Me.SplitPanel1.SizeInfo.AutoSizeScale = New System.Drawing.SizeF(-0.01262626!, 0!)
        Me.SplitPanel1.SizeInfo.SplitterCorrection = New System.Drawing.Size(-10, 0)
        Me.SplitPanel1.TabIndex = 0
        Me.SplitPanel1.TabStop = False
        Me.SplitPanel1.Text = "SplitPanel1"
        '
        'gvH
        '
        Me.gvH.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvH.Location = New System.Drawing.Point(0, 93)
        '
        '
        '
        Me.gvH.MasterTemplate.ViewDefinition = TableViewDefinition5
        Me.gvH.Name = "gvH"
        Me.gvH.Size = New System.Drawing.Size(536, 490)
        Me.gvH.TabIndex = 2
        '
        'RadPanel1
        '
        Me.RadPanel1.AutoScroll = True
        Me.RadPanel1.BackColor = System.Drawing.Color.Silver
        Me.RadPanel1.Controls.Add(Me.btnAddH)
        Me.RadPanel1.Controls.Add(Me.txtLine)
        Me.RadPanel1.Controls.Add(Me.RadLabel2)
        Me.RadPanel1.Controls.Add(Me.RadLabel1)
        Me.RadPanel1.Controls.Add(Me.seWorkingHrs)
        Me.RadPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadPanel1.Location = New System.Drawing.Point(0, 0)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(536, 93)
        Me.RadPanel1.TabIndex = 0
        '
        'btnAddH
        '
        Me.btnAddH.Location = New System.Drawing.Point(256, 45)
        Me.btnAddH.Name = "btnAddH"
        Me.btnAddH.Size = New System.Drawing.Size(75, 24)
        Me.btnAddH.TabIndex = 9
        Me.btnAddH.Text = "Add"
        '
        'txtLine
        '
        Me.txtLine.Location = New System.Drawing.Point(93, 15)
        Me.txtLine.Name = "txtLine"
        Me.txtLine.Size = New System.Drawing.Size(146, 24)
        Me.txtLine.TabIndex = 5
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(3, 47)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(84, 18)
        Me.RadLabel2.TabIndex = 8
        Me.RadLabel2.Text = "Working Hours:"
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(58, 18)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(29, 18)
        Me.RadLabel1.TabIndex = 6
        Me.RadLabel1.Text = "Line:"
        '
        'seWorkingHrs
        '
        Me.seWorkingHrs.DecimalPlaces = 3
        Me.seWorkingHrs.Location = New System.Drawing.Point(93, 45)
        Me.seWorkingHrs.Name = "seWorkingHrs"
        Me.seWorkingHrs.ShowUpDownButtons = False
        Me.seWorkingHrs.Size = New System.Drawing.Size(146, 24)
        Me.seWorkingHrs.TabIndex = 7
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRec})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 583)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(536, 24)
        Me.RadStatusStrip1.TabIndex = 1
        '
        'RadLabelElement1
        '
        Me.RadLabelElement1.Name = "RadLabelElement1"
        Me.RadStatusStrip1.SetSpring(Me.RadLabelElement1, False)
        Me.RadLabelElement1.Text = "Number of Record(s):"
        Me.RadLabelElement1.TextWrap = True
        Me.RadLabelElement1.UseCompatibleTextRendering = False
        '
        'leCountRec
        '
        Me.leCountRec.Name = "leCountRec"
        Me.RadStatusStrip1.SetSpring(Me.leCountRec, False)
        Me.leCountRec.Text = "0"
        Me.leCountRec.TextWrap = True
        Me.leCountRec.UseCompatibleTextRendering = False
        '
        'SplitPanel2
        '
        Me.SplitPanel2.Controls.Add(Me.gvD)
        Me.SplitPanel2.Controls.Add(Me.RadPanel2)
        Me.SplitPanel2.Location = New System.Drawing.Point(544, 0)
        Me.SplitPanel2.Name = "SplitPanel2"
        '
        '
        '
        Me.SplitPanel2.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.SplitPanel2.Size = New System.Drawing.Size(564, 607)
        Me.SplitPanel2.SizeInfo.AutoSizeScale = New System.Drawing.SizeF(0.01262629!, 0!)
        Me.SplitPanel2.SizeInfo.SplitterCorrection = New System.Drawing.Size(10, 0)
        Me.SplitPanel2.TabIndex = 1
        Me.SplitPanel2.TabStop = False
        Me.SplitPanel2.Text = "SplitPanel2"
        '
        'gvD
        '
        Me.gvD.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvD.Location = New System.Drawing.Point(0, 233)
        '
        '
        '
        Me.gvD.MasterTemplate.ViewDefinition = TableViewDefinition6
        Me.gvD.Name = "gvD"
        Me.gvD.Size = New System.Drawing.Size(564, 374)
        Me.gvD.TabIndex = 0
        '
        'RadPanel2
        '
        Me.RadPanel2.AutoScroll = True
        Me.RadPanel2.BackColor = System.Drawing.Color.Silver
        Me.RadPanel2.Controls.Add(Me.btnPick)
        Me.RadPanel2.Controls.Add(Me.gvModels)
        Me.RadPanel2.Controls.Add(Me.btnAddD)
        Me.RadPanel2.Controls.Add(Me.RadLabel6)
        Me.RadPanel2.Controls.Add(Me.RadLabel5)
        Me.RadPanel2.Controls.Add(Me.seOA)
        Me.RadPanel2.Controls.Add(Me.RadLabel4)
        Me.RadPanel2.Controls.Add(Me.seCT)
        Me.RadPanel2.Controls.Add(Me.RadLabel3)
        Me.RadPanel2.Controls.Add(Me.mcbModel)
        Me.RadPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadPanel2.Location = New System.Drawing.Point(0, 0)
        Me.RadPanel2.Name = "RadPanel2"
        Me.RadPanel2.Size = New System.Drawing.Size(564, 233)
        Me.RadPanel2.TabIndex = 1
        '
        'btnPick
        '
        Me.btnPick.Location = New System.Drawing.Point(278, 12)
        Me.btnPick.Name = "btnPick"
        Me.btnPick.Size = New System.Drawing.Size(106, 24)
        Me.btnPick.TabIndex = 10
        Me.btnPick.Text = "Pick"
        '
        'gvModels
        '
        Me.gvModels.Location = New System.Drawing.Point(74, 42)
        '
        '
        '
        Me.gvModels.MasterTemplate.ViewDefinition = TableViewDefinition7
        Me.gvModels.Name = "gvModels"
        Me.gvModels.Size = New System.Drawing.Size(310, 128)
        Me.gvModels.TabIndex = 9
        '
        'btnAddD
        '
        Me.btnAddD.Location = New System.Drawing.Point(309, 203)
        Me.btnAddD.Name = "btnAddD"
        Me.btnAddD.Size = New System.Drawing.Size(75, 24)
        Me.btnAddD.TabIndex = 8
        Me.btnAddD.Text = "Add"
        '
        'RadLabel6
        '
        Me.RadLabel6.Location = New System.Drawing.Point(160, 206)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(15, 18)
        Me.RadLabel6.TabIndex = 7
        Me.RadLabel6.Text = "%"
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(41, 206)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(27, 18)
        Me.RadLabel5.TabIndex = 6
        Me.RadLabel5.Text = "O.A:"
        '
        'seOA
        '
        Me.seOA.DecimalPlaces = 2
        Me.seOA.Location = New System.Drawing.Point(74, 203)
        Me.seOA.Name = "seOA"
        Me.seOA.ShowUpDownButtons = False
        Me.seOA.Size = New System.Drawing.Size(80, 24)
        Me.seOA.TabIndex = 5
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(44, 179)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(24, 18)
        Me.RadLabel4.TabIndex = 4
        Me.RadLabel4.Text = "C.T:"
        '
        'seCT
        '
        Me.seCT.DecimalPlaces = 2
        Me.seCT.Location = New System.Drawing.Point(74, 176)
        Me.seCT.Name = "seCT"
        Me.seCT.ShowUpDownButtons = False
        Me.seCT.Size = New System.Drawing.Size(80, 24)
        Me.seCT.TabIndex = 3
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(27, 15)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(41, 18)
        Me.RadLabel3.TabIndex = 2
        Me.RadLabel3.Text = "Model:"
        '
        'mcbModel
        '
        '
        'mcbModel.NestedRadGridView
        '
        Me.mcbModel.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbModel.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbModel.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbModel.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbModel.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbModel.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbModel.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbModel.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbModel.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbModel.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition8
        Me.mcbModel.EditorControl.Name = "NestedRadGridView"
        Me.mcbModel.EditorControl.ReadOnly = True
        Me.mcbModel.EditorControl.ShowGroupPanel = False
        Me.mcbModel.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbModel.EditorControl.TabIndex = 0
        Me.mcbModel.Location = New System.Drawing.Point(74, 12)
        Me.mcbModel.Name = "mcbModel"
        Me.mcbModel.Size = New System.Drawing.Size(198, 24)
        Me.mcbModel.TabIndex = 0
        Me.mcbModel.TabStop = False
        '
        'FrmLineInitialSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1108, 607)
        Me.Controls.Add(Me.RadSplitContainer1)
        Me.Name = "FrmLineInitialSetup"
        Me.Text = "Line Initial Setup"
        CType(Me.RadSplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadSplitContainer1.ResumeLayout(False)
        CType(Me.SplitPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitPanel1.ResumeLayout(False)
        Me.SplitPanel1.PerformLayout()
        CType(Me.gvH.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvH, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel1.ResumeLayout(False)
        Me.RadPanel1.PerformLayout()
        CType(Me.btnAddH, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtLine, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seWorkingHrs, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SplitPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitPanel2.ResumeLayout(False)
        CType(Me.gvD.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel2.ResumeLayout(False)
        Me.RadPanel2.PerformLayout()
        CType(Me.btnPick, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvModels.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvModels, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAddD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seOA, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seCT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbModel.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbModel.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbModel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents RadSplitContainer1 As Telerik.WinControls.UI.RadSplitContainer
    Friend WithEvents SplitPanel1 As Telerik.WinControls.UI.SplitPanel
    Friend WithEvents RadPanel1 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents gvH As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents leCountRec As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents SplitPanel2 As Telerik.WinControls.UI.SplitPanel
    Friend WithEvents gvD As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadPanel2 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents btnPick As Telerik.WinControls.UI.RadButton
    Friend WithEvents gvModels As Telerik.WinControls.UI.RadGridView
    Friend WithEvents btnAddD As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbModel As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents btnAddH As Telerik.WinControls.UI.RadButton
    Friend WithEvents txtLine As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seWorkingHrs As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seOA As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seCT As Telerik.WinControls.UI.RadSpinEditor
End Class

