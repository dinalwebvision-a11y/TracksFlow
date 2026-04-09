using Microsoft.AspNetCore.Mvc.Rendering;

namespace WEBIXAProduct.Models
{
    public class TeamDailyRituals
    {
        public int LogID { get; set; }
        public DateTime CreateDate { get; set; }
        public int TeamID { get; set; }
        public int CustomerID { get; set; }
        public string Task { get; set; }
        public bool IsDeleted { get; set; }

        // 🔥 For display
        public string TeamName { get; set; }
    }

    public class TeamDailyRitualsVM
    {
        public TeamDailyRituals Ritual { get; set; }
        public List<TeamDailyRituals> RitualList { get; set; }

        public List<SelectListItem> TeamList { get; set; }
        public List<TeamDailyTaskVM> TaskList { get; set; }  // 🔥 ADD THIS

    }

    public class TeamSummaryVM
    {
        public int LogID { get; set; }

        public DateTime LogDate { get; set; }

        public int TeamID { get; set; }

        public string TeamName { get; set; }  // from tblSalesTeam

        public int TotalTask { get; set; }

        public int PendingTask { get; set; }

        public int CompletedTask { get; set; }

        public decimal Effectiveness { get; set; }
    }



    public class TeamDailyTaskVM
    {
        public int LogID { get; set; }

        public DateTime TaskDate { get; set; }

        public int TaskID { get; set; }

        public int TeamID { get; set; }

        public string TeamName { get; set; }

        public string Task { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime? CompleteDate { get; set; }
    }

    public class TeamTaskVM
    {
        public int LogID { get; set; }
        public string Task { get; set; }
        public DateTime TaskDate { get; set; }

        public bool IsCompleted { get; set; }
    }

    public class TeamDailyRitual
    {
        public int LogID { get; set; }
        public DateTime CreateDate { get; set; }
        public int TeamID { get; set; }
        public int CustomerID { get; set; }
        public string Task { get; set; }
        public bool IsDeleted { get; set; }
    }

}




