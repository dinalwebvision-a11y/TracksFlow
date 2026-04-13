using Microsoft.Data.SqlClient;
using System.Diagnostics;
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

        public List<PaymentLog> GetAll(int teamId)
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
                            ON l.PartyID = p.PartyID
                         WHERE l.TeamID = @TeamID";   // 🔥 FILTER ADDED

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@TeamID", teamId); // 🔥 PARAMETER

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
                        PartyName = reader["PartyName"].ToString(),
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
                con.Open();

                using (SqlTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        // ================= INSERT PAYMENT =================
                        string insertQuery = @"INSERT INTO tblDailyPayment
                (LogDate, TeamID, PartyID, PaymentAmount, Remarks)
                VALUES
                (@LogDate, @TeamID, @PartyID, @PaymentAmount, @Remarks)";

                        SqlCommand cmd = new SqlCommand(insertQuery, con, trans);

                        cmd.Parameters.AddWithValue("@LogDate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@TeamID", model.TeamID);
                        cmd.Parameters.AddWithValue("@PartyID", model.PartyID);
                        cmd.Parameters.AddWithValue("@PaymentAmount", model.PaymentAmount);
                        cmd.Parameters.AddWithValue("@Remarks", model.Remarks ?? "");

                        cmd.ExecuteNonQuery();

                        // 2. Update TotalBusiness in tblSalesParty
                        string updateParty = @"UPDATE tblSalesParty
                       SET TotalCollection = ISNULL(TotalCollection,0) + @PaymentAmount,
                           TotalOutStanding = ISNULL(TotalOutStanding,0) - @PaymentAmount
                       WHERE PartyID = @PartyID";

                        SqlCommand cmdUpdateParty = new SqlCommand(updateParty, con, trans);
                        cmdUpdateParty.Parameters.AddWithValue("@PaymentAmount", model.PaymentAmount);
                        cmdUpdateParty.Parameters.AddWithValue("@PartyID", model.PartyID);

                        cmdUpdateParty.ExecuteNonQuery();


                        // ================= UPDATE TARGET =================
                        string updateTarget = @"
                UPDATE t
                SET 
                    t.Achieved = ISNULL(t.Achieved,0) + @Amount,
                    t.AchievedPer = 
                        CASE 
                            WHEN t.TargetAmount = 0 THEN 0
                            ELSE ((ISNULL(t.Achieved,0) + @Amount) * 100.0) / t.TargetAmount
                        END
                FROM tblPaymentTarget t
                JOIN tblYear y ON t.YearID = y.YearID
                JOIN tblMonth m ON t.MonthID = m.MonthID
                WHERE t.TeamID = @TeamID
                AND m.MonthNumber = @MonthNumber
                AND y.YearNo = @YearNo";

                        SqlCommand cmdTarget = new SqlCommand(updateTarget, con, trans);

                        cmdTarget.Parameters.AddWithValue("@Amount", model.PaymentAmount);
                        cmdTarget.Parameters.AddWithValue("@TeamID", model.TeamID);
                        cmdTarget.Parameters.AddWithValue("@MonthNumber", DateTime.Now.Month);
                        cmdTarget.Parameters.AddWithValue("@YearNo", DateTime.Now.Year);

                        cmdTarget.ExecuteNonQuery();

                        // ================= COMMIT =================
                        trans.Commit();
                        return true;
                    }
                    catch (Exception)
                    {
                        // ================= ROLLBACK =================
                        trans.Rollback();
                        return false;
                    }
                }
            }
        }

        public PaymentVM GetCurrentMonthTarget(int teamId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT 
    t.TargetAmount,
    t.Achieved,
    t.AchievedPer
FROM tblPaymentTarget t
JOIN tblMonth m ON t.MonthID = m.MonthID
JOIN tblYear y ON t.YearID = y.YearID
WHERE t.TeamID = @TeamID
AND m.MonthNumber = @MonthNumber
AND y.YearNo = @YearNo";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@TeamID", teamId);
                cmd.Parameters.AddWithValue("@MonthNumber", DateTime.Now.Month);
                cmd.Parameters.AddWithValue("@YearNo", DateTime.Now.Year);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                PaymentVM vm = new PaymentVM();

                if (dr.Read())
                {
                    vm.TargetAmount = Convert.ToDecimal(dr["TargetAmount"]);
                    vm.Achieved = Convert.ToDecimal(dr["Achieved"]);
                    vm.AchievedPer = Convert.ToDecimal(dr["AchievedPer"]);
                }

                return vm;
            }
        }

    }
}
