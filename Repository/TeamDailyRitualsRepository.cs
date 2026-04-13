using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Razorpay.Api;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class TeamDailyRitualsRepository : ITeamDailyRitualsRepository
    {
        private readonly string _con;

        public TeamDailyRitualsRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }

        // 🔥 GET TEAM DROPDOWN
        public List<SelectListItem> GetTeams(int customerId)
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT TeamID, Name FROM tblSalesTeam WHERE CustomerID = @CustomerID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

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

        // 🔥 LIST WITH TEAM NAME
        public List<TeamDailyRituals> GetByCustomer(int customerId)
        {
            List<TeamDailyRituals> list = new List<TeamDailyRituals>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT r.*, t.Name
            FROM tblTeamDailyRituals r
            INNER JOIN tblSalesTeam t ON r.TeamID = t.TeamID
            WHERE r.CustomerID = @CustomerID AND r.IsDeleted = 0";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new TeamDailyRituals
                    {
                        LogID = Convert.ToInt32(dr["LogID"]),
                        CreateDate = Convert.ToDateTime(dr["CreateDate"]),
                        TeamID = Convert.ToInt32(dr["TeamID"]),
                        CustomerID = Convert.ToInt32(dr["CustomerID"]),
                        Task = dr["Task"].ToString(),
                        TeamName = dr["Name"].ToString()
                    });
                }
            }

            return list;
        }

        public TeamDailyRituals GetById(int id)
        {
            TeamDailyRituals obj = new TeamDailyRituals();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT * FROM tblTeamDailyRituals WHERE LogID=@LogID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@LogID", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj.LogID = Convert.ToInt32(dr["LogID"]);
                    obj.TeamID = Convert.ToInt32(dr["TeamID"]);
                    obj.CustomerID = Convert.ToInt32(dr["CustomerID"]);
                    obj.Task = dr["Task"].ToString();
                }
            }

            return obj;
        }

        public void Insert(TeamDailyRituals model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open();

                // 1. Insert Master
                string query = @"INSERT INTO tblTeamDailyRituals
                        (CreateDate, TeamID, CustomerID, Task, IsDeleted)
                        VALUES (GETDATE(), @TeamID, @CustomerID, @Task, 0);
                        SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TeamID", model.TeamID);
                cmd.Parameters.AddWithValue("@CustomerID", model.CustomerID);
                cmd.Parameters.AddWithValue("@Task", model.Task);

                int taskId = Convert.ToInt32(cmd.ExecuteScalar());

                // 2. Insert Today's Daily Task (DEFAULT NOT COMPLETED)
                string dailyInsert = @"INSERT INTO tblDailyTaskTeam
                             (TaskDate, TaskID, TeamID, Task, IsCompleted)
                             VALUES (CAST(GETDATE() AS DATE), @TaskID, @TeamID, @Task, 0)";

                SqlCommand cmd2 = new SqlCommand(dailyInsert, con);
                cmd2.Parameters.AddWithValue("@TaskID", taskId);
                cmd2.Parameters.AddWithValue("@TeamID", model.TeamID);
                cmd2.Parameters.AddWithValue("@Task", model.Task);

                cmd2.ExecuteNonQuery();
            }
        }
        public void InsertDailyTasksTeam()
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        INSERT INTO tblDailyTaskTeam (TaskDate, TaskID, TeamID, Task, IsCompleted)
        SELECT 
            CAST(GETDATE() AS DATE),
            TaskID,
            TeamID,
            Task,
            0
        FROM tblDailyTaskTeam
        WHERE CAST(TaskDate AS DATE) = CAST(DATEADD(DAY, -1, GETDATE()) AS DATE)
        AND NOT EXISTS (
            SELECT 1 FROM tblDailyTaskTeam 
            WHERE CAST(TaskDate AS DATE) = CAST(GETDATE() AS DATE)
        )";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateTeamSummary(int teamId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open();

                string query = @"
        SELECT 
            COUNT(*) AS TotalTask,
            ISNULL(SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END),0) AS CompletedTask,
            ISNULL(SUM(CASE WHEN IsCompleted = 0 THEN 1 ELSE 0 END),0) AS PendingTask
        FROM tblDailyTaskTeam
        WHERE TeamID = @TeamID
        AND CAST(TaskDate AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TeamID", teamId);

                SqlDataReader dr = cmd.ExecuteReader();

                int total = 0, completed = 0, pending = 0;

                if (dr.Read())
                {
                    total = Convert.ToInt32(dr["TotalTask"]);
                    completed = Convert.ToInt32(dr["CompletedTask"]);
                    pending = Convert.ToInt32(dr["PendingTask"]);
                }
                dr.Close();

                decimal effectiveness = total == 0 ? 0 : (completed * 100) / total;

                string upsert = @"
        IF EXISTS (SELECT 1 FROM tblDRSummaryTeam 
                   WHERE TeamID=@TeamID AND CAST(LogDate AS DATE)=CAST(GETDATE() AS DATE))
        BEGIN
            UPDATE tblDRSummaryTeam
            SET TotalTask=@Total,
                PendingTask=@Pending,
                CompletedTask=@Completed,
                Effectivness=@Effectiveness
            WHERE TeamID=@TeamID 
            AND CAST(LogDate AS DATE)=CAST(GETDATE() AS DATE)
        END
        ELSE
        BEGIN
            INSERT INTO tblDRSummaryTeam
            (LogDate, TeamID, TotalTask, PendingTask, CompletedTask, Effectivness)
            VALUES (GETDATE(), @TeamID, @Total, @Pending, @Completed, @Effectiveness)
        END";

                SqlCommand cmd2 = new SqlCommand(upsert, con);
                cmd2.Parameters.AddWithValue("@TeamID", teamId);
                cmd2.Parameters.AddWithValue("@Total", total);
                cmd2.Parameters.AddWithValue("@Pending", pending);
                cmd2.Parameters.AddWithValue("@Completed", completed);
                cmd2.Parameters.AddWithValue("@Effectiveness", effectiveness);

                cmd2.ExecuteNonQuery();
            }
        }
        public List<TeamSummaryVM> GetTeamSummary()
        {
            List<TeamSummaryVM> list = new List<TeamSummaryVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT s.*, t.Name
        FROM tblDRSummaryTeam s
        INNER JOIN tblSalesTeam t ON s.TeamID = t.TeamID
        WHERE CAST(LogDate AS DATE)=CAST(GETDATE() AS DATE)";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new TeamSummaryVM
                    {
                        TeamName = dr["Name"].ToString(),
                        TotalTask = Convert.ToInt32(dr["TotalTask"]),
                        CompletedTask = Convert.ToInt32(dr["CompletedTask"]),
                        PendingTask = Convert.ToInt32(dr["PendingTask"]),
                        Effectivness = Convert.ToDecimal(dr["Effectivness"])
                    });
                }
            }

            return list;
        }

        public List<TeamDailyTaskVM> GetDailyTeamTasks(int customerId)
        {
            List<TeamDailyTaskVM> list = new List<TeamDailyTaskVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        SELECT d.*, t.Name
        FROM tblDailyTaskTeam d
        INNER JOIN tblSalesTeam t ON d.TeamID = t.TeamID
        WHERE CAST(d.TaskDate AS DATE) = CAST(GETDATE() AS DATE) AND t.CustomerID = @CustomerID
        ORDER BY d.TaskDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new TeamDailyTaskVM
                    {
                        LogID = Convert.ToInt32(dr["LogID"]),
                        TaskDate = Convert.ToDateTime(dr["TaskDate"]),
                        TaskID = Convert.ToInt32(dr["TaskID"]),
                        TeamID = Convert.ToInt32(dr["TeamID"]),
                        TeamName = dr["Name"].ToString(),
                        Task = dr["Task"].ToString(),

                        IsCompleted = dr["IsCompleted"] != DBNull.Value
                                        ? Convert.ToBoolean(dr["IsCompleted"])
                                        : false,

                        CompleteDate = dr["CompleteDate"] != DBNull.Value
                                        ? Convert.ToDateTime(dr["CompleteDate"])
                                        : (DateTime?)null
                    });
                }
            }

            return list;
        }

        public void Update(TeamDailyRituals model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"UPDATE tblTeamDailyRituals
                             SET TeamID=@TeamID,
                                 Task=@Task
                             WHERE LogID=@LogID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@LogID", model.LogID);
                cmd.Parameters.AddWithValue("@TeamID", model.TeamID);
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
                    string getQuery = "SELECT CustomerID, CreateDate FROM tblTeamDailyRituals WHERE LogID = @LogID";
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
                    string query1 = "UPDATE tblTeamDailyRituals SET IsDeleted = 1 WHERE LogID = @LogID";
                    SqlCommand cmd1 = new SqlCommand(query1, con, tran);
                    cmd1.Parameters.AddWithValue("@LogID", id);
                    cmd1.ExecuteNonQuery();

                    // 🔶 3. Delete Related Tasks
                    string query2 = "DELETE FROM tblDailyTaskTeam WHERE TaskID = @LogID";
                    SqlCommand cmd2 = new SqlCommand(query2, con, tran);
                    cmd2.Parameters.AddWithValue("@LogID", id);
                    cmd2.ExecuteNonQuery();

                    // 🔥 4. Recalculate Summary Properly
                    string query4 = @"
UPDATE tblDRSummaryTeam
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
    FROM tblDailyTaskTeam
    WHERE TeamID = @TeamID
    AND CAST(TaskDate AS DATE) = CAST(@TaskDate AS DATE)
) x
WHERE TeamID = @TeamID
AND CAST(LogDate AS DATE) = CAST(@TaskDate AS DATE)";

                    SqlCommand cmd4 = new SqlCommand(query4, con, tran);
                    cmd4.Parameters.AddWithValue("@TeamID", customerId);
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

        public List<TeamSummaryVM> GetTeamProductivity(int customerId)
        {
            List<TeamSummaryVM> list = new List<TeamSummaryVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
            SELECT 
                d.LogDate,
                st.Name AS TeamName,
                d.TotalTask,
                d.PendingTask,
                d.CompletedTask,
                d.Effectivness
            FROM tblDRSummaryTeam d
            INNER JOIN tblSalesTeam st ON d.TeamID = st.TeamID
            WHERE st.CustomerID = @CustomerID
            ORDER BY d.LogDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                

                while (dr.Read())
                {
                    list.Add(new TeamSummaryVM
                    {
                        LogDate = Convert.ToDateTime(dr["LogDate"]),
                        TeamName = dr["TeamName"].ToString(),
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
