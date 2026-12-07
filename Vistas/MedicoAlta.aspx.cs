using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class MedicoAlta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEspecialidades();
                CargarProvincias();
                CargarDias();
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

        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarLocalidades();
        }

        private void ResetearLocalidades()
        {
            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Add(new ListItem("Seleccione...", "0"));
            ddlLocalidad.SelectedIndex = 0;
            ddlLocalidad.Enabled = false;
        }

        private void CargarLocalidades()
        {
            ResetearLocalidades();

            if (!int.TryParse(ddlProvincia.SelectedValue, out int idProvincia) || idProvincia <= 0)
            {
                return;
            }

            LocalidadNegocio negocio = new LocalidadNegocio();

            foreach (Localidad loc in negocio.ObtenerPorProvincia(idProvincia))
            {
                ddlLocalidad.Items.Add(new ListItem(loc.NombreLocalidad, loc.IdLocalidad.ToString()));
            }

            ddlLocalidad.Enabled = ddlLocalidad.Items.Count > 1;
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

            Page.Validate("medico");
            if (!Page.IsValid)
            {
                return;
            }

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

                bool reactivado = new MedicoNegocio().Alta(persona, medico, usuario, txtRepetirClave.Text,
                    dias, horaDesde, horaHasta, horaDesdeTarde, horaHastaTarde);

                Response.Redirect("MedicoAlta.aspx?ok=" + (reactivado ? "2" : "1"), false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (ArgumentException ex)
            {
                lblError.Text = ex.Message;
                lblError.Visible = true;
            }
            catch (Exception)
            {
                lblError.Text = "No se pudo guardar el médico. Intente nuevamente.";
                lblError.Visible = true;
            }
        }
    }
}