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
    public partial class PacienteModificar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarProvincias();

                string dni = Request.QueryString["dni"];

                if (string.IsNullOrWhiteSpace(dni))
                {
                    MostrarError("No se recibió el DNI del paciente.");
                    btnGuardar.Enabled = false;
                    tarjeta.Visible = false;
                    return;
                }

                dni = dni.Trim();

                long dniNumerico;
                if (!long.TryParse(dni, out dniNumerico)
                    || dniNumerico <= 0
                    || dni.Length < 7
                    || dni.Length > 8)
                {
                    MostrarError("El DNI recibido no es válido.");
                    btnGuardar.Enabled = false;
                    tarjeta.Visible = false;
                    return;
                }
                
                CargarPaciente(dni);
            }
        }

        private void CargarProvincias()
        {
            ProvinciaNegocio negocio = new ProvinciaNegocio();

            ddlProvincia.DataSource = negocio.Listar();
            ddlProvincia.DataTextField = "NombreProvincia";
            ddlProvincia.DataValueField = "IdProvincia";
            ddlProvincia.DataBind();
        }

        private void CargarLocalidades(int idProvincia)
        {
            LocalidadNegocio negocio = new LocalidadNegocio();

            ddlLocalidad.DataSource = negocio.ObtenerPorProvincia(idProvincia);
            ddlLocalidad.DataTextField = "NombreLocalidad";
            ddlLocalidad.DataValueField = "IdLocalidad";
            ddlLocalidad.DataBind();            
        }


        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            int.TryParse(ddlProvincia.SelectedValue, out int idProvincia);
            CargarLocalidades(idProvincia);
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            pnlAvisoOk.Visible = false;
            pnlAvisoError.Visible = false;

            if (!Page.IsValid)
            {
                return;
            }

            string dni = txtDni.Text.Trim();

            if (string.IsNullOrWhiteSpace(dni))
            {
                MostrarError("El DNI del paciente es obligatorio.");
                return;
            }

            long dniNumerico;

            if (!long.TryParse(dni, out dniNumerico)
                || dniNumerico <= 0
                || dni.Length < 7
                || dni.Length > 8)
            {
                MostrarError("El DNI no es válido.");
                return;
            }

           

            try
            {
                Persona persona = new Persona
                {
                    DNI = dni,
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Sexo = Convert.ToChar(ddlSexo.SelectedValue),
                    Nacionalidad = ddlNacionalidad.SelectedValue,
                    FechaNacimiento = Convert.ToDateTime(txtFechaNacimiento.Text),
                    Direccion = txtDireccion.Text.Trim(),
                    IdLocalidad = Convert.ToInt32(ddlLocalidad.SelectedValue),
                    Email = txtEmail.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim()
                };
                PacienteNegocio negocio = new PacienteNegocio();
                negocio.Modificar(persona);

                pnlAvisoOk.Visible = true;
            }
            catch (ArgumentException ex)
            {
                MostrarError(ex.Message);
            }
            catch (Exception)
            {
                MostrarError("No se pudo modificar el paciente.");
            }
        }

        private void CargarPaciente(string dni)
        {
            PacienteNegocio pacienteNegocio = new PacienteNegocio();
            Persona paciente = pacienteNegocio.ObtenerPorDni(dni);

            if (paciente == null)
            {
                MostrarError("No se encontró un paciente activo con el DNI indicado.");
                btnGuardar.Enabled = false;
                return;
            }

            LocalidadNegocio localidadNegocio = new LocalidadNegocio();
            Localidad localidad = localidadNegocio.ObtenerPorId(paciente.IdLocalidad);

            if (localidad == null)
            {
                MostrarError("No se encontró la localidad asociada al paciente.");
                btnGuardar.Enabled = false;
                return;
            }

            ddlProvincia.SelectedValue = localidad.IdProvincia.ToString();

            CargarLocalidades(localidad.IdProvincia);

            ddlLocalidad.SelectedValue = paciente.IdLocalidad.ToString();

            txtDni.Text = paciente.DNI;
            txtNombre.Text = paciente.Nombre;
            txtApellido.Text = paciente.Apellido;
            ddlSexo.SelectedValue = paciente.Sexo.ToString();
            ddlNacionalidad.SelectedValue = paciente.Nacionalidad;
            txtFechaNacimiento.Text = paciente.FechaNacimiento.ToString("yyyy-MM-dd");
            txtDireccion.Text = paciente.Direccion;
            txtTelefono.Text = paciente.Telefono;
            txtEmail.Text = paciente.Email;
        }
        private void MostrarError(string mensaje)
        {
            pnlAvisoOk.Visible = false;
            pnlAvisoError.Visible = true;
            lblAvisoError.Text = mensaje;
        }
    }
}