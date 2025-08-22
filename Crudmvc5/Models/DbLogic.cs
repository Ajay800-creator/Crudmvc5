using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;

namespace Crudmvc5.Models
{
    public class DbLogic
    {
        SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["constr"].ToString());

        SqlCommand cmd;

        public string query { get; set; }

        public bool AddEmp(EmpModel model)
        {

            query = "_insert";
            cmd = new SqlCommand(query, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("Name", model.Name);
            cmd.Parameters.AddWithValue("City", model.City);
            cmd.Parameters.AddWithValue("Age", model.Age);
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            int res = (int)cmd.ExecuteNonQuery();
            if (res >= 1)
            {
                return true;
            }

            return false;
        }
        public List<EmpModel> GetEmp()
        {
            List<EmpModel> list = new List<EmpModel>();
            query = "select * from Emp";
            cmd = new SqlCommand(query, con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(
                    new EmpModel
                    {
                        Id = Convert.ToInt32(dr["id"]),
                        Name = dr["name"].ToString(),
                        City = dr["City"].ToString(),
                        Age = Convert.ToInt32(dr["age"]),
                    }
                    );
            }



            return list;
        }
    }
    }