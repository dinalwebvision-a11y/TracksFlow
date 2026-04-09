namespace WEBIXAProduct.Models
{
    public class TeamDashboardVM
    {
        public ChartVM TargetVsAchieved { get; set; }
        public ChartVM PartyContribution { get; set; }

        public decimal TotalTarget { get; set; }
        public decimal TotalAchieved { get; set; }
    }
    public class MultiChartVM
    {
        public List<string> Labels { get; set; }
        public List<decimal> TargetValues { get; set; }
        public List<decimal> AchievedValues { get; set; }
    }


    public class ChartVM
    {
        public List<string> Labels { get; set; }
        public List<decimal> Values { get; set; }
    }
}
