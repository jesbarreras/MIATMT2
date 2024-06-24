Public Class FrmProdLotOtherDetails

    Private forMessage As MsgBoxInfo
    Private employeeLeader As EmployeeLoader
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()


        forMessage = New MsgBoxInfo
        employeeLeader = New EmployeeLoader()


    End Sub

    Private Sub FrmProdLotOtherDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Slipknot.addParameter("parId", ProdOutputId)
        Dim ColumnName As DataTable = Slipknot.dbSelect("SP_SelectProdOtherLotDetailis")
        employeeLeader.LoadDropDown(ddlColumnName, ColumnName, "fldColumnName", "fldColumnName")
        ddlColumnName.Select()
    End Sub

    Private Sub ddlColumnName_TextChanged(sender As Object, e As EventArgs) Handles ddlColumnName.TextChanged


        Slipknot.addParameter("parColumn", ddlColumnName.Text)
        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Dim ScrapData As DataTable = Slipknot.dbSelect("SP_SelectProdScrapId")

        txtId.Text = ScrapData.Rows(0).Item("fldScrapId")
        txtScrapQty.Text = ScrapData.Rows(0).Item("fldScrap")
        txtQANormal.Text = ScrapData.Rows(0).Item("fldQANormal")
        txtQAAdditional.Text = ScrapData.Rows(0).Item("fldQAAdditional")
        txtEngStartUp.Text = ScrapData.Rows(0).Item("fldEngStartUp")
        txtEngAdjust.Text = ScrapData.Rows(0).Item("fldAdjustment")

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click


        If ddlColumnName.Text <> "" Then

            If txtScrapQty.Text = String.Empty And txtQANormal.Text = String.Empty And txtQAAdditional.Text = String.Empty And
                txtEngStartUp.Text = String.Empty And txtEngAdjust.Text = String.Empty Then



            Else

                Slipknot.addParameter("parScrapId", txtId.Text)
                Slipknot.addParameter("parId", ProdOutputId)
                Slipknot.addParameter("parHourlyType", HourlyStatType)
                Slipknot.addParameter("parColumn", ddlColumnName.Text)
                Slipknot.addParameter("parScrap", txtScrapQty.Text.ToUpper)
                Slipknot.addParameter("parQANormal", txtQANormal.Text.ToUpper)
                Slipknot.addParameter("parQAAdditional", txtQAAdditional.Text.ToUpper)
                Slipknot.addParameter("parEngStartUp", txtEngStartUp.Text.ToUpper)
                Slipknot.addParameter("parAdjustment", txtEngAdjust.Text.ToUpper)
                Slipknot.dbAED("SP_InsertProdOtherDetails")

                forMessage.GetSuccessMsg("Added")
                ddlColumnName_TextChanged(Me, Nothing)

            End If
        Else
            forMessage.GetErrorMsg("Please select the column!")

        End If



    End Sub

    Private Sub KeyDownEnter(sender As Object, e As KeyEventArgs) Handles txtScrapQty.KeyDown, txtQANormal.KeyDown, txtQAAdditional.KeyDown, txtEngAdjust.KeyDown, txtEngStartUp.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSubmit_Click(Me, Nothing)
        End If

        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
    Private Sub KeyDownClose(sender As Object, e As KeyEventArgs) Handles ddlColumnName.KeyDown, btnSubmit.KeyDown, MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
End Class
