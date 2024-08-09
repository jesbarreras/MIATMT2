Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class frmBase

    Private isLogOut As Boolean
    Private txtSearch As New RadTextBoxControl
    Private formNameToOpen As String

    Private Sub treeMain_NodeMouseClick(sender As Object, e As Telerik.WinControls.UI.RadTreeViewEventArgs) Handles treeModules.NodeMouseClick
        formNameToOpen = treeModules.SelectedNode.Name

        If bwFormOpener.IsBusy = False Then
            bwFormOpener.RunWorkerAsync()
        End If
    End Sub

    Private Sub openItemMasterData()

        If Slipknot.IsFormOpen(FrmItemMasterData) Then
            FrmItemMasterData.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemMasterData")

            If check <> "NA" Then
                FrmItemMasterData.MdiParent = Me
                FrmItemMasterData.lePermission.Text = check
                FrmItemMasterData.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openAdditionalInfo()

        If Slipknot.IsFormOpen(frmAdditionalInfo) Then
            frmAdditionalInfo.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemMasterData")

            'If check <> "NA" Then
            '    FrmItemMasterData.MdiParent = Me
            '    FrmItemMasterData.lePermission.Text = check
            '    FrmItemMasterData.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            frmAdditionalInfo.MdiParent = Me
            frmAdditionalInfo.Show()
        End If

    End Sub

    Private Sub openCalendarDaysCount()

        If Slipknot.IsFormOpen(frmCalendarDaysCount) Then
            frmCalendarDaysCount.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemMasterData")

            'If check <> "NA" Then
            '    FrmItemMasterData.MdiParent = Me
            '    FrmItemMasterData.lePermission.Text = check
            '    FrmItemMasterData.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            frmCalendarDaysCount.MdiParent = Me
            frmCalendarDaysCount.Show()
        End If

    End Sub

    Private Sub openItemBOM()

        If Slipknot.IsFormOpen(frmBOMProvider) Then
            frmBOMProvider.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModBOMProvider")

            If check <> "NA" Then
                frmBOMProvider.MdiParent = Me
                frmBOMProvider.lePermission.Text = check
                frmBOMProvider.Show()
            Else
                Slapshock.NoAccessToModuleMessage()
            End If

        End If

    End Sub

    Private Sub openCostTable()

        If Slipknot.IsFormOpen(FrmCostTable) Then
            FrmCostTable.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModCostTable")

            If check <> "NA" Then
                FrmCostTable.MdiParent = Me
                FrmCostTable.lePermission.Text = check
                FrmCostTable.Show()
            Else
                Slapshock.NoAccessToModuleMessage()
            End If

        End If

    End Sub

    Private Sub openCustomerList()

        If Slipknot.IsFormOpen(FrmCustomerList) Then
            FrmCustomerList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRCustomerList")

            If check <> "NA" Then
                FrmCustomerList.MdiParent = Me
                FrmCustomerList.lePermission.Text = check
                FrmCustomerList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If

        End If

    End Sub

    Private Sub openLineList()

        If Slipknot.IsFormOpen(frmLineList) Then
            frmLineList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRLineList")

            If check <> "NA" Then
                frmLineList.MdiParent = Me
                frmLineList.lePermission.Text = check
                frmLineList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openMachineList()

        If Slipknot.IsFormOpen(FrmMachineList) Then
            frmLineList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRMachineList")

            If check <> "NA" Then
                FrmMachineList.MdiParent = Me
                FrmMachineList.lePermission.Text = check
                FrmMachineList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openMakerList()

        If Slipknot.IsFormOpen(FrmMakerList) Then
            FrmMakerList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRMakerList")

            If check <> "NA" Then
                FrmMakerList.MdiParent = Me
                FrmMakerList.lePermission.Text = check
                FrmMakerList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openItemMasterPerCustomer()

        If Slipknot.IsFormOpen(FrmCustomerItemMaster) Then
            FrmCustomerItemMaster.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemPerCustomer")

            If check <> "NA" Then
                FrmCustomerItemMaster.MdiParent = Me
                FrmCustomerItemMaster.lePermission.Text = check
                FrmCustomerItemMaster.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openActivities()

        If Slipknot.IsFormOpen(FrmActivity) Then
            FrmActivity.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRActivities")

            If check <> "NA" Then
                FrmActivity.MdiParent = Me
                FrmActivity.lePermission.Text = check
                FrmActivity.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openTypesOfEntry()

        If Slipknot.IsFormOpen(FrmTypeOfEntry) Then
            FrmTypeOfEntry.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRTypeOfEntry")

            If check <> "NA" Then
                FrmTypeOfEntry.MdiParent = Me
                FrmTypeOfEntry.lePermission.Text = check
                FrmTypeOfEntry.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openTypesOfAmount()

        If Slipknot.IsFormOpen(FrmTypeOfAmount) Then
            FrmTypeOfAmount.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRTypeOfAmount")

            If check <> "NA" Then
                FrmTypeOfAmount.MdiParent = Me
                FrmTypeOfAmount.lePermission.Text = check
                FrmTypeOfAmount.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openCategoryList()

        If Slipknot.IsFormOpen(frmCategoryList) Then
            frmCategoryList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRCategoryList")

            If check <> "NA" Then
                frmCategoryList.MdiParent = Me
                frmCategoryList.lePermission.Text = check
                frmCategoryList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openCompanyPartNoHistory()

        If Slipknot.IsFormOpen(frmItemCodeHistory) Then
            frmItemCodeHistory.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCodeHistory")

            If check <> "NA" Then
                frmItemCodeHistory.MdiParent = Me
                frmItemCodeHistory.lePermission.Text = check
                frmItemCodeHistory.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openBOMMaster()

        If Slipknot.IsFormOpen(FrmBOMMaster) Then
            FrmBOMMaster.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDBOMMasterData")

            If check <> "NA" Then
                FrmBOMMaster.MdiParent = Me
                FrmBOMMaster.lePermission.Text = check
                FrmBOMMaster.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openGLAccounts()

        If Slipknot.IsFormOpen(frmGLAccounts) Then
            frmGLAccounts.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDGLAccounts")

            If check <> "NA" Then
                frmGLAccounts.MdiParent = Me
                frmGLAccounts.lePermission.Text = check
                frmGLAccounts.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If

        End If

    End Sub

    Private Sub openBusinessPartners()

        If Slipknot.IsFormOpen(FrmBusinessPartners) Then
            FrmBusinessPartners.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDBusinessPartners")

            If check <> "NA" Then
                FrmBusinessPartners.MdiParent = Me
                FrmBusinessPartners.lePermission.Text = check
                FrmBusinessPartners.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If

        End If

    End Sub

    Private Sub openMaterialPriceList()

        If Slipknot.IsFormOpen(FrmMaterialPriceList) Then
            FrmMaterialPriceList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDMaterialPriceList")

            If check <> "NA" Then
                FrmMaterialPriceList.MdiParent = Me
                FrmMaterialPriceList.lePermission.Text = check
                FrmMaterialPriceList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openWarehousing()

        If Slipknot.IsFormOpen(FrmWarehousing) Then
            FrmWarehousing.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDWarehousing")

            If check <> "NA" Then
                FrmWarehousing.MdiParent = Me
                FrmWarehousing.lePermission.Text = check
                FrmWarehousing.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openLineGroupSharing()

        If Slipknot.IsFormOpen(FrmLineGroupSharing) Then
            FrmLineGroupSharing.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDLineGroupSharing")

            If check <> "NA" Then
                FrmLineGroupSharing.MdiParent = Me
                FrmLineGroupSharing.lePermission.Text = check
                FrmLineGroupSharing.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openLinePerWarehouse()

        If Slipknot.IsFormOpen(FrmLinePerWarehouse) Then
            FrmLinePerWarehouse.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDLinePerWarehouse")

            If check <> "NA" Then
                FrmLinePerWarehouse.MdiParent = Me
                FrmLinePerWarehouse.lePermission.Text = check
                FrmLinePerWarehouse.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openInventoryTransfer()

        If Slipknot.IsFormOpen(frmInventoryTransfer) Then
            frmInventoryTransfer.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModInventoryTransfer")

            If check <> "NA" Then
                frmInventoryTransfer.MdiParent = Me
                frmInventoryTransfer.lePermission.Text = check
                frmInventoryTransfer.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openProdDailyRepSRC()

        If Slipknot.IsFormOpen(FrmProdDailyReportSRC) Then
            FrmProdDailyReportSRC.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModProductionOutput")

            'If check <> "NA" Then
            FrmProdDailyReportSRC.MdiParent = Me
            '    frmProdOutputGroup.lePermission.Text = check
            FrmProdDailyReportSRC.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If
        End If

    End Sub

    Private Sub openProductionOutputGroup()

        If Slipknot.IsFormOpen(frmProdOutputGroup) Then
            frmProdOutputGroup.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModProductionOutput")

            If check <> "NA" Then
                frmProdOutputGroup.MdiParent = Me
                frmProdOutputGroup.lePermission.Text = check
                frmProdOutputGroup.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openProductionOutput()

        If Slipknot.IsFormOpen(FrmProductionOutput) Then
            FrmProductionOutput.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModProductionOutput")

            If check <> "NA" Then
                FrmProductionOutput.MdiParent = Me
                FrmProductionOutput.lePermission.Text = check
                FrmProductionOutput.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openLineIssuance()

        If Slipknot.IsFormOpen(FrmLineIssuance) Then
            FrmLineIssuance.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModLineIssuance")

            If check <> "NA" Then
                FrmLineIssuance.MdiParent = Me
                FrmLineIssuance.lePermission.Text = check
                FrmLineIssuance.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openInventoryMonitoring()

        If Slipknot.IsFormOpen(FrmInventoryMonitoring) Then
            FrmInventoryMonitoring.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModInventoryMonitoring")

            If check <> "NA" Then
                FrmInventoryMonitoring.MdiParent = Me
                FrmInventoryMonitoring.lePermission.Text = check
                FrmInventoryMonitoring.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openCountingReference()

        If Slipknot.IsFormOpen(FrmCountingReference) Then
            FrmCountingReference.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModCountingReference")

            If check <> "NA" Then
                FrmCountingReference.MdiParent = Me
                FrmCountingReference.lePermission.Text = check
                FrmCountingReference.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openKanbanCreator()

        If Slipknot.IsFormOpen(FrmKanbanCreator) Then
            FrmKanbanCreator.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModKanbanCreator")

            If check <> "NA" Then
                FrmKanbanCreator.MdiParent = Me
                FrmKanbanCreator.lePermission.Text = check
                FrmKanbanCreator.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openDailyReportIM()

        If Slipknot.IsFormOpen(FrmDRH) Then
            FrmDRH.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModDRIM")

            If check <> "NA" Then
                FrmDRH.MdiParent = Me
                FrmDRH.lePermission.Text = check
                FrmDRH.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openAndonReport()

        If Slipknot.IsFormOpen(FrmAndonReport) Then
            FrmAndonReport.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModIMAndon")

            If check <> "NA" Then
                FrmAndonReport.MdiParent = Me
                FrmAndonReport.lePermission.Text = check
                FrmAndonReport.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openProcessList()

        If Slipknot.IsFormOpen(frmProcessList) Then
            frmProcessList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRProcessList")

            If check <> "NA" Then
                frmProcessList.MdiParent = Me
                frmProcessList.lePermission.Text = check
                frmProcessList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openProcessComponentList()

        If Slipknot.IsFormOpen(frmProcessComponentList) Then
            frmProcessList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRProcessComponentList")

            If check <> "NA" Then
                frmProcessComponentList.MdiParent = Me
                frmProcessComponentList.lePermission.Text = check
                frmProcessComponentList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openModelList()

        If Slipknot.IsFormOpen(FrmModelList) Then
            FrmModelList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRModelList")

            If check <> "NA" Then
                FrmModelList.MdiParent = Me
                FrmModelList.lePermission.Text = check
                FrmModelList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openOutputType()

        If Slipknot.IsFormOpen(FrmOutputType) Then
            FrmOutputType.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMROutputType")

            If check <> "NA" Then
                FrmOutputType.MdiParent = Me
                FrmOutputType.lePermission.Text = check
                FrmOutputType.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openProcessPerItem()

        If Slipknot.IsFormOpen(FrmProcessPerItem) Then
            FrmProcessPerItem.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemPerProcess")

            If check <> "NA" Then
                FrmProcessPerItem.MdiParent = Me
                FrmProcessPerItem.lePermission.Text = check
                FrmProcessPerItem.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openProcessPerRM()

        If Slipknot.IsFormOpen(frmRMPriceList) Then
            frmRMPriceList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDRMPriceList")

            If check <> "NA" Then
                frmRMPriceList.MdiParent = Me
                frmRMPriceList.lePermission.Text = check
                frmRMPriceList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openItemPerModel()

        If Slipknot.IsFormOpen(FrmItemPerModel) Then
            FrmItemPerModel.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemPerModel")

            If check <> "NA" Then
                FrmItemPerModel.MdiParent = Me
                FrmItemPerModel.lePermission.Text = check
                FrmItemPerModel.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If

        End If

    End Sub

    Private Sub openJournalEntry()

        If Slipknot.IsFormOpen(FrmJournalEntry) Then
            FrmJournalEntry.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDJournalEntry")

            If check <> "NA" Then
                FrmJournalEntry.MdiParent = Me
                FrmJournalEntry.lePermission.Text = check
                FrmJournalEntry.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If

        End If

    End Sub

    Private Sub openSettings()

        If Slipknot.IsFormOpen(FrmSettings) Then
            FrmSettings.Focus()
        Else
            Dim check As String = Slipknot.checkAdminPermission(leUsername.Text)

            If check = "ADMINISTRATOR" Then
                FrmSettings.MdiParent = Me
                FrmSettings.Show()
            Else
                Slapshock.NoAccessToModuleMessage()
            End If
        End If

    End Sub

    Private Sub openUser()

        If Slipknot.IsFormOpen(FrmUsers) Then
            FrmUsers.Focus()
        Else
            Dim check As String = Slipknot.checkAdminPermission(leUsername.Text)

            If check = "ADMINISTRATOR" Then
                FrmUsers.MdiParent = Me
                FrmUsers.Show()
            Else
                Slapshock.NoAccessToModuleMessage()
            End If

        End If

    End Sub

    Private Sub openConversionRate()

        If Slipknot.IsFormOpen(FrmConversionRate) Then
            FrmConversionRate.Focus()
        Else
            Dim check As String = Slipknot.checkAdminPermission(leUsername.Text)

            If check = "ADMINISTRATOR" Then
                FrmConversionRate.MdiParent = Me
                FrmConversionRate.Show()
            Else
                Slapshock.NoAccessToModuleMessage()
            End If

        End If

    End Sub

    Private Sub openCapacityForecast()

        If Slipknot.IsFormOpen(FrmCapacityForecast) Then
            FrmCapacityForecast.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModCapacityForecast")

            If check <> "NA" Then
                FrmCapacityForecast.MdiParent = Me
                'FrmCapacityForecast.lePermission.Text = check
                FrmCapacityForecast.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    'Private Sub openLongTermForecast()

    '    If Slipknot.IsFormOpen(FrmLongTermForecast2) Then
    '        FrmLongTermForecast2.Focus()
    '    Else
    '        Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModCapacityForecast")

    '        If check <> "NA" Then
    '            FrmLongTermForecast2.MdiParent = Me
    '            'FrmCapacityForecast.lePermission.Text = check
    '            FrmLongTermForecast2.Show()
    '        Else
    '            Slapshock.NoAccessToMasterMessage()
    '        End If
    '    End If

    'End Sub

    Private Sub openInvoice()

        If Slipknot.IsFormOpen(FrmInvoice) Then
            FrmInvoice.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModCapacityForecast")

            If check <> "NA" Then
                FrmInvoice.MdiParent = Me
                'FrmCapacityForecast.lePermission.Text = check
                FrmInvoice.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub
    Private Sub openActualGroupAssignment()

        If Slipknot.IsFormOpen(FrmModelGroupAssignment) Then
            FrmModelGroupAssignment.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModActualGroupAssignment")

            If check <> "NA" Then
                FrmModelGroupAssignment.MdiParent = Me
                FrmModelGroupAssignment.lePermission.Text = check
                FrmModelGroupAssignment.Show()
            Else
                Slapshock.NoAccessToModuleMessage()
            End If
        End If

    End Sub

    Private Sub openShiftList()
        If Slipknot.IsFormOpen(FrmShiftList) Then
            FrmShiftList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRShiftList")

            If check <> "NA" Then
                FrmShiftList.MdiParent = Me
                FrmShiftList.lePermission.Text = check
                FrmShiftList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If
    End Sub
    Private Sub openUOMList()
        If Slipknot.IsFormOpen(FrmUOMList) Then
            FrmUOMList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRUOMList")

            If check <> "NA" Then
                FrmUOMList.MdiParent = Me
                FrmUOMList.lePermission.Text = check
                FrmUOMList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If
    End Sub

    Private Sub openWarehouseCodeList()
        If Slipknot.IsFormOpen(frmWarehouseCodeList) Then
            frmWarehouseCodeList.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMRWarehouseCodeList")

            If check <> "NA" Then
                frmWarehouseCodeList.MdiParent = Me
                frmWarehouseCodeList.lePermission.Text = check
                frmWarehouseCodeList.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If
    End Sub

    Private Sub openLCSCreator()

        If Slipknot.IsFormOpen(FrmLCSCreator) Then
            FrmLCSCreator.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModLCSProvider")

            If check <> "NA" Then
                FrmLCSCreator.MdiParent = Me
                FrmLCSCreator.lePermission.Text = check
                FrmLCSCreator.Show()
            Else
                Slapshock.NoAccessToModuleMessage()
            End If
        End If

    End Sub

    Private Sub openCustomTuning()

        If Slipknot.IsFormOpen(FrmLotControlTemplates) Then
            FrmLotControlTemplates.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModCustomTuning")

            If check <> "NA" Then
                FrmLotControlTemplates.MdiParent = Me
                FrmLotControlTemplates.lePermission.Text = check
                FrmLotControlTemplates.Show()
            Else
                Slapshock.NoAccessToModuleMessage()
            End If
        End If

    End Sub

    Private Sub openChangePassword()

        If Slipknot.IsFormOpen(FrmChangePassword) Then
            FrmChangePassword.Focus()
        Else
            FrmChangePassword.txtUsername.Text = leUsername.Text
            FrmChangePassword.Show(Me)
        End If

    End Sub

    Private Sub openCheckVoucher()

        If Slipknot.IsFormOpen(frmRMPriceList) Then
            FrmCheckVoucher.Focus()
        Else

            FrmCheckVoucher.MdiParent = Me
            FrmCheckVoucher.Show()

            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDRMPriceList")

            'If check <> "NA" Then
            '    frmRMPriceList.MdiParent = Me
            '    frmRMPriceList.lePermission.Text = check
            '    frmRMPriceList.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If
        End If

    End Sub

    Private Sub openProcessAllocation()

        If Slipknot.IsFormOpen(FrmProcessAllocation) Then
            FrmProcessAllocation.Focus()
        Else

            FrmProcessAllocation.MdiParent = Me
            FrmProcessAllocation.Show()

            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDRMPriceList")

            'If check <> "NA" Then
            '    frmRMPriceList.MdiParent = Me
            '    frmRMPriceList.lePermission.Text = check
            '    frmRMPriceList.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If
        End If

    End Sub

    Private Sub openCosting()

        If Slipknot.IsFormOpen(FrmCosting) Then
            FrmCosting.Focus()
        Else

            FrmCosting.MdiParent = Me
            FrmCosting.Show()

            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDRMPriceList")

            'If check <> "NA" Then
            '    frmRMPriceList.MdiParent = Me
            '    frmRMPriceList.lePermission.Text = check
            '    frmRMPriceList.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If
        End If

    End Sub
    Private Sub openCustomerStdLeadTime()

        If Slipknot.IsFormOpen(FrmCustomerStdLeadTime) Then
            FrmCustomerStdLeadTime.Focus()
        Else
            FrmCustomerStdLeadTime.MdiParent = Me
            'FrmProcessComPerProcess.lePermission.Text = check
            FrmCustomerStdLeadTime.Show()
        End If

    End Sub

    Private Sub openBIRReference()

        If Slipknot.IsFormOpen(FrmBIRReference) Then
            FrmBIRReference.Focus()
        Else
            FrmBIRReference.MdiParent = Me
            'FrmProcessComPerProcess.lePermission.Text = check
            FrmBIRReference.Show()
        End If

    End Sub

    Private Sub openCustomerReference()

        If Slipknot.IsFormOpen(FrmCustomerReference) Then
            FrmCustomerReference.Focus()
        Else
            FrmCustomerReference.MdiParent = Me
            'FrmProcessComPerProcess.lePermission.Text = check
            FrmCustomerReference.Show()
        End If

    End Sub

    Private Sub frmMainContainer_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        cbhSearch.HostedItem = txtSearch.TextBoxElement
        txtSearch.NullText = "Search anything here......"

        Dim dtSearchItems As DataTable = Slipknot.dbSelect("SP_SelectSearchItems")

        txtSearch.AutoCompleteDataSource = dtSearchItems
        txtSearch.AutoCompleteDisplayMember = "fldItem"
        txtSearch.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        RadMenu2.ElementTree.EnableApplicationThemeName = False
        RadMenu2.ThemeName = "CrystalDark"

        baseCommandBar.ElementTree.EnableApplicationThemeName = False
        baseCommandBar.ThemeName = "Crystal"

        RadCollapsiblePanel1.ElementTree.EnableApplicationThemeName = False
        RadCollapsiblePanel1.ThemeName = "Crystal"

        treeModules.ElementTree.EnableApplicationThemeName = False
        treeModules.ThemeName = "VisualStudio2012Dark"

        RadStatusStrip1.ElementTree.EnableApplicationThemeName = False
        RadStatusStrip1.ThemeName = "Crystal"

        If My.Settings.setTheme = "CrystalDark" Then
            cddTheme.Text = "Dark"
        Else
            cddTheme.Text = "Light"
        End If

        treeModules.Nodes("nodeAdministration").Image = My.Resources.admin2_s
        treeModules.Nodes("nodeFinance").Image = My.Resources.savings_s
        treeModules.Nodes("nodeBOM").Image = My.Resources.family_tree_s
        treeModules.Nodes("nodeMRP").Image = My.Resources.plan
        treeModules.Nodes("nodeCapacityPlanning").Image = My.Resources.sketch_s
        treeModules.Nodes("nodeLabels").Image = My.Resources.qr_code_s
        treeModules.Nodes("nodeProduction").Image = My.Resources.product_s
        treeModules.Nodes("nodeReports").Image = My.Resources.prescription_s

        treeModules.Nodes("nodeAdministration").Nodes("nodeSettings").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeAdministration").Nodes("nodeUserManagement").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeAdministration").Nodes("nodeConversionRate").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeFinance").Nodes("nodeCheckVoucher").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeFinance").Nodes("nodeCosting").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeFinance").Nodes("nodeProcessAllocation").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeBOM").Nodes("nodeBOMProvider").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeBOM").Nodes("nodeCostTable").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeMRP").Nodes("nodeShipmentCalendar").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeMRP").Nodes("nodeDemandSource").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeMRP").Nodes("nodeShiftRequirements").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeMRP").Nodes("nodePO").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeMRP").Nodes("nodePL").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeMRP").Nodes("nodeInvoice").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeCapacityPlanning").Nodes("nodeActualGroupAssignment").Image = My.Resources.folder__1___1_
        'treeModules.Nodes("nodeCapacityPlanning").Nodes("nodeLongTermForecast").Image = My.Resources.folder__1___1_        
        treeModules.Nodes("nodeCapacityPlanning").Nodes("nodeBudgetReference").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeCapacityPlanning").Nodes("nodeProductionPlanning").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeCapacityPlanning").Nodes("nodeCapacityForecast").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeCapacityPlanning").Nodes("nodeCustomerDemand").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeLabels").Nodes("nodeLCSProducer").Image = My.Resources.tagRed
        treeModules.Nodes("nodeLabels").Nodes("nodeResinInfo").Image = My.Resources.tagRed
        treeModules.Nodes("nodeLabels").Nodes("nodeResinWithdrawalKanban").Image = My.Resources.tagRed
        treeModules.Nodes("nodeLabels").Nodes("nodeIMMachineLabel").Image = My.Resources.tagRed
        treeModules.Nodes("nodeLabels").Nodes("nodeIMVerticalProcessingKanban").Image = My.Resources.tagRed
        treeModules.Nodes("nodeLabels").Nodes("nodeIMHorizontalProcessingKanban").Image = My.Resources.tagRed
        treeModules.Nodes("nodeLabels").Nodes("nodeBSSAssyProcessingKanban").Image = My.Resources.tagRed
        treeModules.Nodes("nodeLabels").Nodes("nodeFGKanbanCreator").Image = My.Resources.tagRed
        treeModules.Nodes("nodeLabels").Nodes("nodeFFCLotManager").Image = My.Resources.tagRed
        treeModules.Nodes("nodeLabels").Nodes("nodeIMLCS").Image = My.Resources.tagRed
        treeModules.Nodes("nodeProduction").Nodes("nodeInventoryTransfer").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeProduction").Nodes("nodeLineIssuance").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeProduction").Nodes("nodeProdDailyRepSRC").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeProduction").Nodes("nodeProductionOutputGroup").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeProduction").Nodes("nodeProductionOutGroupNewLine").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeProduction").Nodes("nodeProductionOutput").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeProduction").Nodes("nodeInventoryMonitoring").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeProduction").Nodes("nodeCountingReference").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeProduction").Nodes("nodeKanbanCreator").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeProduction").Nodes("nodeProdDailyReportIM").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeProduction").Nodes("nodeAndonReport").Image = My.Resources.folder__1___1_
        treeModules.Nodes("nodeReports").Nodes("nodeInventory").Image = My.Resources.paper
        treeModules.Nodes("nodeReports").Nodes("nodeInventory").Nodes("nodeOnHandStock").Image = My.Resources.paper
        treeModules.Nodes("nodeReports").Nodes("nodePrice").Image = My.Resources.paper

        tvMasterData.Nodes("nodeMasterReference").Image = My.Resources.tableS
        tvMasterData.Nodes("nodeItemMasterData").Image = My.Resources.to_do_list_s
        tvMasterData.Nodes("nodeItemPerCustomer").Image = My.Resources.rate_S
        tvMasterData.Nodes("nodeItemPerModel").Image = My.Resources._3d_design_S
        tvMasterData.Nodes("nodeItemPerProcess").Image = My.Resources.process_S
        tvMasterData.Nodes("nodeRMPriceList").Image = My.Resources.creative_s
        tvMasterData.Nodes("nodeItemCodeHistory").Image = My.Resources.ancient_scroll_s
        tvMasterData.Nodes("nodeBOMMasterData").Image = My.Resources.ecology_and_environment_s
        tvMasterData.Nodes("nodeMaterialPricelist").Image = My.Resources.cost_s
        tvMasterData.Nodes("nodeLineGroupSharing").Image = My.Resources.line_group_sharing_s
        tvMasterData.Nodes("nodeLinePerWarehouse").Image = My.Resources.conveyor_s
        tvMasterData.Nodes("nodeWarehousing").Image = My.Resources.warehouse_s
        tvMasterData.Nodes("nodeProcessComPerProcess").Image = My.Resources.subprocess_s
        tvMasterData.Nodes("nodeGLAccounts").Image = My.Resources.ledger_s
        tvMasterData.Nodes("nodeBusinessPartners").Image = My.Resources.partner_s
        tvMasterData.Nodes("nodeCustomerStdLeadTime").Image = My.Resources.std_lead_time_s
        tvMasterData.Nodes("nodeBIRReference").Image = My.Resources.taxes_s
        tvMasterData.Nodes("nodeCustomerReference").Image = My.Resources.id_card_s
        tvMasterData.Nodes("nodeJournalEntry").Image = My.Resources.journal
        tvMasterData.Nodes("nodeItemCost").Image = My.Resources._001_calculation
        tvMasterData.Nodes("nodeQRReg").Image = My.Resources.qr_code__2_
        tvMasterData.Nodes("nodeAdditionalInfo").Image = My.Resources.list2
        tvMasterData.Nodes("nodeCalendarDaysCount").Image = My.Resources.calendar

        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeActivities").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeCategoryList").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeCustomerList").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeLineList").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeMachineList").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeMakerList").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeModelList").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeOutputType").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeProcessList").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeProcessComponentList").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeShiftList").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeTypesOfAmount").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeTypesOfEntry").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeUOMList").Image = My.Resources.folder__1___1_
        tvMasterData.Nodes("nodeMasterReference").Nodes("nodeWarehouseCodeList").Image = My.Resources.folder__1___1_

        'leUsername.Text = Convert.ToString(currentUser.Item("fldUsername"))
        'leUserType.Text = Convert.ToString(currentUser.Item("fldUserType"))
        'leDatabase.Text = My.Settings.setDBName

    End Sub

    Private Sub frmBase_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing

        If currentUser IsNot Nothing Then
            If RadMessageBox.Show("Are you sure you want to quit?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.No Then
                isLogOut = False
                e.Cancel = True
            Else

                If isLogOut Then
                    FrmLogin.Show()
                End If

            End If
        End If

    End Sub

    Private Sub cddTheme_SelectedIndexChanged(sender As Object, e As UI.Data.PositionChangedEventArgs) Handles cddTheme.SelectedIndexChanged
        Dim theme As String = "CrystalDark"

        If cddTheme.Text = "Dark" Then
            theme = "CrystalDark"
        Else
            theme = "Crystal"
        End If

        My.Settings.setTheme = theme
        My.Settings.Save()

        Dim frm As Form

        For Each frm In My.Application.OpenForms
            Slipknot.changeTheme(frm)
        Next
    End Sub

    Private Sub tvMasterData_NodeMouseClick(sender As Object, e As RadTreeViewEventArgs) Handles tvMasterData.NodeMouseClick
        formNameToOpen = tvMasterData.SelectedNode.Name

        If bwFormOpener.IsBusy = False Then
            bwFormOpener.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwFormOpener_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwFormOpener.DoWork

        For x As Integer = 0 To 3
            Threading.Thread.Sleep(delay)
        Next

    End Sub

    Private Sub bwFormOpener_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwFormOpener.RunWorkerCompleted
        txtSearch.Text = String.Empty

        Select Case formNameToOpen
            Case "nodeSettings"
                openSettings()
            Case "nodeUserManagement"
                openUser()
            Case "nodeConversionRate"
                openConversionRate()
            Case "nodeBOMProvider"
                openItemBOM()
            Case "nodeShipmentCalendar"
                openShipmentCalendar()
            Case "nodeDemandSource"
                openDemandSource()
            Case "nodeShiftRequirements"
                openShiftRequirements()
            Case "nodeCostTable"
                openCostTable()
            Case "nodeActualGroupAssignment"
                openActualGroupAssignment()
            Case "nodePO"
                openPO()
            Case "nodeLCSProducer"
                openLCSCreator()
            Case "nodeCustomTuning"
                openCustomTuning()
            Case "nodeCategoryList"
                openCategoryList()
            Case "nodeActivities"
                openActivities()
            Case "nodeTypesOfEntry"
                openTypesOfEntry()
            Case "nodeTypesOfAmount"
                openTypesOfAmount()
            Case "nodeCustomerList"
                openCustomerList()
            Case "nodeLineList"
                openLineList()
            Case "nodeMachineList"
                openMachineList()
            Case "nodeMakerList"
                openMakerList()
            Case "nodeModelList"
                openModelList()
            Case "nodeOutputType"
                openOutputType()
            Case "nodeProcessList"
                openProcessList()
            Case "nodeProcessComponentList"
                openProcessComponentList()
            Case "nodeShiftList"
                openShiftList()
            Case "nodeUOMList"
                openUOMList()
            Case "nodeWarehouseCodeList"
                openWarehouseCodeList()
            Case "nodeItemMasterData"
                openItemMasterData()
            Case "nodeItemPerCustomer"
                openItemMasterPerCustomer()
            Case "nodeItemPerModel"
                openItemPerModel()
            Case "nodeItemPerProcess"
                openProcessPerItem()
            Case "nodeRMPriceList"
                openProcessPerRM()
            Case "nodeItemCodeHistory"
                openCompanyPartNoHistory()
            Case "nodeBOMMasterData"
                openBOMMaster()
            Case "nodeMaterialPricelist"
                openMaterialPriceList()
            Case "nodeLineGroupSharing"
                openLineGroupSharing()
            Case "nodeLinePerWarehouse"
                openLinePerWarehouse()
            Case "nodeWarehousing"
                openWarehousing()
            Case "nodeGLAccounts"
                openGLAccounts()
            Case "nodeBusinessPartners"
                openBusinessPartners()
            Case "nodeInventoryTransfer"
                openInventoryTransfer()
            Case "nodeCapacityForecast"
                openCapacityForecast()
            'Case "nodeLongTermForecast"
                'openLongTermForecast()
            Case "nodeInvoice"
                openInvoice()
            Case "nodeProdDailyRepSRC"
                openProdDailyRepSRC()
            Case "nodeProductionOutput"
                openProductionOutput()
            Case "nodeProductionOutputGroup"
                openProductionOutputGroup()
            Case "nodeProductionOutGroupNewLine"
                openProductionOutputGroupNewLine()
            Case "nodeLineIssuance"
                openLineIssuance()
            Case "nodeInventoryMonitoring"
                openInventoryMonitoring()
            Case "nodeCountingReference"
                openCountingReference()
            Case "nodeKanbanCreator"
                openKanbanCreator()
            Case "nodeProdDailyReportIM"
                openDailyReportIM()
            Case "nodeAndonReport"
                openAndonReport()
            Case "nodeOnHandStock"
                openOnHandStockMonitoring()
            Case "nodePrice"
                openPriceReportGenerator()
            Case "changePassword"
                openChangePassword()
            Case "nodeCustomerDemand"
                openCustomerDemand()
            Case "nodeProcessComPerProcess"
                openProcessComPerProcess()
            Case "nodeCheckVoucher"
                openCheckVoucher()
            Case "nodeProcessAllocation"
                openProcessAllocation()
            Case "nodeCosting"
                openCosting()
            Case "nodeCustomerStdLeadTime"
                openCustomerStdLeadTime()
            Case "nodeBIRReference"
                openBIRReference()
            Case "nodeCustomerReference"
                openCustomerReference()
            Case "nodeJournalEntry"
                openJournalEntry()
            Case "nodeItemCost"
                openItemCost()
            Case "nodeQRReg"
                openQRReg()
            Case "nodePL"
                openPL()
            Case "nodeResinInfo"
                openResinInfoLabel()
            Case "nodeResinWithdrawalKanban"
                openResinMaterialWithdrawalKanban()
            Case "nodeIMMachineLabel"
                openIMMachineLabel()
            Case "nodeIMVerticalProcessingKanban"
                openIMVerticalProcessingKanban()
            Case "nodeBSSAssyProcessingKanban"
                openBSSAssyProcessingKanban()
            Case "nodeIMHorizontalProcessingKanban"
                openIMHorizontalProcessingKanban()
            Case "nodeFFCLotManager"
                openFFCLotManager()
            Case "nodeFGKanbanCreator"
                openFGKanbanCreator()
            Case "nodeAdditionalInfo"
                openAdditionalInfo()
            Case "nodeCalendarDaysCount"
                openCalendarDaysCount()
            Case "nodeIMLCS"
                openIMLCS()
        End Select
    End Sub

    Private Sub frmBase_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                If txtSearch.Text <> String.Empty Then

                    If String.Equals(txtSearch.Text, "settings", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeSettings"
                    ElseIf String.Equals(txtSearch.Text, "user management", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeUserManagement"
                    ElseIf String.Equals(txtSearch.Text, "conversion rate", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeConversionRate"
                    ElseIf String.Equals(txtSearch.Text, "bom provider", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeBOMProvider"
                    ElseIf String.Equals(txtSearch.Text, "actual group assignment", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeActualGroupAssignment"
                    ElseIf String.Equals(txtSearch.Text, "budget reference", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeBudgetReference"
                    ElseIf String.Equals(txtSearch.Text, "production planning", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeProductionPlanning"
                    ElseIf String.Equals(txtSearch.Text, "capacity forecast", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeCapacityForecast"
                    ElseIf String.Equals(txtSearch.Text, "lcs provider", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeLCSProvider"
                    ElseIf String.Equals(txtSearch.Text, "custom tuning", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeCustomTuning"
                    ElseIf String.Equals(txtSearch.Text, "category list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeCategoryList"
                    ElseIf String.Equals(txtSearch.Text, "customer list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeCustomerList"
                    ElseIf String.Equals(txtSearch.Text, "line list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeLineList"
                    ElseIf String.Equals(txtSearch.Text, "machine list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeMachineList"
                    ElseIf String.Equals(txtSearch.Text, "maker list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeMakerList"
                    ElseIf String.Equals(txtSearch.Text, "model list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeModelList"
                    ElseIf String.Equals(txtSearch.Text, "output type", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeOutputType"
                    ElseIf String.Equals(txtSearch.Text, "process list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeProcessList"
                    ElseIf String.Equals(txtSearch.Text, "process components", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeProcessComponentList"
                    ElseIf String.Equals(txtSearch.Text, "shift list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeShiftList"
                    ElseIf String.Equals(txtSearch.Text, "uom list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeUOMList"
                    ElseIf String.Equals(txtSearch.Text, "warehouse code list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeWarehouseCodeList"
                    ElseIf String.Equals(txtSearch.Text, "item master data", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeItemMasterData"
                    ElseIf String.Equals(txtSearch.Text, "item per customer", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeItemPerCustomer"
                    ElseIf String.Equals(txtSearch.Text, "item per model", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeItemPerModel"
                    ElseIf String.Equals(txtSearch.Text, "item per process", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeItemPerProcess"
                    ElseIf String.Equals(txtSearch.Text, "rm price list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeRMPriceList"
                    ElseIf String.Equals(txtSearch.Text, "item code history", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeItemCodeHistory"
                    ElseIf String.Equals(txtSearch.Text, "bom master data", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeBOMMasterData"
                    ElseIf String.Equals(txtSearch.Text, "material price list", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeMaterialPricelist"
                    ElseIf String.Equals(txtSearch.Text, "line group sharing", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeLineGroupSharing"
                    ElseIf String.Equals(txtSearch.Text, "line per warehouse", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeLinePerWarehouse"
                    ElseIf String.Equals(txtSearch.Text, "warehousing", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeWarehousing"
                    ElseIf String.Equals(txtSearch.Text, "gl accounts", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeGLAccounts"
                    ElseIf String.Equals(txtSearch.Text, "business partners", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeBusinessPartners"
                    ElseIf String.Equals(txtSearch.Text, "capacity forecast", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeCapacityForecast"
                    ElseIf String.Equals(txtSearch.Text, "inventory transfer", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeInventoryTransfer"
                    ElseIf String.Equals(txtSearch.Text, "line issuance", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeLineIssuance"
                    ElseIf String.Equals(txtSearch.Text, "production output", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeProductionOutput"
                    ElseIf String.Equals(txtSearch.Text, "production output group", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeProductionOutputGroup"
                    ElseIf String.Equals(txtSearch.Text, "inventory monitoring", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeInventoryMonitoring"
                    ElseIf String.Equals(txtSearch.Text, "counting reference", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeCountingReference"
                    ElseIf String.Equals(txtSearch.Text, "ffc lot manager", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeFFCLotManager"
                    ElseIf String.Equals(txtSearch.Text, "kanban creator", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeKanbanCreator"
                    ElseIf String.Equals(txtSearch.Text, "fg kanban creator", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeFGKanbanCreator"
                    ElseIf String.Equals(txtSearch.Text, "im daily report", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeProdDailyReportIM"
                    ElseIf String.Equals(txtSearch.Text, "andon report", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeAndonReport"
                    ElseIf String.Equals(txtSearch.Text, "item cost", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "nodeItemCost"
                    ElseIf String.Equals(txtSearch.Text, "change password", StringComparison.InvariantCultureIgnoreCase) Then
                        formNameToOpen = "changePassword"
                    ElseIf String.Equals(txtSearch.Text, "logout", StringComparison.InvariantCultureIgnoreCase) Then
                        isLogOut = True
                        Me.Close()
                    ElseIf String.Equals(txtSearch.Text, "exit", StringComparison.InvariantCultureIgnoreCase) Then
                        isLogOut = False
                        Me.Close()
                    End If

                    If bwFormOpener.IsBusy = False Then
                        bwFormOpener.RunWorkerAsync()
                    End If

                End If
        End Select
    End Sub
    Private Sub miAboutMIA_Click(sender As Object, e As EventArgs) Handles miAboutMIA.Click
        If Slipknot.IsFormOpen(FrmSystemInfo) Then
            FrmSystemInfo.Focus()
        Else
            FrmSystemInfo.Show(Me)
        End If
    End Sub

    Private Sub miViewHelp_Click(sender As Object, e As EventArgs) Handles miViewHelp.Click
        Try
            Process.Start("manual.pdf")
        Catch ex As Exception
            RadMessageBox.Show(ex.Message, "ERROR", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try
    End Sub

    Private Sub openCustomerDemand()

        If Slipknot.IsFormOpen(FrmCustomerDemand) Then
            FrmCustomerDemand.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModCustomerDemand")

            If check <> "NA" Then
                FrmCustomerDemand.MdiParent = Me
                FrmCustomerDemand.lePermission.Text = check
                FrmCustomerDemand.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openItemCost()

        If Slipknot.IsFormOpen(frmItemCost) Then
            frmItemCost.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            If check <> "NA" Then
                frmItemCost.MdiParent = Me
                frmItemCost.lePermission.Text = check
                frmItemCost.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openResinInfoLabel()

        If Slipknot.IsFormOpen(FrmResinInfo) Then
            FrmResinInfo.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            FrmResinInfo.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            FrmResinInfo.Show()
        End If

    End Sub

    Private Sub openResinMaterialWithdrawalKanban()

        If Slipknot.IsFormOpen(frmResinWithdrawalKanban) Then
            frmResinWithdrawalKanban.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            frmResinWithdrawalKanban.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            frmResinWithdrawalKanban.Show()
        End If

    End Sub

    Private Sub openIMMachineLabel()

        If Slipknot.IsFormOpen(frmIMMachineLabel) Then
            frmIMMachineLabel.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            frmIMMachineLabel.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            frmIMMachineLabel.Show()
        End If

    End Sub

    Private Sub openShipmentCalendar()

        If Slipknot.IsFormOpen(FrmShipmentCalendar) Then
            FrmShipmentCalendar.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            FrmShipmentCalendar.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            FrmShipmentCalendar.Show()
        End If

    End Sub

    Private Sub openDemandSource()

        If Slipknot.IsFormOpen(FrmBudgetDemandSource) Then
            FrmBudgetDemandSource.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            FrmBudgetDemandSource.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            FrmBudgetDemandSource.Show()
        End If

    End Sub

    Private Sub openShiftRequirements()

        If Slipknot.IsFormOpen(frmShipReq) Then
            frmShipReq.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            frmShipReq.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            frmShipReq.Show()
        End If

    End Sub

    Private Sub openIMVerticalProcessingKanban()

        If Slipknot.IsFormOpen(frmIMVerticalProcessingKanban) Then
            frmIMVerticalProcessingKanban.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            frmIMVerticalProcessingKanban.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            frmIMVerticalProcessingKanban.Show()
        End If

    End Sub

    Private Sub openIMLCS()

        If Slipknot.IsFormOpen(frmIMLCS) Then
            frmIMLCS.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            frmIMLCS.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            frmIMLCS.Show()
        End If

    End Sub

    Private Sub openBSSAssyProcessingKanban()

        If Slipknot.IsFormOpen(frmBSSAssyProcessingKanban) Then
            frmBSSAssyProcessingKanban.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            frmBSSAssyProcessingKanban.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            frmBSSAssyProcessingKanban.Show()
        End If

    End Sub

    Private Sub openIMHorizontalProcessingKanban()

        If Slipknot.IsFormOpen(frmIMHorizontalProcessingKanban) Then
            frmIMHorizontalProcessingKanban.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            frmIMHorizontalProcessingKanban.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            frmIMHorizontalProcessingKanban.Show()
        End If

    End Sub

    Private Sub openProcessComPerProcess()

        If Slipknot.IsFormOpen(FrmProcessComPerProcess) Then
            FrmProcessComPerProcess.Focus()
        Else
            FrmProcessComPerProcess.MdiParent = Me
            'FrmProcessComPerProcess.lePermission.Text = check
            FrmProcessComPerProcess.Show()
        End If

    End Sub

    Private Sub openOnHandStockMonitoring()

        If Slipknot.IsFormOpen(FrmGenProdInvOnHandSummaryRep) Then
            FrmGenProdInvOnHandSummaryRep.Focus()
        Else
            FrmGenProdInvOnHandSummaryRep.MdiParent = Me
            FrmGenProdInvOnHandSummaryRep.Show()
        End If

    End Sub

    Private Sub openFFCLotManager()

        If Slipknot.IsFormOpen(frmFFCKanban) Then
            frmFFCKanban.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            frmFFCKanban.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            frmFFCKanban.Show()
        End If

    End Sub

    Private Sub openFGKanbanCreator()

        If Slipknot.IsFormOpen(frmFGKanbanCreator) Then
            frmFGKanbanCreator.Focus()
        Else
            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemCost")

            'If check <> "NA" Then
            '    FrmResinInfo.MdiParent = Me
            '    FrmResinInfo.lePermission.Text = check
            '    FrmResinInfo.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If

            frmFGKanbanCreator.MdiParent = Me
            'FrmResinInfo.lePermission.Text = check
            frmFGKanbanCreator.Show()
        End If

    End Sub

    Private Sub openPriceReportGenerator()

        If Slipknot.IsFormOpen(FrmReportGen) Then
            FrmReportGen.Focus()
        Else
            FrmReportGen.MdiParent = Me
            FrmReportGen.Show()
        End If

    End Sub

    Private Sub miChangePassword2_Click(sender As Object, e As EventArgs) Handles miChangePassword2.Click
        openChangePassword()
    End Sub

    Private Sub miLogout2_Click(sender As Object, e As EventArgs) Handles miLogout2.Click
        'isLogOut = True
        'Me.Close()

        If RadMessageBox.Show("Are you sure you want to logout?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            currentUser = Nothing

            RadMenu2.Visible = False
            baseCommandBar.Visible = False
            RadCollapsiblePanel1.Visible = False
            RadStatusStrip1.Visible = False

            FrmLogin.Show()
            FrmLogin.MdiParent = Me
        End If

    End Sub

    Private Sub miQuit_Click(sender As Object, e As EventArgs) Handles miQuit.Click
        Me.Close()
    End Sub

    Private Sub miCascade2_Click(sender As Object, e As EventArgs) Handles miCascade2.Click
        Me.LayoutMdi(MdiLayout.Cascade)
    End Sub

    Private Sub miTileVertical2_Click(sender As Object, e As EventArgs) Handles miTileVertical2.Click
        Me.LayoutMdi(MdiLayout.TileVertical)
    End Sub

    Private Sub miTileHorizontal2_Click(sender As Object, e As EventArgs) Handles miTileHorizontal2.Click
        Me.LayoutMdi(MdiLayout.TileHorizontal)
    End Sub

    Private Sub frmBase_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        FrmLogin.Show()
        FrmLogin.MdiParent = Me
    End Sub

    Private Sub openQRReg()

        If Slipknot.IsFormOpen(FrmQRReg) Then
            FrmQRReg.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDQRReg")

            If check <> "NA" Then
                FrmQRReg.MdiParent = Me
                FrmQRReg.lePermission.Text = check
                FrmQRReg.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If

        End If

    End Sub

    Private Sub openProductionOutputGroupNewLine()

        If Slipknot.IsFormOpen(FrmProdOutputGroupNewLine) Then
            FrmProdOutputGroupNewLine.Focus()
        Else
            Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldModProductionOutput")

            If check <> "NA" Then
                FrmProdOutputGroupNewLine.MdiParent = Me
                FrmProdOutputGroupNewLine.lePermission.Text = check
                FrmProdOutputGroupNewLine.Show()
            Else
                Slapshock.NoAccessToMasterMessage()
            End If
        End If

    End Sub

    Private Sub openPO()

        If Slipknot.IsFormOpen(FrmPO) Then
            FrmPO.Focus()
        Else

            FrmPO.MdiParent = Me
            'FrmPackingList.lePermission.Text = check
            FrmPO.Show()

            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemMasterData")

            'If check <> "NA" Then
            '    FrmItemMasterData.MdiParent = Me
            '    FrmItemMasterData.lePermission.Text = check
            '    FrmItemMasterData.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If
        End If

    End Sub

    Private Sub openPL()

        If Slipknot.IsFormOpen(frmPL) Then
            frmPL.Focus()
        Else

            frmPL.MdiParent = Me
            'FrmPackingList.lePermission.Text = check
            frmPL.Show()

            'Dim check As String = Slipknot.checkPermission(leUsername.Text, "fldMDItemMasterData")

            'If check <> "NA" Then
            '    FrmItemMasterData.MdiParent = Me
            '    FrmItemMasterData.lePermission.Text = check
            '    FrmItemMasterData.Show()
            'Else
            '    Slapshock.NoAccessToMasterMessage()
            'End If
        End If

    End Sub

End Class
