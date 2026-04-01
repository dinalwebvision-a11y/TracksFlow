namespace WEBIXAProduct.Models
{
    public class Target
    {
        public int TargetID { get; set; }
        public int CustomerID { get; set; }
        public int TeamID { get; set; }
        public int MonthID { get; set; }
        public int YearID { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal? Achieved { get; set; }
        public decimal? AchievedPer { get; set; }
        public DateTime TargetDate { get; set; }
        public string IPAddress { get; set; }

        // For display
        public string UserName { get; set; }
        public string MonthName { get; set; }
        public string MonthNumber { get; set; }
        public string YearNo { get; set; }
    }

}
