<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSalesInvoiceReportSelector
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
        Dim RadListDataItem1 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem2 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem3 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem4 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem5 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem6 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem7 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem8 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem9 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem10 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem11 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem12 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem13 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem14 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem15 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem16 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem17 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem18 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem19 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem20 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem21 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem22 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSalesInvoiceReportSelector))
        Me.panel = New Telerik.WinControls.UI.RadPanel()
        Me.adsa = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.lblDateFrom = New Telerik.WinControls.UI.RadLabel()
        Me.dtDateTo = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.btnGenerate = New Telerik.WinControls.UI.RadButton()
        Me.dtDateFrom = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.btnGenerateSales = New Telerik.WinControls.UI.RadButton()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.ddCustomer = New Telerik.WinControls.UI.RadDropDownList()
        Me.ddYear = New Telerik.WinControls.UI.RadDropDownList()
        Me.ddMonth = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        CType(Me.panel, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panel.SuspendLayout()
        Me.adsa.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.lblDateFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtDateTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnGenerate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtDateFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        CType(Me.btnGenerateSales, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddYear, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddMonth, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'panel
        '
        Me.panel.BackColor = System.Drawing.Color.Silver
        Me.panel.Controls.Add(Me.adsa)
        Me.panel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panel.Location = New System.Drawing.Point(0, 0)
        Me.panel.Name = "panel"
        Me.panel.Size = New System.Drawing.Size(252, 119)
        Me.panel.TabIndex = 1
        Me.panel.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        CType(Me.panel.GetChildAt(0).GetChildAt(1), Telerik.WinControls.Primitives.BorderPrimitive).Visibility = Telerik.WinControls.ElementVisibility.Hidden
        '
        'adsa
        '
        Me.adsa.Controls.Add(Me.TabPage1)
        Me.adsa.Controls.Add(Me.TabPage2)
        Me.adsa.Dock = System.Windows.Forms.DockStyle.Fill
        Me.adsa.Location = New System.Drawing.Point(0, 0)
        Me.adsa.Name = "adsa"
        Me.adsa.SelectedIndex = 0
        Me.adsa.Size = New System.Drawing.Size(252, 119)
        Me.adsa.TabIndex = 6
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.lblDateFrom)
        Me.TabPage1.Controls.Add(Me.dtDateTo)
        Me.TabPage1.Controls.Add(Me.btnGenerate)
        Me.TabPage1.Controls.Add(Me.dtDateFrom)
        Me.TabPage1.Controls.Add(Me.RadLabel1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(244, 93)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Sales Invoice"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'lblDateFrom
        '
        Me.lblDateFrom.BackColor = System.Drawing.Color.Transparent
        Me.lblDateFrom.Location = New System.Drawing.Point(6, 6)
        Me.lblDateFrom.Name = "lblDateFrom"
        Me.lblDateFrom.Size = New System.Drawing.Size(59, 18)
        Me.lblDateFrom.TabIndex = 0
        Me.lblDateFrom.Text = "Date From"
        '
        'dtDateTo
        '
        Me.dtDateTo.CustomFormat = "MMM dd, yyyy"
        Me.dtDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtDateTo.Location = New System.Drawing.Point(71, 30)
        Me.dtDateTo.Name = "dtDateTo"
        Me.dtDateTo.Size = New System.Drawing.Size(150, 20)
        Me.dtDateTo.TabIndex = 4
        Me.dtDateTo.TabStop = False
        Me.dtDateTo.Text = "Jan 20, 2022"
        Me.dtDateTo.Value = New Date(2022, 1, 20, 17, 17, 27, 205)
        '
        'btnGenerate
        '
        Me.btnGenerate.Location = New System.Drawing.Point(71, 57)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(110, 24)
        Me.btnGenerate.TabIndex = 5
        Me.btnGenerate.Text = "Generate"
        '
        'dtDateFrom
        '
        Me.dtDateFrom.CustomFormat = "MMM dd, yyyy"
        Me.dtDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtDateFrom.Location = New System.Drawing.Point(71, 4)
        Me.dtDateFrom.Name = "dtDateFrom"
        Me.dtDateFrom.Size = New System.Drawing.Size(150, 20)
        Me.dtDateFrom.TabIndex = 3
        Me.dtDateFrom.TabStop = False
        Me.dtDateFrom.Text = "Jan 20, 2022"
        Me.dtDateFrom.Value = New Date(2022, 1, 20, 17, 17, 27, 205)
        '
        'RadLabel1
        '
        Me.RadLabel1.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel1.Location = New System.Drawing.Point(20, 32)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(45, 18)
        Me.RadLabel1.TabIndex = 0
        Me.RadLabel1.Text = "Date To"
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.btnGenerateSales)
        Me.TabPage2.Controls.Add(Me.RadLabel3)
        Me.TabPage2.Controls.Add(Me.ddCustomer)
        Me.TabPage2.Controls.Add(Me.ddYear)
        Me.TabPage2.Controls.Add(Me.ddMonth)
        Me.TabPage2.Controls.Add(Me.RadLabel2)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(244, 93)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Sales Report"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'btnGenerateSales
        '
        Me.btnGenerateSales.Location = New System.Drawing.Point(71, 58)
        Me.btnGenerateSales.Name = "btnGenerateSales"
        Me.btnGenerateSales.Size = New System.Drawing.Size(110, 24)
        Me.btnGenerateSales.TabIndex = 6
        Me.btnGenerateSales.Text = "Generate"
        '
        'RadLabel3
        '
        Me.RadLabel3.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel3.Location = New System.Drawing.Point(8, 6)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(57, 18)
        Me.RadLabel3.TabIndex = 5
        Me.RadLabel3.Text = "Customer:"
        '
        'ddCustomer
        '
        Me.ddCustomer.DropDownAnimationEnabled = True
        Me.ddCustomer.Location = New System.Drawing.Point(71, 6)
        Me.ddCustomer.Name = "ddCustomer"
        Me.ddCustomer.Size = New System.Drawing.Size(165, 20)
        Me.ddCustomer.TabIndex = 4
        '
        'ddYear
        '
        Me.ddYear.DropDownAnimationEnabled = True
        RadListDataItem1.Text = "-- Year --"
        RadListDataItem2.Text = "2019"
        RadListDataItem3.Text = "2020"
        RadListDataItem4.Text = "2021"
        RadListDataItem5.Text = "2022"
        RadListDataItem6.Text = "2023"
        RadListDataItem7.Text = "2024"
        RadListDataItem8.Text = "2025"
        RadListDataItem9.Text = "2026"
        Me.ddYear.Items.Add(RadListDataItem1)
        Me.ddYear.Items.Add(RadListDataItem2)
        Me.ddYear.Items.Add(RadListDataItem3)
        Me.ddYear.Items.Add(RadListDataItem4)
        Me.ddYear.Items.Add(RadListDataItem5)
        Me.ddYear.Items.Add(RadListDataItem6)
        Me.ddYear.Items.Add(RadListDataItem7)
        Me.ddYear.Items.Add(RadListDataItem8)
        Me.ddYear.Items.Add(RadListDataItem9)
        Me.ddYear.Location = New System.Drawing.Point(145, 32)
        Me.ddYear.Name = "ddYear"
        Me.ddYear.Size = New System.Drawing.Size(91, 20)
        Me.ddYear.TabIndex = 3
        Me.ddYear.Text = "-- Year --"
        '
        'ddMonth
        '
        Me.ddMonth.DropDownAnimationEnabled = True
        RadListDataItem10.Text = "-- Month --"
        RadListDataItem11.Text = "January"
        RadListDataItem12.Text = "February"
        RadListDataItem13.Text = "March"
        RadListDataItem14.Text = "April"
        RadListDataItem15.Text = "May"
        RadListDataItem16.Text = "June"
        RadListDataItem17.Text = "July"
        RadListDataItem18.Text = "August"
        RadListDataItem19.Text = "September"
        RadListDataItem20.Text = "October"
        RadListDataItem21.Text = "November"
        RadListDataItem22.Text = "December"
        Me.ddMonth.Items.Add(RadListDataItem10)
        Me.ddMonth.Items.Add(RadListDataItem11)
        Me.ddMonth.Items.Add(RadListDataItem12)
        Me.ddMonth.Items.Add(RadListDataItem13)
        Me.ddMonth.Items.Add(RadListDataItem14)
        Me.ddMonth.Items.Add(RadListDataItem15)
        Me.ddMonth.Items.Add(RadListDataItem16)
        Me.ddMonth.Items.Add(RadListDataItem17)
        Me.ddMonth.Items.Add(RadListDataItem18)
        Me.ddMonth.Items.Add(RadListDataItem19)
        Me.ddMonth.Items.Add(RadListDataItem20)
        Me.ddMonth.Items.Add(RadListDataItem21)
        Me.ddMonth.Items.Add(RadListDataItem22)
        Me.ddMonth.Location = New System.Drawing.Point(46, 32)
        Me.ddMonth.Name = "ddMonth"
        Me.ddMonth.Size = New System.Drawing.Size(93, 20)
        Me.ddMonth.TabIndex = 2
        Me.ddMonth.Text = "-- Month --"
        '
        'RadLabel2
        '
        Me.RadLabel2.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel2.Location = New System.Drawing.Point(8, 32)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(32, 18)
        Me.RadLabel2.TabIndex = 1
        Me.RadLabel2.Text = "Date:"
        '
        'FrmSalesInvoiceReportSelector
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(252, 119)
        Me.Controls.Add(Me.panel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "FrmSalesInvoiceReportSelector"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = " Report Selector"
        CType(Me.panel, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panel.ResumeLayout(False)
        Me.adsa.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        CType(Me.lblDateFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtDateTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnGenerate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtDateFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        CType(Me.btnGenerateSales, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddYear, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddMonth, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panel As Telerik.WinControls.UI.RadPanel
    Friend WithEvents dtDateTo As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents dtDateFrom As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents lblDateFrom As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnGenerate As Telerik.WinControls.UI.RadButton
    Friend WithEvents adsa As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents btnGenerateSales As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents ddCustomer As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents ddYear As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents ddMonth As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
End Class

