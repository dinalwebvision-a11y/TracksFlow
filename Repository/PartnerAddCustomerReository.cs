using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class PartnerAddCustomerReository : IPartnerAddCustomerReository
    {
            private readonly string _con;

            public PartnerAddCustomerReository(IConfiguration configuration)
            {
                _con = configuration.GetConnectionString("CRMDatabase");
            }

        public List<Customer> GetCustomersByPartner(int partnerId)
        {
            List<Customer> list = new List<Customer>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT * FROM tblCustomer 
                         WHERE PartnerID = @PartnerID
                         ORDER BY CustomerID DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PartnerID", partnerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Customer
                    {
                        CustomerID = Convert.ToInt32(dr["CustomerID"]),
                        CustomerName = dr["CustomerName"].ToString(),
                        MobileNumber = dr["MobileNumber"].ToString(),
                        EmailID = dr["EmailID"]?.ToString(),
                        CompanyName = dr["CompanyName"]?.ToString(),
                        RegisterDate = Convert.ToDateTime(dr["RegisterDate"]),
                        ExpiredDate = dr["ExpiredDate"] != DBNull.Value
                                        ? Convert.ToDateTime(dr["ExpiredDate"])
                                        : (DateTime?)null
                    });
                }
            }

            return list;
        }

        // 🔹 Get State List
        public List<State> GetStates()
            {
                List<State> states = new List<State>();

                using (SqlConnection con = new SqlConnection(_con))
                {
                    string query = "SELECT StateID, StateName FROM tblState";

                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        states.Add(new State
                        {
                            StateID = Convert.ToInt32(dr["StateID"]),
                            StateName = dr["StateName"].ToString()
                        });
                    }
                }

                return states;
            }

        public bool IsMobileExists(string mobile)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT COUNT(1) FROM tblCustomer WHERE MobileNumber = @Mobile";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Mobile", mobile);

                con.Open();
                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }
        // 🔹 Insert Customer
        public int Insert(Customer model, int partnerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"INSERT INTO tblCustomer
(CustomerName, MobileNumber, EmailID, CompanyName, OfficeAddress, GSTNumber, ModuleID, DOB, HomeAddress, RegisterDate, ExpiredDate, IPAddress, SponsorID, UserPassword, StateID, PartnerID)
OUTPUT INSERTED.CustomerID
VALUES
(@CustomerName, @MobileNumber, @EmailID, @CompanyName, @OfficeAddress, @GSTNumber, @ModuleID, @DOB, @HomeAddress, @RegisterDate, @ExpiredDate, @IPAddress, @SponsorID, @UserPassword, @StateID, @PartnerID)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                cmd.Parameters.AddWithValue("@MobileNumber", model.MobileNumber);
                cmd.Parameters.AddWithValue("@EmailID", model.EmailID ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CompanyName", model.CompanyName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@OfficeAddress", model.OfficeAddress ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@GSTNumber", model.GSTNumber ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ModuleID", model.ModuleID ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@DOB", model.DOB ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@HomeAddress", model.HomeAddress ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@RegisterDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@ExpiredDate", model.ExpiredDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IPAddress", model.IPAddress ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SponsorID", model.SponsorID ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@UserPassword", model.UserPassword);
                cmd.Parameters.AddWithValue("@StateID", model.StateID);
                cmd.Parameters.AddWithValue("@PartnerID", partnerId);

                con.Open();

                // ✅ RETURN ID
                int customerId = (int)cmd.ExecuteScalar();

                return customerId;
            }
        }

        public List<Module> GetModules()
        {
            List<Module> list = new List<Module>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT * FROM TblModule WHERE IsDeleted = 0 AND IsDisplay = 1";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Module
                    {
                        ModuleID = Convert.ToInt32(dr["ModuleID"]),
                        ModuleName = dr["ModuleName"].ToString(),
                        Price = Convert.ToDecimal(dr["Price"]),
                        Yearly = Convert.ToDecimal(dr["Yearly"])
                    });
                }
            }
            return list;
        }
        public Module GetModuleById(int id)
        {
            Module m = new Module();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT * FROM TblModule WHERE ModuleID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    m.ModuleID = id;
                    m.ModuleName = dr["ModuleName"].ToString();
                    m.Price = Convert.ToDecimal(dr["Price"]);
                    m.Yearly = Convert.ToDecimal(dr["Yearly"]);
                }
            }
            return m;
        }

        public Coupon GetCoupon(string code)
        {
            Coupon c = null;

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT * FROM TblCoupon 
                         WHERE CouponName=@code AND IsDeleted=0 AND IsExpired=0";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@code", code);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    c = new Coupon
                    {
                        CouponID = Convert.ToInt32(dr["CouponID"]),
                        CouponName = dr["CouponName"].ToString(),
                        Discount = Convert.ToDecimal(dr["Discount"])
                    };
                }
            }
            return c;
        }


        

        public void InsertTopup(Topup t)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"INSERT INTO TblTopup
(TopupDate, CustomerID, ModuleID, TopupType, ExpiredDate, OrderID, TransactionID, CreateDate, IPAddress)
VALUES
(@TopupDate,@CustomerID,@ModuleID,@TopupType,@ExpiredDate,@OrderID,@TransactionID,@CreateDate,@IPAddress)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@TopupDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@CustomerID", t.CustomerID);
                cmd.Parameters.AddWithValue("@ModuleID", t.ModuleID);
                cmd.Parameters.AddWithValue("@TopupType", t.TopupType);
                cmd.Parameters.AddWithValue("@ExpiredDate", t.ExpiredDate);
                cmd.Parameters.AddWithValue("@OrderID", t.OrderID ?? "");
                cmd.Parameters.AddWithValue("@TransactionID", t.TransactionID ?? "");
                cmd.Parameters.AddWithValue("@CreateDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@IPAddress", t.IPAddress ?? "");

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }


    }


}

