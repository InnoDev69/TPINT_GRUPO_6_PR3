<%@ Page Title="Asignar turno - Clínica San Rafael" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TurnoAsignar.aspx.cs" Inherits="Vistas.TurnoAsignar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">

    <div class="migas"><a href="Default.aspx">Inicio</a> / <a href="Turnos.aspx">Asignación de turnos</a> / Asignar turno</div>

    <div class="titulo-pagina">
        <div>
            <h1>Asignar turno</h1>
            <p>Seleccione especialidad, médico, paciente, fecha y horario.</p>
        </div>
        <div class="botones">
            <asp:HyperLink ID="lnkVolver" runat="server" CssClass="btn btn-secundario" NavigateUrl="Turnos.aspx" Text="Volver al listado" />
        </div>
    </div>

    <asp:Panel ID="pnlAvisoOk" runat="server" CssClass="aviso aviso-ok" Visible="false" role="status">
        <span aria-hidden="true">&#10003;</span>
        <div>El turno se guardó correctamente en la base de datos.</div>
    </asp:Panel>

    <asp:Panel ID="pnlAvisoError" runat="server" CssClass="aviso aviso-error" Visible="false" role="alert">
        <span aria-hidden="true">&#9888;</span>
        <div><asp:Label ID="lblAvisoError" runat="server" /></div>
    </asp:Panel>

    <div class="turno-grid">

        <div class="tarjeta">
            <div class="tarjeta-cab">
                <h2>Nuevo turno</h2>
                <span class="nota">Duración: 1 hora</span>
            </div>

            <div class="tarjeta-cuerpo">
                <div class="fila">
                    <div class="campo">
                        <asp:Label ID="lblEspecialidad" runat="server" AssociatedControlID="ddlEspecialidad">Especialidad <span class="req">*</span></asp:Label>
                        <asp:DropDownList ID="ddlEspecialidad" runat="server" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="ddlEspecialidad_SelectedIndexChanged">
                            <asp:ListItem Text="Seleccione una especialidad" Value="" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvEspecialidad" runat="server" ControlToValidate="ddlEspecialidad"
                            InitialValue="" ValidationGroup="turno" Display="Dynamic" CssClass="error-campo"
                            ErrorMessage="Seleccione la especialidad." />
                    </div>
                    <div class="campo">
                        <asp:Label ID="lblMedico" runat="server" AssociatedControlID="ddlMedico">Médico <span class="req">*</span></asp:Label>
                        <asp:DropDownList ID="ddlMedico" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlMedico_SelectedIndexChanged">
                            <asp:ListItem Text="Seleccione una especialidad primero" Value="" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvMedico" runat="server" ControlToValidate="ddlMedico"
                            InitialValue="" ValidationGroup="turno" Display="Dynamic" CssClass="error-campo"
                            ErrorMessage="Seleccione el médico." />
                    </div>
                </div>

                <div class="fila">
                    <div class="campo">
                        <asp:Label ID="lblPaciente" runat="server" AssociatedControlID="ddlPaciente">Paciente <span class="req">*</span></asp:Label>
                        <asp:DropDownList ID="ddlPaciente" runat="server">
                            <asp:ListItem Text="Seleccione un paciente" Value="" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvPaciente" runat="server" ControlToValidate="ddlPaciente"
                            InitialValue="" ValidationGroup="turno" Display="Dynamic" CssClass="error-campo"
                            ErrorMessage="Seleccione el paciente." />
                    </div>
                </div>

                <div class="fila">
                    <div class="campo">
                        <asp:Label ID="lblFecha" runat="server" AssociatedControlID="txtFecha">Fecha <span class="req">*</span></asp:Label>
                        <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" AutoPostBack="true" OnTextChanged="txtFecha_TextChanged" />
                        <asp:RequiredFieldValidator ID="rfvFecha" runat="server" ControlToValidate="txtFecha"
                            ValidationGroup="turno" Display="Dynamic" CssClass="error-campo"
                            ErrorMessage="Ingrese la fecha." />
                    </div>
                    <div class="campo">
                        <asp:Label ID="lblHorario" runat="server" AssociatedControlID="ddlHorario">Horario disponible <span class="req">*</span></asp:Label>
                        <asp:DropDownList ID="ddlHorario" runat="server">
                            <asp:ListItem Text="Elija médico y fecha primero" Value="" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvHorario" runat="server" ControlToValidate="ddlHorario"
                            InitialValue="" ValidationGroup="turno" Display="Dynamic" CssClass="error-campo"
                            ErrorMessage="Seleccione un horario disponible." />
                    </div>
                </div>

                <asp:Panel ID="pnlInfoMedico" runat="server" CssClass="aviso aviso-info" Visible="false">
                    <span aria-hidden="true">i</span>
                    <div><asp:Label ID="lblInfoMedico" runat="server" /></div>
                </asp:Panel>

                <div class="botones">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar turno" CssClass="btn btn-primario"
                        ValidationGroup="turno" OnClick="btnGuardar_Click" />
                    <asp:HyperLink ID="lnkCancelar" runat="server" CssClass="btn btn-secundario" NavigateUrl="Turnos.aspx" Text="Cancelar" />
                </div>
            </div>
        </div>

        <div class="tarjeta">
            <div class="tarjeta-cab">
                <h2>Agenda del día</h2>
                <asp:Label ID="lblDiaAgenda" runat="server" CssClass="nota" />
            </div>

            <div class="tabla-scroll">
                <table class="grid">
                    <thead>
                        <tr>
                            <th>Hora</th>
                            <th>Paciente</th>
                            <th>Estado</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptAgenda" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td class="principal"><%# ((TimeSpan)Eval("Hora")).ToString(@"hh\:mm") %></td>
                                    <td><%# Eval("Paciente") %></td>
                                    <td><span class='<%# "badge " + ObtenerClaseBadge(Eval("Estado").ToString()) %>'><%# Eval("Estado") %></span></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
        </div>

    </div>

</asp:Content>