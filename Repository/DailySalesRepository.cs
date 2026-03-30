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
                string query = @"INSERT INTO tblDailySales
        (LogDate, TeamID, PartyID, SalesAmount, Remarks)
        VALUES
        (@LogDate, @TeamID, @PartyID, @SalesAmount, @Remarks)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@LogDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@TeamID", model.TeamID);
                cmd.Parameters.AddWithValue("@PartyID", model.PartyID);
                cmd.Parameters.AddWithValue("@SalesAmount", model.SalesAmount);
                cmd.Parameters.AddWithValue("@Remarks", model.Remarks ?? "");

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

    }
}
