using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FriendBook
{
    public partial class composemessage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack == false)
            {
                string displayRceivName = Request.QueryString["MemberID"];
                SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Jeffr\\source\\repos\\2025\\Fall\\420DW4AS\\FriendBook\\FriendBook\\App_Data\\FriendBookDB.mdf;Integrated Security=True");
                mycon.Open();
                string sql = "SELECT Id, Name FROM Members ";
                sql += "WHERE Id=@rceivId";
                SqlCommand mycmd = new SqlCommand(sql, mycon);
                mycmd.Parameters.AddWithValue("@rceivId", displayRceivName);
                SqlDataReader myrder = mycmd.ExecuteReader();

                if (myrder.Read() == true)
                {
                    lblDisplayName.Text = myrder["Name"].ToString();
                }

                myrder.Close();
                mycon.Close();
            }
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            // Recuperate the logged-in member's number
            string senderNum = Session["MemberID"].ToString();
            // Recuperate the recipient's number
            string receiverNum = Request.QueryString["MemberID"];
            // Recuperate the message's title and body
            string msgTitle = txtSubject.Text.Trim();
            string msgBody = txtMessage.Text.Trim();
            DateTime nowDateTime = DateTime.Now; // current date and time

            // Connect to DB
            SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Jeffr\\source\\repos\\2025\\Fall\\420DW4AS\\FriendBook\\FriendBook\\App_Data\\FriendBookDB.mdf;Integrated Security=True");
            mycon.Open();
            string sql = "INSERT INTO Messages (Title,Body,Date,New,Sender,Receiver) ";
            sql += "VALUES (@tit,@msg,@dat,'True',@snder,@rceiv)";
            SqlCommand mycmd = new SqlCommand(sql, mycon);
            mycmd.Parameters.AddWithValue("@tit", msgTitle);
            mycmd.Parameters.AddWithValue("@msg", msgBody);
            mycmd.Parameters.AddWithValue("@dat", nowDateTime);
            mycmd.Parameters.AddWithValue("@snder", senderNum);
            mycmd.Parameters.AddWithValue("@rceiv", receiverNum);
            mycmd.ExecuteNonQuery();
            mycon.Close();
            // Go to home page
            Response.Redirect("Home.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            // Go to search page
            Response.Redirect("Search.aspx");
        }
    }
}