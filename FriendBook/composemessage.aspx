<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="composemessage.aspx.cs" Inherits="FriendBook.composemessage" %>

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

    td{vertical-align:top;}

    .tabStyle{
        background-color:#272727;
        font-weight:bold;
        width:800px;
        margin:auto;
        padding:7px;
        border-spacing:4px;
        border-radius:10px;
    }

    .box {
        height:25px;
        border:3px solid black;
        border-radius:10px;
        background-color:red;
        color: white;
    }

    .txt {
        font-weight:bold;
        width:550px;
        height:25px;
        border:3px solid red;
        border-radius:7px;
        background-color:white;
        color: black;
    }

    .label{
        color: white;
        font-family:Arial;
    }

    .logo {
        margin-left: 10px;
        width: 150px;
        height: auto;
    }

</style>
</head>
<body  style="background-color: #18181B">
    <form id="form1" runat="server">
        <div>
            <div style="display: flex; align-items: center; background-color: #272727; padding:10px;">
                <h2 style="margin-left: 450px;">Send a New Message</h2>
            </div>

            <hr style="opacity:20%"/>
            <table class="tabStyle">

                <tr>
                    <td>
                        <asp:Label ID="lblRecipient" CssClass="label" runat="server" Text="Recipient:"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblDisplayName" CssClass="label" runat="server" Font-Bold="false"></asp:Label>
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblSubject" CssClass="label" runat="server" Text="Subject:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtSubject" CssClass="txt" runat="server"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblMessage" CssClass="label" runat="server" Text="Message:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtMessage" TextMode="MultiLine"
                         CssClass="txt" runat="server" Height="150px"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td colspan="2" style="text-align: center;">
                        <asp:Button ID="btnSend" OnClick="btnSend_Click" CssClass="box" runat="server" Text="Send Now" />
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnCancel" OnClick="btnCancel_Click" CssClass="box" runat="server" Text="Cancel" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
