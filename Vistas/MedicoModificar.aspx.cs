using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class MedicoModificar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            string legajo = Request.QueryString["legajo"];

            if (string.IsNullOrWhiteSpace(legajo))
            {
                Bloquear("No se recibió el legajo del médico.");
                return;
            }

            CargarEspecialidades();
            CargarProvincias();
            CargarDias();
            CargarMedico(legajo.Trim());
        }

        private void CargarEspecialidades()
        {
            EspecialidadNegocio negocio = new EspecialidadNegocio();

            ddlEspecialidad.DataSource = negocio.Listar();
            ddlEspecialidad.DataTextField = "Descripcion";
            ddlEspecialidad.DataValueField = "IdEspecialidad";
            ddlEspecialidad.DataBind();
        }

        private void CargarProvincias()
        {
            ProvinciaNegocio negocio = new ProvinciaNegocio();

            ddlProvincia.DataSource = negocio.Listar();
            ddlProvincia.DataTextField = "NombreProvincia";
            ddlProvincia.DataValueField = "IdProvincia";
            ddlProvincia.DataBind();
        }

        private void CargarDias()
        {
            DiaAtencionNegocio negocio = new DiaAtencionNegocio();

            cblDias.DataSource = negocio.Listar();
            cblDias.DataTextField = "NombreDia";
            cblDias.DataValueField = "IdDia";
            cblDias.DataBind();
        }

        private void CargarLocalidades(int idProvincia)
        {
            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Add(new ListItem("Seleccione...", "0"));

            LocalidadNegocio negocio = new LocalidadNegocio();

            foreach (Localidad loc in negocio.ObtenerPorProvincia(idProvincia))
            {
                ddlLocalidad.Items.Add(new ListItem(loc.NombreLocalidad, loc.IdLocalidad.ToString()));
            }
        }

        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            int.TryParse(ddlProvincia.SelectedValue, out int idProvincia);
            CargarLocalidades(idProvincia);
        }

        private void Seleccionar(DropDownList ddl, string valor)
        {
            ListItem item = ddl.Items.FindByValue(valor);

            if (item != null)
            {
                ddl.ClearSelection();
                item.Selected = true;
            }
        }

        private void Bloquear(string mensaje)
        {
            lblError.Text = mensaje;
            lblError.Visible = true;
            pnlFormulario.Visible = false;
        }

        private void CargarMedico(string legajo)
        {
            MedicoNegocio negocio = new MedicoNegocio();
            MedicoEdicion m = negocio.ObtenerPorLegajo(legajo);

            if (m == null)
            {
                Bloquear("No se encontró un médico activo con el legajo indicado.");
                return;
            }

            txtLegajo.Text = m.Legajo;
            txtDni.Text = m.DNI;
            txtNombre.Text = m.Nombre;
            txtApellido.Text = m.Apellido;
            Seleccionar(ddlSexo, m.Sexo.ToString());
            Seleccionar(ddlNacionalidad, m.Nacionalidad);
            txtFechaNacimiento.Text = m.FechaNacimiento.ToString("yyyy-MM-dd");
            Seleccionar(ddlEspecialidad, m.IdEspecialidad.ToString());

            Seleccionar(ddlProvincia, m.IdProvincia.ToString());
            CargarLocalidades(m.IdProvincia);
            Seleccionar(ddlLocalidad, m.IdLocalidad.ToString());

            txtDireccion.Text = m.Direccion;
            txtTelefono.Text = m.Telefono;
            txtEmail.Text = m.Email;
            txtUsuario.Text = m.NombreUsuario;

            List<MedicoHorarioItem> horarios = negocio.ObtenerHorarios(legajo);

            foreach (ListItem dia in cblDias.Items)
            {
                dia.Selected = horarios.Any(h => h.IdDia.ToString() == dia.Value);
            }

            var franjas = horarios
                .Select(h => new { h.HoraDesde, h.HoraHasta })
                .Distinct()
                .OrderBy(f => f.HoraDesde)
                .ToList();

            if (franjas.Count > 0)
            {
                txtHoraDesde.Text = franjas[0].HoraDesde.ToString(@"hh\:mm");
                txtHoraHasta.Text = franjas[0].HoraHasta.ToString(@"hh\:mm");
            }

            if (franjas.Count > 1)
            {
                txtHoraDesdeTarde.Text = franjas[1].HoraDesde.ToString(@"hh\:mm");
                txtHoraHastaTarde.Text = franjas[1].HoraHasta.ToString(@"hh\:mm");
            }
            else
            {
                txtHoraDesdeTarde.Text = string.Empty;
                txtHoraHastaTarde.Text = string.Empty;
            }
        }

        private TimeSpan? LeerHora(TextBox txt, string nombre, bool obligatoria)
        {
            string texto = txt.Text.Trim();

            if (string.IsNullOrEmpty(texto))
            {
                if (obligatoria)
                {
                    throw new ArgumentException("Ingrese " + nombre + ".");
                }

                return null;
            }

            if (!TimeSpan.TryParse(texto, out TimeSpan hora))
            {
                throw new ArgumentException("La hora ingresada en " + nombre + " no es válida.");
            }

            return hora;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            pnlOk.Visible = false;

            try
            {
                char sexo = string.IsNullOrEmpty(ddlSexo.SelectedValue) ? '\0' : ddlSexo.SelectedValue[0];
                DateTime.TryParse(txtFechaNacimiento.Text, out DateTime fechaNacimiento);
                int.TryParse(ddlLocalidad.SelectedValue, out int idLocalidad);
                int.TryParse(ddlEspecialidad.SelectedValue, out int idEspecialidad);

                Persona persona = new Persona
                {
                    DNI = txtDni.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Sexo = sexo,
                    Nacionalidad = ddlNacionalidad.SelectedValue,
                    FechaNacimiento = fechaNacimiento,
                    Direccion = txtDireccion.Text.Trim(),
                    IdLocalidad = idLocalidad,
                    Email = txtEmail.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim()
                };

                Medico medico = new Medico
                {
                    Legajo = txtLegajo.Text.Trim(),
                    IdEspecialidad = idEspecialidad
                };

                Usuarios usuario = new Usuarios
                {
                    NombreUsuario = txtUsuario.Text.Trim(),
                    Clave = txtClave.Text
                };

                List<int> dias = cblDias.Items.Cast<ListItem>()
                    .Where(i => i.Selected)
                    .Select(i => int.Parse(i.Value))
                    .ToList();

                TimeSpan horaDesde = LeerHora(txtHoraDesde, "la hora desde (mañana)", true).Value;
                TimeSpan horaHasta = LeerHora(txtHoraHasta, "la hora hasta (mañana)", true).Value;
                TimeSpan? horaDesdeTarde = LeerHora(txtHoraDesdeTarde, "la hora desde (tarde)", false);
                TimeSpan? horaHastaTarde = LeerHora(txtHoraHastaTarde, "la hora hasta (tarde)", false);

                new MedicoNegocio().Modificar(persona, medico, usuario, txtRepetirClave.Text,
                    dias, horaDesde, horaHasta, horaDesdeTarde, horaHastaTarde);

                pnlOk.Visible = true;
            }
            catch (ArgumentException ex)
            {
                lblError.Text = ex.Message;
                lblError.Visible = true;
            }
            catch (Exception)
            {
                lblError.Text = "No se pudo modificar el médico. Intente nuevamente.";
                lblError.Visible = true;
            }
        }
    }
}