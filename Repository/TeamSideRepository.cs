using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class TeamSideRepository : ITeamSideRepository
    {
        private readonly string _con;

        public TeamSideRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }

        public List<TeamTaskVM> GetTeamTasks(int teamId)
        {
            List<TeamTaskVM> list = new List<TeamTaskVM>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
SELECT *
FROM tblDailyTaskTeam
WHERE TeamID = @TeamID
AND TaskDate >= CAST(GETDATE() AS DATE)
AND TaskDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TeamID", teamId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new TeamTaskVM
                    {
                        LogID = Convert.ToInt32(dr["LogID"]),
                        Task = dr["Task"].ToString(),
                        TaskDate = Convert.ToDateTime(dr["TaskDate"]),
                        IsCompleted = dr["IsCompleted"] != DBNull.Value
                                        ? Convert.ToBoolean(dr["IsCompleted"])
                                        : false
                    });
                }
            }

            return list;
        }

        public void InsertDailyTasksTeam()
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"
        INSERT INTO tblDailyTaskTeam (TaskDate, TaskID, TeamID, Task, IsCompleted)
        SELECT 
            CAST(GETDATE() AS DATE),
            r.LogID,
            r.TeamID,
            r.Task,
            0
        FROM tblTeamDailyRituals r
        WHERE r.IsDeleted = 0
        AND NOT EXISTS (
            SELECT 1 
            FROM tblDailyTaskTeam t
            WHERE t.TeamID = r.TeamID
            AND t.TaskID = r.LogID
            AND t.TaskDate >= CAST(GETDATE() AS DATE)
        )";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateTeamTaskStatus(int logId, bool isCompleted)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open();

                // 🔥 1. Update Task Status
                string updateTask = @"
        UPDATE tblDailyTaskTeam
        SET IsCompleted = @IsCompleted,
            CompleteDate = CASE 
                WHEN @IsCompleted = 1 THEN GETDATE()
                ELSE NULL
            END
        WHERE LogID = @LogID";

                SqlCommand cmd = new SqlCommand(updateTask, con);
                cmd.Parameters.AddWithValue("@LogID", logId);
                cmd.Parameters.AddWithValue("@IsCompleted", isCompleted ? 1 : 0);

                cmd.ExecuteNonQuery();

                // 🔥 2. Get TeamID
                string getTeam = "SELECT TeamID FROM tblDailyTaskTeam WHERE LogID=@LogID";
                SqlCommand cmd2 = new SqlCommand(getTeam, con);
                cmd2.Parameters.AddWithValue("@LogID", logId);

                int teamId = Convert.ToInt32(cmd2.ExecuteScalar());

                // 🔥 3. Recalculate Summary (BEST PRACTICE)
                string summary = @"
        SELECT 
            COUNT(*) AS TotalTask,
            ISNULL(SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END),0) AS CompletedTask,
            ISNULL(SUM(CASE WHEN IsCompleted = 0 THEN 1 ELSE 0 END),0) AS PendingTask
        FROM tblDailyTaskTeam
        WHERE TeamID = @TeamID
        AND CAST(TaskDate AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand cmd3 = new SqlCommand(summary, con);
                cmd3.Parameters.AddWithValue("@TeamID", teamId);

                SqlDataReader dr = cmd3.ExecuteReader();

                int total = 0, completed = 0, pending = 0;

                if (dr.Read())
                {
                    total = Convert.ToInt32(dr["TotalTask"]);
                    completed = Convert.ToInt32(dr["CompletedTask"]);
                    pending = Convert.ToInt32(dr["PendingTask"]);
                }
                dr.Close();

                decimal effectiveness = total == 0 ? 0 : (completed * 100) / total;

                // 🔥 4. UPDATE SUMMARY TABLE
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

                SqlCommand cmd4 = new SqlCommand(upsert, con);
                cmd4.Parameters.AddWithValue("@TeamID", teamId);
                cmd4.Parameters.AddWithValue("@Total", total);
                cmd4.Parameters.AddWithValue("@Pending", pending);
                cmd4.Parameters.AddWithValue("@Completed", completed);
                cmd4.Parameters.AddWithValue("@Effectiveness", effectiveness);

                cmd4.ExecuteNonQuery();
            }
        }

        public int GetCustomerIdByTeam(int teamId)
        {
            int customerId = 0;

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT TOP 1 CustomerID 
                         FROM tblSalesTeam 
                         WHERE TeamID = @TeamID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TeamID", teamId);

                con.Open();

                var result = cmd.ExecuteScalar();
                if (result != null)
                {
                    customerId = Convert.ToInt32(result);
                }
            }

            return customerId;
        }


        public void Add(TeamDailyRitual model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"INSERT INTO tblTeamDailyRituals
                            (CreateDate, TeamID, CustomerID, Task, IsDeleted)
                            VALUES (@CreateDate, @TeamID, @CustomerID, @Task, 0)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CreateDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@TeamID", model.TeamID);
                cmd.Parameters.AddWithValue("@CustomerID", model.CustomerID);
                cmd.Parameters.AddWithValue("@Task", model.Task);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int logId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"UPDATE tblTeamDailyRituals 
                         SET IsDeleted = 1 
                         WHERE LogID = @LogID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@LogID", logId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
