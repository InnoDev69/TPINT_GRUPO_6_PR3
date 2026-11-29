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
            }
        }
        private void CargarEspecialidades()
        {
            EspecialidadNegocio negocio = new EspecialidadNegocio();

            ddlEspecialidad.DataSource = negocio.Listar();
            ddlEspecialidad.DataTextField = "Descripcion";
            ddlEspecialidad.DataValueField = "IdEspecialidad";
            ddlEspecialidad.DataBind();
            ddlEspecialidad.Enabled = ddlEspecialidad.Items.Count > 1;
        }
        private void CargarProvincias()
        {
            ProvinciaNegocio negocio = new ProvinciaNegocio();
            ddlProvincia.DataSource = negocio.Listar();
            ddlProvincia.DataTextField = "NombreProvincia";
            ddlProvincia.DataValueField = "IdProvincia";
            ddlProvincia.DataBind();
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
            ddlLocalidad.DataSource = negocio.ObtenerPorProvincia(idProvincia);
            ddlLocalidad.DataTextField = "NombreLocalidad";
            ddlLocalidad.DataValueField = "IdLocalidad";
            ddlLocalidad.DataBind();
            ddlLocalidad.Enabled = ddlLocalidad.Items.Count > 1;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            if (ddlEspecialidad.SelectedValue == "0" || ddlProvincia.SelectedValue == "0" || !ddlLocalidad.Enabled || ddlLocalidad.SelectedValue == "0")
            {
                lblError.Text = "Completá especialidad, provincia y localidad.";
                lblError.Visible = true;
                return;
            }

            if (txtClave.Text != txtRepetirClave.Text)
            {
                lblError.Text = "Las contraseñas no coinciden.";
                lblError.Visible = true;
                return;
            }

            List<int> dias = cblDias.Items.Cast<ListItem>()
                .Where(i => i.Selected)
                .Select(i => int.Parse(i.Value))
                .ToList();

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

            Medico medico = new Medico
            {
                Legajo = txtLegajo.Text.Trim(),
                IdEspecialidad = Convert.ToInt32(ddlEspecialidad.SelectedValue)
            };

            Usuarios usuario = new Usuarios
            {
                NombreUsuario = txtUsuario.Text.Trim(),
                Clave = txtClave.Text
            };

            try
            {
                new MedicoNegocio().Alta(persona, medico, usuario, dias, TimeSpan.Parse(txtHoraDesde.Text), TimeSpan.Parse(txtHoraHasta.Text));
                Response.Redirect("MedicoAlta.aspx?ok=1");
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.Visible = true;
            }
        }
    }
}
