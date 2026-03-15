using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FriendBook
{
    public partial class readmessage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false)
            {
                //Recuperate the value of the variable msgID sent from the page homeOmnivox.aspx
                //this variable contains the messageID of the message to find and display here
                int IdMsg2read = Convert.ToInt32(Request.QueryString["msgID"]);

                //Connect to the database to get the message where the id is the sentID
                SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Jeffr\\source\\repos\\2025\\Fall\\420DW4AS\\FriendBook\\FriendBook\\App_Data\\FriendBookDB.mdf;Integrated Security=True");
                mycon.Open();
                string sql = "SELECT Messages.*, Members.Name ";
                sql += "FROM Messages, Members ";
                sql += "WHERE Members.Id = Messages.Sender AND ";
                sql += "MessageID=@idmess";
                SqlCommand mycmd = new SqlCommand(sql, mycon);
                mycmd.Parameters.AddWithValue("@idmess", IdMsg2read);
                SqlDataReader myrder = mycmd.ExecuteReader();

                if (myrder.Read() == true)
                {
                    lblTitle.Text = myrder["Title"].ToString();
                    lblSender.Text = myrder["Name"].ToString();
                    lblDate.Text = myrder["Date"].ToString();
                    lblMessage.Text = myrder["Body"].ToString();
                }

                myrder.Close();
                mycon.Close();

            }
        }

        protected void btnReturn_Click(object sender, EventArgs e)
        {
            //After reading this message, we must change its property new into false
            //Recuperate the value of the variable msgID sent from the page homeOmnivox.aspx
            //this variable contains the messageID of the message to find and display here
            int IdMsg2read = Convert.ToInt32(Request.QueryString["msgID"]);

            //Connect to db and change "New" of the message to false
            SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Jeffr\\source\\repos\\2025\\Fall\\420DW4AS\\FriendBook\\FriendBook\\App_Data\\FriendBookDB.mdf;Integrated Security=True");
            mycon.Open();
            string sql = "UPDATE Messages SET New='False' ";
            sql += "WHERE MessageID=@idmess";
            SqlCommand mycmd = new SqlCommand(sql, mycon);
            mycmd.Parameters.AddWithValue("@idmess", IdMsg2read);

            //Execute the update sql statement
            mycmd.ExecuteNonQuery();
            mycon.Close();

            //Go back to the messages page
            Response.Redirect("Home.aspx");
        }
    }
}