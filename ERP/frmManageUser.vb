Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class FrmManageUser
    Private Sub FrmManageUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        loadRecord()
    End Sub

    Private Sub loadRecord()

        Slipknot.addParameter("parId", txtId.Text)
        Dim user As DataTable = Slipknot.dbSelect("SP_SelectUserById")

        If user.Rows.Count > 0 Then

            txtUsername.Text = Convert.ToString(user.Rows(0).Item("fldUsername"))
            txtName.Text = Convert.ToString(user.Rows(0).Item("fldName"))
            ddUserType.Text = Convert.ToString(user.Rows(0).Item("fldUserType"))
            chkDisabled.Checked = Convert.ToBoolean(user.Rows(0).Item("fldDisabled"))

            ddBOMProvider.Text = Convert.ToString(user.Rows(0).Item("fldModBOMProvider"))
            ddCostTable.Text = Convert.ToString(user.Rows(0).Item("fldModCostTable"))
            ddShipmentCalendar.Text = Convert.ToString(user.Rows(0).Item("fldModActualGroupAssignment"))
            ddDemandSource.Text = Convert.ToString(user.Rows(0).Item("fldModBudgetReference"))
            ddShiftRequirements.Text = Convert.ToString(user.Rows(0).Item("fldModProductionPlanning"))
            ddPO.Text = Convert.ToString(user.Rows(0).Item("fldModPO"))
            ddPL.Text = Convert.ToString(user.Rows(0).Item("fldModPL"))
            ddInvoice.Text = Convert.ToString(user.Rows(0).Item("fldModInvoice"))
            ddInventoryTransfer.Text = Convert.ToString(user.Rows(0).Item("fldModInventoryTransfer"))
            ddLineIssuance.Text = Convert.ToString(user.Rows(0).Item("fldModLineIssuance"))
            ddDailyReportSRC.Text = Convert.ToString(user.Rows(0).Item("fldModDailyReportSRC"))
            ddProductionOutputGroup.Text = Convert.ToString(user.Rows(0).Item("fldModProductionOutputGroup"))
            ddProductionOutputNewLine.Text = Convert.ToString(user.Rows(0).Item("fldModProductionOutputNewLine"))
            ddProductionOutputItems.Text = Convert.ToString(user.Rows(0).Item("fldModProductionOutput"))
            ddInventoryMonitoring.Text = Convert.ToString(user.Rows(0).Item("fldModInventoryMonitoring"))
            ddCountingReference.Text = Convert.ToString(user.Rows(0).Item("fldModCountingReference"))
            ddKanbanCreator.Text = Convert.ToString(user.Rows(0).Item("fldModKanbanCreator"))
            ddDailyRepIM.Text = Convert.ToString(user.Rows(0).Item("fldModDRIM"))
            ddAndonReport.Text = Convert.ToString(user.Rows(0).Item("fldModIMAndon"))

            ddCategoryList.Text = Convert.ToString(user.Rows(0).Item("fldMRCategoryList"))
            ddCustomerList.Text = Convert.ToString(user.Rows(0).Item("fldMRCustomerList"))
            ddLineList.Text = Convert.ToString(user.Rows(0).Item("fldMRLineList"))
            ddMachineList.Text = Convert.ToString(user.Rows(0).Item("fldMRMachineList"))
            ddMakerList.Text = Convert.ToString(user.Rows(0).Item("fldMRMakerList"))
            ddModelList.Text = Convert.ToString(user.Rows(0).Item("fldMRModelList"))
            ddOutputType.Text = Convert.ToString(user.Rows(0).Item("fldMROutputType"))
            ddProcessList.Text = Convert.ToString(user.Rows(0).Item("fldMRProcessList"))
            ddProcessComponentList.Text = Convert.ToString(user.Rows(0).Item("fldMRProcessComponentList"))
            ddShiftList.Text = Convert.ToString(user.Rows(0).Item("fldMRShiftList"))
            ddUOMList.Text = Convert.ToString(user.Rows(0).Item("fldMRUOMList"))
            ddWarehouseCodeList.Text = Convert.ToString(user.Rows(0).Item("fldMRWarehouseCodeList"))

            ddItemMasterData.Text = Convert.ToString(user.Rows(0).Item("fldMDItemMasterData"))
            ddItemPerCustomer.Text = Convert.ToString(user.Rows(0).Item("fldMDItemPerCustomer"))
            ddItemPerModel.Text = Convert.ToString(user.Rows(0).Item("fldMDItemPerModel"))
            ddItemPerProcess.Text = Convert.ToString(user.Rows(0).Item("fldMDItemPerProcess"))
            ddRMPriceList.Text = Convert.ToString(user.Rows(0).Item("fldMDRMPriceList"))
            ddItemCodeHistory.Text = Convert.ToString(user.Rows(0).Item("fldMDItemCodeHistory"))
            ddBOMMasterData.Text = Convert.ToString(user.Rows(0).Item("fldMDBOMMasterData"))
            ddMaterialPriceList.Text = Convert.ToString(user.Rows(0).Item("fldMDMaterialPriceList"))
            ddLineGroupSharing.Text = Convert.ToString(user.Rows(0).Item("fldMDLineGroupSharing"))
            ddLinePerWarehouse.Text = Convert.ToString(user.Rows(0).Item("fldMDLinePerWarehouse"))
            ddWarehousing.Text = Convert.ToString(user.Rows(0).Item("fldMDWarehousing"))
            ddGLAccounts.Text = Convert.ToString(user.Rows(0).Item("fldMDGLAccounts"))
            ddBusinessPartners.Text = Convert.ToString(user.Rows(0).Item("fldMDBusinessPartners"))
            ddJournalEntry.Text = Convert.ToString(user.Rows(0).Item("fldMDJournalEntry"))
            ddItemCost.Text = Convert.ToString(user.Rows(0).Item("fldMDItemCost"))
            ddQRCode.Text = Convert.ToString(user.Rows(0).Item("fldMDQRReg"))

            ddLCSProducer.Text = Convert.ToString(user.Rows(0).Item("fldLabelLCSProvider"))
            ddResinInfo.Text = Convert.ToString(user.Rows(0).Item("fldLabelResinInfo"))
            ddResinWithdrawalKanban.Text = Convert.ToString(user.Rows(0).Item("fldLabelResinWithdrawalKanban"))
            ddIMMachineLabel.Text = Convert.ToString(user.Rows(0).Item("fldLabelIMMachineLabel"))
            ddIMVerticalProcessingKanban.Text = Convert.ToString(user.Rows(0).Item("fldLabelIMVerticalProcessingKanban"))
            ddIMHorizontalProcessingKanban.Text = Convert.ToString(user.Rows(0).Item("fldLabelIMHorizontalProcessingKanban"))
            ddBSSAssyProcessingKanban.Text = Convert.ToString(user.Rows(0).Item("fldLabelBSSAssyProcessingKanban"))
            ddFGKanbanCreator.Text = Convert.ToString(user.Rows(0).Item("fldLabelFGKanbanCreator"))
            ddFFCLotManager.Text = Convert.ToString(user.Rows(0).Item("fldLabelFFCLotManager"))
            ddIMLCS.Text = Convert.ToString(user.Rows(0).Item("fldLabelIMLCS"))

            If txtUsername.Text = "admin" Then

                txtName.ReadOnly = True
                ddUserType.ReadOnly = True
                chkDisabled.ReadOnly = True

                ddBOMProvider.ReadOnly = True
                ddCostTable.ReadOnly = True
                ddShipmentCalendar.ReadOnly = True
                ddDemandSource.ReadOnly = True
                ddShiftRequirements.ReadOnly = True
                ddPO.ReadOnly = True
                ddPL.ReadOnly = True
                ddInvoice.ReadOnly = True
                ddInventoryTransfer.ReadOnly = True
                ddLineIssuance.ReadOnly = True
                ddDailyReportSRC.ReadOnly = True
                ddProductionOutputGroup.ReadOnly = True
                ddProductionOutputNewLine.ReadOnly = True
                ddProductionOutputItems.ReadOnly = True
                ddInventoryMonitoring.ReadOnly = True
                ddCountingReference.ReadOnly = True
                ddKanbanCreator.ReadOnly = True
                ddDailyRepIM.ReadOnly = True
                ddAndonReport.ReadOnly = True

                ddCategoryList.ReadOnly = True
                ddCustomerList.ReadOnly = True
                ddLineList.ReadOnly = True
                ddMachineList.ReadOnly = True
                ddMakerList.ReadOnly = True
                ddModelList.ReadOnly = True
                ddOutputType.ReadOnly = True
                ddProcessList.ReadOnly = True
                ddProcessComponentList.ReadOnly = True
                ddShiftList.ReadOnly = True
                ddUOMList.ReadOnly = True
                ddWarehouseCodeList.ReadOnly = True

                ddItemMasterData.ReadOnly = True
                ddItemPerCustomer.ReadOnly = True
                ddItemPerModel.ReadOnly = True
                ddItemPerProcess.ReadOnly = True
                ddRMPriceList.ReadOnly = True
                ddItemCodeHistory.ReadOnly = True
                ddBOMMasterData.ReadOnly = True
                ddMaterialPriceList.ReadOnly = True
                ddLineGroupSharing.ReadOnly = True
                ddLinePerWarehouse.ReadOnly = True
                ddWarehousing.ReadOnly = True
                ddGLAccounts.ReadOnly = True
                ddBusinessPartners.ReadOnly = True
                ddJournalEntry.ReadOnly = True
                ddItemCost.ReadOnly = True
                ddQRCode.ReadOnly = True

                ddLCSProducer.ReadOnly = True
                ddResinInfo.ReadOnly = True
                ddResinWithdrawalKanban.ReadOnly = True
                ddIMMachineLabel.ReadOnly = True
                ddIMVerticalProcessingKanban.ReadOnly = True
                ddIMHorizontalProcessingKanban.ReadOnly = True
                ddBSSAssyProcessingKanban.ReadOnly = True
                ddFGKanbanCreator.ReadOnly = True
                ddFFCLotManager.ReadOnly = True
                ddIMLCS.ReadOnly = True

                cbbSave.Enabled = False

            End If


        End If

    End Sub

    Private Sub cbbSave_Click(sender As Object, e As EventArgs) Handles cbbSave.Click

        Slipknot.addParameter("parId", txtId.Text)
        Slipknot.addParameter("parName", txtName.Text.TrimStart.TrimEnd)
        Slipknot.addParameter("parUserType", ddUserType.Text)
        Slipknot.addParameter("parDisabled", chkDisabled.Checked)
        Slipknot.addParameter("parModBOMProvider", ddBOMProvider.Text)
        Slipknot.addParameter("parModCostTable", ddCostTable.Text)
        Slipknot.addParameter("parModActualGroupAssignment", ddShipmentCalendar.Text)
        Slipknot.addParameter("parModBudgetReference", ddDemandSource.Text)
        Slipknot.addParameter("parModProductionPlanning", ddShiftRequirements.Text)
        Slipknot.addParameter("parModPO", ddPO.Text)
        Slipknot.addParameter("parModPL", ddPL.Text)
        Slipknot.addParameter("parModInvoice", ddInvoice.Text)
        Slipknot.addParameter("parModInventoryTransfer", ddInventoryTransfer.Text)
        Slipknot.addParameter("parModLineIssuance", ddLineIssuance.Text)
        Slipknot.addParameter("parModDailyReportSRC", ddDailyReportSRC.Text)
        Slipknot.addParameter("parModProductionOutputGroup", ddProductionOutputGroup.Text)
        Slipknot.addParameter("parModProductionOutputNewLine", ddProductionOutputNewLine.Text)
        Slipknot.addParameter("parModProductionOutput", ddProductionOutputGroup.Text)
        Slipknot.addParameter("parModInventoryMonitoring", ddInventoryMonitoring.Text)
        Slipknot.addParameter("parModCountingReference", ddCountingReference.Text)
        Slipknot.addParameter("parModKanbanCreator", ddKanbanCreator.Text)
        Slipknot.addParameter("parModDRIM", ddDailyRepIM.Text)
        Slipknot.addParameter("parModIMAndon", ddAndonReport.Text)
        Slipknot.addParameter("parMRCategoryList", ddCategoryList.Text)
        Slipknot.addParameter("parMRCustomerList", ddCustomerList.Text)
        Slipknot.addParameter("parMRLineList", ddLineList.Text)
        Slipknot.addParameter("parMRMachineList", ddMachineList.Text)
        Slipknot.addParameter("parMRMakerList", ddMakerList.Text)
        Slipknot.addParameter("parMRModelList", ddModelList.Text)
        Slipknot.addParameter("parMROutputType", ddOutputType.Text)
        Slipknot.addParameter("parMRProcessList", ddProcessList.Text)
        Slipknot.addParameter("parMRProcessComponentList", ddProcessComponentList.Text)
        Slipknot.addParameter("parMRShiftList", ddShiftList.Text)
        Slipknot.addParameter("parMRUOMList", ddUOMList.Text)
        Slipknot.addParameter("parWarehouseCodeList", ddWarehouseCodeList.Text)
        Slipknot.addParameter("parMDItemMasterData", ddItemMasterData.Text)
        Slipknot.addParameter("parMDItemPerCustomer", ddItemPerCustomer.Text)
        Slipknot.addParameter("parMDItemPerModel", ddItemPerModel.Text)
        Slipknot.addParameter("parMDItemPerProcess", ddItemPerProcess.Text)
        Slipknot.addParameter("parMDRMPriceList", ddRMPriceList.Text)
        Slipknot.addParameter("parMDItemCodeHistory", ddItemCodeHistory.Text)
        Slipknot.addParameter("parMDBOMMasterData", ddBOMMasterData.Text)
        Slipknot.addParameter("parMDMaterialPriceList", ddMaterialPriceList.Text)
        Slipknot.addParameter("parMDLineGroupSharing", ddLineGroupSharing.Text)
        Slipknot.addParameter("parMDLinePerWarehouse", ddLinePerWarehouse.Text)
        Slipknot.addParameter("parMDWarehousing", ddWarehousing.Text)
        Slipknot.addParameter("parMDGLAccounts", ddGLAccounts.Text)
        Slipknot.addParameter("parMDBusinessPartners", ddBusinessPartners.Text)
        Slipknot.addParameter("parMDJournalEntry", ddJournalEntry.Text)
        Slipknot.addParameter("parMDItemCost", ddItemCost.Text)
        Slipknot.addParameter("parMDQRReg", ddQRCode.Text)
        Slipknot.addParameter("parLabelLCSProvider", ddLCSProducer.Text)
        Slipknot.addParameter("parLabelResinInfo", ddResinInfo.Text)
        Slipknot.addParameter("parLabelResinWithdrawalKanban", ddResinWithdrawalKanban.Text)
        Slipknot.addParameter("parLabelIMMachineLabel", ddIMMachineLabel.Text)
        Slipknot.addParameter("parLabelIMVerticalProcessingKanban", ddIMVerticalProcessingKanban.Text)
        Slipknot.addParameter("parLabelIMHorizontalProcessingKanban", ddIMHorizontalProcessingKanban.Text)
        Slipknot.addParameter("parLabelBSSAssyProcessingKanban", ddBSSAssyProcessingKanban.Text)
        Slipknot.addParameter("parLabelFGKanbanCreator", ddFGKanbanCreator.Text)
        Slipknot.addParameter("parLabelFFCLotManager", ddFFCLotManager.Text)
        Slipknot.addParameter("parLabelIMLCS", ddIMLCS.Text)
        Slipknot.addParameter("parAddedBy", currentUser.Item("fldUsername"))

        If Slipknot.dbAED("SP_UpdateUser") Then
            RadMessageBox.Show("Save Successfully!", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)
        End If


    End Sub
End Class
