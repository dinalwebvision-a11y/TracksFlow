namespace WEBIXAProduct.Models
{
    public class BirthdayVM
    {
        public List<PartyBirthday> PartyBirthdays { get; set; }
        public List<TeamBirthday> TeamBirthdays { get; set; }
    }

    public class PartyBirthday
    {
        public string PartyName { get; set; }
        public string CompanyName { get; set; }
        public string MobileNo { get; set; }
        public DateTime DOB { get; set; }
        public string OfficeAddress { get; set; }
    }

    public class TeamBirthday
    {
        public string UserName { get; set; }
        public string MobileNo { get; set; }
        public DateTime DOB { get; set; }
        public string Address { get; set; }
    }

}
