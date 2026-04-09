namespace WEBIXAProduct.Models
{
    
        public class PaymentReport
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

        public class PaymentReportVM
    {
            public int TeamID { get; set; }
            public string TeamName { get; set; }
            public decimal TotalSales { get; set; }
        }

        public class PartyPaymentReportVM
    {
            public int PartyID { get; set; }
            public string PartyName { get; set; }
            public decimal TotalSales { get; set; }
        }
        public class PaymentTargetMonthVM
    {
            public int MonthID { get; set; }
            public int YearID { get; set; }
            public string MonthYear { get; set; }

            public decimal TotalTarget { get; set; }
            public decimal TotalAchieved { get; set; }
            public decimal AchievedPer { get; set; }
        }
        public class MonthPaymentVM
    {
            public string MonthYear { get; set; }
            public int Month { get; set; }
            public int Year { get; set; }
            public decimal TotalSales { get; set; }
        }

    }
