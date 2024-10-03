Imports Telerik.WinControls.UI
Imports MySql.Data.MySqlClient
Imports Telerik.WinControls
Imports Org.BouncyCastle.Crypto
Imports Telerik.Reporting.Charting.Styles
Imports Telerik.WinForms.Controls.Spreadsheet.Dialogs
Imports Org.BouncyCastle.Crypto.Encodings
Imports Telerik.Pivot.Core
Imports System.Runtime.CompilerServices
Imports Telerik.WinControls.UI.Export.ExcelML

Public Class KillSwitch

    Shared Function addBSSAssyProcess(ByVal mainId As Integer, ByVal processCode As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblProdOutputSubProcess (fldMainId, fldProcessCode) VALUES (@fldMainId, @fldProcessCode)"
            myCmd.Parameters.AddWithValue("@fldMainId", mainId)
            myCmd.Parameters.AddWithValue("@fldProcessCode", processCode)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addLinePartition(ByVal mainId As Integer, ByVal dateFrom As DateTime, ByVal dateTo As DateTime) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblProdOutputPartition (fldMainId, fldFrom, fldTo) VALUES (@fldMainId, @fldFrom, @fldTo)"
            myCmd.Parameters.AddWithValue("@fldMainId", mainId)
            myCmd.Parameters.AddWithValue("@fldFrom", dateFrom)
            myCmd.Parameters.AddWithValue("@fldTo", dateTo)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addProdOutputGroup(ByVal title As String, ByVal recDate As Date, ByVal subLeader As String, ByVal teamLeader As String, ByVal whseCode As String, ByVal line As String, ByVal PartName As String, ByVal ItemCode As String, ByVal Shift As String, ByVal MaterialHandler As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblProductionOutputGroup (fldTitle, fldDate, fldSubLeader, fldTeamLeader, fldWhseCode, fldLine, fldDateAdded, fldAddedBy, fldPartName, fldItemCode, fldShift, fldMaterialHandler) VALUES (@fldTitle, @fldDate, @fldSubLeader, @fldTeamLeader, @fldWhseCode, @fldLine, @fldDateAdded, @fldAddedBy, @fldPartName, @fldItemCode, @fldShift, @fldMaterialHandler)"
            myCmd.Parameters.AddWithValue("@fldTitle", title)
            myCmd.Parameters.AddWithValue("@fldDate", recDate)

            If subLeader.TrimStart.TrimEnd = String.Empty Then
                myCmd.Parameters.AddWithValue("@fldSubLeader", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSubLeader", subLeader.TrimStart.TrimEnd)
            End If

            If teamLeader.TrimStart.TrimEnd = String.Empty Then
                myCmd.Parameters.AddWithValue("@fldTeamLeader", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldTeamLeader", teamLeader.TrimStart.TrimEnd)
            End If

            myCmd.Parameters.AddWithValue("@fldWhseCode", whseCode)
            myCmd.Parameters.AddWithValue("@fldLine", line)
            myCmd.Parameters.AddWithValue("@fldDateAdded", DateTime.Today)
            myCmd.Parameters.AddWithValue("@fldAddedBy", currentUser.Item("fldUsername"))
            myCmd.Parameters.AddWithValue("@fldPartName", PartName)
            myCmd.Parameters.AddWithValue("@fldItemCode", ItemCode)
            myCmd.Parameters.AddWithValue("@fldShift", Shift)
            myCmd.Parameters.AddWithValue("@fldMaterialHandler", MaterialHandler)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteProdOutputGroup(ByVal parIdArray As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblProductionOutputGroup WHERE fldId IN
                                (
                                SELECT fldId 
                                from
	                                (SELECT fldId FROM tblProductionOutputGroup WHERE FIND_IN_SET(fldId, @parIdArray) ) X
                                )"

            myCmd.Parameters.AddWithValue("@parIdArray", parIdArray)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addProdOutputGroupProc(ByVal fldMainId As Integer, ByVal fldProcessCode As String, ByVal fldNoOfPersons As Integer, ByVal fldLineTimePartition As String, ByVal fldAOprTime As Decimal, ByVal fldStartUp As Decimal, ByVal fldPlanDowntime As Decimal, ByVal fldUnPlanDowntime As Decimal, ByVal fldCustomer As String, ByVal fldFGNo As String, ByVal fldLotNo As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblProdOutputSubProcess (fldMainId, fldProcessCode, fldNoOfPersons, fldLineTimePartition, fldAOprTime, fldStartUp, fldPlanDowntime, fldUnPlanDowntime, fldCustomer, fldFGNo, fldLotNo, fldDateAdded, fldAddedBy) VALUES (@fldMainId, @fldProcessCode, @fldNoOfPersons, @fldLineTimePartition, @fldAOprTime, @fldStartUp, @fldPlanDowntime, @fldUnPlanDowntime, @fldCustomer, @fldFGNo, @fldLotNo, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldMainId", fldMainId)
            myCmd.Parameters.AddWithValue("@fldProcessCode", fldProcessCode)
            myCmd.Parameters.AddWithValue("@fldNoOfPersons", fldNoOfPersons)
            myCmd.Parameters.AddWithValue("@fldLineTimePartition", fldLineTimePartition)
            myCmd.Parameters.AddWithValue("@fldAOprTime", fldAOprTime)
            myCmd.Parameters.AddWithValue("@fldStartUp", fldStartUp)
            myCmd.Parameters.AddWithValue("@fldPlanDowntime", fldPlanDowntime)
            myCmd.Parameters.AddWithValue("@fldUnPlanDowntime", fldUnPlanDowntime)

            If fldCustomer = String.Empty Then
                myCmd.Parameters.AddWithValue("@fldCustomer", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldCustomer", fldCustomer)
            End If

            If fldFGNo = String.Empty Then
                myCmd.Parameters.AddWithValue("@fldFGNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldFGNo", fldFGNo)
            End If

            If fldLotNo = String.Empty Then
                myCmd.Parameters.AddWithValue("@fldLotNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldLotNo", fldLotNo)
            End If

            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", currentUser.Item("fldUsername"))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addActivity(ByVal activity As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblActivity (fldActivity, fldAddedBy, fldDateAdded) VALUES (@fldActivity, @fldAddedBy, @fldDateAdded)"
            myCmd.Parameters.AddWithValue("@fldActivity", activity.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function updateActivity(ByVal id As Integer, ByVal activity As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblActivity SET fldActivity = @fldActivity WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldActivity", activity.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addEntry(ByVal entry As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblEntry (fldEntry, fldAddedBy, fldDateAdded) VALUES (@fldEntry, @fldAddedBy, @fldDateAdded)"
            myCmd.Parameters.AddWithValue("@fldEntry", entry.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function updateEntry(ByVal id As Integer, ByVal entry As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblEntry SET fldEntry = @fldEntry WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldEntry", entry.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addTypeOfAmount(ByVal typeOfAmount As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblAmount (fldTypeOfAmount, fldAddedBy, fldDateAdded) VALUES (@fldTypeOfAmount, @fldAddedBy, @fldDateAdded)"
            myCmd.Parameters.AddWithValue("@fldTypeOfAmount", typeOfAmount.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function updateTypeOfAmount(ByVal id As Integer, ByVal typeOfAmount As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblAmount SET fldTypeOfAmount = @fldTypeOfAmount WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldTypeOfAmount", typeOfAmount.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addJournalEntry(ByVal amountType As Integer, ByVal entryType As Integer, ByVal activity As Integer, ByVal journalEntry As String, ByVal debitCode As String, ByVal creditCode As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblJE (fldAmountType, fldEntryType, fldActivity, fldJournalEntry, fldDebitAccountCode, fldCreditAccountCode, fldDateAdded, fldAddedBy) VALUE (@fldAmountType, @fldEntryType, @fldActivity, @fldJournalEntry, @fldDebitAccountCode, @fldCreditAccountCode, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldAmountType", amountType)
            myCmd.Parameters.AddWithValue("@fldEntryType", entryType)
            myCmd.Parameters.AddWithValue("@fldActivity", activity)
            myCmd.Parameters.AddWithValue("@fldJournalEntry", journalEntry.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDebitAccountCode", debitCode)
            myCmd.Parameters.AddWithValue("@fldCreditAccountCode", creditCode)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addProcAlloc(ByVal amountType As Integer, ByVal prodQty As Decimal, ByVal prodAmt As Decimal, ByVal salesQty As Decimal, ByVal endInvQty As Decimal, ByVal monthYear As Date) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblProcAlloc (fldAmountType, fldProdQty, fldProdAmt, fldSalesQty, fldEndInvQty, fldMonthYear, fldDateAdded, fldAddedBy) VALUE (@fldAmountType, @fldProdQty, @fldProdAmt, @fldSalesQty, @fldEndInvQty, @fldMonthYear, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldAmountType", amountType)
            myCmd.Parameters.AddWithValue("@fldProdQty", prodQty)
            myCmd.Parameters.AddWithValue("@fldProdAmt", prodAmt)
            myCmd.Parameters.AddWithValue("@fldSalesQty", salesQty)
            myCmd.Parameters.AddWithValue("@fldEndInvQty", endInvQty)
            myCmd.Parameters.AddWithValue("@fldMonthYear", monthYear)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addIMDailyReportHeader(ByVal id As String, ByVal drType As String, ByVal itemCode As String, ByVal recDate As Date, ByVal lotNo As String, ByVal group As String, ByVal machineCode As String, ByVal lineCode As String, ByVal tl1 As String, ByVal tl2 As String, ByVal tl3 As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDRH (fldId, fldType, fldItem, fldDate, fldLot, fldGroup, fldMachine, fldLine, fldTL1, fldTL2, fldTL3, fldDateAdded, fldAddedBy) VALUE (@fldId, @fldType, @fldItem, @fldDate, @fldLot, @fldGroup, @fldMachine, @fldLine, @fldTL1, @fldTL2, @fldTL3, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldType", drType)
            myCmd.Parameters.AddWithValue("@fldItem", itemCode)
            myCmd.Parameters.AddWithValue("@fldDate", recDate)
            myCmd.Parameters.AddWithValue("@fldLot", lotNo)
            myCmd.Parameters.AddWithValue("@fldGroup", group)
            myCmd.Parameters.AddWithValue("@fldMachine", machineCode)
            myCmd.Parameters.AddWithValue("@fldLine", lineCode)
            myCmd.Parameters.AddWithValue("@fldTL1", tl1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTL2", tl2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTL3", tl3.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteIMDailyReportHeader(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblDRH WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblDRMLE WHERE fldMainId = @fldMainId"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblDRDD WHERE fldMainId = @fldMainId"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblDRHPSM WHERE fldMainId = @fldMainId"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblDROD WHERE fldMainId = @fldMainId"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblDRRMLN WHERE fldMainId = @fldMainId"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblDRCSQ WHERE fldMainId = @fldMainId"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblDRDS WHERE fldMainId = @fldMainId"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblDRMSR WHERE fldMainId = @fldMainId"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDRManpowerAndLineEfficiency(ByVal id As Integer, ByVal shift As String, ByVal emp As String, ByVal status As Boolean, ByVal LTPStart As DateTime, ByVal LTPEnd As DateTime, ByVal operationTime As Decimal, ByVal interuptTime As Decimal, ByVal noOfPersons As Decimal, ByVal goodQty As Decimal, ByVal assyScrapQty As Decimal, ByVal sample1Qty As Decimal, ByVal sample2Qty As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDRMLE (fldMainId, fldShift, fldEmpNo, fldStatus, fldLTPStart, fldLTPEnd, fldOPRTime, fldInteruptTime, fldNoOfPersons, fldGoodQty, fldAssyScrapQty, fldSample1Qty, fldSample2Qty) VALUE (@fldMainId, @fldShift, @fldEmpNo, @fldStatus, @fldLTPStart, @fldLTPEnd, @fldOPRTime, @fldInteruptTime, @fldNoOfPersons, @fldGoodQty, @fldAssyScrapQty, @fldSample1Qty, @fldSample2Qty)"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldEmpNo", emp.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldStatus", status)
            myCmd.Parameters.AddWithValue("@fldLTPStart", LTPStart)
            myCmd.Parameters.AddWithValue("@fldLTPEnd", LTPEnd)
            myCmd.Parameters.AddWithValue("@fldOPRTime", operationTime)
            myCmd.Parameters.AddWithValue("@fldInteruptTime", interuptTime)
            myCmd.Parameters.AddWithValue("@fldNoOfPersons", noOfPersons)
            myCmd.Parameters.AddWithValue("@fldGoodQty", goodQty)
            myCmd.Parameters.AddWithValue("@fldAssyScrapQty", assyScrapQty)
            myCmd.Parameters.AddWithValue("@fldSample1Qty", sample1Qty)
            myCmd.Parameters.AddWithValue("@fldSample2Qty", sample2Qty)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDRDefects(ByVal id As Integer, ByVal defects As String, ByVal shift1 As Decimal, ByVal shift2 As Decimal, ByVal shift3 As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDRDD (fldMainId, fldDefects, fldShift1, fldShift2, fldShift3) VALUE (@fldMainId, @fldDefects, @fldShift1, @fldShift2, @fldShift3)"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.Parameters.AddWithValue("@fldDefects", defects.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldShift1", shift1)
            myCmd.Parameters.AddWithValue("@fldShift2", shift2)
            myCmd.Parameters.AddWithValue("@fldShift3", shift3)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDRHourlyProdStatus(ByVal id As Integer, ByVal shift As String, ByVal timeStart As DateTime, ByVal timeEnd As DateTime, ByVal plan As Decimal, ByVal actual As Decimal, ByVal checkedBy As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDRHPSM (fldMainId, fldShift, fldTimeStart, fldTimeEnd, fldPlan, fldActual, fldCheckedBy) VALUE (@fldMainId, @fldShift, @fldTimeStart, @fldTimeEnd, @fldPlan, @fldActual, @fldCheckedBy)"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldTimeStart", timeStart)
            myCmd.Parameters.AddWithValue("@fldTimeEnd", timeEnd)
            myCmd.Parameters.AddWithValue("@fldPlan", plan)
            myCmd.Parameters.AddWithValue("@fldActual", actual)
            myCmd.Parameters.AddWithValue("@fldCheckedBy", checkedBy.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDRMaterialScrap(ByVal id As String, ByVal item As String, ByVal shift1 As Decimal, ByVal shift2 As Decimal, ByVal shift3 As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDRMSR (fldMainId, fldItemName, fldShift1, fldShift2, fldShift3) VALUES (@fldMainId, @fldItemName, @fldShift1, @fldShift2, @fldShift3)"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.Parameters.AddWithValue("@fldItemName", item.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldShift1", shift1)
            myCmd.Parameters.AddWithValue("@fldShift2", shift2)
            myCmd.Parameters.AddWithValue("@fldShift3", shift3)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDROthDetails(ByVal id As Integer, ByVal othDetails As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDROD (fldMainId, fldContent) VALUE (@fldMainId, @fldContent)"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.Parameters.AddWithValue("@fldContent", othDetails.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDRLotNo(ByVal id As Integer, ByVal shift As String, ByVal timeFrom As DateTime, ByVal timeTo As DateTime, ByVal startBoxNo As String, ByVal endBoxNo As String, ByVal item1 As String, ByVal item2 As String, ByVal item3 As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDRRMLN (fldMainId, fldShift, fldTimeStart, fldTimeEnd, fldStartBoxNo, fldEndBoxNo, fldItem1, fldItem2, fldItem3) VALUE (@fldMainId, @fldShift, @fldTimeStart, @fldTimeEnd, @fldStartBoxNo, @fldEndBoxNo, @fldItem1, @fldItem2, @fldItem3)"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldTimeStart", timeFrom)
            myCmd.Parameters.AddWithValue("@fldTimeEnd", timeTo)
            myCmd.Parameters.AddWithValue("@fldStartBoxNo", startBoxNo.TrimStart)
            myCmd.Parameters.AddWithValue("@fldEndBoxNo", endBoxNo.TrimStart)
            myCmd.Parameters.AddWithValue("@fldItem1", item1)
            myCmd.Parameters.AddWithValue("@fldItem2", item2)
            myCmd.Parameters.AddWithValue("@fldItem3", item3)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDRLotNo2(ByVal id As Integer, ByVal shift As String, ByVal timeFrom As DateTime, ByVal timeTo As DateTime, ByVal startBoxNo As String, ByVal endBoxNo As String, ByVal item1 As String, ByVal item2 As String, ByVal item3 As String, ByVal materialDefect As Decimal, ByVal assyScrap As Decimal, ByVal sample1 As Decimal, ByVal sample2 As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDRRMLN (fldMainId, fldShift, fldTimeStart, fldTimeEnd, fldStartBoxNo, fldEndBoxNo, fldItem1, fldItem2, fldItem3, fldMaterialDefect, fldAssyScrap, fldSample1, fldSample2) VALUE (@fldMainId, @fldShift, @fldTimeStart, @fldTimeEnd, @fldStartBoxNo, @fldEndBoxNo, @fldItem1, @fldItem2, @fldItem3, @fldMaterialDefect, @fldAssyScrap, @fldSample1, @fldSample2)"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldTimeStart", timeFrom)
            myCmd.Parameters.AddWithValue("@fldTimeEnd", timeTo)
            myCmd.Parameters.AddWithValue("@fldStartBoxNo", startBoxNo.TrimStart)
            myCmd.Parameters.AddWithValue("@fldEndBoxNo", endBoxNo.TrimStart)
            myCmd.Parameters.AddWithValue("@fldItem1", item1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldItem2", item2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldItem3", item3.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMaterialDefect", materialDefect)
            myCmd.Parameters.AddWithValue("@fldAssyScrap", assyScrap)
            myCmd.Parameters.AddWithValue("@fldSample1", sample1)
            myCmd.Parameters.AddWithValue("@fldSample2", sample2)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDRComponentScrap(ByVal id As Integer, ByVal shift As String, ByVal dept As String, ByVal type As String, ByVal item1 As String, ByVal item2 As String, ByVal item3 As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDRCSQ (fldMainId, fldShift, fldContent1, fldContent2, fldItem1, fldItem2, fldItem3) VALUE (@fldMainId, @fldShift, @fldContent1, @fldContent2, @fldItem1, @fldItem2, @fldItem3)"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldContent1", dept)
            myCmd.Parameters.AddWithValue("@fldContent2", type)
            myCmd.Parameters.AddWithValue("@fldItem1", item1)
            myCmd.Parameters.AddWithValue("@fldItem2", item2)
            myCmd.Parameters.AddWithValue("@fldItem3", item3)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDRDisposalSlip(ByVal id As Integer, ByVal item1 As String, ByVal item2 As String, ByVal shift1 As Decimal, ByVal shift2 As Decimal, ByVal shift3 As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDRDS (fldMainId, fldName1, fldName2, fldShift1, fldShift2, fldShift3) VALUE (@fldMainId, @fldName1, @fldName2, @fldShift1, @fldShift2, @fldShift3)"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.Parameters.AddWithValue("@fldName1", item1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldName2", item2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldShift1", shift1)
            myCmd.Parameters.AddWithValue("@fldShift2", shift2)
            myCmd.Parameters.AddWithValue("@fldShift3", shift3)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDRManpowerAndLineEfficiency(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblDRMLE WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDRDefects(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblDRDD WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDRHourlyProdStatus(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblDRHPSM WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDRMaterialScrap(ByVal id As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblDRMSR WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDRDisposalSlip(ByVal id As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblDRDS WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDROthDetails(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblDROD WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDRLotNo(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblDRRMLN WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDRComponentScrap(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblDRCSQ WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editDRHeader(ByVal id As String, ByVal itemCode As String, ByVal recDate As Date, ByVal lot As String, ByVal myGroup As String, ByVal machine As String, ByVal line As String, ByVal tl1 As String, ByVal tl2 As String, ByVal tl3 As String, ByVal rm1 As String, ByVal rm2 As String, ByVal rm3 As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblDRH SET fldItem = @fldItem, fldDate = @fldDate, fldLot = @fldLot, fldGroup = @fldGroup, fldMachine = @fldMachine, fldLine = @fldLine, fldTL1 = @fldTL1, fldTL2 = @fldTL2, fldTL3 = @fldTL3, fldRM1 = @fldRM1, fldRM2 = @fldRM2, fldRM3 = @fldRM3 WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldItem", itemCode)
            myCmd.Parameters.AddWithValue("@fldDate", recDate)
            myCmd.Parameters.AddWithValue("@fldLot", lot.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGroup", myGroup.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMachine", machine)
            myCmd.Parameters.AddWithValue("@fldLine", line)
            myCmd.Parameters.AddWithValue("@fldTL1", tl1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTL2", tl2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTL3", tl3.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldRM1", rm1)
            myCmd.Parameters.AddWithValue("@fldRM2", rm2)
            myCmd.Parameters.AddWithValue("@fldRM3", rm3)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editDRManpowerAndLineEfficiency(ByVal id As String, ByVal shift As String, ByVal emp As String, ByVal status As Boolean, ByVal LTPStart As TimeSpan, ByVal LTPEnd As TimeSpan, ByVal operationTime As Decimal, ByVal interuptTime As Decimal, ByVal noOfPersons As Decimal, ByVal goodQty As Decimal, ByVal assyScrapQty As Decimal, ByVal sample1Qty As Decimal, ByVal sample2Qty As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblDRMLE SET fldShift = fldShift, fldEmpNo = @fldEmpNo, fldStatus = @fldStatus, fldLTPStart = @fldLTPStart, fldLTPEnd = @fldLTPEnd, fldOPRTime = @fldOPRTime, fldInteruptTime = @fldInteruptTime, fldNoOfPersons = @fldNoOfPersons, fldGoodQty = @fldGoodQty, fldAssyScrapQty = @fldAssyScrapQty, fldSample1Qty = @fldSample1Qty, fldSample2Qty = @fldSample2Qty WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldEmpNo", emp.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldStatus", status)
            myCmd.Parameters.AddWithValue("@fldLTPStart", LTPStart)
            myCmd.Parameters.AddWithValue("@fldLTPEnd", LTPEnd)
            myCmd.Parameters.AddWithValue("@fldOPRTime", operationTime)
            myCmd.Parameters.AddWithValue("@fldInteruptTime", interuptTime)
            myCmd.Parameters.AddWithValue("@fldNoOfPersons", noOfPersons)
            myCmd.Parameters.AddWithValue("@fldGoodQty", goodQty)
            myCmd.Parameters.AddWithValue("@fldAssyScrapQty", assyScrapQty)
            myCmd.Parameters.AddWithValue("@fldSample1Qty", sample1Qty)
            myCmd.Parameters.AddWithValue("@fldSample2Qty", sample2Qty)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editDRDefects(ByVal id As String, ByVal defects As String, ByVal shift1 As Decimal, ByVal shift2 As Decimal, ByVal shift3 As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblDRDD SET fldDefects = @fldDefects, fldShift1 = @fldShift1, fldShift2 = @fldShift2, fldShift3 = @fldShift3 WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldDefects", defects.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldShift1", shift1)
            myCmd.Parameters.AddWithValue("@fldShift2", shift2)
            myCmd.Parameters.AddWithValue("@fldShift3", shift3)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editDRHourlyProdStatus(ByVal id As String, ByVal shift As String, ByVal timeStart As TimeSpan, ByVal timeEnd As TimeSpan, ByVal plan As Decimal, ByVal actual As Decimal, ByVal checkedBy As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblDRHPSM SET fldShift = @fldShift, fldTimeStart = @fldTimeStart, fldTimeEnd = @fldTimeEnd, fldPlan = @fldPlan, fldActual = @fldActual, fldCheckedBy = @fldCheckedBy WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldTimeStart", timeStart)
            myCmd.Parameters.AddWithValue("@fldTimeEnd", timeEnd)
            myCmd.Parameters.AddWithValue("@fldPlan", plan)
            myCmd.Parameters.AddWithValue("@fldActual", actual)
            myCmd.Parameters.AddWithValue("@fldCheckedBy", checkedBy.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editDRMaterialScrap(ByVal id As String, ByVal item As String, ByVal shift1 As Decimal, ByVal shift2 As Decimal, ByVal shift3 As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblDRMSR SET fldItemName = @fldItemName, fldShift1 = @fldShift1, fldShift2 = @fldShift2, fldShift3 = @fldShift3 WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldItemName", item.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldShift1", shift1)
            myCmd.Parameters.AddWithValue("@fldShift2", shift2)
            myCmd.Parameters.AddWithValue("@fldShift3", shift3)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editDRDisposal(ByVal id As String, ByVal item1 As String, ByVal item2 As String, ByVal shift1 As Decimal, ByVal shift2 As Decimal, ByVal shift3 As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblDRDS SET fldName1 = @fldName1, fldName2 = @fldName2, fldShift1 = @fldShift1, fldShift2 = @fldShift2, fldShift3 = @fldShift3 WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldName1", item1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldName2", item2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldShift1", shift1)
            myCmd.Parameters.AddWithValue("@fldShift2", shift2)
            myCmd.Parameters.AddWithValue("@fldShift3", shift3)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editDROthDetails(ByVal id As String, ByVal othDetails As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblDROD SET fldContent = @fldContent WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldContent", othDetails.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editDRLotNo(ByVal id As String, ByVal shift As String, ByVal timeFrom As TimeSpan, ByVal timeTo As TimeSpan, ByVal startBoxNo As String, ByVal endBoxNo As String, ByVal item1 As String, ByVal item2 As String, ByVal item3 As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblDRRMLN SET fldId = @fldId, fldShift = @fldShift, fldTimeStart = @fldTimeStart, fldTimeEnd = @fldTimeEnd, fldStartBoxNo = @fldStartBoxNo, fldEndBoxNo = @fldEndBoxNo, fldItem1 = @fldItem1, fldItem2 = @fldItem2, fldItem3 = @fldItem3 WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldTimeStart", timeFrom)
            myCmd.Parameters.AddWithValue("@fldTimeEnd", timeTo)
            myCmd.Parameters.AddWithValue("@fldStartBoxNo", startBoxNo.TrimStart)
            myCmd.Parameters.AddWithValue("@fldEndBoxNo", endBoxNo.TrimStart)
            myCmd.Parameters.AddWithValue("@fldItem1", item1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldItem2", item2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldItem3", item3.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editDRLotNo2(ByVal id As String, ByVal shift As String, ByVal timeFrom As TimeSpan, ByVal timeTo As TimeSpan, ByVal startBoxNo As String, ByVal endBoxNo As String, ByVal item1 As String, ByVal item2 As String, ByVal item3 As String, ByVal materialDefects As Decimal, ByVal assyScrap As Decimal, ByVal sample1 As Decimal, ByVal sample2 As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblDRRMLN SET fldId = @fldId, fldShift = @fldShift, fldTimeStart = @fldTimeStart, fldTimeEnd = @fldTimeEnd, fldStartBoxNo = @fldStartBoxNo, fldEndBoxNo = @fldEndBoxNo, fldItem1 = @fldItem1, fldItem2 = @fldItem2, fldItem3 = @fldItem3, fldMaterialDefect = @fldMaterialDefect, fldAssyScrap = @fldAssyScrap, fldSample1 = @fldSample1, fldSample2 = @fldSample2 WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldTimeStart", timeFrom)
            myCmd.Parameters.AddWithValue("@fldTimeEnd", timeTo)
            myCmd.Parameters.AddWithValue("@fldStartBoxNo", startBoxNo.TrimStart)
            myCmd.Parameters.AddWithValue("@fldEndBoxNo", endBoxNo.TrimStart)
            myCmd.Parameters.AddWithValue("@fldItem1", item1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldItem2", item2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldItem3", item3.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMaterialDefect", materialDefects)
            myCmd.Parameters.AddWithValue("@fldAssyScrap", assyScrap)
            myCmd.Parameters.AddWithValue("@fldSample1", sample1)
            myCmd.Parameters.AddWithValue("@fldSample2", sample2)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editDRComponentScrap(ByVal id As String, ByVal shift As String, ByVal dept As String, ByVal type As String, ByVal item1 As String, ByVal item2 As String, ByVal item3 As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblDRCSQ SET fldShift = @fldShift, fldContent1 = @fldContent1, fldContent2 = @fldContent2, fldItem1 = @fldItem1, fldItem2 = @fldItem2, fldItem3 = @fldItem3 WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldContent1", dept)
            myCmd.Parameters.AddWithValue("@fldContent2", type)
            myCmd.Parameters.AddWithValue("@fldItem1", item1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldItem2", item2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldItem3", item3.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addPriceRep(ByVal fldParent As String,
                                ByVal fldFatherPartName As String,
                                ByVal fldSubParent As String,
                                ByVal fldModel As String,
                                ByVal fldMatType As String,
                                ByVal fldCode As String,
                                ByVal fldCompDescription As String,
                                ByVal fldWhse As String,
                                ByVal fldSupplier As String,
                                ByVal fldQuantity As Decimal,
                                ByVal fldUnit As String,
                                ByVal fldLatestDemand As Decimal,
                                ByVal fldPriceBudJPY As Decimal,
                                ByVal fldPriceBudUSD As Decimal,
                                ByVal fldPriceBudPHP As Decimal,
                                ByVal fldPriceActJPY As Decimal,
                                ByVal fldPriceActUSD As Decimal,
                                ByVal fldPriceActPHP As Decimal,
                                ByVal fldSAPAvgPrice As Decimal,
                                ByVal fldCustomer As String,
                                ByVal fldCurrency As String,
                                ByVal fldSalesPrice As Decimal,
                                ByVal fldPackCost As Decimal,
                                ByVal fldShipCost As Decimal,
                                ByVal fldDepCost As Decimal,
                                ByVal fldFAScode As String
                                ) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try

            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblPriceRep 
                                (fldUser, fldParent, fldFatherPartName, fldSubParent, fldModel, fldMatType, fldCode, fldCompDescription, fldWhse, fldSupplier, fldQuantity, fldUnit, fldLatestDemand, fldPriceBudJPY, fldPriceBudUSD, fldPriceBudPHP, fldPriceActJPY, fldPriceActUSD, fldPriceActPHP, fldSAPAvgPrice, fldCustomer, fldCurrency, fldSalesPrice, fldPackCost, fldShipCost, fldDepCost, fldFAScode, fldLabCost) 
                                VALUES 
                                (@fldUser, @fldParent, @fldFatherPartName, @fldSubParent, @fldModel, @fldMatType, @fldCode, @fldCompDescription, @fldWhse, @fldSupplier, @fldQuantity, @fldUnit, @fldLatestDemand, @fldPriceBudJPY, @fldPriceBudUSD, @fldPriceBudPHP, @fldPriceActJPY, @fldPriceActUSD, @fldPriceActPHP, @fldSAPAvgPrice, @fldCustomer, @fldCurrency, @fldSalesPrice, @fldPackCost, @fldShipCost, @fldDepCost, @fldFAScode, @fldLabCost)"

            myCmd.Parameters.AddWithValue("@fldUser", Convert.ToString(currentUser("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldParent", fldParent)
            myCmd.Parameters.AddWithValue("@fldFatherPartName", fldFatherPartName)
            myCmd.Parameters.AddWithValue("@fldSubParent", fldSubParent)
            myCmd.Parameters.AddWithValue("@fldModel", fldModel)
            myCmd.Parameters.AddWithValue("@fldMatType", fldMatType)
            myCmd.Parameters.AddWithValue("@fldCode", fldCode)
            myCmd.Parameters.AddWithValue("@fldCompDescription", fldCompDescription)
            myCmd.Parameters.AddWithValue("@fldWhse", fldWhse)
            myCmd.Parameters.AddWithValue("@fldSupplier", fldSupplier)
            myCmd.Parameters.AddWithValue("@fldQuantity", fldQuantity)
            myCmd.Parameters.AddWithValue("@fldUnit", fldUnit)
            myCmd.Parameters.AddWithValue("@fldLatestDemand", fldLatestDemand)
            myCmd.Parameters.AddWithValue("@fldPriceBudJPY", fldPriceBudJPY)
            myCmd.Parameters.AddWithValue("@fldPriceBudUSD", fldPriceBudUSD)
            myCmd.Parameters.AddWithValue("@fldPriceBudPHP", fldPriceBudPHP)
            myCmd.Parameters.AddWithValue("@fldPriceActJPY", fldPriceActJPY)
            myCmd.Parameters.AddWithValue("@fldPriceActUSD", fldPriceActUSD)
            myCmd.Parameters.AddWithValue("@fldPriceActPHP", fldPriceActPHP)
            myCmd.Parameters.AddWithValue("@fldSAPAvgPrice", fldSAPAvgPrice)
            myCmd.Parameters.AddWithValue("@fldCustomer", fldCustomer)
            myCmd.Parameters.AddWithValue("@fldCurrency", fldCurrency)
            myCmd.Parameters.AddWithValue("@fldSalesPrice", fldSalesPrice)
            myCmd.Parameters.AddWithValue("@fldPackCost", fldPackCost)
            myCmd.Parameters.AddWithValue("@fldShipCost", fldShipCost)
            myCmd.Parameters.AddWithValue("@fldDepCost", fldDepCost)
            myCmd.Parameters.AddWithValue("@fldFAScode", fldFAScode)
            myCmd.Parameters.AddWithValue("@fldLabCost", getLaborCost(fldParent))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function getLaborCost(ByVal father As String) As Decimal
        getLaborCost = 0

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT SUM(fldLabCost) AS loveCost FROM tblPriceRep2 WHERE fldParent = '" & father & "' AND fldUser = '" & Convert.ToString(currentUser("fldUsername")) & "'  ")

        If Convert.ToString(row.Item("loveCost")) <> String.Empty Then
            getLaborCost = Convert.ToDecimal(row.Item("loveCost"))
        End If

        Return getLaborCost
    End Function

    Shared Function addPriceRep2(ByVal fldParent As String,
                                 ByVal fldSubParent As String,
                                 ByVal fldCode As String,
                                 ByVal fldLabCost As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblPriceRep2 
                                (fldUser, fldParent, fldSubParent, fldCode, fldLabCost) 
                                VALUES 
                                (@fldUser, @fldParent, @fldSubParent, @fldCode, @fldLabCost)"

            myCmd.Parameters.AddWithValue("@fldUser", Convert.ToString(currentUser("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldParent", fldParent)
            myCmd.Parameters.AddWithValue("@fldSubParent", fldSubParent)
            myCmd.Parameters.AddWithValue("@fldCode", fldCode)
            myCmd.Parameters.AddWithValue("@fldLabCost", fldLabCost)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addItemCost(ByVal itemCode As String, ByVal customerCode As String, ByVal dateEffect As Date, ByVal packCost As Decimal, ByVal shipCost As Decimal, ByVal depCost As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try

            Dim newItemCode As String = itemCode

            Dim customerRow As DataRow = Slipknot.rowSelectManual("SELECT fldNewItemCode FROM tblPartNoHistory WHERE fldItemCode = '" & itemCode & "' AND fldCustomerCode = '" & customerCode & "' ORDER BY fldEffectivityDate DESC LIMIT 1")

            If customerRow IsNot Nothing Then
                newItemCode = Convert.ToString(customerRow.Item("fldNewItemCode"))
            Else
                If aedType = 0 Then
                    RadMessageBox.Show("Item Code and customer not found in masterlist", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
                Else
                    errorMessage = "Item Code and customer not found in masterlist"
                End If

                Return False

                Exit Function
            End If

            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblItemCost 
                                (fldItemCode, fldNewItemCode, fldCustomerCode, fldEffectDate, fldPackCost, fldShipCost, fldDepCost, fldAddedBy, fldDateAdded) 
                                VALUES 
                                (@fldItemCode, @fldNewItemCode, @fldCustomerCode, @fldEffectDate, @fldPackCost, @fldShipCost, @fldDepCost, @fldAddedBy, @fldDateAdded)"

            myCmd.Parameters.AddWithValue("@fldItemCode", itemCode)
            myCmd.Parameters.AddWithValue("@fldNewItemCode", newItemCode)
            myCmd.Parameters.AddWithValue("@fldCustomerCode", customerCode)
            myCmd.Parameters.AddWithValue("@fldEffectDate", dateEffect)
            myCmd.Parameters.AddWithValue("@fldPackCost", packCost)
            myCmd.Parameters.AddWithValue("@fldShipCost", shipCost)
            myCmd.Parameters.AddWithValue("@fldDepCost", depCost)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success
    End Function

    Shared Function deleteItemCost(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblItemCost WHERE fldId = @fldId"

            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deletePriceRep() As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblPriceRep WHERE fldUser = @fldUser"
            myCmd.Parameters.AddWithValue("@fldUser", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblPriceRep2 WHERE fldUser = @fldUser"
            myCmd.Parameters.AddWithValue("@fldUser", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addPriceSource(ByVal fldPartNo As String,
                                 ByVal fldPrice As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblPriceSource 
                                (fldCustPartNo, fldPrice) 
                                VALUES 
                                (@fldCustPartNo, @fldPrice)"

            myCmd.Parameters.AddWithValue("@fldCustPartNo", fldPartNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPrice", fldPrice)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success
    End Function

    Shared Function addQRReg(ByVal name As String, ByVal space1 As Integer, ByVal space2 As Integer, ByVal space3 As Integer, ByVal space4 As Integer, ByVal space5 As Integer, ByVal space6 As Integer, ByVal space7 As Integer, ByVal space8 As Integer, ByVal space9 As Integer, ByVal space10 As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblQRReg (fldName, fldSpace1, fldSpace2, fldSpace3, fldSpace4, fldSpace5, fldSpace6, fldSpace7, fldSpace8, fldSpace9, fldSpace10) VALUES (@fldName, @fldSpace1, @fldSpace2, @fldSpace3, @fldSpace4, @fldSpace5, @fldSpace6, @fldSpace7, @fldSpace8, @fldSpace9, @fldSpace10)"
            myCmd.Parameters.AddWithValue("@fldName", name.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldSpace1", space1)
            myCmd.Parameters.AddWithValue("@fldSpace2", space2)
            myCmd.Parameters.AddWithValue("@fldSpace3", space3)
            myCmd.Parameters.AddWithValue("@fldSpace4", space4)
            myCmd.Parameters.AddWithValue("@fldSpace5", space5)
            myCmd.Parameters.AddWithValue("@fldSpace6", space6)
            myCmd.Parameters.AddWithValue("@fldSpace7", space7)
            myCmd.Parameters.AddWithValue("@fldSpace8", space8)
            myCmd.Parameters.AddWithValue("@fldSpace9", space9)
            myCmd.Parameters.AddWithValue("@fldSpace10", space10)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addResinInfoLabel(ByVal Desc As String, ByVal partNo As String, ByVal grade As String, ByVal madeBy As String, ByVal receivedDate As Date) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblLabels (fldType, fldDesc, fldPartNo, fldGrade, fldMade, fldReceivedDate, fldDateAdded, fldAddedBy) VALUES (@fldType, @fldDesc, @fldPartNo, @fldGrade, @fldMade, @fldReceivedDate, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldType", "Resin Info")
            myCmd.Parameters.AddWithValue("@fldDesc", Desc.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPartNo", partNo)
            myCmd.Parameters.AddWithValue("@fldGrade", grade.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMade", madeBy.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldReceivedDate", receivedDate)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addIMMachineLabel(ByVal Desc As String, ByVal partNo As String, ByVal grade As String, ByVal dryingTemp As Decimal, ByVal dryingTime As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblLabels (fldType, fldDesc, fldPartNo, fldGrade, fldDryingTemp, fldDryingTime, fldDateAdded, fldAddedBy) VALUES (@fldType, @fldDesc, @fldPartNo, @fldGrade, @fldDryingTemp, @fldDryingTime, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldType", "IM Machine Label")
            myCmd.Parameters.AddWithValue("@fldDesc", Desc.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPartNo", partNo)
            myCmd.Parameters.AddWithValue("@fldGrade", grade.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDryingTemp", dryingTemp)
            myCmd.Parameters.AddWithValue("@fldDryingTime", dryingTime.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addResinMaterialWithdrawalKanban(ByVal id As String, ByVal Desc As String, ByVal partNo As String, ByVal grade As String, ByVal madeBy As String, ByVal machineNo As String, ByVal useFor As String, ByVal stdQty As Decimal, ByVal uom As String, ByVal kgs As Decimal, ByVal issuanceType As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblLabels (fldId, fldType, fldDesc, fldPartNo, fldGrade, fldMade, fldMachineNo, fldUsedFor, fldStdQty, fldUnit, fldKgs, fldIssuanceType, fldDateAdded, fldAddedBy) VALUES (@fldId, @fldType, @fldDesc, @fldPartNo, @fldGrade, @fldMade, @fldMachineNo, @fldUsedFor, @fldStdQty, @fldUnit, @fldKgs, @fldIssuanceType, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldType", "Resin Material Withdrawal Kanban")
            myCmd.Parameters.AddWithValue("@fldDesc", Desc.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPartNo", partNo)
            myCmd.Parameters.AddWithValue("@fldGrade", grade.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMade", madeBy.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMachineNo", machineNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldUsedFor", useFor.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldStdQty", stdQty)
            myCmd.Parameters.AddWithValue("@fldUnit", uom)
            myCmd.Parameters.AddWithValue("@fldKgs", kgs)
            myCmd.Parameters.AddWithValue("@fldIssuanceType", issuanceType)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addIMProcessingKanban(ByVal id As String, ByVal customTitle As String, ByVal partNo As String, ByVal Desc As String, ByVal machineNo As String, ByVal rmNo As String, ByVal grade As String, ByVal stdQty As Decimal, ByVal cycleTime As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblLabels (fldId, fldCustomTitle, fldType, fldPartNo, fldDesc, fldMachineNo, fldRMNo, fldGrade, fldStdQty, fldCycleTime, fldDateAdded, fldAddedBy) VALUES (@fldId, @fldCustomTitle, @fldType, @fldPartNo, @fldDesc, @fldMachineNo, @fldRMNo, @fldGrade, @fldStdQty, @fldCycleTime, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldCustomTitle", customTitle.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldType", "IM Vertical Processing Kanban")
            myCmd.Parameters.AddWithValue("@fldPartNo", partNo)
            myCmd.Parameters.AddWithValue("@fldDesc", Desc.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMachineNo", machineNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldRMNo", rmNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGrade", grade.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldStdQty", stdQty)
            myCmd.Parameters.AddWithValue("@fldCycleTime", cycleTime)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addIMHorizontalProcessingKanban(ByVal id As String, ByVal partNo As String, ByVal Desc As String, ByVal machineNo As String, ByVal groupNo As Integer, ByVal rmNo As String, ByVal grade As String, ByVal stdQty As Decimal, ByVal cycleTime As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblLabels (fldId, fldType, fldPartNo, fldDesc, fldMachineNo, fldGroupNo, fldRMNo, fldGrade, fldStdQty, fldCycleTime, fldDateAdded, fldAddedBy) VALUES (@fldId, @fldType, @fldPartNo, @fldDesc, @fldMachineNo, @fldGroupNo, @fldRMNo, @fldGrade, @fldStdQty, @fldCycleTime, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldType", "IM Horizontal Processing Kanban")
            myCmd.Parameters.AddWithValue("@fldPartNo", partNo)
            myCmd.Parameters.AddWithValue("@fldDesc", Desc.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMachineNo", machineNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGroupNo", groupNo)
            myCmd.Parameters.AddWithValue("@fldRMNo", rmNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGrade", grade.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldStdQty", stdQty)
            myCmd.Parameters.AddWithValue("@fldCycleTime", cycleTime)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addBSSAssyProcessingKanban(ByVal id As String, ByVal partNo As String, ByVal Desc As String, ByVal machineNo As String, ByVal rmNo As String, ByVal grade As String, ByVal stdQty As Decimal, ByVal cycleTime As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblLabels (fldId, fldType, fldPartNo, fldDesc, fldMachineNo, fldRMNo, fldGrade, fldStdQty, fldCycleTime, fldDateAdded, fldAddedBy) VALUES (@fldId, @fldType, @fldPartNo, @fldDesc, @fldMachineNo, @fldRMNo, @fldGrade, @fldStdQty, @fldCycleTime, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldType", "BSS Assy Processing Kanban")
            myCmd.Parameters.AddWithValue("@fldPartNo", partNo)
            myCmd.Parameters.AddWithValue("@fldDesc", Desc.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMachineNo", machineNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldRMNo", rmNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGrade", grade.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldStdQty", stdQty)
            myCmd.Parameters.AddWithValue("@fldCycleTime", cycleTime)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addProdOutput(ByVal partNo As String, ByVal line As String, ByVal location As String, ByVal shift As String, ByVal category As String, ByVal qty As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblProductionOutput (fldPartNo, fldLineNo, fldLocation, fldShift, fldOutputCategory, fldQty, fldEmpAdded, fldDateAdded) VALUES (@fldPartNo, @fldLineNo, @fldLocation, @fldShift, @fldOutputCategory, @fldQty, @fldEmpAdded, @fldDateAdded)"
            myCmd.Parameters.AddWithValue("@fldPartNo", partNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldLineNo", line)
            myCmd.Parameters.AddWithValue("@fldLocation", location)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldOutputCategory", category)
            myCmd.Parameters.AddWithValue("@fldQty", qty)
            myCmd.Parameters.AddWithValue("@fldEmpAdded", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editProdOutput(ByVal id As String, ByVal partNo As String, ByVal line As String, ByVal location As String, ByVal shift As String, ByVal category As String, ByVal qty As Decimal, ByVal remarks As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblProductionOutput SET fldPartNo = @fldPartNo, fldLineNo = @fldLineNo, fldLocation = @fldLocation, fldShift = @fldShift, fldOutputCategory = @fldOutputCategory, fldQty = @fldQty, fldLastUpdateBy = @fldLastUpdateBy, fldLastUpdate = @fldLastUpdate, fldUpdateRemarks = @fldUpdateRemarks WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldPartNo", partNo)
            myCmd.Parameters.AddWithValue("@fldLineNo", line)
            myCmd.Parameters.AddWithValue("@fldLocation", location)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldOutputCategory", category)
            myCmd.Parameters.AddWithValue("@fldQty", qty)
            myCmd.Parameters.AddWithValue("@fldUpdateRemarks", remarks.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldLastUpdateBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldLastUpdate", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function isPackingListOpen(ByVal ID As String) As Boolean

        Dim what As Boolean = True

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldStatus FROM tblHeaderPL WHERE fldID = '" & ID & "' ")

        If row IsNot Nothing Then

            If Convert.ToString(row.Item("fldStatus")) = "CLOSED" Then
                what = False
            Else
                what = True
            End If

        Else
            what = False
        End If

        Return what
    End Function

    Shared Function updateModelList(ByVal id As Integer, ByVal modelName As String, ByVal colorCode As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblModelList SET fldModelName = @fldModelName, fldKanbanColor = @fldKanbanColor WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldModelName", modelName.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldKanbanColor", colorCode.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addAdditionalInfo(ByVal itemCode As String, ByVal matType As String, ByVal matGrade As String, ByVal madeBy As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblItemCodeAdditionalInfo (fldItemCode, fldDesc, fldGrade, fldMade, fldAddedBy, fldDateAdded) VALUES (@fldItemCode, @fldDesc, @fldGrade, @fldMade, @fldAddedBy, @fldDateAdded)"
            myCmd.Parameters.AddWithValue("@fldItemCode", itemCode)
            myCmd.Parameters.AddWithValue("@fldDesc", matType.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGrade", matGrade.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMade", madeBy.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editAdditionalInfo(ByVal id As String, ByVal itemCode As String, ByVal matType As String, ByVal matGrade As String, ByVal madeBy As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblItemCodeAdditionalInfo SET fldItemCode = @fldItemCode, fldDesc = @fldDesc, fldGrade = @fldGrade, fldMade = @fldMade WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldItemCode", itemCode)
            myCmd.Parameters.AddWithValue("@fldDesc", matType.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGrade", matGrade.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMade", madeBy.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addLabelTemplate(ByVal name As String, ByVal labelType As String,
                                     ByVal label1 As String, ByVal label2 As String, ByVal label3 As String, ByVal label4 As String, ByVal label5 As String, ByVal label6 As String, ByVal label7 As String, ByVal label8 As String, ByVal label9 As String, ByVal label10 As String, ByVal label11 As String,
                                     ByVal val1 As String, ByVal val2 As String, ByVal val3 As String, ByVal val4 As String, ByVal val5 As String, ByVal val6 As String, ByVal val7 As String, ByVal val8 As String, ByVal val9 As String, ByVal val10 As String, ByVal val11 As String,
                                     ByVal fontLabel1 As String, ByVal fontLabel2 As String, ByVal fontLabel3 As String, ByVal fontLabel4 As String, ByVal fontLabel5 As String, ByVal fontLabel6 As String, ByVal fontLabel7 As String, ByVal fontLabel8 As String, ByVal fontLabel9 As String, ByVal fontLabel10 As String, ByVal fontLabel11 As String,
                                     ByVal fontVal1 As String, ByVal fontVal2 As String, ByVal fontVal3 As String, ByVal fontVal4 As String, ByVal fontVal5 As String, ByVal fontVal6 As String, ByVal fontVal7 As String, ByVal fontVal8 As String, ByVal fontVal9 As String, ByVal fontVal10 As String, ByVal fontVal11 As String,
                                     ByVal fontStyleLabel1 As String, ByVal fontStyleLabel2 As String, ByVal fontStyleLabel3 As String, ByVal fontStyleLabel4 As String, ByVal fontStyleLabel5 As String, ByVal fontStyleLabel6 As String, ByVal fontStyleLabel7 As String, ByVal fontStyleLabel8 As String, ByVal fontStyleLabel9 As String, ByVal fontStyleLabel10 As String, ByVal fontStyleLabel11 As String,
                                     ByVal fontStyleVal1 As String, ByVal fontStyleVal2 As String, ByVal fontStyleVal3 As String, ByVal fontStyleVal4 As String, ByVal fontStyleVal5 As String, ByVal fontStyleVal6 As String, ByVal fontStyleVal7 As String, ByVal fontStyleVal8 As String, ByVal fontStyleVal9 As String, ByVal fontStyleVal10 As String, ByVal fontStyleVal11 As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblLabelTemplates 
                                (
                                fldName, fldLabelType, 
                                fldColorLabel1, fldColorLabel2, fldColorLabel3, fldColorLabel4, fldColorLabel5, fldColorLabel6, fldColorLabel7, fldColorLabel8, fldColorLabel9, fldColorLabel10, fldColorLabel11, 
                                fldColorVal1, fldColorVal2, fldColorVal3, fldColorVal4, fldColorVal5, fldColorVal6, fldColorVal7, fldColorVal8, fldColorVal9, fldColorVal10, fldColorVal11, 
                                fldFontColorLabel1, fldFontColorLabel2, fldFontColorLabel3, fldFontColorLabel4, fldFontColorLabel5, fldFontColorLabel6, fldFontColorLabel7, fldFontColorLabel8, fldFontColorLabel9, fldFontColorLabel10, fldFontColorLabel11,
                                fldFontColorVal1, fldFontColorVal2, fldFontColorVal3, fldFontColorVal4, fldFontColorVal5, fldFontColorVal6, fldFontColorVal7, fldFontColorVal8, fldFontColorVal9, fldFontColorVal10, fldFontColorVal11,
                                fldFontSizeLabel1, fldFontSizeLabel2, fldFontSizeLabel3, fldFontSizeLabel4, fldFontSizeLabel5, fldFontSizeLabel6, fldFontSizeLabel7, fldFontSizeLabel8, fldFontSizeLabel9, fldFontSizeLabel10, fldFontSizeLabel11,
                                fldFontSizeVal1, fldFontSizeVal2, fldFontSizeVal3, fldFontSizeVal4, fldFontSizeVal5, fldFontSizeVal6, fldFontSizeVal7, fldFontSizeVal8, fldFontSizeVal9, fldFontSizeVal10, fldFontSizeVal11,
                                fldDateAdded, fldAddedBy
                                ) 
                                VALUES 
                                (@fldName, @fldLabelType, 
                                @fldColorLabel1, @fldColorLabel2, @fldColorLabel3, @fldColorLabel4, @fldColorLabel5, @fldColorLabel6, @fldColorLabel7, @fldColorLabel8, @fldColorLabel9, @fldColorLabel10, @fldColorLabel11, 
                                @fldColorVal1, @fldColorVal2, @fldColorVal3, @fldColorVal4, @fldColorVal5, @fldColorVal6, @fldColorVal7, @fldColorVal8, @fldColorVal9, @fldColorVal10, @fldColorVal11, 
                                @fldFontColorLabel1, @fldFontColorLabel2, @fldFontColorLabel3, @fldFontColorLabel4, @fldFontColorLabel5, @fldFontColorLabel6, @fldFontColorLabel7, @fldFontColorLabel8, @fldFontColorLabel9, @fldFontColorLabel10, @fldFontColorLabel11,
                                @fldFontColorVal1, @fldFontColorVal2, @fldFontColorVal3, @fldFontColorVal4, @fldFontColorVal5, @fldFontColorVal6, @fldFontColorVal7, @fldFontColorVal8, @fldFontColorVal9, @fldFontColorVal10, @fldFontColorVal11,
                                @fldFontSizeLabel1, @fldFontSizeLabel2, @fldFontSizeLabel3, @fldFontSizeLabel4, @fldFontSizeLabel5, @fldFontSizeLabel6, @fldFontSizeLabel7, @fldFontSizeLabel8, @fldFontSizeLabel9, @fldFontSizeLabel10, @fldFontSizeLabel11,
                                @fldFontSizeVal1, @fldFontSizeVal2, @fldFontSizeVal3, @fldFontSizeVal4, @fldFontSizeVal5, @fldFontSizeVal6, @fldFontSizeVal7, @fldFontSizeVal8, @fldFontSizeVal9, @fldFontSizeVal10, @fldFontSizeVal11,
                                @fldDateAdded, @fldAddedBy)"

            myCmd.Parameters.AddWithValue("@fldName", name.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldLabelType", labelType)
            myCmd.Parameters.AddWithValue("@fldColorLabel1", label1)
            myCmd.Parameters.AddWithValue("@fldColorLabel2", label2)
            myCmd.Parameters.AddWithValue("@fldColorLabel3", label3)
            myCmd.Parameters.AddWithValue("@fldColorLabel4", label4)
            myCmd.Parameters.AddWithValue("@fldColorLabel5", label5)
            myCmd.Parameters.AddWithValue("@fldColorLabel6", label6)
            myCmd.Parameters.AddWithValue("@fldColorLabel7", label7)
            myCmd.Parameters.AddWithValue("@fldColorLabel8", label8)
            myCmd.Parameters.AddWithValue("@fldColorLabel9", label9)
            myCmd.Parameters.AddWithValue("@fldColorLabel10", label10)
            myCmd.Parameters.AddWithValue("@fldColorLabel11", label11)
            myCmd.Parameters.AddWithValue("@fldColorVal1", val1)
            myCmd.Parameters.AddWithValue("@fldColorVal2", val2)
            myCmd.Parameters.AddWithValue("@fldColorVal3", val3)
            myCmd.Parameters.AddWithValue("@fldColorVal4", val4)
            myCmd.Parameters.AddWithValue("@fldColorVal5", val5)
            myCmd.Parameters.AddWithValue("@fldColorVal6", val6)
            myCmd.Parameters.AddWithValue("@fldColorVal7", val7)
            myCmd.Parameters.AddWithValue("@fldColorVal8", val8)
            myCmd.Parameters.AddWithValue("@fldColorVal9", val9)
            myCmd.Parameters.AddWithValue("@fldColorVal10", val10)
            myCmd.Parameters.AddWithValue("@fldColorVal11", val11)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel1", fontLabel1)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel2", fontLabel2)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel3", fontLabel3)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel4", fontLabel4)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel5", fontLabel5)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel6", fontLabel6)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel7", fontLabel7)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel8", fontLabel8)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel9", fontLabel9)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel10", fontLabel10)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel11", fontLabel11)
            myCmd.Parameters.AddWithValue("@fldFontColorVal1", fontVal1)
            myCmd.Parameters.AddWithValue("@fldFontColorVal2", fontVal2)
            myCmd.Parameters.AddWithValue("@fldFontColorVal3", fontVal3)
            myCmd.Parameters.AddWithValue("@fldFontColorVal4", fontVal4)
            myCmd.Parameters.AddWithValue("@fldFontColorVal5", fontVal5)
            myCmd.Parameters.AddWithValue("@fldFontColorVal6", fontVal6)
            myCmd.Parameters.AddWithValue("@fldFontColorVal7", fontVal7)
            myCmd.Parameters.AddWithValue("@fldFontColorVal8", fontVal8)
            myCmd.Parameters.AddWithValue("@fldFontColorVal9", fontVal9)
            myCmd.Parameters.AddWithValue("@fldFontColorVal10", fontVal10)
            myCmd.Parameters.AddWithValue("@fldFontColorVal11", fontVal11)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel1", fontStyleLabel1)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel2", fontStyleLabel2)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel3", fontStyleLabel3)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel4", fontStyleLabel4)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel5", fontStyleLabel5)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel6", fontStyleLabel6)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel7", fontStyleLabel7)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel8", fontStyleLabel8)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel9", fontStyleLabel9)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel10", fontStyleLabel10)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel11", fontStyleLabel11)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal1", fontStyleVal1)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal2", fontStyleVal2)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal3", fontStyleVal3)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal4", fontStyleVal4)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal5", fontStyleVal5)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal6", fontStyleVal6)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal7", fontStyleVal7)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal8", fontStyleVal8)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal9", fontStyleVal9)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal10", fontStyleVal10)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal11", fontStyleVal11)

            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function updateLabelTemplate(ByVal id As String, ByVal name As String, ByVal labelType As String,
                                              ByVal label1 As String, ByVal label2 As String, ByVal label3 As String, ByVal label4 As String, ByVal label5 As String, ByVal label6 As String, ByVal label7 As String, ByVal label8 As String, ByVal label9 As String, ByVal label10 As String, ByVal label11 As String,
                                              ByVal val1 As String, ByVal val2 As String, ByVal val3 As String, ByVal val4 As String, ByVal val5 As String, ByVal val6 As String, ByVal val7 As String, ByVal val8 As String, ByVal val9 As String, ByVal val10 As String, ByVal val11 As String,
                                              ByVal fontLabel1 As String, ByVal fontLabel2 As String, ByVal fontLabel3 As String, ByVal fontLabel4 As String, ByVal fontLabel5 As String, ByVal fontLabel6 As String, ByVal fontLabel7 As String, ByVal fontLabel8 As String, ByVal fontLabel9 As String, ByVal fontLabel10 As String, ByVal fontLabel11 As String,
                                              ByVal fontVal1 As String, ByVal fontVal2 As String, ByVal fontVal3 As String, ByVal fontVal4 As String, ByVal fontVal5 As String, ByVal fontVal6 As String, ByVal fontVal7 As String, ByVal fontVal8 As String, ByVal fontVal9 As String, ByVal fontVal10 As String, ByVal fontVal11 As String,
                                              Optional fontStyleLabel1 As String = Nothing, Optional fontStyleLabel2 As String = Nothing, Optional fontStyleLabel3 As String = Nothing, Optional fontStyleLabel4 As String = Nothing, Optional fontStyleLabel5 As String = Nothing, Optional fontStyleLabel6 As String = Nothing, Optional fontStyleLabel7 As String = Nothing, Optional fontStyleLabel8 As String = Nothing, Optional fontStyleLabel9 As String = Nothing, Optional fontStyleLabel10 As String = Nothing, Optional fontStyleLabel11 As String = Nothing,
                                              Optional fontStyleVal1 As String = Nothing, Optional fontStyleVal2 As String = Nothing, Optional fontStyleVal3 As String = Nothing, Optional fontStyleVal4 As String = Nothing, Optional fontStyleVal5 As String = Nothing, Optional fontStyleVal6 As String = Nothing, Optional fontStyleVal7 As String = Nothing, Optional fontStyleVal8 As String = Nothing, Optional fontStyleVal9 As String = Nothing, Optional fontStyleVal10 As String = Nothing, Optional fontStyleVal11 As String = Nothing) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE 
                                 tblLabelTemplates 
                                 SET 
                                 fldName = @fldName, 
                                 fldLabelType = @fldLabelType, 
                                 fldColorLabel1 = @fldColorLabel1, 
                                 fldColorLabel2 = @fldColorLabel2, 
                                 fldColorLabel3 = @fldColorLabel3,
                                 fldColorLabel4 = @fldColorLabel4, 
                                 fldColorLabel5 = @fldColorLabel5, 
                                 fldColorLabel6 = @fldColorLabel6, 
                                 fldColorLabel7 = @fldColorLabel7, 
                                 fldColorLabel8 = @fldColorLabel8, 
                                 fldColorLabel9 = @fldColorLabel9,
                                 fldColorLabel10 = @fldColorLabel10,
                                 fldColorLabel11 = @fldColorLabel11,
                                 fldColorVal1 = @fldColorVal1, 
                                 fldColorVal2 = @fldColorVal2, 
                                 fldColorVal3 = @fldColorVal3, 
                                 fldColorVal4 = @fldColorVal4, 
                                 fldColorVal5 = @fldColorVal5, 
                                 fldColorVal6 = @fldColorVal6,
                                 fldColorVal7 = @fldColorVal7,
                                 fldColorVal8 = @fldColorVal8,
                                 fldColorVal9 = @fldColorVal9,
                                 fldColorVal10 = @fldColorVal10,
                                 fldColorVal11 = @fldColorVal11,                                 
                                 fldFontColorLabel1 = @fldFontColorLabel1,
                                 fldFontColorLabel2 = @fldFontColorLabel2,
                                 fldFontColorLabel3 = @fldFontColorLabel3,
                                 fldFontColorLabel4 = @fldFontColorLabel4,
                                 fldFontColorLabel5 = @fldFontColorLabel5,
                                 fldFontColorLabel6 = @fldFontColorLabel6,
                                 fldFontColorLabel7 = @fldFontColorLabel7,
                                 fldFontColorLabel8 = @fldFontColorLabel8,
                                 fldFontColorLabel9 = @fldFontColorLabel9,
                                 fldFontColorLabel10 = @fldFontColorLabel10,
                                 fldFontColorLabel11 = @fldFontColorLabel11,
                                 fldFontColorVal1 = @fldFontColorVal1,
                                 fldFontColorVal2 = @fldFontColorVal2,
                                 fldFontColorVal3 = @fldFontColorVal3,
                                 fldFontColorVal4 = @fldFontColorVal4,
                                 fldFontColorVal5 = @fldFontColorVal5,
                                 fldFontColorVal6 = @fldFontColorVal6,
                                 fldFontColorVal7 = @fldFontColorVal7,
                                 fldFontColorVal8 = @fldFontColorVal8,
                                 fldFontColorVal9 = @fldFontColorVal9,
                                 fldFontColorVal10 = @fldFontColorVal10,
                                 fldFontColorVal11 = @fldFontColorVal11,
                                 fldFontSizeVal1 = @fldFontSizeVal1,
                                 fldFontSizeVal2 = @fldFontSizeVal2,
                                 fldFontSizeVal3 = @fldFontSizeVal3,
                                 fldFontSizeVal4 = @fldFontSizeVal4,
                                 fldFontSizeVal5 = @fldFontSizeVal5,
                                 fldFontSizeVal6 = @fldFontSizeVal6,
                                 fldFontSizeVal7 = @fldFontSizeVal7,
                                 fldFontSizeVal8 = @fldFontSizeVal8,
                                 fldFontSizeVal9 = @fldFontSizeVal9,
                                 fldFontSizeVal10 = @fldFontSizeVal10,
                                 fldFontSizeVal11 = @fldFontSizeVal11,
                                 fldFontSizeLabel1 = @fldFontSizeLabel1,
                                 fldFontSizeLabel2 = @fldFontSizeLabel2,
                                 fldFontSizeLabel3 = @fldFontSizeLabel3,
                                 fldFontSizeLabel4 = @fldFontSizeLabel4,
                                 fldFontSizeLabel5 = @fldFontSizeLabel5,
                                 fldFontSizeLabel6 = @fldFontSizeLabel6,
                                 fldFontSizeLabel7 = @fldFontSizeLabel7,
                                 fldFontSizeLabel8 = @fldFontSizeLabel8,
                                 fldFontSizeLabel9 = @fldFontSizeLabel9,
                                 fldFontSizeLabel10 = @fldFontSizeLabel10,
                                 fldFontSizeLabel11 = @fldFontSizeLabel11
                                 WHERE fldId = @fldId"

            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldName", name.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldLabelType", labelType)
            myCmd.Parameters.AddWithValue("@fldColorLabel1", label1)
            myCmd.Parameters.AddWithValue("@fldColorLabel2", label2)
            myCmd.Parameters.AddWithValue("@fldColorLabel3", label3)
            myCmd.Parameters.AddWithValue("@fldColorLabel4", label4)
            myCmd.Parameters.AddWithValue("@fldColorLabel5", label5)
            myCmd.Parameters.AddWithValue("@fldColorLabel6", label6)
            myCmd.Parameters.AddWithValue("@fldColorLabel7", label7)
            myCmd.Parameters.AddWithValue("@fldColorLabel8", label8)
            myCmd.Parameters.AddWithValue("@fldColorLabel9", label9)
            myCmd.Parameters.AddWithValue("@fldColorLabel10", label10)
            myCmd.Parameters.AddWithValue("@fldColorLabel11", label11)
            myCmd.Parameters.AddWithValue("@fldColorVal1", val1)
            myCmd.Parameters.AddWithValue("@fldColorVal2", val2)
            myCmd.Parameters.AddWithValue("@fldColorVal3", val3)
            myCmd.Parameters.AddWithValue("@fldColorVal4", val4)
            myCmd.Parameters.AddWithValue("@fldColorVal5", val5)
            myCmd.Parameters.AddWithValue("@fldColorVal6", val6)
            myCmd.Parameters.AddWithValue("@fldColorVal7", val7)
            myCmd.Parameters.AddWithValue("@fldColorVal8", val8)
            myCmd.Parameters.AddWithValue("@fldColorVal9", val9)
            myCmd.Parameters.AddWithValue("@fldColorVal10", val10)
            myCmd.Parameters.AddWithValue("@fldColorVal11", val11)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel1", fontLabel1)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel2", fontLabel2)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel3", fontLabel3)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel4", fontLabel4)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel5", fontLabel5)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel6", fontLabel6)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel7", fontLabel7)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel8", fontLabel8)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel9", fontLabel9)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel10", fontLabel10)
            myCmd.Parameters.AddWithValue("@fldFontColorLabel11", fontLabel11)
            myCmd.Parameters.AddWithValue("@fldFontColorVal1", fontVal1)
            myCmd.Parameters.AddWithValue("@fldFontColorVal2", fontVal2)
            myCmd.Parameters.AddWithValue("@fldFontColorVal3", fontVal3)
            myCmd.Parameters.AddWithValue("@fldFontColorVal4", fontVal4)
            myCmd.Parameters.AddWithValue("@fldFontColorVal5", fontVal5)
            myCmd.Parameters.AddWithValue("@fldFontColorVal6", fontVal6)
            myCmd.Parameters.AddWithValue("@fldFontColorVal7", fontVal7)
            myCmd.Parameters.AddWithValue("@fldFontColorVal8", fontVal8)
            myCmd.Parameters.AddWithValue("@fldFontColorVal9", fontVal9)
            myCmd.Parameters.AddWithValue("@fldFontColorVal10", fontVal10)
            myCmd.Parameters.AddWithValue("@fldFontColorVal11", fontVal11)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel1", fontStyleLabel1)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel2", fontStyleLabel2)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel3", fontStyleLabel3)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel4", fontStyleLabel4)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel5", fontStyleLabel5)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel6", fontStyleLabel6)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel7", fontStyleLabel7)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel8", fontStyleLabel8)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel9", fontStyleLabel9)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel10", fontStyleLabel10)
            myCmd.Parameters.AddWithValue("@fldFontSizeLabel11", fontStyleLabel11)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal1", fontStyleVal1)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal2", fontStyleVal2)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal3", fontStyleVal3)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal4", fontStyleVal4)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal5", fontStyleVal5)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal6", fontStyleVal6)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal7", fontStyleVal7)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal8", fontStyleVal8)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal9", fontStyleVal9)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal10", fontStyleVal10)
            myCmd.Parameters.AddWithValue("@fldFontSizeVal11", fontStyleVal11)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addShiftReqH(ByVal line As String, ByVal workingHrs As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblASRH (fldLine, fldWorkingHrs, fldDateAdded, fldAddedBy) VALUES (@fldLine, @fldWorkingHrs, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldLine", line.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldWorkingHrs", workingHrs)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", "")
            'myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addShiftReqDataH(ByVal mainId As String, ByVal initHID As String, ByVal line As String, ByVal workingHrs As Decimal, ByVal recDate As Date, ByVal groupNo As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblShiftReqDataH (fldMainId, fldInitHID, fldLine, fldWorkingHrs, fldDate, fldGroupNo) VALUES (@fldMainId, @fldInitHID, @fldLine, @fldWorkingHrs, @fldDate, @fldGroupNo)"
            myCmd.Parameters.AddWithValue("@fldMainId", mainId)
            myCmd.Parameters.AddWithValue("@fldInitHID", initHID)
            myCmd.Parameters.AddWithValue("@fldLine", line)
            myCmd.Parameters.AddWithValue("@fldWorkingHrs", workingHrs)
            myCmd.Parameters.AddWithValue("@fldDate", recDate)
            myCmd.Parameters.AddWithValue("@fldGroupNo", groupNo)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addShiftReqDataD(ByVal mainId As String, ByVal initHID As String, ByVal CT As Decimal, ByVal OA As Decimal, ByVal recDate As Date) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblShiftReqDataD (fldMainId, fldInitHID, fldCT, fldOA, fldDate) VALUES (@fldMainId, @fldInitHID, @fldCT, @fldOA, @fldDate)"
            myCmd.Parameters.AddWithValue("@fldMainId", mainId)
            myCmd.Parameters.AddWithValue("@fldInitHID", initHID)
            myCmd.Parameters.AddWithValue("@fldCT", CT)
            myCmd.Parameters.AddWithValue("@fldOA", OA)
            myCmd.Parameters.AddWithValue("@fldDate", recDate)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addShiftReqDataM(ByVal mainId As String, ByVal modelCode As String, ByVal recDate As Date) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblShiftReqDataM (fldMainId, fldModelCode, fldDate) VALUES (@fldMainId, @fldModelCode, @fldDate)"
            myCmd.Parameters.AddWithValue("@fldMainId", mainId)
            myCmd.Parameters.AddWithValue("@fldModelCode", modelCode)
            myCmd.Parameters.AddWithValue("@fldDate", recDate)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function updateShiftDatesWithContent(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblShiftRecDates SET fldWithContent = @fldWithContent WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldWithContent", True)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function updateShiftDatesSaved(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblShiftRecDates SET fldSaved = @fldSaved WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldSaved", True)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function updateShiftReqDataD(ByVal id As String, ByVal CT As Decimal, ByVal OA As Decimal, ByVal hour1 As Decimal, ByVal hour2 As Decimal, ByVal invQty As Decimal, ByVal backlog As Decimal, ByVal demand As Decimal, ByVal prodPlan As Decimal, ByVal eqNoOfDays As Decimal, ByVal endingStock As Decimal, ByVal targetEnding As Decimal, ByVal dailyTarget As Decimal, ByVal actualGroup As Decimal, ByVal reqDGroup As Decimal, ByVal adjustedGroup As Decimal, ByVal shortage As Decimal, ByVal reqWorkingDays As Decimal, ByVal safety As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE 
                                 tblShiftReqDataD 
                                 SET 
                                 fldCT = @fldCT,
                                 fldOA = @fldOA,
                                 fldHour1 = @fldHour1,
                                 fldHour2 = @fldHour2,
                                 fldInvQty = @fldInvQty, 
                                 fldBacklog = @fldBacklog, 
                                 fldDemand = @fldDemand,
                                 fldProdPlan = @fldProdPlan,
                                 fldEqNoOfDays = @fldEqNoOfDays,
                                 fldEndingStock = @fldEndingStock,
                                 fldTargetEnding = @fldTargetEnding,
                                 fldDailyTarget = @fldDailyTarget,
                                 fldActualGroup = @fldActualGroup,
                                 fldReqDGroup = @fldReqDGroup,
                                 fldAdjustedGroup = @fldAdjustedGroup,
                                 fldShortage = @fldShortage,                                 
                                 fldReqWorkingDays = @fldReqWorkingDays, 
                                 fldSafety = @fldSafety 
                                 WHERE 
                                 fldId = @fldId"

            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldCT", CT)
            myCmd.Parameters.AddWithValue("@fldOA", OA)
            myCmd.Parameters.AddWithValue("@fldHour1", hour1)
            myCmd.Parameters.AddWithValue("@fldHour2", hour2)
            myCmd.Parameters.AddWithValue("@fldInvQty", invQty)
            myCmd.Parameters.AddWithValue("@fldBacklog", backlog)
            myCmd.Parameters.AddWithValue("@fldDemand", demand)
            myCmd.Parameters.AddWithValue("@fldProdPlan", prodPlan)
            myCmd.Parameters.AddWithValue("@fldEqNoOfDays", eqNoOfDays)
            myCmd.Parameters.AddWithValue("@fldEndingStock", endingStock)
            myCmd.Parameters.AddWithValue("@fldTargetEnding", targetEnding)
            myCmd.Parameters.AddWithValue("@fldDailyTarget", dailyTarget)
            myCmd.Parameters.AddWithValue("@fldActualGroup", actualGroup)
            myCmd.Parameters.AddWithValue("@fldReqDGroup", reqDGroup)
            myCmd.Parameters.AddWithValue("@fldAdjustedGroup", adjustedGroup)
            myCmd.Parameters.AddWithValue("@fldShortage", shortage)
            myCmd.Parameters.AddWithValue("@fldReqWorkingDays", reqWorkingDays)
            myCmd.Parameters.AddWithValue("@fldSafety", safety)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addShiftReqD(ByVal id As String, ByVal mainId As String, ByVal CT As String, ByVal OA As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblASRD (fldId, fldMainId, fldCT, fldOA) VALUES (@fldId, @fldMainId, @fldCT, @fldOA)"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldMainId", mainId)
            myCmd.Parameters.AddWithValue("@fldCT", CT)
            myCmd.Parameters.AddWithValue("@fldOA", OA)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addShiftReqModels(ByVal id As String, ByVal model As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblASRM (fldMainId, fldModelCode) VALUES (@fldMainId, @fldModelCode)"
            myCmd.Parameters.AddWithValue("@fldMainId", id)
            myCmd.Parameters.AddWithValue("@fldModelCode", model)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteShiftReqH(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblASRH WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblASRD WHERE fldMainId = @fldMainId"
            myCmd.Parameters.AddWithValue("@fldMainId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteShiftReqD(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblASRD WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblASRM WHERE fldMainId = @fldMainId"
            myCmd.Parameters.AddWithValue("@fldMainId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function updateCustomer(ByVal id As String, ByVal desc As String, ByVal location As String, ByVal etdFEAP As String, ByVal sched As String, ByVal etdManila As Integer, ByVal eta As Integer, ByVal destination As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblCustomer SET fldDescription = @fldDescription, fldLocation = @fldLocation, fldETD1 = @fldETD1, fldSched = @fldSched, fldETD2 = @fldETD2, fldETA = @fldETA, fldDestination = @fldDestination WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldDescription", desc.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldLocation", location.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldETD1", etdFEAP.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldSched", sched.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldETD2", etdManila)
            myCmd.Parameters.AddWithValue("@fldETA", eta)
            myCmd.Parameters.AddWithValue("@fldDestination", destination)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addShipCalendar(ByVal customer As String, ByVal etdFEAP As Date) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            Dim etdManila As Nullable(Of Date) = Nothing
            Dim etaDestination As Nullable(Of Date) = Nothing

            Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldETD2, fldETA FROM tblCustomer WHERE fldCustomerCode = '" & customer & "' ")

            If row IsNot Nothing Then
                etdManila = etdFEAP.AddDays(Convert.ToInt32(row.Item("fldETD2")))
                etaDestination = Convert.ToDateTime(etdManila).AddDays(Convert.ToInt32(row.Item("fldETA")))
            End If

            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblShipmentCalendar (fldCustomer, fldETDFEAP, fldETDManila, fldETADestination, fldDateAdded, fldAddedBy) VALUES (@fldCustomer, @fldETDFEAP, @fldETDManila, @fldETADestination, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldCustomer", customer)
            myCmd.Parameters.AddWithValue("@fldETDFEAP", etdFEAP)
            myCmd.Parameters.AddWithValue("@fldETDManila", etdManila)
            myCmd.Parameters.AddWithValue("@fldETADestination", etaDestination)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDemandSourceHeader(ByVal id As String, ByVal name As String, ByVal customer As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblPPDSH (fldId, fldName, fldCustomer, fldAddedBy, fldDateAdded) VALUES (@fldId, @fldName, @fldCustomer, @fldAddedBy, @fldDateAdded)"
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldName", name.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCustomer", customer)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDemandSourceETA(ByVal id As String, ByVal itemCode As String, ByVal itemPerBox As Decimal, ByVal qtyPerBox As Decimal, ByVal etaDate As Date, ByVal value As Decimal, ByVal row As Integer, ByVal col As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblPPDSETA (fldParId, fldItemCode, fldItemPerBox, fldQtyPerBox, fldDate, fldValue, fldRow, fldCol) VALUES (@fldParId, @fldItemCode, @fldItemPerBox, @fldQtyPerBox, @fldDate, @fldValue, @fldRow, @fldCol)"
            myCmd.Parameters.AddWithValue("@fldParId", id)
            myCmd.Parameters.AddWithValue("@fldItemCode", itemCode)
            myCmd.Parameters.AddWithValue("@fldItemPerBox", itemPerBox)
            myCmd.Parameters.AddWithValue("@fldQtyPerBox", qtyPerBox)
            myCmd.Parameters.AddWithValue("@fldDate", etaDate)
            myCmd.Parameters.AddWithValue("@fldValue", value)
            myCmd.Parameters.AddWithValue("@fldRow", row)
            myCmd.Parameters.AddWithValue("@fldCol", col)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDemandSourceWeekly(ByVal id As String, ByVal itemCode As String, ByVal itemPerBox As Decimal, ByVal qtyPerBox As Decimal, ByVal etdFEAP As Date, ByVal etdManila As Date, ByVal etaCustomer As Date, ByVal value As Decimal, ByVal row As Integer, ByVal col As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblPPDSW (fldParId, fldItemCode, fldItemPerBox, fldQtyPerBox, fldETDFEAP, fldETDManila, fldETACustomer, fldValue, fldRow, fldCol) VALUES (@fldParId, @fldItemCode, @fldItemPerBox, @fldQtyPerBox, @fldETDFEAP, @fldETDManila, @fldETACustomer, @fldValue, @fldRow, @fldCol)"
            myCmd.Parameters.AddWithValue("@fldParId", id)
            myCmd.Parameters.AddWithValue("@fldItemCode", itemCode)
            myCmd.Parameters.AddWithValue("@fldItemPerBox", itemPerBox)
            myCmd.Parameters.AddWithValue("@fldQtyPerBox", qtyPerBox)
            myCmd.Parameters.AddWithValue("@fldETDFEAP", etdFEAP)
            myCmd.Parameters.AddWithValue("@fldETDManila", etdManila)
            myCmd.Parameters.AddWithValue("@fldETACustomer", etaCustomer)
            myCmd.Parameters.AddWithValue("@fldValue", value)
            myCmd.Parameters.AddWithValue("@fldRow", row)
            myCmd.Parameters.AddWithValue("@fldCol", col)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDemandSourceETDFEAP(ByVal id As String, ByVal itemCode As String, ByVal itemPerBox As Decimal, ByVal qtyPerBox As Decimal, ByVal etaDate As Date, ByVal value As Decimal, ByVal row As Integer, ByVal col As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblPPDSETDFEAP (fldParId, fldItemCode, fldItemPerBox, fldQtyPerBox, fldDate, fldValue, fldRow, fldCol) VALUES (@fldParId, @fldItemCode, @fldItemPerBox, @fldQtyPerBox, @fldDate, @fldValue, @fldRow, @fldCol)"
            myCmd.Parameters.AddWithValue("@fldParId", id)
            myCmd.Parameters.AddWithValue("@fldItemCode", itemCode)
            myCmd.Parameters.AddWithValue("@fldItemPerBox", itemPerBox)
            myCmd.Parameters.AddWithValue("@fldQtyPerBox", qtyPerBox)
            myCmd.Parameters.AddWithValue("@fldDate", etaDate)
            myCmd.Parameters.AddWithValue("@fldValue", value)
            myCmd.Parameters.AddWithValue("@fldRow", row)
            myCmd.Parameters.AddWithValue("@fldCol", col)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDemandSourceETDManila(ByVal id As String, ByVal itemCode As String, ByVal itemPerBox As Decimal, ByVal qtyPerBox As Decimal, ByVal etaDate As Date, ByVal value As Decimal, ByVal row As Integer, ByVal col As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblPPDSETDM (fldParId, fldItemCode, fldItemPerBox, fldQtyPerBox, fldDate, fldValue, fldRow, fldCol) VALUES (@fldParId, @fldItemCode, @fldItemPerBox, @fldQtyPerBox, @fldDate, @fldValue, @fldRow, @fldCol)"
            myCmd.Parameters.AddWithValue("@fldParId", id)
            myCmd.Parameters.AddWithValue("@fldItemCode", itemCode)
            myCmd.Parameters.AddWithValue("@fldItemPerBox", itemPerBox)
            myCmd.Parameters.AddWithValue("@fldQtyPerBox", qtyPerBox)
            myCmd.Parameters.AddWithValue("@fldDate", etaDate)
            myCmd.Parameters.AddWithValue("@fldValue", value)
            myCmd.Parameters.AddWithValue("@fldRow", row)
            myCmd.Parameters.AddWithValue("@fldCol", col)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDemandSourceIntransit(ByVal id As String, ByVal itemCode As String, ByVal itemPerBox As Decimal, ByVal qtyPerBox As Decimal, ByVal etaDate As Date, ByVal valueIntransit As Decimal, ByVal valueSales As Decimal, ByVal row As Integer, ByVal col As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblPPDSIT (fldParId, fldItemCode, fldItemPerBox, fldQtyPerBox, fldDate, fldValueInTransit, fldValueSales, fldRow, fldCol) VALUES (@fldParId, @fldItemCode, @fldItemPerBox, @fldQtyPerBox, @fldDate, @fldValueInTransit, @fldValueSales, @fldRow, @fldCol)"
            myCmd.Parameters.AddWithValue("@fldParId", id)
            myCmd.Parameters.AddWithValue("@fldItemCode", itemCode)
            myCmd.Parameters.AddWithValue("@fldItemPerBox", itemPerBox)
            myCmd.Parameters.AddWithValue("@fldQtyPerBox", qtyPerBox)
            myCmd.Parameters.AddWithValue("@fldDate", etaDate)
            myCmd.Parameters.AddWithValue("@fldValueInTransit", valueIntransit)
            myCmd.Parameters.AddWithValue("@fldValueSales", valueSales)
            myCmd.Parameters.AddWithValue("@fldRow", row)
            myCmd.Parameters.AddWithValue("@fldCol", col)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addShiftRecDates(ByVal dateStart As Date, ByVal dateEnd As Date, ByVal source As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblShiftRecDates (fldFrom, fldTo, fldSource, fldDateAdded, fldAddedBy) VALUES (@fldFrom, @fldTo, @fldSource, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldFrom", dateStart)
            myCmd.Parameters.AddWithValue("@fldTo", dateEnd)
            myCmd.Parameters.AddWithValue("@fldSource", source)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addReqShiftData(ByVal mainId As String, ByVal line As String, ByVal workingHrs As Decimal, ByVal CT As Decimal, ByVal OA As Decimal, ByVal recDate As Date) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblShiftReqData (fldMainId, fldLine, fldWorkingHrs, fldCT, fldOA, fldDate) VALUES (@fldMainId, @fldLine, @fldWorkingHrs, @fldCT, @fldOA, @fldDate)"
            myCmd.Parameters.AddWithValue("@fldMainId", mainId)
            myCmd.Parameters.AddWithValue("@fldLine", line)
            myCmd.Parameters.AddWithValue("@fldWorkingHrs", workingHrs)
            myCmd.Parameters.AddWithValue("@fldCT", CT)
            myCmd.Parameters.AddWithValue("@fldOA", OA)
            myCmd.Parameters.AddWithValue("@fldDate", recDate)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteShiftReq(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try

            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE T0, T1, T2, T3
                                 FROM tblShiftRecDates T0 
                                 LEFT JOIN tblShiftReqDataH T1 ON T0.fldId = T1.fldMainId     
                                 LEFT JOIN tblShiftReqDataD T2 ON T1.fldInitHID = T2.fldMainId AND T1.fldDate = T2.fldDate
                                 LEFT JOIN tblShiftReqDataM T3 ON T3.fldMainId = T2.fldInitHID AND T3.fldDate = T2.fldDate 
                                 WHERE
                                 T0.fldId = @fldId"

            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            conn.Close()

        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDemandSource(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblPPDSH WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblPPDSETA WHERE fldParId = @fldParId"
            myCmd.Parameters.AddWithValue("@fldParId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblPPDSW WHERE fldParId = @fldParId"
            myCmd.Parameters.AddWithValue("@fldParId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblPPDSETDFEAP WHERE fldParId = @fldParId"
            myCmd.Parameters.AddWithValue("@fldParId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblPPDSETDM WHERE fldParId = @fldParId"
            myCmd.Parameters.AddWithValue("@fldParId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblPPDSIT WHERE fldParId = @fldParId"
            myCmd.Parameters.AddWithValue("@fldParId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblDemandGroupItems WHERE fldItemId = @fldItemId"
            myCmd.Parameters.AddWithValue("@fldItemId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addFFCLotControl(partNo As String, customerPartNo As String, mt1 As String, mt2 As String, leadwireColor As String, recLength As String, customer As String) As Boolean
        Dim Success As Boolean = True

        Dim myCmd As New MySqlCommand()
        Dim conn As New MySqlConnection(globalVariables.ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblLabels (fldType, fldPartNo, fldCustomerPartNo, fldMT1, fldMT2, fldColor, fldLength, fldCustomer, fldDateAdded, fldAddedBy) VALUES (@fldType, @fldPartNo, @fldCustomerPartNo, @fldMT1, @fldMT2, @fldColor, @fldLength, @fldCustomer, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldType", "FFC Lot Control")
            myCmd.Parameters.AddWithValue("@fldPartNo", partNo)
            myCmd.Parameters.AddWithValue("@fldCustomerPartNo", customerPartNo)
            myCmd.Parameters.AddWithValue("@fldMT1", mt1)
            myCmd.Parameters.AddWithValue("@fldMT2", mt2)
            myCmd.Parameters.AddWithValue("@fldColor", leadwireColor)
            myCmd.Parameters.AddWithValue("@fldLength", recLength)
            myCmd.Parameters.AddWithValue("@fldCustomer", customer)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            conn.Close()
        Catch ex As Exception
            Success = False
            RadMessageBox.Show("Function error: " & ex.Message, "WARNING", System.Windows.Forms.MessageBoxButtons.OK, RadMessageIcon.Exclamation)
        End Try

        Return Success
    End Function

    Shared Function addFGKanban(ByVal customerPartNo As String, ByVal itemCode As String, ByVal stdQty As String, ByVal customerCode As String, ByVal location As String, ByVal srcLine As String, ByVal partition As String, ByVal purpose As String, ByVal PONumber As String, ByVal remarks As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblLabels (fldType, fldCustomerPartNo, fldPartNo, fldCustomQty, fldCustomer, fldLocation, fldSRCLine, fldPartition, fldPurpose, fldPONo, fldRemarks, fldDateAdded, fldAddedBy) VALUES (@fldType, @fldCustomerPartNo, @fldPartNo, @fldCustomQty, @fldCustomer, @fldLocation, @fldSRCLine, @fldPartition, @fldPurpose, @fldPONo, @fldRemarks, @fldDateAdded, @fldAddedBy)"

            myCmd.Parameters.AddWithValue("@fldType", "FG Kanban")

            If customerPartNo.TrimStart.TrimEnd = String.Empty Then
                myCmd.Parameters.AddWithValue("@fldCustomerPartNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldCustomerPartNo", customerPartNo.TrimStart.TrimEnd)
            End If

            myCmd.Parameters.AddWithValue("@fldPartNo", itemCode.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCustomQty", stdQty)
            myCmd.Parameters.AddWithValue("@fldCustomer", customerCode)
            myCmd.Parameters.AddWithValue("@fldLocation", location.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldSRCLine", srcLine.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPartition", partition.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPurpose", purpose.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPONo", PONumber.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldRemarks", remarks.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now())
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False

            RadMessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addCalendarDaysCount(ByVal monthYear As Date, ByVal normal As Integer, ByVal co As Integer, ByVal special As Integer, ByVal sunday As Integer) As Boolean
        Dim Success As Boolean = True

        Dim myCmd As New MySqlCommand()
        Dim conn As New MySqlConnection(globalVariables.ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblCalendarDaysCount (fldMonthYear, fldNormal, fldCo, fldSpecial, fldSunday, fldDateAdded, fldAddedBy) VALUES (@fldMonthYear, @fldNormal, @fldCo, @fldSpecial, @fldSunday, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldMonthYear", monthYear)
            myCmd.Parameters.AddWithValue("@fldNormal", normal)
            myCmd.Parameters.AddWithValue("@fldCo", co)
            myCmd.Parameters.AddWithValue("@fldSpecial", special)
            myCmd.Parameters.AddWithValue("@fldSunday", sunday)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            conn.Close()
        Catch ex As Exception
            Success = False
            RadMessageBox.Show("Function error: " & ex.Message, "WARNING", System.Windows.Forms.MessageBoxButtons.OK, RadMessageIcon.Exclamation)
        End Try

        Return Success
    End Function

    Shared Function addDemandGroup(ByVal groupName As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDemandGroup (fldGroupName, fldDateAdded, fldAddedBy) VALUES (@fldGroupName, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldGroupName", groupName.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDemandGroup(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblDemandGroup WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblDemandGroupItems WHERE fldMainId = @fldMainId"
            myCmd.Parameters.AddWithValue("@fldMainId", id)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addDemandGroupItem(ByVal mainId As String, ByVal itemId As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblDemandGroupItems (fldMainId, fldItemId, fldDateAdded, fldAddedBy) VALUES (@fldMainId, @fldItemId, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldMainId", mainId)
            myCmd.Parameters.AddWithValue("@fldItemId", itemId)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDemandGroupItem(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblDemandGroupItems WHERE fldId = @fldId"
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function updateDailyReportWeldingPlan(ByVal parId As Integer, ByVal parVal As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "Update tblDailyReportWeldingPlan set fldPlan = @fldPlan where fldID = @fldID "
            myCmd.Parameters.AddWithValue("@fldID", parId)
            myCmd.Parameters.AddWithValue("@fldPlan", parVal)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDailyReportSRCOtherDetails(ByVal ID As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "Delete From tblDailyReportSRCOtherDetails where fldDRID = @fldDRID"
            myCmd.Parameters.AddWithValue("@fldDRID", ID)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDailyReportSRCAssy(ByVal ID As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "Delete From tblDailyReportSRCAssy where fldDRID = @fldDRID"
            myCmd.Parameters.AddWithValue("@fldDRID", ID)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDailyReportWeldingDefectsPW(ByVal ID As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "Delete From tblDailyReportWeldingDefectsPW where fldDRID = @fldDRID"
            myCmd.Parameters.AddWithValue("@fldDRID", ID)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDailyReportSRCRMWIP(ByVal ID As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "Delete From tblDailyReportSRCRMWIP where fldID = @fldID"
            myCmd.Parameters.AddWithValue("@fldID", ID)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function updateDailyReportSRCRMWIP(ByVal ID As Integer, ByVal parBoxNo As String, ByVal parLotNo As String, ByVal parCavNo As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "Update tblDailyReportSRCRMWIP set fldBoxNo = @fldBoxNo, fldLotNo = @fldLotNo, fldCavNo = @fldCavNo where fldID = @fldID "
            myCmd.Parameters.AddWithValue("@fldID", ID)
            myCmd.Parameters.AddWithValue("@fldBoxNo", parBoxNo)
            myCmd.Parameters.AddWithValue("@fldLotNo", parLotNo)
            myCmd.Parameters.AddWithValue("@parCavNo", parCavNo)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteDailyReportSRCManpower(ByVal ID As Integer) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "Delete from tblDailyReportSRCManpower where fldDRID = @fldDRID "
            myCmd.Parameters.AddWithValue("@fldDRID", ID)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editCustomer(ByVal id As Integer, ByVal desc As String, ByVal location As String, ByVal address As String, ByVal telNo As String, ByVal faxNo As String, ByVal businessType As String, ByVal contactPerson As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblCustomer SET fldDescription = @fldDescription, fldLocation = @fldLocation, fldAddress = @fldAddress, fldTelNo = @fldTelNo, fldFaxNo = @fldFaxNo, fldBusinessType = @fldBusinessType, fldContactPerson = @fldContactPerson WHERE fldId = @fldId "
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldDescription", desc.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldLocation", location.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldAddress", address.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTelNo", telNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldFaxNo", faxNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldBusinessType", businessType.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldContactPerson", contactPerson.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addPOHeader(ByVal fldPONo As String,
                                ByVal fldCustomer As String,
                                ByVal fldIssuedDate As Date,
                                ByVal fldDestination As String,
                                ByVal fldETA As Date,
                                ByVal fldETDFEAP As Date,
                                ByVal fldVendorPIC As String,
                                ByVal fldTradeTerms As String,
                                ByVal fldPaymentTerms As String,
                                ByVal fldVendorCurrency As String,
                                ByVal fldNote As String,
                                ByVal fldCompCode1 As String,
                                ByVal fldCompName1 As String,
                                ByVal fldPIC1 As String,
                                ByVal fldDesignation1 As String,
                                ByVal fldDept1 As String,
                                ByVal fldGroup1 As String,
                                ByVal fldAddress1 As String,
                                ByVal fldTelNo1 As String,
                                ByVal fldFaxNo1 As String,
                                ByVal fldCompCode2 As String,
                                ByVal fldCompName2 As String,
                                ByVal fldPIC2 As String,
                                ByVal fldDesignation2 As String,
                                ByVal fldDept2 As String,
                                ByVal fldGroup2 As String,
                                ByVal fldAddress2 As String,
                                ByVal fldTelNo2 As String,
                                ByVal fldFaxNo2 As String,
                                ByVal fldCheckCurrency As String) As Boolean

        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT 
                                tblPOH 
                                (
                                fldPONo, 
                                fldCustomer, 
                                fldIssuedDate, 
                                fldDestination, 
                                fldETA,
                                fldETDFEAP,
                                fldVendorPIC, 
                                fldTradeTerms, 
                                fldPaymentTerms, 
                                fldVendorCurrency, 
                                fldNote, 
                                fldCompCode1, 
                                fldCompName1, 
                                fldPIC1, 
                                fldDesignation1,
                                fldDept1, 
                                fldGroup1, 
                                fldAddress1, 
                                fldTelNo1, 
                                fldFaxNo1, 
                                fldCompCode2, 
                                fldCompName2, 
                                fldPIC2, 
                                fldDesignation2,
                                fldDept2, 
                                fldGroup2, 
                                fldAddress2, 
                                fldTelNo2, 
                                fldFaxNo2, 
                                fldCheckCurrency, 
                                fldAddedBy, 
                                fldDateAdded
                                ) 
                                VALUES 
                                (
                                @fldPONo, 
                                @fldCustomer, 
                                @fldIssuedDate, 
                                @fldDestination, 
                                @fldETA, 
                                @fldETDFEAP,
                                @fldVendorPIC, 
                                @fldTradeTerms, 
                                @fldPaymentTerms, 
                                @fldVendorCurrency, 
                                @fldNote, 
                                @fldCompCode1, 
                                @fldCompName1, 
                                @fldPIC1, 
                                @fldDesignation1,
                                @fldDept1, 
                                @fldGroup1, 
                                @fldAddress1, 
                                @fldTelNo1, 
                                @fldFaxNo1, 
                                @fldCompCode2, 
                                @fldCompName2, 
                                @fldPIC2, 
                                @fldDesignation2,
                                @fldDept2, 
                                @fldGroup2, 
                                @fldAddress2, 
                                @fldTelNo2, 
                                @fldFaxNo2, 
                                @fldCheckCurrency, 
                                @fldAddedBy, 
                                @fldDateAdded
                                )"

            myCmd.Parameters.AddWithValue("@fldPONo", fldPONo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCustomer", fldCustomer.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldIssuedDate", fldIssuedDate)
            myCmd.Parameters.AddWithValue("@fldDestination", fldDestination.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldETA", fldETA)
            myCmd.Parameters.AddWithValue("@fldETDFEAP", fldETDFEAP)
            myCmd.Parameters.AddWithValue("@fldVendorPIC", fldVendorPIC.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTradeTerms", fldTradeTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPaymentTerms", fldPaymentTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldVendorCurrency", fldVendorCurrency.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldNote", fldNote.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCompCode1", fldCompCode1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCompName1", fldCompName1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPIC1", fldPIC1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDesignation1", fldDesignation1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDept1", fldDept1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGroup1", fldGroup1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldAddress1", fldAddress1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTelNo1", fldTelNo1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldFaxNo1", fldFaxNo1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCompCode2", fldCompCode2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCompName2", fldCompName2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPIC2", fldPIC2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDesignation2", fldDesignation2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDept2", fldDept2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGroup2", fldGroup2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldAddress2", fldAddress2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTelNo2", fldTelNo2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldFaxNo2", fldFaxNo2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCheckCurrency", fldCheckCurrency.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", currentUser.Item("fldUsername"))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editPOHeader(ByVal id As String,
                                 ByVal fldIssuedDate As Date,
                                 ByVal fldDestination As String,
                                 ByVal fldETA As Date,
                                 ByVal fldETDFEAP As Date,
                                 ByVal fldVendorPIC As String,
                                 ByVal fldTradeTerms As String,
                                 ByVal fldPaymentTerms As String,
                                 ByVal fldVendorCurrency As String,
                                 ByVal fldNote As String,
                                 ByVal fldCompCode1 As String,
                                 ByVal fldCompName1 As String,
                                 ByVal fldPIC1 As String,
                                 ByVal fldDesignation1 As String,
                                 ByVal fldDept1 As String,
                                 ByVal fldGroup1 As String,
                                 ByVal fldAddress1 As String,
                                 ByVal fldTelNo1 As String,
                                 ByVal fldFaxNo1 As String,
                                 ByVal fldCompCode2 As String,
                                 ByVal fldCompName2 As String,
                                 ByVal fldPIC2 As String,
                                 ByVal fldDesignation2 As String,
                                 ByVal fldDept2 As String,
                                 ByVal fldGroup2 As String,
                                 ByVal fldAddress2 As String,
                                 ByVal fldTelNo2 As String,
                                 ByVal fldFaxNo2 As String,
                                 ByVal fldCheckCurrency As String) As Boolean

        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE 
                                 tblPOH 
                                 SET
                                 fldIssuedDate = @fldIssuedDate, 
                                 fldDestination = @fldDestination, 
                                 fldETA = @fldETA, 
                                 fldETDFEAP = @fldETDFEAP,
                                 fldVendorPIC = @fldVendorPIC, 
                                 fldTradeTerms = @fldTradeTerms, 
                                 fldPaymentTerms = @fldPaymentTerms, 
                                 fldVendorCurrency = @fldVendorCurrency, 
                                 fldNote = @fldNote, 
                                 fldCompCode1 = @fldCompCode1, 
                                 fldCompName1 = @fldCompName1, 
                                 fldPIC1 = @fldPIC1, 
                                 fldDesignation1 = @fldDesignation1,
                                 fldDept1 = @fldDept1,
                                 fldGroup1 = @fldGroup1,
                                 fldAddress1 = @fldAddress1,
                                 fldTelNo1 = @fldTelNo1,
                                 fldFaxNo1 = @fldFaxNo1,
                                 fldCompCode2 = @fldCompCode2, 
                                 fldCompName2 = @fldCompName2, 
                                 fldPIC2 = @fldPIC2, 
                                 fldDesignation2 = @fldDesignation2,
                                 fldDept2 = @fldDept2, 
                                 fldGroup2 = @fldGroup2, 
                                 fldAddress2 = @fldAddress2, 
                                 fldTelNo2 = @fldTelNo2, 
                                 fldFaxNo2 = @fldFaxNo2,  
                                 fldCheckCurrency = @fldCheckCurrency
                                 WHERE
                                 fldId = @fldId"

            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldIssuedDate", fldIssuedDate)
            myCmd.Parameters.AddWithValue("@fldDestination", fldDestination.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldETA", fldETA)
            myCmd.Parameters.AddWithValue("@fldETDFEAP", fldETDFEAP)
            myCmd.Parameters.AddWithValue("@fldVendorPIC", fldVendorPIC.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTradeTerms", fldTradeTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPaymentTerms", fldPaymentTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldVendorCurrency", fldVendorCurrency.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldNote", fldNote.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCompCode1", fldCompCode1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCompName1", fldCompName1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPIC1", fldPIC1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDesignation1", fldDesignation1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDept1", fldDept1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGroup1", fldGroup1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldAddress1", fldAddress1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTelNo1", fldTelNo1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldFaxNo1", fldFaxNo1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCompCode2", fldCompCode2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCompName2", fldCompName2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPIC2", fldPIC2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDesignation2", fldDesignation2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDept2", fldDept2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGroup2", fldGroup2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldAddress2", fldAddress2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTelNo2", fldTelNo2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldFaxNo2", fldFaxNo2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCheckCurrency", fldCheckCurrency.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addPOItem(ByVal fldPONo As String, ByVal fldItemNo As Integer, ByVal fldCustomerPartNo As String, ByVal fldUnitPrice1 As Decimal, ByVal fldUnitPrice2 As Decimal, ByVal fldStdLot As Decimal, ByVal fldQty As Decimal, ByVal fldRemarks As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT tblPOD (fldPONo, fldItemNo, fldCustomerPartNo, fldUnitPrice1, fldUnitPrice2, fldStdLot, fldQty, fldRemarks) VALUES (@fldPONo, @fldItemNo, @fldCustomerPartNo, @fldUnitPrice1, @fldUnitPrice2, @fldStdLot, @fldQty, @fldRemarks) "
            myCmd.Parameters.AddWithValue("@fldPONo", fldPONo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldItemNo", fldItemNo)
            myCmd.Parameters.AddWithValue("@fldCustomerPartNo", fldCustomerPartNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldUnitPrice1", fldUnitPrice1)
            myCmd.Parameters.AddWithValue("@fldUnitPrice2", fldUnitPrice2)
            myCmd.Parameters.AddWithValue("@fldStdLot", fldStdLot)
            myCmd.Parameters.AddWithValue("@fldQty", fldQty)
            myCmd.Parameters.AddWithValue("@fldRemarks", fldRemarks.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success
    End Function

    Shared Function editPOItem(ByVal id As String, ByVal fldUnitPrice1 As Decimal, ByVal fldUnitPrice2 As Decimal, ByVal fldStdLot As Decimal, ByVal fldQty As Decimal, ByVal fldRemarks As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE 
                                 tblPOD 
                                 SET
                                 fldUnitPrice1 = @fldUnitPrice1, 
                                 fldUnitPrice2 = @fldUnitPrice2, 
                                 fldStdLot = @fldStdLot,  
                                 fldQty = @fldQty, 
                                 fldRemarks = @fldRemarks
                                 WHERE
                                 fldId = @fldId"

            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldUnitPrice1", fldUnitPrice1)
            myCmd.Parameters.AddWithValue("@fldUnitPrice2", fldUnitPrice2)
            myCmd.Parameters.AddWithValue("@fldStdLot", fldStdLot)
            myCmd.Parameters.AddWithValue("@fldQty", fldQty)
            myCmd.Parameters.AddWithValue("@fldRemarks", fldRemarks.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success
    End Function

    Shared Function deletePOItem(ByVal id As String, ByVal PONo As String, ByVal customerPartNo As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try

            Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldId FROM tblItemPl WHERE fldPONumber = '" & PONo & "' AND fldCustomerPartNumber = '" & customerPartNo & "' LIMIT 1 ")

            If row Is Nothing Then

                conn.Open()
                myCmd.Connection = conn

                myCmd.CommandText = "DELETE
                                     FROM
                                     tblPOD                                  
                                     WHERE
                                     fldId = @fldId"

                myCmd.Parameters.AddWithValue("@fldId", id)

                myCmd.ExecuteNonQuery()

                conn.Close()

            End If

        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success
    End Function

    Shared Function editCustomer(ByVal id As String, ByVal companyName As String, ByVal TIN As String, ByVal location As String, ByVal destination As String, ByVal tradeTerms As String, ByVal paymentTerms As String, ByVal businessType As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblCustomer SET fldDescription = @fldDescription, fldTIN = @fldTIN, fldLocation = @fldLocation, fldDestination = @fldDestination, fldTradeTerms = @fldTradeTerms, fldPaymentTerms = @fldPaymentTerms, fldBusinessType = @fldBusinessType WHERE fldId = @fldId "
            myCmd.Parameters.AddWithValue("@fldId", id)
            myCmd.Parameters.AddWithValue("@fldDescription", companyName.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTIN", TIN.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldLocation", location.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDestination", destination.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTradeTerms", tradeTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPaymentTerms", paymentTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldBusinessType", businessType.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addContactPerson(ByVal custCode As String, ByVal firstName As String, ByVal middleName As String, ByVal lastName As String, ByVal address As String, ByVal dept As String, ByVal group As String, ByVal telNo As String, ByVal faxNo As String, ByVal email As String, ByVal designation As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT tblContactPersons (fldCustCode, fldFirstName, fldMiddleName, fldLastName, fldAddress, fldDepartment, fldGroup, fldTelNo, fldFaxNo, fldEmailAddress, fldDesignation) VALUES (@fldCustCode, @fldFirstName, @fldMiddleName, @fldLastName, @fldAddress, @fldDepartment, @fldGroup, @fldTelNo, @fldFaxNo, @fldEmailAddress, @fldDesignation) "
            myCmd.Parameters.AddWithValue("@fldCustCode", custCode)
            myCmd.Parameters.AddWithValue("@fldFirstName", firstName.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMiddleName", middleName.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldLastName", lastName.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldAddress", address.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDepartment", dept.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldGroup", group.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTelNo", telNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldFaxNo", faxNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldEmailAddress", email.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDesignation", designation.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteContactPerson(ByVal id As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblContactPersons WHERE fldId = @fldId "
            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deletePO(ByVal PONo As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM tblPOH WHERE fldPONo = @fldPONo "
            myCmd.Parameters.AddWithValue("@fldPONo", PONo)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            myCmd.CommandText = "DELETE FROM tblPOD WHERE fldPONo = @fldPONo "
            myCmd.Parameters.AddWithValue("@fldPONo", PONo)

            myCmd.ExecuteNonQuery()
            myCmd.Parameters.Clear()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addHeaderPL(ByVal plName As String, ByVal customerCode As String, ByVal destination As String, ByVal containerNo As String, ByVal plDate As Date, ByVal etd As Date, ByVal etaDestination As String, ByVal shippedVia As String, ByVal inspector As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblHeaderPL (fldName, fldCustomerCode, fldDestination, fldContainerNo, fldDate, fldETD, fldETADestination, fldShippedVia, fldInspector, fldAddedBy, fldDateAdded) VALUES (@fldName, @fldCustomerCode, @fldDestination, @fldContainerNo, @fldDate, @fldETD, @fldETADestination, @fldShippedVia, @fldInspector, @fldAddedBy, @fldDateAdded)"
            myCmd.Parameters.AddWithValue("@fldName", plName.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCustomerCode", customerCode.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDestination", destination.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldContainerNo", containerNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDate", plDate)
            myCmd.Parameters.AddWithValue("@fldETD", etd)
            myCmd.Parameters.AddWithValue("@fldETADestination", etaDestination.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldShippedVia", shippedVia)
            myCmd.Parameters.AddWithValue("@fldInspector", inspector.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function editHeaderPL(ByVal id As String, ByVal plName As String, ByVal customerCode As String, ByVal destination As String, ByVal containerNo As String, ByVal plDate As Date, ByVal etd As Date, ByVal etaDestination As String, ByVal shippedVia As String, ByVal inspector As String, ByVal closed As Boolean) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE 
                                 tblHeaderPL 
                                 SET 
                                 fldName = @fldName, 
                                 fldCustomerCode = @fldCustomerCode, 
                                 fldDestination = @fldDestination, 
                                 fldContainerNo = @fldContainerNo, 
                                 fldDate = @fldDate, 
                                 fldETD = @fldETD, 
                                 fldETADestination = @fldETADestination, 
                                 fldShippedVia = @fldShippedVia, 
                                 fldInspector = @fldInspector,
                                 fldClosed = @fldClosed,
                                 fldUpdatedBy = @fldUpdatedBy,
                                 fldDateUpdated = @fldDateUpdated
                                 WHERE 
                                 fldID = @fldID"

            myCmd.Parameters.AddWithValue("@fldID", id)
            myCmd.Parameters.AddWithValue("@fldName", plName.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCustomerCode", customerCode.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDestination", destination.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldContainerNo", containerNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDate", plDate)
            myCmd.Parameters.AddWithValue("@fldETD", etd)
            myCmd.Parameters.AddWithValue("@fldETADestination", etaDestination.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldShippedVia", shippedVia)
            myCmd.Parameters.AddWithValue("@fldInspector", inspector.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldClosed", closed)
            myCmd.Parameters.AddWithValue("@fldUpdatedBy", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateUpdated", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addItemPL(ByVal parHeaderID As Integer,
                              ByVal parType As String,
                              ByVal parPONumber As String,
                              ByVal parDescription As String,
                              ByVal parCustomerPartNumber As String,
                              ByVal parPartName As String,
                              ByVal parModelCode As String,
                              ByVal parNetWeight As String,
                              ByVal parGrossWeight As String,
                              ByVal parM3 As String,
                              ByVal parL As Double,
                              ByVal parW As Double,
                              ByVal parH As Double,
                              ByVal parLotNumber As String,
                              ByVal parPalletNumber As Integer,
                              ByVal parPalletNumberYear As Integer,
                              ByVal parPalletID As Integer,
                              ByVal parContainerID As Integer,
                              ByVal parQty As Integer,
                              ByVal parUOM As String,
                              ByVal parContainerPalletNumber As Integer,
                              ByVal parTimesDelivered As String,
                              ByVal parECINumber As String,
                              ByVal parECIDescription As String,
                              ByVal parRemarks As String,
                              ByVal parLCSID As String,
                              ByVal parCSVFileName As String,
                              ByVal parDateUploadedToFSIB As Nullable(Of DateTime),
                              ByVal parCustCode As String) As Boolean

        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT 
                                 INTO 
                                 tblItemPL 
                                 (
		                            fldHeaderID, 
                                    fldType,
		                            fldPONumber, 
                                    fldDescription,
                                    fldCustomerPartNumber,
                                    fldPartName,
                                    fldModelCode,
		                            fldNetWeight,
		                            fldGrossWeight,
                                    fldM3,
                                    fldL,
                                    fldW,
                                    fldH,
                                    fldLotNumber,
                                    fldPalletNumber, 
                                    fldPalletNumberYear, 
                                    fldPalletID,
                                    fldContainerID,
                                    fldQty, 
                                    fldUOM, 
                                    fldContainerPalletNumber, 
                                    fldECINumber, 
                                    fldTimesDelivered, 
                                    fldECIDescription, 
                                    fldRemarks, 
                                    fldLCSID,
                                    fldCSVFileName,
                                    fldDateUploadedToFSIB,
                                    fldCustCode,
                                    fldEmpAdded, 
                                    fldDateAdded
		                            )
		                            VALUES 
		                            (
		                            @fldHeaderID, 
                                    @fldType,
		                            @fldPONumber, 
                                    @fldDescription,
                                    @fldCustomerPartNumber,
                                    @fldPartName,
                                    @fldModelCode,
		                            @fldNetWeight,
		                            @fldGrossWeight,
                                    @fldM3,
                                    @fldL,
                                    @fldW,
                                    @fldH,
                                    @fldLotNumber,
                                    @fldPalletNumber, 
                                    @fldPalletNumberYear, 
                                    @fldPalletID,
                                    @fldContainerID,
                                    @fldQty, 
                                    @fldUOM, 
                                    @fldContainerPalletNumber, 
                                    @fldECINumber, 
                                    @fldTimesDelivered, 
                                    @fldECIDescription, 
                                    @fldRemarks, 
                                    @fldLCSID,
                                    @fldCSVFileName,
                                    @fldDateUploadedToFSIB,
                                    @fldCustCode,
                                    @fldEmpAdded, 
                                    @fldDateAdded
                                   )"

            myCmd.Parameters.AddWithValue("@fldHeaderID", parHeaderID)
            myCmd.Parameters.AddWithValue("@fldType", parType)
            myCmd.Parameters.AddWithValue("@fldPONumber", parPONumber.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDescription", parDescription.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCustomerPartNumber", parCustomerPartNumber.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPartName", parPartName.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldModelCode", parModelCode.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldNetWeight", parNetWeight)
            myCmd.Parameters.AddWithValue("@fldGrossWeight", parGrossWeight)
            myCmd.Parameters.AddWithValue("@fldM3", parM3)
            myCmd.Parameters.AddWithValue("@fldL", parL)
            myCmd.Parameters.AddWithValue("@fldW", parW)
            myCmd.Parameters.AddWithValue("@fldH", parH)
            myCmd.Parameters.AddWithValue("@fldLotNumber", parLotNumber.TrimStart.TrimEnd)

            If parPalletNumber = Nothing Then
                myCmd.Parameters.AddWithValue("@fldPalletNumber", 0)
            Else
                myCmd.Parameters.AddWithValue("@fldPalletNumber", parPalletNumber)
            End If

            If parPalletNumberYear = Nothing Then
                myCmd.Parameters.AddWithValue("@fldPalletNumberYear", 0)
            Else
                myCmd.Parameters.AddWithValue("@fldPalletNumberYear", parPalletNumberYear)
            End If

            If parPalletID = Nothing Then
                myCmd.Parameters.AddWithValue("@fldPalletID", 0)
            Else
                myCmd.Parameters.AddWithValue("@fldPalletID", parPalletID)
            End If

            myCmd.Parameters.AddWithValue("@fldContainerID", parContainerID)
            myCmd.Parameters.AddWithValue("@fldQty", parQty)
            myCmd.Parameters.AddWithValue("@fldUOM", parUOM)
            myCmd.Parameters.AddWithValue("@fldContainerPalletNumber", parContainerPalletNumber)
            myCmd.Parameters.AddWithValue("@fldECINumber", parECINumber.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTimesDelivered", parTimesDelivered.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldECIDescription", parECIDescription.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldRemarks", parRemarks.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldLCSID", parLCSID.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCSVFileName", parCSVFileName.TrimStart.TrimEnd)

            If parDateUploadedToFSIB Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldDateUploadedToFSIB", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldDateUploadedToFSIB", parDateUploadedToFSIB)
            End If

            myCmd.Parameters.AddWithValue("@fldCustCode", parCustCode)
            myCmd.Parameters.AddWithValue("@fldEmpAdded", globalVariables.currentUser("fldUsername"))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()

            'addUsedQtyInPO(parPONumber, parCustomerPartNumber, parQty)

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success
    End Function

    Shared Function addUsedQtyInPO(ByVal PONo As String, ByVal customerPartNo As String, ByVal qty As Decimal) As Boolean

        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE 
                                 tblPOD 
                                 SET 
                                 fldUsedQty = (fldUsedQty + @fldUsedQty)
                                 WHERE 
                                 fldPONo = @fldPONo AND fldCustomerPartNo = @fldCustomerPartNo"

            myCmd.Parameters.AddWithValue("@fldPONo", PONo)
            myCmd.Parameters.AddWithValue("@fldCustomerPartNo", customerPartNo)
            myCmd.Parameters.AddWithValue("@fldUsedQty", qty)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success

    End Function

    Shared Function deleteHeaderPL(ByVal id As String) As Boolean

        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldID, fldPONumber, fldCustomerPartNumber, fldQty FROM tblItemPL WHERE fldHeaderID = '" & id & "' ")

            Dim rowId As String
            Dim rowCustomerPartNo As String
            Dim rowPONo As String
            Dim rowQty As Decimal

            For Each row As DataRow In dt.Rows

                rowId = Convert.ToString(row.Item("fldID"))
                rowCustomerPartNo = Convert.ToString(row.Item("fldCustomerPartNumber"))
                rowPONo = Convert.ToString(row.Item("fldPONumber"))
                rowQty = Convert.ToDecimal(row.Item("fldQty"))

                deletePLItem(rowId, rowPONo, rowCustomerPartNo, rowQty)

            Next

            myCmd.CommandText = "DELETE FROM tblHeaderPL WHERE fldID = @fldID"
            myCmd.Parameters.AddWithValue("@fldID", id)

            myCmd.ExecuteNonQuery()

            myCmd.CommandText = "DELETE FROM tblPalletNoPerPL WHERE fldPLID = @fldPLID"
            myCmd.Parameters.AddWithValue("@fldPLID", id)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success

    End Function

    Shared Function minusUsedQtyInPO(ByVal PONo As String, ByVal customerPartNo As String, ByVal qty As Decimal) As Boolean

        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE 
                                 tblPOD 
                                 SET 
                                 fldUsedQty = IF(fldUsedQty > 0, (fldUsedQty - @fldUsedQty), 0)
                                 WHERE 
                                 fldPONo = @fldPONo AND fldCustomerPartNo = @fldCustomerPartNo"

            myCmd.Parameters.AddWithValue("@fldPONo", PONo)
            myCmd.Parameters.AddWithValue("@fldCustomerPartNo", customerPartNo)
            myCmd.Parameters.AddWithValue("@fldUsedQty", qty)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success

    End Function

    Shared Function deletePLItem(ByVal id As String, ByVal poNo As String, ByVal customerPartNo As String, ByVal qty As Decimal) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE
                                 FROM
                                 tblItemPL                                 
                                 WHERE
                                 fldId = @fldId"

            myCmd.Parameters.AddWithValue("@fldId", id)

            myCmd.ExecuteNonQuery()

            'minusUsedQtyInPO(poNo, customerPartNo, qty)

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success
    End Function

    Shared Function addInvoiceHeader(ByVal PLID As String,
                                     ByVal invoiceNo As String,
                                     ByVal invoiceDate As Date,
                                     ByVal triangularTrade As Boolean,
                                     ByVal activity As String,
                                     ByVal customer1 As String,
                                     ByVal compName1 As String,
                                     ByVal PIC1 As String,
                                     ByVal PIC1Pos As String,
                                     ByVal dept1 As String,
                                     ByVal address1 As String,
                                     ByVal telNo1 As String,
                                     ByVal faxNo1 As String,
                                     ByVal customer2 As String,
                                     ByVal compName2 As String,
                                     ByVal PIC2 As String,
                                     ByVal PIC2Pos As String,
                                     ByVal dept2 As String,
                                     ByVal address2 As String,
                                     ByVal telNo2 As String,
                                     ByVal faxNo2 As String,
                                     ByVal etdMnl As Nullable(Of Date),
                                     ByVal etdFEAP As Nullable(Of Date),
                                     ByVal ETACustomer As Nullable(Of Date),
                                     ByVal drNo As String,
                                     ByVal poNo As String,
                                     ByVal pcNo As String,
                                     ByVal paymentTerms As String,
                                     ByVal freightTerms As String,
                                     ByVal tradeTerms As String,
                                     ByVal freightCondition As String,
                                     ByVal noOfDays As Integer,
                                     ByVal currency As String,
                                     ByVal forexJPY As String,
                                     ByVal forexUSD As String,
                                     ByVal shippedVia As String,
                                     ByVal sailingOnOrAbout As Date,
                                     ByVal invoiceUOM As String,
                                     ByVal noOfPackages As String,
                                     ByVal packingStyle As String,
                                     ByVal preparedBy As String,
                                     ByVal preparedByName As String,
                                     ByVal preparedByPosition As String,
                                     ByVal checkedBy As String,
                                     ByVal checkedByName As String,
                                     ByVal checkedByPosition As String,
                                     ByVal notedBy As String,
                                     ByVal notedByName As String,
                                     ByVal notedByPosition As String,
                                     ByVal approvedBy As String,
                                     ByVal approvedByName As String,
                                     ByVal approvedByPosition As String,
                                     ByVal BIRReference As String,
                                     ByVal bankAccount As String
                                     ) As Boolean

        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO 
                                 tblInvoice 
                                 (
                                    fldPLID,
                                    fldInvoiceNo,
                                    fldInvoiceDate,
                                    fldActivity,
                                    fldCustomer,
                                    fldTriangularTrade,
                                    fldShippedTo,
                                    fldShippedToCompName,
                                    fldShippedToPIC,
                                    fldShippedToPos,
                                    fldShippedToDept,
                                    fldShippedToAddress,
                                    fldShippedToTelNo,
                                    fldShippedToFaxNo,
                                    fldSoldTo,
                                    fldSoldToCompName,
                                    fldSoldToPIC,
                                    fldSoldToPos,
                                    fldSoldToDept,
                                    fldSoldToAddress,
                                    fldSoldToTelNo,
                                    fldSoldToFaxNo,
                                    fldETDFEAP,
                                    fldETDManila,                                    
                                    fldETACustomer,
                                    fldDRNo,
                                    fldPONo,
                                    fldPCNo,
                                    fldTerms,
                                    fldFreightTerms,
                                    fldTradeTerms,
                                    fldFreightCondition,
                                    fldNoOfDays,
                                    fldCurrency,
                                    fldForex,
                                    fldForexUSD,
                                    fldShipVia,
                                    fldSailingOnOrAbout,
                                    fldInvoiceUOM,
                                    fldNoOfPackages,
                                    fldPackingStyle,
                                    fldPreparedBy,
                                    fldPreparedByName,
                                    fldPreparedByPosition,
                                    fldCheckedBy,
                                    fldCheckedByName,
                                    fldCheckedByPosition,
                                    fldNotedBy,
                                    fldNotedByName,
                                    fldNotedByPosition,
                                    fldApprovedBy,
                                    fldApprovedByName,
                                    fldApprovedByPosition,
                                    fldBIRReferenceID,
                                    fldAccountNo,
                                    fldDateAdded,
                                    fldAddedBy
                                 )
                                 VALUES
                                 (
                                    @fldPLID,
                                    @fldInvoiceNo,
                                    @fldInvoiceDate,
                                    @fldActivity,
                                    @fldCustomer,
                                    @fldTriangularTrade,
                                    @fldShippedTo,
                                    @fldShippedToCompName,
                                    @fldShippedToPIC,
                                    @fldShippedToPos,
                                    @fldShippedToDept,
                                    @fldShippedToAddress,
                                    @fldShippedToTelNo,
                                    @fldShippedToFaxNo,
                                    @fldSoldTo,
                                    @fldSoldToCompName,
                                    @fldSoldToPIC,
                                    @fldSoldToPos,
                                    @fldSoldToDept,
                                    @fldSoldToAddress,
                                    @fldSoldToTelNo,
                                    @fldSoldToFaxNo,
                                    @fldETDFEAP,
                                    @fldETDManila,                                    
                                    @fldETACustomer,
                                    @fldDRNo,
                                    @fldPONo,
                                    @fldPCNo,
                                    @fldTerms,
                                    @fldFreightTerms,
                                    @fldTradeTerms,
                                    @fldFreightCondition,
                                    @fldNoOfDays,
                                    @fldCurrency,
                                    @fldForex,
                                    @fldForexUSD,
                                    @fldShipVia,
                                    @fldSailingOnOrAbout,
                                    @fldInvoiceUOM,
                                    @fldNoOfPackages,
                                    @fldPackingStyle,
                                    @fldPreparedBy,
                                    @fldPreparedByName,
                                    @fldPreparedByPosition,
                                    @fldCheckedBy,
                                    @fldCheckedByName,
                                    @fldCheckedByPosition,
                                    @fldNotedBy,
                                    @fldNotedByName,
                                    @fldNotedByPosition,
                                    @fldApprovedBy,
                                    @fldApprovedByName,
                                    @fldApprovedByPosition,
                                    @fldBIRReferenceID,
                                    @fldAccountNo,
                                    @fldDateAdded,
                                    @fldAddedBy    
                                 )"

            myCmd.Parameters.AddWithValue("@fldPLID", PLID)
            myCmd.Parameters.AddWithValue("@fldInvoiceNo", invoiceNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldInvoiceDate", invoiceDate)
            myCmd.Parameters.AddWithValue("@fldActivity", activity)
            myCmd.Parameters.AddWithValue("@fldCustomer", customer1)
            myCmd.Parameters.AddWithValue("@fldTriangularTrade", triangularTrade)
            myCmd.Parameters.AddWithValue("@fldShippedTo", customer1)
            myCmd.Parameters.AddWithValue("@fldShippedToCompName", compName1)
            myCmd.Parameters.AddWithValue("@fldShippedToPIC", PIC1)
            myCmd.Parameters.AddWithValue("@fldShippedToPos", PIC1Pos)
            myCmd.Parameters.AddWithValue("@fldShippedToDept", dept1)
            myCmd.Parameters.AddWithValue("@fldShippedToAddress", address1)
            myCmd.Parameters.AddWithValue("@fldShippedToTelNo", telNo1)
            myCmd.Parameters.AddWithValue("@fldShippedToFaxNo", faxNo1)

            If customer2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldTo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldTo", customer2)
            End If

            If compName2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToCompName", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToCompName", compName2)
            End If

            If PIC2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToPIC", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToPIC", PIC2)
            End If

            If PIC2Pos Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToPos", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToPos", PIC2Pos)
            End If

            If dept2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToDept", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToDept", dept2)
            End If

            If address2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToAddress", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToAddress", address2)
            End If

            If telNo2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToTelNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToTelNo", telNo2)
            End If

            If faxNo2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToFaxNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToFaxNo", faxNo2)
            End If

            If etdFEAP Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldETDFEAP", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldETDFEAP", etdFEAP)
            End If

            If etdMnl Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldETDManila", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldETDManila", etdMnl)
            End If

            If ETACustomer Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldETACustomer", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldETACustomer", ETACustomer)
            End If

            myCmd.Parameters.AddWithValue("@fldDRNo", drNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPONo", poNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPCNo", pcNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTerms", paymentTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldFreightTerms", freightTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTradeTerms", tradeTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldFreightCondition", freightCondition.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldNoOfDays", noOfDays)
            myCmd.Parameters.AddWithValue("@fldCurrency", currency)
            myCmd.Parameters.AddWithValue("@fldForex", forexJPY)
            myCmd.Parameters.AddWithValue("@fldForexUSD", forexUSD)
            myCmd.Parameters.AddWithValue("@fldShipVia", shippedVia)
            myCmd.Parameters.AddWithValue("@fldSailingOnOrAbout", sailingOnOrAbout)
            myCmd.Parameters.AddWithValue("@fldInvoiceUOM", invoiceUOM)
            myCmd.Parameters.AddWithValue("@fldNoOfPackages", noOfPackages)
            myCmd.Parameters.AddWithValue("@fldPackingStyle", packingStyle.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPreparedBy", preparedBy)
            myCmd.Parameters.AddWithValue("@fldPreparedByName", preparedByName)
            myCmd.Parameters.AddWithValue("@fldPreparedByPosition", preparedByPosition)
            myCmd.Parameters.AddWithValue("@fldCheckedBy", checkedBy)
            myCmd.Parameters.AddWithValue("@fldCheckedByName", checkedByName)
            myCmd.Parameters.AddWithValue("@fldCheckedByPosition", checkedByPosition)
            myCmd.Parameters.AddWithValue("@fldNotedBy", notedBy)
            myCmd.Parameters.AddWithValue("@fldNotedByName", notedByName)
            myCmd.Parameters.AddWithValue("@fldNotedByPosition", notedByPosition)
            myCmd.Parameters.AddWithValue("@fldApprovedBy", approvedBy)
            myCmd.Parameters.AddWithValue("@fldApprovedByName", approvedByName)
            myCmd.Parameters.AddWithValue("@fldApprovedByPosition", approvedByPosition)
            myCmd.Parameters.AddWithValue("@fldBIRReferenceID", BIRReference)

            If bankAccount Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldAccountNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldAccountNo", bankAccount)
            End If

            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", globalVariables.currentUser("fldUsername"))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success

    End Function

    Shared Function addInvoiceHeaderTriangularTrade(ByVal invoiceNo As String,
                                     ByVal invoiceDate As Date,
                                     ByVal activity As String,
                                     ByVal customer1 As String,
                                     ByVal compName1 As String,
                                     ByVal PIC1 As String,
                                     ByVal PIC1Pos As String,
                                     ByVal dept1 As String,
                                     ByVal address1 As String,
                                     ByVal telNo1 As String,
                                     ByVal faxNo1 As String,
                                     ByVal customer2 As String,
                                     ByVal compName2 As String,
                                     ByVal PIC2 As String,
                                     ByVal PIC2Pos As String,
                                     ByVal dept2 As String,
                                     ByVal address2 As String,
                                     ByVal telNo2 As String,
                                     ByVal faxNo2 As String,
                                     ByVal etdMnl As Nullable(Of Date),
                                     ByVal etdFEAP As Nullable(Of Date),
                                     ByVal ETACustomer As Nullable(Of Date),
                                     ByVal poNo As String,
                                     ByVal paymentTerms As String,
                                     ByVal tradeTerms As String,
                                     ByVal noOfDays As Integer,
                                     ByVal currency As String,
                                     ByVal shippedVia As String,
                                     ByVal sailingOnOrAbout As Date,
                                     ByVal invoiceUOM As String,
                                     ByVal noOfPackages As String,
                                     ByVal packingStyle As String
                                     ) As Boolean

        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO 
                                 tblInvoice 
                                 (                                    
                                    fldInvoiceNo,
                                    fldInvoiceDate,
                                    fldActivity,
                                    fldCustomer,                                    
                                    fldShippedTo,
                                    fldShippedToCompName,
                                    fldShippedToPIC,
                                    fldShippedToPos,
                                    fldShippedToDept,
                                    fldShippedToAddress,
                                    fldShippedToTelNo,
                                    fldShippedToFaxNo,
                                    fldSoldTo,
                                    fldSoldToCompName,
                                    fldSoldToPIC,
                                    fldSoldToPos,
                                    fldSoldToDept,
                                    fldSoldToAddress,
                                    fldSoldToTelNo,
                                    fldSoldToFaxNo,
                                    fldETDFEAP,
                                    fldETDManila,                                    
                                    fldETACustomer,                                    
                                    fldPONo,                                    
                                    fldTerms,                                    
                                    fldTradeTerms,                                    
                                    fldNoOfDays,
                                    fldCurrency,
                                    fldForex,                                    
                                    fldShipVia,
                                    fldSailingOnOrAbout,
                                    fldInvoiceUOM,
                                    fldNoOfPackages,
                                    fldPackingStyle,                                    
                                    fldDateAdded,
                                    fldAddedBy
                                 )
                                 VALUES
                                 (
                                    @fldInvoiceNo,
                                    @fldInvoiceDate,
                                    @fldActivity,
                                    @fldCustomer,                                    
                                    @fldShippedTo,
                                    @fldShippedToCompName,
                                    @fldShippedToPIC,
                                    @fldShippedToPos,
                                    @fldShippedToDept,
                                    @fldShippedToAddress,
                                    @fldShippedToTelNo,
                                    @fldShippedToFaxNo,
                                    @fldSoldTo,
                                    @fldSoldToCompName,
                                    @fldSoldToPIC,
                                    @fldSoldToPos,
                                    @fldSoldToDept,
                                    @fldSoldToAddress,
                                    @fldSoldToTelNo,
                                    @fldSoldToFaxNo,
                                    @fldETDFEAP,
                                    @fldETDManila,                                    
                                    @fldETACustomer,                                    
                                    @fldPONo,                                    
                                    @fldTerms,                                    
                                    @fldTradeTerms,                                    
                                    @fldNoOfDays,
                                    @fldCurrency,
                                    @fldForex,                                    
                                    @fldShipVia,
                                    @fldSailingOnOrAbout,
                                    @fldInvoiceUOM,
                                    @fldNoOfPackages,
                                    @fldPackingStyle,                                    
                                    @fldDateAdded,
                                    @fldAddedBy
                                 )"

            myCmd.Parameters.AddWithValue("@fldInvoiceNo", invoiceNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldInvoiceDate", invoiceDate)
            myCmd.Parameters.AddWithValue("@fldActivity", activity)
            myCmd.Parameters.AddWithValue("@fldCustomer", customer1)
            myCmd.Parameters.AddWithValue("@fldShippedTo", customer1)
            myCmd.Parameters.AddWithValue("@fldShippedToCompName", compName1)
            myCmd.Parameters.AddWithValue("@fldShippedToPIC", PIC1)
            myCmd.Parameters.AddWithValue("@fldShippedToPos", PIC1Pos)
            myCmd.Parameters.AddWithValue("@fldShippedToDept", dept1)
            myCmd.Parameters.AddWithValue("@fldShippedToAddress", address1)
            myCmd.Parameters.AddWithValue("@fldShippedToTelNo", telNo1)
            myCmd.Parameters.AddWithValue("@fldShippedToFaxNo", faxNo1)

            If customer2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldTo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldTo", customer2)
            End If

            If compName2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToCompName", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToCompName", compName2)
            End If

            If PIC2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToPIC", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToPIC", PIC2)
            End If

            If PIC2Pos Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToPos", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToPos", PIC2Pos)
            End If

            If dept2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToDept", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToDept", dept2)
            End If

            If address2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToAddress", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToAddress", address2)
            End If

            If telNo2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToTelNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToTelNo", telNo2)
            End If

            If faxNo2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToFaxNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToFaxNo", faxNo2)
            End If

            If etdFEAP Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldETDFEAP", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldETDFEAP", etdFEAP)
            End If

            If etdMnl Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldETDManila", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldETDManila", etdMnl)
            End If

            If ETACustomer Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldETACustomer", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldETACustomer", ETACustomer)
            End If

            myCmd.Parameters.AddWithValue("@fldPONo", poNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTerms", paymentTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTradeTerms", tradeTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldNoOfDays", noOfDays)
            myCmd.Parameters.AddWithValue("@fldCurrency", currency)
            myCmd.Parameters.AddWithValue("@fldShipVia", shippedVia)
            myCmd.Parameters.AddWithValue("@fldSailingOnOrAbout", sailingOnOrAbout)
            myCmd.Parameters.AddWithValue("@fldInvoiceUOM", invoiceUOM)
            myCmd.Parameters.AddWithValue("@fldNoOfPackages", noOfPackages)
            myCmd.Parameters.AddWithValue("@fldPackingStyle", packingStyle.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", globalVariables.currentUser("fldUsername"))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success

    End Function

    Shared Function editInvoiceHeader(ByVal id As String,
                                     ByVal invoiceDate As Date,
                                     ByVal triangularTrade As Boolean,
                                     ByVal customer1 As String,
                                     ByVal compName1 As String,
                                     ByVal PIC1 As String,
                                     ByVal PIC1Pos As String,
                                     ByVal dept1 As String,
                                     ByVal address1 As String,
                                     ByVal telNo1 As String,
                                     ByVal faxNo1 As String,
                                     ByVal customer2 As String,
                                     ByVal compName2 As String,
                                     ByVal PIC2 As String,
                                     ByVal PIC2Pos As String,
                                     ByVal dept2 As String,
                                     ByVal address2 As String,
                                     ByVal telNo2 As String,
                                     ByVal faxNo2 As String,
                                     ByVal etdMnl As Nullable(Of Date),
                                     ByVal etdFEAP As Nullable(Of Date),
                                     ByVal ETACustomer As Nullable(Of Date),
                                     ByVal drNo As String,
                                     ByVal poNo As String,
                                     ByVal pcNo As String,
                                     ByVal paymentTerms As String,
                                     ByVal freightTerms As String,
                                     ByVal tradeTerms As String,
                                     ByVal freightCondition As String,
                                     ByVal noOfDays As Integer,
                                     ByVal currency As String,
                                     ByVal forexJPY As String,
                                     ByVal forexUSD As String,
                                     ByVal shippedVia As String,
                                     ByVal sailingOnOrAbout As Date,
                                     ByVal invoiceUOM As String,
                                     ByVal noOfPackages As String,
                                     ByVal packingStyle As String,
                                     ByVal preparedBy As String,
                                     ByVal preparedByName As String,
                                     ByVal preparedByPosition As String,
                                     ByVal checkedBy As String,
                                     ByVal checkedByName As String,
                                     ByVal checkedByPosition As String,
                                     ByVal notedBy As String,
                                     ByVal notedByName As String,
                                     ByVal notedByPosition As String,
                                     ByVal approvedBy As String,
                                     ByVal approvedByName As String,
                                     ByVal approvedByPosition As String,
                                     ByVal BIRReference As String,
                                     ByVal bankAccount As String
                                     ) As Boolean

        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE  
                                 tblInvoice 
                                 SET                                    
                                    fldInvoiceDate = @fldInvoiceDate,
                                    fldCustomer = @fldCustomer,
                                    fldTriangularTrade = @fldTriangularTrade,                                    
                                    fldShippedTo = @fldShippedTo,
                                    fldShippedToCompName = @fldShippedToCompName,
                                    fldShippedToPIC = @fldShippedToPIC,
                                    fldShippedToPos = @fldShippedToPos,
                                    fldShippedToDept = @fldShippedToDept,
                                    fldShippedToAddress = @fldShippedToAddress,
                                    fldShippedToTelNo = @fldShippedToTelNo,
                                    fldShippedToFaxNo = @fldShippedToFaxNo,
                                    fldSoldTo = @fldSoldTo,
                                    fldSoldToCompName = @fldSoldToCompName,
                                    fldSoldToPIC = @fldSoldToPIC,
                                    fldSoldToPos = @fldSoldToPos,
                                    fldSoldToDept = @fldSoldToDept,
                                    fldSoldToAddress = @fldSoldToAddress,
                                    fldSoldToTelNo = @fldSoldToTelNo,
                                    fldSoldToFaxNo = @fldSoldToFaxNo,
                                    fldETDFEAP = @fldETDFEAP,
                                    fldETDManila = @fldETDManila,                                    
                                    fldETACustomer = @fldETACustomer,
                                    fldDRNo = @fldDRNo,
                                    fldPONo = @fldPONo,
                                    fldPCNo = @fldPCNo,
                                    fldTerms = @fldTerms,
                                    fldFreightTerms = @fldFreightTerms,
                                    fldTradeTerms = @fldTradeTerms,
                                    fldFreightCondition = @fldFreightCondition,
                                    fldNoOfDays = @fldNoOfDays,
                                    fldCurrency = @fldCurrency,
                                    fldForex = @fldForex,
                                    fldForexUSD = @fldForexUSD,
                                    fldShipVia = @fldShipVia,
                                    fldSailingOnOrAbout = @fldSailingOnOrAbout,
                                    fldInvoiceUOM = @fldInvoiceUOM,
                                    fldNoOfPackages = @fldNoOfPackages,
                                    fldPackingStyle = @fldPackingStyle,
                                    fldPreparedBy = @fldPreparedBy,
                                    fldPreparedByName = @fldPreparedByName,
                                    fldPreparedByPosition = @fldPreparedByPosition,
                                    fldCheckedBy = @fldCheckedBy,
                                    fldCheckedByName = @fldCheckedByName,
                                    fldCheckedByPosition = @fldCheckedByPosition,
                                    fldNotedBy = @fldNotedBy,
                                    fldNotedByName = @fldNotedByName,
                                    fldNotedByPosition = @fldNotedByPosition,
                                    fldApprovedBy = @fldApprovedBy,
                                    fldApprovedByName = @fldApprovedByName,
                                    fldApprovedByPosition = @fldApprovedByPosition,
                                    fldBIRReferenceID = @fldBIRReferenceID,
                                    fldAccountNo = @fldAccountNo
                                    WHERE
                                    fldID = @fldID   
                                 "

            myCmd.Parameters.AddWithValue("@fldID", id)
            myCmd.Parameters.AddWithValue("@fldInvoiceDate", invoiceDate)
            myCmd.Parameters.AddWithValue("@fldCustomer", customer1)
            myCmd.Parameters.AddWithValue("@fldTriangularTrade", triangularTrade)
            myCmd.Parameters.AddWithValue("@fldShippedTo", customer1)
            myCmd.Parameters.AddWithValue("@fldShippedToCompName", compName1)
            myCmd.Parameters.AddWithValue("@fldShippedToPIC", PIC1)
            myCmd.Parameters.AddWithValue("@fldShippedToPos", PIC1Pos)
            myCmd.Parameters.AddWithValue("@fldShippedToDept", dept1)
            myCmd.Parameters.AddWithValue("@fldShippedToAddress", address1)
            myCmd.Parameters.AddWithValue("@fldShippedToTelNo", telNo1)
            myCmd.Parameters.AddWithValue("@fldShippedToFaxNo", faxNo1)

            If customer2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldTo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldTo", customer2)
            End If

            If compName2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToCompName", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToCompName", compName2)
            End If

            If PIC2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToPIC", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToPIC", PIC2)
            End If

            If PIC2Pos Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToPos", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToPos", PIC2Pos)
            End If

            If dept2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToDept", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToDept", dept2)
            End If

            If address2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToAddress", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToAddress", address2)
            End If

            If telNo2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToTelNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToTelNo", telNo2)
            End If

            If faxNo2 Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldSoldToFaxNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldSoldToFaxNo", faxNo2)
            End If

            If etdFEAP Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldETDFEAP", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldETDFEAP", etdFEAP)
            End If

            If etdMnl Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldETDManila", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldETDManila", etdMnl)
            End If

            If ETACustomer Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldETACustomer", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldETACustomer", ETACustomer)
            End If

            myCmd.Parameters.AddWithValue("@fldDRNo", drNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPONo", poNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPCNo", pcNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTerms", paymentTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldFreightTerms", freightTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldTradeTerms", tradeTerms.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldFreightCondition", freightCondition.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldNoOfDays", noOfDays)
            myCmd.Parameters.AddWithValue("@fldCurrency", currency)
            myCmd.Parameters.AddWithValue("@fldForex", forexJPY)
            myCmd.Parameters.AddWithValue("@fldForexUSD", forexUSD)
            myCmd.Parameters.AddWithValue("@fldShipVia", shippedVia)
            myCmd.Parameters.AddWithValue("@fldSailingOnOrAbout", sailingOnOrAbout)
            myCmd.Parameters.AddWithValue("@fldInvoiceUOM", invoiceUOM)
            myCmd.Parameters.AddWithValue("@fldNoOfPackages", noOfPackages)
            myCmd.Parameters.AddWithValue("@fldPackingStyle", packingStyle.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPreparedBy", preparedBy)
            myCmd.Parameters.AddWithValue("@fldPreparedByName", preparedByName)
            myCmd.Parameters.AddWithValue("@fldPreparedByPosition", preparedByPosition)
            myCmd.Parameters.AddWithValue("@fldCheckedBy", checkedBy)
            myCmd.Parameters.AddWithValue("@fldCheckedByName", checkedByName)
            myCmd.Parameters.AddWithValue("@fldCheckedByPosition", checkedByPosition)
            myCmd.Parameters.AddWithValue("@fldNotedBy", notedBy)
            myCmd.Parameters.AddWithValue("@fldNotedByName", notedByName)
            myCmd.Parameters.AddWithValue("@fldNotedByPosition", notedByPosition)
            myCmd.Parameters.AddWithValue("@fldApprovedBy", approvedBy)
            myCmd.Parameters.AddWithValue("@fldApprovedByName", approvedByName)
            myCmd.Parameters.AddWithValue("@fldApprovedByPosition", approvedByPosition)
            myCmd.Parameters.AddWithValue("@fldBIRReferenceID", BIRReference)

            If bankAccount Is Nothing Then
                myCmd.Parameters.AddWithValue("@fldAccountNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldAccountNo", bankAccount)
            End If

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success

    End Function

    Shared Function addInvoiceItem(ByVal fldInvoiceID As String,
                                   ByVal fldReferenceNo As String,
                                   ByVal fldCustomerPartNo As String,
                                   ByVal fldPartNo As String,
                                   ByVal fldPartName As String,
                                   ByVal fldQuantity As Decimal,
                                   ByVal fldUnitPrice As Decimal,
                                   ByVal fldUnit As String,
                                   ByVal fldDescription As String,
                                   ByVal fldModelCode As String,
                                   ByVal fldNetWeight As Decimal,
                                   ByVal fldGrossWeight As Decimal,
                                   ByVal fldM3 As Double,
                                   ByVal fldL As Double,
                                   ByVal fldW As Double,
                                   ByVal fldH As Double,
                                   ByVal fldNoOfBox As Integer,
                                   ByVal fldLotNumber As String,
                                   ByVal fldPalletNumber As String,
                                   ByVal fldPalletNumberYear As String
                                   ) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO
                                 tblActual
                                 (
                                    fldInvoiceID,
                                    fldReferenceNo,                                   
                                    fldCustomerPartNo,
                                    fldPartNo,
                                    fldPartName,
                                    fldQuantity,
                                    fldUnitPrice,
                                    fldUnit,
                                    fldDescription,
                                    fldModelCode,
                                    fldNetWeight,
                                    fldGrossWeight,
                                    fldM3,
                                    fldL,
                                    fldW,
                                    fldH,
                                    fldNoOfBox,
                                    fldLotNumber,
                                    fldPalletNumber,
                                    fldPalletNumberYear,
                                    fldDateAdded,
                                    fldAddedBy
                                 )
                                 VALUES
                                 (
                                    @fldInvoiceID,
                                    @fldReferenceNo,                                    
                                    @fldCustomerPartNo,
                                    @fldPartNo,
                                    @fldPartName,
                                    @fldQuantity,
                                    @fldUnitPrice,
                                    @fldUnit,
                                    @fldDescription,
                                    @fldModelCode,
                                    @fldNetWeight,
                                    @fldGrossWeight,
                                    @fldM3,
                                    @fldL,
                                    @fldW,
                                    @fldH,
                                    @fldNoOfBox,
                                    @fldLotNumber,
                                    @fldPalletNumber,
                                    @fldPalletNumberYear,
                                    @fldDateAdded,
                                    @fldAddedBy
                                 )"

            myCmd.Parameters.AddWithValue("@fldInvoiceID", fldInvoiceID)
            myCmd.Parameters.AddWithValue("@fldReferenceNo", fldReferenceNo)
            myCmd.Parameters.AddWithValue("@fldCustomerPartNo", fldCustomerPartNo)
            myCmd.Parameters.AddWithValue("@fldPartNo", fldPartNo)
            myCmd.Parameters.AddWithValue("@fldPartName", fldPartName)
            myCmd.Parameters.AddWithValue("@fldQuantity", fldQuantity)
            myCmd.Parameters.AddWithValue("@fldUnitPrice", fldUnitPrice)
            myCmd.Parameters.AddWithValue("@fldUnit", fldUnit)
            myCmd.Parameters.AddWithValue("@fldDescription", fldDescription)
            myCmd.Parameters.AddWithValue("@fldModelCode", fldModelCode)
            myCmd.Parameters.AddWithValue("@fldNetWeight", fldNetWeight)
            myCmd.Parameters.AddWithValue("@fldGrossWeight", fldGrossWeight)
            myCmd.Parameters.AddWithValue("@fldM3", fldM3)
            myCmd.Parameters.AddWithValue("@fldL", fldL)
            myCmd.Parameters.AddWithValue("@fldW", fldW)
            myCmd.Parameters.AddWithValue("@fldH", fldH)
            myCmd.Parameters.AddWithValue("@fldNoOfBox", fldNoOfBox)
            myCmd.Parameters.AddWithValue("@fldLotNumber", fldLotNumber)
            myCmd.Parameters.AddWithValue("@fldPalletNumber", fldPalletNumber)
            myCmd.Parameters.AddWithValue("@fldPalletNumberYear", fldPalletNumberYear)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", globalVariables.currentUser("fldUsername"))

            myCmd.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            success = False

            If aedType = 0 Then
                RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
            Else
                errorMessage = ex.Message
            End If

        End Try

        Return success
    End Function

    Shared Function addIMLCS(ByVal partNo As String,
                             ByVal lotNo As String,
                             ByVal stdQty1 As Decimal,
                             ByVal actualQty1 As Decimal,
                             ByVal operator1 As String,
                             ByVal visualInsp As String,
                             ByVal reworkingOptr As String,
                             ByVal vacuumOptr As String,
                             ByVal remarks1 As String,
                             ByVal cavity As String,
                             ByVal machineNo As String,
                             ByVal seq As Integer,
                             ByVal shift As String,
                             ByVal partNo2 As String,
                             ByVal lotNo2 As String,
                             ByVal stdQty2 As Decimal,
                             ByVal actualQty2 As Decimal,
                             ByVal operator2 As String,
                             ByVal remarks2 As String
                             ) As Boolean

        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO tblLabels (fldType, fldPartNo, fldLotNo, fldStdQty, fldActualQty1, fldOperator1, fldVisualInspector, fldReworkOperator, fldVacuumOperator, fldRemarks, fldCavity, fldMachineNo, fldSeq, fldShift, fldCustomerPartNo, fldLotNo2, fldCustomQty, fldActualQty2, fldOperator2, fldRemarks2, fldDateAdded, fldAddedBy) VALUES (@fldType, @fldPartNo, @fldLotNo, @fldStdQty, @fldActualQty1, @fldOperator1, @fldVisualInspector, @fldReworkOperator, @fldVacuumOperator, @fldRemarks, @fldCavity, @fldMachineNo, @fldSeq, @fldShift, @fldCustomerPartNo, @fldLotNo2, @fldCustomQty, @fldActualQty2, @fldOperator2, @fldRemarks2, @fldDateAdded, @fldAddedBy)"
            myCmd.Parameters.AddWithValue("@fldType", "IM LCS")
            myCmd.Parameters.AddWithValue("@fldPartNo", partNo)
            myCmd.Parameters.AddWithValue("@fldLotNo", lotNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldStdQty", stdQty1)
            myCmd.Parameters.AddWithValue("@fldActualQty1", actualQty1)
            myCmd.Parameters.AddWithValue("@fldOperator1", operator1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldVisualInspector", visualInsp.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldReworkOperator", reworkingOptr.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldVacuumOperator", vacuumOptr.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldRemarks", remarks1.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCavity", cavity.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldMachineNo", machineNo)
            myCmd.Parameters.AddWithValue("@fldSeq", seq)
            myCmd.Parameters.AddWithValue("@fldShift", shift)
            myCmd.Parameters.AddWithValue("@fldCustomerPartNo", partNo2)
            myCmd.Parameters.AddWithValue("@fldLotNo2", lotNo2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCustomQty", stdQty2)
            myCmd.Parameters.AddWithValue("@fldActualQty2", actualQty2)
            myCmd.Parameters.AddWithValue("@fldOperator2", operator2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldRemarks2", remarks2.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function addNCV(ByVal mainId As Integer, ByVal desc As String, ByVal customerPartNo As String, ByVal partName As String, ByVal note As String, ByVal palletNo As String, ByVal palletNoYear As String, ByVal netWeight As Decimal, ByVal grossWeight As Decimal, ByVal M3 As Double, ByVal L As Double, ByVal W As Double, ByVal H As Double, ByVal noOfBox As Decimal, ByVal qtyPerBox As Decimal, ByVal uom As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT 
                                 INTO 
                                 tblItemPL 
                                 (
                                  fldType, 
                                  fldHeaderID, 
                                  fldDescription, 
                                  fldCustomerPartNumber, 
                                  fldPartName, 
                                  fldModelCode, 
                                  fldPalletNumber, 
                                  fldPalletNumberYear, 
                                  fldNetWeight, 
                                  fldGrossWeight, 
                                  fldM3,
                                  fldL,
                                  fldW,
                                  fldH,
                                  fldNoOfBox, 
                                  fldQty, 
                                  fldUOM, 
                                  fldEmpAdded, 
                                  fldDateAdded
                                 ) 
                                  VALUES 
                                 (
                                  @fldType, 
                                  @fldHeaderID, 
                                  @fldDescription, 
                                  @fldCustomerPartNumber, 
                                  @fldPartName, 
                                  @fldModelCode, 
                                  @fldPalletNumber, 
                                  @fldPalletNumberYear, 
                                  @fldNetWeight, 
                                  @fldGrossWeight, 
                                  @fldM3,
                                  @fldL,
                                  @fldW,
                                  @fldH,
                                  @fldNoOfBox, 
                                  @fldQty, 
                                  @fldUOM, 
                                  @fldEmpAdded, 
                                  @fldDateAdded
                                 )"

            myCmd.Parameters.AddWithValue("@fldType", "NCV")
            myCmd.Parameters.AddWithValue("@fldHeaderID", mainId)
            myCmd.Parameters.AddWithValue("@fldDescription", desc.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldCustomerPartNumber", customerPartNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPartName", partName.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldModelCode", note.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPalletNumber", palletNo.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldPalletNumberYear", palletNoYear.TrimStart.TrimEnd)
            myCmd.Parameters.AddWithValue("@fldNetWeight", netWeight)
            myCmd.Parameters.AddWithValue("@fldGrossWeight", grossWeight)
            myCmd.Parameters.AddWithValue("@fldM3", M3)
            myCmd.Parameters.AddWithValue("@fldL", L)
            myCmd.Parameters.AddWithValue("@fldW", W)
            myCmd.Parameters.AddWithValue("@fldH", H)
            myCmd.Parameters.AddWithValue("@fldNoOfBox", noOfBox)
            myCmd.Parameters.AddWithValue("@fldQty", qtyPerBox)
            myCmd.Parameters.AddWithValue("@fldUOM", uom)
            myCmd.Parameters.AddWithValue("@fldEmpAdded", Convert.ToString(currentUser.Item("fldUsername")))
            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function checkPOitem(ByVal PONo As String, ByVal customerPartNo As String) As Boolean

        Dim check As DataRow = Slipknot.rowSelectManual("SELECT fldId FROM tblPOD WHERE fldPONo = '" & PONo & "' AND fldCustomerPartNo = '" & customerPartNo & "' LIMIT 1")

        If check Is Nothing Then
            errorMessage = "No Purchase Order (PO) exits for this Part Number"

            Return False
            Exit Function
        End If

        Return True
    End Function

    Shared Function addOnGoingPL(ByVal custCode As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT 
                                 INTO 
                                 tblOngoingPL 
                                 (fldCustCode)
                                 VALUES
                                 (@fldCustCode)"

            myCmd.Parameters.AddWithValue("@fldCustCode", custCode)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function deleteOnGoingPL(ByVal custCode As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "DELETE FROM
                                 tblOngoingPL 
                                 WHERE                                 
                                 fldCustCode = @fldCustCode"

            myCmd.Parameters.AddWithValue("@fldCustCode", custCode)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    Shared Function InsertInventoryTransfer(
        ByVal ItemCode As String,
        ByVal FromWhse As String,
        ByVal ToWhse As String,
        ByVal TransferredQty As Decimal,
        ByVal Shift As String,
        ByVal UID As String,
        ByVal LabelType As String,
        ByVal LotNo As String,
        ByVal OthQty As String,
        ByVal MachineNo As String) As Boolean

        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "INSERT INTO
                                 tblInventoryTransfer
                                 (
                                 fldItemCode,
                                 fldFrom,
                                 fldTo,
                                 fldTransferedQty,
                                 fldShiftCode,
                                 fldUID,
                                 fldLabelType,
                                 fldLotNo,
                                 fldOthQty,
                                 fldMachineNo,                                 
                                 fldDateAdded,
                                 fldAddedBy
                                 )
                                 VALUES
                                 (
                                 @fldItemCode,
                                 @fldFrom,
                                 @fldTo,
                                 @fldTransferedQty,
                                 @fldShiftCode,
                                 @fldUID,
                                 @fldLabelType,
                                 @fldLotNo,
                                 @fldOthQty,
                                 @fldMachineNo,          
                                 now(),
                                 @fldAddedBy
                                )"

            myCmd.Parameters.AddWithValue("@fldItemCode", ItemCode)
            myCmd.Parameters.AddWithValue("@fldFrom", FromWhse)
            myCmd.Parameters.AddWithValue("@fldTo", ToWhse)
            myCmd.Parameters.AddWithValue("@fldTransferedQty", TransferredQty)
            myCmd.Parameters.AddWithValue("@fldShiftCode", Shift)

            If UID = String.Empty Then
                myCmd.Parameters.AddWithValue("@fldUID", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldUID", UID)
            End If

            If LabelType = String.Empty Then
                myCmd.Parameters.AddWithValue("@fldLabelType", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldLabelType", LabelType)
            End If

            If LotNo = String.Empty Then
                myCmd.Parameters.AddWithValue("@fldLotNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldLotNo", LotNo)
            End If

            If OthQty = String.Empty Then
                myCmd.Parameters.AddWithValue("@fldOthQty", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldOthQty", OthQty)
            End If

            If MachineNo = String.Empty Then
                myCmd.Parameters.AddWithValue("@fldMachineNo", DBNull.Value)
            Else
                myCmd.Parameters.AddWithValue("@fldMachineNo", MachineNo)
            End If

            myCmd.Parameters.AddWithValue("@fldDateAdded", Now)
            myCmd.Parameters.AddWithValue("@fldAddedBy", Convert.ToString(currentUser.Item("fldUsername")))

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

    '//
    Shared Function updateTemp(ByVal itemCode As String, ByVal desc As String) As Boolean
        Dim success As Boolean = True
        Dim myCmd As New MySqlCommand
        Dim conn As New MySql.Data.MySqlClient.MySqlConnection(ConnString)

        Try
            conn.Open()
            myCmd.Connection = conn

            myCmd.CommandText = "UPDATE tblItemMasterData SET fldDescription = @fldDescription WHERE fldItemCode = @fldItemCode "
            myCmd.Parameters.AddWithValue("@fldItemCode", itemCode)
            myCmd.Parameters.AddWithValue("@fldDescription", desc.TrimStart.TrimEnd)

            myCmd.ExecuteNonQuery()

            conn.Close()
        Catch ex As Exception
            success = False
            RadMessageBox.Show(ex.Message & "(Function Error)", "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

        Return success
    End Function

End Class
