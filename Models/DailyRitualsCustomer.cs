namespace WEBIXAProduct.Models
{
    public class DailyRitualsCustomer
    {
        public int LogID { get; set; }
        public DateTime CreateDate { get; set; }
        public int CustomerID { get; set; }
        public string Task { get; set; }
        public bool IsDeleted { get; set; }
        // ✅ ADD THIS
        public bool IsCompleted { get; set; }
        public DateTime? CompleteDate { get; set; }

    }
    public class DailyRitualsVM
    {
        public DailyRitualsCustomer Ritual { get; set; }
        public List<DailyRitualsCustomer> RitualList { get; set; }

        public DateTime SelectedDate { get; set; }
    }

    public class DailyTaskUpdateVM
    {
        public int LogID { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class DRSummaryVM
    {
        public DateTime Date { get; set; }
        public int TotalTask { get; set; }
        public int PendingTask { get; set; }
        public int CompletedTask { get; set; }
        public decimal Effectivness { get; set; }
    }


}
