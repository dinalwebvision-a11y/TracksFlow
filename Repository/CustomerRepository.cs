using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using System.Data;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _con;

        public CustomerRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }

        public bool Register(Customer model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"INSERT INTO TblCustomer
            (CustomerName, MobileNumber, EmailID, CompanyName, OfficeAddress, GSTNumber,
             DOB, HomeAddress, UserPassword, RegisterDate, IPAddress,StateID)
            VALUES
            (@CustomerName, @MobileNumber, @EmailID, @CompanyName, @OfficeAddress, @GSTNumber,
             @DOB, @HomeAddress, @UserPassword, GETDATE(), @IPAddress,@StateID)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                cmd.Parameters.AddWithValue("@MobileNumber", model.MobileNumber);
                cmd.Parameters.AddWithValue("@EmailID", model.EmailID ?? "");
                cmd.Parameters.AddWithValue("@CompanyName", model.CompanyName ?? "");
                cmd.Parameters.AddWithValue("@OfficeAddress", model.OfficeAddress ?? "");
                cmd.Parameters.AddWithValue("@GSTNumber", model.GSTNumber ?? "");
                cmd.Parameters.AddWithValue("@DOB", model.DOB ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@HomeAddress", model.HomeAddress ?? "");
                cmd.Parameters.AddWithValue("@UserPassword", model.UserPassword);
                cmd.Parameters.AddWithValue("@RegisterDate", model.RegisterDate);
                cmd.Parameters.AddWithValue("@IPAddress", model.IPAddress ?? "");
                cmd.Parameters.AddWithValue("@StateID", (object)model.StateID ?? DBNull.Value);


                con.Open();
                int result = cmd.ExecuteNonQuery();

                return result > 0;
            }
        }

        public List<SelectListItem> GetStates()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT StateID, StateName FROM tblState ORDER BY StateName";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Value = dr["StateID"].ToString(),
                        Text = dr["StateName"].ToString()
                    });
                }
            }

            return list;
        }

        public Customer Login(string mobile, string password)
        {
            Customer user = null;

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT CustomerID, CustomerName, MobileNumber, CompanyName
                         FROM TblCustomer
                         WHERE MobileNumber = @MobileNumber 
                         AND UserPassword = @UserPassword";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MobileNumber", mobile);
                cmd.Parameters.AddWithValue("@UserPassword", password);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    user = new Customer
                    {
                        CustomerID = Convert.ToInt32(dr["CustomerID"]),
                        CustomerName = dr["CustomerName"].ToString(),
                        MobileNumber = dr["MobileNumber"].ToString(),
                        CompanyName = dr["CompanyName"].ToString()
                    };
                }
            }

            return user;
        }

        public bool IsMobileExists(string mobile)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT COUNT(*) FROM TblCustomer WHERE MobileNumber = @MobileNumber";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MobileNumber", mobile);

                con.Open();
                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }


        public ChartDataVM GetTargetVsAchieved(int customerId)
        {
            ChartDataVM data = new ChartDataVM()
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT 
            SUM(t.TargetAmount) AS TotalTarget,
            SUM(t.Achieved) AS TotalAchieved
        FROM tblTarget t
        INNER JOIN tblSalesTeam st ON t.TeamID = st.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (
            SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE())
        )
        AND t.YearID = (
            SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE())
        )";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    decimal target = dr["TotalTarget"] != DBNull.Value ? Convert.ToDecimal(dr["TotalTarget"]) : 0;
                    decimal achieved = dr["TotalAchieved"] != DBNull.Value ? Convert.ToDecimal(dr["TotalAchieved"]) : 0;

                    data.Labels.Add("Achieved");
                    data.Values.Add(achieved);

                    data.Labels.Add("Remaining");
                    data.Values.Add(target - achieved);
                }
            }

            return data;
        }
        public ChartDataVM GetTeamContribution(int customerId)
        {
            ChartDataVM data = new ChartDataVM()
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT st.UserName, SUM(t.Achieved) AS TotalAchieved
        FROM tblTarget t
        INNER JOIN tblSalesTeam st ON t.TeamID = st.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (
            SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE())
        )
        AND t.YearID = (
            SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE())
        )
        GROUP BY st.UserName";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    data.Labels.Add(dr["UserName"].ToString());
                    data.Values.Add(Convert.ToDecimal(dr["TotalAchieved"]));
                }
            }

            return data;
        }
        public ChartDataVM GetPartyContribution(int customerId)
        {
            ChartDataVM data = new ChartDataVM()
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT sp.PartyName, SUM(ds.SalesAmount) AS TotalSales
        FROM tblDailySales ds
        INNER JOIN tblSalesParty sp ON ds.PartyID = sp.PartyID
        INNER JOIN tblSalesTeam st ON ds.TeamID = st.TeamID
        INNER JOIN tblTarget t ON ds.TeamID = t.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (
            SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE())
        )
        AND t.YearID = (
            SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE())
        )
        GROUP BY sp.PartyName";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    data.Labels.Add(dr["PartyName"].ToString());
                    data.Values.Add(Convert.ToDecimal(dr["TotalSales"]));
                }
            }

            return data;
        }
        public decimal GetTotalTarget(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT ISNULL(SUM(t.TargetAmount), 0)
        FROM tblTarget t
        INNER JOIN tblSalesTeam st ON t.TeamID = st.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE()))
        AND t.YearID = (SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE()))";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
        public decimal GetTotalAchieved(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT ISNULL(SUM(t.Achieved), 0)
        FROM tblTarget t
        INNER JOIN tblSalesTeam st ON t.TeamID = st.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE()))
        AND t.YearID = (SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE()))";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
        public decimal GetTotalSales(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT ISNULL(SUM(ds.SalesAmount),0)
        FROM tblDailySales ds
        INNER JOIN tblSalesTeam st ON ds.TeamID = st.TeamID
        INNER JOIN tblTarget t ON ds.TeamID = t.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE()))
        AND t.YearID = (SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE()))";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
        public PaymentDataVM GetPaymentTargetVsAchieved(int customerId)
        {
            PaymentDataVM data = new PaymentDataVM()
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT 
            SUM(t.TargetAmount) AS TotalTarget,
            SUM(t.Achieved) AS TotalAchieved
        FROM tblPaymentTarget t
        INNER JOIN tblSalesTeam st ON t.TeamID = st.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (
            SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE())
        )
        AND t.YearID = (
            SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE())
        )";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    decimal target = dr["TotalTarget"] != DBNull.Value ? Convert.ToDecimal(dr["TotalTarget"]) : 0;
                    decimal achieved = dr["TotalAchieved"] != DBNull.Value ? Convert.ToDecimal(dr["TotalAchieved"]) : 0;

                    data.Labels.Add("Achieved");
                    data.Values.Add(achieved);

                    data.Labels.Add("Remaining");
                    data.Values.Add(target - achieved);
                }
            }

            return data;
        }
        public PaymentDataVM GetPaymentTeamContribution(int customerId)
        {
            PaymentDataVM data = new PaymentDataVM()
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT pt.UserName, SUM(t.Achieved) AS TotalAchieved
        FROM tblPaymentTarget t
        INNER JOIN tblPaymentTeam pt ON t.TeamID = pt.TeamID
        INNER JOIN tblSalesTeam st ON t.TeamID = st.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (
            SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE())
        )
        AND t.YearID = (
            SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE())
        )
        GROUP BY pt.UserName";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    data.Labels.Add(dr["UserName"].ToString());
                    data.Values.Add(Convert.ToDecimal(dr["TotalAchieved"]));
                }
            }

            return data;
        }
        public PaymentDataVM GetPaymentPartyContribution(int customerId)
        {
            PaymentDataVM data = new PaymentDataVM()
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT 
            sp.PartyName, 
            SUM(dp.PaymentAmount) AS TotalSales
        FROM tblDailyPayment dp
        INNER JOIN tblSalesParty sp ON dp.PartyID = sp.PartyID
        INNER JOIN tblSalesTeam st ON dp.TeamID = st.TeamID
        INNER JOIN tblPaymentTarget t ON dp.TeamID = t.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (
            SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE())
        )
        AND t.YearID = (
            SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE())
        )
        GROUP BY sp.PartyName";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    data.Labels.Add(dr["PartyName"].ToString());
                    data.Values.Add(Convert.ToDecimal(dr["TotalSales"]));
                }
            }

            return data;
        }
        public decimal GetTotalPaymentTarget(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT ISNULL(SUM(t.TargetAmount), 0)
        FROM tblPaymentTarget t
        INNER JOIN tblSalesTeam st ON t.TeamID = st.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (
            SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE())
        )
        AND t.YearID = (
            SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE())
        )";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
        public decimal GetTotalPaymentAchieved(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT ISNULL(SUM(t.Achieved), 0)
        FROM tblPaymentTarget t
        INNER JOIN tblSalesTeam st ON t.TeamID = st.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (
            SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE())
        )
        AND t.YearID = (
            SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE())
        )";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
        public decimal GetTotalPaymentSales(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT ISNULL(SUM(dp.PaymentAmount), 0)
        FROM tblDailyPayment dp
        INNER JOIN tblSalesTeam st ON dp.TeamID = st.TeamID
        INNER JOIN tblPaymentTarget t ON dp.TeamID = t.TeamID
        WHERE st.CustomerID = @CustomerID
        AND t.MonthID = (
            SELECT MonthID FROM tblMonth WHERE MonthNumber = MONTH(GETDATE())
        )
        AND t.YearID = (
            SELECT YearID FROM tblYear WHERE YearNo = YEAR(GETDATE())
        )";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }


        public AccountentryVM GetIncomeVsExpense(int customerId)
        {
            AccountentryVM data = new AccountentryVM()
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT 
                t.TypeMode,
                ISNULL(SUM(l.Amount),0) AS TotalAmount
            FROM tblAccount l
            INNER JOIN tblType t ON l.TypeID = t.TypeID
            WHERE l.CustomerID = @CustomerID
            GROUP BY t.TypeMode";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                decimal income = 0;
                decimal expense = 0;

                while (dr.Read())
                {
                    string mode = dr["TypeMode"].ToString();
                    decimal amount = Convert.ToDecimal(dr["TotalAmount"]);

                    if (mode == "Income")
                        income = amount;
                    else if (mode == "Expense")
                        expense = amount;
                }

                data.Labels.Add("Income");
                data.Values.Add(income);

                data.Labels.Add("Expense");
                data.Values.Add(expense);
            }

            return data;
        }

        // ✅ 2. Income Category-wise
        public AccountentryVM GetIncomeCategoryWise(int customerId)
        {
            AccountentryVM data = new AccountentryVM()
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT 
                t.TypeName,
                ISNULL(SUM(l.Amount),0) AS TotalAmount
            FROM tblAccount l
            INNER JOIN tblType t ON l.TypeID = t.TypeID
            WHERE t.TypeMode = 'Income'
            AND l.CustomerID = @CustomerID
            GROUP BY t.TypeName";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    data.Labels.Add(dr["TypeName"].ToString());
                    data.Values.Add(Convert.ToDecimal(dr["TotalAmount"]));
                }
            }

            return data;
        }

        // ✅ 3. Expense Category-wise
        public AccountentryVM GetExpenseCategoryWise(int customerId)
        {
            AccountentryVM data = new AccountentryVM()
            {
                Labels = new List<string>(),
                Values = new List<decimal>()
            };

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT 
                t.TypeName,
                ISNULL(SUM(l.Amount),0) AS TotalAmount
            FROM tblAccount l
            INNER JOIN tblType t ON l.TypeID = t.TypeID
            WHERE t.TypeMode = 'Expense'
            AND l.CustomerID = @CustomerID
            GROUP BY t.TypeName";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    data.Labels.Add(dr["TypeName"].ToString());
                    data.Values.Add(Convert.ToDecimal(dr["TotalAmount"]));
                }
            }

            return data;
        }

        public decimal GetTotalIncome(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT ISNULL(SUM(l.Amount),0)
        FROM tblAccount l
        INNER JOIN tblType t ON l.TypeID = t.TypeID
        WHERE t.TypeMode = 'Income'
        AND l.CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public decimal GetCurrentMonthIncome(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT ISNULL(SUM(l.Amount),0)
FROM tblAccount l
INNER JOIN tblType t ON l.TypeID = t.TypeID
WHERE t.TypeMode = 'Income'
AND l.CustomerID = @CustomerID
AND MONTH(l.LogDate) = MONTH(GETDATE())
AND YEAR(l.LogDate) = YEAR(GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }


        public decimal GetTotalExpense(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT ISNULL(SUM(l.Amount),0)
        FROM tblAccount l
        INNER JOIN tblType t ON l.TypeID = t.TypeID
        WHERE t.TypeMode = 'Expense'
        AND l.CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public decimal GetCurrentMonthExpense(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT ISNULL(SUM(l.Amount),0)
FROM tblAccount l
INNER JOIN tblType t ON l.TypeID = t.TypeID
WHERE t.TypeMode = 'Expense'
AND l.CustomerID = @CustomerID
AND MONTH(l.LogDate) = MONTH(GETDATE())
AND YEAR(l.LogDate) = YEAR(GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }


        public List<DRSummaryTeamVM> GetCurrentMonthSummary(int teamId)
    {
        var list = new List<DRSummaryTeamVM>();
        using (SqlConnection con = new SqlConnection(_con))
        {
            string query = @"
                SELECT LogID, LogDate, TeamID, TotalTask, PendingTask, CompletedTask, Effectivness
                FROM tblDRSummaryTeam
                WHERE TeamID = @TeamID
                  AND MONTH(LogDate) = MONTH(GETDATE())
                  AND YEAR(LogDate) = YEAR(GETDATE())
                  
                ORDER BY LogDate";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@TeamID", teamId);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new DRSummaryTeamVM
                        {
                            LogID = Convert.ToInt32(reader["LogID"]),
                            LogDate = Convert.ToDateTime(reader["LogDate"]),
                            TeamID = Convert.ToInt32(reader["TeamID"]),
                            TotalTask = Convert.ToInt32(reader["TotalTask"]),
                            PendingTask = Convert.ToInt32(reader["PendingTask"]),
                            CompletedTask = Convert.ToInt32(reader["CompletedTask"]),
                            Effectivness = Convert.ToInt32(reader["Effectivness"])
                        });
                    }
                }
            }
        }
        return list;
    }

        public SalesChartVM GetDashboardSummary(int customerId)
        {
            SalesChartVM vm = new SalesChartVM();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"

-- CURRENT MONTH SALES
SELECT ISNULL(SUM(s.SalesAmount),0)
FROM tblDailySales s
INNER JOIN tblSalesTeam t ON s.TeamID = t.TeamID
WHERE t.CustomerID = @CustomerID
AND MONTH(s.LogDate) = MONTH(GETDATE())
AND YEAR(s.LogDate) = YEAR(GETDATE());

-- TODAY SALES
SELECT ISNULL(SUM(s.SalesAmount),0)
FROM tblDailySales s
INNER JOIN tblSalesTeam t ON s.TeamID = t.TeamID
WHERE t.CustomerID = @CustomerID
AND CAST(s.LogDate AS DATE) = CAST(GETDATE() AS DATE);

-- THIS MONTH TARGET
SELECT ISNULL(SUM(TargetAmount),0)
FROM tblTarget
WHERE CustomerID = @CustomerID
AND MonthID = MONTH(GETDATE())
AND YearID = YEAR(GETDATE());

-- THIS MONTH ACHIEVED
SELECT ISNULL(SUM(Achieved),0)
FROM tblTarget
WHERE CustomerID = @CustomerID
AND MonthID = MONTH(GETDATE())
AND YearID = YEAR(GETDATE());
";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                // 1️⃣ Current Month Sales
                if (dr.Read())
                    vm.CurrentTotalSales = dr.GetDecimal(0);

                // 2️⃣ Today Sales
                if (dr.NextResult() && dr.Read())
                    vm.TodaySales = dr.GetDecimal(0);

                // 3️⃣ Target
                if (dr.NextResult() && dr.Read())
                    vm.ThisMonthTarget = dr.GetDecimal(0);

                // 4️⃣ Achieved
                if (dr.NextResult() && dr.Read())
                    vm.ThisMonthSales = dr.GetDecimal(0);

                con.Close();
            }

            // 🔥 Profit (simple example)
            vm.CurrentMonthProfit = vm.CurrentTotalSales * 0.2M; // change logic if needed

            // 🔥 Target %
            if (vm.ThisMonthTarget > 0)
                vm.TargetAchievedPercent = (vm.ThisMonthSales * 100) / vm.ThisMonthTarget;

            return vm;
        }

        public decimal GetTotalSalesAmount(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT ISNULL(SUM(s.SalesAmount), 0)
FROM tblDailySales s
INNER JOIN tblSalesTeam t ON s.TeamID = t.TeamID
WHERE t.CustomerID = @CustomerID
AND MONTH(s.LogDate) = MONTH(GETDATE())
AND YEAR(s.LogDate) = YEAR(GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public decimal GetTotalPaymentCollection(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT ISNULL(SUM(p.Achieved), 0)
FROM tblPaymentTarget p
INNER JOIN tblSalesTeam t ON p.TeamID = t.TeamID
WHERE t.CustomerID = @CustomerID
AND p.TargetDate >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
AND p.TargetDate < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }


        public decimal GetTodaySales(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT ISNULL(SUM(s.SalesAmount),0)
        FROM tblDailySales s
        INNER JOIN tblSalesTeam t ON s.TeamID = t.TeamID
        WHERE t.CustomerID = @CustomerID
        AND CAST(s.LogDate AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public decimal GetThisMonthTarget(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT ISNULL(SUM(t.TargetAmount),0)
FROM tblTarget t
INNER JOIN tblYear y ON t.YearID = y.YearID
WHERE t.CustomerID = @CustomerID
AND t.MonthID = MONTH(GETDATE())
AND y.YearNo = YEAR(GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }


        public decimal GetThisMonthAchieved(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT ISNULL(SUM(t.Achieved),0)
FROM tblTarget t
INNER JOIN tblYear y ON t.YearID = y.YearID
WHERE t.CustomerID = @CustomerID
AND t.MonthID = MONTH(GETDATE())
AND y.YearNo = YEAR(GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public decimal GetTodayPayment(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT ISNULL(SUM(s.PaymentAmount),0)
        FROM tblDailyPayment s
        INNER JOIN tblSalesTeam t ON s.TeamID = t.TeamID
        WHERE t.CustomerID = @CustomerID
        AND CAST(s.LogDate AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
        public decimal GetThisMonthPaymentTarget(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT ISNULL(SUM(t.TargetAmount),0)
FROM tblPaymentTarget t
INNER JOIN tblYear y ON t.YearID = y.YearID
WHERE t.CustomerID = @CustomerID
AND t.MonthID = MONTH(GETDATE())
AND y.YearNo = YEAR(GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public decimal GetThisMonthTargetAchieved(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT ISNULL(SUM(t.Achieved),0)
FROM tblPaymentTarget t
INNER JOIN tblYear y ON t.YearID = y.YearID
WHERE t.CustomerID = @CustomerID
AND t.MonthID = MONTH(GETDATE())
AND y.YearNo = YEAR(GETDATE())";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
        public List<Module> GetModules()
        {
            List<Module> list = new List<Module>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT * FROM tblModule";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Module
                    {
                        ModuleID = Convert.ToInt32(dr["ModuleID"]),
                        ModuleName = dr["ModuleName"].ToString(),
                        Price = Convert.ToDecimal(dr["Price"]),
                        Yearly = Convert.ToDecimal(dr["Yearly"])
                    });
                }
            }

            return list;
        }

        public List<ModuleVM> GetModulesWithFeatures()
        {
            List<ModuleVM> list = new List<ModuleVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT m.ModuleID, m.ModuleName, m.Price, m.Yearly,
               f.Feature
        FROM tblModule m
        LEFT JOIN tblFeaturs f 
            ON m.ModuleID = f.ModuleID AND f.IsDisplay = 1
        ORDER BY m.ModuleID";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    int moduleId = Convert.ToInt32(dr["ModuleID"]);

                    var existing = list.FirstOrDefault(x => x.ModuleID == moduleId);

                    if (existing == null)
                    {
                        existing = new ModuleVM
                        {
                            ModuleID = moduleId,
                            ModuleName = dr["ModuleName"].ToString(),
                            Price = Convert.ToDecimal(dr["Price"]),
                            Yearly = Convert.ToDecimal(dr["Yearly"]),
                            Features = new List<string>()
                        };

                        list.Add(existing);
                    }

                    if (dr["Feature"] != DBNull.Value)
                    {
                        existing.Features.Add(dr["Feature"].ToString());
                    }
                }
            }

            return list;
        }


        public void ActivateModule(int customerId, int moduleId, string plan, string orderId, string paymentId, string ipAddress)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                // Get Module Name
                var module = GetModules().FirstOrDefault(x => x.ModuleID == moduleId);

                string moduleName = module?.ModuleName ?? "Unknown";

                // Expiry Logic
                DateTime expiryDate;

                if (plan == "yearly")
                {
                    expiryDate = DateTime.Now.AddYears(1);
                }
                else
                {
                    expiryDate = DateTime.Now.AddMonths(1);
                }

                string query = @"INSERT INTO tblTopup
        (TopupDate, CustomerID, ModuleID, TopupType, ExpiredDate, OrderID, TransactionID, CreateDate, IPAddress)
        VALUES
        (@TopupDate, @CustomerID, @ModuleID, @TopupType, @ExpiredDate, @OrderID, @TransactionID, @CreateDate, @IPAddress)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@TopupDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.Parameters.AddWithValue("@ModuleID", moduleId);
                cmd.Parameters.AddWithValue("@TopupType", moduleName);
                cmd.Parameters.AddWithValue("@ExpiredDate", expiryDate);
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                cmd.Parameters.AddWithValue("@TransactionID", paymentId);
                cmd.Parameters.AddWithValue("@CreateDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@IPAddress", ipAddress ?? "");

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public List<int> GetCustomerModules(int customerId)
        {
            List<int> modules = new List<int>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT ModuleID
FROM tblTopup t1
WHERE CustomerID = @CustomerID
AND ExpiredDate = (
    SELECT MAX(ExpiredDate)
    FROM tblTopup t2
    WHERE t2.CustomerID = t1.CustomerID
    AND t2.ModuleID = t1.ModuleID
)
AND ExpiredDate >= GETDATE()";


                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    modules.Add(Convert.ToInt32(dr["ModuleID"]));
                }
            }

            return modules;
        }

        public List<TeamRitualChartVM> GetTeamDailyRitualChart(int customerId)
        {
            List<TeamRitualChartVM> list = new List<TeamRitualChartVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT 
    t.TeamID,
    t.UserName,
    CONVERT(date, d.LogDate) as LogDate,
    d.Effectivness
FROM tblDRSummaryTeam d
INNER JOIN tblSalesTeam t ON d.TeamID = t.TeamID
WHERE t.CustomerID = @CustomerID
AND d.LogDate >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
ORDER BY LogDate";


                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new TeamRitualChartVM
                    {
                        TeamID = Convert.ToInt32(dr["TeamID"]),
                        TeamName = dr["UserName"].ToString(),
                        LogDate = Convert.ToDateTime(dr["LogDate"]),
                        Effectivness = Convert.ToInt32(dr["Effectivness"])
                    });
                }
            }

            return list;
        }


    }
}



