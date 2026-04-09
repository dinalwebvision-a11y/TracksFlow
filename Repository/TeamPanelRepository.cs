using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class TeamPanelRepository : ITeamPanelRepository
    {

        private readonly string _con;

        public TeamPanelRepository(IConfiguration config)
        {
            _con = config.GetConnectionString("CRMDatabase");
        }

        public SalesTeam Login(string mobileNumber, string password)
        {
            SalesTeam user = null;

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT TeamID, UserName, MobileNumber ,TeamType
                         FROM TblSalesTeam
                         WHERE MobileNumber = @MobileNumber 
                         AND UserPassword = @UserPassword";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MobileNumber", mobileNumber);
                cmd.Parameters.AddWithValue("@UserPassword", password);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    user = new SalesTeam
                    {
                         TeamID= Convert.ToInt32(reader["TeamID"]),
                        UserName = reader["UserName"].ToString(),
                        MobileNumber = reader["MobileNumber"].ToString(),
                        TeamType = reader["TeamType"].ToString()
                    };
                }
            }

            return user;
        }

        public SalesTeam PaymentTeamLogin(string mobileNumber, string password)
        {
            SalesTeam user = null;

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT TeamID, UserName, MobileNumber 
                         FROM tblSalesTeam
                         WHERE MobileNumber = @MobileNumber 
                         AND UserPassword = @UserPassword";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MobileNumber", mobileNumber);
                cmd.Parameters.AddWithValue("@UserPassword", password);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    user = new SalesTeam
                    {
                        TeamID = Convert.ToInt32(reader["TeamID"]),
                        UserName = reader["UserName"].ToString(),
                        MobileNumber = reader["MobileNumber"].ToString()
                    };
                }
            }

            return user;
        }

        public ChartVM GetTeamMonthlyTargetVsAchieved(int teamId)
        {
            ChartVM vm = new ChartVM
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT 
    m.MonName,
    y.YearNo,
    SUM(t.TargetAmount) AS TotalTarget,
    SUM(t.Achieved) AS TotalAchieved
FROM tblTarget t
INNER JOIN tblMonth m ON t.MonthID = m.MonthID
INNER JOIN tblYear y ON t.YearID = y.YearID
WHERE t.TeamID = @TeamID
GROUP BY m.MonName, y.YearNo, t.YearID, t.MonthID
ORDER BY t.YearID, t.MonthID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TeamID", teamId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    string label = dr["MonName"] + "-" + dr["YearNo"];

                    vm.Labels.Add(label);
                    vm.Values.Add(Convert.ToDecimal(dr["TotalAchieved"]));
                    // 👉 or use Target if needed
                }
            }

            return vm;
        }

        public ChartVM GetTeamPartyContributionCurrentMonth(int teamId)
        {
            ChartVM vm = new ChartVM
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT 
    p.PartyName,
    SUM(s.SalesAmount) AS TotalSales
FROM tblDailySales s
INNER JOIN tblSalesParty p ON s.PartyID = p.PartyID
WHERE s.TeamID = @TeamID
AND MONTH(s.LogDate) = MONTH(GETDATE())
AND YEAR(s.LogDate) = YEAR(GETDATE())
GROUP BY p.PartyName
ORDER BY TotalSales DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TeamID", teamId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    vm.Labels.Add(dr["PartyName"].ToString());
                    vm.Values.Add(Convert.ToDecimal(dr["TotalSales"]));
                }
            }

            return vm;
        }
        public (decimal target, decimal achieved) GetCurrentMonthTotals(int teamId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT 
    ISNULL(SUM(TargetAmount),0) AS TotalTarget,
    ISNULL(SUM(Achieved),0) AS TotalAchieved
FROM tblTarget
WHERE TeamID = @TeamID
AND MONTH(TargetDate) = MONTH(GETDATE())
AND YEAR(TargetDate) = YEAR(GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TeamID", teamId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return (
                        Convert.ToDecimal(dr["TotalTarget"]),
                        Convert.ToDecimal(dr["TotalAchieved"])
                    );
                }
            }

            return (0, 0);
        }

    }
}
