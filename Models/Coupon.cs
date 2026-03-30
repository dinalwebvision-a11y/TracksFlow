namespace WEBIXAProduct.Models
{
    public class Coupon
    {
        public int CouponID { get; set; }
        public string CouponName { get; set; }
        public decimal Discount { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime ExpiredDate { get; set; }
        public bool IsExpired { get; set; }
        public bool IsDeleted { get; set; }
    }

}
