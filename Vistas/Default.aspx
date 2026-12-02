<%@ Page Title="Panel de administración - Clínica San Rafael" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Vistas.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">
    <div class="migas"><a href="Default.aspx">Inicio</a> / Panel de administración</div>

    <div class="titulo-pagina">
        <div>
            <h1>Panel de administración</h1>
            <p>Resumen general de la clínica y accesos rápidos.</p>
        </div>
    </div>

    <div class="kpis">
        <div class="kpi">
            <div class="etiqueta">Pacientes activos</div>
            <div class="valor"><asp:Label ID="lblPacientesActivos" runat="server" /></div>
            <div class="detalle"><asp:Label ID="lblPacientesDetalle" runat="server" /></div>
        </div>
        <div class="kpi teal">
            <div class="etiqueta">Médicos activos</div>
            <div class="valor"><asp:Label ID="lblMedicosActivos" runat="server" /></div>
            <div class="detalle"><asp:Label ID="lblMedicosDetalle" runat="server" /></div>
        </div>
        <div class="kpi ambar">
            <div class="etiqueta">Turnos de hoy</div>
            <div class="valor"><asp:Label ID="lblTurnosHoy" runat="server" /></div>
            <div class="detalle"><asp:Label ID="lblTurnosDetalle" runat="server" /></div>
        </div>
        <div class="kpi verde">
            <div class="etiqueta">Asistencia del mes</div>
            <div class="valor"><asp:Label ID="lblAsistenciaMes" runat="server" /></div>
            <div class="detalle"><asp:Label ID="lblAsistenciaDetalle" runat="server" /></div>
        </div>
    </div>

    <div class="tarjeta">
        <div class="tarjeta-cab">
            <h2>Turnos de hoy</h2>
            <asp:Label ID="lblFechaTurnos" runat="server" CssClass="nota" />
        </div>

        <div class="tabla-scroll">
            <asp:Repeater ID="rptTurnos" runat="server">
                <HeaderTemplate>
                    <table class="grid">
                        <thead>
                            <tr>
                                <th>Hora</th>
                                <th>Paciente</th>
                                <th>Médico</th>
                                <th>Especialidad</th>
                                <th>Estado</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class="principal"><%# ((TimeSpan)Eval("Hora")).ToString(@"hh\:mm") %></td>
                        <td><%# Eval("Paciente") %></td>
                        <td><%# Eval("Medico") %></td>
                        <td><%# Eval("Especialidad") %></td>
                        <td><span class='<%# "badge " + ObtenerClaseBadge(Eval("EstadoTurno").ToString()) %>'><%# Eval("EstadoTurno") %></span></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>
        </div>

        <div class="paginador">
            <asp:Label ID="lblResumenTurnos" runat="server" CssClass="info" />
            <div class="paginas">
                <asp:LinkButton ID="btnPaginaAnterior" runat="server" CommandName="Pagina" CommandArgument="-1" OnCommand="Paginacion_Command" Text="&laquo;" CausesValidation="false" />
                <asp:Label ID="lblPaginaActual" runat="server" CssClass="actual" />
                <asp:LinkButton ID="btnPaginaSiguiente" runat="server" CommandName="Pagina" CommandArgument="1" OnCommand="Paginacion_Command" Text="&raquo;" CausesValidation="false" />
            </div>
        </div>
    </div>

    <div class="reportes-grid">
        <div class="tarjeta">
            <div class="tarjeta-cab">
                <h2>Accesos rápidos</h2>
            </div>
            <div class="tarjeta-cuerpo">
                <div class="accesos">
                    <a class="btn btn-primario" href="PacienteAlta.aspx">+ Nuevo paciente</a>
                    <a class="btn btn-azul" href="MedicoAlta.aspx">+ Nuevo médico</a>
                    <a class="btn btn-secundario" href="TurnoAsignar.aspx">+ Asignar turno</a>
                    <a class="btn btn-secundario" href="Informes.aspx">Ver informes</a>
                </div>
                <p class="nota-pie">Los usuarios administradores, las provincias, localidades y especialidades se encuentran precargados en la base de datos y solo se pueden consultar.</p>
            </div>
        </div>

        <div class="tarjeta">
            <div class="tarjeta-cab">
                <h2>Turnos por especialidad (mes en curso)</h2>
            </div>
            <div class="tabla-scroll">
                <asp:Repeater ID="rptEspecialidades" runat="server">
                    <HeaderTemplate>
                        <table class="grid">
                            <thead>
                                <tr>
                                    <th>Especialidad</th>
                                    <th>Turnos</th>
                                    <th>Presentes</th>
                                    <th>Ausentes</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("Especialidad") %></td>
                            <td><%# Eval("CantidadTurnos") %></td>
                            <td><%# Eval("CantidadPresentes") %></td>
                            <td><%# Eval("CantidadAusentes") %></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                            </tbody>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
</asp:Content>
