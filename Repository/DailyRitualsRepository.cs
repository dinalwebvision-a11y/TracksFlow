using Microsoft.Data.SqlClient;
using Razorpay.Api;
using System.Data;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class DailyRitualsRepository : IDailyRitualsRepository
    {
        private readonly string _con;

        public DailyRitualsRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }

        public List<DailyRitualsCustomer> GetAll(int customerid)
        {
            List<DailyRitualsCustomer> list = new List<DailyRitualsCustomer>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT * FROM tblDailyRituals WHERE CustomerID = @CustomerID AND IsDeleted = 0";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerid);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new DailyRitualsCustomer
                    {
                        LogID = Convert.ToInt32(dr["LogID"]),
                        CreateDate = Convert.ToDateTime(dr["CreateDate"]),
                        CustomerID = Convert.ToInt32(dr["CustomerID"]),
                        Task = dr["Task"].ToString(),
                        IsDeleted = Convert.ToBoolean(dr["IsDeleted"])
                    });
                }
            }
            return list;
        }
        public List<DailyRitualsCustomer> GetByCustomer(int customerId)
        {
            List<DailyRitualsCustomer> list = new List<DailyRitualsCustomer>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT * 
        FROM tblDailyTaskCustomer
        WHERE CustomerID = @CustomerID
        AND CAST(TaskDate AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new DailyRitualsCustomer
                    {
                        LogID = Convert.ToInt32(reader["LogID"]),
                        CreateDate = Convert.ToDateTime(reader["TaskDate"]),
                        CustomerID = Convert.ToInt32(reader["CustomerID"]),
                        Task = reader["Task"].ToString(),

                        // 🔥 IMPORTANT
                        IsCompleted = reader["IsCompleted"] != DBNull.Value
                                      ? Convert.ToBoolean(reader["IsCompleted"])
                                      : false
                    });
                }
            }

            return list;
        }

        public DailyRitualsCustomer GetById(int id)
        {
            DailyRitualsCustomer obj = new DailyRitualsCustomer();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT * FROM tblDailyRituals WHERE LogID=@LogID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@LogID", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj.LogID = Convert.ToInt32(dr["LogID"]);
                    obj.CreateDate = Convert.ToDateTime(dr["CreateDate"]);
                    obj.CustomerID = Convert.ToInt32(dr["CustomerID"]);
                    obj.Task = dr["Task"].ToString();
                    obj.IsDeleted = Convert.ToBoolean(dr["IsDeleted"]);
                }
            }
            return obj;
        }

        public void Insert(DailyRitualsCustomer model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open();

                // 1. Insert into Master
                string query1 = @"INSERT INTO tblDailyRituals 
                        (CreateDate, CustomerID, Task, IsDeleted)
                        VALUES (GETDATE(), @CustomerID, @Task, 0);
                        SELECT SCOPE_IDENTITY();";

                SqlCommand cmd1 = new SqlCommand(query1, con);
                cmd1.Parameters.AddWithValue("@CustomerID", model.CustomerID);
                cmd1.Parameters.AddWithValue("@Task", model.Task);

                int taskId = Convert.ToInt32(cmd1.ExecuteScalar());

                // 2. Insert into Daily Task Table
                string query2 = @"INSERT INTO tblDailyTaskCustomer 
                        (TaskDate, TaskID, CustomerID, Task, IsCompleted)
                        VALUES (CAST(GETDATE() AS DATE), @TaskID, @CustomerID, @Task, 0)";

                SqlCommand cmd2 = new SqlCommand(query2, con);
                cmd2.Parameters.AddWithValue("@TaskID", taskId);
                cmd2.Parameters.AddWithValue("@CustomerID", model.CustomerID);
                cmd2.Parameters.AddWithValue("@Task", model.Task);

                cmd2.ExecuteNonQuery();
            }

            // 🔥 Update Summary
            UpdateSummaryByCustomer(model.CustomerID);
        }
        public void UpdateSummaryByCustomer(int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open();

                DateTime today = DateTime.Today;

                string summaryQuery = @"
        SELECT 
            COUNT(*) AS TotalTask,
            ISNULL(SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END), 0) AS CompletedTask,
            ISNULL(SUM(CASE WHEN IsCompleted = 0 THEN 1 ELSE 0 END), 0) AS PendingTask
        FROM tblDailyTaskCustomer
        WHERE CustomerID=@CustomerID 
        AND CAST(TaskDate AS DATE)=CAST(@Date AS DATE)";

                SqlCommand cmd = new SqlCommand(summaryQuery, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                cmd.Parameters.AddWithValue("@Date", today);

                SqlDataReader dr = cmd.ExecuteReader();

                int total = 0, completed = 0, pending = 0;

                if (dr.Read())
                {
                    total = dr["TotalTask"] != DBNull.Value ? Convert.ToInt32(dr["TotalTask"]) : 0;
                    completed = dr["CompletedTask"] != DBNull.Value ? Convert.ToInt32(dr["CompletedTask"]) : 0;
                    pending = dr["PendingTask"] != DBNull.Value ? Convert.ToInt32(dr["PendingTask"]) : 0;
                }
                dr.Close();

                decimal effectiveness = total == 0 ? 0 : (completed * 100) / total;

                string upsert = @"
        IF EXISTS (SELECT 1 FROM tblDRSummaryCus 
                   WHERE CustomerID=@CustomerID 
                   AND CAST(LogDate AS DATE)=CAST(@Date AS DATE))
        BEGIN
            UPDATE tblDRSummaryCus
            SET TotalTask=@Total,
                PendingTask=@Pending,
                CompletedTask=@Completed,
                Effectivness=@Effectiveness
            WHERE CustomerID=@CustomerID 
            AND CAST(LogDate AS DATE)=CAST(@Date AS DATE)
        END
        ELSE
        BEGIN
            INSERT INTO tblDRSummaryCus
            (LogDate, CustomerID, TotalTask, PendingTask, CompletedTask, Effectivness)
            VALUES (@Date, @CustomerID, @Total, @Pending, @Completed, @Effectiveness)
        END";

                SqlCommand cmd2 = new SqlCommand(upsert, con);
                cmd2.Parameters.AddWithValue("@CustomerID", customerId);
                cmd2.Parameters.AddWithValue("@Date", today);
                cmd2.Parameters.AddWithValue("@Total", total);
                cmd2.Parameters.AddWithValue("@Pending", pending);
                cmd2.Parameters.AddWithValue("@Completed", completed);
                cmd2.Parameters.AddWithValue("@Effectiveness", effectiveness);

                cmd2.ExecuteNonQuery();
            }
        }

        public void Update(DailyRitualsCustomer model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"UPDATE tblDailyRituals 
                             SET 
                                 CustomerID=@CustomerID,
                                 Task=@Task
                             WHERE LogID=@LogID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@LogID", model.LogID);
                cmd.Parameters.AddWithValue("@CustomerID", model.CustomerID);
                cmd.Parameters.AddWithValue("@Task", model.Task);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open();

                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    int customerId = 0;
                    DateTime logDate = DateTime.Now;

                    // 🔶 1. Get CustomerID + Date
                    string getQuery = "SELECT CustomerID, CreateDate FROM tblDailyRituals WHERE LogID = @LogID";
                    SqlCommand getCmd = new SqlCommand(getQuery, con, tran);
                    getCmd.Parameters.AddWithValue("@LogID", id);

                    using (SqlDataReader dr = getCmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            customerId = Convert.ToInt32(dr["CustomerID"]);
                            logDate = Convert.ToDateTime(dr["CreateDate"]);
                        }
                    }

                    // 🔶 2. Soft Delete Ritual
                    string query1 = "UPDATE tblDailyRituals SET IsDeleted = 1 WHERE LogID = @LogID";
                    SqlCommand cmd1 = new SqlCommand(query1, con, tran);
                    cmd1.Parameters.AddWithValue("@LogID", id);
                    cmd1.ExecuteNonQuery();

                    // 🔶 3. Delete Related Tasks
                    string query2 = "DELETE FROM tblDailyTaskCustomer WHERE TaskID = @LogID";
                    SqlCommand cmd2 = new SqlCommand(query2, con, tran);
                    cmd2.Parameters.AddWithValue("@LogID", id);
                    cmd2.ExecuteNonQuery();

                    // 🔥 4. Recalculate Summary Properly
                    string query4 = @"
