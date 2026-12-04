using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace Vistas
{
    public partial class MisTurnos : System.Web.UI.Page
    {
        private const int TamanoPagina = 6;

        private readonly TurnoNegocio turnoNegocio = new TurnoNegocio();
        private readonly MedicoNegocio medicoNegocio = new MedicoNegocio();

        private int PaginaActual
        {
            get { return ViewState["PaginaActual"] is int p ? p : 1; }
            set { ViewState["PaginaActual"] = value; }
        }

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
                int idPersona = Session["IdPersona"] is int id ? id : Convert.ToInt32(Session["IdPersona"] ?? 0);
                LegajoMedico = medicoNegocio.ObtenerLegajoPorIdPersona(idPersona);

                string nombreMedico = Convert.ToString(Session["Nombre"] ?? "Médico");
                litMedicoCabecera.Text = string.IsNullOrWhiteSpace(LegajoMedico)
                    ? nombreMedico
                    : nombreMedico + " · Legajo " + LegajoMedico;

                PaginaActual = 1;
                CargarTurnos();
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            PaginaActual = 1;
            CargarTurnos();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscarPaciente.Text = string.Empty;
            ddlEstado.SelectedValue = "0";
            txtDesde.Text = string.Empty;
            txtHasta.Text = string.Empty;
            PaginaActual = 1;
            CargarTurnos();
        }

        protected void btnAnterior_Click(object sender, EventArgs e)
        {
            if (PaginaActual > 1)
            {
                PaginaActual--;
                CargarTurnos();
            }
        }

        protected void btnSiguiente_Click(object sender, EventArgs e)
        {
            PaginaActual++;
            CargarTurnos();
        }

        protected string ObtenerClaseBadge(int idEstadoTurno)
        {
            switch (idEstadoTurno)
            {
                case 2: return "badge badge-presente";
                case 3: return "badge badge-ausente";
                default: return "badge badge-pendiente";
            }
        }

        private void CargarTurnos()
        {
            if (string.IsNullOrWhiteSpace(LegajoMedico))
            {
                litTotalTurnos.Text = "0";
                litPendientes.Text = "0";
                litPresentes.Text = "0";
                litAusentes.Text = "0";
                rptTurnos.DataSource = null;
                rptTurnos.DataBind();
                pnlSinTurnos.Visible = true;
                litInfoPaginador.Text = "Sin legajo de médico asociado.";
                btnAnterior.Enabled = false;
                btnSiguiente.Enabled = false;
                return;
            }
            string texto = txtBuscarPaciente.Text.Trim();
            byte idEstado = byte.TryParse(ddlEstado.SelectedValue, out byte est) ? est : (byte)0;
            DateTime? desde = DateTime.TryParse(txtDesde.Text, out DateTime d) ? d.Date : (DateTime?)null;
            DateTime? hasta = DateTime.TryParse(txtHasta.Text, out DateTime h) ? h.Date : (DateTime?)null;

            List<Turno> todosFiltrados = turnoNegocio.Listar(texto, 0, LegajoMedico, idEstado, desde, hasta);
            List<Turno> historicoMedico = turnoNegocio.Listar(null, 0, LegajoMedico, 0, null, null);

            litTotalTurnos.Text = historicoMedico.Count.ToString();
            litPendientes.Text = historicoMedico.Count(t => t.IdEstadoTurno == 1).ToString();
            litPresentes.Text = historicoMedico.Count(t => t.IdEstadoTurno == 2).ToString();
            litAusentes.Text = historicoMedico.Count(t => t.IdEstadoTurno == 3).ToString();

            int totalRegistros = todosFiltrados.Count;
            int totalPaginas = totalRegistros == 0 ? 1 : (int)Math.Ceiling((double)totalRegistros / TamanoPagina);

            if (PaginaActual > totalPaginas)
            {
                PaginaActual = totalPaginas;
            }
            List<Turno> pagina = todosFiltrados
                .Skip((PaginaActual - 1) * TamanoPagina)
                .Take(TamanoPagina)
                .ToList();
            rptTurnos.DataSource = pagina;
            rptTurnos.DataBind();
            pnlSinTurnos.Visible = pagina.Count == 0;
            if (totalRegistros == 0)
            {
                litInfoPaginador.Text = "Mostrando 0 de 0 registros";
            }
            else
            {
                int desdeIdx = ((PaginaActual - 1) * TamanoPagina) + 1;
                int hastaIdx = desdeIdx + pagina.Count - 1;
                litInfoPaginador.Text = $"Mostrando {desdeIdx} a {hastaIdx} de {totalRegistros} registros";
            }
            litPaginaActual.Text = $"<span class=\"actual\">{PaginaActual}</span> / {totalPaginas}";
            btnAnterior.Enabled = PaginaActual > 1;
            btnSiguiente.Enabled = PaginaActual < totalPaginas;
        }
        protected void rptTurnos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "SeleccionarTurno")
            {
                return;
            }

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out int idTurno) || idTurno <= 0)
            {
                return;
            }

            Turno turno = turnoNegocio.ObtenerPorId(idTurno);
            if (turno == null || !string.Equals(turno.Legajo, LegajoMedico, StringComparison.OrdinalIgnoreCase))
            {
                MostrarErrorAtencion("No se pudo cargar el turno seleccionado.");
                return;
            }
            
            if (turno.Fecha.Date > DateTime.Today)
            {
                LimpiarFormularioAtencion();
                MostrarErrorAtencion("No se puede registrar la asistencia de un turno futuro.");
                return;
            }

            hfIdTurnoSeleccionado.Value = turno.IdTurno.ToString();
            litTurnoSeleccionado.Text = $"Turno del {turno.Fecha:dd/MM/yyyy} a las {turno.Hora:hh\\:mm} - {turno.Paciente} ({turno.DNI})";
            ddlResultado.SelectedValue = (turno.IdEstadoTurno == 2 || turno.IdEstadoTurno == 3)
                ? turno.IdEstadoTurno.ToString()
                : "2";
            txtObservacion.Text = turno.Observacion ?? string.Empty;
            pnlErrorAtencion.Visible = false;
        }

        protected void btnGuardarAtencion_Click(object sender, EventArgs e)
        {
            pnlErrorAtencion.Visible = false;

            if (!int.TryParse(hfIdTurnoSeleccionado.Value, out int idTurno) || idTurno <= 0)
            {
                MostrarErrorAtencion("Primero seleccioná un turno de la grilla haciendo clic en 'Registrar atención'.");
                return;
            }

            int idEstadoTurno = int.TryParse(ddlResultado.SelectedValue, out int est) ? est : 0;
            string observacion = txtObservacion.Text;

            try
            {
                bool ok = turnoNegocio.RegistrarAsistencia(idTurno, LegajoMedico, idEstadoTurno, observacion);
                if (!ok)
                {
                    MostrarErrorAtencion("No se pudo registrar la atención del turno.");
                    return;
                }

                Response.Redirect("~/MisTurnos.aspx?ok=1#registrar-atencion", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (ArgumentException ex)
            {
                MostrarErrorAtencion(ex.Message);
            }
        }

        protected void btnCancelarAtencion_Click(object sender, EventArgs e)
        {
            LimpiarFormularioAtencion();
        }

        private void LimpiarFormularioAtencion()
        {
            hfIdTurnoSeleccionado.Value = "0";
            litTurnoSeleccionado.Text = "Seleccione un turno de la grilla para registrar su atención.";
            ddlResultado.SelectedValue = "2";
            txtObservacion.Text = string.Empty;
            pnlErrorAtencion.Visible = false;
        }

        private void MostrarErrorAtencion(string mensaje)
        {
            litErrorAtencion.Text = mensaje;
            pnlErrorAtencion.Visible = true;
        }
    }
}