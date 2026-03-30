using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class PaymentTargetRepository : IPaymentTargetRepository
    {
        private readonly string _con;

        public PaymentTargetRepository(IConfiguration config)
        {
            _con = config.GetConnectionString("CRMDatabase");
        }

        // ================= GET ALL =================
        public List<PaymentTarget> GetAll(int customerId)
        {
            List<PaymentTarget> list = new List<PaymentTarget>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT t.*, st.UserName, m.MonName, y.YearNo
                             FROM tblPaymentTarget t
                             LEFT JOIN tblPaymentTeam st ON t.TeamID = st.TeamID
                             LEFT JOIN tblMonth m ON t.MonthID = m.MonthID
                             LEFT JOIN tblYear y ON t.YearID = y.YearID
                             WHERE t.CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new PaymentTarget
                    {
                        TargetID = Convert.ToInt32(dr["TargetID"]),
                        UserName = dr["UserName"]?.ToString(),
                        MonthName = dr["MonName"]?.ToString(),
                        YearNo = dr["YearNo"]?.ToString(),
                        TargetAmount = Convert.ToDecimal(dr["TargetAmount"]),
                        Achieved = dr["Achieved"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Achieved"]),
                        AchievedPer = dr["AchievedPer"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["AchievedPer"]),
                        TargetDate = Convert.ToDateTime(dr["TargetDate"])
                    });
                }
            }

            return list;
        }

        // ================= INSERT =================
        public bool Insert(PaymentTarget model, int customerId, string ip)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"INSERT INTO tblPaymentTarget
            (CustomerID, TeamID, MonthID, YearID, TargetAmount, Achieved, AchievedPer, TargetDate, IPAddress)
            VALUES
            (@CustomerID, @TeamID, @MonthID, @YearID, @TargetAmount, 0, 0, GETDATE(), @IPAddress)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.Parameters.AddWithValue("@TeamID", model.TeamID);
                cmd.Parameters.AddWithValue("@MonthID", model.MonthID);
                cmd.Parameters.AddWithValue("@YearID", model.YearID);
                cmd.Parameters.AddWithValue("@TargetAmount", model.TargetAmount);
                cmd.Parameters.AddWithValue("@IPAddress", ip);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ================= TEAM DROPDOWN =================
        public List<SelectListItem> GetTeams(int customerId)
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT TeamID, UserName FROM tblPaymentTeam WHERE CustomerID=@cid AND IsDeleted=0",
                    con);

                cmd.Parameters.AddWithValue("@cid", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Value = dr["TeamID"].ToString(),
                        Text = dr["UserName"].ToString()
                    });
                }
            }

            return list;
        }

        // ================= MONTH DROPDOWN =================
        public List<SelectListItem> GetMonths()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("SELECT MonthID, MonName FROM tblMonth", con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Value = dr["MonthID"].ToString(),
                        Text = dr["MonName"].ToString()
                    });
                }
            }

            return list;
        }

        // ================= YEAR DROPDOWN =================
        public List<SelectListItem> GetYears()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("SELECT YearID, YearNo FROM tblYear", con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Value = dr["YearID"].ToString(),
                        Text = dr["YearNo"].ToString()
                    });
                }
            }

            return list;
        }

    }
}
