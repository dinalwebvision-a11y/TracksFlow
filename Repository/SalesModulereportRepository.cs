using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class SalesModulereportRepository : ISalesModulereportRepository
    {
        private readonly string _con;

        public SalesModulereportRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }
        public List<Target> GetSalesTeameffectivness(int customerId, int? monthId, int? yearId)
        {
            List<Target> list = new List<Target>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT 
                t.TargetID,
                t.CustomerID,
                t.TeamID,
                t.MonthID,
                t.YearID,
                t.TargetAmount,
                t.Achieved,
                t.AchievedPer,
                t.TargetDate,
                t.IPAddress,

                tm.UserName,
                m.MonName,
                y.YearNo

            FROM tblTarget t
            LEFT JOIN tblSalesTeam tm ON t.TeamID = tm.TeamID
            LEFT JOIN tblMonth m ON t.MonthID = m.MonthID
            LEFT JOIN tblYear y ON t.YearID = y.YearID

            WHERE t.CustomerID = @CustomerID
        ";

                // 🔽 FILTERS
                if (monthId.HasValue)
                {
                    query += " AND t.MonthID = @MonthID";
                }

                if (yearId.HasValue)
                {
                    query += " AND y.YearNo = @YearID";
                }


                query += " ORDER BY t.AchievedPer DESC, tm.UserName";

                SqlCommand cmd = new SqlCommand(query, con);

                // 🔽 PARAMETERS
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                if (monthId.HasValue)
                    cmd.Parameters.AddWithValue("@MonthID", monthId.Value);

                if (yearId.HasValue)
                    cmd.Parameters.AddWithValue("@YearID", yearId.Value);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Target t = new Target();

                    t.TargetID = Convert.ToInt32(dr["TargetID"]);
                    t.CustomerID = Convert.ToInt32(dr["CustomerID"]);
                    t.TeamID = Convert.ToInt32(dr["TeamID"]);
                    t.MonthID = Convert.ToInt32(dr["MonthID"]);
                    t.YearID = Convert.ToInt32(dr["YearID"]);
                    t.TargetAmount = Convert.ToDecimal(dr["TargetAmount"]);
                    t.Achieved = Convert.ToDecimal(dr["Achieved"]);
                    t.AchievedPer = Convert.ToDecimal(dr["AchievedPer"]);
                    t.TargetDate = Convert.ToDateTime(dr["TargetDate"]);
                    t.IPAddress = dr["IPAddress"].ToString();

                    // 🔽 DISPLAY FIELDS
                    t.UserName = dr["UserName"] != DBNull.Value ? dr["UserName"].ToString() : "";
                    t.MonthName = dr["MonName"] != DBNull.Value ? dr["MonName"].ToString() : "";
                    t.YearNo = dr["YearNo"] != DBNull.Value ? dr["YearNo"].ToString() : "";

                    list.Add(t);
                }

                con.Close();
            }

            return list;
        }


        public List<SalesReportVM> GetTeamWiseSales(int customerId, DateTime? fromDate, DateTime? toDate)
        {
            List<SalesReportVM> list = new List<SalesReportVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT 
                t.TeamID,
                t.UserName AS TeamName,
                ISNULL(SUM(s.SalesAmount), 0) AS TotalSales

            FROM tblSalesTeam t

            LEFT JOIN tblDailySales s 
                ON t.TeamID = s.TeamID
                AND (@FromDate IS NULL OR s.LogDate >= @FromDate)
                AND (@ToDate IS NULL OR s.LogDate <= @ToDate)

            WHERE t.CustomerID = @CustomerID
                AND t.TeamType = 'SalesTeam'

            GROUP BY t.TeamID, t.UserName
            ORDER BY TotalSales DESC, t.UserName";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.Parameters.AddWithValue("@FromDate", (object?)fromDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ToDate", (object?)toDate ?? DBNull.Value);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new SalesReportVM
                    {
                        TeamID = Convert.ToInt32(dr["TeamID"]),
                        TeamName = dr["TeamName"].ToString(),
                        TotalSales = Convert.ToDecimal(dr["TotalSales"])
                    });
                }

                con.Close();
            }

            return list;
        }

        public List<PartySalesReportVM> GetPartyWiseSales(int customerId, DateTime? fromDate, DateTime? toDate)
        {
            List<PartySalesReportVM> list = new List<PartySalesReportVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT 
    p.PartyID,
    p.PartyName,
    SUM(s.SalesAmount) AS TotalSales

FROM tblSalesParty p

INNER JOIN tblDailySales s 
    ON p.PartyID = s.PartyID
    AND (@FromDate IS NULL OR s.LogDate >= @FromDate)
    AND (@ToDate IS NULL OR s.LogDate <= @ToDate)

WHERE p.CustomerID = @CustomerID

GROUP BY p.PartyID, p.PartyName
ORDER BY TotalSales DESC

        ";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.Parameters.AddWithValue("@FromDate", (object?)fromDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ToDate", (object?)toDate ?? DBNull.Value);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new PartySalesReportVM
                    {
                        PartyID = Convert.ToInt32(dr["PartyID"]),
                        PartyName = dr["PartyName"].ToString(),
                        TotalSales = Convert.ToDecimal(dr["TotalSales"])
                    });
                }

                con.Close();
            }

            return list;
        }

        public List<TargetMonthVM> GetTargetMonthWise(int customerId, int? monthId, int? yearId)
        {
            List<TargetMonthVM> list = new List<TargetMonthVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT 
                t.MonthID,
                t.YearID,
                m.MonName,
                y.YearNo,

                SUM(t.TargetAmount) AS TotalTarget,
                SUM(t.Achieved) AS TotalAchieved,

                CASE 
                    WHEN SUM(t.TargetAmount) = 0 THEN 0
                    ELSE (SUM(t.Achieved) * 100.0 / SUM(t.TargetAmount))
                END AS AchievedPer

            FROM tblTarget t

            LEFT JOIN tblMonth m ON t.MonthID = m.MonthID
            LEFT JOIN tblYear y ON t.YearID = y.YearID

            WHERE t.CustomerID = @CustomerID
        ";

                // 🔽 FILTER
                if (monthId.HasValue)
                {
                    query += " AND t.MonthID = @MonthID";
                }

                if (yearId.HasValue)
                {
                    query += " AND y.YearNo = @YearID";
                }

                query += @"
            GROUP BY t.MonthID, t.YearID, m.MonName, y.YearNo
            ORDER BY t.YearID, t.MonthID
        ";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                if (monthId.HasValue)
                    cmd.Parameters.AddWithValue("@MonthID", monthId.Value);

                if (yearId.HasValue)
                    cmd.Parameters.AddWithValue("@YearID", yearId.Value);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new TargetMonthVM
                    {
                        MonthID = Convert.ToInt32(dr["MonthID"]),
                        YearID = Convert.ToInt32(dr["YearID"]),
                        MonthYear = dr["MonName"] + "-" + dr["YearNo"],

                        TotalTarget = Convert.ToDecimal(dr["TotalTarget"]),
                        TotalAchieved = Convert.ToDecimal(dr["TotalAchieved"]),
                        AchievedPer = Convert.ToDecimal(dr["AchievedPer"])
                    });
                }

                con.Close();
            }

            return list;
        }

        public List<MonthSalesVM> GetMonthWiseSales(int customerId, int? month, int? year)
        {
            List<MonthSalesVM> list = new List<MonthSalesVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT 
                MONTH(s.LogDate) AS MonthNo,
                YEAR(s.LogDate) AS YearNo,
                DATENAME(MONTH, s.LogDate) AS MonthName,
                SUM(s.SalesAmount) AS TotalSales

            FROM tblDailySales s

            INNER JOIN tblSalesTeam t 
                ON s.TeamID = t.TeamID

            WHERE t.CustomerID = @CustomerID
        ";

                // 🔽 FILTER
                if (month.HasValue)
                {
                    query += " AND MONTH(s.LogDate) = @Month";
                }

                if (year.HasValue)
                {
                    query += " AND YEAR(s.LogDate) = @Year";
                }

                query += @"
            GROUP BY 
                MONTH(s.LogDate),
                YEAR(s.LogDate),
                DATENAME(MONTH, s.LogDate)

            ORDER BY 
                YEAR(s.LogDate),
                MONTH(s.LogDate)
        ";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                if (month.HasValue)
                    cmd.Parameters.AddWithValue("@Month", month.Value);

                if (year.HasValue)
                    cmd.Parameters.AddWithValue("@Year", year.Value);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new MonthSalesVM
                    {
                        Month = Convert.ToInt32(dr["MonthNo"]),
                        Year = Convert.ToInt32(dr["YearNo"]),
                        MonthYear = dr["MonthName"] + "-" + dr["YearNo"],
                        TotalSales = Convert.ToDecimal(dr["TotalSales"])
                    });
                }

                con.Close();
            }

            return list;
        }


    }

}
