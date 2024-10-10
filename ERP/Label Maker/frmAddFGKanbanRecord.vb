Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export

Public Class frmAddFGKanbanRecord

    Private Sub frmAddRecord_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        readyGrid()

    End Sub

    Private Sub readyGrid()
        Dim fldIdColumn As New GridViewDecimalColumn("ID")
        fldIdColumn.FieldName = "fldId"
        fldIdColumn.IsVisible = False
        fldIdColumn.ReadOnly = True
        gvRecords.Columns.Add(fldIdColumn)

        Dim fldCustomerPartNoColumn As New GridViewTextBoxColumn("Customer Part No.")
        fldCustomerPartNoColumn.FieldName = "fldCustomerPartNo"
        fldCustomerPartNoColumn.Width = 120
        fldCustomerPartNoColumn.ReadOnly = True
        gvRecords.Columns.Add(fldCustomerPartNoColumn)

        Dim fldItemCode As New GridViewTextBoxColumn("FEAP Part No.")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 130
        fldItemCode.ReadOnly = True
        gvRecords.Columns.Add(fldItemCode)

        Dim fldPartnameColumn As New GridViewTextBoxColumn("Partname")
        fldPartnameColumn.FieldName = "fldPartname"
        fldPartnameColumn.Width = 200
        fldPartnameColumn.ReadOnly = True
        gvRecords.Columns.Add(fldPartnameColumn)

        Dim codeID As New GridViewTextBoxColumn("Customer Code")
        codeID.FieldName = "codeID"
        codeID.Width = 130
        codeID.IsVisible = False
        codeID.ReadOnly = True
        gvRecords.Columns.Add(codeID)

        Dim fldCustomerCode As New GridViewTextBoxColumn("FSIB Customer Code")
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.Width = 130
        fldCustomerCode.IsVisible = False
        fldCustomerCode.ReadOnly = True
        gvRecords.Columns.Add(fldCustomerCode)

        Dim customerName As New GridViewTextBoxColumn("Customer")
        customerName.FieldName = "customerName"
        customerName.Width = 130
        customerName.ReadOnly = True
        gvRecords.Columns.Add(customerName)

        Dim fldModelCodeColumn As New GridViewTextBoxColumn("Model Code")
        fldModelCodeColumn.FieldName = "fldModelCode"
        fldModelCodeColumn.Width = 100
        fldModelCodeColumn.ReadOnly = True
        gvRecords.Columns.Add(fldModelCodeColumn)

        Dim fldStdQty As New GridViewDecimalColumn("Std Qty")
        fldStdQty.FieldName = "fldStdQty"
        fldStdQty.Width = 80
        fldStdQty.ReadOnly = False
        gvRecords.Columns.Add(fldStdQty)

        Dim fldCategory As New GridViewTextBoxColumn("Category")
        fldCategory.FieldName = "fldCategory"
        fldCategory.Width = 60
        fldCategory.ReadOnly = True
        gvRecords.Columns.Add(fldCategory)

        gvRecords.AllowAddNewRow = False
        gvRecords.AllowDeleteRow = False
        gvRecords.EnableAlternatingRowColor = True
        gvRecords.EnableFiltering = True
        gvRecords.EnableGrouping = True
        gvRecords.ShowFilteringRow = True
        gvRecords.ShowGroupPanel = False
        gvRecords.MultiSelect = True

    End Sub
    Private myData As DataTable
    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        myData = Slipknot.dbSelectManual("
                                        SELECT 
                                        X.fldId,                                        
                                        X.fldCustomerPartNo,
                                        X.fldItemCode,
                                        X.fldModelCode,
                                        X.fldStdQty,
                                        X.fldCustomerCode,
                                        X.fldPartName,
                                        X.fldCategory,
                                        (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = X.fldCustomerCode LIMIT 1) AS customerName,
                                        (SELECT fldCodeID FROM tblCustomer WHERE fldCustomerCode = X.fldCustomerCode LIMIT 1) AS codeID
                                        FROM
                                                (
                                                SELECT 
                                                T0.fldId,                                                
                                                T0.fldCustomerPartNo, 
                                                T0.fldItemCode,
                                                T0.fldModelCode,
                                                T0.fldStdQty,
                                                T0.fldCustomerCode,
                                                T1.fldPartName,
                                                T1.fldCategory
                                                FROM
                                                tblItemMasterPerCustomer T0
                                                LEFT JOIN tblItemMasterData T1 ON T0.fldItemCode = T1.fldItemCode

                                                UNION ALL

                                                SELECT 
                                                T0.fldId,                                                
                                                T0.fldPartLevel AS fldCustomerPartNo, 
                                                T0.fldItemCode,
                                                T0.fldModelCode,
                                                T0.fldStdQty,
                                                T0.fldCustomerCode,
                                                T1.fldPartName,
                                                T1.fldCategory
                                                FROM
                                                tblItemMasterPerCustomer T0
                                                LEFT JOIN tblItemMasterData T1 ON T0.fldItemCode = T1.fldItemCode

                                                UNION ALL 

                                                SELECT
                                                T0.fldId,
                                                T1.fldCustomerPartNo,
                                                T0.fldNewItemCode AS fldItemCode,
                                                T1.fldModelCode,
                                                T1.fldStdQty,
                                                T0.fldCustomerCode,
                                                T2.fldPartName,
                                                T2.fldCategory
                                                FROM
                                                tblPartNoHistory T0
                                                LEFT JOIN tblItemMasterPerCustomer T1 ON T0.fldItemCode = T1.fldItemCode AND T0.fldCustomerCode = T1.fldCustomerCode
                                                LEFT JOIN tblItemMasterData T2 ON T0.fldItemCode = T2.fldItemCode                                                
                                                ) 
                                            X 
                                            ORDER BY X.fldCustomerPartNo ASC
                                            ")
    End Sub

    Private Sub frmAddRecord_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvRecords.DataSource = myData
    End Sub

    Private Sub gvRecords_SelectionChanged(sender As Object, e As EventArgs) Handles gvRecords.SelectionChanged
        Try
            txtPartNo.Text = Convert.ToString(gvRecords.CurrentRow.Cells("fldCustomerPartNo").Value)
            txtFEAPPartNo.Text = Convert.ToString(gvRecords.CurrentRow.Cells("fldItemCode").Value)
            txtPartName.Text = Convert.ToString(gvRecords.CurrentRow.Cells("fldPartname").Value)
            txtCustomer.Text = Convert.ToString(gvRecords.CurrentRow.Cells("customerName").Value)
            txtQuantity.Text = Convert.ToDecimal(gvRecords.CurrentRow.Cells("fldStdQty").Value)
            txtCustomerCode.Text = Convert.ToString(gvRecords.CurrentRow.Cells("codeID").Value)
            txtFSIBCustomerCode.Text = Convert.ToString(gvRecords.CurrentRow.Cells("fldCustomerCode").Value)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnAddToList_Click(sender As Object, e As EventArgs) Handles btnAddToList.Click

        If txtQuantity.Text = String.Empty Then
            RadMessageBox.Show("Box qty should not be empty", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
        ElseIf txtLocation.Text = String.Empty Then
            RadMessageBox.Show("Location should not be empty", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
        ElseIf txtSRCLine.Text = String.Empty Then
            RadMessageBox.Show("SRC line should not be empty", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
        ElseIf txtPartition.Text = String.Empty Then
            RadMessageBox.Show("Partition should not be empty", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
        Else
            If KillSwitch.addFGKanban(txtPartNo.Text, txtFEAPPartNo.Text, txtQuantity.Text, txtFSIBCustomerCode.Text, txtLocation.Text, txtSRCLine.Text, txtPartition.Text, txtPurpose.Text, txtPONumber.Text, txtRemarks.Text) Then
                frmFGKanbanCreator.bwLoadData.RunWorkerAsync()
            End If
        End If

    End Sub
End Class
