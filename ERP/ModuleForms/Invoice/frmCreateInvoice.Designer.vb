<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCreateInvoice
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
        Dim RadListDataItem1 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem2 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem3 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem4 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem5 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim TableViewDefinition8 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition9 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition6 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim RadListDataItem6 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem7 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem8 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem9 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem10 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem11 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem12 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem13 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem14 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim TableViewDefinition7 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCreateInvoice))
        Me.mcbBIRReference = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbApprovedBy = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbNotedBy = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbCheckedBy = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.mcbPreparedBy = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.lblApprovedBy = New Telerik.WinControls.UI.RadLabel()
        Me.lblNotedBy = New Telerik.WinControls.UI.RadLabel()
        Me.lblCheckedBy = New Telerik.WinControls.UI.RadLabel()
        Me.lblPreparedBy = New Telerik.WinControls.UI.RadLabel()
        Me.txtNoOfPackages = New Telerik.WinControls.UI.RadTextBox()
        Me.lblNoOfPackages = New Telerik.WinControls.UI.RadLabel()
        Me.cbATACustomer = New Telerik.WinControls.UI.RadCheckBox()
        Me.cbATDManila = New Telerik.WinControls.UI.RadCheckBox()
        Me.cbATDFEAP = New Telerik.WinControls.UI.RadCheckBox()
        Me.cbETDManila = New Telerik.WinControls.UI.RadCheckBox()
        Me.cbETDFEAP = New Telerik.WinControls.UI.RadCheckBox()
        Me.txtPONo = New Telerik.WinControls.UI.RadTextBox()
        Me.txtDRNo = New Telerik.WinControls.UI.RadTextBox()
        Me.lblPONo = New Telerik.WinControls.UI.RadLabel()
        Me.lblDRNo = New Telerik.WinControls.UI.RadLabel()
        Me.dtATACustomer = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.lblATACustomer = New Telerik.WinControls.UI.RadLabel()
        Me.dtATDManila = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.lblATDManila = New Telerik.WinControls.UI.RadLabel()
        Me.lblETDManila = New Telerik.WinControls.UI.RadLabel()
        Me.dtATDFEAP = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.dtETDManila = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.dtInvoiceDate = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.dtETDFEAP = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.lblInvoiceDate = New Telerik.WinControls.UI.RadLabel()
        Me.lblATDFEAP = New Telerik.WinControls.UI.RadLabel()
        Me.lblETDFEAP = New Telerik.WinControls.UI.RadLabel()
        Me.numInvoiceNo = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblInvoiceNo = New Telerik.WinControls.UI.RadLabel()
        Me.RadCollapsiblePanel1 = New Telerik.WinControls.UI.RadCollapsiblePanel()
        Me.RadDropDownList1 = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadLabel10 = New Telerik.WinControls.UI.RadLabel()
        Me.chkSoldTo = New Telerik.WinControls.UI.RadCheckBox()
        Me.chkShipTo = New Telerik.WinControls.UI.RadCheckBox()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadMultiColumnComboBox1 = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.lblLabel = New Telerik.WinControls.UI.RadLabel()
        Me.panelShipTo = New Telerik.WinControls.UI.RadGroupBox()
        Me.txtFaxNo1 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel16 = New Telerik.WinControls.UI.RadLabel()
        Me.txtTelNo1 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel15 = New Telerik.WinControls.UI.RadLabel()
        Me.txtAddress1 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel14 = New Telerik.WinControls.UI.RadLabel()
        Me.txtDept1 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel13 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel12 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbPIC1 = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.txtCompName1 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel11 = New Telerik.WinControls.UI.RadLabel()
        Me.RadMultiColumnComboBox3 = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadDropDownList2 = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadDropDownList3 = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadDropDownList4 = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadLabel17 = New Telerik.WinControls.UI.RadLabel()
        Me.RadSpinEditor1 = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadSpinEditor2 = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel18 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel19 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel20 = New Telerik.WinControls.UI.RadLabel()
        Me.RadTextBox6 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadTextBox7 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel23 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel24 = New Telerik.WinControls.UI.RadLabel()
        Me.RadTextBox8 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel25 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel26 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel27 = New Telerik.WinControls.UI.RadLabel()
        Me.RadDateTimePicker1 = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.RadLabel28 = New Telerik.WinControls.UI.RadLabel()
        Me.panelSoldTo = New Telerik.WinControls.UI.RadGroupBox()
        Me.RadTextBox1 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.RadTextBox2 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadTextBox3 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.RadTextBox4 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.RadMultiColumnComboBox2 = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadTextBox5 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        CType(Me.mcbBIRReference, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbBIRReference.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbBIRReference.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbApprovedBy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbApprovedBy.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbApprovedBy.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbNotedBy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbNotedBy.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbNotedBy.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbCheckedBy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbCheckedBy.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbCheckedBy.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPreparedBy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPreparedBy.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPreparedBy.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblApprovedBy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblNotedBy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblCheckedBy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPreparedBy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtNoOfPackages, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblNoOfPackages, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbATACustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbATDManila, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbATDFEAP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbETDManila, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbETDFEAP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPONo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDRNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPONo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblDRNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtATACustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblATACustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtATDManila, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblATDManila, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblETDManila, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtATDFEAP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtETDManila, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtInvoiceDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtETDFEAP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblInvoiceDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblATDFEAP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblETDFEAP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numInvoiceNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblInvoiceNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCollapsiblePanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadCollapsiblePanel1.PanelContainer.SuspendLayout()
        Me.RadCollapsiblePanel1.SuspendLayout()
        CType(Me.RadDropDownList1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkSoldTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkShipTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMultiColumnComboBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMultiColumnComboBox1.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMultiColumnComboBox1.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.panelShipTo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelShipTo.SuspendLayout()
        CType(Me.txtFaxNo1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel16, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTelNo1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtAddress1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDept1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPIC1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPIC1.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPIC1.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCompName1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMultiColumnComboBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMultiColumnComboBox3.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMultiColumnComboBox3.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadDropDownList2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadDropDownList3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadDropDownList4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel17, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadSpinEditor1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadSpinEditor2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel18, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel19, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel20, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadTextBox6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadTextBox7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel23, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel24, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadTextBox8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel25, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel26, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel27, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadDateTimePicker1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel28, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.panelSoldTo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelSoldTo.SuspendLayout()
        CType(Me.RadTextBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadTextBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadTextBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadTextBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMultiColumnComboBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMultiColumnComboBox2.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadMultiColumnComboBox2.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadTextBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'mcbBIRReference
        '
        '
        'mcbBIRReference.NestedRadGridView
        '
        Me.mcbBIRReference.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbBIRReference.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbBIRReference.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbBIRReference.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbBIRReference.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbBIRReference.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbBIRReference.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbBIRReference.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbBIRReference.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbBIRReference.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbBIRReference.EditorControl.Name = "NestedRadGridView"
        Me.mcbBIRReference.EditorControl.ReadOnly = True
        Me.mcbBIRReference.EditorControl.ShowGroupPanel = False
        Me.mcbBIRReference.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbBIRReference.EditorControl.TabIndex = 0
        Me.mcbBIRReference.Location = New System.Drawing.Point(118, 1112)
        Me.mcbBIRReference.Name = "mcbBIRReference"
        Me.mcbBIRReference.Size = New System.Drawing.Size(252, 24)
        Me.mcbBIRReference.TabIndex = 31
        Me.mcbBIRReference.TabStop = False
        '
        'mcbApprovedBy
        '
        '
        'mcbApprovedBy.NestedRadGridView
        '
        Me.mcbApprovedBy.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbApprovedBy.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbApprovedBy.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbApprovedBy.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbApprovedBy.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbApprovedBy.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbApprovedBy.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbApprovedBy.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbApprovedBy.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbApprovedBy.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.mcbApprovedBy.EditorControl.Name = "NestedRadGridView"
        Me.mcbApprovedBy.EditorControl.ReadOnly = True
        Me.mcbApprovedBy.EditorControl.ShowGroupPanel = False
        Me.mcbApprovedBy.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbApprovedBy.EditorControl.TabIndex = 0
        Me.mcbApprovedBy.Location = New System.Drawing.Point(118, 1086)
        Me.mcbApprovedBy.Name = "mcbApprovedBy"
        Me.mcbApprovedBy.Size = New System.Drawing.Size(252, 24)
        Me.mcbApprovedBy.TabIndex = 30
        Me.mcbApprovedBy.TabStop = False
        '
        'mcbNotedBy
        '
        '
        'mcbNotedBy.NestedRadGridView
        '
        Me.mcbNotedBy.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbNotedBy.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbNotedBy.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbNotedBy.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbNotedBy.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbNotedBy.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbNotedBy.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbNotedBy.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbNotedBy.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbNotedBy.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition3
        Me.mcbNotedBy.EditorControl.Name = "NestedRadGridView"
        Me.mcbNotedBy.EditorControl.ReadOnly = True
        Me.mcbNotedBy.EditorControl.ShowGroupPanel = False
        Me.mcbNotedBy.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbNotedBy.EditorControl.TabIndex = 0
        Me.mcbNotedBy.Location = New System.Drawing.Point(118, 1060)
        Me.mcbNotedBy.Name = "mcbNotedBy"
        Me.mcbNotedBy.Size = New System.Drawing.Size(252, 24)
        Me.mcbNotedBy.TabIndex = 29
        Me.mcbNotedBy.TabStop = False
        '
        'mcbCheckedBy
        '
        '
        'mcbCheckedBy.NestedRadGridView
        '
        Me.mcbCheckedBy.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbCheckedBy.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbCheckedBy.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbCheckedBy.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbCheckedBy.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbCheckedBy.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbCheckedBy.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbCheckedBy.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbCheckedBy.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbCheckedBy.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition4
        Me.mcbCheckedBy.EditorControl.Name = "NestedRadGridView"
        Me.mcbCheckedBy.EditorControl.ReadOnly = True
        Me.mcbCheckedBy.EditorControl.ShowGroupPanel = False
        Me.mcbCheckedBy.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbCheckedBy.EditorControl.TabIndex = 0
        Me.mcbCheckedBy.Location = New System.Drawing.Point(118, 1034)
        Me.mcbCheckedBy.Name = "mcbCheckedBy"
        Me.mcbCheckedBy.Size = New System.Drawing.Size(252, 24)
        Me.mcbCheckedBy.TabIndex = 28
        Me.mcbCheckedBy.TabStop = False
        '
        'mcbPreparedBy
        '
        '
        'mcbPreparedBy.NestedRadGridView
        '
        Me.mcbPreparedBy.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbPreparedBy.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbPreparedBy.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbPreparedBy.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbPreparedBy.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbPreparedBy.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbPreparedBy.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbPreparedBy.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbPreparedBy.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbPreparedBy.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition5
        Me.mcbPreparedBy.EditorControl.Name = "NestedRadGridView"
        Me.mcbPreparedBy.EditorControl.ReadOnly = True
        Me.mcbPreparedBy.EditorControl.ShowGroupPanel = False
        Me.mcbPreparedBy.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbPreparedBy.EditorControl.TabIndex = 0
        Me.mcbPreparedBy.Location = New System.Drawing.Point(118, 1008)
        Me.mcbPreparedBy.Name = "mcbPreparedBy"
        Me.mcbPreparedBy.Size = New System.Drawing.Size(252, 24)
        Me.mcbPreparedBy.TabIndex = 27
        Me.mcbPreparedBy.TabStop = False
        '
        'RadLabel5
        '
        Me.RadLabel5.Location = New System.Drawing.Point(37, 1114)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(78, 18)
        Me.RadLabel5.TabIndex = 0
        Me.RadLabel5.Text = "BIR Reference:"
        '
        'lblApprovedBy
        '
        Me.lblApprovedBy.Location = New System.Drawing.Point(42, 1088)
        Me.lblApprovedBy.Name = "lblApprovedBy"
        Me.lblApprovedBy.Size = New System.Drawing.Size(73, 18)
        Me.lblApprovedBy.TabIndex = 0
        Me.lblApprovedBy.Text = "Approved By:"
        '
        'lblNotedBy
        '
        Me.lblNotedBy.Location = New System.Drawing.Point(59, 1062)
        Me.lblNotedBy.Name = "lblNotedBy"
        Me.lblNotedBy.Size = New System.Drawing.Size(55, 18)
        Me.lblNotedBy.TabIndex = 0
        Me.lblNotedBy.Text = "Noted By:"
        '
        'lblCheckedBy
        '
        Me.lblCheckedBy.Location = New System.Drawing.Point(48, 1036)
        Me.lblCheckedBy.Name = "lblCheckedBy"
        Me.lblCheckedBy.Size = New System.Drawing.Size(67, 18)
        Me.lblCheckedBy.TabIndex = 0
        Me.lblCheckedBy.Text = "Checked By:"
        '
        'lblPreparedBy
        '
        Me.lblPreparedBy.Location = New System.Drawing.Point(46, 1010)
        Me.lblPreparedBy.Name = "lblPreparedBy"
        Me.lblPreparedBy.Size = New System.Drawing.Size(69, 18)
        Me.lblPreparedBy.TabIndex = 0
        Me.lblPreparedBy.Text = "Prepared By:"
        '
        'txtNoOfPackages
        '
        Me.txtNoOfPackages.Location = New System.Drawing.Point(118, 983)
        Me.txtNoOfPackages.Name = "txtNoOfPackages"
        Me.txtNoOfPackages.Size = New System.Drawing.Size(252, 24)
        Me.txtNoOfPackages.TabIndex = 25
        '
        'lblNoOfPackages
        '
        Me.lblNoOfPackages.BackColor = System.Drawing.Color.Transparent
        Me.lblNoOfPackages.Location = New System.Drawing.Point(26, 985)
        Me.lblNoOfPackages.Name = "lblNoOfPackages"
        Me.lblNoOfPackages.Size = New System.Drawing.Size(88, 18)
        Me.lblNoOfPackages.TabIndex = 0
        Me.lblNoOfPackages.Text = "No Of Packages:"
        '
        'cbATACustomer
        '
        Me.cbATACustomer.Location = New System.Drawing.Point(376, 649)
        Me.cbATACustomer.Name = "cbATACustomer"
        Me.cbATACustomer.Size = New System.Drawing.Size(18, 18)
        Me.cbATACustomer.TabIndex = 10
        '
        'cbATDManila
        '
        Me.cbATDManila.Location = New System.Drawing.Point(376, 622)
        Me.cbATDManila.Name = "cbATDManila"
        Me.cbATDManila.Size = New System.Drawing.Size(18, 18)
        Me.cbATDManila.TabIndex = 9
        '
        'cbATDFEAP
        '
        Me.cbATDFEAP.Location = New System.Drawing.Point(376, 597)
        Me.cbATDFEAP.Name = "cbATDFEAP"
        Me.cbATDFEAP.Size = New System.Drawing.Size(18, 18)
        Me.cbATDFEAP.TabIndex = 8
        '
        'cbETDManila
        '
        Me.cbETDManila.Location = New System.Drawing.Point(376, 571)
        Me.cbETDManila.Name = "cbETDManila"
        Me.cbETDManila.Size = New System.Drawing.Size(18, 18)
        Me.cbETDManila.TabIndex = 7
        '
        'cbETDFEAP
        '
        Me.cbETDFEAP.Location = New System.Drawing.Point(376, 545)
        Me.cbETDFEAP.Name = "cbETDFEAP"
        Me.cbETDFEAP.Size = New System.Drawing.Size(18, 18)
        Me.cbETDFEAP.TabIndex = 6
        '
        'txtPONo
        '
        Me.txtPONo.Location = New System.Drawing.Point(118, 698)
        Me.txtPONo.Multiline = True
        Me.txtPONo.Name = "txtPONo"
        '
        '
        '
        Me.txtPONo.RootElement.StretchVertically = True
        Me.txtPONo.Size = New System.Drawing.Size(252, 24)
        Me.txtPONo.TabIndex = 12
        '
        'txtDRNo
        '
        Me.txtDRNo.Location = New System.Drawing.Point(118, 672)
        Me.txtDRNo.Name = "txtDRNo"
        Me.txtDRNo.Size = New System.Drawing.Size(252, 24)
        Me.txtDRNo.TabIndex = 11
        '
        'lblPONo
        '
        Me.lblPONo.Location = New System.Drawing.Point(72, 702)
        Me.lblPONo.Name = "lblPONo"
        Me.lblPONo.Size = New System.Drawing.Size(44, 18)
        Me.lblPONo.TabIndex = 0
        Me.lblPONo.Text = "PO No.:"
        '
        'lblDRNo
        '
        Me.lblDRNo.BackColor = System.Drawing.Color.Transparent
        Me.lblDRNo.Location = New System.Drawing.Point(73, 676)
        Me.lblDRNo.Name = "lblDRNo"
        Me.lblDRNo.Size = New System.Drawing.Size(42, 18)
        Me.lblDRNo.TabIndex = 0
        Me.lblDRNo.Text = "DR No:"
        '
        'dtATACustomer
        '
        Me.dtATACustomer.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtATACustomer.CustomFormat = "MMM dd, yyyy"
        Me.dtATACustomer.Enabled = False
        Me.dtATACustomer.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtATACustomer.Location = New System.Drawing.Point(118, 646)
        Me.dtATACustomer.Name = "dtATACustomer"
        Me.dtATACustomer.Size = New System.Drawing.Size(252, 22)
        Me.dtATACustomer.TabIndex = 10
        Me.dtATACustomer.TabStop = False
        Me.dtATACustomer.Text = "Aug 25, 2020"
        Me.dtATACustomer.Value = New Date(2020, 8, 25, 10, 11, 53, 631)
        '
        'lblATACustomer
        '
        Me.lblATACustomer.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblATACustomer.Location = New System.Drawing.Point(34, 648)
        Me.lblATACustomer.Name = "lblATACustomer"
        Me.lblATACustomer.Size = New System.Drawing.Size(81, 18)
        Me.lblATACustomer.TabIndex = 0
        Me.lblATACustomer.Text = "ATA Customer:"
        '
        'dtATDManila
        '
        Me.dtATDManila.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtATDManila.CustomFormat = "MMM dd, yyyy"
        Me.dtATDManila.Enabled = False
        Me.dtATDManila.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtATDManila.Location = New System.Drawing.Point(118, 620)
        Me.dtATDManila.Name = "dtATDManila"
        Me.dtATDManila.Size = New System.Drawing.Size(252, 22)
        Me.dtATDManila.TabIndex = 9
        Me.dtATDManila.TabStop = False
        Me.dtATDManila.Text = "Aug 25, 2020"
        Me.dtATDManila.Value = New Date(2020, 8, 25, 10, 11, 53, 631)
        '
        'lblATDManila
        '
        Me.lblATDManila.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblATDManila.Location = New System.Drawing.Point(58, 622)
        Me.lblATDManila.Name = "lblATDManila"
        Me.lblATDManila.Size = New System.Drawing.Size(57, 18)
        Me.lblATDManila.TabIndex = 0
        Me.lblATDManila.Text = "ATD MNL:"
        '
        'lblETDManila
        '
        Me.lblETDManila.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblETDManila.Location = New System.Drawing.Point(59, 571)
        Me.lblETDManila.Name = "lblETDManila"
        Me.lblETDManila.Size = New System.Drawing.Size(55, 18)
        Me.lblETDManila.TabIndex = 0
        Me.lblETDManila.Text = "ETD MNL:"
        '
        'dtATDFEAP
        '
        Me.dtATDFEAP.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtATDFEAP.CustomFormat = "MMM dd, yyyy"
        Me.dtATDFEAP.Enabled = False
        Me.dtATDFEAP.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtATDFEAP.Location = New System.Drawing.Point(118, 594)
        Me.dtATDFEAP.Name = "dtATDFEAP"
        Me.dtATDFEAP.Size = New System.Drawing.Size(252, 22)
        Me.dtATDFEAP.TabIndex = 8
        Me.dtATDFEAP.TabStop = False
        Me.dtATDFEAP.Text = "Aug 25, 2020"
        Me.dtATDFEAP.Value = New Date(2020, 8, 25, 10, 11, 53, 631)
        '
        'dtETDManila
        '
        Me.dtETDManila.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtETDManila.CustomFormat = "MMM dd, yyyy"
        Me.dtETDManila.Enabled = False
        Me.dtETDManila.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtETDManila.Location = New System.Drawing.Point(118, 568)
        Me.dtETDManila.Name = "dtETDManila"
        Me.dtETDManila.Size = New System.Drawing.Size(252, 22)
        Me.dtETDManila.TabIndex = 7
        Me.dtETDManila.TabStop = False
        Me.dtETDManila.Text = "Aug 25, 2020"
        Me.dtETDManila.Value = New Date(2020, 8, 25, 10, 11, 53, 631)
        '
        'dtInvoiceDate
        '
        Me.dtInvoiceDate.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtInvoiceDate.CustomFormat = "MMM dd, yyyy"
        Me.dtInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtInvoiceDate.Location = New System.Drawing.Point(116, 90)
        Me.dtInvoiceDate.Name = "dtInvoiceDate"
        Me.dtInvoiceDate.Size = New System.Drawing.Size(129, 24)
        Me.dtInvoiceDate.TabIndex = 5
        Me.dtInvoiceDate.TabStop = False
        Me.dtInvoiceDate.Text = "Aug 25, 2020"
        Me.dtInvoiceDate.Value = New Date(2020, 8, 25, 10, 11, 53, 631)
        '
        'dtETDFEAP
        '
        Me.dtETDFEAP.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtETDFEAP.CustomFormat = "MMM dd, yyyy"
        Me.dtETDFEAP.Enabled = False
        Me.dtETDFEAP.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtETDFEAP.Location = New System.Drawing.Point(118, 542)
        Me.dtETDFEAP.Name = "dtETDFEAP"
        Me.dtETDFEAP.Size = New System.Drawing.Size(252, 22)
        Me.dtETDFEAP.TabIndex = 6
        Me.dtETDFEAP.TabStop = False
        Me.dtETDFEAP.Text = "Aug 25, 2020"
        Me.dtETDFEAP.Value = New Date(2020, 8, 25, 10, 11, 53, 631)
        '
        'lblInvoiceDate
        '
        Me.lblInvoiceDate.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInvoiceDate.Location = New System.Drawing.Point(42, 93)
        Me.lblInvoiceDate.Name = "lblInvoiceDate"
        Me.lblInvoiceDate.Size = New System.Drawing.Size(71, 18)
        Me.lblInvoiceDate.TabIndex = 0
        Me.lblInvoiceDate.Text = "Invoice Date:"
        '
        'lblATDFEAP
        '
        Me.lblATDFEAP.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblATDFEAP.Location = New System.Drawing.Point(56, 597)
        Me.lblATDFEAP.Name = "lblATDFEAP"
        Me.lblATDFEAP.Size = New System.Drawing.Size(58, 18)
        Me.lblATDFEAP.TabIndex = 0
        Me.lblATDFEAP.Text = "ATD FEAP:"
        '
        'lblETDFEAP
        '
        Me.lblETDFEAP.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblETDFEAP.Location = New System.Drawing.Point(58, 546)
        Me.lblETDFEAP.Name = "lblETDFEAP"
        Me.lblETDFEAP.Size = New System.Drawing.Size(56, 18)
        Me.lblETDFEAP.TabIndex = 0
        Me.lblETDFEAP.Text = "ETD FEAP:"
        '
        'numInvoiceNo
        '
        Me.numInvoiceNo.Location = New System.Drawing.Point(116, 65)
        Me.numInvoiceNo.Maximum = New Decimal(New Integer() {1410065407, 2, 0, 0})
        Me.numInvoiceNo.Name = "numInvoiceNo"
        Me.numInvoiceNo.ShowUpDownButtons = False
        Me.numInvoiceNo.Size = New System.Drawing.Size(129, 24)
        Me.numInvoiceNo.TabIndex = 1
        Me.numInvoiceNo.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblInvoiceNo
        '
        Me.lblInvoiceNo.BackColor = System.Drawing.Color.Transparent
        Me.lblInvoiceNo.Location = New System.Drawing.Point(50, 68)
        Me.lblInvoiceNo.Name = "lblInvoiceNo"
        Me.lblInvoiceNo.Size = New System.Drawing.Size(62, 18)
        Me.lblInvoiceNo.TabIndex = 0
        Me.lblInvoiceNo.Text = "Invoice No:"
        '
        'RadCollapsiblePanel1
        '
        Me.RadCollapsiblePanel1.AnimationFrames = 1
        Me.RadCollapsiblePanel1.AnimationInterval = 5
        Me.RadCollapsiblePanel1.AnimationType = Telerik.WinControls.UI.CollapsiblePanelAnimationType.Slide
        Me.RadCollapsiblePanel1.AutoScroll = True
        Me.RadCollapsiblePanel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.RadCollapsiblePanel1.ExpandDirection = Telerik.WinControls.UI.RadDirection.Right
        Me.RadCollapsiblePanel1.Location = New System.Drawing.Point(0, 0)
        Me.RadCollapsiblePanel1.Margin = New System.Windows.Forms.Padding(4)
        Me.RadCollapsiblePanel1.Name = "RadCollapsiblePanel1"
        Me.RadCollapsiblePanel1.OwnerBoundsCache = New System.Drawing.Rectangle(0, 0, 621, 1410)
        '
        'RadCollapsiblePanel1.PanelContainer
        '
        Me.RadCollapsiblePanel1.PanelContainer.BackColor = System.Drawing.Color.WhiteSmoke
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.mcbBIRReference)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadMultiColumnComboBox3)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.panelSoldTo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.mcbApprovedBy)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.cbATACustomer)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadDropDownList1)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.mcbNotedBy)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.cbATDManila)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.txtNoOfPackages)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.mcbCheckedBy)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel10)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblNoOfPackages)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadTextBox7)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.mcbPreparedBy)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadDropDownList2)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblPreparedBy)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.cbATDFEAP)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel5)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel28)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblCheckedBy)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.chkSoldTo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblApprovedBy)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadDropDownList3)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblNotedBy)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.cbETDManila)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadDateTimePicker1)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.chkShipTo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadDropDownList4)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.cbETDFEAP)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel27)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel2)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel17)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadMultiColumnComboBox1)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel26)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblLabel)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadSpinEditor1)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.panelShipTo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel25)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.numInvoiceNo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadSpinEditor2)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblInvoiceNo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadTextBox8)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.dtInvoiceDate)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel18)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblInvoiceDate)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel24)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.dtETDFEAP)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel19)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblETDFEAP)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel23)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblATDFEAP)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel20)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.dtETDManila)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadTextBox6)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.dtATDFEAP)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblETDManila)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblATDManila)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.dtATDManila)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblATACustomer)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.dtATACustomer)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblDRNo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblPONo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.txtDRNo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.txtPONo)
        Me.RadCollapsiblePanel1.PanelContainer.Margin = New System.Windows.Forms.Padding(21)
        Me.RadCollapsiblePanel1.PanelContainer.Size = New System.Drawing.Size(430, 1185)
        Me.RadCollapsiblePanel1.Size = New System.Drawing.Size(455, 1187)
        Me.RadCollapsiblePanel1.TabIndex = 31
        '
        'RadDropDownList1
        '
        Me.RadDropDownList1.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        RadListDataItem1.Text = "SRC"
        RadListDataItem2.Text = "BSS"
        RadListDataItem3.Text = "Warehousing"
        RadListDataItem4.Text = "FFC Manufacturing"
        RadListDataItem5.Text = "Other Activity"
        Me.RadDropDownList1.Items.Add(RadListDataItem1)
        Me.RadDropDownList1.Items.Add(RadListDataItem2)
        Me.RadDropDownList1.Items.Add(RadListDataItem3)
        Me.RadDropDownList1.Items.Add(RadListDataItem4)
        Me.RadDropDownList1.Items.Add(RadListDataItem5)
        Me.RadDropDownList1.Location = New System.Drawing.Point(117, 516)
        Me.RadDropDownList1.Name = "RadDropDownList1"
        Me.RadDropDownList1.Size = New System.Drawing.Size(253, 24)
        Me.RadDropDownList1.TabIndex = 36
        '
        'RadLabel10
        '
        Me.RadLabel10.Location = New System.Drawing.Point(68, 519)
        Me.RadLabel10.Name = "RadLabel10"
        Me.RadLabel10.Size = New System.Drawing.Size(45, 18)
        Me.RadLabel10.TabIndex = 35
        Me.RadLabel10.Text = "Activity:"
        '
        'chkSoldTo
        '
        Me.chkSoldTo.Location = New System.Drawing.Point(8, 322)
        Me.chkSoldTo.Name = "chkSoldTo"
        Me.chkSoldTo.Size = New System.Drawing.Size(71, 18)
        Me.chkSoldTo.TabIndex = 34
        Me.chkSoldTo.Text = "SOLD TO:"
        '
        'chkShipTo
        '
        Me.chkShipTo.Location = New System.Drawing.Point(8, 120)
        Me.chkShipTo.Name = "chkShipTo"
        Me.chkShipTo.Size = New System.Drawing.Size(136, 18)
        Me.chkShipTo.TabIndex = 32
        Me.chkShipTo.Text = "SHIP TO / DELIVER TO:"
        '
        'RadLabel2
        '
        Me.RadLabel2.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel2.Location = New System.Drawing.Point(45, 43)
        Me.RadLabel2.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(67, 18)
        Me.RadLabel2.TabIndex = 31
        Me.RadLabel2.Text = "Packing List:"
        '
        'RadMultiColumnComboBox1
        '
        '
        'RadMultiColumnComboBox1.NestedRadGridView
        '
        Me.RadMultiColumnComboBox1.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.RadMultiColumnComboBox1.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadMultiColumnComboBox1.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.RadMultiColumnComboBox1.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.RadMultiColumnComboBox1.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.RadMultiColumnComboBox1.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.RadMultiColumnComboBox1.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.RadMultiColumnComboBox1.EditorControl.MasterTemplate.EnableGrouping = False
        Me.RadMultiColumnComboBox1.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.RadMultiColumnComboBox1.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition8
        Me.RadMultiColumnComboBox1.EditorControl.Name = "NestedRadGridView"
        Me.RadMultiColumnComboBox1.EditorControl.ReadOnly = True
        Me.RadMultiColumnComboBox1.EditorControl.ShowGroupPanel = False
        Me.RadMultiColumnComboBox1.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.RadMultiColumnComboBox1.EditorControl.TabIndex = 0
        Me.RadMultiColumnComboBox1.Location = New System.Drawing.Point(116, 40)
        Me.RadMultiColumnComboBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.RadMultiColumnComboBox1.Name = "RadMultiColumnComboBox1"
        Me.RadMultiColumnComboBox1.Size = New System.Drawing.Size(273, 24)
        Me.RadMultiColumnComboBox1.TabIndex = 30
        Me.RadMultiColumnComboBox1.TabStop = False
        '
        'lblLabel
        '
        Me.lblLabel.BackColor = System.Drawing.Color.Transparent
        Me.lblLabel.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblLabel.Location = New System.Drawing.Point(4, 6)
        Me.lblLabel.Margin = New System.Windows.Forms.Padding(4)
        Me.lblLabel.Name = "lblLabel"
        Me.lblLabel.Size = New System.Drawing.Size(94, 33)
        Me.lblLabel.TabIndex = 29
        Me.lblLabel.Text = "Add PO:"
        '
        'panelShipTo
        '
        Me.panelShipTo.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.panelShipTo.Controls.Add(Me.txtFaxNo1)
        Me.panelShipTo.Controls.Add(Me.RadLabel16)
        Me.panelShipTo.Controls.Add(Me.txtTelNo1)
        Me.panelShipTo.Controls.Add(Me.RadLabel15)
        Me.panelShipTo.Controls.Add(Me.txtAddress1)
        Me.panelShipTo.Controls.Add(Me.RadLabel14)
        Me.panelShipTo.Controls.Add(Me.txtDept1)
        Me.panelShipTo.Controls.Add(Me.RadLabel13)
        Me.panelShipTo.Controls.Add(Me.RadLabel12)
        Me.panelShipTo.Controls.Add(Me.mcbPIC1)
        Me.panelShipTo.Controls.Add(Me.txtCompName1)
        Me.panelShipTo.Controls.Add(Me.RadLabel11)
        Me.panelShipTo.Enabled = False
        Me.panelShipTo.HeaderMargin = New System.Windows.Forms.Padding(2)
        Me.panelShipTo.HeaderText = ""
        Me.panelShipTo.Location = New System.Drawing.Point(8, 145)
        Me.panelShipTo.Margin = New System.Windows.Forms.Padding(4)
        Me.panelShipTo.Name = "panelShipTo"
        Me.panelShipTo.Padding = New System.Windows.Forms.Padding(3, 27, 3, 3)
        Me.panelShipTo.Size = New System.Drawing.Size(381, 162)
        Me.panelShipTo.TabIndex = 10
        '
        'txtFaxNo1
        '
        Me.txtFaxNo1.Location = New System.Drawing.Point(109, 135)
        Me.txtFaxNo1.Margin = New System.Windows.Forms.Padding(4)
        Me.txtFaxNo1.Name = "txtFaxNo1"
        Me.txtFaxNo1.ReadOnly = True
        Me.txtFaxNo1.Size = New System.Drawing.Size(253, 24)
        Me.txtFaxNo1.TabIndex = 5
        '
        'RadLabel16
        '
        Me.RadLabel16.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel16.Location = New System.Drawing.Point(57, 139)
        Me.RadLabel16.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel16.Name = "RadLabel16"
        Me.RadLabel16.Size = New System.Drawing.Size(46, 18)
        Me.RadLabel16.TabIndex = 19
        Me.RadLabel16.Text = "Fax No.:"
        '
        'txtTelNo1
        '
        Me.txtTelNo1.Location = New System.Drawing.Point(109, 109)
        Me.txtTelNo1.Margin = New System.Windows.Forms.Padding(4)
        Me.txtTelNo1.Name = "txtTelNo1"
        Me.txtTelNo1.ReadOnly = True
        Me.txtTelNo1.Size = New System.Drawing.Size(253, 24)
        Me.txtTelNo1.TabIndex = 4
        '
        'RadLabel15
        '
        Me.RadLabel15.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel15.Location = New System.Drawing.Point(59, 113)
        Me.RadLabel15.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel15.Name = "RadLabel15"
        Me.RadLabel15.Size = New System.Drawing.Size(44, 18)
        Me.RadLabel15.TabIndex = 17
        Me.RadLabel15.Text = "Tel No.:"
        '
        'txtAddress1
        '
        Me.txtAddress1.Location = New System.Drawing.Point(109, 83)
        Me.txtAddress1.Margin = New System.Windows.Forms.Padding(4)
        Me.txtAddress1.Name = "txtAddress1"
        Me.txtAddress1.ReadOnly = True
        Me.txtAddress1.Size = New System.Drawing.Size(253, 24)
        Me.txtAddress1.TabIndex = 3
        '
        'RadLabel14
        '
        Me.RadLabel14.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel14.Location = New System.Drawing.Point(55, 87)
        Me.RadLabel14.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel14.Name = "RadLabel14"
        Me.RadLabel14.Size = New System.Drawing.Size(49, 18)
        Me.RadLabel14.TabIndex = 15
        Me.RadLabel14.Text = "Address:"
        '
        'txtDept1
        '
        Me.txtDept1.Location = New System.Drawing.Point(109, 57)
        Me.txtDept1.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDept1.Name = "txtDept1"
        Me.txtDept1.ReadOnly = True
        Me.txtDept1.Size = New System.Drawing.Size(253, 24)
        Me.txtDept1.TabIndex = 2
        '
        'RadLabel13
        '
        Me.RadLabel13.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel13.Location = New System.Drawing.Point(34, 61)
        Me.RadLabel13.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel13.Name = "RadLabel13"
        Me.RadLabel13.Size = New System.Drawing.Size(69, 18)
        Me.RadLabel13.TabIndex = 13
        Me.RadLabel13.Text = "Department:"
        '
        'RadLabel12
        '
        Me.RadLabel12.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel12.Location = New System.Drawing.Point(78, 35)
        Me.RadLabel12.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel12.Name = "RadLabel12"
        Me.RadLabel12.Size = New System.Drawing.Size(25, 18)
        Me.RadLabel12.TabIndex = 11
        Me.RadLabel12.Text = "PIC:"
        '
        'mcbPIC1
        '
        '
        'mcbPIC1.NestedRadGridView
        '
        Me.mcbPIC1.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbPIC1.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbPIC1.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbPIC1.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbPIC1.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbPIC1.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbPIC1.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbPIC1.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbPIC1.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbPIC1.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition9
        Me.mcbPIC1.EditorControl.Name = "NestedRadGridView"
        Me.mcbPIC1.EditorControl.ReadOnly = True
        Me.mcbPIC1.EditorControl.ShowGroupPanel = False
        Me.mcbPIC1.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbPIC1.EditorControl.TabIndex = 0
        Me.mcbPIC1.Location = New System.Drawing.Point(109, 31)
        Me.mcbPIC1.Margin = New System.Windows.Forms.Padding(4)
        Me.mcbPIC1.Name = "mcbPIC1"
        Me.mcbPIC1.Size = New System.Drawing.Size(254, 24)
        Me.mcbPIC1.TabIndex = 1
        Me.mcbPIC1.TabStop = False
        '
        'txtCompName1
        '
        Me.txtCompName1.Location = New System.Drawing.Point(109, 5)
        Me.txtCompName1.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCompName1.Name = "txtCompName1"
        Me.txtCompName1.Size = New System.Drawing.Size(253, 24)
        Me.txtCompName1.TabIndex = 0
        '
        'RadLabel11
        '
        Me.RadLabel11.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel11.Location = New System.Drawing.Point(15, 9)
        Me.RadLabel11.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel11.Name = "RadLabel11"
        Me.RadLabel11.Size = New System.Drawing.Size(89, 18)
        Me.RadLabel11.TabIndex = 4
        Me.RadLabel11.Text = "Company Name:"
        '
        'RadMultiColumnComboBox3
        '
        '
        'RadMultiColumnComboBox3.NestedRadGridView
        '
        Me.RadMultiColumnComboBox3.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.RadMultiColumnComboBox3.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadMultiColumnComboBox3.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.RadMultiColumnComboBox3.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.RadMultiColumnComboBox3.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.RadMultiColumnComboBox3.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.RadMultiColumnComboBox3.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.RadMultiColumnComboBox3.EditorControl.MasterTemplate.EnableGrouping = False
        Me.RadMultiColumnComboBox3.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.RadMultiColumnComboBox3.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition6
        Me.RadMultiColumnComboBox3.EditorControl.Name = "NestedRadGridView"
        Me.RadMultiColumnComboBox3.EditorControl.ReadOnly = True
        Me.RadMultiColumnComboBox3.EditorControl.ShowGroupPanel = False
        Me.RadMultiColumnComboBox3.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.RadMultiColumnComboBox3.EditorControl.TabIndex = 0
        Me.RadMultiColumnComboBox3.Location = New System.Drawing.Point(118, 930)
        Me.RadMultiColumnComboBox3.Name = "RadMultiColumnComboBox3"
        Me.RadMultiColumnComboBox3.Size = New System.Drawing.Size(252, 24)
        Me.RadMultiColumnComboBox3.TabIndex = 59
        Me.RadMultiColumnComboBox3.TabStop = False
        '
        'RadDropDownList2
        '
        Me.RadDropDownList2.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        RadListDataItem6.Text = "PC"
        RadListDataItem7.Text = "KG"
        RadListDataItem8.Text = "M"
        Me.RadDropDownList2.Items.Add(RadListDataItem6)
        Me.RadDropDownList2.Items.Add(RadListDataItem7)
        Me.RadDropDownList2.Items.Add(RadListDataItem8)
        Me.RadDropDownList2.Location = New System.Drawing.Point(118, 956)
        Me.RadDropDownList2.Name = "RadDropDownList2"
        Me.RadDropDownList2.Size = New System.Drawing.Size(252, 24)
        Me.RadDropDownList2.TabIndex = 60
        '
        'RadDropDownList3
        '
        Me.RadDropDownList3.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        RadListDataItem10.Text = "AIRFREIGHT"
        RadListDataItem11.Text = "SEAFREIGHT"
        Me.RadDropDownList3.Items.Add(RadListDataItem9)
        Me.RadDropDownList3.Items.Add(RadListDataItem10)
        Me.RadDropDownList3.Items.Add(RadListDataItem11)
        Me.RadDropDownList3.Location = New System.Drawing.Point(118, 852)
        Me.RadDropDownList3.Name = "RadDropDownList3"
        Me.RadDropDownList3.Size = New System.Drawing.Size(252, 24)
        Me.RadDropDownList3.TabIndex = 56
        '
        'RadDropDownList4
        '
        Me.RadDropDownList4.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        RadListDataItem12.Text = "PHP"
        RadListDataItem13.Text = "JPY"
        RadListDataItem14.Text = "USD"
        Me.RadDropDownList4.Items.Add(RadListDataItem12)
        Me.RadDropDownList4.Items.Add(RadListDataItem13)
        Me.RadDropDownList4.Items.Add(RadListDataItem14)
        Me.RadDropDownList4.Location = New System.Drawing.Point(118, 774)
        Me.RadDropDownList4.Name = "RadDropDownList4"
        Me.RadDropDownList4.Size = New System.Drawing.Size(252, 24)
        Me.RadDropDownList4.TabIndex = 53
        '
        'RadLabel17
        '
        Me.RadLabel17.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel17.Location = New System.Drawing.Point(61, 777)
        Me.RadLabel17.Name = "RadLabel17"
        Me.RadLabel17.Size = New System.Drawing.Size(53, 18)
        Me.RadLabel17.TabIndex = 47
        Me.RadLabel17.Text = "Currency:"
        '
        'RadSpinEditor1
        '
        Me.RadSpinEditor1.DecimalPlaces = 4
        Me.RadSpinEditor1.Location = New System.Drawing.Point(118, 826)
        Me.RadSpinEditor1.Maximum = New Decimal(New Integer() {1215752191, 23, 0, 0})
        Me.RadSpinEditor1.Name = "RadSpinEditor1"
        Me.RadSpinEditor1.ShowUpDownButtons = False
        Me.RadSpinEditor1.Size = New System.Drawing.Size(252, 24)
        Me.RadSpinEditor1.TabIndex = 55
        Me.RadSpinEditor1.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        '
        'RadSpinEditor2
        '
        Me.RadSpinEditor2.DecimalPlaces = 4
        Me.RadSpinEditor2.Location = New System.Drawing.Point(118, 800)
        Me.RadSpinEditor2.Maximum = New Decimal(New Integer() {1215752191, 23, 0, 0})
        Me.RadSpinEditor2.Name = "RadSpinEditor2"
        Me.RadSpinEditor2.ShowUpDownButtons = False
        Me.RadSpinEditor2.Size = New System.Drawing.Size(252, 24)
        Me.RadSpinEditor2.TabIndex = 54
        Me.RadSpinEditor2.TextAlignment = System.Windows.Forms.HorizontalAlignment.Right
        '
        'RadLabel18
        '
        Me.RadLabel18.Location = New System.Drawing.Point(19, 934)
        Me.RadLabel18.Name = "RadLabel18"
        Me.RadLabel18.Size = New System.Drawing.Size(96, 18)
        Me.RadLabel18.TabIndex = 48
        Me.RadLabel18.Text = "Freight Condition:"
        '
        'RadLabel19
        '
        Me.RadLabel19.Location = New System.Drawing.Point(45, 829)
        Me.RadLabel19.Name = "RadLabel19"
        Me.RadLabel19.Size = New System.Drawing.Size(68, 18)
        Me.RadLabel19.TabIndex = 45
        Me.RadLabel19.Text = "Forex (USD):"
        '
        'RadLabel20
        '
        Me.RadLabel20.Location = New System.Drawing.Point(52, 803)
        Me.RadLabel20.Name = "RadLabel20"
        Me.RadLabel20.Size = New System.Drawing.Size(62, 18)
        Me.RadLabel20.TabIndex = 37
        Me.RadLabel20.Text = "Forex (JPY):"
        '
        'RadTextBox6
        '
        Me.RadTextBox6.Location = New System.Drawing.Point(118, 748)
        Me.RadTextBox6.Multiline = True
        Me.RadTextBox6.Name = "RadTextBox6"
        '
        '
        '
        Me.RadTextBox6.RootElement.StretchVertically = True
        Me.RadTextBox6.Size = New System.Drawing.Size(252, 24)
        Me.RadTextBox6.TabIndex = 52
        '
        'RadTextBox7
        '
        Me.RadTextBox7.Location = New System.Drawing.Point(118, 723)
        Me.RadTextBox7.Multiline = True
        Me.RadTextBox7.Name = "RadTextBox7"
        '
        '
        '
        Me.RadTextBox7.RootElement.StretchVertically = True
        Me.RadTextBox7.Size = New System.Drawing.Size(252, 24)
        Me.RadTextBox7.TabIndex = 49
        '
        'RadLabel23
        '
        Me.RadLabel23.Location = New System.Drawing.Point(75, 751)
        Me.RadLabel23.Name = "RadLabel23"
        Me.RadLabel23.Size = New System.Drawing.Size(39, 18)
        Me.RadLabel23.TabIndex = 42
        Me.RadLabel23.Text = "Terms:"
        '
        'RadLabel24
        '
        Me.RadLabel24.Location = New System.Drawing.Point(71, 726)
        Me.RadLabel24.Name = "RadLabel24"
        Me.RadLabel24.Size = New System.Drawing.Size(43, 18)
        Me.RadLabel24.TabIndex = 41
        Me.RadLabel24.Text = "PC No.:"
        '
        'RadTextBox8
        '
        Me.RadTextBox8.Location = New System.Drawing.Point(118, 904)
        Me.RadTextBox8.Name = "RadTextBox8"
        Me.RadTextBox8.Size = New System.Drawing.Size(252, 24)
        Me.RadTextBox8.TabIndex = 58
        '
        'RadLabel25
        '
        Me.RadLabel25.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel25.Location = New System.Drawing.Point(41, 958)
        Me.RadLabel25.Name = "RadLabel25"
        Me.RadLabel25.Size = New System.Drawing.Size(74, 18)
        Me.RadLabel25.TabIndex = 40
        Me.RadLabel25.Text = "Invoice UOM:"
        '
        'RadLabel26
        '
        Me.RadLabel26.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel26.Location = New System.Drawing.Point(37, 906)
        Me.RadLabel26.Name = "RadLabel26"
        Me.RadLabel26.Size = New System.Drawing.Size(77, 18)
        Me.RadLabel26.TabIndex = 39
        Me.RadLabel26.Text = "Freight Terms:"
        '
        'RadLabel27
        '
        Me.RadLabel27.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel27.Location = New System.Drawing.Point(65, 854)
        Me.RadLabel27.Name = "RadLabel27"
        Me.RadLabel27.Size = New System.Drawing.Size(49, 18)
        Me.RadLabel27.TabIndex = 38
        Me.RadLabel27.Text = "Ship Via:"
        '
        'RadDateTimePicker1
        '
        Me.RadDateTimePicker1.CalendarSize = New System.Drawing.Size(290, 320)
        Me.RadDateTimePicker1.CustomFormat = "MMM dd, yyyy"
        Me.RadDateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.RadDateTimePicker1.Location = New System.Drawing.Point(118, 878)
        Me.RadDateTimePicker1.Name = "RadDateTimePicker1"
        Me.RadDateTimePicker1.Size = New System.Drawing.Size(252, 24)
        Me.RadDateTimePicker1.TabIndex = 57
        Me.RadDateTimePicker1.TabStop = False
        Me.RadDateTimePicker1.Text = "Aug 25, 2020"
        Me.RadDateTimePicker1.Value = New Date(2020, 8, 25, 10, 11, 53, 631)
        '
        'RadLabel28
        '
        Me.RadLabel28.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel28.Location = New System.Drawing.Point(5, 880)
        Me.RadLabel28.Name = "RadLabel28"
        Me.RadLabel28.Size = New System.Drawing.Size(109, 18)
        Me.RadLabel28.TabIndex = 46
        Me.RadLabel28.Text = "Sailing On Or About:"
        '
        'panelSoldTo
        '
        Me.panelSoldTo.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.panelSoldTo.Controls.Add(Me.RadTextBox1)
        Me.panelSoldTo.Controls.Add(Me.RadLabel1)
        Me.panelSoldTo.Controls.Add(Me.RadTextBox2)
        Me.panelSoldTo.Controls.Add(Me.RadLabel3)
        Me.panelSoldTo.Controls.Add(Me.RadTextBox3)
        Me.panelSoldTo.Controls.Add(Me.RadLabel4)
        Me.panelSoldTo.Controls.Add(Me.RadTextBox4)
        Me.panelSoldTo.Controls.Add(Me.RadLabel6)
        Me.panelSoldTo.Controls.Add(Me.RadLabel7)
        Me.panelSoldTo.Controls.Add(Me.RadMultiColumnComboBox2)
        Me.panelSoldTo.Controls.Add(Me.RadTextBox5)
        Me.panelSoldTo.Controls.Add(Me.RadLabel8)
        Me.panelSoldTo.Enabled = False
        Me.panelSoldTo.HeaderMargin = New System.Windows.Forms.Padding(2)
        Me.panelSoldTo.HeaderText = ""
        Me.panelSoldTo.Location = New System.Drawing.Point(8, 347)
        Me.panelSoldTo.Margin = New System.Windows.Forms.Padding(4)
        Me.panelSoldTo.Name = "panelSoldTo"
        Me.panelSoldTo.Padding = New System.Windows.Forms.Padding(3, 27, 3, 3)
        Me.panelSoldTo.Size = New System.Drawing.Size(381, 162)
        Me.panelSoldTo.TabIndex = 37
        '
        'RadTextBox1
        '
        Me.RadTextBox1.Location = New System.Drawing.Point(109, 135)
        Me.RadTextBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.RadTextBox1.Name = "RadTextBox1"
        Me.RadTextBox1.ReadOnly = True
        Me.RadTextBox1.Size = New System.Drawing.Size(253, 24)
        Me.RadTextBox1.TabIndex = 5
        '
        'RadLabel1
        '
        Me.RadLabel1.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel1.Location = New System.Drawing.Point(58, 139)
        Me.RadLabel1.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(46, 18)
        Me.RadLabel1.TabIndex = 19
        Me.RadLabel1.Text = "Fax No.:"
        '
        'RadTextBox2
        '
        Me.RadTextBox2.Location = New System.Drawing.Point(109, 109)
        Me.RadTextBox2.Margin = New System.Windows.Forms.Padding(4)
        Me.RadTextBox2.Name = "RadTextBox2"
        Me.RadTextBox2.ReadOnly = True
        Me.RadTextBox2.Size = New System.Drawing.Size(253, 24)
        Me.RadTextBox2.TabIndex = 4
        '
        'RadLabel3
        '
        Me.RadLabel3.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel3.Location = New System.Drawing.Point(60, 113)
        Me.RadLabel3.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(44, 18)
        Me.RadLabel3.TabIndex = 17
        Me.RadLabel3.Text = "Tel No.:"
        '
        'RadTextBox3
        '
        Me.RadTextBox3.Location = New System.Drawing.Point(109, 83)
        Me.RadTextBox3.Margin = New System.Windows.Forms.Padding(4)
        Me.RadTextBox3.Name = "RadTextBox3"
        Me.RadTextBox3.ReadOnly = True
        Me.RadTextBox3.Size = New System.Drawing.Size(253, 24)
        Me.RadTextBox3.TabIndex = 3
        '
        'RadLabel4
        '
        Me.RadLabel4.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel4.Location = New System.Drawing.Point(56, 87)
        Me.RadLabel4.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(49, 18)
        Me.RadLabel4.TabIndex = 15
        Me.RadLabel4.Text = "Address:"
        '
        'RadTextBox4
        '
        Me.RadTextBox4.Location = New System.Drawing.Point(109, 57)
        Me.RadTextBox4.Margin = New System.Windows.Forms.Padding(4)
        Me.RadTextBox4.Name = "RadTextBox4"
        Me.RadTextBox4.ReadOnly = True
        Me.RadTextBox4.Size = New System.Drawing.Size(253, 24)
        Me.RadTextBox4.TabIndex = 2
        '
        'RadLabel6
        '
        Me.RadLabel6.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel6.Location = New System.Drawing.Point(35, 61)
        Me.RadLabel6.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(69, 18)
        Me.RadLabel6.TabIndex = 13
        Me.RadLabel6.Text = "Department:"
        '
        'RadLabel7
        '
        Me.RadLabel7.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel7.Location = New System.Drawing.Point(79, 35)
        Me.RadLabel7.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(25, 18)
        Me.RadLabel7.TabIndex = 11
        Me.RadLabel7.Text = "PIC:"
        '
        'RadMultiColumnComboBox2
        '
        '
        'RadMultiColumnComboBox2.NestedRadGridView
        '
        Me.RadMultiColumnComboBox2.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.RadMultiColumnComboBox2.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadMultiColumnComboBox2.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.RadMultiColumnComboBox2.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.RadMultiColumnComboBox2.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.RadMultiColumnComboBox2.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.RadMultiColumnComboBox2.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.RadMultiColumnComboBox2.EditorControl.MasterTemplate.EnableGrouping = False
        Me.RadMultiColumnComboBox2.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.RadMultiColumnComboBox2.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition7
        Me.RadMultiColumnComboBox2.EditorControl.Name = "NestedRadGridView"
        Me.RadMultiColumnComboBox2.EditorControl.ReadOnly = True
        Me.RadMultiColumnComboBox2.EditorControl.ShowGroupPanel = False
        Me.RadMultiColumnComboBox2.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.RadMultiColumnComboBox2.EditorControl.TabIndex = 0
        Me.RadMultiColumnComboBox2.Location = New System.Drawing.Point(109, 31)
        Me.RadMultiColumnComboBox2.Margin = New System.Windows.Forms.Padding(4)
        Me.RadMultiColumnComboBox2.Name = "RadMultiColumnComboBox2"
        Me.RadMultiColumnComboBox2.Size = New System.Drawing.Size(254, 24)
        Me.RadMultiColumnComboBox2.TabIndex = 1
        Me.RadMultiColumnComboBox2.TabStop = False
        '
        'RadTextBox5
        '
        Me.RadTextBox5.Location = New System.Drawing.Point(109, 5)
        Me.RadTextBox5.Margin = New System.Windows.Forms.Padding(4)
        Me.RadTextBox5.Name = "RadTextBox5"
        Me.RadTextBox5.Size = New System.Drawing.Size(253, 24)
        Me.RadTextBox5.TabIndex = 0
        '
        'RadLabel8
        '
        Me.RadLabel8.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel8.Location = New System.Drawing.Point(16, 9)
        Me.RadLabel8.Margin = New System.Windows.Forms.Padding(4)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(89, 18)
        Me.RadLabel8.TabIndex = 4
        Me.RadLabel8.Text = "Company Name:"
        '
        'FrmCreateInvoice
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1567, 1187)
        Me.Controls.Add(Me.RadCollapsiblePanel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmCreateInvoice"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Create Invoice"
        CType(Me.mcbBIRReference.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbBIRReference.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbBIRReference, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbApprovedBy.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbApprovedBy.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbApprovedBy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbNotedBy.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbNotedBy.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbNotedBy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbCheckedBy.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbCheckedBy.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbCheckedBy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPreparedBy.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPreparedBy.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPreparedBy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblApprovedBy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblNotedBy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblCheckedBy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPreparedBy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtNoOfPackages, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblNoOfPackages, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbATACustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbATDManila, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbATDFEAP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbETDManila, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbETDFEAP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPONo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDRNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPONo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblDRNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtATACustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblATACustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtATDManila, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblATDManila, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblETDManila, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtATDFEAP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtETDManila, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtInvoiceDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtETDFEAP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblInvoiceDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblATDFEAP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblETDFEAP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numInvoiceNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblInvoiceNo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadCollapsiblePanel1.PanelContainer.ResumeLayout(False)
        Me.RadCollapsiblePanel1.PanelContainer.PerformLayout()
        CType(Me.RadCollapsiblePanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadCollapsiblePanel1.ResumeLayout(False)
        CType(Me.RadDropDownList1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkSoldTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkShipTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMultiColumnComboBox1.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMultiColumnComboBox1.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMultiColumnComboBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.panelShipTo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelShipTo.ResumeLayout(False)
        Me.panelShipTo.PerformLayout()
        CType(Me.txtFaxNo1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel16, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTelNo1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtAddress1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDept1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPIC1.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPIC1.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPIC1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCompName1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMultiColumnComboBox3.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMultiColumnComboBox3.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMultiColumnComboBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadDropDownList2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadDropDownList3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadDropDownList4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel17, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadSpinEditor1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadSpinEditor2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel18, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel19, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel20, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadTextBox6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadTextBox7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel23, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel24, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadTextBox8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel25, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel26, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel27, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadDateTimePicker1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel28, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.panelSoldTo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelSoldTo.ResumeLayout(False)
        Me.panelSoldTo.PerformLayout()
        CType(Me.RadTextBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadTextBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadTextBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadTextBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMultiColumnComboBox2.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMultiColumnComboBox2.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadMultiColumnComboBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadTextBox5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtPONo As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtDRNo As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents lblPONo As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblInvoiceNo As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblDRNo As Telerik.WinControls.UI.RadLabel
    Friend WithEvents dtATACustomer As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents lblATACustomer As Telerik.WinControls.UI.RadLabel
    Friend WithEvents dtATDManila As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents lblATDManila As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblETDManila As Telerik.WinControls.UI.RadLabel
    Friend WithEvents dtATDFEAP As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents dtETDManila As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents dtETDFEAP As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents lblATDFEAP As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblETDFEAP As Telerik.WinControls.UI.RadLabel
    Friend WithEvents numInvoiceNo As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents dtInvoiceDate As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents lblInvoiceDate As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtNoOfPackages As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents lblNoOfPackages As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbBIRReference As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbApprovedBy As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbNotedBy As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbCheckedBy As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents mcbPreparedBy As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblApprovedBy As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblNotedBy As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblCheckedBy As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblPreparedBy As Telerik.WinControls.UI.RadLabel
    Friend WithEvents cbATACustomer As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents cbATDManila As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents cbATDFEAP As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents cbETDManila As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents cbETDFEAP As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents RadCollapsiblePanel1 As Telerik.WinControls.UI.RadCollapsiblePanel
    Friend WithEvents lblLabel As Telerik.WinControls.UI.RadLabel
    Friend WithEvents panelShipTo As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents txtFaxNo1 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel16 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtTelNo1 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel15 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtAddress1 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel14 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtDept1 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel13 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel12 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbPIC1 As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents txtCompName1 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel11 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadMultiColumnComboBox1 As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents chkShipTo As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents chkSoldTo As Telerik.WinControls.UI.RadCheckBox
    Friend WithEvents RadDropDownList1 As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadLabel10 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadMultiColumnComboBox3 As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadDropDownList2 As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadDropDownList3 As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadDropDownList4 As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadLabel17 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadSpinEditor1 As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadSpinEditor2 As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel18 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel19 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel20 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadTextBox6 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadTextBox7 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel23 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel24 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadTextBox8 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel25 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel26 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel27 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadDateTimePicker1 As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents RadLabel28 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents panelSoldTo As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents RadTextBox1 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadTextBox2 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadTextBox3 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadTextBox4 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadMultiColumnComboBox2 As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadTextBox5 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
End Class

