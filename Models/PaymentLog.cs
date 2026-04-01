namespace WEBIXAProduct.Models
{
    public class PaymentLog
    {

        public int LogID { get; set; }
        public DateTime LogDate { get; set; }
        public int TeamID { get; set; }
        public int PartyID { get; set; }
        public decimal PaymentAmount { get; set; }
        public string Remarks { get; set; }
        public string PartyName { get; set; }
    }

    public class PaymentVM
    {
        public decimal TargetAmount { get; set; }
        public decimal Achieved { get; set; }
        public decimal AchievedPer { get; set; }
    }
}
