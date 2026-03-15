<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="FriendBook.Search" %>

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
        background-color:#18181B;
        height: 40px;
        width:160px;
        font-size: 16px;
        border-radius: 10px;
        border: none;
        font-family: Arial;
    }

    .btn2{
        color: white;
        background-color:#303030;
        height: 40px;
        width:70px;
        font-size: 16px;
        border-radius: 10px;
        border: none;
        font-family: Arial;
    }

    .btn3 {
        width:60px;
        height:25px;
        border:3px solid black;
        border-radius:10px;
        background-color:red;
        color: white;
    }

    .cbo {
        background-color:black;
        color: white;
        border: 2px solid #494949;
        border-radius: 5px;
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

            <div style="display: flex; align-items: center; justify-content: center;">
                <h2 class="label">Search for a Partner</h2>
            </div>

            <div style="display: flex; align-items: center; justify-content: center;">
                <asp:Label ID="lblSortBy" CssClass="label" runat="server" Text="Sort By |"></asp:Label>
                &nbsp;
                <asp:Label ID="lblSortByGender" CssClass="label" runat="server" Text="Gender:"></asp:Label>
                &nbsp;
                <asp:DropDownList ID="cboGender" CssClass="cbo" runat="server"></asp:DropDownList>
                &nbsp;
                <asp:Label ID="lblSortByRace" CssClass="label" runat="server" Text="Race:"></asp:Label>
                &nbsp;
                <asp:DropDownList ID="cboRace" CssClass="cbo" runat="server"></asp:DropDownList>
                &nbsp;
                <asp:Label ID="lblSortByCity" CssClass="label" runat="server" Text="City:"></asp:Label>
                &nbsp;
                <asp:DropDownList ID="cboCity" CssClass="cbo" runat="server"></asp:DropDownList>
                &nbsp;
                <asp:Label ID="lblSortByLanguage" CssClass="label" runat="server" Text="Language Spoken:"></asp:Label>
                &nbsp;
                <asp:DropDownList ID="cboLanguage" CssClass="cbo" runat="server"></asp:DropDownList>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnSort" CssClass="btn3" OnClick="btnSort_Click" runat="server" Text="Sort" />
            </div>

            <br />

            <asp:Table ID="tabMembers" BorderStyle="Solid" CssClass="tabStyle" Width="800px" GridLines="Both" BorderWidth="3px" Font-Bold="true" runat="server">
            </asp:Table>
        </div>
    </form>
</body>
</html>
