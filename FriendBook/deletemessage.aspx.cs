using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FriendBook
{
    public partial class deletemessage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Recuperate the value of the variable msgID sent from the page homeOmnivox.aspx
            //this variable contains the messageID of the message to find and delete from here
            int IdMsg2read = Convert.ToInt32(Request.QueryString["msgID"]);

            //Connect to db and delete the message that has this ID
            SqlConnection mycon = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\Jeffr\\source\\repos\\2025\\Fall\\420DW4AS\\FriendBook\\FriendBook\\App_Data\\FriendBookDB.mdf;Integrated Security=True");
            mycon.Open();
            string sql = "DELETE FROM Messages WHERE MessageID=@idmess";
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