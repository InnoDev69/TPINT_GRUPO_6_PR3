using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace Vistas
{
    public partial class Informes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEspecialidades();
                txtDesde.Text = DateTime.Today.AddMonths(-2).ToString("yyyy-MM-dd");
                txtHasta.Text = DateTime.Today.ToString("yyyy-MM-dd");
                GenerarInforme();
            }
        }

        protected void btnGenerar_Click(object sender, EventArgs e)
        {
            gvDetalle.PageIndex = 0;
            GenerarInforme();
        }

        protected void gvDetalle_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvDetalle.PageIndex = e.NewPageIndex;
            GenerarInforme();
        }

        protected string ObtenerClaseBadge(string estado)
        {
            return estado == "Presente" ? "badge-presente" : "badge-ausente";
        }

        private void CargarEspecialidades()
        {
            EspecialidadNegocio negocio = new EspecialidadNegocio();

            ddlEspecialidad.DataSource = negocio.Listar();
            ddlEspecialidad.DataTextField = "Descripcion";
            ddlEspecialidad.DataValueField = "IdEspecialidad";
            ddlEspecialidad.DataBind();
        }

        private void GenerarInforme()
        {
            if (!DateTime.TryParse(txtDesde.Text, out DateTime desde))
            {
                desde = DateTime.Today.AddMonths(-2);
            }

            if (!DateTime.TryParse(txtHasta.Text, out DateTime hasta))
            {
                hasta = DateTime.Today;
            }

            int.TryParse(ddlEspecialidad.SelectedValue, out int idEspecialidad);

            pnlAviso.Visible = false;

            if (desde.Date > hasta.Date)
            {
                MostrarAviso("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.");
                return;
            }

            try
            {
                lblRangoAsistencia.Text = desde.ToString("dd/MM/yyyy") + " al " + hasta.ToString("dd/MM/yyyy");

                TurnoNegocio negocio = new TurnoNegocio();

                PintarAsistencia(negocio.ObtenerInformeAsistencia(desde, hasta, idEspecialidad));

                gvEspecialidad.DataSource = negocio.ObtenerInformePorEspecialidad(desde, hasta, idEspecialidad);
                gvEspecialidad.DataBind();

                CargarDetalle(negocio, desde, hasta, idEspecialidad);
            }
            catch (ArgumentException ex)
            {
                MostrarAviso(ex.Message);
            }
            catch (Exception)
            {
                MostrarAviso("No se pudo generar el informe. Intente nuevamente.");
            }
        }

        private void MostrarAviso(string mensaje)
        {
            lblAviso.Text = mensaje;
            pnlAviso.Visible = true;
        }

        private void PintarAsistencia(InformeAsistencia informe)
        {
            int totalCerrados = informe.CantidadPresentes + informe.CantidadAusentes;
            pnlSinCerrados.Visible = totalCerrados == 0;

            CultureInfo esAr = CultureInfo.GetCultureInfo("es-AR");

            string pctPresentes = totalCerrados == 0 ? "-" : informe.PorcentajePresentes.ToString("0.0", esAr) + "%";
            string pctAusentes = totalCerrados == 0 ? "-" : informe.PorcentajeAusentes.ToString("0.0", esAr) + "%";

            lblPctPresentes.Text = pctPresentes;
            lblCantPresentes.Text = informe.CantidadPresentes.ToString();
            lblPctPresentesFila.Text = pctPresentes;
            lblCantAusentes.Text = informe.CantidadAusentes.ToString();
            lblPctAusentesFila.Text = pctAusentes;
            lblTotalCerrados.Text = totalCerrados.ToString();

            if (totalCerrados == 0)
            {
                circuloAsistencia.Style["background"] = "#e5e7eb";
            }
            else
            {
                string porcentaje = informe.PorcentajePresentes.ToString(CultureInfo.InvariantCulture);
                circuloAsistencia.Style["background"] = "conic-gradient(var(--verde) 0 " + porcentaje + "%, var(--rojo) 0 100%)";
            }
        }

        private void CargarDetalle(TurnoNegocio negocio, DateTime desde, DateTime hasta, int idEspecialidad)
        {
            List<Turno> presentes = negocio.Listar(string.Empty, idEspecialidad, string.Empty, 2, desde, hasta);
            List<Turno> ausentes = negocio.Listar(string.Empty, idEspecialidad, string.Empty, 3, desde, hasta);

            List<Turno> detalle = presentes.Concat(ausentes)
                .OrderBy(t => t.Fecha)
                .ThenBy(t => t.Hora)
                .ToList();

            gvDetalle.DataSource = detalle;
            gvDetalle.DataBind();

            lblResumenDetalle.Text = detalle.Count == 1 ? "1 registro" : detalle.Count + " registros";
        }
    }
}