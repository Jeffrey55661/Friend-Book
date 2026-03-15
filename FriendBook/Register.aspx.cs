using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FriendBook
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            //Recuperate the user input
            string nameInput = txtName.Text.Trim();
            string emailInput = txtEmail.Text.Trim();
            DateTime birthdateInput = Convert.ToDateTime(txtBirthdate.Text);
            string pwdInput = txtPassword.Text.Trim();
            string chosenGender = cboGender.SelectedItem.Text;
            string raceInput = txtRace.Text.Trim();
            string cityInput = txtCity.Text.Trim();
            string languageInput = txtLanguage.Text.Trim();

            // Connect to DB
            SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Jeffr\\source\\repos\\2025\\Fall\\420DW4AS\\FriendBook\\FriendBook\\App_Data\\FriendBookDB.mdf;Integrated Security=True");
            mycon.Open();

            //Verification: is the email already taken?
            string sql = "SELECT Name FROM Members WHERE Email = @eml";
            SqlCommand mycmd = new SqlCommand(sql, mycon);

            mycmd.Parameters.AddWithValue("@eml", emailInput);

            SqlDataReader myrder = mycmd.ExecuteReader();

            if (myrder.Read() == true) //Email already taken
            {
                myrder.Close();
                mycon.Close();
                lblError.Text = "Email already taken. Please use another one.";
            }
            else //Not yet a member: register him/her
            {
                myrder.Close();
                //Insert new member in the Members table
                sql = "INSERT INTO Members (Name,Email,Password,Birthdate,Gender,Race,City,Language) ";
                sql += "VALUES (@nam,@eml,@pwd,@date,@gendr,@rce,@cit,@lang)";
                SqlCommand mycmd2 = new SqlCommand(sql, mycon);
                mycmd2.Parameters.AddWithValue("@nam", nameInput);
                mycmd2.Parameters.AddWithValue("@eml", emailInput);
                mycmd2.Parameters.AddWithValue("@pwd", pwdInput);
                mycmd2.Parameters.AddWithValue("@date", birthdateInput);
                mycmd2.Parameters.AddWithValue("@gendr", chosenGender);
                mycmd2.Parameters.AddWithValue("@rce", raceInput);
                mycmd2.Parameters.AddWithValue("@cit", cityInput);
                mycmd2.Parameters.AddWithValue("@lang", languageInput);
                mycmd2.ExecuteNonQuery();
                mycon.Close();
                //Go to the login page
                Response.Redirect("Login.aspx");
            }
        }
    }
}