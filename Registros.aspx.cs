using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;
using PruebaTecnica.Logic;
using PruebaTecnica.Entities;

public partial class Registros : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["AuthToken"] == null)
        {
            Response.Redirect("Default.aspx");
        }
    }

    [WebMethod]
    public static List<EstadoCivil> GetEstadosCiviles()
    {
        return new ClienteLogic().GetEstadosCiviles();
    }

    [WebMethod]
    public static DashboardStats GetDashboardStats()
    {
        return new ClienteLogic().GetStats();
    }

    [WebMethod]
    public static List<Cliente> GetClientes(string filtro)
    {
        return new ClienteLogic().GetClientes(filtro);
    }

    [WebMethod]
    public static Cliente GetCliente(int id)
    {
        return new ClienteLogic().GetCliente(id);
    }

    [WebMethod]
    public static bool SaveCliente(int id, string cedula, string nombre, string genero, string fecha_nac, int id_estado_civil)
    {
        try
        {
            Cliente c = new Cliente
            {
                id_clie = id,
                cedula = cedula,
                nombre = nombre,
                genero = genero,
                fecha_nac = DateTime.ParseExact(fecha_nac, "dd/MM/yyyy", null),
                id_estado_civil = id_estado_civil
            };

            new ClienteLogic().SaveCliente(c);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    [WebMethod]
    public static bool DeleteCliente(int id)
    {
        try
        {
            new ClienteLogic().DeleteCliente(id);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
