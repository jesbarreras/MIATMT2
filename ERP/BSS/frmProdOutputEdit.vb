Public Class FrmProdOutputEdit
    Private Sub FrmProdOutputEdit_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        rpProdEdit.Controls.Clear()

        If ProdEdit = "PCBHourlyEdit" Then

            Dim PCBEdit = New ucProdHourlyEditForPCB()
            rpProdEdit.Controls.Add(PCBEdit)
            PCBEdit.Dock = DockStyle.Fill

        ElseIf ProdEdit = "UrethaneHourlyEdit" Then

            Dim UrethaneHourlyEdit = New ucProdHourlyEditForUrethaneOven()
            rpProdEdit.Controls.Add(UrethaneHourlyEdit)
            UrethaneHourlyEdit.Dock = DockStyle.Fill

        ElseIf ProdEdit = "OvenCuringHourlyEdit" Then

            Dim OvenCuringHourlyEdit = New ucProdHourlyEditForUrethaneOven()
            rpProdEdit.Controls.Add(OvenCuringHourlyEdit)
            OvenCuringHourlyEdit.Dock = DockStyle.Fill

        ElseIf ProdEdit = "XRayHourlyEdit" Then

            Dim XRayHourlyEdit = New ucProdHourlyEditForXRay()
            rpProdEdit.Controls.Add(XRayHourlyEdit)
            XRayHourlyEdit.Dock = DockStyle.Fill

        ElseIf ProdEdit = "MiddleHourlyEdit" Then

            Dim MiddleHourly = New ucProdHourlyEditFormMiddle()
            rpProdEdit.Controls.Add(MiddleHourly)

        ElseIf ProdEdit = "PostHourlyEdit" Then

            Dim MiddleHourly = New ucProdHourlyEditFormMiddle()
            rpProdEdit.Controls.Add(MiddleHourly)

        End If



    End Sub

End Class
