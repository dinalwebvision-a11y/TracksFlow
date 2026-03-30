using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class IncomeEntryRepository : IIncomeEntryRepository
    {
        private readonly string _con;

        public IncomeEntryRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }
        public List<TypeModel> GetTypes()
        {
            List<TypeModel> list = new List<TypeModel>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT TypeID, TypeName FROM TblType";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new TypeModel
                    {
                        TypeID = Convert.ToInt32(dr["TypeID"]),
                        TypeName = dr["TypeName"].ToString()
                    });
                }
            }
            return list;
        }

        public void Insert(AccountModel model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"INSERT INTO TblAccount
        (LogDate, CustomerID, TypeID, Amount, Remarks)
        VALUES
        (@LogDate, @CustomerID, @TypeID, @Amount, @Remarks)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@LogDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@CustomerID", model.CustomerID);
                cmd.Parameters.AddWithValue("@TypeID", model.TypeID);
                cmd.Parameters.AddWithValue("@Amount", model.Amount);
                cmd.Parameters.AddWithValue("@Remarks", model.Remarks ?? "");

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<AccountModel> GetAll()
        {
            List<AccountModel> list = new List<AccountModel>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT * FROM TblAccount ORDER BY LogID DESC";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new AccountModel
                    {
                        LogID = Convert.ToInt32(dr["LogID"]),
                        LogDate = Convert.ToDateTime(dr["LogDate"]),
                        CustomerID = Convert.ToInt32(dr["CustomerID"]),
                        TypeID = Convert.ToInt32(dr["TypeID"]),
                        Amount = Convert.ToDecimal(dr["Amount"]),
                        Remarks = dr["Remarks"].ToString()
                    });
                }
            }
            return list;
        }

    }
}
