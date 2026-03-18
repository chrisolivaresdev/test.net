using System.Collections.Generic;
using PruebaTecnica.DataAccess;
using PruebaTecnica.Entities;

namespace PruebaTecnica.Logic
{
    public class SeguridaLogic
    {
        DbHelper db = new DbHelper();
        
        public bool ValidateCredentials(string user, string pwd)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pwd)) return false;
            return db.Login(user, pwd);
        }
    }

    public class ClienteLogic
    {
        DbHelper db = new DbHelper();

        public List<EstadoCivil> GetEstadosCiviles()
        {
            return db.GetEstadosCiviles();
        }

        public DashboardStats GetStats()
        {
            return db.GetDashboardStats();
        }

        public List<Cliente> GetClientes(string filtro)
        {
            return db.SelectClientes(filtro);
        }

        public Cliente GetCliente(int id)
        {
            return db.SelectCliente(id);
        }

        public void SaveCliente(Cliente c)
        {
            if (c.id_clie == 0)
            {
                db.InsertCliente(c);
            }
            else
            {
                db.UpdateCliente(c);
            }
        }

        public void DeleteCliente(int id)
        {
            db.DeleteCliente(id);
        }
    }
}