UPDATE tblDRSummaryCus
SET 
    TotalTask = ISNULL(x.TotalTask,0),
    CompletedTask = ISNULL(x.CompletedTask,0),
    PendingTask = ISNULL(x.PendingTask,0),
    Effectivness = CASE 
        WHEN ISNULL(x.TotalTask,0) = 0 THEN 0
        ELSE (x.CompletedTask * 100) / x.TotalTask
    END
FROM
(
    SELECT 
        COUNT(*) AS TotalTask,
        SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END) AS CompletedTask,
        SUM(CASE WHEN IsCompleted = 0 THEN 1 ELSE 0 END) AS PendingTask
    FROM tblDailyTaskCustomer
    WHERE CustomerID = @CustomerID
    AND CAST(TaskDate AS DATE) = CAST(@TaskDate AS DATE)
) x
WHERE CustomerID = @CustomerID
AND CAST(LogDate AS DATE) = CAST(@TaskDate AS DATE)";

                    SqlCommand cmd4 = new SqlCommand(query4, con, tran);
                    cmd4.Parameters.AddWithValue("@CustomerID", customerId);
                    cmd4.Parameters.AddWithValue("@TaskDate", logDate);
                    cmd4.ExecuteNonQuery();

                    // ✅ Commit
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }


        public void UpdateTaskStatus(int logId, bool isCompleted)
        {
            int customerId = 0;

            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open();

                // update task
                string query = @"UPDATE tblDailyTaskCustomer
                         SET IsCompleted=@IsCompleted,
                         CompleteDate = CASE 
                             WHEN @IsCompleted = 1 THEN GETDATE()
                             ELSE NULL END
                         WHERE LogID=@LogID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@LogID", logId);
                cmd.Parameters.AddWithValue("@IsCompleted", isCompleted);
                cmd.ExecuteNonQuery();

                // get customerId
                string getCustomer = "SELECT CustomerID FROM tblDailyTaskCustomer WHERE LogID=@LogID";
                SqlCommand cmd2 = new SqlCommand(getCustomer, con);
                cmd2.Parameters.AddWithValue("@LogID", logId);

                customerId = Convert.ToInt32(cmd2.ExecuteScalar());
            }

            // 🔥 update summary
            UpdateSummaryByCustomer(customerId);
        }
        public void UpdateSummary(int logId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open();

                // Get Customer + Date
                string getInfo = "SELECT CustomerID, TaskDate FROM tblDailyTaskCustomer WHERE LogID=@LogID";
                SqlCommand cmd1 = new SqlCommand(getInfo, con);
                cmd1.Parameters.AddWithValue("@LogID", logId);

                SqlDataReader dr = cmd1.ExecuteReader();

                int customerId = 0;
                DateTime date = DateTime.Now;

                if (dr.Read())
                {
                    customerId = Convert.ToInt32(dr["CustomerID"]);
                    date = Convert.ToDateTime(dr["TaskDate"]);
                }
                dr.Close();

                // Calculate summary
                string summaryQuery = @"
        SELECT 
    COUNT(*) AS TotalTask,
    ISNULL(SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END), 0) AS CompletedTask,
    ISNULL(SUM(CASE WHEN IsCompleted = 0 THEN 1 ELSE 0 END), 0) AS PendingTask
