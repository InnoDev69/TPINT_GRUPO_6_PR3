<%@ Page Title="Alta de médico - Clínica San Rafael" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MedicoAlta.aspx.cs" Inherits="Vistas.MedicoAlta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">

    <div class="migas"><a href="Default.aspx">Inicio</a> / Alta de médico</div>

    <div class="titulo-pagina">
        <div>
            <h1>Alta de médico</h1>
            <p>Registro de un nuevo profesional, su especialidad y sus horarios.</p>
        </div>
        <div class="botones">
            <a class="btn btn-secundario" href="Medicos.aspx">Volver al listado</a>
        </div>
    </div>

          <asp:Label ID="lblError" runat="server" CssClass="aviso aviso-error" Visible="false" />
      <% if (Request.QueryString["ok"] == "1"
        || Request.QueryString["ok"] == "2") { %>

        <div class="aviso aviso-ok" role="status">
            <span aria-hidden="true">&#10003;</span>
            <div>
                <%: Request.QueryString["ok"] == "2"
                    ? "Ese DNI pertenecía a un médico dado de baja: se reactivó con los datos, el usuario y los horarios ingresados."
                    : "El médico se agregó correctamente en la base de datos." %>
            </div>
        </div>

    <% } %>
  <div class="tarjeta">
        <div class="tarjeta-cab">
            <h2>Alta de médico</h2>
            <span class="nota">Los campos con * son obligatorios</span>
        </div>

        <div class="tarjeta-cuerpo">
            <div class="fila">
                <div class="campo">
                    <label>Legajo <span class="req">*</span></label>
                    <asp:TextBox ID="txtLegajo" runat="server" MaxLength="10" placeholder="MP-016" />
                </div>
                <div class="campo">
                    <label>DNI <span class="req">*</span></label>
                    <asp:TextBox ID="txtDni" runat="server" MaxLength="10" placeholder="Sin puntos" />
                </div>
                <div class="campo">
                    <label>Nombre <span class="req">*</span></label>
                    <asp:TextBox ID="txtNombre" runat="server" MaxLength="50" />
                </div>
                <div class="campo">
                    <label>Apellido <span class="req">*</span></label>
                    <asp:TextBox ID="txtApellido" runat="server" MaxLength="50" />
                </div>
            </div>
            <div class="fila">
                <div class="campo">
                    <label>Sexo <span class="req">*</span></label>
                    <asp:DropDownList ID="ddlSexo" runat="server">
                        <asp:ListItem Text="Seleccione..." Value="" />
                        <asp:ListItem Text="Femenino" Value="F" />
                        <asp:ListItem Text="Masculino" Value="M" />
                        <asp:ListItem Text="Otro" Value="O" />
                        <asp:ListItem Text="No binario / X" Value="X" />
                    </asp:DropDownList>
                </div>
                <div class="campo">
                    <label>Nacionalidad <span class="req">*</span></label>
                    <asp:DropDownList ID="ddlNacionalidad" runat="server">
                        <asp:ListItem Text="Argentina" Value="Argentina" />
                        <asp:ListItem Text="Boliviana" Value="Boliviana" />
                        <asp:ListItem Text="Chilena" Value="Chilena" />
                        <asp:ListItem Text="Paraguaya" Value="Paraguaya" />
                        <asp:ListItem Text="Uruguaya" Value="Uruguaya" />
                    </asp:DropDownList>
                </div>
                <div class="campo">
                    <label>Fecha de nacimiento <span class="req">*</span></label>
                    <asp:TextBox ID="txtFechaNacimiento" runat="server" TextMode="Date" />
                </div>
                <div class="campo">
                    <label for="ddlEspecialidad">Especialidad <span class="req">*</span></label>
                    <asp:DropDownList
                        ID="ddlEspecialidad"
                        runat="server"
                        CssClass=""
                        AppendDataBoundItems="true">
                        <asp:ListItem Text="Seleccione..." Value="0" />
                    </asp:DropDownList>
                </div>
            </div>

            <div class="fila">
                <div class="campo">
                    <label for="ddlProvincia">Provincia <span class="req">*</span></label>
                    <asp:DropDownList
                        ID="ddlProvincia"
                        runat="server"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlProvincia_SelectedIndexChanged"
                        AppendDataBoundItems="true">
                        <asp:ListItem Text="Seleccione..." Value="0" />
                    </asp:DropDownList>
                </div>
                <div class="campo">
                    <label for="ddlLocalidad">Localidad <span class="req">*</span></label>
                    <asp:DropDownList
                        ID="ddlLocalidad"
                        runat="server"
                        AppendDataBoundItems="true"
                        Enabled="false">
                        <asp:ListItem Text="Seleccione..." Value="0" />
                    </asp:DropDownList>
                </div>
                <div class="campo">
                    <label>Dirección <span class="req">*</span></label>
                    <asp:TextBox ID="txtDireccion" runat="server" MaxLength="120" />
                </div>
                <div class="campo">
                    <label>Teléfono <span class="req">*</span></label>
                    <asp:TextBox ID="txtTelefono" runat="server" TextMode="Phone" MaxLength="30" placeholder="11-0000-0000" />
                </div>
            </div>

            <div class="fila">
                <div class="campo">
                    <label>Correo electrónico <span class="req">*</span></label>
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="120" />
                </div>
                <div class="campo">
                    <label>Usuario del sistema <span class="req">*</span></label>
                    <asp:TextBox ID="txtUsuario" runat="server" MaxLength="50" placeholder="usuario" />
                </div>
                <div class="campo">
                    <label>Contraseña <span class="req">*</span></label>
                    <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="30" placeholder="********" />
                </div>
                <div class="campo">
                    <label>Repetir contraseña <span class="req">*</span></label>
                    <asp:TextBox ID="txtRepetirClave" runat="server" TextMode="Password" MaxLength="30" placeholder="********" />
                </div>
            </div>
        </div>
    </div>

    <div class="tarjeta">
        <div class="tarjeta-cab">
            <h2>Días y horarios de atención</h2>
            <span class="nota">Un médico atiende una sola especialidad</span>
        </div>

        <div class="tarjeta-cuerpo">
            <div class="fila">
                <div class="campo">
                    <div class="etiqueta-campo">Días de atención <span class="req">*</span></div>
                    <asp:CheckBoxList ID="cblDias" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow" CssClass="dias" />
                </div>
            </div>

            <div class="fila">
                <div class="campo">
                    <label>Hora desde <span class="req">*</span></label>
                    <asp:TextBox ID="txtHoraDesde" runat="server" TextMode="Time" Text="08:00" />
                </div>
                <div class="campo">
                    <label>Hora hasta <span class="req">*</span></label>
                    <asp:TextBox ID="txtHoraHasta" runat="server" TextMode="Time" Text="12:00" />
                </div>
                <div class="campo">
                    <label>Hora desde (tarde)</label>
                    <asp:TextBox ID="txtHoraDesdeTarde" runat="server" TextMode="Time" Text="14:00" />
                </div>
                <div class="campo">
                    <label>Hora hasta (tarde)</label>
                    <asp:TextBox ID="txtHoraHastaTarde" runat="server" TextMode="Time" Text="18:00" />
                </div>
            </div>

            <div class="botones">
                <asp:LinkButton
                    ID="btnGuardar"
                    runat="server"
                    CssClass="btn btn-primario"
                    OnClick="btnGuardar_Click">Guardar médico</asp:LinkButton>
                <a class="btn btn-secundario" href="Medicos.aspx">Cancelar</a>
            </div>
        </div>
    </div>

</asp:Content>