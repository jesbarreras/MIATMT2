
Public Class CalculateTotalDefects

    Dim dtBssSummaryNew As DataTable

    Public Sub New(dtBssSummaryNew As DataTable)
        Me.dtBssSummaryNew = dtBssSummaryNew
    End Sub

    Overloads Function GrandTotalDefectInprocess(ByVal BSSLine As String)

        Dim TotalDefect = dtBssSummaryNew.AsEnumerable().Where(
        Function(r) Equals(Convert.ToString(r("fldDefectCategory")), "IN PROCESS") AndAlso Equals(Convert.ToString(r("fldLine")), BSSLine) And Not r.IsNull("fldDefectQTY")
        ).Sum(
            Function(r) If(r.IsNull("fldDefectQTY"), 0, Convert.ToInt32(r("fldDefectQTY")))
        )
        Return TotalDefect
    End Function

    Overloads Function GrandTotalDefectInprocess()

        Dim TotalDefect = dtBssSummaryNew.AsEnumerable().Where(
        Function(r) Equals(Convert.ToString(r("fldDefectCategory")), "IN PROCESS") And Not r.IsNull("fldDefectQTY")
        ).Sum(
            Function(r) If(r.IsNull("fldDefectQTY"), 0, Convert.ToInt32(r("fldDefectQTY")))
        )
        Return TotalDefect
    End Function

    Overloads Function GrandTotalDefectFinal(BSSLine As String)
        Dim TotalDefect = dtBssSummaryNew.AsEnumerable().Where(
        Function(r) Equals(Convert.ToString(r("fldDefectCategory")), "FINAL") AndAlso Equals(Convert.ToString(r("fldLine")), BSSLine) And Not r.IsNull("fldDefectQTY")
        ).Sum(
            Function(r) If(r.IsNull("fldDefectQTY"), 0, Convert.ToInt32(r("fldDefectQTY")))
        )
        Return TotalDefect
    End Function

    Overloads Function GrandTotalDefectFinal()
        Dim TotalDefect = dtBssSummaryNew.AsEnumerable().Where(
        Function(r) Equals(Convert.ToString(r("fldDefectCategory")), "FINAL") And Not r.IsNull("fldDefectQTY")
        ).Sum(
            Function(r) If(r.IsNull("fldDefectQTY"), 0, Convert.ToInt32(r("fldDefectQTY")))
        )
        Return TotalDefect
    End Function

    Function TotalDefectFinal(ByVal Partname As String)
        Dim TotalDefect = dtBssSummaryNew.AsEnumerable().Where(
        Function(r) Equals(Convert.ToString(r("fldDefectCategory")), "FINAL") AndAlso Equals(Convert.ToString(r("fldPartName")), Partname) And Not r.IsNull("fldDefectQTY")
        ).Sum(
            Function(r) If(r.IsNull("fldDefectQTY"), 0, Convert.ToInt32(r("fldDefectQTY")))
        )
        Return TotalDefect
    End Function
    Function TotalDefectInprocess(ByVal Partname As String)

        Dim TotalDefect = dtBssSummaryNew.AsEnumerable().Where(
        Function(r) Equals(Convert.ToString(r("fldDefectCategory")), "IN PROCESS") AndAlso Equals(Convert.ToString(r("fldPartName")), Partname) And Not r.IsNull("fldDefectQTY")
        ).Sum(
            Function(r) If(r.IsNull("fldDefectQTY"), 0, Convert.ToInt32(r("fldDefectQTY")))
        )
        Return TotalDefect
    End Function

End Class
