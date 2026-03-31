using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class SalesPartyRepository : ISalesPartyRepository
    {
        private readonly string _con;

        public SalesPartyRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }

        public List<SalesParty> GetAll()
        {
            List<SalesParty> list = new List<SalesParty>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblSalesParty WHERE IsDisable = 0 ORDER BY PartyName ASC", con);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new SalesParty
                    {
                        PartyID = Convert.ToInt32(dr["PartyID"]),
                        PartyName = dr["PartyName"].ToString(),
                        MobileNumber = dr["MobileNumber"].ToString(),
                        EmailID = dr["EmailID"].ToString(),
                        CompanyName = dr["CompanyName"].ToString(),
                        GSTNumber = dr["GSTNumber"].ToString(),
                        DOB = dr["DOB"] as DateTime?,
                        OfficeAddress = dr["OfficeAddress"].ToString(),
                        TotalBusiness = dr["TotalBusiness"] as decimal?,
                        TotalOutstanding = dr["TotalOutstanding"] as decimal?,
                        TotalBalance = dr["TotalBalance"] as decimal?,
                        IsDisable = Convert.ToBoolean(dr["IsDisable"])
                    });
                }
            }

            return list;
        }

        public SalesParty GetById(int id)
        {
            SalesParty obj = new SalesParty();

            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblSalesParty WHERE PartyID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj.PartyID = Convert.ToInt32(dr["PartyID"]);
                    obj.PartyName = dr["PartyName"].ToString();
                    obj.MobileNumber = dr["MobileNumber"].ToString();
                    obj.EmailID = dr["EmailID"].ToString();
                    obj.CompanyName = dr["CompanyName"].ToString();
                    obj.GSTNumber = dr["GSTNumber"].ToString();
                    obj.DOB = dr["DOB"] as DateTime?;
                    obj.OfficeAddress = dr["OfficeAddress"].ToString();
                }
            }

            return obj;
        }

        public bool Insert(SalesParty model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"INSERT INTO tblSalesParty
            (PartyName, MobileNumber, EmailID, CompanyName, GSTNumber, DOB, OfficeAddress,
             TotalBusiness, TotalOutstanding, TotalBalance, IsDisable)
            VALUES
            (@PartyName, @MobileNumber, @EmailID, @CompanyName, @GSTNumber, @DOB, @OfficeAddress,
             0, 0, 0, 0)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PartyName", model.PartyName);
                cmd.Parameters.AddWithValue("@MobileNumber", model.MobileNumber);
                cmd.Parameters.AddWithValue("@EmailID", model.EmailID ?? "");
                cmd.Parameters.AddWithValue("@CompanyName", model.CompanyName ?? "");
                cmd.Parameters.AddWithValue("@GSTNumber", model.GSTNumber ?? "");
                cmd.Parameters.AddWithValue("@DOB", (object)model.DOB ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OfficeAddress", model.OfficeAddress ?? "");

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(SalesParty model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"UPDATE tblSalesParty SET
            PartyName=@PartyName,
            MobileNumber=@MobileNumber,
            EmailID=@EmailID,
            CompanyName=@CompanyName,
            GSTNumber=@GSTNumber,
            DOB=@DOB,
            OfficeAddress=@OfficeAddress
            WHERE PartyID=@PartyID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@PartyID", model.PartyID);
                cmd.Parameters.AddWithValue("@PartyName", model.PartyName);
                cmd.Parameters.AddWithValue("@MobileNumber", model.MobileNumber);
                cmd.Parameters.AddWithValue("@EmailID", model.EmailID ?? "");
                cmd.Parameters.AddWithValue("@CompanyName", model.CompanyName ?? "");
                cmd.Parameters.AddWithValue("@GSTNumber", model.GSTNumber ?? "");
                cmd.Parameters.AddWithValue("@DOB", (object)model.DOB ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OfficeAddress", model.OfficeAddress ?? "");

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM tblSalesParty WHERE PartyID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

}