FROM tblDailyTaskCustomer
WHERE CustomerID=@CustomerID 
AND CAST(TaskDate AS DATE)=CAST(@Date AS DATE)
";

                SqlCommand cmd2 = new SqlCommand(summaryQuery, con);
                cmd2.Parameters.AddWithValue("@CustomerID", customerId);
                cmd2.Parameters.AddWithValue("@Date", date);

                SqlDataReader dr2 = cmd2.ExecuteReader();

                int total = 0, completed = 0, pending = 0;

                if (dr2.Read())
                {
                    total = dr2["TotalTask"] != DBNull.Value ? Convert.ToInt32(dr2["TotalTask"]) : 0;
                    completed = dr2["CompletedTask"] != DBNull.Value ? Convert.ToInt32(dr2["CompletedTask"]) : 0;
                    pending = dr2["PendingTask"] != DBNull.Value ? Convert.ToInt32(dr2["PendingTask"]) : 0;

                }
                dr2.Close();

                decimal effectiveness = total == 0 ? 0 : (completed * 100) / total;

                // Insert or Update Summary
                string upsert = @"
        IF EXISTS (SELECT 1 FROM tblDRSummaryCus WHERE CustomerID=@CustomerID AND CAST(LogDate AS DATE)=CAST(@Date AS DATE))
        BEGIN
            UPDATE tblDRSummaryCus
            SET TotalTask=@Total,
                PendingTask=@Pending,
                CompletedTask=@Completed,
                Effectivness=@Effectiveness
            WHERE CustomerID=@CustomerID AND CAST(LogDate AS DATE)=CAST(@Date AS DATE)
        END
        ELSE
        BEGIN
            INSERT INTO tblDRSummaryCus
            (LogDate, CustomerID, TotalTask, PendingTask, CompletedTask, Effectivness)
            VALUES (@Date, @CustomerID, @Total, @Pending, @Completed, @Effectiveness)
        END";

                SqlCommand cmd3 = new SqlCommand(upsert, con);
                cmd3.Parameters.AddWithValue("@CustomerID", customerId);
                cmd3.Parameters.AddWithValue("@Date", date);
                cmd3.Parameters.AddWithValue("@Total", total);
                cmd3.Parameters.AddWithValue("@Pending", pending);
                cmd3.Parameters.AddWithValue("@Completed", completed);
                cmd3.Parameters.AddWithValue("@Effectiveness", effectiveness);

                cmd3.ExecuteNonQuery();
            }
        }

        public void InsertDailyTasks(int customerId, DateTime date)
        {
            using SqlConnection con = new SqlConnection(_con);

            string query = @"
    INSERT INTO tblDailyTaskCustomer (TaskDate, TaskID, CustomerID, Task, IsCompleted)
    SELECT 
        @TaskDate,
        r.LogID,
        r.CustomerID,
        r.Task,
        0
    FROM tblDailyRituals r
    WHERE r.CustomerID = @CustomerID
    AND r.IsDeleted = 0
    AND NOT EXISTS (
        SELECT 1 
        FROM tblDailyTaskCustomer t
        WHERE t.CustomerID = r.CustomerID
        AND t.TaskID = r.LogID
        AND CAST(t.TaskDate AS DATE) = @TaskDate
    )";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;
            cmd.Parameters.Add("@TaskDate", SqlDbType.Date).Value = date.Date;

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public List<DailyRitualsCustomer> GetTasksByDate(int customerId, DateTime date)
        {
            List<DailyRitualsCustomer> list = new List<DailyRitualsCustomer>();

            using SqlConnection con = new SqlConnection(_con);

            string query = @"
    SELECT LogID, TaskDate, CustomerID, Task, IsCompleted
    FROM tblDailyTaskCustomer
    WHERE CustomerID = @CustomerID
    AND CAST(TaskDate AS DATE) = @TaskDate";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.Add("@CustomerID", SqlDbType.Int).Value = customerId;
            cmd.Parameters.Add("@TaskDate", SqlDbType.Date).Value = date.Date;

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new DailyRitualsCustomer
                {
                    LogID = Convert.ToInt32(reader["LogID"]),
                    CreateDate = Convert.ToDateTime(reader["TaskDate"]),
                    CustomerID = Convert.ToInt32(reader["CustomerID"]),
                    Task = reader["Task"].ToString(),
                    IsCompleted = reader["IsCompleted"] != DBNull.Value && Convert.ToBoolean(reader["IsCompleted"])
                });
            }

            return list;
        }

        public List<DRSummaryVM> GetCustomerProductivity(int customerId)
        {
            List<DRSummaryVM> list = new List<DRSummaryVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT 
                LogDate,
                TotalTask,
                PendingTask,
                CompletedTask,
                Effectivness
            FROM tblDRSummaryCus
            WHERE CustomerID = @CustomerID
            ORDER BY LogDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                

                while (dr.Read())
                {
                    list.Add(new DRSummaryVM
                    {
                        Date = Convert.ToDateTime(dr["LogDate"]),
                        TotalTask = Convert.ToInt32(dr["TotalTask"]),
                        PendingTask = Convert.ToInt32(dr["PendingTask"]),
                        CompletedTask = Convert.ToInt32(dr["CompletedTask"]),
                        Effectivness = Convert.ToDecimal(dr["Effectivness"])
                    });
                }
            }

            return list;
        }

    }

}
