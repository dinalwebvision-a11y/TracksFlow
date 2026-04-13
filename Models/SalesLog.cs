namespace WEBIXAProduct.Models
{
    public class SalesLog
    {
        public int LogID { get; set; }
        public DateTime LogDate { get; set; }
        public int TeamID { get; set; }
        public int PartyID { get; set; }
        public decimal SalesAmount { get; set; }
        public string Remarks { get; set; }
        public string PartyName { get; set; }
        public int? ProductID { get; set; }
        public string ProductName { get; set; }

    }

    public class SalesLogVM
    {
        public decimal TargetAmount { get; set; }
        public decimal Achieved { get; set; }
        public decimal AchievedPer { get; set; }
    }

}
