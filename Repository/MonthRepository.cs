using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    
        public class MonthRepository : IMonthRepository
    {
            private readonly string _conn;

            public MonthRepository(IConfiguration configuration)
            {
                _conn = configuration.GetConnectionString("CRMDatabase");
            }

            // GET ALL
            public List<Month> GetAll()
            {
                List<Month> list = new List<Month>();

                using (SqlConnection con = new SqlConnection(_conn))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM tblMonth WHERE IsDeleted = 0", con);
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add(new Month
                        {
                            MonthID = Convert.ToInt32(dr["MonthID"]),
                            MonName = dr["MonName"].ToString(),
                            MonthNumber = Convert.ToInt32(dr["MonthNumber"]),
                            IsDeleted = Convert.ToBoolean(dr["IsDeleted"])
                        });
                    }
                }
                return list;
            }

            // INSERT / UPDATE
            public void Save(Month m)
            {
                using (SqlConnection con = new SqlConnection(_conn))
                {
                    SqlCommand cmd;

                    if (m.MonthID == 0)
                    {
                        cmd = new SqlCommand("INSERT INTO tblMonth (MonName, MonthNumber, IsDeleted) VALUES (@MonName, @MonthNumber, 0)", con);
                    }
                    else
                    {
                        cmd = new SqlCommand("UPDATE tblMonth SET MonName=@MonName, MonthNumber=@MonthNumber WHERE MonthID=@MonthID", con);
                        cmd.Parameters.AddWithValue("@MonthID", m.MonthID);
                    }

                    cmd.Parameters.AddWithValue("@MonName", m.MonName);
                    cmd.Parameters.AddWithValue("@MonthNumber", m.MonthNumber);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // GET BY ID
            public Month GetById(int id)
            {
                Month m = new Month();

                using (SqlConnection con = new SqlConnection(_conn))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM tblMonth WHERE MonthID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        m.MonthID = Convert.ToInt32(dr["MonthID"]);
                        m.MonName = dr["MonName"].ToString();
                        m.MonthNumber = Convert.ToInt32(dr["MonthNumber"]);
                    }
                }
                return m;
            }

            // DELETE (SOFT DELETE)
            public void Delete(int id)
            {
                using (SqlConnection con = new SqlConnection(_conn))
                {
                    SqlCommand cmd = new SqlCommand("UPDATE tblMonth SET IsDeleted = 1 WHERE MonthID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
