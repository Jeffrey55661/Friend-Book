<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="FriendBook.Home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">

    .tabStyle{
        margin:auto;
        border:solid white;
        border-collapse: separate;
    }

    .logo {
        margin-left: 10px;
        width: 150px;
        height: auto;
    }

    .label {
        color: white;
        font-family: Calibri;
    }

    .btn{
        color: white;
        background-color:#303030;
        height: 40px;
        width:160px;
        font-size: 16px;
        border-radius: 10px;
        border: none;
        font-family: Arial;
    }

    .btn2{
        color: white;
        background-color:#18181B;
        height: 40px;
        width:70px;
        font-size: 16px;
        border-radius: 10px;
        border: none;
        font-family: Arial;
    }

    </style>
</head>
<body style="background-color: #18181B">
    <form id="form1" runat="server">
        <div>
            <div style="display: flex; align-items: center; background-color: #272727; padding:10px;">
                <asp:Button ID="btnHome" CssClass="btn2" OnClick="btnHome_Click" runat="server" Text="Home" style="margin-left: auto; margin-right: auto;" />
                <asp:Button ID="btnSearch" CssClass="btn" OnClick="btnSearch_Click" runat="server" Text="Search for a Partner" style="margin-left: auto; margin-right: auto;" />
                <asp:Label ID="lblWelcome" CssClass="label" runat="server" Font-Bold="true" Font-Size="Larger" style="float:right;"></asp:Label>
            </div>

            <hr style="opacity:20%"/>

            <div style="display: flex; align-items: center; gap: 10px; justify-content: center;">
                <h2 class="label">✉ Mail:</h2>
                <asp:Label ID="lblMail" CssClass="label" runat="server" Font-Bold="true" Font-Size="Larger"></asp:Label>
            </div>

            <asp:Table ID="tabMessages" BorderStyle="Solid" CssClass="tabStyle" Width="800px" GridLines="Both" Font-Bold="true" runat="server">
            </asp:Table>
        </div>
    </form>
</body>
</html>
