namespace WEBIXAProduct.Models
{
    public class Module
    {
        public int ModuleID { get; set; }
        public string ModuleName { get; set; }
        public decimal Price { get; set; }
        public bool IsDisplay { get; set; }
        public bool IsDeleted { get; set; }
    }

}
