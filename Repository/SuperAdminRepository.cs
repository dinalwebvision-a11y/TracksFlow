using Microsoft.Data.SqlClient;
using System.Data.Common;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class SuperAdminRepository : ISuperAdminRepository
    {
        private readonly string _conn;

        public SuperAdminRepository(IConfiguration configuration)
        {
            _conn = configuration.GetConnectionString("CRMDatabase");
        }

        public SuperAdmin Login(string username, string password)
        {
            SuperAdmin user = null;

            using (SqlConnection con = new SqlConnection(_conn))
            {
                string query = "SELECT * FROM tblUser WHERE UserName=@UserName AND UserPassword=@UserPassword";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@UserName", username);
                cmd.Parameters.AddWithValue("@UserPassword", password);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    user = new SuperAdmin
                    {
                        UserID = Convert.ToInt32(dr["UserID"]),
                        UserName = dr["UserName"].ToString()
                    };
                }
            }

            return user;
        }
    }

}

