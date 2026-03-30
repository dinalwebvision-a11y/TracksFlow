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
    }

}
