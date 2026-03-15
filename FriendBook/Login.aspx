<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="FriendBook.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title></title>
    <style type="text/css">

        .logo {
            margin-left: 10px;
            width: 150px;
            height: auto;
        }

        .smallLogo {
            margin-left: 195px;
            margin-top: 20px;
        }

        .label {
            color: white;
            font-size: 16px;
            font-family: Calibri;
        }

        .txt {
            width: 380px;
            height: 30px;
            background-color:black;
            color: white;
            border: 1px solid white;
            border-radius: 5px;
        }

        .btn{
            color: white;
            background-color:red;
            width: 380px;
            height: 40px;
            font-size: 16px;
            border-radius: 20px;
            border: none;
            font-family: Arial;
        }

        .btnSignUp {
            color: red;
            text-decoration: none;
            font-family: Arial;
        }

    </style>

</head>
<body style="background-color: #18181B">
    <form id="form1" runat="server">

        <br />
        <br />

        <div style="display:flex; flex-direction:row; width:1200px; height:500px; margin-left:170px; margin-top:10px; border-radius: 5px; overflow: hidden;">

            <div style="width:65%; background-image:url('myImages/login.jpg'); background-size:cover; background-position:center;"></div>

            <div style="width:35%; background-color:black; background-size:cover; background-position:center;">

                <br />
                <br />
                
                <div style="margin-left: 20px; margin-top: 10px">
                    <asp:Label ID="lblEmail" CssClass="label" runat="server" Text="Email address"></asp:Label> <br />
                    <asp:TextBox ID="txtEmail" CssClass="txt" runat="server" TextMode="Email"></asp:TextBox>
                    <br />
                    <br />
                    <asp:Label ID="lblPassword"  CssClass="label" runat="server" Text="Password"></asp:Label> <br />
                    <asp:TextBox ID="txtPassword" CssClass="txt" runat="server" TextMode="Password"></asp:TextBox>
                    <br />
                    <br />
                    <br />
                    <asp:Button ID="btnLogin" CssClass="btn" OnClick="btnLogin_Click" runat="server" Text="Log In" />
                </div>

                <br />

                <div style="margin-left:130px;">
                    <asp:Label ID="lblError" runat="server" Font-Bold="true" ForeColor="Red" Font-Names="Calibri"></asp:Label>
                </div>

                <br />

                <hr style="width:90%; opacity:20%"/>

                <br />

                <div style="margin-left:110px; font-size:14px;">
                <asp:Label ID="lblSignUp" ForeColor="White" Font-Names="Arial" runat="server" Text="Don't have an account? "></asp:Label>
                <asp:LinkButton ID="btnRegister" CssClass="btnSignUp" OnClick="btnRegister_Click" runat="server">Sign Up</asp:LinkButton>
                </div>

            </div>

        </div>
    </form>
</body>
</html>
