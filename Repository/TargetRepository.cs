using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class TargetRepository : ITargetRepository
    {
        private readonly string _con;

        public TargetRepository(IConfiguration config)
        {
            _con = config.GetConnectionString("CRMDatabase");
        }

        // ================= GET ALL =================
        public List<Target> GetAll(int customerId)
        {
            List<Target> list = new List<Target>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT t.*, st.Name, m.MonName, y.YearNo
                 FROM tblTarget t
                 LEFT JOIN tblSalesTeam st ON t.TeamID = st.TeamID
                 LEFT JOIN tblMonth m ON t.MonthID = m.MonthID
                 LEFT JOIN tblYear y ON t.YearID = y.YearID
                 WHERE t.CustomerID = @CustomerID 
                 AND st.TeamType = 'SalesTeam'
                 AND t.MonthID = MONTH(GETDATE())
                 AND y.YearNo = YEAR(GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Target
                    {
                        TargetID = Convert.ToInt32(dr["TargetID"]),
                        UserName = dr["Name"]?.ToString(),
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
        public bool Insert(Target model, int customerId, string ip)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open();

                // ✅ Step 1: Check if already exists
                string checkQuery = @"SELECT COUNT(*) FROM tblTarget 
                              WHERE TeamID = @TeamID 
                              AND MonthID = @MonthID 
                              AND YearID = @YearID
                              AND CustomerID = @CustomerID";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@TeamID", model.TeamID);
                checkCmd.Parameters.AddWithValue("@MonthID", model.MonthID);
                checkCmd.Parameters.AddWithValue("@YearID", model.YearID);
                checkCmd.Parameters.AddWithValue("@CustomerID", customerId);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    // ❌ Already exists
                    return false;
                }

                // ✅ Step 2: Insert if not exists
                string query = @"INSERT INTO tblTarget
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
                    "SELECT TeamID, Name FROM tblSalesTeam WHERE CustomerID=@cid AND IsDeleted=0 AND TeamType = 'SalesTeam'",
                    con);

                cmd.Parameters.AddWithValue("@cid", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Value = dr["TeamID"].ToString(),
                        Text = dr["Name"].ToString()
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
                SqlCommand cmd = new SqlCommand("SELECT MonthID, MonName, MonthNumber FROM tblMonth WHERE IsDeleted = 0", con);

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
                SqlCommand cmd = new SqlCommand("SELECT YearID, YearNo FROM tblYear WHERE IsDeleted = 0", con);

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
