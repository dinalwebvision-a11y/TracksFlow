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

        public List<SalesLog> GetAll(int teamId)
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
    l.ProductID,
    pr.ProductName,
    l.SalesAmount,
    l.Remarks
FROM tblDailySales l
INNER JOIN tblSalesParty p ON l.PartyID = p.PartyID
LEFT JOIN tblProduct pr ON l.ProductID = pr.ProductID
WHERE l.TeamID = @TeamID
ORDER BY l.LogDate DESC
";   // ✅ FILTER ADDED

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TeamID", teamId); // ✅ PARAMETER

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
                        PartyName = reader["PartyName"].ToString(),
                        SalesAmount = Convert.ToDecimal(reader["SalesAmount"]),
                        Remarks = reader["Remarks"].ToString(),
                        ProductID = reader["ProductID"] != DBNull.Value ? Convert.ToInt32(reader["ProductID"]) : (int?)null,
                        ProductName = reader["ProductName"]?.ToString()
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
(LogDate, TeamID, PartyID, ProductID, SalesAmount, Remarks)
VALUES
(@LogDate, @TeamID, @PartyID, @ProductID, @SalesAmount, @Remarks)
";

                    SqlCommand cmd = new SqlCommand(insertQuery, con, trans);

                    cmd.Parameters.AddWithValue("@LogDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@TeamID", model.TeamID);
                    cmd.Parameters.AddWithValue("@PartyID", model.PartyID);
                    cmd.Parameters.AddWithValue("@SalesAmount", model.SalesAmount);
                    cmd.Parameters.AddWithValue("@Remarks", model.Remarks ?? "");
                    cmd.Parameters.AddWithValue("@ProductID", (object?)model.ProductID ?? DBNull.Value);


                    cmd.ExecuteNonQuery();

                    // 2. Update TotalBusiness in tblSalesParty
                    string updateParty = @"UPDATE tblSalesParty
                       SET TotalBusiness = ISNULL(TotalBusiness,0) + @SalesAmount,
                           TotalOutStanding = ISNULL(TotalOutStanding,0) + @SalesAmount
                       WHERE PartyID = @PartyID";

                    SqlCommand cmdUpdateParty = new SqlCommand(updateParty, con, trans);
                    cmdUpdateParty.Parameters.AddWithValue("@SalesAmount", model.SalesAmount);
                    cmdUpdateParty.Parameters.AddWithValue("@PartyID", model.PartyID);

                    cmdUpdateParty.ExecuteNonQuery();

                    // 3. Update tblTarget (Achieved)
                    string updateTarget = @"
UPDATE t
SET 
    t.Achieved = ISNULL(t.Achieved,0) + @SalesAmount,
    t.AchievedPer = 
        CASE 
            WHEN t.TargetAmount = 0 THEN 0
            ELSE ((ISNULL(t.Achieved,0) + @SalesAmount) * 100.0) / t.TargetAmount
        END
FROM tblTarget t
JOIN tblYear y ON t.YearID = y.YearID
JOIN tblMonth m ON t.MonthID = m.MonthID
WHERE t.TeamID = @TeamID
AND m.MonthNumber = @MonthNumber
AND y.YearNo = @YearNo";

                    SqlCommand cmdTarget = new SqlCommand(updateTarget, con, trans);

                    cmdTarget.Parameters.AddWithValue("@SalesAmount", model.SalesAmount);
                    cmdTarget.Parameters.AddWithValue("@TeamID", model.TeamID);
                    cmdTarget.Parameters.AddWithValue("@MonthNumber", DateTime.Now.Month);
                    cmdTarget.Parameters.AddWithValue("@YearNo", DateTime.Now.Year);

                    cmdTarget.ExecuteNonQuery();


                    // Commit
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

        public SalesLogVM GetCurrentMonthTarget(int teamId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT 
    ISNULL(t.TargetAmount,0) AS TargetAmount,
    ISNULL(t.Achieved,0) AS Achieved,
    ISNULL(t.AchievedPer,0) AS AchievedPer
FROM tblTarget t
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

                SalesLogVM vm = new SalesLogVM();

                if (dr.Read())
                {
                    vm.TargetAmount = dr["TargetAmount"] != DBNull.Value ? Convert.ToDecimal(dr["TargetAmount"]) : 0;
                    vm.Achieved = dr["Achieved"] != DBNull.Value ? Convert.ToDecimal(dr["Achieved"]) : 0;
                    vm.AchievedPer = dr["AchievedPer"] != DBNull.Value ? Convert.ToDecimal(dr["AchievedPer"]) : 0;
                }
                else
                {
                    // 🔥 NO DATA → RETURN ZERO
                    vm.TargetAmount = 0;
                    vm.Achieved = 0;
                    vm.AchievedPer = 0;
                }

                return vm;
            }
        }

        public List<Product> GetByCustomer(int customerId)
        {
            List<Product> list = new List<Product>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT ProductID, ProductName 
                 FROM tblProduct 
                 WHERE CustomerID = @CustomerID 
                 AND IsDeleted = 0
";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Product
                    {
                        ProductID = Convert.ToInt32(dr["ProductID"]),
                        ProductName = dr["ProductName"].ToString()
                    });
                }
            }

            return list;
        }

    }
}
