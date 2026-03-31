using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class DailyPaymentRepository : IDailyPaymentRepository
    {
        private readonly string _con;

        public DailyPaymentRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }

        public List<PaymentLog> GetAll()
        {
            List<PaymentLog> list = new List<PaymentLog>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT 
                            l.LogID,
                            l.LogDate,
                            l.TeamID,
                            l.PartyID,
                            p.PartyName,
                            l.PaymentAmount,
                            l.Remarks
                         FROM tblDailyPayment l
                         INNER JOIN tblSalesParty p 
                         ON l.PartyID = p.PartyID";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new PaymentLog
                    {
                        LogID = Convert.ToInt32(reader["LogID"]),
                        LogDate = Convert.ToDateTime(reader["LogDate"]),
                        TeamID = Convert.ToInt32(reader["TeamID"]),
                        PartyID = Convert.ToInt32(reader["PartyID"]),
                        PartyName = reader["PartyName"].ToString(), // 👈 ADD THIS
                        PaymentAmount = Convert.ToDecimal(reader["PaymentAmount"]),
                        Remarks = reader["Remarks"].ToString()
                    });
                }
            }

            return list;
        }

        public bool Insert(PaymentLog model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"INSERT INTO tblDailyPayment
        (LogDate, TeamID, PartyID, PaymentAmount, Remarks)
        VALUES
        (@LogDate, @TeamID, @PartyID, @PaymentAmount, @Remarks)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@LogDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@TeamID", model.TeamID);
                cmd.Parameters.AddWithValue("@PartyID", model.PartyID);
                cmd.Parameters.AddWithValue("@PaymentAmount", model.PaymentAmount);
                cmd.Parameters.AddWithValue("@Remarks", model.Remarks ?? "");

                con.Open();


                return cmd.ExecuteNonQuery() > 0;
            }
        }

    }
}
