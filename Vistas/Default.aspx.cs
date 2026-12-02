using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace Vistas
{
    public partial class Default : Page
    {
        private const int TurnosPorPagina = 5;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["PaginaTurnos"] = 0;
                CargarDashboard();
            }
        }

        protected void Paginacion_Command(object sender, CommandEventArgs e)
        {
            int pagina;
            int.TryParse(Convert.ToString(ViewState["PaginaTurnos"]), out pagina);

            int movimiento;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out movimiento))
            {
                return;
            }

            ViewState["PaginaTurnos"] = Math.Max(0, pagina + movimiento);
            CargarTurnosHoy();
        }

        protected string ObtenerClaseBadge(string estado)
        {
            switch (estado)
            {
                case "Presente":
                    return "badge-presente";
                case "Ausente":
                    return "badge-ausente";
                default:
                    return "badge-pendiente";
            }
        }

        private void CargarDashboard()
        {
            CargarKpis();
            CargarTurnosHoy();
            CargarResumenEspecialidades();
        }

        private void CargarKpis()
        {
            int pacientesActivos = new PacienteNegocio().getCantidadRegistros();
            int medicosActivos = new MedicoNegocio().ObtenerCantidadRegistros();
            List<InformeEspecialidad> especialidades = ObtenerResumenMensual();
            InformeAsistencia asistencia = ObtenerAsistenciaMensual();

            lblPacientesActivos.Text = pacientesActivos.ToString();
            lblPacientesDetalle.Text = "Total de pacientes activos";
            lblMedicosActivos.Text = medicosActivos.ToString();
            lblMedicosDetalle.Text = especialidades.Count + " especialidades con datos";
            lblAsistenciaMes.Text = asistencia.PorcentajePresentes.ToString("0.##") + "%";
            lblAsistenciaDetalle.Text = asistencia.CantidadPresentes + " presentes de "
                + (asistencia.CantidadPresentes + asistencia.CantidadAusentes) + " turnos cerrados";
        }

        private void CargarTurnosHoy()
        {
            DateTime hoy = DateTime.Today;
            lblFechaTurnos.Text = hoy.ToString("dddd dd/MM/yyyy");

            List<Turno> turnos = new TurnoNegocio().Listar(
                string.Empty, 0, string.Empty, 0, hoy, hoy);

            lblTurnosHoy.Text = turnos.Count.ToString();
            lblTurnosDetalle.Text = turnos.Count(t => t.EstadoTurno == "Pendiente")
                + " pendientes de atención";

            int pagina;
            int.TryParse(Convert.ToString(ViewState["PaginaTurnos"]), out pagina);
            int totalPaginas = Math.Max(1, (int)Math.Ceiling((double)turnos.Count / TurnosPorPagina));
            pagina = Math.Min(Math.Max(0, pagina), totalPaginas - 1);
            ViewState["PaginaTurnos"] = pagina;

            List<Turno> paginaActual = turnos
                .Skip(pagina * TurnosPorPagina)
                .Take(TurnosPorPagina)
                .ToList();

            rptTurnos.DataSource = paginaActual;
            rptTurnos.DataBind();

            int desde = turnos.Count == 0 ? 0 : pagina * TurnosPorPagina + 1;
            int hasta = Math.Min((pagina + 1) * TurnosPorPagina, turnos.Count);
            lblResumenTurnos.Text = "Mostrando " + desde + "-" + hasta + " de " + turnos.Count + " turnos";
            lblPaginaActual.Text = (pagina + 1) + " de " + totalPaginas;
            btnPaginaAnterior.Enabled = pagina > 0;
            btnPaginaSiguiente.Enabled = pagina < totalPaginas - 1;
        }

        private void CargarResumenEspecialidades()
        {
            rptEspecialidades.DataSource = ObtenerResumenMensual();
            rptEspecialidades.DataBind();
        }

        private List<InformeEspecialidad> ObtenerResumenMensual()
        {
            DateTime desde = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime hasta = desde.AddMonths(1).AddDays(-1);
            return new TurnoNegocio().ObtenerInformePorEspecialidad(desde, hasta, 0);
        }

        private InformeAsistencia ObtenerAsistenciaMensual()
        {
            DateTime desde = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime hasta = desde.AddMonths(1).AddDays(-1);
            return new TurnoNegocio().ObtenerInformeAsistencia(desde, hasta, 0);
        }
    }
}
