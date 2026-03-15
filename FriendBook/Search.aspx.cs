using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FriendBook
{
    public partial class Search : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack == false)
            {
                string mbName = Session["MemberName"].ToString();
                string mbID = Session["MemberID"].ToString();

                lblWelcome.Text = "Welcome to Lavalife " + mbName;

                //Populate Gender
                ListItem firstElmt = new ListItem("None", "0");
                firstElmt.Selected = true;
                cboGender.Items.Add(firstElmt);

                cboGender.Items.Add(new ListItem("Male", "1"));
                cboGender.Items.Add(new ListItem("Female", "2"));
                cboGender.Items.Add(new ListItem("Other", "3"));

                //Add first element of race
                ListItem firstElmt2 = new ListItem("None", "0");
                firstElmt2.Selected = true;
                cboRace.Items.Add(firstElmt2);

                //Add first element of city
                ListItem firstElmt3 = new ListItem("None", "0");
                firstElmt3.Selected = true;
                cboCity.Items.Add(firstElmt3);

                //Add first element of language
                ListItem firstElmt4 = new ListItem("None", "0");
                firstElmt4.Selected = true;
                cboLanguage.Items.Add(firstElmt4);

                //Create the first row of the table dynamically
                TableRow myrow = new TableRow();
                myrow.BackColor = Color.Red;

                //Create the first cell of the row
                TableCell mycell = new TableCell();
                mycell.Text = "Name";
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                myrow.Cells.Add(mycell);

                //Create the second cell of the row
                mycell = new TableCell();
                mycell.Text = "Age";
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                myrow.Cells.Add(mycell);

                //Create the third cell of the row
                mycell = new TableCell();
                mycell.Text = "Birthday";
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                myrow.Cells.Add(mycell);

                //Create the fourth cell of the row
                mycell = new TableCell();
                mycell.Text = "Gender";
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                myrow.Cells.Add(mycell);

                //Create the fifth cell of the row
                mycell = new TableCell();
                mycell.Text = "Race";
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                myrow.Cells.Add(mycell);

                //Create the sixth cell of the row
                mycell = new TableCell();
                mycell.Text = "City";
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                myrow.Cells.Add(mycell);

                //Create the seventh cell of the row
                mycell = new TableCell();
                mycell.Text = "Language Spoken";
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                myrow.Cells.Add(mycell);

                //Create the eighth cell of the row
                mycell = new TableCell();
                mycell.Text = "Send a Message";
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                myrow.Cells.Add(mycell);

                //Add the row to the table
                tabMembers.Rows.Add(myrow);

                //Connect to the database to get the members (ordered by Name)
                SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Jeffr\\source\\repos\\2025\\Fall\\420DW4AS\\FriendBook\\FriendBook\\App_Data\\FriendBookDB.mdf;Integrated Security=True");
                mycon.Open();
                string sql = "SELECT Id, Name, Birthdate, Gender, Race, City, Language ";
                sql += "FROM Members ";
                sql += "WHERE Id!=@myID ";
                sql += "ORDER BY Name";
                SqlCommand mycmd = new SqlCommand(sql, mycon);
                mycmd.Parameters.AddWithValue("@myId", mbID);
                SqlDataReader myrder = mycmd.ExecuteReader();

                while (myrder.Read() == true)
                {

                    myrow = new TableRow();

                    //Name
                    mycell = new TableCell();
                    mycell.Text = myrder["Name"].ToString();
                    mycell.ForeColor = Color.White;
                    mycell.Font.Name = "Arial";
                    mycell.Font.Bold = false;
                    myrow.Cells.Add(mycell);

                    //Age
                    mycell = new TableCell();
                    var bday = Convert.ToDateTime(myrder["Birthdate"]);
                    var today = DateTime.Today;
                    int age = today.Year - bday.Year;
                    if (bday.Date > today.AddYears(-age)) age--;
                    mycell.Text = age.ToString();
                    mycell.ForeColor = Color.White;
                    mycell.Font.Name = "Arial";
                    mycell.Font.Bold = false;
                    myrow.Cells.Add(mycell);

                    //Birthdate
                    mycell = new TableCell(); 
                    mycell.Text = Convert.ToDateTime(myrder["Birthdate"]).ToString("yyyy-MM-dd");
                    mycell.ForeColor = Color.White;
                    mycell.Font.Name = "Arial";
                    mycell.Font.Bold = false;
                    myrow.Cells.Add(mycell);

                    //Gender
                    mycell = new TableCell();
                    mycell.Text = myrder["Gender"].ToString();
                    mycell.ForeColor = Color.White;
                    mycell.Font.Name = "Arial";
                    mycell.Font.Bold = false;
                    myrow.Cells.Add(mycell);

                    //Race
                    mycell = new TableCell();
                    mycell.Text = myrder["Race"].ToString();
                    mycell.ForeColor = Color.White;
                    mycell.Font.Name = "Arial";
                    mycell.Font.Bold = false;
                    myrow.Cells.Add(mycell);

                    //City
                    mycell = new TableCell();
                    mycell.Text = myrder["City"].ToString();
                    mycell.ForeColor = Color.White;
                    mycell.Font.Name = "Arial";
                    mycell.Font.Bold = false;
                    myrow.Cells.Add(mycell);

                    //Language
                    mycell = new TableCell();
                    mycell.Text = myrder["Language"].ToString();
                    mycell.ForeColor = Color.White;
                    mycell.Font.Name = "Arial";
                    mycell.Font.Bold = false;
                    myrow.Cells.Add(mycell);

                    mycell = new TableCell();
                    //Recuperate and store the value of each member ID, to be sent to the details page
                    int valueID = Convert.ToInt32(myrder["Id"]);
                    string tmp = "<a href='composemessage.aspx?MemberID=" + valueID + "' style='color: white;'>Send a Message</a>";
                    myrow.Cells.Add(mycell);
                    mycell.Text = tmp;
                    mycell.ForeColor = Color.White;
                    mycell.Font.Name = "Arial";
                    mycell.Font.Bold = false;

                    //Add the row to the table
                    tabMembers.Rows.Add(myrow);

                    ListItem elmt = new ListItem();
                    elmt.Text = myrder["Race"].ToString();
                    cboRace.Items.Add(elmt);

                    ListItem elmt2 = new ListItem();
                    elmt2.Text = myrder["City"].ToString();
                    cboCity.Items.Add(elmt2);

                    ListItem elmt3 = new ListItem();
                    elmt3.Text = myrder["Language"].ToString();
                    cboLanguage.Items.Add(elmt3);
                }
                myrder.Close();
                mycon.Close();
            }
        }

        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Response.Redirect("Search.aspx");
        }

        protected void btnSort_Click(object sender, EventArgs e)
        {
            string mbID = Session["MemberID"].ToString();
            string gender = cboGender.SelectedItem.Text;
            string race = cboRace.SelectedItem.Text;
            string city = cboCity.SelectedItem.Text;
            string language = cboLanguage.SelectedItem.Text;

            //Create the first row of the table dynamically
            TableRow myrow = new TableRow();
            myrow.BackColor = Color.Red;

            //Create the first cell of the row
            TableCell mycell = new TableCell();
            mycell.Text = "Name";
            mycell.ForeColor = Color.White;
            mycell.Font.Name = "Arial";
            myrow.Cells.Add(mycell);

            //Create the second cell of the row
            mycell = new TableCell();
            mycell.Text = "Age";
            mycell.ForeColor = Color.White;
            mycell.Font.Name = "Arial";
            myrow.Cells.Add(mycell);

            //Create the third cell of the row
            mycell = new TableCell();
            mycell.Text = "Birthday";
            mycell.ForeColor = Color.White;
            mycell.Font.Name = "Arial";
            myrow.Cells.Add(mycell);

            //Create the fourth cell of the row
            mycell = new TableCell();
            mycell.Text = "Gender";
            mycell.ForeColor = Color.White;
            mycell.Font.Name = "Arial";
            myrow.Cells.Add(mycell);

            //Create the fifth cell of the row
            mycell = new TableCell();
            mycell.Text = "Race";
            mycell.ForeColor = Color.White;
            mycell.Font.Name = "Arial";
            myrow.Cells.Add(mycell);

            //Create the sixth cell of the row
            mycell = new TableCell();
            mycell.Text = "City";
            mycell.ForeColor = Color.White;
            mycell.Font.Name = "Arial";
            myrow.Cells.Add(mycell);

            //Create the seventh cell of the row
            mycell = new TableCell();
            mycell.Text = "Language Spoken";
            mycell.ForeColor = Color.White;
            mycell.Font.Name = "Arial";
            myrow.Cells.Add(mycell);

            //Create the eighth cell of the row
            mycell = new TableCell();
            mycell.Text = "Send a Message";
            mycell.ForeColor = Color.White;
            mycell.Font.Name = "Arial";
            myrow.Cells.Add(mycell);

            //Add the row to the table
            tabMembers.Rows.Add(myrow);

            //Connect to the database to get the members (ordered by Name)
            SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Jeffr\\source\\repos\\2025\\Fall\\420DW4AS\\FriendBook\\FriendBook\\App_Data\\FriendBookDB.mdf;Integrated Security=True");
            mycon.Open();
            string sql = "SELECT Id, Name, Birthdate, Gender, Race, City, Language ";
            sql += "FROM Members ";
            sql += "WHERE Id!=@myID ";

            if (gender != "None")
            {
                sql += "AND Gender = '" + gender + "' ";
            }
            if (race != "None")
            {
                sql += "AND Race = '" + race + "' ";
            }
            if (city != "None")
            {
                sql += "AND City = '" + city + "' ";
            }
            if (language != "None")
            {
                sql += "AND Language = '" + language + "' ";
            }

            sql += "ORDER BY Name";

            SqlCommand mycmd = new SqlCommand(sql, mycon);
            mycmd.Parameters.AddWithValue("@myID", mbID);

            SqlDataReader myrder = mycmd.ExecuteReader();

            while (myrder.Read() == true)
            {

                myrow = new TableRow();

                //Name
                mycell = new TableCell();
                mycell.Text = myrder["Name"].ToString();
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                mycell.Font.Bold = false;
                myrow.Cells.Add(mycell);

                //Age
                mycell = new TableCell();
                var bday = Convert.ToDateTime(myrder["Birthdate"]);
                var today = DateTime.Today;
                int age = today.Year - bday.Year;
                if (bday.Date > today.AddYears(-age)) age--;
                mycell.Text = age.ToString();
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                mycell.Font.Bold = false;
                myrow.Cells.Add(mycell);

                //Birthdate
                mycell = new TableCell();
                mycell.Text = Convert.ToDateTime(myrder["Birthdate"]).ToString("yyyy-MM-dd");
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                mycell.Font.Bold = false;
                myrow.Cells.Add(mycell);

                //Gender
                mycell = new TableCell();
                mycell.Text = myrder["Gender"].ToString();
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                mycell.Font.Bold = false;
                myrow.Cells.Add(mycell);

                //Race
                mycell = new TableCell();
                mycell.Text = myrder["Race"].ToString();
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                mycell.Font.Bold = false;
                myrow.Cells.Add(mycell);

                //City
                mycell = new TableCell();
                mycell.Text = myrder["City"].ToString();
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                mycell.Font.Bold = false;
                myrow.Cells.Add(mycell);

                //Language
                mycell = new TableCell();
                mycell.Text = myrder["Language"].ToString();
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                mycell.Font.Bold = false;
                myrow.Cells.Add(mycell);

                mycell = new TableCell();
                //Recuperate and store the value of each member ID, to be sent to the details page
                int valueID = Convert.ToInt32(myrder["Id"]);
                string tmp = "<a href='composemessage.aspx?MemberID=" + valueID + "' style='color: white;'>Send a Message</a>";
                myrow.Cells.Add(mycell);
                mycell.Text = tmp;
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                mycell.Font.Bold = false;

                //Add the row to the table
                tabMembers.Rows.Add(myrow);
            }
            myrder.Close();
            mycon.Close();
        }
    }
}