Imports System.ComponentModel
Imports System.Runtime.InteropServices.WindowsRuntime
Imports Telerik.Pdf
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export
'Imports Telerik.Windows.Documents.Spreadsheet.Expressions.Functions

Public Class FrmReportGen

    Dim dtItems As DataTable

    Private father As String
    Private fatherPartName As String
    Private subParent As String
    Private model As String
    Private compCode As String
    Private compDescription As String
    Private quantity As Decimal
    Private unit As String
    Private whse As String
    Private latestDemand As Decimal = 0
    Private PriceBudJPY As Decimal = 0
    Private PriceBudUSD As Decimal = 0
    Private PriceBudPHP As Decimal = 0
    Private PriceActJPY As Decimal = 0
    Private PriceActUSD As Decimal = 0
    Private PriceActPHP As Decimal = 0
    Private SAPAvgPrice As Decimal = 0
    Private customer As String
    Private labCost As Decimal = 0
    Private curreny As String
    Private salesPrice As Decimal = 0
    Private packCost As Decimal = 0
    Private shipCost As Decimal = 0
    Private depCost As Decimal = 0
    Private FAScode As String

    Private lineNo As Integer

    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click

        My.Settings.setUSDBudForex = seUSDBudget.Value
        My.Settings.setUSDActForex = seUSDActual.Value
        My.Settings.setPHPBudForex = sePHPBudget.Value
        My.Settings.setPHPActForex = sePHPActual.Value

        My.Settings.setSRCBudget = seSRCBudget.Value
        My.Settings.setSRCActual = seSRCActual.Value
        My.Settings.setBSSBudget = seBSSBudget.Value
        My.Settings.setBSSActual = seBSSActual.Value

        My.Settings.Save()

        KillSwitch.deletePriceRep()
        bwGenerate.RunWorkerAsync()

    End Sub

    Private Sub generateData(ByVal itemCode As String)

        Dim tempTable As New DataTable

        tempTable.Columns.Add("fldParent", GetType(String))
        tempTable.Columns.Add("fldFatherPartName", GetType(String))
        tempTable.Columns.Add("fldSubParent", GetType(String))
        tempTable.Columns.Add("fldModel", GetType(String))
        tempTable.Columns.Add("fldMatType", GetType(String))
        tempTable.Columns.Add("fldCode", GetType(String))
        tempTable.Columns.Add("fldCompDescription", GetType(String))
        tempTable.Columns.Add("fldWhse", GetType(String))
        tempTable.Columns.Add("fldSupplier", GetType(String))
        tempTable.Columns.Add("fldQuantity", GetType(Decimal))
        tempTable.Columns.Add("fldUnit", GetType(String))
        tempTable.Columns.Add("fldLatestDemand", GetType(Decimal))
        tempTable.Columns.Add("fldPriceBudJPY", GetType(Decimal))
        tempTable.Columns.Add("fldPriceBudUSD", GetType(Decimal))
        tempTable.Columns.Add("fldPriceBudPHP", GetType(Decimal))
        tempTable.Columns.Add("fldPriceActJPY", GetType(Decimal))
        tempTable.Columns.Add("fldPriceActUSD", GetType(Decimal))
        tempTable.Columns.Add("fldPriceActPHP", GetType(Decimal))
        tempTable.Columns.Add("fldSAPAvgPrice", GetType(Decimal))
        tempTable.Columns.Add("fldCustomer", GetType(String))
        tempTable.Columns.Add("fldCurrency", GetType(String))
        tempTable.Columns.Add("fldSalesPrice", GetType(Decimal))
        tempTable.Columns.Add("fldPackCost", GetType(Decimal))
        tempTable.Columns.Add("fldShipCost", GetType(Decimal))
        tempTable.Columns.Add("fldDepCost", GetType(Decimal))
        tempTable.Columns.Add("fldFAScode", GetType(String))

        Dim testTable As New DataTable

        testTable.Columns.Add("fldParent", GetType(String))
        testTable.Columns.Add("fldFatherPartName", GetType(String))
        testTable.Columns.Add("fldSubParent", GetType(String))
        testTable.Columns.Add("fldModel", GetType(String))
        testTable.Columns.Add("fldMatType", GetType(String))
        testTable.Columns.Add("fldCode", GetType(String))
        testTable.Columns.Add("fldCompDescription", GetType(String))
        testTable.Columns.Add("fldWhse", GetType(String))
        testTable.Columns.Add("fldSupplier", GetType(String))
        testTable.Columns.Add("fldQuantity", GetType(Decimal))
        testTable.Columns.Add("fldUnit", GetType(String))
        testTable.Columns.Add("fldLatestDemand", GetType(Decimal))
        testTable.Columns.Add("fldPriceBudJPY", GetType(Decimal))
        testTable.Columns.Add("fldPriceBudUSD", GetType(Decimal))
        testTable.Columns.Add("fldPriceBudPHP", GetType(Decimal))
        testTable.Columns.Add("fldPriceActJPY", GetType(Decimal))
        testTable.Columns.Add("fldPriceActUSD", GetType(Decimal))
        testTable.Columns.Add("fldPriceActPHP", GetType(Decimal))
        testTable.Columns.Add("fldSAPAvgPrice", GetType(Decimal))
        testTable.Columns.Add("fldCustomer", GetType(String))
        testTable.Columns.Add("fldCurrency", GetType(String))
        testTable.Columns.Add("fldSalesPrice", GetType(Decimal))
        testTable.Columns.Add("fldPackCost", GetType(Decimal))
        testTable.Columns.Add("fldShipCost", GetType(Decimal))
        testTable.Columns.Add("fldDepCost", GetType(Decimal))
        testTable.Columns.Add("fldFAScode", GetType(String))

        Dim tempTable2 As New DataTable
        tempTable2.Columns.Add("fldParent", GetType(String))
        tempTable2.Columns.Add("fldSubParent", GetType(String))
        tempTable2.Columns.Add("fldCode", GetType(String))
        tempTable2.Columns.Add("fldLabCost", GetType(Decimal))

        Dim selectString As String = "SELECT T1.Code, T2.ItemCode, T2.ItemName, T2.BuyUnitMsr, T1.toWH, t2.U_OB_MatCost AS test,
                                      ROUND(CAST(CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) END AS FLOAT), 5) AS U_OB_MatCost,
                                      ROUND(CAST(CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) END AS FLOAT), 5) AS U_OB_LabCost,
                                      'JPY' AS Currency,
                                      (SELECT TOP 1 (SELECT TOP 1 WhsName FROM OWHS WHERE WhsCode = OITW.WhsCode) FROM OITW WHERE ItemCode = T2.ItemCode) AS whse
                                      FROM OITT T1 LEFT JOIN OITM T2 ON T1.Code = T2.ItemCode WHERE T1.Code = '" & itemCode & "' ORDER BY T1.Code ASC "

        Dim dtParent As DataTable = SAP.fetchSapDbTable(selectString)
        'MsgBox(dtParent.Rows.Count.ToString)
        For Each row0 As DataRow In dtParent.Rows

            father = Convert.ToString(row0.Item("Code"))
            fatherPartName = Convert.ToString(row0.Item("ItemName"))
            subParent = Convert.ToString(row0.Item("Code"))
            model = Convert.ToString(row0.Item("whse"))
            unit = Convert.ToString(row0.Item("BuyUnitMsr"))
            latestDemand = getLatestDemand(father)
            customer = getCustomer(father)

            Dim curAndSalesPrice As DataRow = Nothing

            If father.Contains("-") Then
                curAndSalesPrice = getFGCurrency(father.Substring(0, father.IndexOf("-")))
            End If

            Dim othCost As DataRow = getOthCosts(father)

            If curAndSalesPrice IsNot Nothing Then
                curreny = Convert.ToString(curAndSalesPrice.Item("fldCurrency"))
                salesPrice = Convert.ToDecimal(curAndSalesPrice.Item("fldPrice"))
                FAScode = Convert.ToString(curAndSalesPrice.Item("fldFAScode"))
            End If

            If othCost IsNot Nothing Then
                packCost = Convert.ToDecimal(othCost.Item("fldPackCost"))
                shipCost = Convert.ToDecimal(othCost.Item("fldShipCost"))
                depCost = Convert.ToDecimal(othCost.Item("fldDepCost"))
            End If

            Dim isChild1None As Boolean = False

            Dim dtGetChild1 As DataTable = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity , T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5)) IS NULL THEN 0 ELSE (ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5)) END END AS FLOAT), 5) AS matAmount,
                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_MatCost * T1.Quantity END END
                                                               + 
                                                               CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                               '2' AS fldDepth
                                                               FROM ITT1 T1
                                                               LEFT JOIN OITM T2 ON T1.Code = T2.ItemCode
                                                               WHERE T1.Father = '" & father & "' ORDER BY T1.Code ASC")

            For Each child1Row As DataRow In dtGetChild1.Rows

                compCode = Convert.ToString(child1Row.Item("Code"))
                compDescription = Convert.ToString(child1Row.Item("ItemName"))
                quantity = Convert.ToDecimal(child1Row.Item("Quantity"))
                unit = Convert.ToString(child1Row.Item("BuyUnitMsr"))
                whse = Convert.ToString(child1Row.Item("Warehouse"))
                labCost = Convert.ToDecimal(child1Row.Item("labCost"))

                'GET BUDGET AMOUNT
                Dim budRow1 As DataRow = getBudgetPrice(compCode)

                PriceBudJPY = 0
                PriceBudUSD = 0
                PriceBudPHP = 0

                If budRow1 IsNot Nothing Then
                    PriceBudJPY = Convert.ToDecimal(budRow1.Item("JPY"))
                    PriceBudUSD = Convert.ToDecimal(budRow1.Item("USD"))
                    PriceBudPHP = Convert.ToDecimal(budRow1.Item("PHP"))
                End If

                'GET ACTUAL AMOUNT
                Dim actRow1 As DataRow = getActualPrice(compCode)

                PriceActJPY = 0
                PriceActUSD = 0
                PriceActPHP = 0

                If actRow1 IsNot Nothing Then
                    PriceActJPY = Convert.ToDecimal(actRow1.Item("JPY"))
                    PriceActUSD = Convert.ToDecimal(actRow1.Item("USD"))
                    PriceActPHP = Convert.ToDecimal(actRow1.Item("PHP"))
                End If

                If compCode.Contains("Assy Cost") Then
                    tempTable2.Rows.Add(father, subParent, compCode, labCost)
                End If
                testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                    'MsgBox(compDescription)
                    If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                        If checkExists(tempTable, compCode) = False Then

                            'GET SAP AVG PRICE
                            SAPAvgPrice = getSAPAvgPrice(compCode, whse)
                            tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                        End If

                    End If

                End If

                Dim child1Qty As Decimal = Convert.ToDecimal(child1Row.Item("Quantity"))

                If (Not child1Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child1Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Then
                    isChild1None = True
                Else
                    isChild1None = False
                End If

                Dim dtGetChild2 As DataTable
                If Not isChild1None Then
                    dtGetChild2 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT ), 5)) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_MatCost * T1.Quantity END END
                                                       + 
                                                       CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                       '3' AS fldDepth
                                                       From ITT1 T1
                                                       LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                       Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                Else
                    dtGetChild2 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child1Qty & " AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child1Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child1Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child1Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child1Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child1Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * (T1.Quantity * " & child1Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_MatCost * (T1.Quantity * " & child1Qty & ") END END
                                                       + 
                                                       CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child1Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child1Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child1Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                       '3' AS fldDepth
                                                       From ITT1 T1
                                                       LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                       Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                End If


                For Each child2Row As DataRow In dtGetChild2.Rows

                    subParent = Convert.ToString(child1Row.Item("Code"))
                    compCode = Convert.ToString(child2Row.Item("Code"))
                    compDescription = Convert.ToString(child2Row.Item("ItemName"))
                    quantity = Convert.ToDecimal(child2Row.Item("Quantity"))
                    unit = Convert.ToString(child2Row.Item("BuyUnitMsr"))
                    whse = Convert.ToString(child2Row.Item("Warehouse"))
                    labCost = Convert.ToDecimal(child2Row.Item("labCost"))

                    'GET BUDGET AMOUNT
                    Dim budRow2 As DataRow = getBudgetPrice(compCode)

                    PriceBudJPY = 0
                    PriceBudUSD = 0
                    PriceBudPHP = 0

                    If budRow2 IsNot Nothing Then
                        PriceBudJPY = Convert.ToDecimal(budRow2.Item("JPY"))
                        PriceBudUSD = Convert.ToDecimal(budRow2.Item("USD"))
                        PriceBudPHP = Convert.ToDecimal(budRow2.Item("PHP"))
                    End If

                    'GET ACTUAL AMOUNT
                    Dim actRow2 As DataRow = getActualPrice(compCode)

                    PriceActJPY = 0
                    PriceActUSD = 0
                    PriceActPHP = 0

                    If actRow2 IsNot Nothing Then
                        PriceActJPY = Convert.ToDecimal(actRow2.Item("JPY"))
                        PriceActUSD = Convert.ToDecimal(actRow2.Item("USD"))
                        PriceActPHP = Convert.ToDecimal(actRow2.Item("PHP"))
                    End If

                    If compCode.Contains("Assy Cost") Then
                        tempTable2.Rows.Add(father, subParent, compCode, labCost)
                    End If
                    testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                    If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                        'MsgBox(compDescription)
                        If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                            If checkExists(tempTable, compCode) = False Then

                                'GET SAP AVG PRICE
                                SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                            End If
                        End If

                    End If

                    Dim child2Qty As Decimal = Convert.ToDecimal(child2Row.Item("Quantity"))
                    Dim isChild2None As Boolean

                    If (Not child2Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child2Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild1None Then
                        isChild2None = True
                        child2Qty = quantity
                    Else
                        isChild2None = False
                    End If

                    Dim dtGetchild3 As DataTable
                    If isChild2None = False Then
                        dtGetchild3 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                            CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS matAmount,
                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                            +
                                                            CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5)) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                            '4' AS fldDepth
                                                            FROM ITT1 T1
                                                            LEFT JOIN OITM T2 ON T1.Code = T2.ItemCode
                                                            WHERE T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                    Else
                        dtGetchild3 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child2Qty & " As FLOAT), 5) As Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                          CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) END END AS matCost,
                                                          ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                          Case WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child2Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child2Qty & " AS FLOAT), 5) END END AS matAmount,
                                                          ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child2Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child2Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child2Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                          ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child2Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child2Qty & " AS FLOAT), 5) END END
                                                          +
                                                          Case WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child2Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child2Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child2Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                          '4' AS fldDepth
                                                          From ITT1 T1
                                                          Left Join OITM T2 ON T1.Code = T2.ItemCode
                                                          Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                    End If

                    For Each child3Row As DataRow In dtGetchild3.Rows

                        subParent = Convert.ToString(child2Row.Item("Code"))
                        compCode = Convert.ToString(child3Row.Item("Code"))
                        compDescription = Convert.ToString(child3Row.Item("ItemName"))
                        quantity = Convert.ToDecimal(child3Row.Item("Quantity"))
                        unit = Convert.ToString(child3Row.Item("BuyUnitMsr"))
                        whse = Convert.ToString(child3Row.Item("Warehouse"))
                        labCost = Convert.ToDecimal(child3Row.Item("labCost"))

                        'GET BUDGET AMOUNT
                        Dim budRow3 As DataRow = getBudgetPrice(compCode)

                        PriceBudJPY = 0
                        PriceBudUSD = 0
                        PriceBudPHP = 0

                        If budRow3 IsNot Nothing Then
                            PriceBudJPY = Convert.ToDecimal(budRow3.Item("JPY"))
                            PriceBudUSD = Convert.ToDecimal(budRow3.Item("USD"))
                            PriceBudPHP = Convert.ToDecimal(budRow3.Item("PHP"))
                        End If

                        'GET ACTUAL AMOUNT
                        Dim actRow3 As DataRow = getActualPrice(compCode)

                        PriceActJPY = 0
                        PriceActUSD = 0
                        PriceActPHP = 0

                        If actRow3 IsNot Nothing Then
                            PriceActJPY = Convert.ToDecimal(actRow3.Item("JPY"))
                            PriceActUSD = Convert.ToDecimal(actRow3.Item("USD"))
                            PriceActPHP = Convert.ToDecimal(actRow3.Item("PHP"))
                        End If

                        If compCode.Contains("Assy Cost") Then
                            tempTable2.Rows.Add(father, subParent, compCode, labCost)
                        End If
                        testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                        If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                            'MsgBox(compDescription)
                            If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                If checkExists(tempTable, compCode) = False Then

                                    'GET SAP AVG PRICE
                                    SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                    tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                End If
                            End If

                        End If

                        Dim child3Qty As Decimal = Convert.ToDecimal(child3Row.Item("Quantity"))
                        Dim isChild3None As Boolean

                        If (Not child3Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child3Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild2None Then
                            isChild3None = True
                            child3Qty = quantity
                        Else
                            isChild3None = False
                        End If

                        Dim dtGetchild4 As DataTable
                        If isChild3None = False Then
                            dtGetchild4 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5)) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                +
                                                                CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                '5' AS fldDepth
                                                                FROM ITT1 T1
                                                                LEFT JOIN OITM T2 ON T1.Code = T2.ItemCode
                                                                WHERE T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                        Else
                            dtGetchild4 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child3Qty & " AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child3Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child3Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child3Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child3Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child3Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child3Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child3Qty & " AS FLOAT), 5) END END
                                                               + 
                                                               CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child3Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child3Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child3Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                               '5' AS fldDepth
                                                               From ITT1 T1
                                                               LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                               Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                        End If

                        For Each child4Row As DataRow In dtGetchild4.Rows

                            subParent = Convert.ToString(child3Row.Item("Code"))
                            compCode = Convert.ToString(child4Row.Item("Code"))
                            compDescription = Convert.ToString(child4Row.Item("ItemName"))
                            quantity = Convert.ToDecimal(child4Row.Item("Quantity"))
                            unit = Convert.ToString(child4Row.Item("BuyUnitMsr"))
                            whse = Convert.ToString(child4Row.Item("Warehouse"))
                            labCost = Convert.ToDecimal(child4Row.Item("labCost"))

                            'GET BUDGET AMOUNT
                            Dim budRow4 As DataRow = getBudgetPrice(compCode)

                            PriceBudJPY = 0
                            PriceBudUSD = 0
                            PriceBudPHP = 0

                            If budRow4 IsNot Nothing Then
                                PriceBudJPY = Convert.ToDecimal(budRow4.Item("JPY"))
                                PriceBudUSD = Convert.ToDecimal(budRow4.Item("USD"))
                                PriceBudPHP = Convert.ToDecimal(budRow4.Item("PHP"))
                            End If

                            'GET ACTUAL AMOUNT
                            Dim actRow4 As DataRow = getActualPrice(compCode)

                            PriceActJPY = 0
                            PriceActUSD = 0
                            PriceActPHP = 0

                            If actRow4 IsNot Nothing Then
                                PriceActJPY = Convert.ToDecimal(actRow4.Item("JPY"))
                                PriceActUSD = Convert.ToDecimal(actRow4.Item("USD"))
                                PriceActPHP = Convert.ToDecimal(actRow4.Item("PHP"))
                            End If

                            If compCode.Contains("Assy Cost") Then
                                tempTable2.Rows.Add(father, subParent, compCode, labCost)
                            End If
                            testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                            If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                                'MsgBox(compDescription)
                                If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                    If checkExists(tempTable, compCode) = False Then

                                        'GET SAP AVG PRICE
                                        SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                        tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                    End If
                                End If

                            End If

                            Dim child4Qty As Decimal = Convert.ToDecimal(child4Row.Item("Quantity"))
                            Dim isChild4None As Boolean

                            If (Not child4Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child4Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild3None Then
                                isChild4None = True
                                child4Qty = quantity
                            Else
                                isChild4None = False
                            End If

                            Dim dtGetchild5 As DataTable

                            If isChild4None = False Then
                                dtGetchild5 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5)) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                    +
                                                                    CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                    '6' AS fldDepth
                                                                    FROM ITT1 T1
                                                                    LEFT JOIN OITM T2 ON T1.Code = T2.ItemCode
                                                                    WHERE T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                            Else
                                dtGetchild5 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child4Qty & " AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                   ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                   ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                   ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child4Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child4Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                   ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child4Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child4Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child4Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                                   ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child4Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child4Qty & " AS FLOAT), 5) END END
                                                                   +
                                                                   CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child4Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child4Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child4Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                   '6' AS fldDepth
                                                                   From ITT1 T1
                                                                   LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                                   Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                            End If

                            For Each child5Row As DataRow In dtGetchild5.Rows

                                subParent = Convert.ToString(child4Row.Item("Code"))
                                compCode = Convert.ToString(child5Row.Item("Code"))
                                compDescription = child5Row.Item("ItemName")
                                quantity = Convert.ToDecimal(child5Row.Item("Quantity"))
                                unit = Convert.ToString(child5Row.Item("BuyUnitMsr"))
                                whse = Convert.ToString(child5Row.Item("Warehouse"))
                                labCost = Convert.ToDecimal(child5Row.Item("labCost"))

                                'GET BUDGET AMOUNT
                                Dim budRow5 As DataRow = getBudgetPrice(compCode)

                                PriceBudJPY = 0
                                PriceBudUSD = 0
                                PriceBudPHP = 0

                                If budRow5 IsNot Nothing Then
                                    PriceBudJPY = Convert.ToDecimal(budRow5.Item("JPY"))
                                    PriceBudUSD = Convert.ToDecimal(budRow5.Item("USD"))
                                    PriceBudPHP = Convert.ToDecimal(budRow5.Item("PHP"))
                                End If

                                'GET ACTUAL AMOUNT
                                Dim actRow5 As DataRow = getActualPrice(compCode)

                                PriceActJPY = 0
                                PriceActUSD = 0
                                PriceActPHP = 0

                                If actRow5 IsNot Nothing Then
                                    PriceActJPY = Convert.ToDecimal(actRow5.Item("JPY"))
                                    PriceActUSD = Convert.ToDecimal(actRow5.Item("USD"))
                                    PriceActPHP = Convert.ToDecimal(actRow5.Item("PHP"))
                                End If

                                If compCode.Contains("Assy Cost") Then
                                    tempTable2.Rows.Add(father, subParent, compCode, labCost)
                                End If
                                testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                                    'MsgBox(compDescription)
                                    If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                        If checkExists(tempTable, compCode) = False Then

                                            'GET SAP AVG PRICE
                                            SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                            tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                        End If
                                    End If

                                End If

                                Dim child5Qty As Decimal = Convert.ToDecimal(child5Row.Item("Quantity"))
                                Dim isChild5None As Boolean

                                If (Not child5Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child5Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild4None Then
                                    isChild5None = True
                                    child5Qty = quantity
                                Else
                                    isChild5None = False
                                End If

                                Dim dtGetchild6 As DataTable
                                If isChild5None = False Then
                                    dtGetchild6 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                       +
                                                                       CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                       '7' AS fldDepth
                                                                       FROM ITT1 T1
                                                                       LEFT JOIN OITM T2 ON T1.Code = T2.ItemCode
                                                                       WHERE T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                Else
                                    dtGetchild6 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child5Qty & " AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child5Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child5Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child5Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child5Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child5Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                                       ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child5Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child5Qty & " AS FLOAT), 5) END END
                                                                       +
                                                                       CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child5Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child5Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child5Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                       '7' AS fldDepth
                                                                       From ITT1 T1
                                                                       LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                                       Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                End If

                                For Each child6Row As DataRow In dtGetchild6.Rows

                                    subParent = Convert.ToString(child5Row.Item("Code"))
                                    compCode = Convert.ToString(child6Row.Item("Code"))
                                    compDescription = Convert.ToString(child6Row.Item("ItemName"))
                                    quantity = Convert.ToDecimal(child6Row.Item("Quantity"))
                                    unit = Convert.ToString(child6Row.Item("BuyUnitMsr"))
                                    whse = Convert.ToString(child6Row.Item("Warehouse"))
                                    labCost = Convert.ToDecimal(child6Row.Item("labCost"))

                                    'GET BUDGET AMOUNT
                                    Dim budRow6 As DataRow = getBudgetPrice(compCode)

                                    PriceBudJPY = 0
                                    PriceBudUSD = 0
                                    PriceBudPHP = 0

                                    If budRow6 IsNot Nothing Then
                                        PriceBudJPY = Convert.ToDecimal(budRow6.Item("JPY"))
                                        PriceBudUSD = Convert.ToDecimal(budRow6.Item("USD"))
                                        PriceBudPHP = Convert.ToDecimal(budRow6.Item("PHP"))
                                    End If

                                    'GET ACTUAL AMOUNT
                                    Dim actRow6 As DataRow = getActualPrice(compCode)

                                    PriceActJPY = 0
                                    PriceActUSD = 0
                                    PriceActPHP = 0

                                    If actRow6 IsNot Nothing Then
                                        PriceActJPY = Convert.ToDecimal(actRow6.Item("JPY"))
                                        PriceActUSD = Convert.ToDecimal(actRow6.Item("USD"))
                                        PriceActPHP = Convert.ToDecimal(actRow6.Item("PHP"))
                                    End If

                                    If compCode.Contains("Assy Cost") Then
                                        tempTable2.Rows.Add(father, subParent, compCode, labCost)
                                    End If
                                    testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                    If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                                        'MsgBox(compDescription)
                                        If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                            If checkExists(tempTable, compCode) = False Then

                                                'GET SAP AVG PRICE
                                                SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                                tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                            End If
                                        End If

                                    End If

                                    Dim child6Qty As Decimal = Convert.ToDecimal(child6Row.Item("Quantity"))
                                    Dim isChild6None As Boolean

                                    If (Not child6Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child6Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild5None Then
                                        isChild6None = True
                                        child6Qty = quantity
                                    Else
                                        isChild6None = False
                                    End If

                                    Dim dtGetchild7 As DataTable
                                    If isChild6None = False Then
                                        dtGetchild7 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5)) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                            +
                                                                            CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                            '8' AS fldDepth
                                                                            FROM ITT1 T1
                                                                            LEFT JOIN OITM T2 ON T1.Code = T2.ItemCode
                                                                            WHERE T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                    Else
                                        dtGetchild7 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child6Qty & " AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                           ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                           ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                           ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child6Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child6Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                           ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child6Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child6Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child6Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                                           ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * (T1.Quantity * " & child6Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child6Qty & " AS FLOAT), 5) END END
                                                                           +
                                                                           CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child6Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child6Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child6Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                           '8' AS fldDepth
                                                                           From ITT1 T1
                                                                           LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                                           Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                    End If

                                    For Each child7Row As DataRow In dtGetchild7.Rows

                                        subParent = Convert.ToString(child6Row.Item("Code"))
                                        compCode = Convert.ToString(child7Row.Item("Code"))
                                        compDescription = Convert.ToString(child7Row.Item("ItemName"))
                                        quantity = Convert.ToDecimal(child7Row.Item("Quantity"))
                                        unit = Convert.ToString(child7Row.Item("BuyUnitMsr"))
                                        whse = Convert.ToString(child7Row.Item("Warehouse"))
                                        labCost = Convert.ToDecimal(child7Row.Item("labCost"))

                                        'GET BUDGET AMOUNT
                                        Dim budRow7 As DataRow = getBudgetPrice(compCode)

                                        PriceBudJPY = 0
                                        PriceBudUSD = 0
                                        PriceBudPHP = 0

                                        If budRow7 IsNot Nothing Then
                                            PriceBudJPY = Convert.ToDecimal(budRow7.Item("JPY"))
                                            PriceBudUSD = Convert.ToDecimal(budRow7.Item("USD"))
                                            PriceBudPHP = Convert.ToDecimal(budRow7.Item("PHP"))
                                        End If

                                        'GET ACTUAL AMOUNT
                                        Dim actRow7 As DataRow = getActualPrice(compCode)

                                        PriceActJPY = 0
                                        PriceActUSD = 0
                                        PriceActPHP = 0

                                        If actRow7 IsNot Nothing Then
                                            PriceActJPY = Convert.ToDecimal(actRow7.Item("JPY"))
                                            PriceActUSD = Convert.ToDecimal(actRow7.Item("USD"))
                                            PriceActPHP = Convert.ToDecimal(actRow7.Item("PHP"))
                                        End If

                                        If compCode.Contains("Assy Cost") Then
                                            tempTable2.Rows.Add(father, subParent, compCode, labCost)
                                        End If
                                        testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                        If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                                            'MsgBox(compDescription)
                                            If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                                If checkExists(tempTable, compCode) = False Then

                                                    'GET SAP AVG PRICE
                                                    SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                                    tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                End If
                                            End If

                                        End If

                                        Dim child7Qty As Decimal = Convert.ToDecimal(child7Row.Item("Quantity"))
                                        Dim isChild7None As Boolean

                                        If (Not child7Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child7Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild6None Then
                                            isChild7None = True
                                            child7Qty = quantity
                                        Else
                                            isChild7None = False
                                        End If

                                        Dim dtGetChild8 As DataTable
                                        If isChild7None = False Then
                                            dtGetChild8 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                                +
                                                                                CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                '9' AS fldDepth
                                                                                FROM ITT1 T1
                                                                                LEFT JOIN OITM T2 ON T1.Code = T2.ItemCode
                                                                                WHERE T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                        Else
                                            dtGetChild8 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child7Qty & " AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child7Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child7Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child7Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child7Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child7Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                                               ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * (T1.Quantity * " & child7Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child7Qty & " AS FLOAT), 5) END END
                                                                               +
                                                                               CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child7Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child7Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child7Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                               '9' AS fldDepth
                                                                               From ITT1 T1
                                                                               LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                                               Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                        End If

                                        For Each child8Row As DataRow In dtGetChild8.Rows

                                            subParent = Convert.ToString(child7Row.Item("Code"))
                                            compCode = Convert.ToString(child8Row.Item("Code"))
                                            compDescription = Convert.ToString(child8Row.Item("ItemName"))
                                            quantity = Convert.ToDecimal(child8Row.Item("Quantity"))
                                            unit = Convert.ToString(child8Row.Item("BuyUnitMsr"))
                                            whse = Convert.ToString(child8Row.Item("Warehouse"))
                                            labCost = Convert.ToDecimal(child8Row.Item("labCost"))

                                            'GET BUDGET AMOUNT
                                            Dim budRow8 As DataRow = getBudgetPrice(compCode)

                                            PriceBudJPY = 0
                                            PriceBudUSD = 0
                                            PriceBudPHP = 0

                                            If budRow8 IsNot Nothing Then
                                                PriceBudJPY = Convert.ToDecimal(budRow8.Item("JPY"))
                                                PriceBudUSD = Convert.ToDecimal(budRow8.Item("USD"))
                                                PriceBudPHP = Convert.ToDecimal(budRow8.Item("PHP"))
                                            End If

                                            'GET ACTUAL AMOUNT
                                            Dim actRow8 As DataRow = getActualPrice(compCode)

                                            PriceActJPY = 0
                                            PriceActUSD = 0
                                            PriceActPHP = 0

                                            If actRow8 IsNot Nothing Then
                                                PriceActJPY = Convert.ToDecimal(actRow8.Item("JPY"))
                                                PriceActUSD = Convert.ToDecimal(actRow8.Item("USD"))
                                                PriceActPHP = Convert.ToDecimal(actRow8.Item("PHP"))
                                            End If

                                            If compCode.Contains("Assy Cost") Then
                                                tempTable2.Rows.Add(father, subParent, compCode, labCost)
                                            End If
                                            testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                            If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                                                'MsgBox(compDescription)
                                                If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                                    If checkExists(tempTable, compCode) = False Then

                                                        'GET SAP AVG PRICE
                                                        SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                                        tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                    End If
                                                End If

                                            End If

                                            Dim child8Qty As Decimal = Convert.ToDecimal(child8Row.Item("Quantity"))
                                            Dim isChild8None As Boolean

                                            If (Not child8Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child8Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild7None Then
                                                isChild8None = True
                                                child8Qty = quantity
                                            Else
                                                isChild8None = False
                                            End If

                                            Dim dtGetChild9 As DataTable
                                            If isChild8None = False Then
                                                dtGetChild9 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                                    +
                                                                                    CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                    '10' AS fldDepth
                                                                                    FROM ITT1 T1
                                                                                    LEFT JOIN OITM T2 ON T1.Code = T2.ItemCode
                                                                                    WHERE T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                            Else
                                                dtGetChild9 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                                    +
                                                                                    CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                    '10' AS fldDepth
                                                                                    FROM ITT1 T1
                                                                                    LEFT JOIN OITM T2 ON T1.Code = T2.ItemCode
                                                                                    WHERE T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                            End If

                                            For Each child9Row As DataRow In dtGetChild9.Rows

                                                subParent = Convert.ToString(child8Row.Item("Code"))
                                                compCode = Convert.ToString(child9Row.Item("Code"))
                                                compDescription = Convert.ToString(child9Row.Item("ItemName"))
                                                quantity = Convert.ToDecimal(child9Row.Item("Quantity"))
                                                unit = Convert.ToString(child9Row.Item("BuyUnitMsr"))
                                                whse = Convert.ToString(child9Row.Item("Warehouse"))
                                                labCost = Convert.ToDecimal(child9Row.Item("labCost"))

                                                'GET BUDGET AMOUNT
                                                Dim budRow9 As DataRow = getBudgetPrice(compCode)

                                                PriceBudJPY = 0
                                                PriceBudUSD = 0
                                                PriceBudPHP = 0

                                                If budRow9 IsNot Nothing Then
                                                    PriceBudJPY = Convert.ToDecimal(budRow9.Item("JPY"))
                                                    PriceBudUSD = Convert.ToDecimal(budRow9.Item("USD"))
                                                    PriceBudPHP = Convert.ToDecimal(budRow9.Item("PHP"))
                                                End If

                                                'GET ACTUAL AMOUNT
                                                Dim actRow9 As DataRow = getActualPrice(compCode)

                                                PriceActJPY = 0
                                                PriceActUSD = 0
                                                PriceActPHP = 0

                                                If actRow9 IsNot Nothing Then
                                                    PriceActJPY = Convert.ToDecimal(actRow9.Item("JPY"))
                                                    PriceActUSD = Convert.ToDecimal(actRow9.Item("USD"))
                                                    PriceActPHP = Convert.ToDecimal(actRow9.Item("PHP"))
                                                End If

                                                If compCode.Contains("Assy Cost") Then
                                                    tempTable2.Rows.Add(father, subParent, compCode, labCost)
                                                End If
                                                testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                                                    'MsgBox(compDescription)
                                                    If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                                        If checkExists(tempTable, compCode) = False Then

                                                            'GET SAP AVG PRICE
                                                            SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                                            tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                        End If
                                                    End If

                                                End If

                                                Dim child9Qty As Decimal = Convert.ToDecimal(child9Row.Item("Quantity"))
                                                Dim isChild9None As Boolean

                                                If (Not child9Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child9Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild8None Then
                                                    isChild9None = True
                                                    child9Qty = quantity
                                                Else
                                                    isChild9None = False
                                                End If

                                                Dim dtGetChild10 As DataTable
                                                If isChild9None = False Then
                                                    dtGetChild10 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr, 
                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                                        +
                                                                                        CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                        '11' AS fldDepth 
                                                                                        From ITT1 T1
                                                                                        LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                                                        Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                                Else
                                                    dtGetChild10 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child9Qty & " AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child9Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child9Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child9Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child9Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child9Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * (T1.Quantity * " & child9Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child9Qty & " AS FLOAT), 5) END END
                                                                                        +
                                                                                        CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child9Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child9Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child9Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                        '10' AS fldDepth
                                                                                        From ITT1 T1
                                                                                        LEFT Join OITM T2 ON T1.Code = T2.ItemCode 
                                                                                        Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                                End If

                                                For Each child10Row As DataRow In dtGetChild10.Rows

                                                    subParent = Convert.ToString(child9Row.Item("Code"))
                                                    compCode = Convert.ToString(child10Row.Item("Code"))
                                                    compDescription = Convert.ToString(child10Row.Item("ItemName"))
                                                    quantity = Convert.ToDecimal(child10Row.Item("Quantity"))
                                                    unit = Convert.ToString(child10Row.Item("BuyUnitMsr"))
                                                    whse = Convert.ToString(child10Row.Item("Warehouse"))
                                                    labCost = Convert.ToDecimal(child10Row.Item("labCost"))

                                                    'GET BUDGET AMOUNT
                                                    Dim budRow10 As DataRow = getBudgetPrice(compCode)

                                                    PriceBudJPY = 0
                                                    PriceBudUSD = 0
                                                    PriceBudPHP = 0

                                                    If budRow10 IsNot Nothing Then
                                                        PriceBudJPY = Convert.ToDecimal(budRow10.Item("JPY"))
                                                        PriceBudUSD = Convert.ToDecimal(budRow10.Item("USD"))
                                                        PriceBudPHP = Convert.ToDecimal(budRow10.Item("PHP"))
                                                    End If

                                                    'GET ACTUAL AMOUNT
                                                    Dim actRow10 As DataRow = getActualPrice(compCode)

                                                    PriceActJPY = 0
                                                    PriceActUSD = 0
                                                    PriceActPHP = 0

                                                    If actRow10 IsNot Nothing Then
                                                        PriceActJPY = Convert.ToDecimal(actRow10.Item("JPY"))
                                                        PriceActUSD = Convert.ToDecimal(actRow10.Item("USD"))
                                                        PriceActPHP = Convert.ToDecimal(actRow10.Item("PHP"))
                                                    End If

                                                    If compCode.Contains("Assy Cost") Then
                                                        tempTable2.Rows.Add(father, subParent, compCode, labCost)
                                                    End If
                                                    testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                    If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                                                        'MsgBox(compDescription)
                                                        If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                                            If checkExists(tempTable, compCode) = False Then

                                                                'GET SAP AVG PRICE
                                                                SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                                                tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                            End If
                                                        End If

                                                    End If

                                                    Dim child10Qty As Decimal = Convert.ToDecimal(child10Row.Item("Quantity"))
                                                    Dim isChild10None As Boolean

                                                    If (Not child10Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child10Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild9None Then
                                                        isChild10None = True
                                                        child10Qty = quantity
                                                    Else
                                                        isChild10None = False
                                                    End If

                                                    Dim dtGetChild11 As DataTable
                                                    If isChild10None = False Then
                                                        dtGetChild11 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr, 
                                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                                            +
                                                                                            CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                            '12' AS fldDepth 
                                                                                            From ITT1 T1
                                                                                            LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                                                            Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                                    Else
                                                        dtGetChild11 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child10Qty & " AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child10Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child10Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child10Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child10Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child10Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                                                            ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * (T1.Quantity * " & child10Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child10Qty & " AS FLOAT), 5) END END
                                                                                            +
                                                                                            CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child10Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child10Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child10Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                            '10' AS fldDepth
                                                                                            From ITT1 T1
                                                                                            LEFT Join OITM T2 ON T1.Code = T2.ItemCode 
                                                                                            Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                                    End If

                                                    For Each child11Row As DataRow In dtGetChild11.Rows

                                                        subParent = Convert.ToString(child10Row.Item("Code"))
                                                        compCode = Convert.ToString(child11Row.Item("Code"))
                                                        compDescription = Convert.ToString(child11Row.Item("ItemName"))
                                                        quantity = Convert.ToDecimal(child11Row.Item("Quantity"))
                                                        unit = Convert.ToString(child11Row.Item("BuyUnitMsr"))
                                                        whse = Convert.ToString(child11Row.Item("Warehouse"))
                                                        labCost = Convert.ToDecimal(child11Row.Item("labCost"))

                                                        'GET BUDGET AMOUNT
                                                        Dim budRow11 As DataRow = getBudgetPrice(compCode)

                                                        PriceBudJPY = 0
                                                        PriceBudUSD = 0
                                                        PriceBudPHP = 0

                                                        If budRow11 IsNot Nothing Then
                                                            PriceBudJPY = Convert.ToDecimal(budRow11.Item("JPY"))
                                                            PriceBudUSD = Convert.ToDecimal(budRow11.Item("USD"))
                                                            PriceBudPHP = Convert.ToDecimal(budRow11.Item("PHP"))
                                                        End If

                                                        'GET ACTUAL AMOUNT
                                                        Dim actRow11 As DataRow = getActualPrice(compCode)

                                                        PriceActJPY = 0
                                                        PriceActUSD = 0
                                                        PriceActPHP = 0

                                                        If actRow11 IsNot Nothing Then
                                                            PriceActJPY = Convert.ToDecimal(actRow11.Item("JPY"))
                                                            PriceActUSD = Convert.ToDecimal(actRow11.Item("USD"))
                                                            PriceActPHP = Convert.ToDecimal(actRow11.Item("PHP"))
                                                        End If

                                                        If compCode.Contains("Assy Cost") Then
                                                            tempTable2.Rows.Add(father, subParent, compCode, labCost)
                                                        End If
                                                        testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                        If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                                                            'MsgBox(compDescription)
                                                            If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                                                If checkExists(tempTable, compCode) = False Then

                                                                    'GET SAP AVG PRICE
                                                                    SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                                                    tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                                End If
                                                            End If

                                                        End If

                                                        Dim child11Qty As Decimal = Convert.ToDecimal(child11Row.Item("Quantity"))
                                                        Dim isChild11None As Boolean

                                                        If (Not child11Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child11Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild10None Then
                                                            isChild11None = True
                                                            child11Qty = quantity
                                                        Else
                                                            isChild11None = False
                                                        End If

                                                        Dim dtGetChild12 As DataTable
                                                        If isChild11None = False Then
                                                            dtGetChild12 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr, 
                                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                                                +
                                                                                                CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                                '13' AS fldDepth 
                                                                                                From ITT1 T1
                                                                                                LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                                                                Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                                        Else
                                                            dtGetChild12 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child11Qty & " AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child11Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child11Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child11Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child11Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child11Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                                                                ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * (T1.Quantity * " & child11Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child11Qty & " AS FLOAT), 5) END END
                                                                                                +
                                                                                                CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child11Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child11Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child11Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                                '10' AS fldDepth
                                                                                                From ITT1 T1
                                                                                                LEFT Join OITM T2 ON T1.Code = T2.ItemCode 
                                                                                                Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                                        End If

                                                        For Each child12Row As DataRow In dtGetChild12.Rows

                                                            subParent = Convert.ToString(child11Row.Item("Code"))
                                                            compCode = Convert.ToString(child12Row.Item("Code"))
                                                            compDescription = Convert.ToString(child12Row.Item("ItemName"))
                                                            quantity = Convert.ToDecimal(child12Row.Item("Quantity"))
                                                            unit = Convert.ToString(child12Row.Item("BuyUnitMsr"))
                                                            whse = Convert.ToString(child12Row.Item("Warehouse"))
                                                            labCost = Convert.ToDecimal(child12Row.Item("labCost"))

                                                            'GET BUDGET AMOUNT
                                                            Dim budRow12 As DataRow = getBudgetPrice(compCode)

                                                            PriceBudJPY = 0
                                                            PriceBudUSD = 0
                                                            PriceBudPHP = 0

                                                            If budRow12 IsNot Nothing Then
                                                                PriceBudJPY = Convert.ToDecimal(budRow12.Item("JPY"))
                                                                PriceBudUSD = Convert.ToDecimal(budRow12.Item("USD"))
                                                                PriceBudPHP = Convert.ToDecimal(budRow12.Item("PHP"))
                                                            End If

                                                            'GET ACTUAL AMOUNT
                                                            Dim actRow12 As DataRow = getActualPrice(compCode)

                                                            PriceActJPY = 0
                                                            PriceActUSD = 0
                                                            PriceActPHP = 0

                                                            If actRow12 IsNot Nothing Then
                                                                PriceActJPY = Convert.ToDecimal(actRow12.Item("JPY"))
                                                                PriceActUSD = Convert.ToDecimal(actRow12.Item("USD"))
                                                                PriceActPHP = Convert.ToDecimal(actRow12.Item("PHP"))
                                                            End If

                                                            If compCode.Contains("Assy Cost") Then
                                                                tempTable2.Rows.Add(father, subParent, compCode, labCost)
                                                            End If
                                                            testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                            If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                                                                'MsgBox(compDescription)
                                                                If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                                                    If checkExists(tempTable, compCode) = False Then

                                                                        'GET SAP AVG PRICE
                                                                        SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                                                        tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                                    End If
                                                                End If

                                                            End If

                                                            Dim child12Qty As Decimal = Convert.ToDecimal(child12Row.Item("Quantity"))
                                                            Dim isChild12None As Boolean

                                                            If (Not child12Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child12Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild11None Then
                                                                isChild12None = True
                                                                child12Qty = quantity
                                                            Else
                                                                isChild12None = False
                                                            End If

                                                            Dim dtGetChild13 As DataTable
                                                            If isChild12None = False Then
                                                                dtGetChild13 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr, 
                                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                                                    +
                                                                                                    CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                                    '14' AS fldDepth 
                                                                                                    From ITT1 T1
                                                                                                    LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                                                                    Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                                            Else
                                                                dtGetChild13 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child12Qty & " AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child12Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child12Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child12Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child12Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child12Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                                                                    ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * (T1.Quantity * " & child12Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child12Qty & " AS FLOAT), 5) END END
                                                                                                    +
                                                                                                    CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child12Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child12Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child12Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                                    '10' AS fldDepth
                                                                                                    From ITT1 T1
                                                                                                    LEFT Join OITM T2 ON T1.Code = T2.ItemCode 
                                                                                                    Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                                            End If

                                                            For Each child13Row As DataRow In dtGetChild13.Rows

                                                                subParent = Convert.ToString(child12Row.Item("Code"))
                                                                compCode = Convert.ToString(child13Row.Item("Code"))
                                                                compDescription = Convert.ToString(child13Row.Item("ItemName"))
                                                                quantity = Convert.ToDecimal(child13Row.Item("Quantity"))
                                                                unit = Convert.ToString(child13Row.Item("BuyUnitMsr"))
                                                                whse = Convert.ToString(child13Row.Item("Warehouse"))
                                                                labCost = Convert.ToDecimal(child13Row.Item("labCost"))

                                                                'GET BUDGET AMOUNT
                                                                Dim budRow13 As DataRow = getBudgetPrice(compCode)

                                                                PriceBudJPY = 0
                                                                PriceBudUSD = 0
                                                                PriceBudPHP = 0

                                                                If budRow13 IsNot Nothing Then
                                                                    PriceBudJPY = Convert.ToDecimal(budRow13.Item("JPY"))
                                                                    PriceBudUSD = Convert.ToDecimal(budRow13.Item("USD"))
                                                                    PriceBudPHP = Convert.ToDecimal(budRow13.Item("PHP"))
                                                                End If

                                                                'GET ACTUAL AMOUNT
                                                                Dim actRow13 As DataRow = getActualPrice(compCode)

                                                                PriceActJPY = 0
                                                                PriceActUSD = 0
                                                                PriceActPHP = 0

                                                                If actRow13 IsNot Nothing Then
                                                                    PriceActJPY = Convert.ToDecimal(actRow13.Item("JPY"))
                                                                    PriceActUSD = Convert.ToDecimal(actRow13.Item("USD"))
                                                                    PriceActPHP = Convert.ToDecimal(actRow13.Item("PHP"))
                                                                End If

                                                                If compCode.Contains("Assy Cost") Then
                                                                    tempTable2.Rows.Add(father, subParent, compCode, labCost)
                                                                End If
                                                                testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                                If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                                                                    'MsgBox(compDescription)
                                                                    If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                                                        If checkExists(tempTable, compCode) = False Then

                                                                            'GET SAP AVG PRICE
                                                                            SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                                                            tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                                        End If
                                                                    End If

                                                                End If

                                                                Dim child13Qty As Decimal = Convert.ToDecimal(child13Row.Item("Quantity"))
                                                                Dim isChild13None As Boolean

                                                                If (Not child13Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "WP") Or (Not child13Qty = 1 And Microsoft.VisualBasic.Left(compCode, 2) = "wp") Or isChild12None Then
                                                                    isChild13None = True
                                                                    child13Qty = quantity
                                                                Else
                                                                    isChild13None = False
                                                                End If

                                                                Dim dtGetChild14 As DataTable
                                                                If isChild13None = False Then
                                                                    dtGetChild14 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr, 
                                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * T1.Quantity ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE T2.U_OB_LabCost * T1.Quantity END END AS FLOAT), 5) AS labAmount,
                                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END
                                                                                                        +
                                                                                                        CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * T1.Quantity) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                                        '15' AS fldDepth 
                                                                                                        From ITT1 T1
                                                                                                        LEFT Join OITM T2 ON T1.Code = T2.ItemCode
                                                                                                        Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                                                Else
                                                                    dtGetChild14 = SAP.fetchSapDbTable("SELECT T1.Code, T1.Warehouse, ROUND(CAST(T1.Quantity * " & child13Qty & " AS FLOAT), 5) AS Quantity, T1.Currency, T2.ItemName, T2.BuyUnitMsr,
                                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN T2.U_OB_MatCost IS NULL THEN 0 ELSE T2.U_OB_MatCost END END AS FLOAT), 5) AS matCost,
                                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price ELSE CASE WHEN T2.U_OB_LabCost IS NULL THEN 0 ELSE T2.U_OB_LabCost END END AS FLOAT), 5) AS labCost,
                                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child13Qty & " AS FLOAT), 5) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child13Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS matAmount,
                                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN T1.Price * (T1.Quantity * " & child13Qty & ") ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child13Qty & ")) IS NULL THEN 0 ELSE T2.U_OB_LabCost * (T1.Quantity * " & child13Qty & ") END END AS FLOAT), 5) AS labAmount,
                                                                                                        ROUND(CAST(CASE WHEN T1.Code = 'Assy Cost' THEN 0 ELSE CASE WHEN (T2.U_OB_MatCost * (T1.Quantity * " & child13Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_MatCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child13Qty & " AS FLOAT), 5) END END
                                                                                                        +
                                                                                                        CASE WHEN T1.Code = 'Assy Cost' THEN ROUND(CAST(T1.Price AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child13Qty & " AS FLOAT), 5) ELSE CASE WHEN (T2.U_OB_LabCost * (T1.Quantity * " & child13Qty & ")) IS NULL THEN 0 ELSE ROUND(CAST(T2.U_OB_LabCost AS FLOAT), 5) * ROUND(CAST(T1.Quantity * " & child13Qty & " AS FLOAT), 5) END END AS FLOAT), 5) AS totalAmount,
                                                                                                        '10' AS fldDepth
                                                                                                        From ITT1 T1
                                                                                                        LEFT Join OITM T2 ON T1.Code = T2.ItemCode 
                                                                                                        Where T1.Father = '" & compCode & "' ORDER BY T1.Code ASC")
                                                                End If

                                                                For Each child14Row As DataRow In dtGetChild14.Rows

                                                                    subParent = Convert.ToString(child13Row.Item("Code"))
                                                                    compCode = Convert.ToString(child14Row.Item("Code"))
                                                                    compDescription = Convert.ToString(child14Row.Item("ItemName"))
                                                                    quantity = Convert.ToDecimal(child14Row.Item("Quantity"))
                                                                    unit = Convert.ToString(child14Row.Item("BuyUnitMsr"))
                                                                    whse = Convert.ToString(child14Row.Item("Warehouse"))
                                                                    labCost = Convert.ToDecimal(child14Row.Item("labCost"))

                                                                    'GET BUDGET AMOUNT
                                                                    Dim budRow14 As DataRow = getBudgetPrice(compCode)

                                                                    PriceBudJPY = 0
                                                                    PriceBudUSD = 0
                                                                    PriceBudPHP = 0

                                                                    If budRow14 IsNot Nothing Then
                                                                        PriceBudJPY = Convert.ToDecimal(budRow14.Item("JPY"))
                                                                        PriceBudUSD = Convert.ToDecimal(budRow14.Item("USD"))
                                                                        PriceBudPHP = Convert.ToDecimal(budRow14.Item("PHP"))
                                                                    End If

                                                                    'GET ACTUAL AMOUNT
                                                                    Dim actRow14 As DataRow = getActualPrice(compCode)

                                                                    PriceActJPY = 0
                                                                    PriceActUSD = 0
                                                                    PriceActPHP = 0

                                                                    If actRow14 IsNot Nothing Then
                                                                        PriceActJPY = Convert.ToDecimal(actRow14.Item("JPY"))
                                                                        PriceActUSD = Convert.ToDecimal(actRow14.Item("USD"))
                                                                        PriceActPHP = Convert.ToDecimal(actRow14.Item("PHP"))
                                                                    End If

                                                                    If compCode.Contains("Assy Cost") Then
                                                                        tempTable2.Rows.Add(father, subParent, compCode, labCost)
                                                                    End If
                                                                    testTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                                    If compCode.Contains("RM") Or compCode.Contains("rm") Or compCode.Contains("Rm") Or compCode.Contains("rM") Then
                                                                        'MsgBox(compDescription)
                                                                        If compDescription.Contains("Runner") = False And compDescription.Contains("runner") = False And compDescription.Contains("RUNNER") = False And compDescription.Contains("Recycled") = False And compDescription.Contains("recycled") = False And compDescription.Contains("RECYCLED") = False And compCode.Contains("NCV") = False And compCode.Contains("ncv") = False And compCode.Contains("Ncv") = False Then
                                                                            If checkExists(tempTable, compCode) = False Then

                                                                                'GET SAP AVG PRICE
                                                                                SAPAvgPrice = getSAPAvgPrice(compCode, whse)

                                                                                tempTable.Rows.Add(father, fatherPartName, subParent, model, getMType(compCode), compCode, compDescription, whse, getSupplier(compCode), quantity, unit, latestDemand, PriceBudJPY, PriceBudUSD, PriceBudPHP, PriceActJPY, PriceActUSD, PriceActPHP, SAPAvgPrice, customer, curreny, salesPrice, packCost, shipCost, depCost, FAScode)
                                                                            End If
                                                                        End If

                                                                    End If

                                                                Next

                                                            Next

                                                        Next

                                                    Next

                                                Next

                                            Next

                                        Next

                                    Next

                                Next

                            Next

                        Next

                    Next

                Next

            Next

        Next

        MsgBox(tempTable2.Rows.Count.ToString & " " & tempTable.Rows.Count.ToString)

        For Each row As DataRow In tempTable2.Rows

            KillSwitch.addPriceRep2(
                                   Convert.ToString(row.Item("fldParent")),
                                   Convert.ToString(row.Item("fldSubParent")),
                                   Convert.ToString(row.Item("fldCode")),
                                   Convert.ToDecimal(row.Item("fldLabCost"))
                                  )

        Next
        'MsgBox(tempTable.Rows.Count.ToString)
        For Each row As DataRow In tempTable.Rows

            KillSwitch.addPriceRep(
                                   Convert.ToString(row.Item("fldParent")),
                                   Convert.ToString(row.Item("fldFatherPartName")),
                                   Convert.ToString(row.Item("fldSubParent")),
                                   Convert.ToString(row.Item("fldModel")),
                                   Convert.ToString(row.Item("fldMatType")),
                                   Convert.ToString(row.Item("fldCode")),
                                   Convert.ToString(row.Item("fldCompDescription")),
                                   Convert.ToString(row.Item("fldWhse")),
                                   Convert.ToString(row.Item("fldSupplier")),
                                  getTotalUsage(testTable, Convert.ToString(row.Item("fldCode"))),
                                   Convert.ToString(row.Item("fldUnit")),
                                   Convert.ToDecimal(row.Item("fldLatestDemand")),
                                   Convert.ToDecimal(row.Item("fldPriceBudJPY")),
                                   Convert.ToDecimal(row.Item("fldPriceBudUSD")),
                                   Convert.ToDecimal(row.Item("fldPriceBudPHP")),
                                   Convert.ToDecimal(row.Item("fldPriceActJPY")),
                                   Convert.ToDecimal(row.Item("fldPriceActUSD")),
                                   Convert.ToDecimal(row.Item("fldPriceActPHP")),
                                   Convert.ToDecimal(row.Item("fldSAPAvgPrice")),
                                   Convert.ToString(row.Item("fldCustomer")),
                                   Convert.ToString(row.Item("fldCurrency")),
                                   Convert.ToDecimal(row.Item("fldSalesPrice")),
                                   Convert.ToDecimal(row.Item("fldPackCost")),
                                   Convert.ToDecimal(row.Item("fldShipCost")),
                                   Convert.ToDecimal(row.Item("fldDepCost")),
                                   Convert.ToString(row.Item("fldFAScode"))
                                  )

        Next

        'RadGridView1.DataSource = testTable
    End Sub

    Private Function checkExists(ByVal tbl As DataTable, ByVal code As String)

        For Each row As DataRow In tbl.Rows

            If code = row.Item("fldCode") Then
                Return True

                Exit Function
            End If

        Next

        Return False
    End Function

    Private Function getTotalUsage(ByVal tempTable As DataTable, ByVal itemCode As String) As Decimal
        getTotalUsage = 0

        Dim result = (From T0 In tempTable.AsEnumerable
                      Where T0("fldCode") = itemCode
                      Group By Keys = New With {
                            Key .fldCode = T0("fldCode")
                        } Into G1 = Group
                      Select New With {
                            .usage = G1.Sum(Function(x) x.Field(Of Decimal)("fldQuantity"))
                        }).ToList

        Dim dt As DataTable = Slipknot.convertToDatatable(result)

        If dt.Rows.Count > 0 Then

            getTotalUsage = Convert.ToDecimal(dt.Rows(0).Item("usage"))

        End If

        Return getTotalUsage
    End Function

    Private Function getMType(ByVal code As String) As String

        getMType = String.Empty

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldMType FROM dbUnitPriceMonitoring.tbPurchasePriceMaster WHERE fldPartNo = '" & code & "' LIMIT 1")

        If row IsNot Nothing Then
            getMType = row.Item("fldMType").ToString
        End If

        Return getMType
    End Function

    Private Function getSupplier(ByVal code As String) As String

        getSupplier = String.Empty

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT T1.fldInfoName 
                                                       FROM dbUnitPriceMonitoring.tbPurchasePriceMaster T0 
                                                       LEFT JOIN dbUnitPriceMonitoring.tbPurchasePriceSupplier T1 ON T0.fldSuppID = T1.fldID 
                                                       WHERE T0.fldPartNo = '" & code & "' LIMIT 1")

        If row IsNot Nothing Then
            getSupplier = row.Item("fldInfoName").ToString
        End If

        Return getSupplier
    End Function

    Private Function getBudgetPrice(ByVal code As String) As DataRow

        Dim dt As New DataTable
        dt.Columns.Add("JPY", GetType(Decimal))
        dt.Columns.Add("USD", GetType(Decimal))
        dt.Columns.Add("PHP", GetType(Decimal))

        getBudgetPrice = Nothing

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT  
                                                       T1.fldConvertedPrice AS fldPrice,
                                                       T1.fldCurrency
                                                       FROM dbUnitPriceMonitoring.tbPurchasePriceMaster T0
                                                       INNER JOIN dbUnitPriceMonitoring.tblBudgetPricePurchase T1 ON T0.fldID = T1.fldPartID
                                                       WHERE T0.fldPartNo = '" & code & "' ORDER BY T1.fldEffDate DESC LIMIT 1")

        If row IsNot Nothing Then

            Select Case Convert.ToString(row.Item("fldCurrency"))
                Case "JPY"

                    If IsDBNull(row.Item("fldPrice")) Then
                        dt.Rows.Add(0, 0, 0)
                    Else
                        dt.Rows.Add(Convert.ToDecimal(row.Item("fldPrice")), 0, 0)
                    End If

                Case "USD"

                    If IsDBNull(row.Item("fldPrice")) Then
                        dt.Rows.Add(0, 0, 0)
                    Else
                        dt.Rows.Add(0, Convert.ToDecimal(row.Item("fldPrice")), 0)
                    End If

                Case "PHP"

                    If IsDBNull(row.Item("fldPrice")) Then
                        dt.Rows.Add(0, 0, 0)
                    Else
                        dt.Rows.Add(0, 0, Convert.ToDecimal(row.Item("fldPrice")))
                    End If

            End Select

            getBudgetPrice = dt.Rows(0)

        End If

        Return getBudgetPrice
    End Function

    Private Function getFGCurrency(ByVal parent As String) As DataRow
        getFGCurrency = Nothing

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT 
                                                     A.fldPrice,
                                                        A.fldCurrency,
                                                        B.fldFAScode
                                                        FROM 
                                                        dbUnitPriceMonitoring.tblSellingPrice A 
                                                        LEFT JOIN dbUnitPriceMonitoring.tblSellingPriceMaster B 
                                                        ON A.fldPartID = B.fldID 
                                                        WHERE 
                                                        B.fldPartNo = '" & parent & "' 
                                                        AND 
                                                        (SELECT fldID FROM dbUnitPriceMonitoring.tblSellingPriceCustomer WHERE fldID = B.fldCustID) = B.fldCustID
                                                        ORDER BY A.fldEffDateFrom DESC
                                                        LIMIT 1
                                                        ")

        If row IsNot Nothing Then
            getFGCurrency = row
        End If

        Return getFGCurrency
    End Function

    Private Function getOthCosts(ByVal parent As String) As DataRow

        getOthCosts = Nothing

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldPackCost, fldShipCost, fldDepCost FROM tblItemCost WHERE fldNewItemCode = '" & parent & "' ORDER BY fldEffectDate DESC LIMIT 1")

        If row IsNot Nothing Then
            getOthCosts = row
        End If

        Return getOthCosts
    End Function

    Private Function getActualPrice(ByVal code As String) As DataRow

        Dim dt As New DataTable
        dt.Columns.Add("JPY", GetType(Decimal))
        dt.Columns.Add("USD", GetType(Decimal))
        dt.Columns.Add("PHP", GetType(Decimal))

        getActualPrice = Nothing

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT  
                                                       T1.fldConvertedPrice AS fldPrice,
                                                       T1.fldCurrency
                                                       FROM dbUnitPriceMonitoring.tbPurchasePriceMaster T0
                                                       INNER JOIN dbUnitPriceMonitoring.tblPurchasePrice T1 ON T0.fldID = T1.fldPartID
                                                       WHERE T1.fldEffDateFrom <= '" & dtpAsOf.Value.ToString("yyyy-MM-dd") & "' AND T0.fldPartNo = '" & code & "' ORDER BY T1.fldEffDateFrom DESC LIMIT 1")

        If row IsNot Nothing Then

            Select Case Convert.ToString(row.Item("fldCurrency"))
                Case "JPY"

                    If IsDBNull(row.Item("fldPrice")) Then
                        dt.Rows.Add(0, 0, 0)
                    Else
                        dt.Rows.Add(Convert.ToDecimal(row.Item("fldPrice")), 0, 0)
                    End If

                Case "USD"

                    If IsDBNull(row.Item("fldPrice")) Then
                        dt.Rows.Add(0, 0, 0)
                    Else
                        dt.Rows.Add(0, Convert.ToDecimal(row.Item("fldPrice")), 0)
                    End If

                Case "PHP"

                    If IsDBNull(row.Item("fldPrice")) Then
                        dt.Rows.Add(0, 0, 0)
                    Else
                        dt.Rows.Add(0, 0, Convert.ToDecimal(row.Item("fldPrice")))
                    End If

            End Select

            getActualPrice = dt.Rows(0)

        End If

        Return getActualPrice
    End Function

    Private Sub FrmReportGen_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        seUSDBudget.Value = My.Settings.setUSDBudForex
        seUSDActual.Value = My.Settings.setUSDActForex
        sePHPBudget.Value = My.Settings.setPHPBudForex
        sePHPActual.Value = My.Settings.setPHPActForex

        seSRCBudget.Value = My.Settings.setSRCBudget
        seSRCActual.Value = My.Settings.setSRCActual
        seBSSBudget.Value = My.Settings.setBSSBudget
        seBSSActual.Value = My.Settings.setBSSActual

        dtpAsOf.Format = DateTimePickerFormat.Custom
        dtpAsOf.CustomFormat = "MMM dd, yyyy"
        dtpAsOf.Value = Today

        dtpCutOffYear.Format = DateTimePickerFormat.Custom
        dtpCutOffYear.CustomFormat = "yyyy"
        dtpCutOffYear.Value = Today
        dtpCutOffYear.ShowUpDown = True

        loadAllWarehouse()
        loadItems()
        readyGrid()
    End Sub

    Private Sub loadItems()

        dtItems = SAP.fetchSapDbTable("SELECT 
                                    T0.ItemCode, 
                                    T0.ItemName,
                                    T1.WhsCode,
                                    (SELECT TOP 1 WhsName FROM OWHS WHERE WhsCode = T1.WhsCode) AS warehouse
                                    FROM 
                                    dbo.OITM T0
                                    LEFT JOIN OITW T1 ON T0.ItemCode = T1.ItemCode        
                                    WHERE 
                                    T0.ItemCode LIKE '%" & ddCat.Text & "%'       
                                    ORDER BY 
                                    T0.ItemCode")

        Dim ItemCode As New GridViewTextBoxColumn("Item Code")
        ItemCode.FieldName = "ItemCode"
        ItemCode.Width = 160
        mcbItems.MultiColumnComboBoxElement.Columns.Add(ItemCode)

        Dim ItemName As New GridViewTextBoxColumn("Part Name")
        ItemName.FieldName = "ItemName"
        ItemName.Width = 200
        mcbItems.MultiColumnComboBoxElement.Columns.Add(ItemName)

        Dim warehouse As New GridViewTextBoxColumn("Warehouse")
        warehouse.FieldName = "warehouse"
        warehouse.Width = 150
        mcbItems.MultiColumnComboBoxElement.Columns.Add(warehouse)

        Dim WhsCode As New GridViewTextBoxColumn("Whse Code")
        WhsCode.FieldName = "WhsCode"
        WhsCode.Width = 100
        mcbItems.MultiColumnComboBoxElement.Columns.Add(WhsCode)

        'mcbItems.DataSource = dtItems

        'mcbItems.ValueMember = "ItemCode"
        'mcbItems.DisplayMember = "ItemCode"
        'mcbItems.MultiColumnComboBoxElement.DropDownWidth = 600
        'mcbItems.AutoFilter = True

        'Dim compositeFilter As New CompositeFilterDescriptor()
        'Dim filterCode As New FilterDescriptor("ItemCode", FilterOperator.Contains, "")
        'Dim filterName As New FilterDescriptor("ItemName", FilterOperator.Contains, "")
        'compositeFilter.FilterDescriptors.Add(filterCode)
        'compositeFilter.FilterDescriptors.Add(filterName)
        'compositeFilter.LogicalOperator = FilterLogicalOperator.[Or]
        'Me.mcbItems.EditorControl.FilterDescriptors.Add(compositeFilter)

        finalizeLatestItems()
    End Sub

    Private Sub loadAllWarehouse()

        Dim temp As New DataTable
        temp.Columns.Add("WhsCode", GetType(String))
        temp.Columns.Add("WhsName", GetType(String))

        temp.Rows.Add("All", "All")

        Dim dt As DataTable = SAP.fetchSapDbTable("SELECT 
                                    T0.WhsCode, 
                                    T0.WhsName
                                    FROM 
                                    dbo.OWHS T0")

        dt.Merge(temp, False)

        Dim WhsName As New GridViewTextBoxColumn("Warehouse Name")
        WhsName.FieldName = "WhsName"
        WhsName.Width = 200
        mcbFilter.MultiColumnComboBoxElement.Columns.Add(WhsName)

        Dim code As New GridViewTextBoxColumn("Code")
        code.FieldName = "WhsCode"
        code.Width = 80
        mcbFilter.MultiColumnComboBoxElement.Columns.Add(code)

        mcbFilter.DataSource = dt
        mcbFilter.ValueMember = "WhsCode"
        mcbFilter.DisplayMember = "WhsName"
        mcbFilter.MultiColumnComboBoxElement.DropDownWidth = 400
        mcbFilter.AutoFilter = True

        mcbFilter.SelectedValue = "All"

    End Sub

    Private Sub readyGrid()

        Dim fldItemCode As New GridViewTextBoxColumn("Item Code")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 150
        gvItems.Columns.Add(fldItemCode)

        Dim fldItemName As New GridViewTextBoxColumn("Item Name")
        fldItemName.FieldName = "fldItemName"
        fldItemName.Width = 300
        gvItems.Columns.Add(fldItemName)

        gvItems.ReadOnly = True
        gvItems.AllowAddNewRow = False
        gvItems.EnableAlternatingRowColor = False
        gvItems.ShowFilteringRow = False
        gvItems.ShowGroupPanel = False

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If mcbItems.SelectedIndex <> -1 Then

            Dim itemCode As String = Convert.ToString(mcbItems.EditorControl.CurrentRow.Cells("ItemCode").Value)
            Dim itemName As String = Convert.ToString(mcbItems.EditorControl.CurrentRow.Cells("ItemName").Value)

            If checkIfExistsInGrid(itemCode) = False Then
                gvItems.Rows.Add(itemCode, itemName)
            End If

        End If

    End Sub

    Private Function checkIfExistsInGrid(ByVal code As String) As Boolean

        For Each row As GridViewRowInfo In gvItems.Rows

            If Convert.ToString(row.Cells("fldItemCode").Value) = code Then
                Return True

                Exit Function
            End If

        Next

        Return False
    End Function

    Private Function getLatestDemand(ByVal code As String) As Decimal

        getLatestDemand = 0

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldQuantity FROM tblLatestDemand WHERE fldNewItemCode = '" & code & "'")

        If row IsNot Nothing Then
            getLatestDemand = Convert.ToDecimal(row.Item("fldQuantity"))
        End If

        Return getLatestDemand
    End Function

    Private Function getSAPAvgPrice(ByVal code As String, ByVal whse As String) As Decimal

        getSAPAvgPrice = 0

        Dim row As DataTable = SAP.fetchSapDbTable("SELECT TOP 1 AvgPrice FROM OITW WHERE ItemCode = '" & code & "' AND WhsCode = '" & whse & "' ")

        If row.Rows.Count > 0 Then
            getSAPAvgPrice = Convert.ToDecimal(row.Rows(0).Item("AvgPrice"))
        End If

        Return getSAPAvgPrice

    End Function

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        gvItems.CurrentRow.Delete()
    End Sub

    Private Sub btnAddAll_Click(sender As Object, e As EventArgs) Handles btnAddAll.Click

        For Each row As DataRow In dtItems.Rows

            Dim itemCode As String = Convert.ToString(row.Item("ItemCode"))
            Dim itemName As String = Convert.ToString(row.Item("ItemName"))

            If checkIfExistsInGrid(itemCode) = False Then
                gvItems.Rows.Add(itemCode, itemName)
            End If

        Next

    End Sub

    Private itemCode As String = String.Empty
    Private itemName As String = String.Empty

    Private Sub bwAdder_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwAdder.DoWork

        For counter As Integer = 0 To dtItems.Rows.Count - 1

            itemCode = Convert.ToString(dtItems.Rows(counter).Item("ItemCode"))
            itemName = Convert.ToString(dtItems.Rows(counter).Item("ItemName"))

            Dim percent As Double = counter / dtItems.Rows.Count * 100
            lineNo = counter
            RadProgressBar1.Text = "Saving..."
            bwAdder.ReportProgress(Convert.ToInt32(percent))
            Threading.Thread.Sleep(delay)

        Next

    End Sub

    Private Sub bwAdder_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwAdder.ProgressChanged

        If checkIfExistsInGrid(itemCode) = False Then
            gvItems.Rows.Add(itemCode, itemName)
        End If

        RadProgressBar1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub test123()

        Dim code As String = String.Empty

        For counter As Integer = 0 To gvItems.Rows.Count - 1

            code = Convert.ToString(gvItems.Rows(counter).Cells("fldItemCode").Value)

            generateData(code)

        Next

    End Sub

    Private Sub bwAdder_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwAdder.RunWorkerCompleted
        RadProgressBar1.Text = "Done"
        RadProgressBar1.Value1 = 100
    End Sub

    Private Sub bwGenerate_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwGenerate.DoWork

        Dim code As String = String.Empty

        For counter As Integer = 0 To gvItems.Rows.Count - 1

            code = Convert.ToString(gvItems.Rows(counter).Cells("fldItemCode").Value)

            generateData(code)

            Dim percent As Double = counter / gvItems.Rows.Count * 100
            lineNo = counter
            RadProgressBar1.Text = "Processing..."
            bwGenerate.ReportProgress(Convert.ToInt32(percent))
            Threading.Thread.Sleep(delay)

        Next


    End Sub

    Private Sub bwGenerate_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwGenerate.ProgressChanged
        gvItems.CurrentRow = gvItems.Rows(lineNo)
        'gvItems.CurrentRow.Cells(0).Value = lineStat
        'gvEmpPool.CurrentRow.Cells("fldWarning").Value = errorMessage

        RadProgressBar1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwGenerate_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwGenerate.RunWorkerCompleted

        RadProgressBar1.Text = "Done"
        RadProgressBar1.Value1 = 100

        'RadMessageBox.Show("Data collection completed", "Info", MessageBoxButtons.OK, RadMessageIcon.Info)

        'Slipknot.addReportParameter("parUser", Convert.ToString(currentUser.Item("fldUsername")))
        'Slipknot.addReportParameter("parUSDBudForex", seUSDBudget.Value)
        'Slipknot.addReportParameter("parUSDActForex", seUSDActual.Value)
        'Slipknot.addReportParameter("parPHPBudForex", sePHPBudget.Value)
        'Slipknot.addReportParameter("parPHPActForex", sePHPActual.Value)
        'Slipknot.addReportParameter("parSRCBudget", seSRCBudget.Value)
        'Slipknot.addReportParameter("parSRCActual", seSRCActual.Value)
        'Slipknot.addReportParameter("parBSSBudget", seBSSBudget.Value)
        'Slipknot.addReportParameter("parBSSActual", seBSSActual.Value)

        'reportType = 18
        'Dim frm As New FrmReport
        'frm.Show()

    End Sub

    Private Sub btnClearAll_Click(sender As Object, e As EventArgs) Handles btnClearAll.Click
        gvItems.Rows.Clear()
    End Sub

    Private Sub finalizeLatestItems()

        Dim result = (From T0 In dtItems.AsEnumerable
                      Select New With {
                                .ItemCode = T0("ItemCode"),
                                .ItemName = T0("ItemName"),
                                .WhsCode = T0("WhsCode"),
                                .warehouse = T0("warehouse"),
                                .latestPartNo = getLatestPartNo(.ItemCode)
                           }).ToList

        Dim dt As DataTable = Slipknot.convertToDatatable(result)

        'Dim result2 = (From T0 In dt.AsEnumerable
        '               Group By Keys = New With {
        '                    Key .latestPartNo = T0("latestPartNo")
        '                } Into G1 = Group
        '               Select New With {
        '                       .exItemCode = G1.FirstOrDefault.Field(Of String)("ItemCode"),
        '                       .ItemName = G1.FirstOrDefault.Field(Of String)("ItemName"),
        '                       .WhsCode = G1.FirstOrDefault.Field(Of String)("WhsCode"),
        '                       .warehouse = G1.FirstOrDefault.Field(Of String)("warehouse"),
        '                       .ItemCode = G1.FirstOrDefault.Field(Of String)("latestPartNo")
        '                      }).ToList

        Dim result2 = (From T0 In dt.AsEnumerable
                       Group By Keys = New With {
                            Key .latestPartNo = T0("latestPartNo")
                        } Into G1 = Group
                       Select New With {
                               .exItemCode = G1.LastOrDefault.Field(Of String)("ItemCode"),
                               .ItemName = G1.LastOrDefault.Field(Of String)("ItemName"),
                               .WhsCode = G1.LastOrDefault.Field(Of String)("WhsCode"),
                               .warehouse = G1.LastOrDefault.Field(Of String)("warehouse"),
                               .ItemCode = G1.LastOrDefault.Field(Of String)("latestPartNo")
                              }).ToList

        dtItems = Slipknot.convertToDatatable(result2)

        mcbItems.DataSource = dtItems

        mcbItems.ValueMember = "ItemCode"
        mcbItems.DisplayMember = "ItemCode"
        mcbItems.MultiColumnComboBoxElement.DropDownWidth = 600
        mcbItems.AutoFilter = True

        Dim compositeFilter As New CompositeFilterDescriptor()
        Dim filterCode As New FilterDescriptor("ItemCode", FilterOperator.Contains, "")
        Dim filterName As New FilterDescriptor("ItemName", FilterOperator.Contains, "")
        compositeFilter.FilterDescriptors.Add(filterCode)
        compositeFilter.FilterDescriptors.Add(filterName)
        compositeFilter.LogicalOperator = FilterLogicalOperator.[Or]
        Me.mcbItems.EditorControl.FilterDescriptors.Add(compositeFilter)
    End Sub

    Private Function getLatestPartNo(ByVal itemCode As String) As String

        getLatestPartNo = itemCode

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT 
                                                      T0.fldItemCode, 
                                                      T0.fldCustomerCode, 
                                                      (SELECT fldNewItemCode FROM dbMIA.tblPartNoHistory WHERE fldItemCode = T0.fldItemCode AND fldCustomerCode = T0.fldCustomerCode AND DATE_FORMAT(fldEffectivityDate, '%Y') <= '" & dtpCutOffYear.Value.ToString("yyyy") & "' ORDER BY fldEffectivityDate DESC LIMIT 1) AS finItemCode
                                                      FROM 
                                                      dbMIA.tblPartNoHistory T0 
                                                      WHERE 
                                                      T0.fldNewItemCode = '" & itemCode & "' ")

        'Dim row As DataRow = Slipknot.rowSelectManual("SELECT 
        '                                               T0.fldItemCode, 
        '                                               T0.fldCustomerCode, 
        '                                               (SELECT fldNewItemCode FROM dbMIA.tblPartNoHistory WHERE fldNewItemCode = T0.fldItemCode LIMIT 1) AS finItemCode
        '                                               FROM 
        '                                               dbMIA.tblPartNoHistory T0 
        '                                               WHERE 
        '                                               T0.fldNewItemCode = '" & itemCode & "' ")

        If row IsNot Nothing Then
            getLatestPartNo = Convert.ToString(row.Item("finItemCode"))
        End If

        Return getLatestPartNo
    End Function

    Private Function getCustomer(ByVal parentCode As String) As String

        getCustomer = String.Empty

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT T1.fldCustomerName FROM dbMIA.tblPartNoHistory T0 LEFT JOIN dbMIA.tblCustomer T1 ON T0.fldCustomerCode = T1.fldCustomerCode WHERE T0.fldNewItemCode = '" & parentCode & "'")

        If row IsNot Nothing Then

            getCustomer = Convert.ToString(row.Item("fldCustomerName"))

        End If

        Return getCustomer
    End Function

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click

        If Convert.ToString(mcbFilter.SelectedValue) = "All" Then
            dtItems = SAP.fetchSapDbTable("SELECT 
                                    T0.ItemCode, 
                                    T0.ItemName,
                                    T1.WhsCode,
                                    (SELECT TOP 1 WhsName FROM OWHS WHERE WhsCode = T1.WhsCode) AS warehouse
                                    FROM 
                                    dbo.OITM T0
                                    LEFT JOIN OITW T1 ON T0.ItemCode = T1.ItemCode
                                    WHERE 
                                    T0.ItemCode LIKE '%" & ddCat.Text & "%'
                                    ORDER BY 
                                    T0.ItemCode")
        Else
            dtItems = SAP.fetchSapDbTable("SELECT 
                                    T0.ItemCode, 
                                    T0.ItemName,
                                    T1.WhsCode,
                                    (SELECT TOP 1 WhsName FROM OWHS WHERE WhsCode = T1.WhsCode) AS warehouse
                                    FROM 
                                    dbo.OITM T0
                                    LEFT JOIN OITW T1 ON T0.ItemCode = T1.ItemCode
                                    WHERE 
                                    T0.ItemCode LIKE '%" & ddCat.Text & "%' AND T1.WhsCode = '" & mcbFilter.SelectedValue & "'
                                    ORDER BY 
                                    T0.ItemCode")
        End If

        'mcbItems.DataSource = dtItems

        'mcbItems.ValueMember = "ItemCode"
        'mcbItems.DisplayMember = "ItemCode"
        'mcbItems.MultiColumnComboBoxElement.DropDownWidth = 600
        'mcbItems.AutoFilter = True

        'Dim compositeFilter As New CompositeFilterDescriptor()
        'Dim filterCode As New FilterDescriptor("ItemCode", FilterOperator.Contains, "")
        'Dim filterName As New FilterDescriptor("ItemName", FilterOperator.Contains, "")
        'compositeFilter.FilterDescriptors.Add(filterCode)
        'compositeFilter.FilterDescriptors.Add(filterName)
        'compositeFilter.LogicalOperator = FilterLogicalOperator.[Or]
        'Me.mcbItems.EditorControl.FilterDescriptors.Add(compositeFilter)

        finalizeLatestItems()

    End Sub

    Private Sub btnShowReport_Click(sender As Object, e As EventArgs) Handles btnShowReport.Click

        Slipknot.addReportParameter("parUser", Convert.ToString(currentUser.Item("fldUsername")))
        Slipknot.addReportParameter("parUSDBudForex", seUSDBudget.Value)
        Slipknot.addReportParameter("parUSDActForex", seUSDActual.Value)
        Slipknot.addReportParameter("parPHPBudForex", sePHPBudget.Value)
        Slipknot.addReportParameter("parPHPActForex", sePHPActual.Value)
        Slipknot.addReportParameter("parSRCBudget", seSRCBudget.Value)
        Slipknot.addReportParameter("parSRCActual", seSRCActual.Value)
        Slipknot.addReportParameter("parBSSBudget", seBSSBudget.Value)
        Slipknot.addReportParameter("parBSSActual", seBSSActual.Value)

        If ddReportName.Text = "All" Then

            reportType = 18

        Else

            reportType = 19

        End If

        Dim frm As New FrmReport
        frm.Show()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If RadGridView1.ChildRows.Count > 0 Then

            Dim spreadStreamExport As New GridViewSpreadStreamExport(Me.RadGridView1)
            spreadStreamExport.HiddenColumnOption = HiddenOption.DoNotExport
            spreadStreamExport.HiddenRowOption = HiddenOption.DoNotExport

            SaveFileDialog1.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*"
            SaveFileDialog1.FilterIndex = 1
            SaveFileDialog1.RestoreDirectory = True

            If SaveFileDialog1.ShowDialog = DialogResult.OK Then
                AddHandler spreadStreamExport.AsyncExportProgressChanged, AddressOf SpreadStreamExport_AsyncExportProgressChanged
                AddHandler spreadStreamExport.AsyncExportCompleted, AddressOf SpreadStreamExport_AsyncExportCompleted
                spreadStreamExport.RunExportAsync(SaveFileDialog1.FileName, New SpreadStreamExportRenderer())
            End If

        End If
    End Sub
    Private Sub SpreadStreamExport_AsyncExportCompleted(ByVal sender As Object, ByVal e As AsyncCompletedEventArgs)
        RadMessageBox.Show("Export Completed", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)
    End Sub

    Private Sub SpreadStreamExport_AsyncExportProgressChanged(ByVal sender As Object, ByVal e As ProgressChangedEventArgs)
        RadProgressBar1.Text = e.ProgressPercentage & "%"
        RadProgressBar1.Value1 = e.ProgressPercentage
    End Sub
End Class
