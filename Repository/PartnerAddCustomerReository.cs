using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class PartnerAddCustomerReository : IPartnerAddCustomerReository
    {
            private readonly string _con;

            public PartnerAddCustomerReository(IConfiguration configuration)
            {
                _con = configuration.GetConnectionString("CRMDatabase");
            }

            // 🔹 Get State List
            public List<State> GetStates()
            {
                List<State> states = new List<State>();

                using (SqlConnection con = new SqlConnection(_con))
                {
                    string query = "SELECT StateID, StateName FROM tblState";

                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        states.Add(new State
                        {
                            StateID = Convert.ToInt32(dr["StateID"]),
                            StateName = dr["StateName"].ToString()
                        });
                    }
                }

                return states;
            }

            // 🔹 Insert Customer
            public void Insert(Customer model)
            {
                using (SqlConnection con = new SqlConnection(_con))
                {
                    string query = @"INSERT INTO tblCustomer
(CustomerName, MobileNumber, EmailID, CompanyName, OfficeAddress, GSTNumber, ModuleID, DOB, HomeAddress, RegisterDate, ExpiredDate, IPAddress, SponsorID, UserPassword, StateID)
VALUES
(@CustomerName, @MobileNumber, @EmailID, @CompanyName, @OfficeAddress, @GSTNumber, @ModuleID, @DOB, @HomeAddress, @RegisterDate, @ExpiredDate, @IPAddress, @SponsorID, @UserPassword, @StateID)";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                    cmd.Parameters.AddWithValue("@MobileNumber", model.MobileNumber);
                    cmd.Parameters.AddWithValue("@EmailID", model.EmailID ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CompanyName", model.CompanyName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@OfficeAddress", model.OfficeAddress ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@GSTNumber", model.GSTNumber ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ModuleID", model.ModuleID ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DOB", model.DOB ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@HomeAddress", model.HomeAddress ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@RegisterDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@ExpiredDate", model.ExpiredDate ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@IPAddress", model.IPAddress ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@SponsorID", model.SponsorID ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@UserPassword", model.UserPassword);
                    cmd.Parameters.AddWithValue("@StateID", model.StateID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }


    }

