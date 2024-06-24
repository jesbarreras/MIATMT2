Public Class Downtime
    Dim dtBssSummaryNew As DataTable


    Public Sub New(dtBssSummaryNew As DataTable)
        Me.dtBssSummaryNew = dtBssSummaryNew
    End Sub

    Overloads Function GetDowntime(ByVal BSSLine As String, ByVal PartName As String, ByVal DownTime As String)
        Dim Total = dtBssSummaryNew.AsEnumerable().Where(
            Function(r) Equals(Convert.ToString(r("fldProcessCode")), "P044") AndAlso Equals(Convert.ToString(r("fldLine")), BSSLine) AndAlso Equals(Convert.ToString(r("fldPartName")), PartName) And Not r.IsNull(DownTime)
            ).Sum(
                Function(r) If(r.IsNull(DownTime), 0, Convert.ToDecimal(r(DownTime)))
            )
        Return Total
    End Function
    Overloads Function GetDowntime(ByVal BSSLine As String, ByVal DownTime As String)
        Dim Total = dtBssSummaryNew.AsEnumerable().Where(
            Function(r) Equals(Convert.ToString(r("fldProcessCode")), "P044") AndAlso Equals(Convert.ToString(r("fldLine")), BSSLine) And Not r.IsNull(DownTime)
            ).Sum(
                Function(r) If(r.IsNull(DownTime), 0, Convert.ToDecimal(r(DownTime)))
            )
        Return Total
    End Function
    Overloads Function GetDowntime(ByVal DownTime As String)
        Dim Total = dtBssSummaryNew.AsEnumerable().Where(
            Function(r) Equals(Convert.ToString(r("fldProcessCode")), "P044") And Not r.IsNull(DownTime)
            ).Sum(
                Function(r) If(r.IsNull(DownTime), 0, Convert.ToDecimal(r(DownTime)))
            )
        Return Total
    End Function



End Class
