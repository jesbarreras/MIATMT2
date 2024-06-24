Public Class ProdNewline
    Dim dtList As DataTable

    Public Sub New(dtList As DataTable)
        Me.dtList = dtList
    End Sub

    Overloads Function GrandTotalPlanPost(ByVal BSSLine As String)

        Dim totalPlanPost = (From row In dtList.AsEnumerable()
                             Where row.Field(Of String)("fldLine") = BSSLine
                             Group row By fldPartName = row.Field(Of String)("fldPartName") Into Total = Sum(If(row.IsNull("fldPlanPost"), 0, row.Field(Of Integer)("fldPlanPost")))
                             Select Total
                   ).Sum()

        Return totalPlanPost


    End Function
    Overloads Function GrandTotalPlanPost()

        Dim totalPlanPost = (From row In dtList.AsEnumerable()
                             Group row By fldPartName = row.Field(Of String)("fldPartName") Into Total = Sum(If(row.IsNull("fldPlanPost"), 0, row.Field(Of Integer)("fldPlanPost")))
                             Select Total
                   ).Sum()

        Return totalPlanPost


    End Function
End Class
