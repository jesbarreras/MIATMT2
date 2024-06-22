Imports MySql.Data.MySqlClient
Imports System.Data.SqlClient
Imports Telerik.WinControls.UI
Imports Telerik.WinControls
Imports Telerik.WinControls.Data

Public Class SAP

    Shared Function addParameter(ByVal name As String, ByVal value As Object) As Boolean
        Dim newParameter As New SqlParameter(name, value)
        myParamSAP.Add(newParameter)

        Return True
    End Function
    Shared Function dbAED(ByVal query As String) As Boolean

        Dim myConn As New SqlConnection(ConnSAP)

        Try
            myConn.Open()

            myCmdSAP = New SqlCommand(query, myConn)
            myCmdSAP.CommandType = CommandType.StoredProcedure
            myParamSAP.ForEach(Function(p) myCmd.Parameters.Add(p))
            myCmdSAP.ExecuteNonQuery()
            myParamSAP.Clear()

            myConn.Close()

        Catch ex As Exception
            myConn.Close()
            myParamSAP.Clear()

            If aedTypeSAP = 0 Then
                RadMessageBox.Show(ex.Message, "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Else
                errorMessage = ex.Message
            End If

            Return False
        End Try

        Return True
    End Function

    Shared Function dbSelect(ByVal query As String) As DataTable

        Dim myData As DataTable = Nothing

        Dim myConn As New SqlConnection(ConnSAP)

        Try
            myConn.Open()

            myCmdSAP = New SqlCommand(query, myConn)
            myCmdSAP.CommandType = CommandType.StoredProcedure
            myCmdSAP.CommandTimeout = 0
            myParamSAP.ForEach(Function(p) myCmdSAP.Parameters.Add(p))

            myData = New DataTable
            myAdapterSAP = New SqlDataAdapter(myCmdSAP)
            myAdapterSAP.Fill(myData)

            myParamSAP.Clear()

            myConn.Close()
        Catch ex As Exception
            myConn.Close()
            myParamSAP.Clear()

            RadMessageBox.Show(ex.Message, "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

        End Try

        myConn = Nothing

        Return myData
    End Function

    Shared Function fetchSapDbTable(ByVal mySQLcommand As String) As DataTable
        Dim myData As New DataTable
        Dim myCmd As New SqlClient.SqlCommand
        Dim myAdapter As New SqlClient.SqlDataAdapter

        Dim conn As New SqlClient.SqlConnection(ConnSAP)

        Try
            conn.Open()
            myCmd.CommandText = mySQLcommand
            myCmd.Connection = conn

            myAdapter.SelectCommand = myCmd
            myCmd.CommandTimeout = 0
            myAdapter.Fill(myData)

        Catch ex As SqlClient.SqlException
            MessageBox.Show(ex.Message)
        End Try

        conn.Close()
        conn = Nothing

        Return myData
    End Function

    Shared Function fetchSapRow(ByVal mySQLcommand As String) As DataRow

        fetchSapRow = Nothing

        Dim myData As New DataTable
        Dim myCmd As New SqlClient.SqlCommand
        Dim myAdapter As New SqlClient.SqlDataAdapter

        Dim conn As New SqlClient.SqlConnection(ConnSAP)

        Try
            conn.Open()
            myCmd.CommandText = mySQLcommand
            myCmd.Connection = conn

            myAdapter.SelectCommand = myCmd
            myCmd.CommandTimeout = 0
            myAdapter.Fill(myData)

            If myData.Rows.Count > 0 Then
                fetchSapRow = myData.Rows(0)
            Else
                fetchSapRow = Nothing
            End If

        Catch ex As SqlClient.SqlException
            MessageBox.Show(ex.Message)
        End Try

        conn.Close()
        conn = Nothing

        Return fetchSapRow
    End Function

End Class
