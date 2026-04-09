using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class PaymentTeamRepository : IPaymentTeamRepository
    {
        private readonly string _con;

        public PaymentTeamRepository(IConfiguration config)
        {
            _con = config.GetConnectionString("CRMDatabase");
        }

        public List<PaymentTeam> GetAll(int? customerId)
        {
            List<PaymentTeam> list = new List<PaymentTeam>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand(@"
SELECT * 
FROM tblSalesTeam 
WHERE IsDeleted = 0 
AND CustomerID = @CustomerID
AND TeamType = 'PaymentTeam'", con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId ?? 0);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new PaymentTeam
                    {
                        TeamID = Convert.ToInt32(dr["TeamID"]),
                        UserName = dr["UserName"]?.ToString(),
                        UserPassword = dr["UserPassword"]?.ToString(),
                        TeamName = dr["TeamName"]?.ToString(),
                        MobileNumber = dr["MobileNumber"]?.ToString(),
                        EmailID = dr["EmailID"]?.ToString(),

                        DOB = dr["DOB"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DOB"]),
                        CommPer = dr["CommPer"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(dr["CommPer"]),

                        HomeAddress = dr["HomeAddress"]?.ToString(),
                        AdharNumber = dr["AdharNumber"]?.ToString(),
                        PanNumber = dr["PanNumber"]?.ToString(),

                        BankName = dr["BankName"]?.ToString(),
                        AccountNumber = dr["AccountNumber"]?.ToString(),
                        IFSCCode = dr["IFSCCode"]?.ToString(),

                        IsTestingID = dr["IsTestingID"] != DBNull.Value && Convert.ToBoolean(dr["IsTestingID"]),
                        IsDeleted = dr["IsDeleted"] != DBNull.Value && Convert.ToBoolean(dr["IsDeleted"])
                    });
                }
            }

            return list;
        }

        public PaymentTeam GetById(int id)
        {
            PaymentTeam obj = new PaymentTeam();

            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblSalesTeam WHERE TeamID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    obj.TeamID = Convert.ToInt32(dr["TeamID"]);
                    obj.UserName = dr["UserName"].ToString();
                    obj.UserPassword = dr["UserPassword"].ToString();
                    obj.TeamName = dr["TeamName"].ToString();
                    obj.MobileNumber = dr["MobileNumber"].ToString();
                    obj.EmailID = dr["EmailID"].ToString();
                    obj.DOB = dr["DOB"] as DateTime?;
                    obj.CommPer = dr["CommPer"] == DBNull.Value
                        ? (decimal?)null
                        : Convert.ToDecimal(dr["CommPer"]);
                    obj.HomeAddress = dr["HomeAddress"].ToString();
                    obj.AdharNumber = dr["AdharNumber"].ToString();
                    obj.PanNumber = dr["PanNumber"].ToString();
                    obj.BankName = dr["BankName"].ToString();
                    obj.AccountNumber = dr["AccountNumber"].ToString();
                    obj.IFSCCode = dr["IFSCCode"].ToString();
                    obj.CustomerID = dr["CustomerID"] as int?;
                    obj.IsTestingID = Convert.ToBoolean(dr["IsTestingID"]);
                }
            }

            return obj;
        }

        public string Insert(PaymentTeam model, int? customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open(); // 🔥 OPEN FIRST

                // 🔥 1. Check if mobile already exists (for PaymentTeam only)
                string checkQuery = @"SELECT COUNT(*) FROM tblSalesTeam 
                              WHERE MobileNumber = @MobileNumber 
                              AND CustomerID = @CustomerID 
                              AND IsDeleted = 0";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@MobileNumber", model.MobileNumber);
                checkCmd.Parameters.AddWithValue("@CustomerID", customerId ?? 0);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    return "Mobile number already in use";
                }

                // 🔥 2. Insert if not exists
                string query = @"INSERT INTO tblSalesTeam
        (UserName, UserPassword, TeamName, MobileNumber, EmailID, DOB, CommPer,
         HomeAddress, AdharNumber, PanNumber, BankName, AccountNumber, IFSCCode,
         CustomerID, IsTestingID, IsDeleted, TeamType)
        VALUES
        (@UserName, @UserPassword, @TeamName, @MobileNumber, @EmailID, @DOB, @CommPer,
         @HomeAddress, @AdharNumber, @PanNumber, @BankName, @AccountNumber, @IFSCCode,
         @CustomerID, @IsTestingID, 0, 'PaymentTeam')";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@UserName", model.UserName);
                cmd.Parameters.AddWithValue("@UserPassword", model.UserPassword);
                cmd.Parameters.AddWithValue("@TeamName", model.TeamName ?? "");
                cmd.Parameters.AddWithValue("@MobileNumber", model.MobileNumber);
                cmd.Parameters.AddWithValue("@EmailID", model.EmailID ?? "");
                cmd.Parameters.AddWithValue("@DOB", (object)model.DOB ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CommPer", (object)model.CommPer ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HomeAddress", model.HomeAddress ?? "");
                cmd.Parameters.AddWithValue("@AdharNumber", model.AdharNumber ?? "");
                cmd.Parameters.AddWithValue("@PanNumber", model.PanNumber ?? "");
                cmd.Parameters.AddWithValue("@BankName", model.BankName ?? "");
                cmd.Parameters.AddWithValue("@AccountNumber", model.AccountNumber ?? "");
                cmd.Parameters.AddWithValue("@IFSCCode", model.IFSCCode ?? "");
                cmd.Parameters.AddWithValue("@CustomerID", customerId ?? 0);
                cmd.Parameters.AddWithValue("@IsTestingID", model.IsTestingID);

                int result = cmd.ExecuteNonQuery();

                return result > 0 ? "Success" : "Error";
            }
        }

        public bool Update(PaymentTeam model, int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"UPDATE tblSalesTeam SET
            UserName = @UserName,
            UserPassword = @UserPassword,
            TeamName = @TeamName,
            MobileNumber = @MobileNumber,
            EmailID = @EmailID,
            DOB = @DOB,
            CommPer = @CommPer,
            HomeAddress = @HomeAddress,
            AdharNumber = @AdharNumber,
            PanNumber = @PanNumber,
            BankName = @BankName,
            AccountNumber = @AccountNumber,
            IFSCCode = @IFSCCode
            WHERE TeamID = @TeamID AND CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@TeamID", model.TeamID);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                cmd.Parameters.AddWithValue("@UserName", model.UserName ?? "");
                cmd.Parameters.AddWithValue("@UserPassword", model.UserPassword ?? "");
                cmd.Parameters.AddWithValue("@TeamName", model.TeamName ?? "");
                cmd.Parameters.AddWithValue("@MobileNumber", model.MobileNumber ?? "");
                cmd.Parameters.AddWithValue("@EmailID", model.EmailID ?? "");
                cmd.Parameters.AddWithValue("@DOB", (object?)model.DOB ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CommPer", (object?)model.CommPer ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@HomeAddress", model.HomeAddress ?? "");
                cmd.Parameters.AddWithValue("@AdharNumber", model.AdharNumber ?? "");
                cmd.Parameters.AddWithValue("@PanNumber", model.PanNumber ?? "");
                cmd.Parameters.AddWithValue("@BankName", model.BankName ?? "");
                cmd.Parameters.AddWithValue("@AccountNumber", model.AccountNumber ?? "");
                cmd.Parameters.AddWithValue("@IFSCCode", model.IFSCCode ?? "");

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("UPDATE tblSalesTeam SET IsDeleted = 1 WHERE TeamID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

    }
}
