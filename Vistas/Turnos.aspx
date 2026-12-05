<%@ Page Title="Asignación de turnos - Clínica San Rafael" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Turnos.aspx.cs" Inherits="Vistas.Turnos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">

    <div class="migas"><a href="Default.aspx">Inicio</a> / Asignación de turnos</div>

    <div class="titulo-pagina">
        <div>
            <h1>Asignación de turnos</h1>
            <p>Turnos otorgados por especialidad, médico, fecha y horario.</p>
        </div>
        <div class="botones">
            <asp:HyperLink ID="lnkAsignarTurno" runat="server" CssClass="btn btn-primario" NavigateUrl="TurnoAsignar.aspx" Text="+ Asignar turno" />
        </div>
    </div>

    <asp:Panel ID="pnlAviso" runat="server" CssClass="aviso aviso-ok" Visible="false" role="status">
        <span aria-hidden="true">&#10003;</span>
        <div><asp:Label ID="lblAviso" runat="server" /></div>
    </asp:Panel>

    <div class="tarjeta">
        <div class="tarjeta-cab">
            <h2>Turnos asignados</h2>
            <asp:Label ID="lblRegistros" runat="server" CssClass="nota" />
        </div>

        <div class="filtros">
            <div class="fila">
                <div class="campo">
                    <asp:Label ID="lblBuscar" runat="server" AssociatedControlID="txtBuscar" Text="Buscar paciente" />
                    <asp:TextBox ID="txtBuscar" runat="server" placeholder="DNI o apellido y nombre..." />
                </div>
                <div class="campo">
                    <asp:Label ID="lblEspecialidad" runat="server" AssociatedControlID="ddlEspecialidad" Text="Especialidad" />
                    <asp:DropDownList ID="ddlEspecialidad" runat="server" AppendDataBoundItems="true" AutoPostBack="true" OnSelectedIndexChanged="ddlEspecialidad_SelectedIndexChanged">
                        <asp:ListItem Text="Todas" Value="" />
                    </asp:DropDownList>
                </div>
                <div class="campo">
                    <asp:Label ID="lblMedico" runat="server" AssociatedControlID="ddlMedico" Text="Médico" />
                    <asp:DropDownList ID="ddlMedico" runat="server">
                        <asp:ListItem Text="Todos" Value="" />
                    </asp:DropDownList>
                </div>
                <div class="campo">
                    <asp:Label ID="lblEstado" runat="server" AssociatedControlID="ddlEstado" Text="Estado" />
                    <asp:DropDownList ID="ddlEstado" runat="server">
                        <asp:ListItem Text="Todos" Value="" />
                        <asp:ListItem Text="Pendiente" Value="1" />
                        <asp:ListItem Text="Presente" Value="2" />
                        <asp:ListItem Text="Ausente" Value="3" />
                    </asp:DropDownList>
                </div>
            </div>
            <div class="fila">
                <div class="campo medio">
                    <asp:Label ID="lblDesde" runat="server" AssociatedControlID="txtDesde" Text="Desde" />
                    <asp:TextBox ID="txtDesde" runat="server" TextMode="Date" />
                </div>
                <div class="campo medio">
                    <asp:Label ID="lblHasta" runat="server" AssociatedControlID="txtHasta" Text="Hasta" />
                    <asp:TextBox ID="txtHasta" runat="server" TextMode="Date" />
                </div>
                <div class="acciones-filtro">
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-azul" OnClick="btnFiltrar_Click" />
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-secundario" OnClick="btnLimpiar_Click" />
                </div>
            </div>
        </div>

        <div class="tabla-scroll">
            <asp:GridView ID="gvTurnos" runat="server"
                AutoGenerateColumns="false"
                CssClass="grid"
                GridLines="None"
                UseAccessibleHeader="true"
                ShowHeaderWhenEmpty="true"
                EmptyDataText="No se encontraron turnos."
                DataKeyNames="IdTurno"
                AllowPaging="true"
                OnPageIndexChanging="gvTurnos_PageIndexChanging"
                PageSize="8"
                OnRowCommand="gvTurnos_RowCommand">
                <Columns>
                    <asp:TemplateField HeaderText="Fecha" ItemStyle-CssClass="principal">
                        <ItemTemplate><%# ((DateTime)Eval("Fecha")).ToString("dd/MM/yyyy") %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Hora">
                        <ItemTemplate><%# ((TimeSpan)Eval("Hora")).ToString(@"hh\:mm") %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Paciente" HeaderText="Paciente" />
                    <asp:BoundField DataField="Medico" HeaderText="Médico" />
                    <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
                    <asp:TemplateField HeaderText="Estado">
                        <ItemTemplate>
                            <span class='<%# "badge " + ObtenerClaseBadge(Eval("EstadoTurno").ToString()) %>'><%# Eval("EstadoTurno") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones" HeaderStyle-CssClass="acciones" ItemStyle-CssClass="acciones">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkEliminar" runat="server" CssClass="btn-link peligro" Text="Eliminar"
                                CommandName="Eliminar" CommandArgument='<%# Eval("IdTurno") %>' CausesValidation="false"
                                Visible='<%# Convert.ToInt32(Eval("IdEstadoTurno")) == 1 %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

        <div class="paginador">
            <asp:Label ID="lblResumen" runat="server" CssClass="info" />
        </div>
    </div>

    <asp:Panel ID="pnlConfirmarBaja" runat="server" CssClass="velo" Visible="false">
        <div class="modal" role="dialog" aria-modal="true" aria-labelledby="tituloBajaTurno">
            <div class="modal-cab">
                <div class="icono" aria-hidden="true">!</div>
                <h3 id="tituloBajaTurno">Confirmar baja de turno</h3>
            </div>
            <div class="modal-cuerpo">
                <p>¿Está seguro que desea eliminar el turno de <b><asp:Label ID="lblPacienteBaja" runat="server" /></b> del <b><asp:Label ID="lblFechaHoraBaja" runat="server" /></b>?</p>
                <p>El turno se marca como <b>cancelado</b> y el horario vuelve a quedar disponible para el profesional.</p>
                <asp:HiddenField ID="hfIdTurnoBaja" runat="server" />
            </div>
            <div class="modal-pie">
                <asp:Button ID="btnCancelarBaja" runat="server" Text="Cancelar" CssClass="btn btn-secundario" CausesValidation="false" OnClick="btnCancelarBaja_Click" />
                <asp:Button ID="btnConfirmarBaja" runat="server" Text="Sí, eliminar" CssClass="btn btn-peligro" OnClick="btnConfirmarBaja_Click" />
            </div>
        </div>
    </asp:Panel>

</asp:Content>