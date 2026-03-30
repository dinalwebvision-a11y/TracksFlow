using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using System.Data;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _con;

        public CustomerRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }

        public bool Register(Customer model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"INSERT INTO TblCustomer
            (CustomerName, MobileNumber, EmailID, CompanyName, OfficeAddress, GSTNumber,
             DOB, HomeAddress, UserPassword, RegisterDate, IPAddress,StateID)
            VALUES
            (@CustomerName, @MobileNumber, @EmailID, @CompanyName, @OfficeAddress, @GSTNumber,
             @DOB, @HomeAddress, @UserPassword, GETDATE(), @IPAddress,@StateID)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                cmd.Parameters.AddWithValue("@MobileNumber", model.MobileNumber);
                cmd.Parameters.AddWithValue("@EmailID", model.EmailID ?? "");
                cmd.Parameters.AddWithValue("@CompanyName", model.CompanyName ?? "");
                cmd.Parameters.AddWithValue("@OfficeAddress", model.OfficeAddress ?? "");
                cmd.Parameters.AddWithValue("@GSTNumber", model.GSTNumber ?? "");
                cmd.Parameters.AddWithValue("@DOB", model.DOB ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@HomeAddress", model.HomeAddress ?? "");
                cmd.Parameters.AddWithValue("@UserPassword", model.UserPassword);
                cmd.Parameters.AddWithValue("@RegisterDate", model.RegisterDate);
                cmd.Parameters.AddWithValue("@IPAddress", model.IPAddress ?? "");
                cmd.Parameters.AddWithValue("@StateID", (object)model.StateID ?? DBNull.Value);


                con.Open();
                int result = cmd.ExecuteNonQuery();

                return result > 0;
            }
        }

        public List<SelectListItem> GetStates()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT StateID, StateName FROM tblState ORDER BY StateName";
                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Value = dr["StateID"].ToString(),
                        Text = dr["StateName"].ToString()
                    });
                }
            }

            return list;
        }

        public Customer Login(string mobile, string password)
        {
            Customer user = null;

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT * FROM TblCustomer
                             WHERE MobileNumber = @MobileNumber 
                             AND UserPassword = @UserPassword";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MobileNumber", mobile);
                cmd.Parameters.AddWithValue("@UserPassword", password);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    user = new Customer
                    {
                        CustomerID = Convert.ToInt32(dr["CustomerID"]),
                        CustomerName = dr["CustomerName"].ToString(),
                        MobileNumber = dr["MobileNumber"].ToString()
                    };
                }
            }

            return user;
        }

        public bool IsMobileExists(string mobile)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT COUNT(*) FROM TblCustomer WHERE MobileNumber = @MobileNumber";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@MobileNumber", mobile);

                con.Open();
                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }

    }

}
