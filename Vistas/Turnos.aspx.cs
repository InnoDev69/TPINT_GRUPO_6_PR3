using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace Vistas
{
    public partial class Turnos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEspecialidades();
                CargarMedicos(0);
                MostrarCantidadRegistros();
                CargarGrilla();
            }
        }

        protected void ddlEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            int.TryParse(ddlEspecialidad.SelectedValue, out int idEspecialidad);
            CargarMedicos(idEspecialidad);
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            pnlAviso.Visible = false;

            if (DateTime.TryParse(txtDesde.Text, out DateTime fechaDesde)
                && DateTime.TryParse(txtHasta.Text, out DateTime fechaHasta)
                && fechaDesde.Date > fechaHasta.Date)
            {
                pnlAviso.CssClass = "aviso aviso-error";
                lblAviso.Text = "La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.";
                pnlAviso.Visible = true;
                return;
            }

            gvTurnos.PageIndex = 0;
            CargarGrilla();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            ddlEspecialidad.SelectedIndex = 0;
            CargarMedicos(0);
            ddlEstado.SelectedIndex = 0;
            txtDesde.Text = string.Empty;
            txtHasta.Text = string.Empty;
            gvTurnos.PageIndex = 0;
            CargarGrilla();
        }

        protected void gvTurnos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTurnos.PageIndex = e.NewPageIndex;
            CargarGrilla();
        }

        protected string ObtenerClaseBadge(string estado)
        {
            switch (estado)
            {
                case "Presente": return "badge-presente";
                case "Ausente": return "badge-ausente";
                default: return "badge-pendiente";
            }
        }

        private void CargarEspecialidades()
        {
            EspecialidadNegocio negocio = new EspecialidadNegocio();

            ddlEspecialidad.DataSource = negocio.Listar();
            ddlEspecialidad.DataTextField = "Descripcion";
            ddlEspecialidad.DataValueField = "IdEspecialidad";
            ddlEspecialidad.DataBind();
        }

        private void CargarMedicos(int idEspecialidad)
        {
            MedicoNegocio negocio = new MedicoNegocio();
            List<MedicoListado> medicos = negocio.Listar(string.Empty, idEspecialidad, 0);

            ddlMedico.Items.Clear();
            ddlMedico.Items.Add(new ListItem("Todos", ""));

            foreach (MedicoListado medico in medicos)
            {
                ddlMedico.Items.Add(new ListItem(medico.Medico + " (" + medico.Legajo + ")", medico.Legajo));
            }
        }

        private void MostrarCantidadRegistros()
        {
            TurnoNegocio negocio = new TurnoNegocio();
            lblRegistros.Text = negocio.ObtenerCantidadTurnos().ToString() + " turnos registrados";
        }

        private void CargarGrilla()
        {
            byte.TryParse(ddlEstado.SelectedValue, out byte idEstadoTurno);
            int.TryParse(ddlEspecialidad.SelectedValue, out int idEspecialidad);

            DateTime? desde = null;
            DateTime? hasta = null;

            if (DateTime.TryParse(txtDesde.Text, out DateTime fechaDesde))
            {
                desde = fechaDesde;
            }

            if (DateTime.TryParse(txtHasta.Text, out DateTime fechaHasta))
            {
                hasta = fechaHasta;
            }

            TurnoNegocio negocio = new TurnoNegocio();
            List<Turno> lista = negocio.Listar(txtBuscar.Text, idEspecialidad, ddlMedico.SelectedValue, idEstadoTurno, desde, hasta);

            gvTurnos.DataSource = lista;
            gvTurnos.DataBind();

            lblResumen.Text = "Mostrando " + lista.Count + " de " + lista.Count + " registros";
        }

        protected void gvTurnos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Eliminar")
            {
                int idTurno = Convert.ToInt32(e.CommandArgument);

                TurnoNegocio negocio = new TurnoNegocio();
                Turno turno = negocio.ObtenerPorId(idTurno);

                if (turno == null)
                {
                    return;
                }

                if (turno.IdEstadoTurno != 1)
                {
                    pnlAviso.CssClass = "aviso aviso-error";
                    lblAviso.Text = "Solo se pueden cancelar turnos pendientes.";
                    pnlAviso.Visible = true;
                    return;
                }

                hfIdTurnoBaja.Value = idTurno.ToString();
                lblPacienteBaja.Text = turno.Paciente;
                lblFechaHoraBaja.Text = turno.Fecha.ToString("dd/MM/yyyy") + " a las " + turno.Hora.ToString(@"hh\:mm");
                pnlConfirmarBaja.Visible = true;
            }
        }

        private void CerrarModalBaja()
        {
            hfIdTurnoBaja.Value = string.Empty;
            lblPacienteBaja.Text = string.Empty;
            lblFechaHoraBaja.Text = string.Empty;
            pnlConfirmarBaja.Visible = false;
        }

        protected void btnCancelarBaja_Click(object sender, EventArgs e)
        {
            CerrarModalBaja();
        }

        protected void btnConfirmarBaja_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfIdTurnoBaja.Value, out int idTurno))
            {
                pnlConfirmarBaja.Visible = false;
                return;
            }

            try
            {
                TurnoNegocio negocio = new TurnoNegocio();
                bool cancelado = negocio.DarDeBaja(idTurno);

                pnlConfirmarBaja.Visible = false;

                if (cancelado)
                {
                    pnlAviso.CssClass = "aviso aviso-ok";
                    lblAviso.Text = "El turno se canceló correctamente y el horario quedó disponible.";
                }
                else
                {
                    pnlAviso.CssClass = "aviso aviso-error";
                    lblAviso.Text = "No se pudo cancelar el turno. Solo se pueden cancelar turnos pendientes.";
                }

                pnlAviso.Visible = true;

                MostrarCantidadRegistros();
                gvTurnos.PageIndex = 0;
                CargarGrilla();
            }
            catch (Exception)
            {
                pnlConfirmarBaja.Visible = false;
                pnlAviso.CssClass = "aviso aviso-error";
                lblAviso.Text = "No se pudo cancelar el turno.";
                pnlAviso.Visible = true;
            }
        }
    }
}