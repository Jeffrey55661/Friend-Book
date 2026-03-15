<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="readmessage.aspx.cs" Inherits="FriendBook.readmessage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">

        h1, h2 {
            text-align: center;
            background-color: #272727;
            color: white;
            font-family: Arial;
        }

        .tabStyle {
            width:600px;
            margin:auto;
            border:3px solid red;
            border-radius:10px;
        }

        .rowHeader {
            font-weight: bold;
            text-align: left;
            background-color: red;
            color: white;
            vertical-align: top;
        }

        .rowContent {
            text-align: left;
            background-color: #525252;
            color: white;
        }

        .box {
            width:250px;
            height:25px;
            border:3px solid black;
            border-radius:10px;
            background-color:red;
            color: white;
        }

        .logo {
            margin-left: 10px;
            width: 150px;
            height: auto;
        }

        .label{
            color: white;
            font-family:Arial;
        }

</style>
</head>
<body style="background-color: #18181B">
    <form id="form1" runat="server">
        <div>
            <div style="display: flex; align-items: center; background-color: #272727; padding:10px;">
                <h2 style="margin-left: 450px;">Send a New Message</h2>
            </div>

            <hr style="opacity:20%"/>

            <table class="tabStyle">
                <tr>
                    <td class="rowHeader"><asp:Label ID="lblFrontTitle" CssClass="label" runat="server" Font-Bold="true" Text="Title:"></asp:Label></td>
                    <td class="rowContent"><asp:Label ID="lblTitle" CssClass="label" runat="server" Font-Bold="false"></asp:Label></td>
                </tr>

                <tr>
                    <td class="rowHeader"><asp:Label ID="lblFrontSender" CssClass="label" runat="server" Font-Bold="true" Text="From:"></asp:Label></td>
                    <td class="rowContent"><asp:Label ID="lblSender" CssClass="label" runat="server" Font-Bold="false"></asp:Label></td>
                </tr>

                <tr>
                    <td class="rowHeader"><asp:Label ID="lblFrontDate" CssClass="label" runat="server" Font-Bold="true" Text="Date:"></asp:Label></td>
                    <td class="rowContent"><asp:Label ID="lblDate" CssClass="label" runat="server" Font-Bold="false"></asp:Label></td>
                </tr>

                <tr>
                    <td class="rowHeader"><asp:Label ID="lblFrontMessage" CssClass="label" runat="server" Font-Bold="true" Text="Message:"></asp:Label></td>
                    <td class="rowContent"><asp:Label ID="lblMessage" CssClass="label" runat="server" Font-Bold="false" Height="75px"></asp:Label></td>
                </tr>
            </table>

            <p style="text-align:center">
                <asp:Button ID="btnReturn" CssClass="box" OnClick="btnReturn_Click" runat="server" Text="Return to Your Inbox" />
            </p>
        </div>
    </form>
</body>
</html>
