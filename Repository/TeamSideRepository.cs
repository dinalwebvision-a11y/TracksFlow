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
        AND CAST(TaskDate AS DATE) = CAST(GETDATE() AS DATE)";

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

    }
}
