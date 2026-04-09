using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class AccountModuleReportRepository : IAccountModuleReportRepository
    {
        private readonly string _con;

        public AccountModuleReportRepository(IConfiguration config)
        {
            _con = config.GetConnectionString("CRMDatabase");
        }

        public List<AccountModuleReport> GetDailyProfitLoss(int customerId, DateTime? fromDate, DateTime? toDate)
        {
            List<AccountModuleReport> list = new List<AccountModuleReport>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT 
            CAST(a.LogDate AS DATE) AS Date,
            SUM(CASE WHEN t.TypeMode = 'Income' THEN a.Amount ELSE 0 END) AS Profit,
            SUM(CASE WHEN t.TypeMode = 'Expense' THEN a.Amount ELSE 0 END) AS Loss,
            SUM(CASE WHEN t.TypeMode = 'Income' THEN a.Amount ELSE 0 END) -
            SUM(CASE WHEN t.TypeMode = 'Expense' THEN a.Amount ELSE 0 END) AS NetProfit
        FROM tblAccount a
        INNER JOIN tblType t ON a.TypeID = t.TypeID
        WHERE a.CustomerID = @CustomerID
        ";

                // 🔥 Apply Date Filter
                if (fromDate.HasValue)
                {
                    query += " AND CAST(a.LogDate AS DATE) >= @FromDate ";
                }

                if (toDate.HasValue)
                {
                    query += " AND CAST(a.LogDate AS DATE) <= @ToDate ";
                }

                query += @"
        GROUP BY CAST(a.LogDate AS DATE)
        ORDER BY Date DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                if (fromDate.HasValue)
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.Value.Date);

                if (toDate.HasValue)
                    cmd.Parameters.AddWithValue("@ToDate", toDate.Value.Date);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new AccountModuleReport
                    {
                        Date = Convert.ToDateTime(dr["Date"]),
                        Profit = Convert.ToDecimal(dr["Profit"]),
                        Loss = Convert.ToDecimal(dr["Loss"]),
                        NetProfit = Convert.ToDecimal(dr["NetProfit"])
                    });
                }
            }

            return list;
        }
        public List<IncomeReportVM> GetIncomeReport(int customerId, DateTime? fromDate, DateTime? toDate, int? typeId)
        {
            List<IncomeReportVM> list = new List<IncomeReportVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT 
            CAST(a.LogDate AS DATE) AS LogDate,
            t.TypeName,
            SUM(a.Amount) AS TotalIncome
        FROM tblAccount a
        INNER JOIN tblType t ON a.TypeID = t.TypeID
        WHERE a.CustomerID = @CustomerID
        AND t.TypeMode = 'Income'
        ";

                if (fromDate.HasValue)
                    query += " AND CAST(a.LogDate AS DATE) >= @FromDate ";

                if (toDate.HasValue)
                    query += " AND CAST(a.LogDate AS DATE) <= @ToDate ";

                if (typeId.HasValue && typeId > 0)
                    query += " AND a.TypeID = @TypeID ";

                query += @"
        GROUP BY CAST(a.LogDate AS DATE), t.TypeName
        ORDER BY LogDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                if (fromDate.HasValue)
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.Value.Date);

                if (toDate.HasValue)
                    cmd.Parameters.AddWithValue("@ToDate", toDate.Value.Date);

                if (typeId.HasValue && typeId > 0)
                    cmd.Parameters.AddWithValue("@TypeID", typeId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new IncomeReportVM
                    {
                        LogDate = Convert.ToDateTime(dr["LogDate"]),
                        TypeName = dr["TypeName"].ToString(),
                        TotalIncome = Convert.ToDecimal(dr["TotalIncome"])
                    });
                }
            }

            return list;
        }

        public List<TypeModel> GetIncomeTypes(int customerId)
        {
            List<TypeModel> list = new List<TypeModel>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT TypeID, TypeName 
        FROM tblType 
        WHERE TypeMode = 'Income' AND CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new TypeModel
                    {
                        TypeID = Convert.ToInt32(dr["TypeID"]),
                        TypeName = dr["TypeName"].ToString()
                    });
                }
            }

            return list;
        }


        public List<IncomeReportVM> GetExpenseReport(int customerId, DateTime? fromDate, DateTime? toDate, int? typeId)
        {
            List<IncomeReportVM> list = new List<IncomeReportVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT 
            CAST(a.LogDate AS DATE) AS LogDate,
            t.TypeName,
            SUM(a.Amount) AS TotalIncome
        FROM tblAccount a
        INNER JOIN tblType t ON a.TypeID = t.TypeID
        WHERE a.CustomerID = @CustomerID
        AND t.TypeMode = 'Expense'
        ";

                if (fromDate.HasValue)
                    query += " AND CAST(a.LogDate AS DATE) >= @FromDate ";

                if (toDate.HasValue)
                    query += " AND CAST(a.LogDate AS DATE) <= @ToDate ";

                if (typeId.HasValue && typeId > 0)
                    query += " AND a.TypeID = @TypeID ";

                query += @"
        GROUP BY CAST(a.LogDate AS DATE), t.TypeName
        ORDER BY LogDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                if (fromDate.HasValue)
                    cmd.Parameters.AddWithValue("@FromDate", fromDate.Value.Date);

                if (toDate.HasValue)
                    cmd.Parameters.AddWithValue("@ToDate", toDate.Value.Date);

                if (typeId.HasValue && typeId > 0)
                    cmd.Parameters.AddWithValue("@TypeID", typeId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new IncomeReportVM
                    {
                        LogDate = Convert.ToDateTime(dr["LogDate"]),
                        TypeName = dr["TypeName"].ToString(),
                        TotalIncome = Convert.ToDecimal(dr["TotalIncome"])
                    });
                }
            }

            return list;
        }

        public List<TypeModel> GetExpenseTypes(int customerId)
        {
            List<TypeModel> list = new List<TypeModel>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT TypeID, TypeName 
        FROM tblType 
        WHERE TypeMode = 'Expense' AND CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new TypeModel
                    {
                        TypeID = Convert.ToInt32(dr["TypeID"]),
                        TypeName = dr["TypeName"].ToString()
                    });
                }
            }

            return list;
        }


    }
}
