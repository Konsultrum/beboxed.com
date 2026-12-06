Imports System.Data
Imports System.Web.Script.Serialization

Partial Class ajax_ListSubCategoryByID
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Request.QueryString("ID") Is Nothing = False AndAlso IsID(Request.QueryString("ID")) Then
            Dim CategoryID As Integer = Request.QueryString("ID")

            Dim objSubCategoryList As SubCategoryList = New SubCategoryDB().GetByCategoryID(CategoryID)

            Dim js As New JavaScriptSerializer
            Dim str As String = js.Serialize(objSubCategoryList)
            Context.Response.Clear()
            Context.Response.ContentType = "application/json"

            Context.Response.AddHeader("content-length", str.Length.ToString())
            Context.Response.Flush()
            Context.Response.Write(str)


        End If
    End Sub
End Class
