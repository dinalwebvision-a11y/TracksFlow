using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;
using static WEBIXAProduct.Repository.BirthdayRepository;

namespace WEBIXAProduct.Repository
{
    public class BirthdayRepository : IBirthdayRepository
    {
            private readonly string _con;

            public BirthdayRepository(IConfiguration configuration)
            {
                _con = configuration.GetConnectionString("CRMDatabase");
            }

            // 🎉 Party Birthdays
            public List<PartyBirthday> GetTodayPartyBirthdays(int customerId)
            {
                List<PartyBirthday> list = new List<PartyBirthday>();

                using (SqlConnection con = new SqlConnection(_con))
                {
                    string query = @"
                SELECT PartyName, CompanyName, MobileNumber, DOB, OfficeAddress
                FROM tblSalesParty
                WHERE CustomerID = @CustomerID
                AND DAY(DOB) = DAY(GETDATE())
                AND MONTH(DOB) = MONTH(GETDATE())";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        list.Add(new PartyBirthday
                        {
                            PartyName = dr["PartyName"].ToString(),
                            CompanyName = dr["CompanyName"].ToString(),
                            MobileNo = dr["MobileNumber"].ToString(),
                            DOB = Convert.ToDateTime(dr["DOB"]),
                            OfficeAddress = dr["OfficeAddress"].ToString()
                        });
                    }
                }

                return list;
            }

            // 🎉 Team Birthdays
            public List<TeamBirthday> GetTodayTeamBirthdays(int customerId)
            {
                List<TeamBirthday> list = new List<TeamBirthday>();

                using (SqlConnection con = new SqlConnection(_con))
                {
                    string query = @"
                SELECT Name, MobileNumber, DOB, HomeAddress
                FROM tblSalesTeam
                WHERE CustomerID = @CustomerID
                AND DAY(DOB) = DAY(GETDATE())
                AND MONTH(DOB) = MONTH(GETDATE())";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        list.Add(new TeamBirthday
                        {
                            UserName = dr["Name"].ToString(),
                            MobileNo = dr["MobileNumber"].ToString(),
                            DOB = Convert.ToDateTime(dr["DOB"]),
                            Address = dr["HomeAddress"].ToString()
                        });
                    }
                }

                return list;
            }
        }


    }

