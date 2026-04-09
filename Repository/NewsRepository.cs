using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class NewsRepository : INewsRepository
    {
        private readonly string _con;
        public NewsRepository(IConfiguration config)
        {
            _con = config.GetConnectionString("CRMDatabase");
        }

        public List<News> GetAll()
        {
            var list = new List<News>();
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT * FROM tblNews WHERE IsDeleted = 0 ORDER BY NewsDate DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new News
                    {
                        NewsID = Convert.ToInt32(dr["NewsID"]),
                        Title = dr["Title"].ToString(),
                        Description = dr["Description"].ToString(),
                        NewsDate = Convert.ToDateTime(dr["NewsDate"])
                    });
                }
            }
            return list;
        }

        public News GetById(int id)
        {
            News news = null;
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "SELECT * FROM tblNews WHERE NewsID=@id AND IsDeleted=0";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    news = new News
                    {
                        NewsID = Convert.ToInt32(dr["NewsID"]),
                        Title = dr["Title"].ToString(),
                        Description = dr["Description"].ToString(),
                        NewsDate = Convert.ToDateTime(dr["NewsDate"])
                    };
                }
            }
            return news;
        }

        public void Add(News news)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "INSERT INTO tblNews (Title, Description, NewsDate) VALUES (@title,@desc,@date)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@title", news.Title);
                cmd.Parameters.AddWithValue("@desc", news.Description ?? "");
                cmd.Parameters.AddWithValue("@date", news.NewsDate);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(News news)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "UPDATE tblNews SET Title=@title, Description=@desc, NewsDate=@date WHERE NewsID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", news.NewsID);
                cmd.Parameters.AddWithValue("@title", news.Title);
                cmd.Parameters.AddWithValue("@desc", news.Description ?? "");
                cmd.Parameters.AddWithValue("@date", news.NewsDate);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = "UPDATE tblNews SET IsDeleted=1 WHERE NewsID=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

}
