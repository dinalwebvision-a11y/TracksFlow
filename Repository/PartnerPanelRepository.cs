using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class PartnerPanelRepository : IPartnerPanelRepository
    {
            private readonly string _con;

            public PartnerPanelRepository(IConfiguration configuration)
            {
                _con = configuration.GetConnectionString("CRMDatabase");
            }

            // 🔹 LOGIN METHOD
            public Partner Login(string mobile, string password)
            {
                Partner partner = null;

                using (SqlConnection con = new SqlConnection(_con))
                {
                    string query = @"SELECT PartnerID, PartnerName, MobileNumber 
                             FROM tblPartner 
                             WHERE MobileNumber = @Mobile AND Password = @Password";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Mobile", mobile);
                    cmd.Parameters.AddWithValue("@Password", password);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        partner = new Partner
                        {
                            PartnerID = Convert.ToInt32(dr["PartnerID"]),
                            PartnerName = dr["PartnerName"].ToString(),
                            MobileNumber = dr["MobileNumber"].ToString()
                        };
                    }
                }

                return partner;
            }
        }

    }
