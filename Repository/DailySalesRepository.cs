using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class DailySalesRepository : IDailySalesRepository
    {
        private readonly string _con;

        public DailySalesRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }

        public List<SalesLog> GetAll()
        {
            List<SalesLog> list = new List<SalesLog>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT 
                            l.LogID,
                            l.LogDate,
                            l.TeamID,
                            l.PartyID,
                            p.PartyName,
                            l.SalesAmount,
                            l.Remarks
                         FROM tblDailySales l
                         INNER JOIN tblSalesParty p 
                         ON l.PartyID = p.PartyID";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new SalesLog
                    {
                        LogID = Convert.ToInt32(reader["LogID"]),
                        LogDate = Convert.ToDateTime(reader["LogDate"]),
                        TeamID = Convert.ToInt32(reader["TeamID"]),
                        PartyID = Convert.ToInt32(reader["PartyID"]),
                        PartyName = reader["PartyName"].ToString(), // 👈 ADD THIS
                        SalesAmount = Convert.ToDecimal(reader["SalesAmount"]),
                        Remarks = reader["Remarks"].ToString()
                    });
                }
            }

            return list;
        }

        public bool Insert(SalesLog model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open();

                SqlTransaction trans = con.BeginTransaction();

                try
                {
                    // 1. Insert into tblDailySales
                    string insertQuery = @"INSERT INTO tblDailySales
            (LogDate, TeamID, PartyID, SalesAmount, Remarks)
            VALUES
            (@LogDate, @TeamID, @PartyID, @SalesAmount, @Remarks)";

                    SqlCommand cmd = new SqlCommand(insertQuery, con, trans);

                    cmd.Parameters.AddWithValue("@LogDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@TeamID", model.TeamID);
                    cmd.Parameters.AddWithValue("@PartyID", model.PartyID);
                    cmd.Parameters.AddWithValue("@SalesAmount", model.SalesAmount);
                    cmd.Parameters.AddWithValue("@Remarks", model.Remarks ?? "");

                    cmd.ExecuteNonQuery();

                    // 2. Update TotalBusiness in tblSalesParty
                    string updateQuery = @"UPDATE tblSalesParty
                                   SET TotalBusiness = ISNULL(TotalBusiness,0) + @SalesAmount
                                   WHERE PartyID = @PartyID";

                    SqlCommand cmdUpdate = new SqlCommand(updateQuery, con, trans);

                    cmdUpdate.Parameters.AddWithValue("@SalesAmount", model.SalesAmount);
                    cmdUpdate.Parameters.AddWithValue("@PartyID", model.PartyID);

                    cmdUpdate.ExecuteNonQuery();

                    // Commit both
                    trans.Commit();

                    return true;
                }
                catch
                {
                    trans.Rollback();
                    return false;
                }
            }
        }

    }
}
