Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports MySql.Data.MySqlClient
Imports FEAPNS.DataAccess
Imports System.Xml.Serialization
Imports System.Security.Cryptography

Public Class Slapshock


    Shared Sub constractItemBOM(ByVal titleId As String, ByVal subContentId As String)

        Slipknot.addParameter("parTitleId", titleId)
        Slipknot.addParameter("parSubContentId", subContentId)

        Dim dtHeader As DataTable = Slipknot.dbSelect("SP_SelectBOMContentsByTitleAndSubContent")

        Dim parentCode As String
        Dim parentPartName As String = String.Empty
        Dim parentRegistrationNo As String = String.Empty

        Dim itemCode As String
        Dim partName As String
        Dim registrationNo As String
        Dim modelCode As String
        Dim customerPartNo As String

        Dim childCode As String
        Dim usage As Double = 0
        Dim processName As String = Nothing
        Dim processCode As String = Nothing
        Dim processPriority As Integer
        Dim processColor As String

        Dim UOM As String = Nothing
        Dim maker As String = Nothing

        For Each row As DataRow In dtHeader.Rows 'FG PARENT LOOP

            itemCode = Nothing
            partName = Nothing
            registrationNo = Nothing
            modelCode = Nothing
            customerPartNo = Nothing

            itemCode = Convert.ToString(row.Item("fldItemCode"))
            partName = Convert.ToString(row.Item("fldPartName"))
            registrationNo = Convert.ToString(row.Item("fldRegistrationNo"))
            modelCode = Convert.ToString(row.Item("fldModelCode"))
            customerPartNo = Convert.ToString(row.Item("fldCustomerPartNo"))

            Slipknot.addParameter("parTitleId", titleId)
            Slipknot.addParameter("parSubContentId", subContentId)
            Slipknot.addParameter("parItemCode", itemCode)
            Slipknot.addParameter("parPartName", partName)
            Slipknot.addParameter("parRegistrationNo", registrationNo)
            Slipknot.addParameter("parModelCode", modelCode)
            Slipknot.addParameter("parCustomerPartNo", customerPartNo)

            If Slipknot.dbAED("SP_InsertBOMReportHeader") Then

                Dim dtProcess As DataTable = Slipknot.dbSelect("SP_SelectAllProcess")

                For Each procRow As DataRow In dtProcess.Rows 'ALL PROCESS LOOP

                    processName = Nothing
                    processCode = Nothing
                    processPriority = Nothing
                    processColor = Nothing

                    processName = Convert.ToString(procRow.Item("fldProcessName"))
                    processCode = Convert.ToString(procRow.Item("fldCode"))
                    processPriority = Convert.ToInt32(procRow.Item("fldPriority"))
                    processColor = Convert.ToString(procRow.Item("fldColor"))

                    'START OF LAYER 1
                    Slipknot.addParameter("parParentCode", itemCode)
                    Slipknot.addParameter("parProcessCode", processCode)
                    Dim dtBOM1 As DataTable = Slipknot.dbSelect("SP_SelectBOMMasterByParentAndProcess")

                    For Each bomRow1 As DataRow In dtBOM1.Rows 'BOM LAYER 1 LOOP

                        childCode = Nothing
                        partName = Nothing
                        registrationNo = Nothing
                        UOM = Nothing
                        maker = Nothing

                        childCode = Convert.ToString(bomRow1.Item("fldChildCode"))
                        partName = Convert.ToString(bomRow1.Item("fldPartName"))
                        registrationNo = Convert.ToString(bomRow1.Item("fldRegistrationNo"))
                        UOM = Convert.ToString(bomRow1.Item("fldUOM"))
                        maker = Convert.ToString(bomRow1.Item("maker"))

                        Slipknot.addParameter("parTitleId", titleId)
                        Slipknot.addParameter("parSubContentId", subContentId)
                        Slipknot.addParameter("parParentCode", itemCode)
                        Slipknot.addParameter("parParentPartName", "")
                        Slipknot.addParameter("parParentRegistrationNo", "")
                        Slipknot.addParameter("parItemCode", childCode)
                        Slipknot.addParameter("parClass", 0)
                        Slipknot.addParameter("parPartName", partName)
                        Slipknot.addParameter("parRegistrationNo", registrationNo)
                        Slipknot.addParameter("parUOM", UOM)
                        Slipknot.addParameter("parProcess", processName)
                        Slipknot.addParameter("parProcessPriority", processPriority)
                        Slipknot.addParameter("parProcessColor", processColor)
                        Slipknot.addParameter("parMaker", maker)
                        Slipknot.dbAED("SP_InsertBOMReportDetails")

                        'START OF LAYER 2
                        Slipknot.addParameter("parParentCode", childCode)
                        Slipknot.addParameter("parProcessCode", processCode)
                        Dim dtBOM2 As DataTable = Slipknot.dbSelect("SP_SelectBOMMasterByParentAndProcess")

                        For Each bomRow2 As DataRow In dtBOM2.Rows 'BOM LAYER 2 LOOP

                            parentCode = Nothing
                            'childCode = Nothing
                            partName = Nothing
                            registrationNo = Nothing
                            UOM = Nothing
                            maker = Nothing

                            parentCode = childCode
                            childCode = Convert.ToString(bomRow2.Item("fldChildCode"))
                            partName = Convert.ToString(bomRow2.Item("fldPartName"))
                            registrationNo = Convert.ToString(bomRow1.Item("fldRegistrationNo"))
                            UOM = Convert.ToString(bomRow1.Item("fldUOM"))
                            maker = Convert.ToString(bomRow1.Item("maker"))

                            Slipknot.addParameter("parTitleId", titleId)
                            Slipknot.addParameter("parSubContentId", subContentId)
                            Slipknot.addParameter("parParentCode", parentCode)
                            Slipknot.addParameter("parParentPartName", "")
                            Slipknot.addParameter("parParentRegistrationNo", "")
                            Slipknot.addParameter("parItemCode", childCode)
                            Slipknot.addParameter("parClass", 0)
                            Slipknot.addParameter("parPartName", partName)
                            Slipknot.addParameter("parRegistrationNo", registrationNo)
                            Slipknot.addParameter("parUOM", UOM)
                            Slipknot.addParameter("parProcess", processName)
                            Slipknot.addParameter("parProcessPriority", processPriority)
                            Slipknot.addParameter("parProcessColor", processColor)
                            Slipknot.addParameter("parMaker", maker)
                            Slipknot.dbAED("SP_InsertBOMReportDetails")

                            'START OF LAYER 3
                            'Slipknot.addParameter("parParentCode", childCode)
                            'Slipknot.addParameter("parProcessCode", processCode)
                            'Dim dtBOM3 As DataTable = Slipknot.dbSelect("SP_SelectBOMMasterByParentAndProcess")

                            'For Each bomRow3 As DataRow In dtBOM3.Rows 'BOM LAYER 3 LOOP

                            '    parentCode = Nothing
                            '    'childCode = Nothing
                            '    partName = Nothing
                            '    registrationNo = Nothing
                            '    UOM = Nothing
                            '    maker = Nothing

                            '    parentCode = childCode
                            '    childCode = Convert.ToString(bomRow3.Item("fldChildCode"))
                            '    partName = Convert.ToString(bomRow3.Item("fldPartName"))
                            '    registrationNo = Convert.ToString(bomRow3.Item("fldRegistrationNo"))
                            '    UOM = Convert.ToString(bomRow3.Item("fldUOM"))
                            '    maker = Convert.ToString(bomRow3.Item("maker"))

                            '    Slipknot.addParameter("parTitleId", titleId)
                            '    Slipknot.addParameter("parSubContentId", subContentId)
                            '    Slipknot.addParameter("parParentCode", parentCode)
                            '    Slipknot.addParameter("parParentPartName", "")
                            '    Slipknot.addParameter("parParentRegistrationNo", "")
                            '    Slipknot.addParameter("parItemCode", childCode)
                            '    Slipknot.addParameter("parClass", 0)
                            '    Slipknot.addParameter("parPartName", partName)
                            '    Slipknot.addParameter("parRegistrationNo", registrationNo)
                            '    Slipknot.addParameter("parUOM", UOM)
                            '    Slipknot.addParameter("parProcess", processName)
                            '    Slipknot.addParameter("parProcessPriority", processPriority)
                            '    Slipknot.addParameter("parProcessColor", processColor)
                            '    Slipknot.addParameter("parMaker", maker)
                            '    Slipknot.dbAED("SP_InsertBOMReportDetails")

                            'Next

                        Next

                    Next

                Next

            End If

        Next




    End Sub

    Shared Sub NoAccessToFunctionMessage()
        RadMessageBox.Show("Sorry you are not allowed to use that function", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
    End Sub

    Shared Sub NoAccessToModuleMessage()
        RadMessageBox.Show("Sorry you are not authorized to access this module", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
    End Sub

    Shared Sub NoAccessToMasterMessage()
        RadMessageBox.Show("Sorry you are not authorized to access this master data", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
    End Sub

    Shared Function SelectItemPLByHeader(plID As Integer, ByVal customerName As String, ByVal filterCurrency As Boolean, ByVal currency As String, ByVal activity As String) As DataTable

        Dim dt As DataTable = Slipknot.dbSelectLCS_Sql("SELECT *, 
                                                        T0.fldFeapPartNumber AS fldPartNo                                                        
                                                        FROM 
                                                        tblItemPLInvoiceReady T0
                                                        WHERE 
                                                        T0.fldHeaderID = '" & plID & "' AND T0.fldActivity = '" & activity & "' ")

        Dim result = (From T0 In dt.AsEnumerable()
                      Select New With {
                              .fldID = T0("fldID"),
                              .fldHeaderID = T0("fldHeaderID"),
                              .fldPONumber = T0("fldPONumber"),
                              .fldDescription = T0("fldDescription"),
                              .fldItemID = T0("fldItemID"),
                              .fldCustomerPartNumber = T0("fldCustomerPartNumber"),
                              .fldFeapPartNumber = T0("fldFeapPartNumber"),
                              .fldPartName = T0("fldPartName"),
                              .fldCode = T0("fldCode"),
                              .fldUnitPrice = T0("fldUnitPrice"),
                              .fldCurrencyUnit = T0("fldCurrencyUnit"),
                              .fldQtyPerBox = T0("fldQtyPerBox"),
                              .fldQtyPerBoxID = T0("fldQtyPerBoxID"),
                              .fldNetWeight = T0("fldNetWeight"),
                              .fldGrossWeight = T0("fldGrossWeight"),
                              .fldM3 = T0("fldM3"),
                              .fldL = T0("fldL"),
                              .fldW = T0("fldW"),
                              .fldH = T0("fldH"),
                              .fldNoOfBox = T0("fldNoOfBox"),
                              .fldLotNumber = T0("fldLotNumber"),
                              .fldPalletNumber = T0("fldPalletNumber"),
                              .fldPalletNumberYear = T0("fldPalletNumberYear"),
                              .fldPalletID = T0("fldPalletID"),
                              .fldContainerID = T0("fldContainerID"),
                              .fldPalletType = T0("fldPalletType"),
                              .fldContainerType = T0("fldContainerType"),
                              .fldQty = T0("fldQty"),
                              .fldUOM = T0("fldUOM"),
                              .fldContainerPalletNumber = T0("fldContainerPalletNumber"),
                              .fldECINumber = T0("fldECINumber"),
                              .fldTimesDelivered = T0("fldTimesDelivered"),
                              .fldECIDescription = T0("fldECIDescription"),
                              .fldItemType = T0("fldItemType"),
                              .fldRemarks = T0("fldRemarks"),
                              .fldLCSID = T0("fldLCSID"),
                              .fldCSVFileName = T0("fldCSVFileName"),
                              .fldDateUploadedToFSIB = T0("fldDateUploadedToFSIB"),
                              .fldCustCode = T0("fldCustCode"),
                              .fldEmpAdded = T0("fldEmpAdded"),
                              .fldDateAdded = T0("fldDateAdded"),
                              .fldPartNo = getItemCode(Convert.ToString(.fldCustomerPartNumber), customerName),
                              .fldUnitPriceNew = getUnitPrice(Convert.ToString(.fldCustomerPartNumber))
                          }).ToList

        Return Slipknot.convertToDatatable(result)

        '//

        'Dim tblItemPL As DataTable = Slipknot.dbSelectLCS_Sql("(
        '                          SELECT 
        '                          T0.fldId,
        '                          T0.fldId AS fldItemID,
        '                          T0.fldPONumber,
        '                          T0.fldDescription,
        '                          T0.fldCustomerPartNumber,
        '                          T0.fldNetWeight,
        '                          T0.fldGrossWeight,
        '                          T0.fldL AS fldLength,
        '                          T0.fldW AS fldWidth,
        '                          T0.fldH AS fldHeight,
        '                          T0.fldNoOfBox,
        '                          T0.fldLotNumber,
        '                          T0.fldPalletNumber,
        '                          T0.fldPalletNumberYear,
        '                          T0.fldQty,
        '                          T0.fldUOM,
        '                          T0.fldContainerPalletNumber,
        '                          T0.fldECINumber,
        '                          T0.fldTimesDelivered,
        '                          T0.fldECIDescription,
        '                          T0.fldRemarks,
        '                          T0.fldLCSID,
        '                          T0.fldCSVFileName,
        '                          '' AS fldDateUploadedToFSIB,
        '                          T0.fldCustCode,
        '                          'Regular' AS fldItemType,
        '                          T0.fldEmpAdded,
        '                          T0.fldDateAdded,
        '                          T1.fldFeapPartNo AS fldFeapPartNumber,
        '                          T1.fldPartname,
        '                          T1.fldModelCode AS fldCode,    
        '                          (SELECT fldPrice FROM tblFASPriceList WHERE fldCustomerPartNo = T0.fldCustomerPartNumber AND fldCustomerCode = (SELECT fldCode FROM tblCustomer WHERE fldID = T2.fldCustomerID LIMIT 1) ORDER BY fldEffectivityDate DESC LIMIT 1) AS fldUnitPrice,
        '                          (SELECT fldCurrency FROM tblFASPriceList WHERE fldCustomerPartNo = T0.fldCustomerPartNumber AND fldCustomerCode = (SELECT fldCode FROM tblCustomer WHERE fldID = T2.fldCustomerID LIMIT 1) ORDER BY fldEffectivityDate DESC LIMIT 1) AS fldCurrencyUnit,
        '                          IF((SELECT fldQtyPerBox FROM tblBox WHERE fldID = T0.fldQtyPerBoxID LIMIT 1) IS NOT NULL, (SELECT fldQtyPerBox FROM tblBox WHERE fldID = T0.fldQtyPerBoxID LIMIT 1), T0.fldQty / T0.fldNoOfBox) AS fldQtyPerBox,
        '                          (T0.fldL * T0.fldW * T0.fldH) / 1000000 AS fldCubicMeter,
        '                          (SELECT fldType FROM tblPallet WHERE fldID = T0.fldPalletID) AS fldPalletType,
        '                          (SELECT fldType FROM tblContainer WHERE fldID = T0.fldContainerID) AS fldContainerType
        '                          FROM 
        '                          tblItemPL T0 
        '                          LEFT JOIN tblMasterList T1 ON T0.fldCustomerPartNumber = T1.fldCustomerPartNo
        '                          LEFT JOIN tblHeaderPL T2 ON T0.fldHeaderID = T2.fldId
        '                          WHERE T0.fldHeaderID = " & plID & " GROUP BY T0.fldId
        '                          )

        '                          UNION ALL

        '                          (
        '                          SELECT
        '                          T0.fldId,
        '                          0 AS fldItemID,
        '                          '' AS fldPONumber,
        '                          T0.fldDescription,
        '                          T0.fldCustomerPartNumber,
        '                          T0.fldNetWeight,
        '                          T0.fldGrossWeight,
        '                          0 AS fldLength,
        '                          0 AS fldWidth,
        '                          0 AS fldHeight,
        '                          T0.fldNoOfBox,
        '                          '' AS fldLotNumber,
        '                          T0.fldPalletNumber,
        '                          T0.fldPalletNumberYear,
        '                          (T0.fldNoOfBox * T0.fldQtyPerBox) AS fldQty,
        '                          T0.fldUOM,
        '                          0 AS fldContainerPalletNumber,
        '                          '' AS fldECINumber,
        '                          '' AS fldTimesDelivered,
        '                          '' AS fldECIDescription,
        '                          '' AS fldRemarks,
        '                          '' AS fldLCSID,
        '                          '' AS fldCSVFileName,
        '                          '' AS fldDateUploadedToFSIB,
        '                          '' AS fldCustCode,
        '                          'NCV' AS fldItemType,
        '                          T0.fldEmpAdded,
        '                          T0.fldDateAdded,
        '                          T0.fldFeapPartNumber,
        '                          T0.fldPartname,
        '                          '' AS fldCode,    
        '                          T0.fldUnitPrice,
        '                          '' AS fldCurrencyUnit,
        '                          T0.fldQtyPerBox,
        '                          0 AS fldCubicMeter,
        '                          '' AS fldPalletType,
        '                          '' AS fldContainerType
        '                          FROM
        '                          tblNCV T0
        '                          WHERE
        '                          T0.fldHeaderID = " & plID & "
        '                          )

        '                          UNION ALL

        '                          (
        '                          SELECT
        '                          T0.fldId,
        '                          0 AS fldItemID,
        '                          '' AS fldPONumber,
        '                          T0.fldDescription,
        '                          '' AS fldCustomerPartNumber,
        '                          T0.fldNetWeight,
        '                          T0.fldGrossWeight,
        '                          0 AS fldLength,
        '                          0 AS fldWidth,
        '                          0 AS fldHeight,
        '                          T0.fldNoOfBox,
        '                          '' AS fldLotNumber,
        '                          T0.fldPalletNumber,
        '                          T0.fldPalletNumberYear,
        '                          (T0.fldNoOfBox * T0.fldQtyPerBox) AS fldQty,
        '                          T0.fldUOM,
        '                          0 AS fldContainerPalletNumber,
        '                          '' AS fldECINumber,
        '                          '' AS fldTimesDelivered,
        '                          '' AS fldECIDescription,
        '                          '' AS fldRemarks,
        '                          '' AS fldLCSID,
        '                          '' AS fldCSVFileName,
        '                          '' AS fldDateUploadedToFSIB,
        '                          '' AS fldCustCode,
        '                          'Others' AS fldItemType,
        '                          T0.fldEmpAdded,
        '                          T0.fldDateAdded,
        '                          '' AS fldFeapPartNumber,
        '                          '' AS fldPartname,
        '                          '' AS fldCode,    
        '                          0 AS fldUnitPrice,
        '                          '' AS fldCurrencyUnit,
        '                          0 AS fldQtyPerBox,
        '                          0 AS fldCubicMeter,
        '                          '' AS fldPalletType,
        '                          '' AS fldContainerType
        '                          FROM
        '                          tblOthersPL T0
        '                          WHERE T0.fldHeaderID = " & plID & "
        '                          )

        '                          UNION ALL

        '                          (
        '                          SELECT
        '                          T0.fldId,
        '                          0 AS fldItemID,
        '                          T0.fldPONumber,
        '                          T0.fldDescription,
        '                          T0.fldCustomerPartNumber,
        '                          T0.fldNetWeight,
        '                          T0.fldGrossWeight,
        '                          0 AS fldLength,
        '                          0 AS fldWidth,
        '                          0 AS fldHeight,
        '                          T0.fldNoOfBox,
        '                          '' AS fldLotNumber,
        '                          T0.fldPalletNumber,
        '                          T0.fldPalletNumberYear,
        '                          (T0.fldNoOfBox * T0.fldQtyPerBox) AS fldQty,
        '                          T0.fldUOM,
        '                          0 AS fldContainerPalletNumber,
        '                          '' AS fldECINumber,
        '                          '' AS fldTimesDelivered,
        '                          '' AS fldECIDescription,
        '                          '' AS fldRemarks,
        '                          '' AS fldLCSID,
        '                          '' AS fldCSVFileName,
        '                          '' AS fldDateUploadedToFSIB,
        '                          '' AS fldCustCode,
        '                          'TPO' AS fldItemType,
        '                          T0.fldEmpAdded,
        '                          T0.fldDateAdded,
        '                          T0.fldFeapPartNumber,
        '                          T0.fldPartname,
        '                          '' AS fldCode,    
        '                          (SELECT fldUnitPrice FROM tblItemTPO WHERE fldID = T0.fldItemID LIMIT 1) AS fldUnitPrice,
        '                          T1.fldTACCurrency AS fldCurrencyUnit,
        '                          T0.fldQtyPerBox,
        '                          0 AS fldCubicMeter,
        '                          '' AS fldPalletType,
        '                          '' AS fldContainerType
        '                          FROM
        '                          tblTPOPL T0
        '                          LEFT JOIN tblHeaderTPO T1 ON T0.fldHeaderID = T1.fldId
        '                          WHERE T0.fldHeaderID = " & plID & "
        '                          )

        '                          ")

        'Dim dtFinal As DataTable

        'If filterCurrency Then

        '    Dim result = (From T0 In tblItemPL.AsEnumerable()
        '                  Where T0.Field(Of String)("fldCurrencyUnit") = currency
        '                  Select New With
        '                  {
        '                    .fldID = T0("fldID"),
        '                    .fldItemID = T0("fldItemID"),
        '                    .fldPONumber = T0("fldPONumber"),
        '                    .fldDescription = T0("fldDescription"),
        '                    .fldCustomerPartNumber = T0("fldCustomerPartNumber"),
        '                    .fldFeapPartNumber = T0("fldFeapPartNumber"),
        '                    .fldPartName = T0("fldPartName"),
        '                    .fldCode = T0("fldCode"),
        '                    .fldUnitPrice = T0("fldUnitPrice"),
        '                    .fldCurrencyUnit = T0("fldCurrencyUnit"),
        '                    .fldQtyPerBox = T0("fldQtyPerBox"),
        '                    .fldNetWeight = T0("fldNetWeight"),
        '                    .fldGrossWeight = T0("fldGrossWeight"),
        '                    .fldCubicMeter = T0("fldCubicMeter"),
        '                    .fldLength = T0("fldLength"),
        '                    .fldWidth = T0("fldWidth"),
        '                    .fldHeight = T0("fldHeight"),
        '                    .fldNoOfBox = T0("fldNoOfBox"),
        '                    .fldLotNumber = T0("fldLotNumber"),
        '                    .fldPalletNumber = T0("fldPalletNumber"),
        '                    .fldPalletNumberYear = T0("fldPalletNumberYear"),
        '                    .fldPalletType = T0("fldPalletType"),
        '                    .fldContainerType = T0("fldContainerType"),
        '                    .fldQty = T0("fldQty"),
        '                    .fldUOM = T0("fldUOM"),
        '                    .fldContainerPalletNumber = T0("fldContainerPalletNumber"),
        '                    .fldECINumber = T0("fldECINumber"),
        '                    .fldTimesDelivered = T0("fldTimesDelivered"),
        '                    .fldECIDescription = T0("fldECIDescription"),
        '                    .fldRemarks = T0("fldRemarks"),
        '                    .fldLCSID = T0("fldLCSID"),
        '                    .fldCSVFileName = T0("fldCSVFileName"),
        '                    .fldDateUploadedToFSIB = T0("fldDateUploadedToFSIB"),
        '                    .fldCustCode = T0("fldCustCode"),
        '                    .fldItemType = T0("fldItemType"),
        '                    .fldEmpAdded = T0("fldEmpAdded"),
        '                    .fldDateAdded = T0("fldDateAdded"),
        '                    .fldPartNo = getItemCode(Convert.ToString(.fldCustomerPartNumber), customerName),
        '                    .fldUnitPriceNew = getUnitPrice(Convert.ToString(.fldCustomerPartNumber))
        '                  }).ToList

        '    dtFinal = Slipknot.convertToDatatable(result)

        'Else

        '    Dim result = (From T0 In tblItemPL.AsEnumerable()
        '                  Select New With
        '                  {
        '                    .fldID = T0("fldID"),
        '                    .fldItemID = T0("fldItemID"),
        '                    .fldPONumber = T0("fldPONumber"),
        '                    .fldDescription = T0("fldDescription"),
        '                    .fldCustomerPartNumber = T0("fldCustomerPartNumber"),
        '                    .fldFeapPartNumber = T0("fldFeapPartNumber"),
        '                    .fldPartName = T0("fldPartName"),
        '                    .fldCode = T0("fldCode"),
        '                    .fldUnitPrice = T0("fldUnitPrice"),
        '                    .fldCurrencyUnit = T0("fldCurrencyUnit"),
        '                    .fldQtyPerBox = T0("fldQtyPerBox"),
        '                    .fldNetWeight = T0("fldNetWeight"),
        '                    .fldGrossWeight = T0("fldGrossWeight"),
        '                    .fldCubicMeter = T0("fldCubicMeter"),
        '                    .fldLength = T0("fldLength"),
        '                    .fldWidth = T0("fldWidth"),
        '                    .fldHeight = T0("fldHeight"),
        '                    .fldNoOfBox = T0("fldNoOfBox"),
        '                    .fldLotNumber = T0("fldLotNumber"),
        '                    .fldPalletNumber = T0("fldPalletNumber"),
        '                    .fldPalletNumberYear = T0("fldPalletNumberYear"),
        '                    .fldPalletType = T0("fldPalletType"),
        '                    .fldContainerType = T0("fldContainerType"),
        '                    .fldQty = T0("fldQty"),
        '                    .fldUOM = T0("fldUOM"),
        '                    .fldContainerPalletNumber = T0("fldContainerPalletNumber"),
        '                    .fldECINumber = T0("fldECINumber"),
        '                    .fldTimesDelivered = T0("fldTimesDelivered"),
        '                    .fldECIDescription = T0("fldECIDescription"),
        '                    .fldRemarks = T0("fldRemarks"),
        '                    .fldLCSID = T0("fldLCSID"),
        '                    .fldCSVFileName = T0("fldCSVFileName"),
        '                    .fldDateUploadedToFSIB = T0("fldDateUploadedToFSIB"),
        '                    .fldCustCode = T0("fldCustCode"),
        '                    .fldItemType = T0("fldItemType"),
        '                    .fldEmpAdded = T0("fldEmpAdded"),
        '                    .fldDateAdded = T0("fldDateAdded"),
        '                    .fldPartNo = getItemCode(Convert.ToString(.fldCustomerPartNumber), customerName),
        '                    .fldUnitPriceNew = getUnitPrice(Convert.ToString(.fldCustomerPartNumber))
        '                  }).ToList

        '    dtFinal = Slipknot.convertToDatatable(result)

        'End If

        'Return dtFinal

        '//

        'Dim tblHeaderPL As DataTable
        'Dim tblItemPL As DataTable

        'Dim tblFEAPPartNumbers As DataTable
        'Dim tblMasterList As DataTable
        'Dim tblCustomerList As DataTable
        'Dim tblCustomer As DataTable

        'Dim tblBox As DataTable
        'Dim tblModel As DataTable
        'Dim tblPallet As DataTable
        'Dim tblContainer As DataTable
        'Dim tblFASPriceList As DataTable

        'Dim tblNCV As DataTable
        'Dim tblOthersPL As DataTable

        'Dim tblTPOPL As DataTable
        'Dim tblItemTPO As DataTable
        'Dim tblHeaderTPO As DataTable

        'Dim tblSettings As DataTable

        'tblHeaderPL = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblHeaderPL")
        'tblItemPL = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblItemPL WHERE fldHeaderID = " & plID)

        'tblFEAPPartNumbers = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblFEAPPartNumbers")
        'tblMasterList = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblMasterList")
        'tblCustomerList = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblCustomerList")
        'tblCustomer = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblCustomer")

        'tblBox = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblBox")
        'tblModel = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblModel")
        'tblPallet = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblPallet")
        'tblContainer = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblContainer")
        'tblFASPriceList = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblFASPriceList")

        'tblNCV = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblNCV")
        'tblOthersPL = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblOthersPL")

        'tblTPOPL = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblTPOPL")
        'tblItemTPO = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblItemTPO")
        'tblHeaderTPO = Slipknot.dbSelectLCS_Sql("SELECT * FROM tblHeaderTPO")

        'tblSettings = Slipknot.dbSelectLCS_Sql("SELECT fldContainerComputation FROM tblSettings LIMIT 1")

        'Dim dtItemForCosting = (
        '    From T0 In tblFASPriceList.AsEnumerable
        '    Where T0.Field(Of DateTime)("fldEffectivityDate") <= Now()
        '    Order By
        '        T0.Field(Of String)("fldCustomerPartNo"),
        '        T0.Field(Of DateTime)("fldEffectivityDate") Descending
        '    Select T0
        ').ToList()

        'Dim dtItemForCostingGrp = (
        '    From T0 In dtItemForCosting
        '    Group By Keys = New With
        '        {
        '            Key .fldCustomerPartNo = T0.Field(Of String)("fldCustomerPartNo"),
        '            Key .fldCustomerCode = T0.Field(Of String)("fldCustomerCode"),
        '            Key .fldCurrency = T0.Field(Of String)("fldCurrency")
        '        } Into Group
        '    Select New With
        '        {
        '            Key Keys.fldCustomerCode,
        '            Key .fldCustomerPartNumber = Keys.fldCustomerPartNo,
        '            Key .fldUnitPrice = Group.FirstOrDefault.Field(Of Decimal)("fldPrice"),
        '            Key .fldCurrencyUnit = Keys.fldCurrency,
        '            Key .fldDate = Group.FirstOrDefault.Field(Of DateTime)("fldEffectivityDate"),
        '            Key .fldEmpAdded = Group.FirstOrDefault.Field(Of String)("fldAddedBy"),
        '            Key .fldDateAdded = Group.FirstOrDefault.Field(Of DateTime)("fldDateAdded")
        '        }
        ').ToList()

        'Dim dtItemForCosting2 = (
        '    From T0 In tblFEAPPartNumbers.AsEnumerable
        '    Group Join T1 In tblMasterList.AsEnumerable
        '        On T0.Field(Of Int64)("fldParentId") Equals T1.Field(Of Int64)("fldId")
        '        Into gT1 = Group
        '    From T1 In gT1.DefaultIfEmpty
        '    Group Join T2 In tblCustomerList.AsEnumerable
        '        On T1?.Field(Of String)("fldCustomerName") Equals T2.Field(Of String)("fldCode")
        '        Into gT2 = Group
        '    From T2 In gT2.DefaultIfEmpty
        '    Group Join T3 In tblCustomer.AsEnumerable
        '        On T3.Field(Of Integer)("fldID") Equals Convert.ToInt32(IIf(T2?.Field(Of Integer)("fldCardCode") IsNot Nothing, T2?.Field(Of Integer)("fldCardCode"), 0))
        '        Into gT3 = Group
        '    From T3 In gT3.DefaultIfEmpty
        '    Group Join T4 In dtItemForCostingGrp
        '        On T1?.Field(Of String)("fldCustomerPartNo") Equals T4.fldCustomerPartNumber And
        '            T3?.Field(Of String)("fldCode") Equals T4.fldCustomerCode
        '        Into gT4 = Group
        '    From T4 In gT4.DefaultIfEmpty
        '    Order By T4?.fldDateAdded Descending
        '    Select New With
        '        {
        '            Key .fldID = T0.Field(Of Int64)("fldId"),
        '            Key .fldCustomerID = Convert.ToInt32(IIf(T3?.Field(Of Integer)("fldID") IsNot Nothing, T3?.Field(Of Integer)("fldID"), 0)),
        '            Key .fldCustomerPartNumber = T1?.Field(Of String)("fldCustomerPartNo"),
        '            Key .fldFeapPartNumber = T1?.Field(Of String)("fldFEAPPartNo"),
        '            Key .fldPartName = T1?.Field(Of String)("fldPartname"),
        '            Key .fldUnitPrice = Convert.ToDecimal(IIf(T4?.fldUnitPrice IsNot Nothing, T4?.fldUnitPrice, 0)),
        '            Key T4?.fldCurrencyUnit,
        '            Key T4?.fldEmpAdded,
        '            Key T4?.fldDateAdded
        '        }
        ').ToList()

        'Dim dtItemMaster = (
        '    From T0 In dtItemForCosting2
        '    Group By Keys = New With
        '        {
        '            Key T0.fldCustomerPartNumber,
        '            Key T0.fldCustomerID,
        '            Key T0.fldCurrencyUnit
        '        } Into Group
        '    Select New With
        '        {
        '            Key Group.FirstOrDefault.fldID,
        '            Key Keys.fldCustomerID,
        '            Key Keys.fldCustomerPartNumber,
        '            Key Group.FirstOrDefault.fldFeapPartNumber,
        '            Key Group.FirstOrDefault.fldPartName,
        '            Key Group.FirstOrDefault.fldUnitPrice,
        '            Key Keys.fldCurrencyUnit,
        '            Key Group.FirstOrDefault.fldEmpAdded,
        '            Key Group.FirstOrDefault.fldDateAdded
        '        }
        ').ToList()

        'Dim dtItemPL = (
        '    From T0 In tblHeaderPL.AsEnumerable
        '    Join T1 In tblItemPL.AsEnumerable
        '        On T0.Field(Of Integer)("fldID") Equals T1.Field(Of Integer)("fldHeaderID")
        '    Join T2 In dtItemMaster
        '        On T1.Field(Of String)("fldCustomerPartNumber") Equals T2.fldCustomerPartNumber And
        '            T0.Field(Of Integer)("fldCustomerID") Equals T2.fldCustomerID
        '    Group Join T3 In tblBox.AsEnumerable
        '        On IIf(T1 IsNot Nothing, T1.Field(Of Integer)("fldQtyPerBoxID"), 0) Equals T3.Field(Of Integer)("fldID")
        '        Into gT3 = Group
        '    From T3 In gT3.DefaultIfEmpty
        '    Group Join T4 In tblModel.AsEnumerable
        '        On T2?.fldCustomerPartNumber Equals T4.Field(Of String)("fldCustomerPartNumber") And
        '            IIf(T2 IsNot Nothing, T2.fldCustomerID, 0) Equals T4.Field(Of Integer)("fldCustomerID")
        '        Into gT4 = Group
        '    From T4 In gT4.DefaultIfEmpty
        '    Group Join T5 In tblPallet.AsEnumerable
        '        On IIf(T1 IsNot Nothing, T1.Field(Of Integer)("fldPalletID"), 0) Equals T5.Field(Of Integer)("fldID")
        '        Into gT5 = Group
        '    From T5 In gT5.DefaultIfEmpty
        '    Group Join T6 In tblContainer.AsEnumerable
        '        On IIf(T1 IsNot Nothing, T1.Field(Of Integer)("fldContainerID"), 0) Equals T6.Field(Of Integer)("fldID")
        '        Into gT6 = Group
        '    From T6 In gT6.DefaultIfEmpty
        '    Where T0.Field(Of Integer)("fldID") = plID
        '    Order By IIf(T1 IsNot Nothing, T1.Field(Of Integer)("fldPalletNumberYear"), 0),
        '        IIf(T1 IsNot Nothing, T1.Field(Of Integer)("fldPalletNumber"), 0),
        '        T1?.Field(Of String)("fldLotNumber")
        '    Select New With
        '        {
        '            Key .fldID = Convert.ToInt32(IIf(T1 IsNot Nothing, T1.Field(Of Integer)("fldID"), 0)),
        '            Key .fldItemID = Convert.ToInt32(IIf(T1 IsNot Nothing, T1.Field(Of Integer)("fldID"), 0)),
        '            Key .fldPONumber = T1?.Field(Of String)("fldPONumber"),
        '            Key .fldDescription = T4?.Field(Of String)("fldDescription"),
        '            Key T2?.fldCustomerPartNumber,
        '            Key T2?.fldFeapPartNumber,
        '            Key .fldPartName = T4?.Field(Of String)("fldName"),
        '            Key .fldCode = T4?.Field(Of String)("fldCode"),
        '            Key .fldUnitPrice = Convert.ToDecimal(IIf(T2 IsNot Nothing, T2.fldUnitPrice, 0)),
        '            Key T2?.fldCurrencyUnit,
        '            Key .fldQtyPerBox = Convert.ToInt32(
        '                    Math.Round(
        '                        IIf(
        '                            T3 IsNot Nothing,
        '                            T3?.Field(Of Int32)("fldQtyPerBox"),
        '                            IIf(T1 IsNot Nothing, T1.Field(Of Int32)("fldQty"), 0) / IIf(T1 IsNot Nothing, T1.Field(Of Int32)("fldNoOfBox"), 0)
        '                        )
        '                    )
        '                ),
        '            Key .fldNetWeight = Convert.ToDecimal(IIf(T1 IsNot Nothing, T1.Field(Of Decimal)("fldNetWeight"), 0)),
        '            Key .fldGrossWeight = Convert.ToDecimal(IIf(T1 IsNot Nothing, T1.Field(Of Decimal)("fldGrossWeight"), 0)),
        '            Key .fldCubicMeter = Convert.ToDouble(
        '                    (
        '                        Convert.ToDouble(IIf(T1 IsNot Nothing, T1.Field(Of Double)("fldL"), 0)) *
        '                        Convert.ToDouble(IIf(T1 IsNot Nothing, T1.Field(Of Double)("fldW"), 0)) *
        '                        Convert.ToDouble(IIf(T1 IsNot Nothing, T1.Field(Of Double)("fldH"), 0))
        '                    ) / 1000000
        '                ),
        '            Key .fldLength = Convert.ToDouble(IIf(T1 IsNot Nothing, T1.Field(Of Double)("fldL"), 0)),
        '            Key .fldWidth = Convert.ToDouble(IIf(T1 IsNot Nothing, T1.Field(Of Double)("fldW"), 0)),
        '            Key .fldHeight = Convert.ToDouble(IIf(T1 IsNot Nothing, T1.Field(Of Double)("fldH"), 0)),
        '            Key .fldNoOfBox = Convert.ToInt32(IIf(T1 IsNot Nothing, T1.Field(Of Int32)("fldNoOfBox"), 0)),
        '            Key .fldLotNumber = T1?.Field(Of String)("fldLotNumber"),
        '            Key .fldPalletNumber = Convert.ToInt32(IIf(T1 IsNot Nothing, T1.Field(Of Int32)("fldPalletNumber"), 0)),
        '            Key .fldPalletNumberYear = Convert.ToInt32(IIf(T1 IsNot Nothing, T1.Field(Of Int32)("fldPalletNumberYear"), 0)),
        '            Key .fldPalletType = T5?.Field(Of String)("fldType"),
        '            Key .fldContainerType = T6?.Field(Of String)("fldType"),
        '            Key .fldQty = Convert.ToInt32(IIf(T1 IsNot Nothing, T1.Field(Of Int32)("fldQty"), 0)),
        '            Key .fldUOM = T1?.Field(Of String)("fldUOM"),
        '            Key .fldContainerPalletNumber = Convert.ToInt32(IIf(T1 IsNot Nothing, T1.Field(Of Int32)("fldContainerPalletNumber"), 0)),
        '            Key .fldECINumber = T1?.Field(Of String)("fldECINumber"),
        '            Key .fldTimesDelivered = T1?.Field(Of String)("fldTimesDelivered"),
        '            Key .fldECIDescription = T1?.Field(Of String)("fldECIDescription"),
        '            Key .fldRemarks = T1?.Field(Of String)("fldRemarks"),
        '            Key .fldLCSID = T1?.Field(Of String)("fldLCSID"),
        '            Key .fldCSVFileName = T1?.Field(Of String)("fldCSVFileName"),
        '            Key .fldDateUploadedToFSIB = String.Empty,
        '            Key .fldCustCode = T1?.Field(Of String)("fldCustCode"),
        '            Key .fldItemType = "Regular",
        '            Key .fldEmpAdded = T1?.Field(Of String)("fldEmpAdded"),
        '            Key .fldDateAdded = Convert.ToDateTime(IIf(T1 IsNot Nothing, T1.Field(Of DateTime)("fldDateAdded"), New Date(1, 1, 1))),
        '                .fldModelName = getModel(Convert.ToString(.fldCustomerPartNumber)),
        '                .fldPartNo = getItemCode(Convert.ToString(.fldCustomerPartNumber), customerName),
        '                .fldPartNameNew = getPartname(Convert.ToString(.fldCustomerPartNumber), customerName),
        '                .fldUnitPriceNew = getUnitPrice(Convert.ToString(.fldCustomerPartNumber))
        '        }
        '    ).ToList()

        'Dim dtNCV = (
        '    From T0 In tblNCV.AsEnumerable
        '    Where T0.Field(Of Integer)("fldHeaderID") = plID
        '    Select New With
        '        {
        '            Key .fldID = T0.Field(Of Integer)("fldID"),
        '            Key .fldItemID = Convert.ToInt32(0),
        '            Key .fldPONumber = String.Empty,
        '            Key .fldDescription = T0.Field(Of String)("fldDescription"),
        '            Key .fldCustomerPartNumber = T0.Field(Of String)("fldCustomerPartNumber"),
        '            Key .fldFeapPartNumber = T0.Field(Of String)("fldFeapPartNumber"),
        '            Key .fldPartName = T0.Field(Of String)("fldPartName"),
        '            Key .fldCode = String.Empty,
        '            Key .fldUnitPrice = T0.Field(Of Decimal)("fldUnitPrice"),
        '            Key .fldCurrencyUnit = String.Empty,
        '            Key .fldQtyPerBox = T0.Field(Of Integer)("fldQtyPerBox"),
        '            Key .fldNetWeight = T0.Field(Of Decimal)("fldNetWeight"),
        '            Key .fldGrossWeight = T0.Field(Of Decimal)("fldGrossWeight"),
        '            Key .fldCubicMeter = Convert.ToDouble(0),
        '            Key .fldLength = Convert.ToDouble(0),
        '            Key .fldWidth = Convert.ToDouble(0),
        '            Key .fldHeight = Convert.ToDouble(0),
        '            Key .fldNoOfBox = T0.Field(Of Integer)("fldNoOfBox"),
        '            Key .fldLotNumber = String.Empty,
        '            Key .fldPalletNumber = T0.Field(Of Integer)("fldPalletNumber"),
        '            Key .fldPalletNumberYear = T0.Field(Of Integer)("fldPalletNumberYear"),
        '            Key .fldPalletType = String.Empty,
        '            Key .fldContainerType = String.Empty,
        '            Key .fldQty = Convert.ToInt32(T0.Field(Of Integer)("fldNoOfBox") * T0.Field(Of Integer)("fldQtyPerBox")),
        '            Key .fldUOM = T0.Field(Of String)("fldUOM"),
        '            Key .fldContainerPalletNumber = Convert.ToInt32(0),
        '            Key .fldECINumber = String.Empty,
        '            Key .fldTimesDelivered = String.Empty,
        '            Key .fldECIDescription = String.Empty,
        '            Key .fldRemarks = String.Empty,
        '            Key .fldLCSID = String.Empty,
        '            Key .fldCSVFileName = String.Empty,
        '            Key .fldDateUploadedToFSIB = String.Empty,
        '            Key .fldCustCode = String.Empty,
        '            Key .fldItemType = "NCV",
        '            Key .fldEmpAdded = T0.Field(Of String)("fldEmpAdded"),
        '            Key .fldDateAdded = T0.Field(Of DateTime)("fldDateAdded"),
        '                .fldModelName = getModel(Convert.ToString(.fldCustomerPartNumber)),
        '                .fldPartNo = getItemCode(Convert.ToString(.fldCustomerPartNumber), customerName),
        '                .fldPartNameNew = getPartname(Convert.ToString(.fldCustomerPartNumber), customerName),
        '                .fldUnitPriceNew = getUnitPrice(Convert.ToString(.fldCustomerPartNumber))
        '        }
        ').ToList()

        'Dim dtOthersPL = (
        '    From T0 In tblOthersPL.AsEnumerable
        '    Where T0.Field(Of Integer)("fldHeaderID") = plID
        '    Select New With
        '        {
        '            Key .fldID = T0.Field(Of Integer)("fldID"),
        '            Key .fldItemID = Convert.ToInt32(0),
        '            Key .fldPONumber = String.Empty,
        '            Key .fldDescription = T0.Field(Of String)("fldDescription"),
        '            Key .fldCustomerPartNumber = String.Empty,
        '            Key .fldFeapPartNumber = String.Empty,
        '            Key .fldPartName = String.Empty,
        '            Key .fldCode = String.Empty,
        '            Key .fldUnitPrice = Convert.ToDecimal(0),
        '            Key .fldCurrencyUnit = String.Empty,
        '            Key .fldQtyPerBox = Convert.ToInt32(0),
        '            Key .fldNetWeight = T0.Field(Of Decimal)("fldNetWeight"),
        '            Key .fldGrossWeight = T0.Field(Of Decimal)("fldGrossWeight"),
        '            Key .fldCubicMeter = Convert.ToDouble(0),
        '            Key .fldLength = Convert.ToDouble(0),
        '            Key .fldWidth = Convert.ToDouble(0),
        '            Key .fldHeight = Convert.ToDouble(0),
        '            Key .fldNoOfBox = T0.Field(Of Integer)("fldNoOfBox"),
        '            Key .fldLotNumber = String.Empty,
        '            Key .fldPalletNumber = T0.Field(Of Integer)("fldPalletNumber"),
        '            Key .fldPalletNumberYear = T0.Field(Of Integer)("fldPalletNumberYear"),
        '            Key .fldPalletType = String.Empty,
        '            Key .fldContainerType = String.Empty,
        '            Key .fldQty = Convert.ToInt32(0),
        '            Key .fldUOM = T0.Field(Of String)("fldUOM"),
        '            Key .fldContainerPalletNumber = Convert.ToInt32(0),
        '            Key .fldECINumber = String.Empty,
        '            Key .fldTimesDelivered = String.Empty,
        '            Key .fldECIDescription = String.Empty,
        '            Key .fldRemarks = String.Empty,
        '            Key .fldLCSID = String.Empty,
        '            Key .fldCSVFileName = String.Empty,
        '            Key .fldDateUploadedToFSIB = String.Empty,
        '            Key .fldCustCode = String.Empty,
        '            Key .fldItemType = "Others",
        '            Key .fldEmpAdded = T0.Field(Of String)("fldEmpAdded"),
        '            Key .fldDateAdded = T0.Field(Of DateTime)("fldDateAdded"),
        '                .fldModelName = getModel(Convert.ToString(.fldCustomerPartNumber)),
        '                .fldPartNo = getItemCode(Convert.ToString(.fldCustomerPartNumber), customerName),
        '                .fldPartNameNew = getPartname(Convert.ToString(.fldCustomerPartNumber), customerName),
        '                .fldUnitPriceNew = getUnitPrice(Convert.ToString(.fldCustomerPartNumber))
        '        }
        ').ToList()

        'Dim dtTPOPL = (
        '    From T0 In tblTPOPL.AsEnumerable
        '    Group Join T1 In tblItemTPO.AsEnumerable
        '        On T0.Field(Of Integer)("fldItemID") Equals T1.Field(Of Integer)("fldID")
        '        Into gT1 = Group
        '    From T1 In gT1.DefaultIfEmpty
        '    Group Join T2 In tblHeaderTPO.AsEnumerable
        '        On T1?.Field(Of Integer)("fldHeaderID") Equals T2.Field(Of Integer)("fldID")
        '        Into gT2 = Group
        '    From T2 In gT2.DefaultIfEmpty
        '    Where T0.Field(Of Integer)("fldHeaderID") = plID
        '    Select New With
        '        {
        '            Key .fldID = T0.Field(Of Integer)("fldID"),
        '            Key .fldItemID = Convert.ToInt32(T0.Field(Of Integer)("fldItemID")),
        '            Key .fldPONumber = T0.Field(Of String)("fldPONumber"),
        '            Key .fldDescription = T0.Field(Of String)("fldDescription"),
        '            Key .fldCustomerPartNumber = T0.Field(Of String)("fldCustomerPartNumber"),
        '            Key .fldFeapPartNumber = T0.Field(Of String)("fldFeapPartNumber"),
        '            Key .fldPartName = T0.Field(Of String)("fldPartName"),
        '            Key .fldCode = String.Empty,
        '            Key .fldUnitPrice = Convert.ToDecimal(IIf(T1?.Field(Of Decimal)("fldUnitPrice") IsNot Nothing, T1?.Field(Of Decimal)("fldUnitPrice"), 0)),
        '            Key .fldCurrencyUnit = T2?.Field(Of String)("fldTACCurrency"),
        '            Key .fldQtyPerBox = T0.Field(Of Integer)("fldQtyPerBox"),
        '            Key .fldNetWeight = T0.Field(Of Decimal)("fldNetWeight"),
        '            Key .fldGrossWeight = T0.Field(Of Decimal)("fldGrossWeight"),
        '            Key .fldCubicMeter = Convert.ToDouble(0),
        '            Key .fldLength = Convert.ToDouble(0),
        '            Key .fldWidth = Convert.ToDouble(0),
        '            Key .fldHeight = Convert.ToDouble(0),
        '            Key .fldNoOfBox = T0.Field(Of Integer)("fldNoOfBox"),
        '            Key .fldLotNumber = String.Empty,
        '            Key .fldPalletNumber = T0.Field(Of Integer)("fldPalletNumber"),
        '            Key .fldPalletNumberYear = T0.Field(Of Integer)("fldPalletNumberYear"),
        '            Key .fldPalletType = String.Empty,
        '            Key .fldContainerType = String.Empty,
        '            Key .fldQty = Convert.ToInt32(T0.Field(Of Integer)("fldNoOfBox") * T0.Field(Of Integer)("fldQtyPerBox")),
        '            Key .fldUOM = T0.Field(Of String)("fldUOM"),
        '            Key .fldContainerPalletNumber = Convert.ToInt32(0),
        '            Key .fldECINumber = String.Empty,
        '            Key .fldTimesDelivered = String.Empty,
        '            Key .fldECIDescription = String.Empty,
        '            Key .fldRemarks = String.Empty,
        '            Key .fldLCSID = String.Empty,
        '            Key .fldCSVFileName = String.Empty,
        '            Key .fldDateUploadedToFSIB = String.Empty,
        '            Key .fldCustCode = String.Empty,
        '            Key .fldItemType = "TPO",
        '            Key .fldEmpAdded = T0.Field(Of String)("fldEmpAdded"),
        '            Key .fldDateAdded = T0.Field(Of DateTime)("fldDateAdded"),
        '                .fldModelName = getModel(Convert.ToString(.fldCustomerPartNumber)),
        '                .fldPartNo = getItemCode(Convert.ToString(.fldCustomerPartNumber), customerName),
        '                .fldPartNameNew = getPartname(Convert.ToString(.fldCustomerPartNumber), customerName),
        '                .fldUnitPriceNew = getUnitPrice(Convert.ToString(.fldCustomerPartNumber))
        '        }
        ').ToList()

        'Dim dtItemPLByHeader = dtItemPL.Union(dtNCV).Union(dtOthersPL).Union(dtTPOPL).ToList

        'Dim dt As DataTable = Slipknot.convertToDatatable(dtItemPLByHeader)

        'Dim r

        'If filterCurrency Then

        '    r = (From T0 In dt.AsEnumerable
        '         Where T0.Field(Of String)("fldCurrencyUnit") = currency
        '         Select New With
        '            {
        '                .fldID = T0("fldID"),
        '                .fldPONumber = T0("fldPONumber"),
        '                .fldDescription = T0("fldDescription"),
        '                .fldCustomerPartNumber = T0("fldCustomerPartNumber"),
        '                .fldFeapPartNumber = T0("fldFeapPartNumber"),
        '                .fldPartName = T0("fldPartName"),
        '                .fldCode = T0("fldCode"),
        '                .fldUnitPrice = T0("fldUnitPrice"),
        '                .fldCurrencyUnit = T0("fldCurrencyUnit"),
        '                .fldQtyPerBox = T0("fldQtyPerBox"),
        '                .fldNetWeight = T0("fldNetWeight"),
        '                .fldGrossWeight = T0("fldGrossWeight"),
        '                .fldCubicMeter = T0("fldCubicMeter"),
        '                .fldLength = T0("fldLength"),
        '                .fldWidth = T0("fldWidth"),
        '                .fldHeight = T0("fldHeight"),
        '                .fldNoOfBox = T0("fldNoOfBox"),
        '                .fldLotNumber = T0("fldLotNumber"),
        '                .fldPalletNumber = T0("fldPalletNumber"),
        '                .fldPalletNumberYear = T0("fldPalletNumberYear"),
        '                .fldPalletType = T0("fldPalletType"),
        '                .fldContainerType = T0("fldContainerType"),
        '                .fldQty = T0("fldQty"),
        '                .fldUOM = T0("fldUOM"),
        '                .fldContainerPalletNumber = T0("fldContainerPalletNumber"),
        '                .fldECINumber = T0("fldECINumber"),
        '                .fldTimesDelivered = T0("fldTimesDelivered"),
        '                .fldECIDescription = T0("fldECIDescription"),
        '                .fldRemarks = T0("fldRemarks"),
        '                .fldLCSID = T0("fldLCSID"),
        '                .fldCSVFileName = T0("fldCSVFileName"),
        '                .fldDateUploadedToFSIB = T0("fldDateUploadedToFSIB"),
        '                .fldCustCode = T0("fldCustCode"),
        '                .fldItemType = T0("fldItemType"),
        '                .fldEmpAdded = T0("fldEmpAdded"),
        '                .fldDateAdded = T0("fldDateAdded"),
        '                .fldModelName = T0("fldModelName"),
        '                .fldPartNo = T0("fldPartNo"),
        '                .fldPartNameNew = T0("fldPartNameNew"),
        '                .fldUnitPriceNew = T0("fldUnitPriceNew")
        '            }).ToList

        'Else

        '    r = (From T0 In dt.AsEnumerable
        '         Select New With
        '        {
        '            .fldID = T0("fldID"),
        '            .fldPONumber = T0("fldPONumber"),
        '            .fldDescription = T0("fldDescription"),
        '            .fldCustomerPartNumber = T0("fldCustomerPartNumber"),
        '            .fldFeapPartNumber = T0("fldFeapPartNumber"),
        '            .fldPartName = T0("fldPartName"),
        '            .fldCode = T0("fldCode"),
        '            .fldUnitPrice = T0("fldUnitPrice"),
        '            .fldCurrencyUnit = T0("fldCurrencyUnit"),
        '            .fldQtyPerBox = T0("fldQtyPerBox"),
        '            .fldNetWeight = T0("fldNetWeight"),
        '            .fldGrossWeight = T0("fldGrossWeight"),
        '            .fldCubicMeter = T0("fldCubicMeter"),
        '            .fldLength = T0("fldLength"),
        '            .fldWidth = T0("fldWidth"),
        '            .fldHeight = T0("fldHeight"),
        '            .fldNoOfBox = T0("fldNoOfBox"),
        '            .fldLotNumber = T0("fldLotNumber"),
        '            .fldPalletNumber = T0("fldPalletNumber"),
        '            .fldPalletNumberYear = T0("fldPalletNumberYear"),
        '            .fldPalletType = T0("fldPalletType"),
        '            .fldContainerType = T0("fldContainerType"),
        '            .fldQty = T0("fldQty"),
        '            .fldUOM = T0("fldUOM"),
        '            .fldContainerPalletNumber = T0("fldContainerPalletNumber"),
        '            .fldECINumber = T0("fldECINumber"),
        '            .fldTimesDelivered = T0("fldTimesDelivered"),
        '            .fldECIDescription = T0("fldECIDescription"),
        '            .fldRemarks = T0("fldRemarks"),
        '            .fldLCSID = T0("fldLCSID"),
        '            .fldCSVFileName = T0("fldCSVFileName"),
        '            .fldDateUploadedToFSIB = T0("fldDateUploadedToFSIB"),
        '            .fldCustCode = T0("fldCustCode"),
        '            .fldItemType = T0("fldItemType"),
        '            .fldEmpAdded = T0("fldEmpAdded"),
        '            .fldDateAdded = T0("fldDateAdded"),
        '            .fldModelName = T0("fldModelName"),
        '            .fldPartNo = T0("fldPartNo"),
        '            .fldPartNameNew = T0("fldPartNameNew"),
        '            .fldUnitPriceNew = T0("fldUnitPriceNew")
        '        }).ToList

        'End If

        'Return Slipknot.convertToDatatable(r)

    End Function

    Shared Function getModel(ByVal customerPartNo As String) As String

        getModel = String.Empty

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldModel FROM tblItemPerModel WHERE fldItemCode = (SELECT fldItemCode FROM tblItemMasterPerCustomer WHERE fldCustomerPartNo = '" & customerPartNo & "' OR fldPartLevel = '" & customerPartNo & "' LIMIT 1)  LIMIT 1")

        If row IsNot Nothing Then
            getModel = Convert.ToString(row.Item("fldModel"))
        End If

        Return getModel

    End Function

    Shared Function getItemCode(ByVal customerPartNo As String, ByVal customerName As String) As String

        getItemCode = String.Empty

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldItemCode FROM tblItemMasterPerCustomer WHERE fldCustomerPartNo = '" & customerPartNo & "' OR fldPartLevel = '" & customerPartNo & "' LIMIT 1 ")

        If row IsNot Nothing Then

            getItemCode = Convert.ToString(row.Item("fldItemCode")) & "-" & customerName

        End If

        Return getItemCode

    End Function

    Shared Function getPartname(ByVal customerPartNo As String, ByVal customerName As String) As String

        getPartname = String.Empty

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT 
                                                       T0.fldItemCode 
                                                       FROM 
                                                       tblItemMasterPerCustomer T0
                                                       LEFT JOIN tblCustomer T1 ON T0.fldCustomerCode = T1.fldCustomerCode
                                                       WHERE 
                                                       (T0.fldCustomerPartNo = '" & customerPartNo & "' 
                                                       OR 
                                                       T0.fldPartLevel = '" & customerPartNo & "')
                                                       AND
                                                       T1.fldCustomerName = '" & customerName & "'
                                                       LIMIT 1 ")

        If row IsNot Nothing Then

            Dim itemCode As String = Convert.ToString(row.Item("fldItemCode"))

            Dim row2 As DataRow = Slipknot.rowSelectManual("SELECT fldPartName FROM tblItemMasterData WHERE fldItemCode = '" & itemCode & "'")

            If row2 IsNot Nothing Then
                getPartname = Convert.ToString(row2.Item("fldPartName"))
            End If

        End If

        Return getPartname
    End Function

    Shared Function getUnitPrice(ByVal customerPartNo As String) As Decimal

        getUnitPrice = 0

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldPrice FROM tblPriceSource WHERE fldCustPartNo = '" & customerPartNo & "'")

        If row IsNot Nothing Then

            getUnitPrice = Convert.ToDecimal(row.Item("fldPrice"))

        End If

        Return getUnitPrice
    End Function

End Class
