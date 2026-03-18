using System;

namespace PruebaTecnica.Entities
{
    public class Cliente
    {
        public int id_clie { get; set; }
        public string cedula { get; set; }
        public string nombre { get; set; }
        public string genero { get; set; }
        public DateTime fecha_nac { get; set; }
        public int id_estado_civil { get; set; }
        public string estado_civil_desc { get; set; }
    }

    public class EstadoCivil
    {
        public int id_estado { get; set; }
        public string descripcion { get; set; }
    }

    public class DashboardStats
    {
        public int totalClientes { get; set; }
        public int totalHombres { get; set; }
        public int totalMujeres { get; set; }
        public string hombrePorcentaje { get; set; }
        public string mujerPorcentaje { get; set; }
    }
}
