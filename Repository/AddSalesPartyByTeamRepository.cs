using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class AddSalesPartyByTeamRepository : IAddSalesPartyByTeamRepository
    {
        private readonly string _con;

        public AddSalesPartyByTeamRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }
        public bool Insert(SalesParty model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"INSERT INTO tblSalesParty
(PartyName, MobileNumber, EmailID, CompanyName, GSTNumber, DOB, OfficeAddress,
 TotalBusiness, TotalOutstanding, TotalCollection, IsDisable, CustomerID, CreatedBy)
VALUES
(@PartyName, @MobileNumber, @EmailID, @CompanyName, @GSTNumber, @DOB, @OfficeAddress,
 0, 0, 0, 0, @CustomerID, @CreatedBy)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PartyName", model.PartyName);
                cmd.Parameters.AddWithValue("@MobileNumber", model.MobileNumber ?? "");
                cmd.Parameters.AddWithValue("@EmailID", model.EmailID ?? "");
                cmd.Parameters.AddWithValue("@CompanyName", model.CompanyName ?? "");
                cmd.Parameters.AddWithValue("@GSTNumber", model.GSTNumber ?? "");
                cmd.Parameters.AddWithValue("@DOB", (object)model.DOB ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OfficeAddress", model.OfficeAddress ?? "");
                cmd.Parameters.AddWithValue("@CustomerID", model.CustomerID);
                cmd.Parameters.AddWithValue("@CreatedBy", model.CreatedBy ?? "");

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public int GetCustomerIdByTeam(int teamId)
        {
            int customerId = 0;

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT CustomerID FROM TblSalesTeam WHERE TeamID = @TeamID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TeamID", teamId);

                con.Open();

                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    customerId = Convert.ToInt32(result);
                }
            }

            return customerId;
        }

        //public List<SalesParty> GetPartyByUser(string username)
        //{
        //    List<SalesParty> list = new List<SalesParty>();

        //    using (SqlConnection con = new SqlConnection(_con))
        //    {
        //        string query = @"
        //SELECT 
        //    PartyID,
        //    PartyName,
        //    MobileNumber,
        //    EmailID,
        //    CompanyName,
        //    GSTNumber,
        //    DOB,
        //    OfficeAddress,
        //    TotalBusiness,
        //    TotalOutstanding,
        //    TotalBalance,
        //    IsDisable,
        //    CustomerID,
        //    CreatedBy
        //FROM tblSalesParty
        //WHERE CreatedBy = @CreatedBy
        //AND CustomerID = @CustomerID   -- ✅ Recommended
        //AND ISNULL(IsDisable,0) = 0    -- optional (active only)
        //";

        //        SqlCommand cmd = new SqlCommand(query, con);
        //        cmd.Parameters.AddWithValue("@CreatedBy", username);
        //        //cmd.Parameters.AddWithValue("@CustomerID", customerId);

        //        con.Open();
        //        SqlDataReader dr = cmd.ExecuteReader();

        //        while (dr.Read())
        //        {
        //            list.Add(new SalesParty
        //            {
        //                PartyID = Convert.ToInt32(dr["PartyID"]),
        //                PartyName = dr["PartyName"].ToString(),
        //                MobileNumber = dr["MobileNumber"].ToString(),
        //                EmailID = dr["EmailID"].ToString(),
        //                CompanyName = dr["CompanyName"].ToString(),
        //                GSTNumber = dr["GSTNumber"].ToString(),
        //                OfficeAddress = dr["OfficeAddress"].ToString(),
        //                TotalBusiness = dr["TotalBusiness"] != DBNull.Value ? Convert.ToDecimal(dr["TotalBusiness"]) : 0,
        //                TotalOutstanding = dr["TotalOutstanding"] != DBNull.Value ? Convert.ToDecimal(dr["TotalOutstanding"]) : 0,
        //                TotalBalance = dr["TotalBalance"] != DBNull.Value ? Convert.ToDecimal(dr["TotalBalance"]) : 0,
        //                IsDisable = dr["IsDisable"] != DBNull.Value && Convert.ToBoolean(dr["IsDisable"]),
        //                CustomerID = Convert.ToInt32(dr["CustomerID"]),
        //                CreatedBy = dr["CreatedBy"].ToString()
        //            });
        //        }
        //    }

        //    return list;
        //}

    }
}
