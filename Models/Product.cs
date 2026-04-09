namespace WEBIXAProduct.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public DateTime LogDate { get; set; }
        public int CustomerID { get; set; }
        public bool IsDeleted { get; set; }
    }

}
