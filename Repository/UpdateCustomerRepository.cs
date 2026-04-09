using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class UpdateCustomerRepository : IUpdateCustomerRepository
    {
        private readonly string _con;

        public UpdateCustomerRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }

        public void UpdateCustomer(Customer c)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"UPDATE tblCustomer SET 
                        CustomerName=@CustomerName,
                        MobileNumber=@MobileNumber,
                        EmailID=@EmailID,
                        CompanyName=@CompanyName,
                        OfficeAddress=@OfficeAddress,
                        GSTNumber=@GSTNumber,
                        ModuleID=@ModuleID,
                        DOB=@DOB,
                        HomeAddress=@HomeAddress,
                        ExpiredDate=@ExpiredDate,
                        SponsorID=@SponsorID,
                        UserPassword=@UserPassword,
                        StateID=@StateID,
                        PartnerID=@PartnerID
                        WHERE CustomerID=@CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerID", c.CustomerID);
                cmd.Parameters.AddWithValue("@CustomerName", c.CustomerName ?? "");
                cmd.Parameters.AddWithValue("@MobileNumber", c.MobileNumber ?? "");
                cmd.Parameters.AddWithValue("@EmailID", c.EmailID ?? "");
                cmd.Parameters.AddWithValue("@CompanyName", c.CompanyName ?? "");
                cmd.Parameters.AddWithValue("@OfficeAddress", c.OfficeAddress ?? "");
                cmd.Parameters.AddWithValue("@GSTNumber", c.GSTNumber ?? "");
                cmd.Parameters.AddWithValue("@ModuleID", c.ModuleID);
                cmd.Parameters.AddWithValue("@DOB", (object)c.DOB ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HomeAddress", c.HomeAddress ?? "");
                cmd.Parameters.AddWithValue("@ExpiredDate", (object)c.ExpiredDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SponsorID", (object)c.SponsorID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserPassword", c.UserPassword ?? "");
                cmd.Parameters.AddWithValue("@StateID", (object)c.StateID ?? DBNull.Value);
               // cmd.Parameters.AddWithValue("@PartnerID", (object)c.PartnerID ?? DBNull.Value);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Customer GetById(int id)
        {
            Customer c = new Customer();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT * FROM tblCustomer WHERE CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    c.CustomerID = Convert.ToInt32(dr["CustomerID"]);
                    c.CustomerName = dr["CustomerName"]?.ToString();
                    c.MobileNumber = dr["MobileNumber"]?.ToString();
                    c.EmailID = dr["EmailID"]?.ToString();
                    c.CompanyName = dr["CompanyName"]?.ToString();
                    c.OfficeAddress = dr["OfficeAddress"]?.ToString();
                    c.GSTNumber = dr["GSTNumber"]?.ToString();
                    c.ModuleID = dr["ModuleID"] != DBNull.Value ? Convert.ToInt32(dr["ModuleID"]) : 0;
                    c.DOB = dr["DOB"] != DBNull.Value ? Convert.ToDateTime(dr["DOB"]) : (DateTime?)null;
                    c.HomeAddress = dr["HomeAddress"]?.ToString();
                    c.RegisterDate = Convert.ToDateTime(dr["RegisterDate"]);
                    c.ExpiredDate = dr["ExpiredDate"] != DBNull.Value ? Convert.ToDateTime(dr["ExpiredDate"]) : (DateTime?)null;
                    c.IPAddress = dr["IPAddress"]?.ToString();
                    c.SponsorID = dr["SponsorID"] != DBNull.Value ? Convert.ToInt32(dr["SponsorID"]) : (int?)null;
                    c.UserPassword = dr["UserPassword"]?.ToString();
                    c.StateID = dr["StateID"] != DBNull.Value ? Convert.ToInt32(dr["StateID"]) : (int?)null;
                   // c.PartnerID = dr["PartnerID"] != DBNull.Value ? Convert.ToInt32(dr["PartnerID"]) : (int?)null;
                }
            }

            return c;
        }

        public List<State> GetStates()
        {
            List<State> list = new List<State>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT StateID, StateName FROM tblState ORDER BY StateName";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new State
                    {
                        StateID = Convert.ToInt32(dr["StateID"]),
                        StateName = dr["StateName"].ToString()
                    });
                }
            }

            return list;
        }

    }
}
