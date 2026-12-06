<%@ Page Language="VB" AutoEventWireup="false" CodeFile="_panel.aspx.vb" Inherits="_admin_panel" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
       <table>
            <tr>
                <td colspa="3"><asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="true" Width="325px"></asp:DropDownList><br />&nbsp;
                <asp:UpdatePanel ID="upnlSubCategory" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:DropDownList ID="ddlSubCategory" runat="server" Width="325px"></asp:DropDownList>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="ddlCategory" />
                </Triggers>
                </asp:UpdatePanel>
                </td>
                <td><asp:textbox ID="txtAdText" runat="server" ToolTip="Ad Text" TextMode="MultiLine" Width="200px" MaxLength="200"></asp:textbox><br /><asp:textbox ID="txtTags" runat="server"></asp:textbox><br /></td>
                <td><asp:TextBox ID="txtPhone1" runat="server" ToolTip="Phone 1"></asp:TextBox><br /><asp:TextBox ID="txtPhone2" runat="server" ToolTip="Phone 2"></asp:TextBox><br /><asp:TextBox ID="txtFax" runat="server"></asp:TextBox></td>
                <td><asp:TextBox ID="txtEmail1" runat="server"></asp:TextBox><br /><asp:TextBox ID="txtEmail2" runat="server"></asp:TextBox><br /><asp:TextBox ID="txtLink" runat="server"></asp:TextBox></td>
                <td><asp:CheckBox ID="chkInactive" runat="server" ToolTip="Mark Inactive" /><asp:Button ID="btnSaveAd" runat="server" Text="Add" /></td>
            </tr>
         </table>
         <table>
        <asp:Repeater ID="rptAds" runat="server">
        <HeaderTemplate>
        
            <tr>
                <td>#</td>
                <td>Category</td>
                <td>SubCategory</td>
                <td>Ad Text</td>
                <td>Phones</td>
                <td>Emails</td>
                <td>Others</td>
            </tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr title="">
                <td><%# Container.DataItem("ID")%></td>
                <td><%# Container.DataItem("CategoryID")%></td>
                <td><%# Container.DataItem("SubCategoryID")%></td>
                <td><%# Container.DataItem("AdText")%><br /><sup><%# Container.DataItem("tags")%></sup></td>
                <td><%# Container.DataItem("Phone1")%><br /><%# Container.DataItem("Phone2")%><br /><%# Container.DataItem("Fax")%></td>
                <td><%# Container.DataItem("Email1")%><br /><%# Container.DataItem("Email2")%><br /><%# Container.DataItem("Link")%></td>
                <td><%# If(CType(Container.DataItem("Inactive"), Boolean), "Inactive", "Active")%></td>
            </tr>
        </ItemTemplate>
        
        </asp:Repeater>
        
        </table>





    </form>
</body>
</html>
