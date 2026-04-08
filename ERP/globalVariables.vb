Imports MySql.Data.MySqlClient
Imports Telerik.Reporting
Imports System.Data.SqlClient
Module globalVariables

    Public ConnString As String = "server=" & My.Settings.setServerHost & ";" & "uid=" & My.Settings.setDBUID & ";" & "pwd=" & My.Settings.setDBPWD & ";" & "Convert Zero Datetime=True;" & "database=" & My.Settings.setDBName & ";SslMode=None"
    Public ConnStringMH As String = "server=192.168.191.252;uid=feap;pwd=45|iF$;Convert Zero Datetime=True;database=dbManHour;"
    Public ConnStringLCS As String = "server=192.168.191.252;uid=feap;pwd=45|iF$;Convert Zero Datetime=True;database=dbLotProducer;"
    Public ConnStringEmp As String = "server=192.168.191.252;uid=feap;pwd=45|iF$;Convert Zero Datetime=True;database=dbHRMSlive;"
    Public ConnSAP As String = "Server=192.168.191.48;Database=Furukawa_Live2022;User Id=SA;Password=FURUK@w@SQL@dmin"

    Public myParamSAP As New List(Of SqlParameter)
    Public myCmdSAP As New SqlCommand
    Public aedTypeSAP As Integer = 0
    Public myAdapterSAP As New SqlDataAdapter

    Public currentUser As DataRow = Nothing

    Public myParam As New List(Of MySqlParameter)
    Public myCmd As New MySqlCommand
    Public myAdapter As New MySqlDataAdapter

    Public dtReportData As DataTable

    Public delay As Integer = 50

    Public publicText As String
    Public publicText2 As String

    Public illegalChar As String = "'""`^"

    Public aedType As Integer = 0

    Public reportType As String

    Public confirmCode As Boolean = False

    Public errorMessage As String

    Public dtPickedData As New DataTable

    Public poBase As Boolean = False

    Public kanbanType As String

    Public currentSelectedId As Integer = Nothing

    Public myReportParam As New List(Of Parameter)

    Public dtLayerSRC As New DataTable
    Public dtLayer1 As New DataTable
    Public dtLayer2 As New DataTable
    Public dtLayer3 As New DataTable
    Public dtLayer4 As New DataTable
    Public dtLayer5 As New DataTable
    Public dtLayer6 As New DataTable
    Public dtLayer7 As New DataTable
    Public dtLayer8 As New DataTable

    '---------BSS Production output group
    Public MainID As String
    Public POSPExist As String
    Public BSSProdOutputAction As String
    Public FGNoSelected As String
    Public ShiftSelect As String
    Public BSSSampleCategory As String
    Public BSSItemCode As String
    Public BSSMainProcess As String
    Public BSSAProcess As String
    Public BFID As String
    Public BSSItemSub As String
    'Public SRCReportType As String

    Public ReportParDate As Date
    Public ReportRPTLine As String


    Public ReportParDateSummary As Date

    '---------SRC Daily Report
    Public DailyRepID As Integer
    Public ModelLine As Integer
    Public ModelCode As String
    Public DailyRepShift As String
    Public DailyRepEditTimePart As String
    Public DailyRepNewOPTime As Integer
    Public AssyDownTimeID As Integer
    Public AssyDownTimeModel As String
    Public AssyDownTimeLine As String
    Public AssyDownTimeDate As Date
    Public AssyDownTimeShift As String
    'Public SRCReportType As String
    Public DailyReportModelZwei As String
    Public DailyReportDateZwei As String
    Public DailyReportModel As String
    Public SRCSyncModel As String
    Public SRCSyncDate As Date
    Public SRCSyncShift As String
    Public SRCSyncLine As Integer
    Public SRCSyncID As Integer
    Public ReworkID As Integer
    Public SRCReportSeparate As String
    Public DailyReportDate As Date
    Public TestDT As DataTable
    Public FWGroup As Integer = 0
    Public ModelLineWelding As Integer
    Public FgNo As String
    'Sales Report

    Public SalesReportMonth As Integer
    Public SalesReportYear As Integer
    Public SalesReportCustCode As Integer
    Public SalesReportCustName As String

    Public XpointMain As Integer
    Public YpointMain As Integer

    'Andon Report

    Public AndonReportID As Integer
    Public AndonModelType
    Public EnterPassEmployeeNo As String

    Public Test2 As String

    '---------Down Time Report
    Public DowntimeType As String

    '--------- DailyReport Params<Start>
    '--------- Welding<Start>
    Public parDRID As Integer
    Public parType As String
    Public parModel As String
    Public parLine As Integer
    Public parDate As Date
    Public parLotNo As String
    Public parShift As String
    Public parGroup As String
    Public parTeamLeader As String
    Public parPartName1 As String
    Public parPartName2 As String
    Public parWeldingNo1 As String
    Public parWeldingNo2 As String
    Public parLot1 As String
    Public parLot2 As String
    Public parLot3 As String
    Public parLot4 As String
    Public parLot5 As String
    Public parGoodQty1 As Integer
    Public parGoodQty2 As Integer
    '--------- Welding<End>
    '--------- DailyReport Params<End>

    'TMT 003 Daily Report

    Public shift As String
    Public FgCode As String
    Public ProdOutputId As String
    Public HourlyStatType As String
    Public HeaderName As String
    Public OverTimeOrEdit As String
    Public CheckBy As String
    Public PCBAssy As String
    Public SerialLabel As String
    Public PCBAssyCut
    Public lotForm As String
    Public CurrentPDB As String
    Public CurrentSerial As String
    Public CurrentPDBCut As String
    Public defectType As String
    Public fourM As String
    Public defectName As String
    Public quantity As String
    Public tmtLine As String
    Public linkTo As String
    Public PreviousValue As Integer
    Public PreviousStock As String
    Public lastDateEdited As DateTime
    Public tmtId As Integer
    Public partName As String
    'PostLot
    Public lot As String
    Public lot1 As String
    Public lot2 As String
    Public lot3 As String
    Public lot4 As String
    Public lot5 As String

    Public shiftEdit As String
    Public actualEdit As String
    Public checkbyEdit As String
    Public barcodeEdit As String
    Public remarksEdit As String
    Public SIDShiftEdit As String
    Public hourlyIdUrethane As String
    Public hourlyIdXRay As String
    Public hourlyIdPCB As String
    Public hourlyIdMiddle As String
    Public hourlyIdPost As String
    Public GetHourlyId As String
    Public GetStockId As String
    Public labelChange As String

    Public TimeShift As String ' Ex. 7:00 - : 8:00
    Public StockNum As String
    Public CurrentStockId As String
    Public CurrentLotId As String

    Public ProdEdit As String

    'Urethane Lot
    Public lowercase As String
    Public A3600 As String
    Public B3600 As String

    'For Lot data Transfer
    Public data As String
    Public data1 As String
    Public data2 As String
    Public data3 As String
    Public data4 As String
    Public data5 As String
    Public data6 As String

    Public hourlyType As String 'For Report in Urethane / Oven Curing

    Public CopyLotId As String

    'Public reportId As String
    'Public defectIDs As String
    Public formattedDate As String
    Public line As String
    Public ongoingPL As String

End Module
