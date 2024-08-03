Partial Class rptDeliveryReceipt_Ver2

    'NOTE: The following procedure is required by the telerik Reporting Designer
    'It can be modified using the telerik Reporting Designer.  
    'Do not modify it using the code editor.
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(rptDeliveryReceipt_Ver2))
        Dim TableGroup1 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup2 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup3 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup4 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup5 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup6 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup7 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup8 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup9 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup10 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup11 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup12 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup13 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup14 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup15 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup16 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup17 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup18 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup19 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim ReportParameter1 As Telerik.Reporting.ReportParameter = New Telerik.Reporting.ReportParameter()
        Dim StyleRule1 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Dim StyleRule2 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Me.textBox35 = New Telerik.Reporting.TextBox()
        Me.textBox37 = New Telerik.Reporting.TextBox()
        Me.textBox39 = New Telerik.Reporting.TextBox()
        Me.textBox49 = New Telerik.Reporting.TextBox()
        Me.textBox26 = New Telerik.Reporting.TextBox()
        Me.textBox43 = New Telerik.Reporting.TextBox()
        Me.textBox45 = New Telerik.Reporting.TextBox()
        Me.textBox60 = New Telerik.Reporting.TextBox()
        Me.textBox61 = New Telerik.Reporting.TextBox()
        Me.textBox62 = New Telerik.Reporting.TextBox()
        Me.textBox63 = New Telerik.Reporting.TextBox()
        Me.textBox65 = New Telerik.Reporting.TextBox()
        Me.textBox66 = New Telerik.Reporting.TextBox()
        Me.textBox2 = New Telerik.Reporting.TextBox()
        Me.textBox29 = New Telerik.Reporting.TextBox()
        Me.dsMain = New Telerik.Reporting.SqlDataSource()
        Me.dsItems = New Telerik.Reporting.SqlDataSource()
        Me.pageHeaderSection1 = New Telerik.Reporting.PageHeaderSection()
        Me.detailSection1 = New Telerik.Reporting.DetailSection()
        Me.textBox51 = New Telerik.Reporting.TextBox()
        Me.panel1 = New Telerik.Reporting.Panel()
        Me.pictureBox1 = New Telerik.Reporting.PictureBox()
        Me.textBox1 = New Telerik.Reporting.TextBox()
        Me.textBox3 = New Telerik.Reporting.TextBox()
        Me.textBox4 = New Telerik.Reporting.TextBox()
        Me.textBox5 = New Telerik.Reporting.TextBox()
        Me.textBox6 = New Telerik.Reporting.TextBox()
        Me.textBox7 = New Telerik.Reporting.TextBox()
        Me.textBox8 = New Telerik.Reporting.TextBox()
        Me.textBox9 = New Telerik.Reporting.TextBox()
        Me.textBox10 = New Telerik.Reporting.TextBox()
        Me.textBox11 = New Telerik.Reporting.TextBox()
        Me.textBox12 = New Telerik.Reporting.TextBox()
        Me.textBox13 = New Telerik.Reporting.TextBox()
        Me.textBox22 = New Telerik.Reporting.TextBox()
        Me.textBox21 = New Telerik.Reporting.TextBox()
        Me.textBox20 = New Telerik.Reporting.TextBox()
        Me.textBox19 = New Telerik.Reporting.TextBox()
        Me.textBox18 = New Telerik.Reporting.TextBox()
        Me.textBox17 = New Telerik.Reporting.TextBox()
        Me.textBox16 = New Telerik.Reporting.TextBox()
        Me.textBox15 = New Telerik.Reporting.TextBox()
        Me.textBox14 = New Telerik.Reporting.TextBox()
        Me.textBox23 = New Telerik.Reporting.TextBox()
        Me.textBox24 = New Telerik.Reporting.TextBox()
        Me.textBox25 = New Telerik.Reporting.TextBox()
        Me.textBox27 = New Telerik.Reporting.TextBox()
        Me.textBox34 = New Telerik.Reporting.TextBox()
        Me.textBox28 = New Telerik.Reporting.TextBox()
        Me.table1 = New Telerik.Reporting.Table()
        Me.textBox36 = New Telerik.Reporting.TextBox()
        Me.textBox38 = New Telerik.Reporting.TextBox()
        Me.textBox40 = New Telerik.Reporting.TextBox()
        Me.textBox44 = New Telerik.Reporting.TextBox()
        Me.textBox46 = New Telerik.Reporting.TextBox()
        Me.textBox50 = New Telerik.Reporting.TextBox()
        Me.textBox254 = New Telerik.Reporting.TextBox()
        Me.table2 = New Telerik.Reporting.Table()
        Me.textBox52 = New Telerik.Reporting.TextBox()
        Me.textBox53 = New Telerik.Reporting.TextBox()
        Me.textBox54 = New Telerik.Reporting.TextBox()
        Me.textBox56 = New Telerik.Reporting.TextBox()
        Me.textBox57 = New Telerik.Reporting.TextBox()
        Me.textBox59 = New Telerik.Reporting.TextBox()
        Me.panel2 = New Telerik.Reporting.Panel()
        Me.textBox237 = New Telerik.Reporting.TextBox()
        Me.textBox238 = New Telerik.Reporting.TextBox()
        Me.textBox239 = New Telerik.Reporting.TextBox()
        Me.textBox242 = New Telerik.Reporting.TextBox()
        Me.textBox241 = New Telerik.Reporting.TextBox()
        Me.textBox240 = New Telerik.Reporting.TextBox()
        Me.textBox245 = New Telerik.Reporting.TextBox()
        Me.textBox244 = New Telerik.Reporting.TextBox()
        Me.textBox243 = New Telerik.Reporting.TextBox()
        Me.textBox248 = New Telerik.Reporting.TextBox()
        Me.textBox247 = New Telerik.Reporting.TextBox()
        Me.textBox246 = New Telerik.Reporting.TextBox()
        Me.textBox249 = New Telerik.Reporting.TextBox()
        Me.textBox250 = New Telerik.Reporting.TextBox()
        Me.textBox251 = New Telerik.Reporting.TextBox()
        Me.textBox252 = New Telerik.Reporting.TextBox()
        Me.table3 = New Telerik.Reporting.Table()
        Me.textBox31 = New Telerik.Reporting.TextBox()
        Me.textBox32 = New Telerik.Reporting.TextBox()
        Me.pageFooterSection1 = New Telerik.Reporting.PageFooterSection()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'textBox35
        '
        Me.textBox35.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox35.Name = "textBox35"
        Me.textBox35.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.039R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox35.Style.Font.Bold = True
        Me.textBox35.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox35.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox35.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox35.Value = "Ref. No."
        '
        'textBox37
        '
        Me.textBox37.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox37.Name = "textBox37"
        Me.textBox37.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.763R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox37.Style.Font.Bold = True
        Me.textBox37.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox37.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox37.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox37.Value = "Part No."
        '
        'textBox39
        '
        Me.textBox39.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox39.Name = "textBox39"
        Me.textBox39.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.834R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox39.Style.Font.Bold = True
        Me.textBox39.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox39.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox39.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        '
        'textBox49
        '
        Me.textBox49.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox49.Name = "textBox49"
        Me.textBox49.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.698R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox49.Style.Font.Bold = True
        Me.textBox49.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox49.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox49.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox49.StyleName = ""
        Me.textBox49.Value = "Part Name"
        '
        'textBox26
        '
        Me.textBox26.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox26.Name = "textBox26"
        Me.textBox26.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.342R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox26.Style.Font.Bold = True
        Me.textBox26.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox26.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox26.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox26.StyleName = ""
        Me.textBox26.Value = "Desciption"
        '
        'textBox43
        '
        Me.textBox43.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox43.Name = "textBox43"
        Me.textBox43.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.313R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox43.Style.Font.Bold = True
        Me.textBox43.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox43.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox43.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox43.StyleName = ""
        Me.textBox43.Value = "QUANTITY"
        '
        'textBox45
        '
        Me.textBox45.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox45.Name = "textBox45"
        Me.textBox45.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.011R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox45.Style.Font.Bold = True
        Me.textBox45.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox45.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox45.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox45.StyleName = ""
        Me.textBox45.Value = "UNIT"
        '
        'textBox60
        '
        Me.textBox60.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox60.Name = "textBox60"
        Me.textBox60.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.038R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox60.Style.Font.Bold = True
        Me.textBox60.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox60.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox60.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        '
        'textBox61
        '
        Me.textBox61.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox61.Name = "textBox61"
        Me.textBox61.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.762R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox61.Style.Font.Bold = True
        Me.textBox61.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox61.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox61.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        '
        'textBox62
        '
        Me.textBox62.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox62.Name = "textBox62"
        Me.textBox62.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.833R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox62.Style.Font.Bold = True
        Me.textBox62.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox62.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox62.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        '
        'textBox63
        '
        Me.textBox63.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox63.Name = "textBox63"
        Me.textBox63.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.044R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox63.Style.Font.Bold = True
        Me.textBox63.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox63.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox63.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox63.StyleName = ""
        '
        'textBox65
        '
        Me.textBox65.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox65.Name = "textBox65"
        Me.textBox65.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.312R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox65.Style.Font.Bold = True
        Me.textBox65.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox65.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox65.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox65.StyleName = ""
        '
        'textBox66
        '
        Me.textBox66.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox66.Name = "textBox66"
        Me.textBox66.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.01R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox66.Style.Font.Bold = True
        Me.textBox66.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox66.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox66.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox66.StyleName = ""
        '
        'textBox2
        '
        Me.textBox2.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox2.Name = "textBox2"
        Me.textBox2.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.312R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox2.Style.Visible = False
        '
        'textBox29
        '
        Me.textBox29.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox29.Name = "textBox29"
        Me.textBox29.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox29.Style.Visible = False
        Me.textBox29.StyleName = ""
        '
        'dsMain
        '
        Me.dsMain.ConnectionString = "server=192.168.191.22;uid=feap;pwd=45|iF$;Convert Zero Datetime=True;database=dbM" &
    "IA;"
        Me.dsMain.Name = "dsMain"
        Me.dsMain.Parameters.Add(New Telerik.Reporting.SqlDataSourceParameter("@parID", System.Data.DbType.[String], "= Parameters.parID.Value"))
        Me.dsMain.ProviderName = "MySql.Data.MySqlClient"
        Me.dsMain.SelectCommand = resources.GetString("dsMain.SelectCommand")
        '
        'dsItems
        '
        Me.dsItems.ConnectionString = "server=192.168.191.22;uid=feap;pwd=45|iF$;Convert Zero Datetime=True;database=dbM" &
    "IA;"
        Me.dsItems.Name = "dsItems"
        Me.dsItems.Parameters.Add(New Telerik.Reporting.SqlDataSourceParameter("@parID", System.Data.DbType.Int32, "= Parameters.parID.Value"))
        Me.dsItems.ProviderName = "MySql.Data.MySqlClient"
        Me.dsItems.SelectCommand = "dbMIA.SP_SelectInvoiceItems"
        Me.dsItems.SelectCommandType = Telerik.Reporting.SqlDataSourceCommandType.StoredProcedure
        '
        'pageHeaderSection1
        '
        Me.pageHeaderSection1.Height = Telerik.Reporting.Drawing.Unit.Inch(0.052R)
        Me.pageHeaderSection1.Name = "pageHeaderSection1"
        '
        'detailSection1
        '
        Me.detailSection1.Height = Telerik.Reporting.Drawing.Unit.Inch(8.448R)
        Me.detailSection1.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.textBox51, Me.panel1, Me.table1, Me.table2, Me.panel2})
        Me.detailSection1.Name = "detailSection1"
        '
        'textBox51
        '
        Me.textBox51.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.78R), Telerik.Reporting.Drawing.Unit.Inch(4.348R))
        Me.textBox51.Name = "textBox51"
        Me.textBox51.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.135R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox51.Style.Font.Bold = True
        Me.textBox51.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox51.Style.Font.Underline = True
        Me.textBox51.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox51.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox51.Value = "=Fields.fldDescription"
        '
        'panel1
        '
        Me.panel1.Docking = Telerik.Reporting.DockingStyle.Top
        Me.panel1.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.pictureBox1, Me.textBox1, Me.textBox3, Me.textBox4, Me.textBox5, Me.textBox6, Me.textBox7, Me.textBox8, Me.textBox9, Me.textBox10, Me.textBox11, Me.textBox12, Me.textBox13, Me.textBox22, Me.textBox21, Me.textBox20, Me.textBox19, Me.textBox18, Me.textBox17, Me.textBox16, Me.textBox15, Me.textBox14, Me.textBox23, Me.textBox24, Me.textBox25, Me.textBox27, Me.textBox34, Me.textBox28})
        Me.panel1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.panel1.Name = "panel1"
        Me.panel1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(8.0R), Telerik.Reporting.Drawing.Unit.Inch(4.198R))
        '
        'pictureBox1
        '
        Me.pictureBox1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.166R), Telerik.Reporting.Drawing.Unit.Inch(0.098R))
        Me.pictureBox1.MimeType = "image/png"
        Me.pictureBox1.Name = "pictureBox1"
        Me.pictureBox1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.4R), Telerik.Reporting.Drawing.Unit.Inch(0.4R))
        Me.pictureBox1.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.ScaleProportional
        Me.pictureBox1.Value = CType(resources.GetObject("pictureBox1.Value"), Object)
        '
        'textBox1
        '
        Me.textBox1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.566R), Telerik.Reporting.Drawing.Unit.Inch(0.248R))
        Me.textBox1.Name = "textBox1"
        Me.textBox1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.7R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox1.Style.Font.Bold = False
        Me.textBox1.Style.Font.Name = "Arial Black"
        Me.textBox1.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.textBox1.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox1.Value = "Furukawa Electric Autoparts Phils.,Inc - "
        '
        'textBox3
        '
        Me.textBox3.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.266R), Telerik.Reporting.Drawing.Unit.Inch(0.248R))
        Me.textBox3.Name = "textBox3"
        Me.textBox3.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.963R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox3.Style.Font.Bold = False
        Me.textBox3.Style.Font.Name = "Arial Black"
        Me.textBox3.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.textBox3.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox3.Value = "=Fields.fldActivity"
        '
        'textBox4
        '
        Me.textBox4.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(0.448R))
        Me.textBox4.Name = "textBox4"
        Me.textBox4.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.7R))
        Me.textBox4.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox4.Value = resources.GetString("textBox4.Value")
        '
        'textBox5
        '
        Me.textBox5.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(1.357R))
        Me.textBox5.Name = "textBox5"
        Me.textBox5.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox5.Style.Font.Bold = True
        Me.textBox5.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox5.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox5.Value = "SOLD TO:"
        '
        'textBox6
        '
        Me.textBox6.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(1.457R))
        Me.textBox6.Name = "textBox6"
        Me.textBox6.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox6.Style.Font.Bold = True
        Me.textBox6.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox6.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox6.Value = "=Fields.fldSoldToCompName"
        '
        'textBox7
        '
        Me.textBox7.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(1.557R))
        Me.textBox7.Name = "textBox7"
        Me.textBox7.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.25R))
        Me.textBox7.Style.Font.Bold = False
        Me.textBox7.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox7.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Top
        Me.textBox7.Value = "=Fields.fldSoldToAddress"
        '
        'textBox8
        '
        Me.textBox8.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(1.807R))
        Me.textBox8.Name = "textBox8"
        Me.textBox8.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.4R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox8.Style.Font.Bold = False
        Me.textBox8.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox8.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox8.Value = "=""Tel: "" + Fields.fldSoldToTelNo"
        '
        'textBox9
        '
        Me.textBox9.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.766R), Telerik.Reporting.Drawing.Unit.Inch(1.807R))
        Me.textBox9.Name = "textBox9"
        Me.textBox9.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.4R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox9.Style.Font.Bold = False
        Me.textBox9.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox9.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox9.Value = "=""Fax: "" + Fields.fldSoldToFaxNo"
        '
        'textBox10
        '
        Me.textBox10.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(1.907R))
        Me.textBox10.Name = "textBox10"
        Me.textBox10.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.7R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox10.Style.Font.Bold = False
        Me.textBox10.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox10.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox10.Value = "=""TIN: "" + Fields.soldToTIN"
        '
        'textBox11
        '
        Me.textBox11.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(2.007R))
        Me.textBox11.Name = "textBox11"
        Me.textBox11.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox11.Style.Font.Bold = False
        Me.textBox11.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox11.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox11.Value = "=""Business Style: "" + Fields.soldToBusinessType"
        '
        'textBox12
        '
        Me.textBox12.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(2.107R))
        Me.textBox12.Name = "textBox12"
        Me.textBox12.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox12.Style.Font.Bold = True
        Me.textBox12.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox12.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox12.Value = "=""Contact Person: ""+ Fields.fldSoldToPIC"
        '
        'textBox13
        '
        Me.textBox13.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.766R), Telerik.Reporting.Drawing.Unit.Inch(2.208R))
        Me.textBox13.Name = "textBox13"
        Me.textBox13.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.4R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox13.Style.Font.Bold = False
        Me.textBox13.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox13.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox13.Value = "=Fields.fldSoldToPos"
        '
        'textBox22
        '
        Me.textBox22.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(2.857R))
        Me.textBox22.Name = "textBox22"
        Me.textBox22.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox22.Style.Font.Bold = True
        Me.textBox22.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox22.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox22.Value = "SHIPPED TO:"
        '
        'textBox21
        '
        Me.textBox21.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(2.957R))
        Me.textBox21.Name = "textBox21"
        Me.textBox21.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox21.Style.Font.Bold = True
        Me.textBox21.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox21.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox21.Value = "=Fields.fldShippedToCompName"
        '
        'textBox20
        '
        Me.textBox20.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(3.057R))
        Me.textBox20.Name = "textBox20"
        Me.textBox20.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.25R))
        Me.textBox20.Style.Font.Bold = False
        Me.textBox20.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox20.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Top
        Me.textBox20.Value = "=Fields.fldShippedToAddress"
        '
        'textBox19
        '
        Me.textBox19.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(3.307R))
        Me.textBox19.Name = "textBox19"
        Me.textBox19.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.4R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox19.Style.Font.Bold = False
        Me.textBox19.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox19.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox19.Value = "= ""Tel: "" + Fields.fldShippedToTelNo"
        '
        'textBox18
        '
        Me.textBox18.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.764R), Telerik.Reporting.Drawing.Unit.Inch(3.307R))
        Me.textBox18.Name = "textBox18"
        Me.textBox18.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.402R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox18.Style.Font.Bold = False
        Me.textBox18.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox18.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox18.Value = "=""Fax: "" + Fields.fldShippedToFaxNo"
        '
        'textBox17
        '
        Me.textBox17.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(3.407R))
        Me.textBox17.Name = "textBox17"
        Me.textBox17.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.7R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox17.Style.Font.Bold = False
        Me.textBox17.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox17.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox17.Value = "= ""TIN: "" + Fields.shippedToTIN"
        '
        'textBox16
        '
        Me.textBox16.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(3.507R))
        Me.textBox16.Name = "textBox16"
        Me.textBox16.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox16.Style.Font.Bold = False
        Me.textBox16.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox16.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox16.Value = "=""Business Style: "" + Fields.shippedToBusinessType"
        '
        'textBox15
        '
        Me.textBox15.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.066R), Telerik.Reporting.Drawing.Unit.Inch(3.607R))
        Me.textBox15.Name = "textBox15"
        Me.textBox15.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox15.Style.Font.Bold = True
        Me.textBox15.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox15.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox15.Value = "=""Contact Person: "" + Fields.fldShippedToPIC"
        '
        'textBox14
        '
        Me.textBox14.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.764R), Telerik.Reporting.Drawing.Unit.Inch(3.708R))
        Me.textBox14.Name = "textBox14"
        Me.textBox14.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.402R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox14.Style.Font.Bold = False
        Me.textBox14.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox14.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox14.Value = "=Fields.fldShippedToPos"
        '
        'textBox23
        '
        Me.textBox23.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.166R), Telerik.Reporting.Drawing.Unit.Inch(1.457R))
        Me.textBox23.Name = "textBox23"
        Me.textBox23.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.3R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox23.Style.Font.Bold = True
        Me.textBox23.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox23.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox23.Value = "=""DELIVERY RECEIPT NO.: "" + Fields.fldDRNo"
        '
        'textBox24
        '
        Me.textBox24.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.606R), Telerik.Reporting.Drawing.Unit.Inch(1.557R))
        Me.textBox24.Name = "textBox24"
        Me.textBox24.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.86R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox24.Style.Font.Bold = True
        Me.textBox24.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox24.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox24.Value = "=""INVOICE DATE: "" + Format('{0:MM/dd/yyy}',Fields.fldInvoiceDate)"
        '
        'textBox25
        '
        Me.textBox25.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.926R), Telerik.Reporting.Drawing.Unit.Inch(1.657R))
        Me.textBox25.Name = "textBox25"
        Me.textBox25.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.86R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox25.Style.Font.Bold = True
        Me.textBox25.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox25.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox25.Value = "=""P.O NO.: "" + Replace(Fields.fldPONo,"","", "" " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & " "")"
        '
        'textBox27
        '
        Me.textBox27.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.926R), Telerik.Reporting.Drawing.Unit.Inch(1.907R))
        Me.textBox27.Name = "textBox27"
        Me.textBox27.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox27.Style.Font.Bold = True
        Me.textBox27.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox27.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox27.Value = "=""PC NO.: "" + Fields.fldPCNo"
        '
        'textBox34
        '
        Me.textBox34.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.352R), Telerik.Reporting.Drawing.Unit.Inch(1.807R))
        Me.textBox34.Name = "textBox34"
        Me.textBox34.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.6R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox34.Style.Font.Bold = True
        Me.textBox34.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox34.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox34.Value = "=""NO. OF PACKAGES: "" + Fields.fldNoOfPackages"
        '
        'textBox28
        '
        Me.textBox28.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.152R), Telerik.Reporting.Drawing.Unit.Inch(0.048R))
        Me.textBox28.Name = "textBox28"
        Me.textBox28.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.782R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox28.Style.Font.Bold = True
        Me.textBox28.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(13.0R)
        Me.textBox28.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox28.Value = "DELIVERY RECEIPT"
        '
        'table1
        '
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.039R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.763R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.834R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.698R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.342R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.313R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.011R)))
        Me.table1.Body.Rows.Add(New Telerik.Reporting.TableBodyRow(Telerik.Reporting.Drawing.Unit.Inch(0.104R)))
        Me.table1.Body.SetCellContent(0, 0, Me.textBox36)
        Me.table1.Body.SetCellContent(0, 1, Me.textBox38)
        Me.table1.Body.SetCellContent(0, 2, Me.textBox40)
        Me.table1.Body.SetCellContent(0, 5, Me.textBox44)
        Me.table1.Body.SetCellContent(0, 6, Me.textBox46)
        Me.table1.Body.SetCellContent(0, 3, Me.textBox50)
        Me.table1.Body.SetCellContent(0, 4, Me.textBox254)
        TableGroup1.Name = "tableGroup"
        TableGroup1.ReportItem = Me.textBox35
        TableGroup2.Name = "tableGroup1"
        TableGroup2.ReportItem = Me.textBox37
        TableGroup3.Name = "tableGroup2"
        TableGroup3.ReportItem = Me.textBox39
        TableGroup4.Name = "group4"
        TableGroup4.ReportItem = Me.textBox49
        TableGroup5.Name = "group25"
        TableGroup5.ReportItem = Me.textBox26
        TableGroup6.Name = "group1"
        TableGroup6.ReportItem = Me.textBox43
        TableGroup7.Name = "group2"
        TableGroup7.ReportItem = Me.textBox45
        Me.table1.ColumnGroups.Add(TableGroup1)
        Me.table1.ColumnGroups.Add(TableGroup2)
        Me.table1.ColumnGroups.Add(TableGroup3)
        Me.table1.ColumnGroups.Add(TableGroup4)
        Me.table1.ColumnGroups.Add(TableGroup5)
        Me.table1.ColumnGroups.Add(TableGroup6)
        Me.table1.ColumnGroups.Add(TableGroup7)
        Me.table1.Docking = Telerik.Reporting.DockingStyle.Top
        Me.table1.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.textBox36, Me.textBox38, Me.textBox40, Me.textBox50, Me.textBox254, Me.textBox44, Me.textBox46, Me.textBox35, Me.textBox37, Me.textBox39, Me.textBox49, Me.textBox26, Me.textBox43, Me.textBox45})
        Me.table1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(4.198R))
        Me.table1.Name = "table1"
        TableGroup8.Groupings.Add(New Telerik.Reporting.Grouping(Nothing))
        TableGroup8.Name = "detailTableGroup"
        Me.table1.RowGroups.Add(TableGroup8)
        Me.table1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(8.0R), Telerik.Reporting.Drawing.Unit.Inch(0.24R))
        '
        'textBox36
        '
        Me.textBox36.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox36.Name = "textBox36"
        Me.textBox36.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.039R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        '
        'textBox38
        '
        Me.textBox38.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox38.Name = "textBox38"
        Me.textBox38.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.763R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        '
        'textBox40
        '
        Me.textBox40.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox40.Name = "textBox40"
        Me.textBox40.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.834R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        '
        'textBox44
        '
        Me.textBox44.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox44.Name = "textBox44"
        Me.textBox44.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.313R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox44.StyleName = ""
        '
        'textBox46
        '
        Me.textBox46.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox46.Name = "textBox46"
        Me.textBox46.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.011R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox46.StyleName = ""
        '
        'textBox50
        '
        Me.textBox50.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox50.Name = "textBox50"
        Me.textBox50.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.698R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox50.StyleName = ""
        '
        'textBox254
        '
        Me.textBox254.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox254.Name = "textBox254"
        Me.textBox254.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.342R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox254.StyleName = ""
        '
        'table2
        '
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.038R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.762R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.833R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(3.044R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.312R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.01R)))
        Me.table2.Body.Rows.Add(New Telerik.Reporting.TableBodyRow(Telerik.Reporting.Drawing.Unit.Inch(0.135R)))
        Me.table2.Body.SetCellContent(0, 0, Me.textBox52)
        Me.table2.Body.SetCellContent(0, 1, Me.textBox53)
        Me.table2.Body.SetCellContent(0, 2, Me.textBox54)
        Me.table2.Body.SetCellContent(0, 4, Me.textBox56)
        Me.table2.Body.SetCellContent(0, 5, Me.textBox57)
        Me.table2.Body.SetCellContent(0, 3, Me.textBox59)
        TableGroup9.Name = "tableGroup"
        TableGroup9.ReportItem = Me.textBox60
        TableGroup10.Name = "tableGroup1"
        TableGroup10.ReportItem = Me.textBox61
        TableGroup11.Name = "tableGroup2"
        TableGroup11.ReportItem = Me.textBox62
        TableGroup12.Name = "group4"
        TableGroup12.ReportItem = Me.textBox63
        TableGroup13.Name = "group1"
        TableGroup13.ReportItem = Me.textBox65
        TableGroup14.Name = "group2"
        TableGroup14.ReportItem = Me.textBox66
        Me.table2.ColumnGroups.Add(TableGroup9)
        Me.table2.ColumnGroups.Add(TableGroup10)
        Me.table2.ColumnGroups.Add(TableGroup11)
        Me.table2.ColumnGroups.Add(TableGroup12)
        Me.table2.ColumnGroups.Add(TableGroup13)
        Me.table2.ColumnGroups.Add(TableGroup14)
        Me.table2.DataSource = Me.dsItems
        Me.table2.Docking = Telerik.Reporting.DockingStyle.Top
        Me.table2.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.textBox52, Me.textBox53, Me.textBox54, Me.textBox59, Me.textBox56, Me.textBox57, Me.textBox60, Me.textBox61, Me.textBox62, Me.textBox63, Me.textBox65, Me.textBox66})
        Me.table2.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(4.438R))
        Me.table2.Name = "table2"
        TableGroup16.Name = "group5"
        TableGroup15.ChildGroups.Add(TableGroup16)
        TableGroup15.Groupings.Add(New Telerik.Reporting.Grouping(Nothing))
        TableGroup15.Name = "detailTableGroup"
        Me.table2.RowGroups.Add(TableGroup15)
        Me.table2.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(7.999R), Telerik.Reporting.Drawing.Unit.Inch(0.239R))
        '
        'textBox52
        '
        Me.textBox52.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox52.Name = "textBox52"
        Me.textBox52.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.038R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox52.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox52.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox52.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox52.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox52.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox52.Value = "= Fields.fldReferenceNo"
        '
        'textBox53
        '
        Me.textBox53.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox53.Name = "textBox53"
        Me.textBox53.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.762R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox53.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox53.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox53.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox53.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox53.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox53.Value = "= Fields.fldCustomerPartNo"
        '
        'textBox54
        '
        Me.textBox54.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox54.Name = "textBox54"
        Me.textBox54.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.833R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox54.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox54.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox54.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox54.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox54.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox54.Value = "= Fields.fldPartNo"
        '
        'textBox56
        '
        Me.textBox56.Format = "{0:N0}"
        Me.textBox56.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox56.Name = "textBox56"
        Me.textBox56.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.312R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox56.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox56.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox56.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox56.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox56.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox56.StyleName = ""
        Me.textBox56.Value = "= Fields.fldQuantity"
        '
        'textBox57
        '
        Me.textBox57.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox57.Name = "textBox57"
        Me.textBox57.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.01R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox57.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox57.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox57.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox57.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox57.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox57.StyleName = ""
        Me.textBox57.Value = "= Fields.fldUnit"
        '
        'textBox59
        '
        Me.textBox59.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox59.Name = "textBox59"
        Me.textBox59.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.044R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox59.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox59.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox59.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox59.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox59.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox59.StyleName = ""
        Me.textBox59.Value = "= Fields.fldPartName"
        '
        'panel2
        '
        Me.panel2.Docking = Telerik.Reporting.DockingStyle.Top
        Me.panel2.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.textBox237, Me.textBox238, Me.textBox239, Me.textBox242, Me.textBox241, Me.textBox240, Me.textBox245, Me.textBox244, Me.textBox243, Me.textBox248, Me.textBox247, Me.textBox246, Me.textBox249, Me.textBox250, Me.textBox251, Me.textBox252, Me.table3})
        Me.panel2.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(4.677R))
        Me.panel2.Name = "panel2"
        Me.panel2.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(8.0R), Telerik.Reporting.Drawing.Unit.Inch(2.971R))
        '
        'textBox237
        '
        Me.textBox237.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.127R), Telerik.Reporting.Drawing.Unit.Inch(0.671R))
        Me.textBox237.Name = "textBox237"
        Me.textBox237.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.7R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox237.Style.Font.Bold = True
        Me.textBox237.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox237.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox237.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox237.Value = "Prepared By:"
        '
        'textBox238
        '
        Me.textBox238.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.927R), Telerik.Reporting.Drawing.Unit.Inch(0.742R))
        Me.textBox238.Name = "textBox238"
        Me.textBox238.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.12R))
        Me.textBox238.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox238.Style.BorderStyle.Top = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox238.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox238.Style.Font.Bold = True
        Me.textBox238.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox238.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox238.Value = "=Fields.fldPreparedByName"
        '
        'textBox239
        '
        Me.textBox239.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.927R), Telerik.Reporting.Drawing.Unit.Inch(0.862R))
        Me.textBox239.Name = "textBox239"
        Me.textBox239.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox239.Style.Font.Bold = False
        Me.textBox239.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox239.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox239.Value = "=Fields.fldPreparedByPosition"
        '
        'textBox242
        '
        Me.textBox242.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.127R), Telerik.Reporting.Drawing.Unit.Inch(1.142R))
        Me.textBox242.Name = "textBox242"
        Me.textBox242.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.7R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox242.Style.Font.Bold = True
        Me.textBox242.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox242.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox242.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox242.Value = "Checked By:"
        '
        'textBox241
        '
        Me.textBox241.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.927R), Telerik.Reporting.Drawing.Unit.Inch(1.242R))
        Me.textBox241.Name = "textBox241"
        Me.textBox241.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.12R))
        Me.textBox241.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox241.Style.BorderStyle.Top = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox241.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox241.Style.Font.Bold = True
        Me.textBox241.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox241.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox241.Value = "=Fields.fldCheckedByName"
        '
        'textBox240
        '
        Me.textBox240.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.927R), Telerik.Reporting.Drawing.Unit.Inch(1.362R))
        Me.textBox240.Name = "textBox240"
        Me.textBox240.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox240.Style.Font.Bold = False
        Me.textBox240.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox240.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox240.Value = "=Fields.fldCheckedByPosition"
        '
        'textBox245
        '
        Me.textBox245.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.127R), Telerik.Reporting.Drawing.Unit.Inch(1.642R))
        Me.textBox245.Name = "textBox245"
        Me.textBox245.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.7R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox245.Style.Font.Bold = True
        Me.textBox245.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox245.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox245.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox245.Value = "Noted By:"
        '
        'textBox244
        '
        Me.textBox244.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.927R), Telerik.Reporting.Drawing.Unit.Inch(1.742R))
        Me.textBox244.Name = "textBox244"
        Me.textBox244.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.12R))
        Me.textBox244.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox244.Style.BorderStyle.Top = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox244.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox244.Style.Font.Bold = True
        Me.textBox244.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox244.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox244.Value = "=Fields.fldNotedByName"
        '
        'textBox243
        '
        Me.textBox243.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.927R), Telerik.Reporting.Drawing.Unit.Inch(1.862R))
        Me.textBox243.Name = "textBox243"
        Me.textBox243.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox243.Style.Font.Bold = False
        Me.textBox243.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox243.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox243.Value = "=Fields.fldNotedByPosition"
        '
        'textBox248
        '
        Me.textBox248.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(3.213R), Telerik.Reporting.Drawing.Unit.Inch(1.642R))
        Me.textBox248.Name = "textBox248"
        Me.textBox248.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.7R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox248.Style.Font.Bold = True
        Me.textBox248.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox248.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox248.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox248.Value = "Approved By:"
        '
        'textBox247
        '
        Me.textBox247.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.013R), Telerik.Reporting.Drawing.Unit.Inch(1.742R))
        Me.textBox247.Name = "textBox247"
        Me.textBox247.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.12R))
        Me.textBox247.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox247.Style.BorderStyle.Top = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox247.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox247.Style.Font.Bold = True
        Me.textBox247.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox247.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox247.Value = "=Fields.fldApprovedByName"
        '
        'textBox246
        '
        Me.textBox246.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.013R), Telerik.Reporting.Drawing.Unit.Inch(1.862R))
        Me.textBox246.Name = "textBox246"
        Me.textBox246.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox246.Style.Font.Bold = False
        Me.textBox246.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox246.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox246.Value = "=Fields.fldApprovedByPosition"
        '
        'textBox249
        '
        Me.textBox249.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.0R), Telerik.Reporting.Drawing.Unit.Inch(0.742R))
        Me.textBox249.Name = "textBox249"
        Me.textBox249.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.12R))
        Me.textBox249.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox249.Style.BorderStyle.Top = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox249.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox249.Style.Font.Bold = True
        Me.textBox249.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox249.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox249.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox249.Value = "Customer's Signature"
        '
        'textBox250
        '
        Me.textBox250.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.2R), Telerik.Reporting.Drawing.Unit.Inch(2.342R))
        Me.textBox250.Name = "textBox250"
        Me.textBox250.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.486R), Telerik.Reporting.Drawing.Unit.Inch(0.13R))
        Me.textBox250.Style.Font.Bold = False
        Me.textBox250.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox250.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox250.Value = "=""BIR Permit No : "" + Fields.BIRPermitNo"
        '
        'textBox251
        '
        Me.textBox251.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.2R), Telerik.Reporting.Drawing.Unit.Inch(2.542R))
        Me.textBox251.Name = "textBox251"
        Me.textBox251.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.486R), Telerik.Reporting.Drawing.Unit.Inch(0.13R))
        Me.textBox251.Style.Font.Bold = False
        Me.textBox251.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox251.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox251.Value = "=""Date Issued   : "" + Fields.BIRDateIssued"
        '
        'textBox252
        '
        Me.textBox252.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.342R), Telerik.Reporting.Drawing.Unit.Inch(2.342R))
        Me.textBox252.Name = "textBox252"
        Me.textBox252.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.971R), Telerik.Reporting.Drawing.Unit.Inch(0.13R))
        Me.textBox252.Style.Font.Bold = False
        Me.textBox252.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox252.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox252.Value = "=""Range of Series :  "" + Fields.BIRSeriesFrom + "" to "" + Fields.BIRSeriesTo"
        '
        'table3
        '
        Me.table3.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.312R)))
        Me.table3.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.0R)))
        Me.table3.Body.Rows.Add(New Telerik.Reporting.TableBodyRow(Telerik.Reporting.Drawing.Unit.Inch(0.2R)))
        Me.table3.Body.SetCellContent(0, 0, Me.textBox31)
        Me.table3.Body.SetCellContent(0, 1, Me.textBox32)
        TableGroup17.Name = "tableGroup3"
        TableGroup17.ReportItem = Me.textBox2
        TableGroup18.Name = "group3"
        TableGroup18.ReportItem = Me.textBox29
        Me.table3.ColumnGroups.Add(TableGroup17)
        Me.table3.ColumnGroups.Add(TableGroup18)
        Me.table3.DataSource = Me.dsItems
        Me.table3.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.textBox31, Me.textBox32, Me.textBox2, Me.textBox29})
        Me.table3.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.678R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.table3.Name = "table3"
        TableGroup19.Name = "group"
        Me.table3.RowGroups.Add(TableGroup19)
        Me.table3.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.312R), Telerik.Reporting.Drawing.Unit.Inch(0.304R))
        '
        'textBox31
        '
        Me.textBox31.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox31.Name = "textBox31"
        Me.textBox31.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.312R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox31.Style.Font.Bold = True
        Me.textBox31.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox31.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox31.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox31.Value = "= Sum(CDbl(Fields.fldQuantity))"
        '
        'textBox32
        '
        Me.textBox32.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox32.Name = "textBox32"
        Me.textBox32.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox32.Style.Font.Bold = True
        Me.textBox32.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox32.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox32.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox32.Value = "= Fields.fldUnit"
        '
        'pageFooterSection1
        '
        Me.pageFooterSection1.Height = Telerik.Reporting.Drawing.Unit.Inch(0.052R)
        Me.pageFooterSection1.Name = "pageFooterSection1"
        '
        'rptDeliveryReceipt_Ver2
        '
        Me.DataSource = Me.dsMain
        Me.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.pageHeaderSection1, Me.detailSection1, Me.pageFooterSection1})
        Me.Name = "rptSalesInvoice"
        Me.PageSettings.ColumnCount = 1
        Me.PageSettings.ColumnSpacing = Telerik.Reporting.Drawing.Unit.Inch(0R)
        Me.PageSettings.ContinuousPaper = False
        Me.PageSettings.Landscape = False
        Me.PageSettings.Margins = New Telerik.Reporting.Drawing.MarginsU(Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4
        ReportParameter1.Name = "parID"
        ReportParameter1.Type = Telerik.Reporting.ReportParameterType.[Integer]
        ReportParameter1.Value = ""
        Me.ReportParameters.Add(ReportParameter1)
        Me.Style.BackgroundImage.ImageData = CType(resources.GetObject("rptDeliveryReceipt_Ver2.Style.BackgroundImage.ImageData"), System.Drawing.Image)
        Me.Style.BackgroundImage.MimeType = "image/png"
        StyleRule1.Selectors.AddRange(New Telerik.Reporting.Drawing.ISelector() {New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.TextItemBase)), New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.HtmlTextBox))})
        StyleRule1.Style.Padding.Left = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule1.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule2.Selectors.AddRange(New Telerik.Reporting.Drawing.ISelector() {New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.TextItemBase)), New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.HtmlTextBox))})
        StyleRule2.Style.Padding.Left = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule2.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        Me.StyleSheet.AddRange(New Telerik.Reporting.Drawing.StyleRule() {StyleRule1, StyleRule2})
        Me.Width = Telerik.Reporting.Drawing.Unit.Inch(8.0R)
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents dsMain As Telerik.Reporting.SqlDataSource
    Friend WithEvents dsItems As Telerik.Reporting.SqlDataSource
    Friend WithEvents pageHeaderSection1 As Telerik.Reporting.PageHeaderSection
    Friend WithEvents detailSection1 As Telerik.Reporting.DetailSection
    Friend WithEvents textBox51 As Telerik.Reporting.TextBox
    Friend WithEvents panel1 As Telerik.Reporting.Panel
    Friend WithEvents pictureBox1 As Telerik.Reporting.PictureBox
    Friend WithEvents textBox1 As Telerik.Reporting.TextBox
    Friend WithEvents textBox3 As Telerik.Reporting.TextBox
    Friend WithEvents textBox4 As Telerik.Reporting.TextBox
    Friend WithEvents textBox5 As Telerik.Reporting.TextBox
    Friend WithEvents textBox6 As Telerik.Reporting.TextBox
    Friend WithEvents textBox7 As Telerik.Reporting.TextBox
    Friend WithEvents textBox8 As Telerik.Reporting.TextBox
    Friend WithEvents textBox9 As Telerik.Reporting.TextBox
    Friend WithEvents textBox10 As Telerik.Reporting.TextBox
    Friend WithEvents textBox11 As Telerik.Reporting.TextBox
    Friend WithEvents textBox12 As Telerik.Reporting.TextBox
    Friend WithEvents textBox13 As Telerik.Reporting.TextBox
    Friend WithEvents textBox22 As Telerik.Reporting.TextBox
    Friend WithEvents textBox21 As Telerik.Reporting.TextBox
    Friend WithEvents textBox20 As Telerik.Reporting.TextBox
    Friend WithEvents textBox19 As Telerik.Reporting.TextBox
    Friend WithEvents textBox18 As Telerik.Reporting.TextBox
    Friend WithEvents textBox17 As Telerik.Reporting.TextBox
    Friend WithEvents textBox16 As Telerik.Reporting.TextBox
    Friend WithEvents textBox15 As Telerik.Reporting.TextBox
    Friend WithEvents textBox14 As Telerik.Reporting.TextBox
    Friend WithEvents textBox23 As Telerik.Reporting.TextBox
    Friend WithEvents textBox24 As Telerik.Reporting.TextBox
    Friend WithEvents textBox25 As Telerik.Reporting.TextBox
    Friend WithEvents textBox27 As Telerik.Reporting.TextBox
    Friend WithEvents textBox34 As Telerik.Reporting.TextBox
    Friend WithEvents textBox28 As Telerik.Reporting.TextBox
    Friend WithEvents table1 As Telerik.Reporting.Table
    Friend WithEvents textBox36 As Telerik.Reporting.TextBox
    Friend WithEvents textBox38 As Telerik.Reporting.TextBox
    Friend WithEvents textBox40 As Telerik.Reporting.TextBox
    Friend WithEvents textBox44 As Telerik.Reporting.TextBox
    Friend WithEvents textBox46 As Telerik.Reporting.TextBox
    Friend WithEvents textBox50 As Telerik.Reporting.TextBox
    Friend WithEvents textBox254 As Telerik.Reporting.TextBox
    Friend WithEvents textBox35 As Telerik.Reporting.TextBox
    Friend WithEvents textBox37 As Telerik.Reporting.TextBox
    Friend WithEvents textBox39 As Telerik.Reporting.TextBox
    Friend WithEvents textBox49 As Telerik.Reporting.TextBox
    Friend WithEvents textBox26 As Telerik.Reporting.TextBox
    Friend WithEvents textBox43 As Telerik.Reporting.TextBox
    Friend WithEvents textBox45 As Telerik.Reporting.TextBox
    Friend WithEvents table2 As Telerik.Reporting.Table
    Friend WithEvents textBox52 As Telerik.Reporting.TextBox
    Friend WithEvents textBox53 As Telerik.Reporting.TextBox
    Friend WithEvents textBox54 As Telerik.Reporting.TextBox
    Friend WithEvents textBox56 As Telerik.Reporting.TextBox
    Friend WithEvents textBox57 As Telerik.Reporting.TextBox
    Friend WithEvents textBox59 As Telerik.Reporting.TextBox
    Friend WithEvents textBox60 As Telerik.Reporting.TextBox
    Friend WithEvents textBox61 As Telerik.Reporting.TextBox
    Friend WithEvents textBox62 As Telerik.Reporting.TextBox
    Friend WithEvents textBox63 As Telerik.Reporting.TextBox
    Friend WithEvents textBox65 As Telerik.Reporting.TextBox
    Friend WithEvents textBox66 As Telerik.Reporting.TextBox
    Friend WithEvents panel2 As Telerik.Reporting.Panel
    Friend WithEvents textBox237 As Telerik.Reporting.TextBox
    Friend WithEvents textBox238 As Telerik.Reporting.TextBox
    Friend WithEvents textBox239 As Telerik.Reporting.TextBox
    Friend WithEvents textBox242 As Telerik.Reporting.TextBox
    Friend WithEvents textBox241 As Telerik.Reporting.TextBox
    Friend WithEvents textBox240 As Telerik.Reporting.TextBox
    Friend WithEvents textBox245 As Telerik.Reporting.TextBox
    Friend WithEvents textBox244 As Telerik.Reporting.TextBox
    Friend WithEvents textBox243 As Telerik.Reporting.TextBox
    Friend WithEvents textBox248 As Telerik.Reporting.TextBox
    Friend WithEvents textBox247 As Telerik.Reporting.TextBox
    Friend WithEvents textBox246 As Telerik.Reporting.TextBox
    Friend WithEvents textBox249 As Telerik.Reporting.TextBox
    Friend WithEvents textBox250 As Telerik.Reporting.TextBox
    Friend WithEvents textBox251 As Telerik.Reporting.TextBox
    Friend WithEvents textBox252 As Telerik.Reporting.TextBox
    Friend WithEvents table3 As Telerik.Reporting.Table
    Friend WithEvents textBox31 As Telerik.Reporting.TextBox
    Friend WithEvents textBox32 As Telerik.Reporting.TextBox
    Friend WithEvents textBox2 As Telerik.Reporting.TextBox
    Friend WithEvents textBox29 As Telerik.Reporting.TextBox
    Friend WithEvents pageFooterSection1 As Telerik.Reporting.PageFooterSection
End Class