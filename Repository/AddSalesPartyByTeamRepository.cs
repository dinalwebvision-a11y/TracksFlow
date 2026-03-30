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
 TotalBusiness, TotalOutstanding, TotalBalance, IsDisable, CustomerID, CreatedBy)
VALUES
(@PartyName, @MobileNumber, @EmailID, @CompanyName, @GSTNumber, @DOB, @OfficeAddress,
 0, 0, 0, 0, @CustomerID, @CreatedBy)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PartyName", model.PartyName);
                cmd.Parameters.AddWithValue("@MobileNumber", model.MobileNumber);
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

    }
}
