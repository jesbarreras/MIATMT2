<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSettings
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSettings))
        Me.gbDatabase = New Telerik.WinControls.UI.RadGroupBox()
        Me.btnSaveDb = New Telerik.WinControls.UI.RadButton()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.txtDbName = New Telerik.WinControls.UI.RadTextBox()
        Me.txtDbPassword = New Telerik.WinControls.UI.RadTextBox()
        Me.txtDbUser = New Telerik.WinControls.UI.RadTextBox()
        Me.txtDbHost = New Telerik.WinControls.UI.RadTextBox()
        Me.gbReportServer = New Telerik.WinControls.UI.RadGroupBox()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.txtRepPassword = New Telerik.WinControls.UI.RadTextBox()
        Me.txtRepUser = New Telerik.WinControls.UI.RadTextBox()
        Me.txtRepHost = New Telerik.WinControls.UI.RadTextBox()
        Me.RadPageView1 = New Telerik.WinControls.UI.RadPageView()
        Me.pvpConnections = New Telerik.WinControls.UI.RadPageViewPage()
        Me.pvpOthers = New Telerik.WinControls.UI.RadPageViewPage()
        Me.chkExportVisualSettings = New Telerik.WinControls.UI.RadCheckBox()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbbSave = New Telerik.WinControls.UI.CommandBarButton()
        CType(Me.gbDatabase, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbDatabase.SuspendLayout()
        CType(Me.btnSaveDb, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDbName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDbPassword, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDbUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDbHost, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gbReportServer, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbReportServer.SuspendLayout()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRepPassword, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRepUser, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRepHost, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadPageView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPageView1.SuspendLayout()
        Me.pvpConnections.SuspendLayout()
        Me.pvpOthers.SuspendLayout()
        CType(Me.chkExportVisualSettings, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gbDatabase
        '
        Me.gbDatabase.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.gbDatabase.BackColor = System.Drawing.Color.Transparent
        Me.gbDatabase.Controls.Add(Me.btnSaveDb)
        Me.gbDatabase.Controls.Add(Me.RadLabel4)
        Me.gbDatabase.Controls.Add(Me.RadLabel3)
        Me.gbDatabase.Controls.Add(Me.RadLabel2)
        Me.gbDatabase.Controls.Add(Me.RadLabel1)
        Me.gbDatabase.Controls.Add(Me.txtDbName)
        Me.gbDatabase.Controls.Add(Me.txtDbPassword)
        Me.gbDatabase.Controls.Add(Me.txtDbUser)
        Me.gbDatabase.Controls.Add(Me.txtDbHost)
        Me.gbDatabase.HeaderMargin = New System.Windows.Forms.Padding(1)
        Me.gbDatabase.HeaderText = "Database Connection Main"
        Me.gbDatabase.Location = New System.Drawing.Point(13, 15)
        Me.gbDatabase.Name = "gbDatabase"
        Me.gbDatabase.Size = New System.Drawing.Size(399, 189)
        Me.gbDatabase.TabIndex = 0
        Me.gbDatabase.Text = "Database Connection Main"
        '
        'btnSaveDb
        '
        Me.btnSaveDb.Location = New System.Drawing.Point(259, 147)
        Me.btnSaveDb.Name = "btnSaveDb"
        Me.btnSaveDb.Size = New System.Drawing.Size(110, 24)
        Me.btnSaveDb.TabIndex = 4
        Me.btnSaveDb.Text = "Save"
        '
        'RadLabel4
        '
        Me.RadLabel4.Location = New System.Drawing.Point(31, 110)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(88, 18)
        Me.RadLabel4.TabIndex = 7
        Me.RadLabel4.Text = "Database Name:"
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(63, 84)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(56, 18)
        Me.RadLabel3.TabIndex = 6
        Me.RadLabel3.Text = "Password:"
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(87, 58)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(31, 18)
        Me.RadLabel2.TabIndex = 5
        Me.RadLabel2.Text = "User:"
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(87, 32)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(32, 18)
        Me.RadLabel1.TabIndex = 4
        Me.RadLabel1.Text = "Host:"
        '
        'txtDbName
        '
        Me.txtDbName.Location = New System.Drawing.Point(125, 108)
        Me.txtDbName.Name = "txtDbName"
        Me.txtDbName.Size = New System.Drawing.Size(188, 24)
        Me.txtDbName.TabIndex = 3
        '
        'txtDbPassword
        '
        Me.txtDbPassword.Location = New System.Drawing.Point(125, 82)
        Me.txtDbPassword.Name = "txtDbPassword"
        Me.txtDbPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(8226)
        Me.txtDbPassword.Size = New System.Drawing.Size(188, 24)
        Me.txtDbPassword.TabIndex = 2
        '
        'txtDbUser
        '
        Me.txtDbUser.Location = New System.Drawing.Point(125, 56)
        Me.txtDbUser.Name = "txtDbUser"
        Me.txtDbUser.Size = New System.Drawing.Size(188, 24)
        Me.txtDbUser.TabIndex = 1
        '
        'txtDbHost
        '
        Me.txtDbHost.Location = New System.Drawing.Point(125, 30)
        Me.txtDbHost.Name = "txtDbHost"
        Me.txtDbHost.Size = New System.Drawing.Size(188, 24)
        Me.txtDbHost.TabIndex = 0
        '
        'gbReportServer
        '
        Me.gbReportServer.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.gbReportServer.Controls.Add(Me.RadLabel7)
        Me.gbReportServer.Controls.Add(Me.RadLabel6)
        Me.gbReportServer.Controls.Add(Me.RadLabel5)
        Me.gbReportServer.Controls.Add(Me.txtRepPassword)
        Me.gbReportServer.Controls.Add(Me.txtRepUser)
        Me.gbReportServer.Controls.Add(Me.txtRepHost)
        Me.gbReportServer.HeaderMargin = New System.Windows.Forms.Padding(1)
        Me.gbReportServer.HeaderText = "Report Server Connection"
        Me.gbReportServer.Location = New System.Drawing.Point(13, 210)
        Me.gbReportServer.Name = "gbReportServer"
        Me.gbReportServer.Size = New System.Drawing.Size(399, 175)
        Me.gbReportServer.TabIndex = 1
        Me.gbReportServer.Text = "Report Server Connection"
        '
        'RadLabel7
        '
        Me.RadLabel7.Location = New System.Drawing.Point(63, 82)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(56, 18)
        Me.RadLabel7.TabIndex = 10
        Me.RadLabel7.Text = "Password:"
        '
        'RadLabel6
        '
        Me.RadLabel6.Location = New System.Drawing.Point(88, 56)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(31, 18)
        Me.RadLabel6.TabIndex = 9
        Me.RadLabel6.Text = "User:"
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(87, 30)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(32, 18)
        Me.RadLabel5.TabIndex = 8
        Me.RadLabel5.Text = "Host:"
        '
        'txtRepPassword
        '
        Me.txtRepPassword.Location = New System.Drawing.Point(125, 80)
        Me.txtRepPassword.Name = "txtRepPassword"
        Me.txtRepPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(8226)
        Me.txtRepPassword.Size = New System.Drawing.Size(188, 24)
        Me.txtRepPassword.TabIndex = 2
        '
        'txtRepUser
        '
        Me.txtRepUser.Location = New System.Drawing.Point(125, 54)
        Me.txtRepUser.Name = "txtRepUser"
        Me.txtRepUser.Size = New System.Drawing.Size(188, 24)
        Me.txtRepUser.TabIndex = 1
        '
        'txtRepHost
        '
        Me.txtRepHost.Location = New System.Drawing.Point(125, 28)
        Me.txtRepHost.Name = "txtRepHost"
        Me.txtRepHost.Size = New System.Drawing.Size(188, 24)
        Me.txtRepHost.TabIndex = 0
        '
        'RadPageView1
        '
        Me.RadPageView1.Controls.Add(Me.pvpConnections)
        Me.RadPageView1.Controls.Add(Me.pvpOthers)
        Me.RadPageView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RadPageView1.Location = New System.Drawing.Point(0, 56)
        Me.RadPageView1.Name = "RadPageView1"
        Me.RadPageView1.SelectedPage = Me.pvpConnections
        Me.RadPageView1.Size = New System.Drawing.Size(434, 404)
        Me.RadPageView1.TabIndex = 2
        CType(Me.RadPageView1.GetChildAt(0), Telerik.WinControls.UI.RadPageViewStripElement).StripButtons = Telerik.WinControls.UI.StripViewButtons.None
        '
        'pvpConnections
        '
        Me.pvpConnections.Controls.Add(Me.gbDatabase)
        Me.pvpConnections.Controls.Add(Me.gbReportServer)
        Me.pvpConnections.ItemSize = New System.Drawing.SizeF(82.0!, 29.0!)
        Me.pvpConnections.Location = New System.Drawing.Point(6, 35)
        Me.pvpConnections.Name = "pvpConnections"
        Me.pvpConnections.Size = New System.Drawing.Size(422, 363)
        Me.pvpConnections.Text = "Connections"
        '
        'pvpOthers
        '
        Me.pvpOthers.Controls.Add(Me.chkExportVisualSettings)
        Me.pvpOthers.ItemSize = New System.Drawing.SizeF(51.0!, 29.0!)
        Me.pvpOthers.Location = New System.Drawing.Point(6, 35)
        Me.pvpOthers.Name = "pvpOthers"
        Me.pvpOthers.Size = New System.Drawing.Size(422, 388)
        Me.pvpOthers.Text = "Others"
        '
        'chkExportVisualSettings
        '
        Me.chkExportVisualSettings.Location = New System.Drawing.Point(15, 29)
        Me.chkExportVisualSettings.Name = "chkExportVisualSettings"
        Me.chkExportVisualSettings.Size = New System.Drawing.Size(190, 18)
        Me.chkExportVisualSettings.TabIndex = 0
        Me.chkExportVisualSettings.Text = "Export Visual Settings in Gridview"
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(434, 56)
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
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbSave})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        '
        'cbbSave
        '
        Me.cbbSave.DisplayName = "Save"
        Me.cbbSave.DrawText = True
        Me.cbbSave.Image = CType(resources.GetObject("cbbSave.Image"), System.Drawing.Image)
        Me.cbbSave.Name = "cbbSave"
        Me.cbbSave.Text = "Save"
        Me.cbbSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        '
        'FrmSettings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gainsboro
        Me.ClientSize = New System.Drawing.Size(434, 460)
        Me.Controls.Add(Me.RadPageView1)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmSettings"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Settings"
        CType(Me.gbDatabase, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbDatabase.ResumeLayout(False)
        Me.gbDatabase.PerformLayout()
        CType(Me.btnSaveDb, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDbName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDbPassword, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDbUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDbHost, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gbReportServer, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbReportServer.ResumeLayout(False)
        Me.gbReportServer.PerformLayout()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRepPassword, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRepUser, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRepHost, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadPageView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPageView1.ResumeLayout(False)
        Me.pvpConnections.ResumeLayout(False)
        Me.pvpOthers.ResumeLayout(False)
        Me.pvpOthers.PerformLayout()
        CType(Me.chkExportVisualSettings, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents gbDatabase As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents txtDbPassword As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtDbUser As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtDbHost As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents gbReportServer As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents txtDbName As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtRepPassword As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtRepUser As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtRepHost As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents btnSaveDb As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadPageView1 As Telerik.WinControls.UI.RadPageView
    Friend WithEvents pvpConnections As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents pvpOthers As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents chkExportVisualSettings As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents cbbSave As Telerik.WinControls.UI.CommandBarButton
End Class

