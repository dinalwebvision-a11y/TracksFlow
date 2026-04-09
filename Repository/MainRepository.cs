using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class MainRepository : IMainRepository
    {
        private readonly string _con;

        public MainRepository(IConfiguration config)
        {
            _con = config.GetConnectionString("CRMDatabase");
        }
        public int GetTotalCustomers()
        {
            int total = 0;
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT COUNT(*) FROM tblCustomer ";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                total = Convert.ToInt32(cmd.ExecuteScalar());
            }
            return total;
        }

        public List<News> GetAllNews()
        {
            List<News> newsList = new List<News>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT Title FROM tblNews WHERE IsDeleted = 0 ORDER BY NewsID DESC"; // latest news first
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    newsList.Add(new News
                    {
                        Title = reader["Title"].ToString()
                    });
                }
            }

            return newsList;
        }

    }
}
