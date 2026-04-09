using Microsoft.Data.SqlClient;
using Razorpay.Api;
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
        public List<TypeModel> GetIncomeTypes(int customerId)
        {
            List<TypeModel> list = new List<TypeModel>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT TypeID, TypeName 
                         FROM TblType 
                         WHERE TypeMode = 'Income' AND CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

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

        public List<TypeModel> GetExpenseTypes(int customerId)
        {
            List<TypeModel> list = new List<TypeModel>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT TypeID, TypeName 
                         FROM TblType 
                         WHERE TypeMode = 'Expense' AND CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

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

        public AccountModel GetById(int id)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT LogID, TypeID, Amount, Remarks
                         FROM TblAccount
                         WHERE LogID = @LogID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@LogID", id);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new AccountModel
                    {
                        LogID = Convert.ToInt32(reader["LogID"]),
                        TypeID = Convert.ToInt32(reader["TypeID"]),
                        Amount = Convert.ToDecimal(reader["Amount"]),
                        Remarks = reader["Remarks"].ToString()
                    };
                }
            }

            return null;
        }

        public bool Update(AccountModel model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"UPDATE TblAccount
                         SET TypeID = @TypeID,
                             Amount = @Amount,
                             Remarks = @Remarks
                         WHERE LogID = @LogID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@LogID", model.LogID);
                cmd.Parameters.AddWithValue("@TypeID", model.TypeID);
                cmd.Parameters.AddWithValue("@Amount", model.Amount);
                cmd.Parameters.AddWithValue("@Remarks", model.Remarks ?? "");

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }


        public List<AccountModel> GetIncomeAll(int customerid)
        {
            List<AccountModel> list = new List<AccountModel>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT A.*
            FROM TblAccount A
            INNER JOIN tblType T ON A.TypeID = T.TypeID
            WHERE T.TypeMode = 'Income'
            AND A.CustomerID = @CustomerID
            ORDER BY A.LogID DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerid);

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

        public List<AccountModel> GetExpenseAll(int customerid)
        {
            List<AccountModel> list = new List<AccountModel>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT A.*
            FROM TblAccount A
            INNER JOIN tblType T ON A.TypeID = T.TypeID
            WHERE T.TypeMode = 'Expense'
AND A.CustomerID = @CustomerID
            ORDER BY A.LogID DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerid);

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
        public bool IncomeDelete(int logId, int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"DELETE FROM TblAccount 
                         WHERE LogID = @LogID AND CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@LogID", logId);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                int rows = cmd.ExecuteNonQuery();

                return rows > 0;
            }
        }

        public bool ExpenseDelete(int logId, int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"DELETE FROM TblAccount 
                         WHERE LogID = @LogID AND CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@LogID", logId);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                int rows = cmd.ExecuteNonQuery();

                return rows > 0;
            }
        }

    }
}
