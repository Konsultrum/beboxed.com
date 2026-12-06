
Partial Class _admin_panel
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            ddlCategory.DataSource = New CategoryDB().GetAllAsDataTable()
            ddlCategory.DataValueField = "ID"
            ddlCategory.DataTextField = "Name"
            ddlCategory.DataBind()

            ddlSubCategory.DataSource = New SubCategoryDB().GetByCategoryID(ddlCategory.SelectedItem.Value)
            ddlSubCategory.DataValueField = "ID"
            ddlSubCategory.DataTextField = "Name"
            ddlSubCategory.DataBind()

            rptAds.DataSource = New AdDB().GetAllAsDataTable()
            rptAds.DataBind()
        End If

    End Sub

    Protected Sub ddlCategory_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCategory.SelectedIndexChanged
        ddlSubCategory.DataSource = New SubCategoryDB().GetByCategoryID(ddlCategory.SelectedItem.Value)
        ddlSubCategory.DataValueField = "ID"
        ddlSubCategory.DataTextField = "Name"
        ddlSubCategory.DataBind()
    End Sub

    Protected Sub btnSaveAd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSaveAd.Click

    End Sub
End Class
