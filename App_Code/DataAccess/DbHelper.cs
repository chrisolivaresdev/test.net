using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using PruebaTecnica.Entities;

namespace PruebaTecnica.DataAccess
{
    public class DbHelper
    {
        private string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["cnStr"].ConnectionString;
        }

        public bool Login(string user, string pwd)
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_Login", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@usuario", user);
                    cmd.Parameters.AddWithValue("@password", pwd);
                    
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null;
                }
            }
        }

        public List<EstadoCivil> GetEstadosCiviles()
        {
            List<EstadoCivil> list = new List<EstadoCivil>();
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetEstadoCivil", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new EstadoCivil
                            {
                                id_estado = Convert.ToInt32(dr["id_estado"]),
                                descripcion = dr["descripcion"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public List<Cliente> SelectClientes(string filtro)
        {
            List<Cliente> list = new List<Cliente>();
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_SEVECLIE_Mant", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "S");
                    cmd.Parameters.AddWithValue("@Filtro", string.IsNullOrEmpty(filtro) ? (object)DBNull.Value : filtro);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new Cliente
                            {
                                id_clie = Convert.ToInt32(dr["id_clie"]),
                                cedula = dr["cedula"].ToString(),
                                nombre = dr["nombre"].ToString(),
                                genero = dr["genero"].ToString(),
                                fecha_nac = Convert.ToDateTime(dr["fecha_nac"]),
                                id_estado_civil = Convert.ToInt32(dr["id_estado_civil"]),
                                estado_civil_desc = dr["estado_civil"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public Cliente SelectCliente(int id)
        {
            Cliente c = null;
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_SEVECLIE_Mant", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "1");
                    cmd.Parameters.AddWithValue("@id_clie", id);

                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            c = new Cliente
                            {
                                id_clie = Convert.ToInt32(dr["id_clie"]),
                                cedula = dr["cedula"].ToString(),
                                nombre = dr["nombre"].ToString(),
                                genero = dr["genero"].ToString(),
                                fecha_nac = Convert.ToDateTime(dr["fecha_nac"]),
                                id_estado_civil = Convert.ToInt32(dr["id_estado_civil"])
                            };
                        }
                    }
                }
            }
            return c;
        }

        public void InsertCliente(Cliente c)
        {
            ExecuteMant("I", c);
        }

        public void UpdateCliente(Cliente c)
        {
            ExecuteMant("U", c);
        }

        public void DeleteCliente(int id)
        {
            Cliente c = new Cliente { id_clie = id };
            ExecuteMant("D", c);
        }

        public DashboardStats GetDashboardStats()
        {
            DashboardStats stats = new DashboardStats();
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                string query = @"
                    SELECT 
                        ISNULL(COUNT(*), 0) as Total,
                        ISNULL(SUM(CASE WHEN genero = 'M' THEN 1 ELSE 0 END), 0) as Hombres,
                        ISNULL(SUM(CASE WHEN genero = 'F' THEN 1 ELSE 0 END), 0) as Mujeres
                    FROM SEVECLIE";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            stats.totalClientes = dr["Total"] != DBNull.Value ? Convert.ToInt32(dr["Total"]) : 0;
                            stats.totalHombres = dr["Hombres"] != DBNull.Value ? Convert.ToInt32(dr["Hombres"]) : 0;
                            stats.totalMujeres = dr["Mujeres"] != DBNull.Value ? Convert.ToInt32(dr["Mujeres"]) : 0;
                            
                            if (stats.totalClientes > 0)
                            {
                                stats.hombrePorcentaje = ((double)stats.totalHombres / stats.totalClientes * 100).ToString("F1") + "%";
                                stats.mujerPorcentaje = ((double)stats.totalMujeres / stats.totalClientes * 100).ToString("F1") + "%";
                            }
                            else
                            {
                                stats.hombrePorcentaje = "0%";
                                stats.mujerPorcentaje = "0%";
                            }
                        }
                    }
                }
            }
            return stats;
        }

        private void ExecuteMant(string action, Cliente c)
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand("SP_SEVECLIE_Mant", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", action);
                    
                    if (action == "I" || action == "U" || action == "D")
                    {
                        cmd.Parameters.AddWithValue("@id_clie", action == "I" ? (object)DBNull.Value : c.id_clie);
                    }
                    
                    if (action == "I" || action == "U")
                    {
                        cmd.Parameters.AddWithValue("@cedula", c.cedula);
                        cmd.Parameters.AddWithValue("@nombre", c.nombre);
                        cmd.Parameters.AddWithValue("@genero", c.genero);
                        cmd.Parameters.AddWithValue("@fecha_nac", c.fecha_nac);
                        cmd.Parameters.AddWithValue("@id_estado_civil", c.id_estado_civil);
                    }

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
