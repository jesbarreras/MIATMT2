Imports Telerik.WinControls
Imports Telerik.WinControls.UI

Public Class FrmProdOutputDailyMorningReport

    Private itemCode As String
    Private forMessage As MsgBoxInfo
    Private forBSS As ForProdOutBSS
    Private dtData As DataTable
    Private loadFG As DataTable
    Private loadNewLine As DataTable
    Private reportIds As String
    Private report As String
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        forMessage = New MsgBoxInfo
        forBSS = New ForProdOutBSS
    End Sub
    Private Sub FrmProdOutputDailyMorningReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        dtpDate.Value = Date.Now
        DTProdNewLine = Slipknot.dbSelectManual("SELECT * FROM tblProdOutputNewLine WHERE (ISNULL(fldStatus) OR fldStatus <> 'DELETED')")
        DTProdHourlyStat = Slipknot.dbSelectManual("SELECT * FROM tblProdOutputNewLineHourlyStat ")
        DTProdDefects = Slipknot.dbSelectManual("SELECT * FROM tblProdOutputNewLineDefects WHERE (ISNULL(fldStatus) OR fldStatus <> 'DELETED')")
        DTMorningData = Slipknot.dbSelectManual("SELECT * FROM tblProdOutNewLineMorningReportData")
        DTProdDefectsName = Slipknot.dbSelectManual("SELECT * FROM tblProdOutputNewLineDefectsMidPost")
        DTProdSummary = Slipknot.dbSelectManual("SELECT fldSummaryId, fldId,fldGoodQty,fldForReport,fldHourlyStatType,fldOptTime,fldStartUp,fldPlannedDownTime, fldUnPlannedDownTime FROM tblProdOutputNewLineSummary WHERE fldForReport <> 0")
        DTProdSummary2 = Slipknot.dbSelectManual("SELECT fldSummaryId, fldId,fldGoodQty,fldForReport,fldHourlyStatType,fldOptTime,fldStartUp,fldPlannedDownTime, fldUnPlannedDownTime FROM tblProdOutputNewLineSummary ")

    End Sub

    Private Sub txtNoOfPersonPCB_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNoOfPersonPost.KeyPress, txtNoOfPersonPCB.KeyPress, txtNoOfPersonMiddle.KeyPress
        Dim DecimalSeparator As String = Application.CurrentCulture.NumberFormat.NumberDecimalSeparator
        e.Handled = Not (Char.IsDigit(e.KeyChar) Or
                         Asc(e.KeyChar) = 8 Or
                         (e.KeyChar = DecimalSeparator And sender.Text.IndexOf(DecimalSeparator) = -1))
    End Sub

    Private Sub txtTargetPpmFinal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtTargetPpmPCB.KeyPress, txtTargetPpmMiddle.KeyPress, txtTargetPpmInProcess.KeyPress, txtTargetPpmFinal.KeyPress, txtTargetOptPost.KeyPress, txtTargetOptPCB.KeyPress, txtTargetOptMiddle.KeyPress, txtTargetCyclePost.KeyPress, txtTargetCyclePCB.KeyPress, txtTargetCycleMiddle.KeyPress, txtStandTimePost.KeyPress, txtStandTimePCB.KeyPress, txtStandTimeMiddle.KeyPress, txtPlanPost.KeyPress, txtPlanPCB.KeyPress, txtPlanMiddle.KeyPress
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub btnReport_Click(sender As Object, e As EventArgs) Handles btnReport.Click


        Dim SplitId As String() = GetListId().Split(","c)
        If ddlLine.Text <> "" Then

            'For Each row As String In SplitId

            '    Slipknot.addParameter("parFG", GetNewLineFG(row))
            '    Dim dtData As DataTable = Slipknot.dbSelect("SP_SelectProdOutputMorningData")

            '    Slipknot.addParameter("MainID", row)
            '    Slipknot.addParameter("parDate", dtpDate.Value)
            '    Slipknot.addParameter("parLine", GetLine(row))
            '    Slipknot.addParameter("parTagerPpmPCB", forBSS.GetValueOrDefault(dtData, "fldTargetPpmPCB", 0))
            '    Slipknot.addParameter("parTagerPpmInProcess", forBSS.GetValueOrDefault(dtData, "fldTargetPpmInProcess", 0))
            '    Slipknot.addParameter("parTagerPpmFinal", forBSS.GetValueOrDefault(dtData, "fldTargetPpmFinal", 0))
            '    Slipknot.addParameter("parTargetOptPCB", forBSS.GetValueOrDefault(dtData, "fldTargetOptPCB", 0))
            '    Slipknot.addParameter("parTargetOptPost", forBSS.GetValueOrDefault(dtData, "fldTargetOptPost", 0))
            '    Slipknot.addParameter("parPlanPCB", forBSS.GetValueOrDefault(dtData, "fldPlanPCB", 0))
            '    Slipknot.addParameter("parPlanPost", forBSS.GetValueOrDefault(dtData, "fldPlanPost", 0))
            '    Slipknot.addParameter("parStandTimePCB", forBSS.GetValueOrDefault(dtData, "fldStandTimePCB", 0))
            '    Slipknot.addParameter("parStandTimePost", forBSS.GetValueOrDefault(dtData, "fldStandTimePost", 0))
            '    Slipknot.addParameter("parTargetCyclePCB", forBSS.GetValueOrDefault(dtData, "fldTargetCyclePCB", 0))
            '    Slipknot.addParameter("parTargetCyclePost", forBSS.GetValueOrDefault(dtData, "fldTargetCyclePost", 0))
            '    Slipknot.addParameter("parNoOfPersonPCB", forBSS.GetValueOrDefault(dtData, "fldNoOfPersonPCB", 0))
            '    Slipknot.addParameter("parNoOfPersonPost", forBSS.GetValueOrDefault(dtData, "fldNoOfPersonPost", 0))
            '    Slipknot.dbAED("SP_InsertUpdateBSSDailyMorningReport")

            'Next

            Slipknot.addParameter("parDate", dtpDate.Value)
            Slipknot.addParameter("parLine", ddlLine.Text)
            Dim selectId As DataTable = Slipknot.dbSelect("SP_SelectProdOutputExistingReportID")

            If selectId.Rows(0).Item("fldReportId") <> "0" Then

                Dim result As Tuple(Of String, String) = returnIdAndFG()
                reportIds = result.Item1
                Dim fgs As String = result.Item2

                Slipknot.addParameter("parDate", dtpDate.Value)
                Slipknot.addParameter("parLine", ddlLine.Text)
                Dim selectId3 As DataTable = Slipknot.dbSelect("SP_SelectProdOutputReportID2")

                globalVariables.reportType = "MorningReportBSS"
                idReports = reportIds
                flditemCode = fgs
                formattedDate = dtpDate.Value.ToString("yyyy-MM-dd")
                MsgBox($"{reportIds} {fgs} {dtpDate.Value.ToString("yyyy-MM-dd")}")
                line = ddlLine.Text
                Dim frm As New FrmReport
                frm.Show()
            Else
                forMessage.GetErrorMsg("The daily report doesn't exist!")
            End If

        End If


        Query()


    End Sub

    Private Sub dtpDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpDate.ValueChanged
        If ddlLine.Text <> "" Then
            ddlItemCode.Enabled = True
            loadDefectList()

        Else
            ddlItemCode.Enabled = False
        End If

    End Sub

    Private Sub loadDefectList()

        Dim result As Tuple(Of String, String) = returnIdAndFG()
        Dim reportIds As String = result.Item1
        Dim fgs As String = result.Item2

        Slipknot.addParameter("parDefectIDs", reportIds)
        loadFG = Slipknot.dbSelect("SP_SelectProdDailyReportFG")

        ddlItemCode.DataSource = loadFG
        ddlItemCode.DisplayMember = "fldFG"
        ddlItemCode.ValueMember = "fldFG"
        ddlItemCode.AutoCompleteDataSource = loadFG
        ddlItemCode.AutoCompleteMode = AutoCompleteMode.Append
        ddlItemCode.AutoCompleteDisplayMember = "fldFG"
        ddlItemCode.AutoCompleteValueMember = "fldFG"

    End Sub

    Function returnIdAndFG() As Tuple(Of String, String)
        Slipknot.addParameter("parDate", dtpDate.Value)
        Slipknot.addParameter("parLine", ddlLine.Text)
        Dim selectId2 As DataTable = Slipknot.dbSelect("SP_SelectProdOutputExistingReportID")

        Dim report As String = ""
        Dim fg As String = ""

        For i As Integer = 0 To selectId2.Rows.Count - 1
            If report = "" Then
                report = selectId2.Rows(i).Item("fldReportId")
                fg = If(selectId2.Rows(i).Item("fldItemCode") = "FG704" Or selectId2.Rows(i).Item("fldItemCode") = "FG737", "FG704", selectId2.Rows(i).Item("fldItemCode"))
            Else
                report = String.Format("{0},{1}", report, selectId2.Rows(i).Item("fldReportId"))
                If Not fg.Contains(selectId2.Rows(i).Item("fldItemCode")) AndAlso selectId2.Rows(i).Item("fldItemCode") <> "FG737" Then
                    fg = $"{fg},{selectId2.Rows(i).Item("fldItemCode")}"
                End If
            End If
        Next

        Return Tuple.Create(report, fg)
    End Function

    Private Sub ddlLine_TextChanged(sender As Object, e As EventArgs) Handles ddlLine.TextChanged
        If ddlLine.Text <> "" Then

            ddlItemCode.Enabled = True
            loadDefectList()

        Else
            ddlItemCode.Enabled = False
        End If
    End Sub

    Private Sub ddlItemCode_TextChanged(sender As Object, e As EventArgs) Handles ddlItemCode.TextChanged

        Slipknot.addParameter("parLine", ddlLine.Text)
        Slipknot.addParameter("parFG", ddlItemCode.Text)
        Slipknot.addParameter("parDate", dtpDate.Value)
        Dim dtDataRecord As DataTable = Slipknot.dbSelect("SP_SelectDailyReportDataRecord")

        Slipknot.addParameter("parFG", ddlItemCode.Text)
        Dim dtData As DataTable = Slipknot.dbSelect("SP_SelectProdOutputMorningData")

        If dtDataRecord.Rows.Count <> 0 Then
            txtTargetPpmPCB.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldTargetPpmPCB", 0)
            txtTargetPpmMiddle.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldTargetPpmMiddle", 0)
            txtTargetPpmInProcess.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldTargetPpmInProcess", 0)
            txtTargetPpmFinal.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldTargetPpmFinal", 0)
            txtPlanPCB.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldPlanPCB", 0)
            txtPlanMiddle.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldPlanMiddle", 0)
            txtPlanPost.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldPlanPost", 0)
            txtTargetOptPCB.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldTargetOptPCB", 0)
            txtTargetOptMiddle.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldTargetOptMiddle", 0)
            txtTargetOptPost.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldTargetOptPost", 0)
            txtNoOfPersonPCB.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldNoOfPersonPCB", 0)
            txtNoOfPersonMiddle.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldNoOfPersonMiddle", 0)
            txtNoOfPersonPost.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldNoOfPersonPost", 0)
            txtTargetCyclePCB.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldTargetCyclePCB", 0)
            txtTargetCycleMiddle.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldTargetCycleMiddle", 0)
            txtTargetCyclePost.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldTargetCyclePost", 0)
            txtStandTimePCB.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldStandTimePCB", 0)
            txtStandTimeMiddle.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldStandTimeMiddle", 0)
            txtStandTimePost.Text = forBSS.GetValueOrDefault(dtDataRecord, "fldStandTimePost", 0)

            report = "1"

        ElseIf dtData.Rows.Count <> 0 Then
            txtId.Text = forBSS.GetValueOrDefault(dtData, "fldDataId", 0)
            txtTargetPpmPCB.Text = forBSS.GetValueOrDefault(dtData, "fldTargetPpmPCB", 0)
            txtTargetPpmMiddle.Text = forBSS.GetValueOrDefault(dtData, "fldTargetPpmMiddle", 0)
            txtTargetPpmInProcess.Text = forBSS.GetValueOrDefault(dtData, "fldTargetPpmInProcess", 0)
            txtTargetPpmFinal.Text = forBSS.GetValueOrDefault(dtData, "fldTargetPpmFinal", 0)
            txtPlanPCB.Text = forBSS.GetValueOrDefault(dtData, "fldPlanPCB", 0)
            txtPlanMiddle.Text = forBSS.GetValueOrDefault(dtData, "fldPlanMiddle", 0)
            txtPlanPost.Text = forBSS.GetValueOrDefault(dtData, "fldPlanPost", 0)
            txtTargetOptPCB.Text = forBSS.GetValueOrDefault(dtData, "fldTargetOptPCB", 0)
            txtTargetOptMiddle.Text = forBSS.GetValueOrDefault(dtData, "fldTargetOptMiddle", 0)
            txtTargetOptPost.Text = forBSS.GetValueOrDefault(dtData, "fldTargetOptPost", 0)
            txtNoOfPersonPCB.Text = forBSS.GetValueOrDefault(dtData, "fldNoOfPersonPCB", 0)
            txtNoOfPersonMiddle.Text = forBSS.GetValueOrDefault(dtData, "fldNoOfPersonMiddle", 0)
            txtNoOfPersonPost.Text = forBSS.GetValueOrDefault(dtData, "fldNoOfPersonPost", 0)
            txtTargetCyclePCB.Text = forBSS.GetValueOrDefault(dtData, "fldTargetCyclePCB", 0)
            txtTargetCycleMiddle.Text = forBSS.GetValueOrDefault(dtData, "fldTargetCycleMiddle", 0)
            txtTargetCyclePost.Text = forBSS.GetValueOrDefault(dtData, "fldTargetCyclePost", 0)
            txtStandTimePCB.Text = forBSS.GetValueOrDefault(dtData, "fldStandTimePCB", 0)
            txtStandTimeMiddle.Text = forBSS.GetValueOrDefault(dtData, "fldStandTimeMiddle", 0)
            txtStandTimePost.Text = forBSS.GetValueOrDefault(dtData, "fldStandTimePost", 0)

            report = "2"
        Else
            SetTextBoxesToZero(txtTargetPpmPCB, txtTargetPpmMiddle, txtTargetPpmInProcess, txtTargetPpmFinal, txtPlanPCB, txtPlanMiddle, txtPlanPost, txtTargetOptPCB, txtTargetOptMiddle, txtTargetOptPost,
                               txtNoOfPersonPCB, txtNoOfPersonMiddle, txtNoOfPersonPost, txtTargetCyclePCB, txtTargetCycleMiddle, txtTargetCyclePost, txtStandTimePCB, txtStandTimeMiddle, txtStandTimePost)
        End If
    End Sub

    Private Sub SetTextBoxesToZero(ParamArray textBoxes() As RadTextBox)
        For Each textBox As RadTextBox In textBoxes
            textBox.Text = "0"
        Next
    End Sub

    Private Sub btnSaveData_Click(sender As Object, e As EventArgs) Handles btnSaveData.Click

        Slipknot.addParameter("D1", globalVariables.ReportParDateSummary)
        Dim dtIdByDate As DataTable = Slipknot.dbSelect("SP_SelectIdByDate")

        Slipknot.addParameter("parDate", dtpDate.Value)
        Slipknot.addParameter("parLine", ddlLine.Text)
        Dim selectId2 As DataTable = Slipknot.dbSelect("SP_SelectProdOutputExistingReportID")

        For Each row As DataRow In selectId2.Rows
            If row("fldItemCode").ToString = ddlItemCode.Text Then
                Slipknot.addParameter("parId", row("fldReportId"))
                Slipknot.addParameter("parLine", ddlLine.Text)
                Slipknot.addParameter("parFG", row("fldItemCode"))
                Slipknot.addParameter("parDate", dtpDate.Value)
                Slipknot.addParameter("parTagerPpmPCB", txtTargetPpmPCB.Text)
                Slipknot.addParameter("parTagerPpmMiddle", txtTargetPpmMiddle.Text)
                Slipknot.addParameter("parTagerPpmInProcess", txtTargetPpmInProcess.Text)
                Slipknot.addParameter("parTagerPpmFinal", txtTargetPpmFinal.Text)

                Slipknot.addParameter("parTargetOptPCB", txtTargetOptPCB.Text)
                Slipknot.addParameter("parTargetOptMiddle", txtTargetOptMiddle.Text)
                Slipknot.addParameter("parTargetOptPost", txtTargetOptPost.Text)

                Slipknot.addParameter("parPlanPCB", txtPlanPCB.Text)
                Slipknot.addParameter("parPlanMiddle", txtPlanMiddle.Text)
                Slipknot.addParameter("parPlanPost", txtPlanPost.Text)

                Slipknot.addParameter("parStandTimePCB", txtStandTimePCB.Text)
                Slipknot.addParameter("parStandTimeMiddle", txtStandTimeMiddle.Text)
                Slipknot.addParameter("parStandTimePost", txtStandTimePost.Text)

                Slipknot.addParameter("parTargetCyclePCB", txtTargetCyclePCB.Text)
                Slipknot.addParameter("parTargetCycleMiddle", txtTargetCycleMiddle.Text)
                Slipknot.addParameter("parTargetCyclePost", txtTargetCyclePost.Text)

                Slipknot.addParameter("parNoOfPersonPCB", txtNoOfPersonPCB.Text)
                Slipknot.addParameter("parNoOfPersonMiddle", txtNoOfPersonMiddle.Text)
                Slipknot.addParameter("parNoOfPersonPost", txtNoOfPersonPost.Text)
                Slipknot.dbAED("SP_UpdateProdOutputMorningData") '//Update and Insert the data

                RadMessageBox.SetThemeName("VisualStudio2012Dark")
                RadMessageBox.Show("The data save successfully!", "SUCCESS", MessageBoxButtons.OK, RadMessageIcon.Info)
            End If
        Next


    End Sub

    Public DTProdNewLine As DataTable
    Public DTProdHourlyStat As DataTable
    Public DTProdDefects As DataTable
    Public DTProdDefectsName As DataTable
    Public DTMorningData As DataTable
    Public DTProdSummary As DataTable
    Public DTProdSummary2 As DataTable
    Public DTProdDailyData As DataTable

    Public parIdList As String
    Public HourlyStatType As String
    Public parFG As String
    Public parDate As String
    Public parLine As String
    Public id As String = ""

    Private Sub Query()

        Slipknot.addParameter("D1", dtpDate.Value)
        Dim dtIdByDate As DataTable = Slipknot.dbSelect("SP_SelectIdByDate")

        For Each row As DataRow In dtIdByDate.Rows
            parIdList = If(parIdList = "", $"{row("fldId")}", $"{parIdList},{row("fldId")}")
        Next

        parLine = ddlLine.Text
        parDate = dtpDate.Value


        Slipknot.addParameter("parId", parIdList)
        Dim reportSummary = Slipknot.dbSelect("SP_SelectDailyReportSummary")

        Slipknot.addParameter("parId", parIdList)
        Slipknot.dbAED("SP_DeleteBSSSummary")

        For Each row As DataRow In reportSummary.Rows
            Slipknot.addParameter("parId", row("fldBSSID"))
            Slipknot.addParameter("parDate", row("fldDate"))
            Slipknot.addParameter("parShift", row("fldShift"))
            Slipknot.addParameter("parPartName", row("fldPartName"))
            Slipknot.addParameter("parLine", row("fldLine"))
            Slipknot.addParameter("parDefectQty", row("fldDefectQTY"))
            Slipknot.addParameter("parProcessName", row("fldProcessDefect"))
            Slipknot.addParameter("parDefectCategory", row("fldDefectCategory"))
            Slipknot.addParameter("parProcessCode", row("fldHourlyType"))
            Slipknot.addParameter("parTotalGoodQTY", F_GetBSSTotalGoodQtyhourly(2, row("fldItemCode"), row("fldLine")))
            Slipknot.addParameter("parMTDDefect", GetDefectsMTD("POST,MIDDLE,XRAY", GetFG(row("fldItemCode")), row("fldLine")))
            Slipknot.addParameter("parMTDGrandDefect", GetDefectsAllMTD("POST,MIDDLE,XRAY", row("fldLine")))
            Slipknot.addParameter("parAOprTime", row("fldAOprTime"))
            Slipknot.addParameter("parStartUp", row("fldStartUp"))
            Slipknot.addParameter("parPlanDowntime", row("fldPlanDowntime"))
            Slipknot.addParameter("parUnplanDowntime", row("fldUnPlanDowntime"))
            Slipknot.dbAED("SP_InsertBSSSummary")
        Next

        Slipknot.addParameter("D1", dtpDate.Value)
        Dim dtTMTGoodQty As DataTable = Slipknot.dbSelect("SP_SelectTMTGoodQtyForSummary")

        Slipknot.addParameter("parDate", dtpDate.Value)
        Dim dtDeleteQty = Slipknot.dbSelect("SP_BSS_DeleteMTDGoodProdOutputSummary")

        For Each row As DataRow In dtTMTGoodQty.Rows
            Slipknot.addParameter("parGoodQTY", row("fldGoodQTY"))
            Slipknot.addParameter("parLine", row("fldLine"))
            Slipknot.addParameter("parDate", row("fldDate"))
            Slipknot.addParameter("parPartname", row("fldPartName"))
            Slipknot.dbAED("SP_BSS_InsertMTDGoodProdOutputSummary")
        Next
        parIdList = ""
        'MsgBox(DTProdNewLine.Rows.Count)


    End Sub

    Public Function F_GetBSSTotalGoodQtyhourly(reportId As Integer, itemCode As String, line As String) As Integer
        Dim amountTotal = (
                            From summary In DTProdSummary.AsEnumerable()
                            Join lineData In DTProdNewLine.AsEnumerable() On summary.Field(Of Object)("fldId") Equals lineData.Field(Of Object)("fldId")
                            Where summary.Field(Of Integer)("fldForReport") = reportId AndAlso
                                  parIdList.Contains(Convert.ToString(summary.Field(Of Object)("fldId"))) AndAlso
                                  GetFG(itemCode).Contains(Convert.ToString(lineData.Field(Of Object)("fldItemCode"))) AndAlso
                                  lineData.Field(Of String)("fldLine") = line
                            Group summary By summary = summary.Field(Of String)("fldHourlyStatType") Into Group
                            Select New With
                            {
                                .GoodQty = Group.Sum(Function(v) If(v.Field(Of Integer?)("fldGoodQty"), v.Field(Of Integer)("fldGoodQty"), 0))
                            }
                        ).ToList()


        Return amountTotal(0).GoodQty
    End Function

    Public Function GetDefectsAllMTD(hourly As String, line As String) As Integer
        Dim pcbfldQty = (From summary In DTProdSummary2.AsEnumerable()
                         Join defects In DTProdDefects.AsEnumerable() On summary.Field(Of Object)("fldSummaryId") Equals defects.Field(Of Object)("fldSummaryId")
                         Join newLine In DTProdNewLine.AsEnumerable() On summary.Field(Of Object)("fldId") Equals newLine.Field(Of Object)("fldId")
                         Where hourly.Contains(Convert.ToString(defects.Field(Of String)("fldHourlyType"))) AndAlso
                                  newLine.Field(Of DateTime)("fldDate").Month = Convert.ToDateTime(parDate).Month AndAlso
                                  newLine.Field(Of DateTime)("fldDate") <= Convert.ToDateTime(parDate) AndAlso
                                  newLine.Field(Of String)("fldLine") = line
                         Select defects.Field(Of Integer)("fldQty")
                        ).Sum()

        Return pcbfldQty
    End Function
    Public Function GetDefectsMTDPerLine(hourly As String, itemCode As String) As Integer
        Dim pcbfldQty = (From summary In DTProdSummary2.AsEnumerable()
                         Join defects In DTProdDefects.AsEnumerable() On summary.Field(Of Object)("fldSummaryId") Equals defects.Field(Of Object)("fldSummaryId")
                         Join newLine In DTProdNewLine.AsEnumerable() On summary.Field(Of Object)("fldId") Equals newLine.Field(Of Object)("fldId")
                         Where hourly.Contains(Convert.ToString(defects.Field(Of String)("fldHourlyType"))) AndAlso
                                  GetFG(itemCode).Contains(Convert.ToString(newLine.Field(Of String)("fldItemCode"))) AndAlso
                                  newLine.Field(Of DateTime)("fldDate").Month = Convert.ToDateTime(parDate).Month AndAlso
                                  newLine.Field(Of DateTime)("fldDate") <= Convert.ToDateTime(parDate) AndAlso
                                  newLine.Field(Of String)("fldLine") = parLine
                         Select defects.Field(Of Integer)("fldQty")
                        ).Sum()

        Return pcbfldQty
    End Function



    Public Function GetDefectsMTD(hourly As String, itemCode As String, line As String) As Integer
        Dim pcbfldQty = (From summary In DTProdSummary2.AsEnumerable()
                         Join defects In DTProdDefects.AsEnumerable() On summary.Field(Of Object)("fldSummaryId") Equals defects.Field(Of Object)("fldSummaryId")
                         Join newLine In DTProdNewLine.AsEnumerable() On summary.Field(Of Object)("fldId") Equals newLine.Field(Of Object)("fldId")
                         Where hourly.Contains(Convert.ToString(defects.Field(Of String)("fldHourlyType"))) AndAlso
                                  GetFG(itemCode).Contains(Convert.ToString(newLine.Field(Of String)("fldItemCode"))) AndAlso
                                  newLine.Field(Of DateTime)("fldDate").Month = Convert.ToDateTime(parDate).Month AndAlso
                                  newLine.Field(Of DateTime)("fldDate") <= Convert.ToDateTime(parDate) AndAlso
                                  newLine.Field(Of String)("fldLine") = line
                         Select defects.Field(Of Integer)("fldQty")
                        ).Sum()

        Return pcbfldQty
    End Function

    Public Function GetLine(id As String) As String
        Dim GetNewLine = (From newLine In DTProdNewLine.AsEnumerable()
                          Where Convert.ToString(newLine.Field(Of Object)("fldId")) = id
                          Select New With
                          {
                            .Line = newLine.Field(Of String)("fldLine")
                          }).ToList()

        Return GetNewLine(0).Line
    End Function

    Public Function GetListId() As String
        Dim reportIds As String = ""
        Dim GetNewLine = (From newLine In DTProdNewLine.AsEnumerable()
                          Where Convert.ToDateTime(newLine.Field(Of Object)("fldDate")) = dtpDate.Value
                          Select New With
                          {
                            .Id = newLine.Field(Of Object)("fldId")
                          }).ToList()


        For i As Integer = 0 To GetNewLine.Count - 1
            reportIds = If(reportIds = "", $"{GetNewLine(i).Id}", $"{reportIds},{GetNewLine(i).Id}")
        Next
        Return reportIds
    End Function

    Public Function GetNewLineFG(id As String) As String
        Dim GetFG = (From newLine In DTProdNewLine.AsEnumerable()
                     Where Convert.ToString(newLine.Field(Of Object)("fldId")) = id
                     Select New With
                    {
                        .NewLineFg = newLine.Field(Of String)("fldItemCode")
                    }).ToList()

        Return GetFG(0).NewLineFg
    End Function



    Public Function GetFG(fg As String) As String
        fg = If(fg = "FG704" Or fg = "FG737", "FG704,FG737", fg)
        Return fg
    End Function




End Class
