using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
        public class PartnerRepository : IPartnerRepository
    {
            private readonly string _conn;

            public PartnerRepository(IConfiguration configuration)
            {
                _conn = configuration.GetConnectionString("CRMDatabase");
            }

            public List<Partner> GetAll()
            {
                List<Partner> list = new List<Partner>();

                using (SqlConnection con = new SqlConnection(_conn))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM tblPartner WHERE IsDeleted = 0", con);
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add(new Partner
                        {
                            PartnerID = Convert.ToInt32(dr["PartnerID"]),
                            PartnerName = dr["PartnerName"].ToString(),
                            MobileNumber = dr["MobileNumber"].ToString(),
                            EmailID = dr["EmailID"].ToString(),
                            DOB = dr["DOB"] == DBNull.Value ? null : Convert.ToDateTime(dr["DOB"]),
                            HomeAddress = dr["HomeAddress"].ToString(),
                            BankName = dr["BankName"].ToString(),
                            AccountNumber = dr["AccountNumber"].ToString(),
                            IFSCCode = dr["IFSCCode"].ToString(),
                            AdharNumber = dr["AdharNumber"].ToString(),
                            PanNumber = dr["PanNumber"].ToString(),
                            PartnerPer = Convert.ToSingle(dr["PartnerPer"]),
                            CreateDate = Convert.ToDateTime(dr["CreateDate"])
                        });
                    }
                }
                return list;
            }

        public string Save(Partner p)
        {
            using (SqlConnection con = new SqlConnection(_conn))
            {
                con.Open();

                // 🔥 1. Check duplicate mobile
                string checkQuery = @"SELECT COUNT(*) FROM tblPartner
                              WHERE MobileNumber = @MobileNumber
                              AND IsDeleted = 0";

                // 👉 Ignore current record in update
                if (p.PartnerID > 0)
                {
                    checkQuery += " AND PartnerID != @PartnerID";
                }

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@MobileNumber", p.MobileNumber);

                if (p.PartnerID > 0)
                    checkCmd.Parameters.AddWithValue("@PartnerID", p.PartnerID);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    return "Mobile number already in use";
                }

                SqlCommand cmd;

                // 🔥 2. Insert
                if (p.PartnerID == 0)
                {
                    cmd = new SqlCommand(@"
INSERT INTO tblPartner 
(PartnerName, MobileNumber, EmailID, DOB, HomeAddress, BankName, AccountNumber, IFSCCode,
 AdharNumber, PanNumber, PartnerPer, CreateDate, IsDeleted)
VALUES
(@PartnerName, @MobileNumber, @EmailID, @DOB, @HomeAddress, @BankName, @AccountNumber, @IFSCCode,
 @AdharNumber, @PanNumber, @PartnerPer, GETDATE(), 0)", con);
                }
                else
                {
                    // 🔥 3. Update
                    cmd = new SqlCommand(@"
UPDATE tblPartner SET
PartnerName=@PartnerName,
MobileNumber=@MobileNumber,
EmailID=@EmailID,
DOB=@DOB,
HomeAddress=@HomeAddress,
BankName=@BankName,
AccountNumber=@AccountNumber,
IFSCCode=@IFSCCode,
AdharNumber=@AdharNumber,
PanNumber=@PanNumber,
PartnerPer=@PartnerPer
WHERE PartnerID=@PartnerID", con);

                    cmd.Parameters.AddWithValue("@PartnerID", p.PartnerID);
                }

                // 🔥 Common parameters
                cmd.Parameters.AddWithValue("@PartnerName", p.PartnerName);
                cmd.Parameters.AddWithValue("@MobileNumber", p.MobileNumber);
                cmd.Parameters.AddWithValue("@EmailID", p.EmailID ?? "");
                cmd.Parameters.AddWithValue("@DOB", (object?)p.DOB ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HomeAddress", p.HomeAddress ?? "");
                cmd.Parameters.AddWithValue("@BankName", p.BankName ?? "");
                cmd.Parameters.AddWithValue("@AccountNumber", p.AccountNumber ?? "");
                cmd.Parameters.AddWithValue("@IFSCCode", p.IFSCCode ?? "");
                cmd.Parameters.AddWithValue("@AdharNumber", p.AdharNumber ?? "");
                cmd.Parameters.AddWithValue("@PanNumber", p.PanNumber ?? "");
                cmd.Parameters.AddWithValue("@PartnerPer", p.PartnerPer);

                cmd.ExecuteNonQuery();

                return "Success";
            }
        }

        public Partner GetById(int id)
            {
                Partner p = new Partner();

                using (SqlConnection con = new SqlConnection(_conn))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM tblPartner WHERE PartnerID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        p.PartnerID = Convert.ToInt32(dr["PartnerID"]);
                        p.PartnerName = dr["PartnerName"].ToString();
                        p.MobileNumber = dr["MobileNumber"].ToString();
                        p.EmailID = dr["EmailID"].ToString();
                        p.DOB = dr["DOB"] == DBNull.Value ? null : Convert.ToDateTime(dr["DOB"]);
                        p.HomeAddress = dr["HomeAddress"].ToString();
                        p.BankName = dr["BankName"].ToString();
                        p.AccountNumber = dr["AccountNumber"].ToString();
                        p.IFSCCode = dr["IFSCCode"].ToString();
                        p.AdharNumber = dr["AdharNumber"].ToString();
                        p.PanNumber = dr["PanNumber"].ToString();
                    p.PartnerPer = Convert.ToSingle(dr["PartnerPer"]);
                    }
            }
                return p;
            }

            public void Delete(int id)
            {
                using (SqlConnection con = new SqlConnection(_conn))
                {
                    SqlCommand cmd = new SqlCommand("UPDATE tblPartner SET IsDeleted=1 WHERE PartnerID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }

