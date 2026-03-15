using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FriendBook
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("Register.aspx");
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Recuperate the user's input
            string emlInput = txtEmail.Text.Trim();
            string pwdInput = txtPassword.Text.Trim();

            // Connect to DB
            SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Jeffr\\source\\repos\\2025\\Fall\\420DW4AS\\FriendBook\\FriendBook\\App_Data\\FriendBookDB.mdf;Integrated Security=True");
            mycon.Open();

            // SQL with 2 parameters (variables with @)
            string sql = "SELECT Id, Name, Email FROM Members ";
            sql += "WHERE Email =@eml AND Password =@pwd";
            SqlCommand mycmd = new SqlCommand(sql, mycon);

            // Create the parameters declared in the SQL statement
            mycmd.Parameters.AddWithValue("@eml", emlInput);
            mycmd.Parameters.AddWithValue("@pwd", pwdInput);

            SqlDataReader myrder = mycmd.ExecuteReader();

            // Test if a member was found
            if (myrder.Read() == true) // Member found
            {
                // Save the member's ID and name in a global variables
                Session["MemberID"] = myrder["Id"];
                Session["MemberName"] = myrder["Name"];

                // Recuperate in the login page and display in home page
                myrder.Close();
                mycon.Close();
                // Username and Password = ok: so go to home page
                Response.Redirect("Home.aspx");
            }
            else // Member not found
            {
                myrder.Close();
                mycon.Close();
                lblError.Text = "Invalid login credentials.";
            }
        }
    }
}