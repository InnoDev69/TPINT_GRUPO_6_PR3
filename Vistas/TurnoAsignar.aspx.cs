using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace Vistas
{
    public partial class TurnoAsignar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEspecialidades();
                CargarMedicos(0);
                CargarPacientes();
                txtFecha.Text = DateTime.Today.ToString("yyyy-MM-dd");
                ActualizarHorariosYAgenda();
            }
        }

        protected void ddlEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            int.TryParse(ddlEspecialidad.SelectedValue, out int idEspecialidad);
            CargarMedicos(idEspecialidad);
            ActualizarHorariosYAgenda();
        }

        protected void ddlMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarHorariosYAgenda();
        }

        protected void txtFecha_TextChanged(object sender, EventArgs e)
        {
            ActualizarHorariosYAgenda();
        }

        protected string ObtenerClaseBadge(string estado)
        {
            switch (estado)
            {
                case "Presente": return "badge-presente";
                case "Ausente": return "badge-ausente";
                case "Libre": return "badge-neutro";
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
            ddlMedico.Items.Clear();

            if (idEspecialidad <= 0)
            {
                ddlMedico.Items.Add(new ListItem("Seleccione una especialidad primero", ""));
                return;
            }

            MedicoNegocio negocio = new MedicoNegocio();
            List<MedicoListado> medicos = negocio.Listar(string.Empty, idEspecialidad, 0);

            if (medicos.Count == 0)
            {
                ddlMedico.Items.Add(new ListItem("No hay médicos para esa especialidad", ""));
                return;
            }

            ddlMedico.Items.Add(new ListItem("Seleccione un médico", ""));

            foreach (MedicoListado medico in medicos)
            {
                ddlMedico.Items.Add(new ListItem(medico.Medico + " (" + medico.Legajo + ")", medico.Legajo));
            }
        }

        private void CargarPacientes()
        {
            PacienteNegocio negocio = new PacienteNegocio();
            List<PacienteListado> pacientes = negocio.Listar(string.Empty, 0, 0, null);

            ddlPaciente.Items.Clear();
            ddlPaciente.Items.Add(new ListItem("Seleccione un paciente", ""));

            foreach (PacienteListado paciente in pacientes)
            {
                ddlPaciente.Items.Add(new ListItem(paciente.Paciente + " - DNI " + paciente.DNI, paciente.IdPaciente.ToString()));
            }
        }

        private void ActualizarHorariosYAgenda()
        {
            ddlHorario.Items.Clear();
            pnlInfoMedico.Visible = false;
            lblDiaAgenda.Text = string.Empty;
            rptAgenda.DataSource = null;
            rptAgenda.DataBind();

            string legajo = ddlMedico.SelectedValue;

            if (string.IsNullOrWhiteSpace(legajo) || !DateTime.TryParse(txtFecha.Text, out DateTime fecha))
            {
                ddlHorario.Items.Add(new ListItem("Elija médico y fecha primero", ""));
                return;
            }

            TurnoNegocio negocio = new TurnoNegocio();
            List<FranjaHoraria> agenda = negocio.ObtenerAgendaDia(legajo, fecha);

            if (agenda.Count == 0)
            {
                ddlHorario.Items.Add(new ListItem("El médico no atiende ese día", ""));
                return;
            }

            foreach (FranjaHoraria franja in agenda)
            {
                if (franja.Disponible)
                {
                    string texto = franja.Hora.ToString(@"hh\:mm");
                    ddlHorario.Items.Add(new ListItem(texto, texto));
                }
            }

            if (ddlHorario.Items.Count == 0)
            {
                ddlHorario.Items.Add(new ListItem("Sin horarios libres ese día", ""));
            }

            rptAgenda.DataSource = agenda;
            rptAgenda.DataBind();

            string nombreDia = CultureInfo.GetCultureInfo("es-AR").DateTimeFormat.GetDayName(fecha.DayOfWeek);
            lblDiaAgenda.Text = nombreDia.Substring(0, 1).ToUpperInvariant() + nombreDia.Substring(1) + " " + fecha.ToString("dd/MM/yyyy");

            MostrarInfoMedico(legajo, fecha, nombreDia);
        }

        private void MostrarInfoMedico(string legajo, DateTime fecha, string nombreDia)
        {
            MedicoNegocio negocio = new MedicoNegocio();
            List<MedicoListado> resultado = negocio.Listar(legajo, 0, 0);

            if (resultado.Count == 0)
            {
                return;
            }

            MedicoListado medico = resultado[0];

            lblInfoMedico.Text = "El médico " + medico.Medico + " atiende los días " + medico.DiasAtencion.ToLower()
                + " de " + medico.Horario + ". La fecha seleccionada es " + nombreDia.ToLower() + " " + fecha.ToString("dd/MM/yyyy") + ".";
            pnlInfoMedico.Visible = true;
        }

        protected void ClearForm()
        {
            ddlEspecialidad.SelectedIndex = 0;

            ddlMedico.Items.Clear();
            ddlMedico.Items.Add(
                new ListItem("Seleccione una especialidad primero", "")
            );

            ddlPaciente.SelectedIndex = 0;

            txtFecha.Text = string.Empty;

            ddlHorario.Items.Clear();
            ddlHorario.Items.Add(
                new ListItem("Elija médico y fecha primero", "")
            );

            pnlInfoMedico.Visible = false;
            lblInfoMedico.Text = string.Empty;
            lblDiaAgenda.Text = string.Empty;

            rptAgenda.DataSource = null;
            rptAgenda.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            pnlAvisoOk.Visible = false;
            pnlAvisoError.Visible = false;

            if (!Page.IsValid)
            {
                return;
            }

            string legajo = ddlMedico.SelectedValue;
            DateTime.TryParse(txtFecha.Text, out DateTime fecha);
            TimeSpan horaSeleccionada = TimeSpan.Parse(ddlHorario.SelectedValue, CultureInfo.InvariantCulture);

            if (fecha.Date == DateTime.Today && horaSeleccionada < DateTime.Now.TimeOfDay)
            {
                lblAvisoError.Text = "No se puede asignar un horario que ya pasó para el día de hoy.";
                pnlAvisoError.Visible = true;
                ActualizarHorariosYAgenda();
                return;
            }

            TurnoNegocio negocio = new TurnoNegocio();
            List<FranjaHoraria> agenda = negocio.ObtenerAgendaDia(legajo, fecha);

            bool horarioDisponible = agenda.Exists(f => f.Disponible && f.Hora == horaSeleccionada);

            if (!horarioDisponible)
            {
                lblAvisoError.Text = "El horario seleccionado ya no está disponible para esa fecha.";
                pnlAvisoError.Visible = true;
                ActualizarHorariosYAgenda();
                return;
            }

            Turno turno = new Turno
            {
                Legajo = legajo,
                IdEspecialidad = Convert.ToInt32(ddlEspecialidad.SelectedValue),
                IdPaciente = Convert.ToInt32(ddlPaciente.SelectedValue),
                Fecha = fecha,
                Hora = horaSeleccionada
            };

            try
            {
                negocio.Alta(turno);
                pnlAvisoOk.Visible = true;
                ClearForm();
            }
            catch (ArgumentException ex)
            {
                lblAvisoError.Text = ex.Message;
                pnlAvisoError.Visible = true;
            }
            catch (Exception)
            {
                lblAvisoError.Text = "No se pudo guardar el turno. Intente nuevamente.";
                pnlAvisoError.Visible = true;
            }

            ActualizarHorariosYAgenda();
        }
    }
}