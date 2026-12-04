using Entidades;
using Negocio;
using System;
using System.Web.UI.WebControls;

namespace Vistas
{
    public partial class PacienteAlta : System.Web.UI.Page
    {
        // Texto del aviso verde: lo cambia btnGuardar_Click segun sea alta nueva o reactivacion.
        protected string MensajeOk = "El paciente se agregó correctamente en la base de datos.";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarProvincias();
            }
        }

        private void CargarProvincias()
        {
            ProvinciaNegocio negocio = new ProvinciaNegocio();

            ddlProvincia.DataSource = negocio.Listar();
            ddlProvincia.DataTextField = "NombreProvincia";
            ddlProvincia.DataValueField = "IdProvincia";
            ddlProvincia.DataBind();
            ddlProvincia.Items.Insert(0, new ListItem("Seleccione una Provincia", ""));
        }

        private void ResetearLocalidades()
        {
            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Add(new ListItem("Seleccione una localidad", ""));
        }

        private void CargarLocalidades(int idProvincia)
        {
            ResetearLocalidades();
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

            Persona persona = new Persona
            {
                DNI = txtDni.Text.Trim(),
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

            try
            {
                PacienteNegocio negocio = new PacienteNegocio();
                bool reactivado;
                negocio.Alta(persona, out reactivado);

                MensajeOk = reactivado
                    ? "Ese DNI pertenecía a un paciente dado de baja: se reactivó con los datos ingresados."
                    : "El paciente se agregó correctamente en la base de datos.";

                LimpiarFormulario();
                pnlAvisoOk.Visible = true;
            }
            catch (ArgumentException ex)
            {
                lblAvisoError.Text = ex.Message;
                pnlAvisoError.Visible = true;
            }
            catch (Exception)
            {
                lblAvisoError.Text = "No se pudo guardar el paciente. Intente nuevamente.";
                pnlAvisoError.Visible = true;
            }
        }

        private void LimpiarFormulario()
        {
            txtDni.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            ddlSexo.SelectedIndex = 0;
            ddlNacionalidad.SelectedIndex = 0;
            txtFechaNacimiento.Text = string.Empty;
            ddlProvincia.SelectedIndex = 0;
            ResetearLocalidades();
            txtDireccion.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            txtEmail.Text = string.Empty;
        }
    }
}
