using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class TeamPanelRepository : ITeamPanelRepository
    {

        private readonly string _con;

        public TeamPanelRepository(IConfiguration config)
        {
            _con = config.GetConnectionString("CRMDatabase");
        }

        public SalesTeam Login(string mobileNumber, string password)
        {
            SalesTeam user = null;

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT TeamID, UserName, MobileNumber 
                         FROM TblSalesTeam
                         WHERE MobileNumber = @MobileNumber 
                         AND UserPassword = @UserPassword";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MobileNumber", mobileNumber);
                cmd.Parameters.AddWithValue("@UserPassword", password);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    user = new SalesTeam
                    {
                         TeamID= Convert.ToInt32(reader["TeamID"]),
                        UserName = reader["UserName"].ToString(),
                        MobileNumber = reader["MobileNumber"].ToString()
                    };
                }
            }

            return user;
        }

        public SalesTeam PaymentTeamLogin(string mobileNumber, string password)
        {
            SalesTeam user = null;

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT TeamID, UserName, MobileNumber 
                         FROM tblPaymentTeam
                         WHERE MobileNumber = @MobileNumber 
                         AND UserPassword = @UserPassword";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MobileNumber", mobileNumber);
                cmd.Parameters.AddWithValue("@UserPassword", password);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    user = new SalesTeam
                    {
                        TeamID = Convert.ToInt32(reader["TeamID"]),
                        UserName = reader["UserName"].ToString(),
                        MobileNumber = reader["MobileNumber"].ToString()
                    };
                }
            }

            return user;
        }

    }
}
