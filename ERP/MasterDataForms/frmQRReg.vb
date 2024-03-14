Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Calculator

Public Class FrmQRReg

    Private myData As DataTable

    Private colIndex As Integer
    Private ID As String
    Private Sub FrmQRReg_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        readyGrid()

    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldName As New GridViewTextBoxColumn("Name")
        fldName.FieldName = "fldName"
        fldName.Width = 200
        gvData.Columns.Add(fldName)

        Dim fldSpace1 As New GridViewDecimalColumn("Space 1")
        fldSpace1.FieldName = "fldSpace1"
        fldSpace1.Width = 80
        gvData.Columns.Add(fldSpace1)

        Dim fldSpace2 As New GridViewDecimalColumn("Space 2")
        fldSpace2.FieldName = "fldSpace2"
        fldSpace2.Width = 80
        gvData.Columns.Add(fldSpace2)

        Dim fldSpace3 As New GridViewDecimalColumn("Space 3")
        fldSpace3.FieldName = "fldSpace3"
        fldSpace3.Width = 80
        gvData.Columns.Add(fldSpace3)

        Dim fldSpace4 As New GridViewDecimalColumn("Space 4")
        fldSpace4.FieldName = "fldSpace4"
        fldSpace4.Width = 80
        gvData.Columns.Add(fldSpace4)

        Dim fldSpace5 As New GridViewDecimalColumn("Space 5")
        fldSpace5.FieldName = "fldSpace5"
        fldSpace5.Width = 80
        gvData.Columns.Add(fldSpace5)

        Dim fldSpace6 As New GridViewDecimalColumn("Space 6")
        fldSpace6.FieldName = "fldSpace6"
        fldSpace6.Width = 80
        gvData.Columns.Add(fldSpace6)

        Dim fldSpace7 As New GridViewDecimalColumn("Space 7")
        fldSpace7.FieldName = "fldSpace7"
        fldSpace7.Width = 80
        gvData.Columns.Add(fldSpace7)

        Dim fldSpace8 As New GridViewDecimalColumn("Space 8")
        fldSpace8.FieldName = "fldSpace8"
        fldSpace8.Width = 80
        gvData.Columns.Add(fldSpace8)

        Dim fldSpace9 As New GridViewDecimalColumn("Space 9")
        fldSpace9.FieldName = "fldSpace9"
        fldSpace9.Width = 80
        gvData.Columns.Add(fldSpace9)

        Dim fldSpace10 As New GridViewDecimalColumn("Space 10")
        fldSpace10.FieldName = "fldSpace10"
        fldSpace10.Width = 80
        gvData.Columns.Add(fldSpace10)

        gvData.ReadOnly = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25


    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        Slipknot.getCurrentRow(colIndex, ID, gvData)

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click

        If txtName.Text.TrimStart.TrimEnd = String.Empty Then

            RadMessageBox.Show("Invalid name", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtName.Focus()
            Exit Sub

        End If

        If KillSwitch.addQRReg(txtName.Text, seSpace1.Value, seSpace2.Value, seSpace3.Value, seSpace4.Value, seSpace5.Value, seSpace6.Value, seSpace7.Value, seSpace8.Value, seSpace9.Value, seSpace10.Value) Then

            Slipknot.getCurrentRow(colIndex, ID, gvData)

            If bwLoadData.IsBusy = False Then
                bwLoadData.RunWorkerAsync()
            End If

        End If

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT * FROM tblQRReg")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData

        Slipknot.locateLastRow(gvData, ID, colIndex)
    End Sub

    Private Sub FrmQRReg_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If BulletForMyValentine.isRW("fldMDQRReg") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then
            If RadMessageBox.Show("WARNING! This item code will not exist in the system once deleted, other modules used this item code may encounter data iconsistency. This operation is irreversible are you sure want to delete " & gvData.SelectedRows.Count & " selected record(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                frmConfirmCode.ShowDialog()
                If confirmCode Then
                    confirmCode = False

                    If bwDelete.IsBusy = False Then
                        bwDelete.RunWorkerAsync()
                    End If

                End If
            End If
        End If

    End Sub

    Private Sub bwDelete_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDelete.DoWork

        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        gvData.SelectedRows.CopyTo(rows, 0)

        Dim id As String = Nothing
        Dim percent As Double

        For i As Integer = 0 To rows.Length - 1

            id = id & "," & Convert.ToString(rows(i).Cells("fldId").Value)

            Threading.Thread.Sleep(delay)
            percent = i / rows.Length * 100
            bwDelete.ReportProgress(Convert.ToInt32(percent))
        Next

        Slipknot.addParameter("parIdArray", id)
        Slipknot.dbAED("SP_DeleteQRReg")

    End Sub

    Private Sub bwDelete_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwDelete.ProgressChanged
        RadProgressBarElement1.Text = e.ProgressPercentage & "%"
        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwDelete_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDelete.RunWorkerCompleted
        RadProgressBarElement1.Text = "Done"
        RadProgressBarElement1.Value1 = 100

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If
    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub
End Class
