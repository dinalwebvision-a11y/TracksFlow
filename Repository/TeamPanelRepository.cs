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
                string query = @"SELECT TeamID, Name, MobileNumber ,TeamType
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
                        UserName = reader["Name"].ToString(),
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
                string query = @"SELECT TeamID, Name, MobileNumber 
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
                        UserName = reader["Name"].ToString(),
                        MobileNumber = reader["MobileNumber"].ToString()
                    };
                }
            }

            return user;
        }

        public ChartVM GetTeamMonthlyTargetVsAchieved(int teamId, string teamType)
        {
            ChartVM vm = new ChartVM
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            string tableName = teamType == "PaymentTeam" ? "tblPaymentTarget" : "tblTarget";

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = $@"
SELECT 
    m.MonName,
    y.YearNo,
    SUM(t.TargetAmount) AS TotalTarget,
    SUM(t.Achieved) AS TotalAchieved
FROM {tableName} t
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
                }
            }

            return vm;
        }

        public ChartVM GetTeamPartyContributionCurrentMonth(int teamId, string teamType)
        {
            ChartVM vm = new ChartVM
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            string tableName = teamType == "PaymentTeam" ? "tblDailyPayment" : "tblDailySales";
            string amountColumn = teamType == "PaymentTeam" ? "PaymentAmount" : "SalesAmount";

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = $@"
SELECT 
    p.PartyName,
    SUM(s.{amountColumn}) AS TotalAmount
FROM {tableName} s
INNER JOIN tblSalesParty p ON s.PartyID = p.PartyID
WHERE s.TeamID = @TeamID
AND MONTH(s.LogDate) = MONTH(GETDATE())
AND YEAR(s.LogDate) = YEAR(GETDATE())
GROUP BY p.PartyName
ORDER BY TotalAmount DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TeamID", teamId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    vm.Labels.Add(dr["PartyName"].ToString());
                    vm.Values.Add(Convert.ToDecimal(dr["TotalAmount"]));
                }
            }

            return vm;
        }

        public (decimal target, decimal achieved) GetCurrentMonthTotals(int teamId, string teamType)
        {
            string tableName = teamType == "PaymentTeam" ? "tblPaymentTarget" : "tblTarget";

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = $@"
SELECT 
    ISNULL(SUM(TargetAmount),0) AS TotalTarget,
    ISNULL(SUM(Achieved),0) AS TotalAchieved
FROM {tableName}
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
