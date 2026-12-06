
Partial Class Site
    Inherits System.Web.UI.MasterPage


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Page.IsPostBack = False Then
            rptMenu.DataSource = New CategoryDB().GetAllAsDataTable()
            rptMenu.DataBind()
        End If
    End Sub



End Class

