using System;
using System.Collections.Generic;
using Microsoft.Reporting.WebForms;
using PruebaTecnica.Logic;
using PruebaTecnica.Entities;

public partial class Reporte : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["AuthToken"] == null)
        {
            Response.Redirect("Default.aspx");
        }

        if (!IsPostBack)
        {
            LoadReport();
        }
    }

    private void LoadReport()
    {
        string filtro = Request.QueryString["filtro"];
        
        ClienteLogic logica = new ClienteLogic();
        List<Cliente> data = logica.GetClientes(filtro);

        ReportViewer1.ProcessingMode = ProcessingMode.Local;
        ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/ReporteClientes.rdlc");

        ReportDataSource rds = new ReportDataSource("dsClientes", data);
        ReportViewer1.LocalReport.DataSources.Clear();
        ReportViewer1.LocalReport.DataSources.Add(rds);
        ReportViewer1.LocalReport.Refresh();
    }
}
