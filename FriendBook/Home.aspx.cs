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
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack == false)
            {
                //Store the member's number and name in local variables
                string mbName = Session["MemberName"].ToString();
                string mbID = Session["MemberID"].ToString();

                lblWelcome.Text = "Welcome to Friend Book " + mbName;

                //Create the first row of the table dynamically
                TableRow myrow = new TableRow();
                myrow.BackColor = Color.Red;

                //Create the first cell of the row
                TableCell mycell = new TableCell();
                mycell.Text = "Title";
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                myrow.Cells.Add(mycell);

                //Create the second cell of the row
                mycell = new TableCell();
                mycell.Text = "Sender";
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                myrow.Cells.Add(mycell);

                //Create the third cell of the row
                mycell = new TableCell();
                mycell.Text = "Actions";
                mycell.ForeColor = Color.White;
                mycell.Font.Name = "Arial";
                myrow.Cells.Add(mycell);

                //Add the row to the table
                tabMessages.Rows.Add(myrow);

                //Connect to the database to get the messages (ordered by Date) where the receiver is the logged-in member's number
                SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Jeffr\\source\\repos\\2025\\Fall\\420DW4AS\\FriendBook\\FriendBook\\App_Data\\FriendBookDB.mdf;Integrated Security=True");
                mycon.Open();
                string sql = "SELECT Messages.Title, Members.Name, Messages.New, Messages.MessageID ";
                sql += "FROM Messages, Members ";
                sql += "WHERE Members.Id = Messages.Sender AND ";
                sql += "Receiver=@rcvNum ORDER BY Date";
                SqlCommand mycmd = new SqlCommand(sql, mycon);
                mycmd.Parameters.AddWithValue("@rcvNum", mbID);
                SqlDataReader myrder = mycmd.ExecuteReader();
                int msgCount = 0; //To count the number of messages found

                //Loop to read all the messages found, and create a row for each message
                while (myrder.Read() == true)
                {
                    msgCount += 1;

                    //Create a new row
                    myrow = new TableRow();

                    //Create the first cell of the row for Titles
                    mycell = new TableCell();
                    mycell.Text = myrder["Title"].ToString();
                    mycell.ForeColor = Color.White;
                    mycell.Font.Name = "Arial";
                    mycell.Font.Bold = false;
                    myrow.Cells.Add(mycell);

                    //Create the second cell of the row for Senders
                    mycell = new TableCell();
                    mycell.Text = myrder["Name"].ToString();
                    mycell.ForeColor = Color.White;
                    mycell.Font.Name = "Arial";
                    mycell.Font.Bold = false;
                    myrow.Cells.Add(mycell);

                    //Create the third cell of the row for Actions
                    mycell = new TableCell();
                    //Recuperate and store the value of each MessageID, to be sent to the read and delete pages
                    int valueID = Convert.ToInt32(myrder["MessageID"]);
                    string tmp = "&nbsp;<a href='readmessage.aspx?msgID=" + valueID + "' style='color: white;'>Read</a>&nbsp;&nbsp;&nbsp;";
                    tmp += "<a href='deletemessage.aspx?msgID=" + valueID + "' style='color: white;'>Delete</a>";
                    myrow.Cells.Add(mycell);
                    mycell.Text = tmp;
                    mycell.ForeColor = Color.White;
                    mycell.Font.Name = "Arial";
                    mycell.Font.Bold = false;

                    //Before adding the row to the table
                    //Verify if the message is new, then change the background color of the row
                    if (myrder["New"].ToString() == "True")
                    {
                        myrow.BackColor = Color.Green;
                    }

                    //Add the row to the table
                    tabMessages.Rows.Add(myrow);
                }
                myrder.Close();
                mycon.Close();

                lblMail.Text = "You have " + msgCount + " messages.";
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Response.Redirect("Search.aspx");
        }

        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }
    }
}