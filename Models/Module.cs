namespace WEBIXAProduct.Models
{
    public class Module
    {
        public int ModuleID { get; set; }
        public string ModuleName { get; set; }
        public decimal Price { get; set; }
        public decimal Yearly { get; set; }
        public bool IsDisplay { get; set; }
        public bool IsDeleted { get; set; }

    }
    public class ModuleVM
    {
        public int ModuleID { get; set; }
        public string ModuleName { get; set; }
        public decimal Price { get; set; }
        public decimal Yearly { get; set; }

        public List<string> Features { get; set; } // 👈 add this
    }


    public class Feature
    {
        public int LogID { get; set; }
        public int ModuleID { get; set; }
        public string FeatureName { get; set; }
        public bool IsDisplay { get; set; }
    }

}
