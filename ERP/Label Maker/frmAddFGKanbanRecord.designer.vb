<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddFGKanbanRecord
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAddFGKanbanRecord))
        Me.bwLoadData = New System.ComponentModel.BackgroundWorker()
        Me.gvRecords = New Telerik.WinControls.UI.RadGridView()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.txtPartition = New Telerik.WinControls.UI.RadTextBox()
        Me.txtSRCLine = New Telerik.WinControls.UI.RadTextBox()
        Me.txtLocation = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.txtPartName = New Telerik.WinControls.UI.RadTextBox()
        Me.txtCustomer = New Telerik.WinControls.UI.RadTextBox()
        Me.txtPartNo = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.txtCustomerCode = New Telerik.WinControls.UI.RadTextBox()
        Me.btnAddToList = New Telerik.WinControls.UI.RadButton()
        Me.txtQuantity = New Telerik.WinControls.UI.RadTextBox()
        Me.txtFEAPPartNo = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.txtPurpose = New Telerik.WinControls.UI.RadTextBox()
        Me.txtPONumber = New Telerik.WinControls.UI.RadTextBox()
        Me.txtRemarks = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel9 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel10 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel11 = New Telerik.WinControls.UI.RadLabel()
        Me.txtFSIBCustomerCode = New Telerik.WinControls.UI.RadTextBox()
        CType(Me.gvRecords, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRecords.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPartition, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSRCLine, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtLocation, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPartName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPartNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustomerCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAddToList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtQuantity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFEAPPartNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPurpose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPONumber, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFSIBCustomerCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'bwLoadData
        '
        Me.bwLoadData.WorkerReportsProgress = True
        '
        'gvRecords
        '
        Me.gvRecords.Dock = System.Windows.Forms.DockStyle.Left
        Me.gvRecords.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.gvRecords.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.gvRecords.Name = "gvRecords"
        Me.gvRecords.Size = New System.Drawing.Size(665, 440)
        Me.gvRecords.TabIndex = 0
        '
        'RadLabel7
        '
        Me.RadLabel7.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel7.Location = New System.Drawing.Point(669, 216)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(122, 18)
        Me.RadLabel7.TabIndex = 31
        Me.RadLabel7.Text = "Partition / Machine No:"
        '
        'RadLabel6
        '
        Me.RadLabel6.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel6.Location = New System.Drawing.Point(689, 189)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(104, 18)
        Me.RadLabel6.TabIndex = 30
        Me.RadLabel6.Text = "SRC Line / FFC Line:"
        '
        'RadLabel5
        '
        Me.RadLabel5.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel5.Location = New System.Drawing.Point(740, 164)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(51, 18)
        Me.RadLabel5.TabIndex = 29
        Me.RadLabel5.Text = "Location:"
        '
        'txtPartition
        '
        Me.txtPartition.Location = New System.Drawing.Point(797, 214)
        Me.txtPartition.Name = "txtPartition"
        Me.txtPartition.Size = New System.Drawing.Size(198, 24)
        Me.txtPartition.TabIndex = 7
        '
        'txtSRCLine
        '
        Me.txtSRCLine.Location = New System.Drawing.Point(797, 188)
        Me.txtSRCLine.Name = "txtSRCLine"
        Me.txtSRCLine.Size = New System.Drawing.Size(198, 24)
        Me.txtSRCLine.TabIndex = 6
        '
        'txtLocation
        '
        Me.txtLocation.Location = New System.Drawing.Point(797, 162)
        Me.txtLocation.Name = "txtLocation"
        Me.txtLocation.Size = New System.Drawing.Size(198, 24)
        Me.txtLocation.TabIndex = 5
        '
        'RadLabel4
        '
        Me.RadLabel4.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel4.Location = New System.Drawing.Point(735, 85)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(56, 18)
        Me.RadLabel4.TabIndex = 25
        Me.RadLabel4.Text = "Partname:"
        '
        'txtPartName
        '
        Me.txtPartName.Enabled = False
        Me.txtPartName.Location = New System.Drawing.Point(797, 84)
        Me.txtPartName.Name = "txtPartName"
        Me.txtPartName.Size = New System.Drawing.Size(198, 24)
        Me.txtPartName.TabIndex = 2
        '
        'txtCustomer
        '
        Me.txtCustomer.Enabled = False
        Me.txtCustomer.Location = New System.Drawing.Point(797, 110)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(198, 24)
        Me.txtCustomer.TabIndex = 3
        '
        'txtPartNo
        '
        Me.txtPartNo.Enabled = False
        Me.txtPartNo.Location = New System.Drawing.Point(797, 32)
        Me.txtPartNo.Name = "txtPartNo"
        Me.txtPartNo.Size = New System.Drawing.Size(198, 24)
        Me.txtPartNo.TabIndex = 0
        '
        'RadLabel3
        '
        Me.RadLabel3.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel3.Location = New System.Drawing.Point(740, 138)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(51, 18)
        Me.RadLabel3.TabIndex = 24
        Me.RadLabel3.Text = "BOX Qty:"
        '
        'RadLabel2
        '
        Me.RadLabel2.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel2.Location = New System.Drawing.Point(734, 112)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(57, 18)
        Me.RadLabel2.TabIndex = 23
        Me.RadLabel2.Text = "Customer:"
        '
        'RadLabel1
        '
        Me.RadLabel1.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel1.Location = New System.Drawing.Point(744, 34)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(47, 18)
        Me.RadLabel1.TabIndex = 22
        Me.RadLabel1.Text = "Part No:"
        '
        'txtCustomerCode
        '
        Me.txtCustomerCode.Location = New System.Drawing.Point(952, 368)
        Me.txtCustomerCode.Name = "txtCustomerCode"
        Me.txtCustomerCode.Size = New System.Drawing.Size(47, 24)
        Me.txtCustomerCode.TabIndex = 8
        Me.txtCustomerCode.Visible = False
        '
        'btnAddToList
        '
        Me.btnAddToList.Location = New System.Drawing.Point(885, 338)
        Me.btnAddToList.Name = "btnAddToList"
        Me.btnAddToList.Size = New System.Drawing.Size(110, 24)
        Me.btnAddToList.TabIndex = 11
        Me.btnAddToList.Text = "Add"
        '
        'txtQuantity
        '
        Me.txtQuantity.Location = New System.Drawing.Point(797, 136)
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Size = New System.Drawing.Size(197, 24)
        Me.txtQuantity.TabIndex = 4
        '
        'txtFEAPPartNo
        '
        Me.txtFEAPPartNo.Enabled = False
        Me.txtFEAPPartNo.Location = New System.Drawing.Point(797, 58)
        Me.txtFEAPPartNo.Name = "txtFEAPPartNo"
        Me.txtFEAPPartNo.Size = New System.Drawing.Size(198, 24)
        Me.txtFEAPPartNo.TabIndex = 1
        '
        'RadLabel8
        '
        Me.RadLabel8.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel8.Location = New System.Drawing.Point(718, 61)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(75, 18)
        Me.RadLabel8.TabIndex = 35
        Me.RadLabel8.Text = "FEAP Part No."
        '
        'txtPurpose
        '
        Me.txtPurpose.Location = New System.Drawing.Point(797, 240)
        Me.txtPurpose.Name = "txtPurpose"
        Me.txtPurpose.Size = New System.Drawing.Size(198, 24)
        Me.txtPurpose.TabIndex = 8
        '
        'txtPONumber
        '
        Me.txtPONumber.Location = New System.Drawing.Point(797, 266)
        Me.txtPONumber.Name = "txtPONumber"
        Me.txtPONumber.Size = New System.Drawing.Size(198, 24)
        Me.txtPONumber.TabIndex = 9
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New System.Drawing.Point(797, 292)
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(198, 24)
        Me.txtRemarks.TabIndex = 10
        '
        'RadLabel9
        '
        Me.RadLabel9.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel9.Location = New System.Drawing.Point(742, 242)
        Me.RadLabel9.Name = "RadLabel9"
        Me.RadLabel9.Size = New System.Drawing.Size(49, 18)
        Me.RadLabel9.TabIndex = 39
        Me.RadLabel9.Text = "Purpose:"
        '
        'RadLabel10
        '
        Me.RadLabel10.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel10.Location = New System.Drawing.Point(723, 268)
        Me.RadLabel10.Name = "RadLabel10"
        Me.RadLabel10.Size = New System.Drawing.Size(68, 18)
        Me.RadLabel10.TabIndex = 40
        Me.RadLabel10.Text = "PO Number:"
        '
        'RadLabel11
        '
        Me.RadLabel11.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel11.Location = New System.Drawing.Point(740, 294)
        Me.RadLabel11.Name = "RadLabel11"
        Me.RadLabel11.Size = New System.Drawing.Size(51, 18)
        Me.RadLabel11.TabIndex = 41
        Me.RadLabel11.Text = "Remarks:"
        '
        'txtFSIBCustomerCode
        '
        Me.txtFSIBCustomerCode.Location = New System.Drawing.Point(952, 394)
        Me.txtFSIBCustomerCode.Name = "txtFSIBCustomerCode"
        Me.txtFSIBCustomerCode.Size = New System.Drawing.Size(47, 24)
        Me.txtFSIBCustomerCode.TabIndex = 42
        Me.txtFSIBCustomerCode.Visible = False
        '
        'frmAddFGKanbanRecord
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1011, 440)
        Me.Controls.Add(Me.txtFSIBCustomerCode)
        Me.Controls.Add(Me.RadLabel11)
        Me.Controls.Add(Me.RadLabel10)
        Me.Controls.Add(Me.RadLabel9)
        Me.Controls.Add(Me.txtRemarks)
        Me.Controls.Add(Me.txtPONumber)
        Me.Controls.Add(Me.txtPurpose)
        Me.Controls.Add(Me.RadLabel8)
        Me.Controls.Add(Me.txtFEAPPartNo)
        Me.Controls.Add(Me.txtQuantity)
        Me.Controls.Add(Me.btnAddToList)
        Me.Controls.Add(Me.txtCustomerCode)
        Me.Controls.Add(Me.RadLabel7)
        Me.Controls.Add(Me.RadLabel6)
        Me.Controls.Add(Me.RadLabel5)
        Me.Controls.Add(Me.txtPartition)
        Me.Controls.Add(Me.txtSRCLine)
        Me.Controls.Add(Me.txtLocation)
        Me.Controls.Add(Me.RadLabel4)
        Me.Controls.Add(Me.txtPartName)
        Me.Controls.Add(Me.txtCustomer)
        Me.Controls.Add(Me.txtPartNo)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.gvRecords)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmAddFGKanbanRecord"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Add Record"
        CType(Me.gvRecords.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRecords, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPartition, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSRCLine, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtLocation, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPartName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPartNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustomerCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAddToList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtQuantity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFEAPPartNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPurpose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPONumber, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFSIBCustomerCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents bwLoadData As System.ComponentModel.BackgroundWorker
    Friend WithEvents gvRecords As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtPartition As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtSRCLine As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtLocation As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtPartName As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtCustomer As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtPartNo As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtCustomerCode As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents btnAddToList As Telerik.WinControls.UI.RadButton
    Friend WithEvents txtQuantity As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtFEAPPartNo As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtPurpose As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtPONumber As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtRemarks As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel9 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel10 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel11 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtFSIBCustomerCode As Telerik.WinControls.UI.RadTextBox
End Class

