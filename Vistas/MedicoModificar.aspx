<%@ Page Title="Modificar médico - Clínica San Rafael" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MedicoModificar.aspx.cs" Inherits="Vistas.MedicoModificar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">

    <div class="migas"><a href="Default.aspx">Inicio</a> / Modificar médico</div>

    <div class="titulo-pagina">
        <div>
            <h1>Modificar médico</h1>
            <p>Edición de los datos de un profesional existente.</p>
        </div>
        <div class="botones">
            <a class="btn btn-secundario" href="Medicos.aspx">Volver al listado</a>
        </div>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="aviso aviso-error" Visible="false" />

    <asp:Panel ID="pnlOk" runat="server" CssClass="aviso aviso-ok" Visible="false">
        <span aria-hidden="true">&#10003;</span>
        <div>Los datos del médico se actualizaron correctamente en la base de datos.</div>
    </asp:Panel>

    <asp:Panel ID="pnlFormulario" runat="server">

        <div class="tarjeta">
            <div class="tarjeta-cab">
                <h2>Modificar médico</h2>
                <span class="nota">Los campos con * son obligatorios</span>
            </div>

            <div class="tarjeta-cuerpo">
                <div class="aviso aviso-info">
                    <span aria-hidden="true">i</span>
                    <div>Los campos se cargan automáticamente con los datos actuales del médico. Modifique solo lo necesario. Si deja la contraseña vacía, no se modifica.</div>
                </div>

                <div class="fila">
                    <div class="campo">
                        <label>Legajo</label>
                        <asp:TextBox ID="txtLegajo" runat="server" MaxLength="10" ReadOnly="true" />
                    </div>
                    <div class="campo">
                        <label>DNI <span class="req">*</span></label>
                        <asp:TextBox ID="txtDni" runat="server" MaxLength="10" />
                        <asp:RequiredFieldValidator ID="rfvDni" runat="server" ControlToValidate="txtDni"
                         ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo"
                         ErrorMessage="Ingrese el DNI." />
                    </div>
                    <div class="campo">
                        <label>Nombre <span class="req">*</span></label>
                        <asp:TextBox ID="txtNombre" runat="server" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre"
                         ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo"
                         ErrorMessage="Ingrese el nombre." />
                    </div>
                    <div class="campo">
                        <label>Apellido <span class="req">*</span></label>
                        <asp:TextBox ID="txtApellido" runat="server" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="rfvApellido" runat="server" ControlToValidate="txtApellido"
                         ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo"
                         ErrorMessage="Ingrese el apellido." />
                    </div>
                </div>

                <div class="fila">
                    <div class="campo">
                        <label>Sexo <span class="req">*</span></label>
                        <asp:DropDownList ID="ddlSexo" runat="server">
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
                        <asp:RequiredFieldValidator ID="rfvFechaNacimiento" runat="server" ControlToValidate="txtFechaNacimiento"
                        ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo"
                        ErrorMessage="Ingrese la fecha de nacimiento." />
                    </div>
                    <div class="campo">
                        <label>Especialidad <span class="req">*</span></label>
                        <asp:DropDownList ID="ddlEspecialidad" runat="server" />
                        <asp:RequiredFieldValidator ID="rfvEspecialidad" runat="server" ControlToValidate="ddlEspecialidad" InitialValue=""
                         ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo" ErrorMessage="Seleccione la especialidad." />
                    </div>
                </div>

                <div class="fila">
                    <div class="campo">
                        <label>Provincia <span class="req">*</span></label>
                        <asp:DropDownList ID="ddlProvincia" runat="server" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlProvincia_SelectedIndexChanged" />
                    </div>
                    <div class="campo">
                        <label>Localidad <span class="req">*</span></label>
                        <asp:DropDownList ID="ddlLocalidad" runat="server" />
                        <asp:RequiredFieldValidator ID="rfvLocalidad" runat="server" ControlToValidate="ddlLocalidad" InitialValue="0"
                         ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo" ErrorMessage="Seleccione la localidad." />
                    </div>
                    <div class="campo">
                        <label>Dirección <span class="req">*</span></label>
                        <asp:TextBox ID="txtDireccion" runat="server" MaxLength="120" />
                        <asp:RequiredFieldValidator ID="rfvDireccion" runat="server" ControlToValidate="txtDireccion"
                         ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo" ErrorMessage="Ingrese la dirección." />
                    </div>
                    <div class="campo">
                        <label>Teléfono <span class="req">*</span></label>
                        <asp:TextBox ID="txtTelefono" runat="server" TextMode="Phone" MaxLength="30" />
                        <asp:RequiredFieldValidator ID="rfvTelefono" runat="server" ControlToValidate="txtTelefono"
                         ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo" ErrorMessage="Ingrese el teléfono." />
                        <asp:RegularExpressionValidator ID="revTelefono" runat="server" ControlToValidate="txtTelefono"
                         ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo"
                         ValidationExpression="^[0-9+()\-\s]{6,30}$" ErrorMessage="Ingrese un teléfono válido." />
                    </div>
                </div>

                <div class="fila">
                    <div class="campo">
                        <label>Correo electrónico <span class="req">*</span></label>
                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="120" />
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                         ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo" ErrorMessage="Ingrese el correo electrónico." />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                         ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo"
                         ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Ingrese un correo electrónico válido." />
                    </div>
                    <div class="campo">
                        <label>Usuario del sistema <span class="req">*</span></label>
                        <asp:TextBox ID="txtUsuario" runat="server" MaxLength="50" />
                        <asp:RequiredFieldValidator ID="rfvUsuario" runat="server" ControlToValidate="txtUsuario"
                         ValidationGroup="medicoModificar" Display="Dynamic" CssClass="error-campo" ErrorMessage="Ingrese el usuario." />
                    </div>
                    <div class="campo">
                        <label>Nueva contraseña</label>
                        <asp:TextBox ID="txtClave" runat="server" TextMode="Password" MaxLength="30" placeholder="Dejar vacío para no cambiarla" />
                    </div>
                    <div class="campo">
                        <label>Repetir nueva contraseña</label>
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
                        <asp:TextBox ID="txtHoraDesde" runat="server" TextMode="Time" />
                    </div>
                    <div class="campo">
                        <label>Hora hasta <span class="req">*</span></label>
                        <asp:TextBox ID="txtHoraHasta" runat="server" TextMode="Time" />
                    </div>
                    <div class="campo">
                        <label>Hora desde (tarde)</label>
                        <asp:TextBox ID="txtHoraDesdeTarde" runat="server" TextMode="Time" />
                    </div>
                    <div class="campo">
                        <label>Hora hasta (tarde)</label>
                        <asp:TextBox ID="txtHoraHastaTarde" runat="server" TextMode="Time" />
                    </div>
                </div>

                <div class="botones">
                    <asp:LinkButton ID="btnGuardar" runat="server" CssClass="btn btn-primario"
                     ValidationGroup="medicoModificar" OnClick="btnGuardar_Click">Guardar cambios</asp:LinkButton>
                    <a class="btn btn-secundario" href="Medicos.aspx">Cancelar</a>
                </div>
            </div>
        </div>

    </asp:Panel>

</asp:Content>