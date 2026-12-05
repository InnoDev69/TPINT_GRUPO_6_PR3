using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class MisPacientes : System.Web.UI.Page
    {
        private string LegajoMedico
        {
            get { return ViewState["LegajoMedico"] as string ?? string.Empty; }
            set { ViewState["LegajoMedico"] = value; }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Usuario"] == null)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                int.TryParse(Convert.ToString(Session["IdPersona"]), out int idPersona);
                LegajoMedico = new MedicoNegocio().ObtenerLegajoPorIdPersona(idPersona);

                MostrarCantidadRegistros();
                CargarGrilla();
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            gvMisPacientes.PageIndex = 0;
            CargarGrilla();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            ddlUltimoTurno.SelectedIndex = 0;
            gvMisPacientes.PageIndex = 0;
            CargarGrilla();
        }

        protected void gvMisPacientes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMisPacientes.PageIndex = e.NewPageIndex;
            CargarGrilla();
        }

        private void MostrarCantidadRegistros()
        {
            PacienteNegocio negocio = new PacienteNegocio();
            lblRegistros.Text = negocio.ObtenerCantidadPorMedico(LegajoMedico) + " pacientes";
        }

        private void CargarGrilla()
        {
            PacienteNegocio negocio = new PacienteNegocio();
            List<MisPacienteListado> lista = negocio.ListarPorMedico(
                LegajoMedico, txtBuscar.Text, ddlUltimoTurno.SelectedValue);

            gvMisPacientes.DataSource = lista;
            gvMisPacientes.DataBind();

            lblResumen.Text = "Mostrando " + lista.Count + " de " + lista.Count + " registros";
        }
    }
}