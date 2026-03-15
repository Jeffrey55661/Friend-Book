<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="FriendBook.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>

        h1{
            font-family: Calibri Light; 
            color: red;
            text-align: center;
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

    </style>
</head>
<body style="background-color: black; display: flex; justify-content: center">
    <form id="form1" runat="server">
        <div>

            <h1>Create Your Profile</h1>

            <div>
                <asp:Label ID="lblName" CssClass="label" runat="server" Text="Name"></asp:Label> <br />
                <asp:TextBox ID="txtName" CssClass="txt" runat="server"></asp:TextBox>

                <asp:RequiredFieldValidator ID="reqName" runat="server" ErrorMessage="Your name is required." ControlToValidate="txtName" Text="*" 
                    Font-Bold="true" ForeColor="Red"></asp:RequiredFieldValidator>
            </div>

            <br />

            <div>
                <asp:Label ID="lblEmail" CssClass="label" runat="server" Text="Email address"></asp:Label> <br />
                <asp:TextBox ID="txtEmail" CssClass="txt" runat="server" TextMode="Email"></asp:TextBox>

                <asp:RequiredFieldValidator ID="reqEmail" runat="server" ErrorMessage="Email address is required." ControlToValidate="txtEmail" Text="*" 
                    Font-Bold="true" ForeColor="Red"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="rgxEmail" runat="server" ErrorMessage="Please enter a valid email address." ControlToValidate="txtEmail" Text="*"
                    Font-Bold="true" ForeColor="Red" ValidationExpression="^[a-zA-Z0-9]+([._-][0-9a-zA-Z]+)*@[a-zA-Z0-9]+([.-][0-9a-zA-Z]+)*\.[a-zA-Z]{2,}$"></asp:RegularExpressionValidator>
            </div>

            <br />

            <div>
                <asp:Label ID="lblPassword"  CssClass="label" runat="server" Text="Password"></asp:Label> <br />
                <asp:TextBox ID="txtPassword" CssClass="txt" runat="server" TextMode="Password"></asp:TextBox>

                <asp:RequiredFieldValidator ID="reqPwd" runat="server" ErrorMessage="Password is required." ControlToValidate="txtPassword" Text="*" 
                    Font-Bold="true" ForeColor="Red"></asp:RequiredFieldValidator>
            </div>

            <br />

            <div>
                <asp:Label ID="lblConfirmPassword"  CssClass="label" runat="server" Text="Confirm Password"></asp:Label> <br />
                <asp:TextBox ID="txtConfirmPassword" CssClass="txt" runat="server" TextMode="Password"></asp:TextBox>

                <asp:RequiredFieldValidator ID="reqPwd2" runat="server" ErrorMessage="Confirm password is required." ControlToValidate="txtConfirmPassword" Text="*"
                    Font-Bold="true" ForeColor="Red"></asp:RequiredFieldValidator>
                <asp:CompareValidator ID="cmpPwd" runat="server" ErrorMessage="Passwords do not match!" ControlToValidate="txtConfirmPassword" ControlToCompare="txtPassword" Text="*"
                    Font-Bold="true" ForeColor="Red"></asp:CompareValidator>
            </div>

            <br />

            <div>
                <asp:Label ID="lblBirthdate"  CssClass="label" runat="server" Text="Date of Birth"></asp:Label> <br />
                <asp:TextBox ID="txtBirthdate" TextMode="Date" CssClass="txt" runat="server"></asp:TextBox>

                <asp:RequiredFieldValidator ID="reqBirthdate" runat="server" ErrorMessage="You must enter your date of birth." ControlToValidate="txtBirthdate" Text="*" 
                    Font-Bold="true" ForeColor="Red"></asp:RequiredFieldValidator>
            </div>

            <br />

            <div>
                <asp:Label ID="lblGender" CssClass="label" runat="server" Text="I'm a"></asp:Label> <br />
                <asp:DropDownList ID="cboGender" CssClass="txt" runat="server">
                    <asp:ListItem Text="Select option" Value="0" />
                    <asp:ListItem Text="Male" Value="1" />
                    <asp:ListItem Text="Female" Value="2" />
                    <asp:ListItem Text="Other" Value="3" />
                </asp:DropDownList>

                <asp:RequiredFieldValidator ID="reqGender" runat="server" ErrorMessage="Select a gender." ControlToValidate="cboGender" InitialValue="0" Text="*" 
                    Font-Bold="true" ForeColor="Red"></asp:RequiredFieldValidator>
            </div>

            <br />

            <div>
                <asp:Label ID="lblRace"  CssClass="label" runat="server" Text="Race:"></asp:Label> <br />
                <asp:TextBox ID="txtRace" CssClass="txt" runat="server"></asp:TextBox>

                <asp:RequiredFieldValidator ID="reqRace" runat="server" ErrorMessage="Enter your race." ControlToValidate="txtRace" Text="*" 
                    Font-Bold="true" ForeColor="Red"></asp:RequiredFieldValidator>
            </div>

            <br />

            <div>
                <asp:Label ID="lblCity"  CssClass="label" runat="server" Text="City:"></asp:Label> <br />
                <asp:TextBox ID="txtCity" CssClass="txt" runat="server"></asp:TextBox>

                <asp:RequiredFieldValidator ID="reqCity" runat="server" ErrorMessage="Enter your city." ControlToValidate="txtCity" Text="*" 
                    Font-Bold="true" ForeColor="Red"></asp:RequiredFieldValidator>
            </div>

            <br />

            <div>
                <asp:Label ID="lblLanguage"  CssClass="label" runat="server" Text="Language Spoken:"></asp:Label> <br />
                <asp:TextBox ID="txtLanguage" CssClass="txt" runat="server"></asp:TextBox>

                <asp:RequiredFieldValidator ID="reqLanguage" runat="server" ErrorMessage="Enter your spoken language." ControlToValidate="txtLanguage" Text="*" 
                    Font-Bold="true" ForeColor="Red"></asp:RequiredFieldValidator>
            </div>

            <br />

            <asp:Button ID="btnRegister" CssClass="btn" OnClick="btnRegister_Click" runat="server" Text="Join Now" />

            <br />
            <br />

            <asp:Label ID="lblError" runat="server" Font-Bold="true" ForeColor="Red" Font-Names="Calibri"></asp:Label>

            <asp:ValidationSummary ID="ValidationSummary" ForeColor="Red" Font-Names="Calibri" runat="server" />

        </div>
    </form>
</body>
</html>
