<%@ Page Title="Informes y estadísticas - Clínica San Rafael" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Informes.aspx.cs" Inherits="Vistas.Informes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">

    <div class="migas"><a href="Default.aspx">Inicio</a> / Informes y estadísticas</div>

    <div class="titulo-pagina">
        <div>
            <h1>Informes y estadísticas</h1>
            <p>Reportes con parámetros calculados con SUM, COUNT y porcentajes sobre la base de datos.</p>
        </div>
    </div>

    <asp:Panel ID="pnlAviso" runat="server" CssClass="aviso aviso-error" Visible="false" role="alert">
        <span aria-hidden="true">!</span>
        <div>
            <asp:Label ID="lblAviso" runat="server" />
        </div>
    </asp:Panel>

    <div class="tarjeta">
        <div class="tarjeta-cab">
            <h2>Informe de asistencia</h2>
            <span class="nota">Información procesada a partir de los turnos</span>
        </div>

        <div class="tarjeta-cuerpo">
            <div class="fila">
                <div class="campo medio">
                    <asp:Label ID="lblFechaDesde" runat="server" AssociatedControlID="txtDesde" Text="Fecha desde" />
                    <asp:TextBox ID="txtDesde" runat="server" TextMode="Date" />
                </div>
                <div class="campo medio">
                    <asp:Label ID="lblFechaHasta" runat="server" AssociatedControlID="txtHasta" Text="Fecha hasta" />
                    <asp:TextBox ID="txtHasta" runat="server" TextMode="Date" />
                </div>
                <div class="campo">
                    <asp:Label ID="lblEspecialidad" runat="server" AssociatedControlID="ddlEspecialidad" Text="Especialidad" />
                    <asp:DropDownList ID="ddlEspecialidad" runat="server" AppendDataBoundItems="true">
                        <asp:ListItem Text="Todas" Value="" />
                    </asp:DropDownList>
                </div>
                <div class="acciones-filtro">
                    <asp:Button ID="btnGenerar" runat="server" Text="Generar informe" CssClass="btn btn-azul" OnClick="btnGenerar_Click" />
                </div>
            </div>
        </div>
    </div>

    <div class="reportes-grid">

        <div class="tarjeta">
            <div class="tarjeta-cab">
                <h2>Porcentaje de presentes y ausentes</h2>
                <asp:Label ID="lblRangoAsistencia" runat="server" CssClass="nota" />
            </div>
            <div class="tarjeta-cuerpo">
                <asp:Panel ID="pnlSinCerrados" runat="server" CssClass="aviso" Visible="false" Style="margin-bottom: 16px;">
              <div>No hay turnos cerrados en el período seleccionado para calcular porcentajes de asistencia.</div>
             </asp:Panel>
                <div class="torta">
                    <div id="circuloAsistencia" runat="server" class="circulo">
                        <div class="centro">
                            <b><asp:Label ID="lblPctPresentes" runat="server" /></b>
                            <small>Presentes</small>
                        </div>
                    </div>
                    <div class="detalle">
                        <table class="grid">
                            <thead>
                                <tr>
                                    <th>Resultado</th>
                                    <th>Turnos</th>
                                    <th>Porcentaje</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td>Presentes</td>
                                    <td><asp:Label ID="lblCantPresentes" runat="server" /></td>
                                    <td><asp:Label ID="lblPctPresentesFila" runat="server" /></td>
                                </tr>
                                <tr>
                                    <td>Ausentes</td>
                                    <td><asp:Label ID="lblCantAusentes" runat="server" /></td>
                                    <td><asp:Label ID="lblPctAusentesFila" runat="server" /></td>
                                </tr>
                            </tbody>
                            <tfoot>
                                <tr>
                                    <td class="principal">Total cerrados</td>
                                    <td class="principal"><asp:Label ID="lblTotalCerrados" runat="server" /></td>
                                    <td class="principal">100%</td>
                                </tr>
                            </tfoot>
                        </table>
                        <p class="nota-pie">Solo se consideran los turnos con estado Presente o Ausente dentro del rango seleccionado. Los turnos pendientes no se contabilizan.</p>
                    </div>
                </div>
            </div>
        </div>

        <div class="tarjeta">
            <div class="tarjeta-cab">
                <h2>Turnos por especialidad</h2>
                <span class="nota">Cantidad y porcentaje del total</span>
            </div>
            <div class="tabla-scroll">
                <asp:GridView ID="gvEspecialidad" runat="server"
                    AutoGenerateColumns="false"
                    CssClass="grid"
                    GridLines="None"
                    UseAccessibleHeader="true"
                    ShowHeaderWhenEmpty="true"
                    EmptyDataText="No hay turnos registrados en el rango seleccionado.">
                    <Columns>
                        <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
                        <asp:BoundField DataField="CantidadTurnos" HeaderText="Turnos" />
                        <asp:BoundField DataField="CantidadPresentes" HeaderText="Presentes" />
                        <asp:BoundField DataField="CantidadAusentes" HeaderText="Ausentes" />
                        <asp:TemplateField HeaderText="% del total">
                            <ItemTemplate><%# Eval("PorcentajeTurnos", "{0:0.0}") %>%</ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

    </div>

    <div class="tarjeta">
        <div class="tarjeta-cab">
            <h2>Detalle de pacientes por resultado</h2>
            <span class="nota">Turnos cerrados en el periodo</span>
        </div>

        <div class="tabla-scroll">
            <asp:GridView ID="gvDetalle" runat="server"
                AutoGenerateColumns="false"
                CssClass="grid"
                GridLines="None"
                UseAccessibleHeader="true"
                ShowHeaderWhenEmpty="true"
                EmptyDataText="No hay turnos cerrados en el rango seleccionado."
                AllowPaging="true"
                OnPageIndexChanging="gvDetalle_PageIndexChanging"
                PageSize="5">
                <Columns>
                    <asp:BoundField DataField="Paciente" HeaderText="Paciente" />
                    <asp:BoundField DataField="DNI" HeaderText="DNI" />
                    <asp:TemplateField HeaderText="Fecha">
                        <ItemTemplate><%# ((DateTime)Eval("Fecha")).ToString("dd/MM/yyyy") %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Medico" HeaderText="Médico" />
                    <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
                    <asp:TemplateField HeaderText="Resultado">
                        <ItemTemplate>
                            <span class='<%# "badge " + ObtenerClaseBadge(Eval("EstadoTurno").ToString()) %>'><%# Eval("EstadoTurno") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Observacion" HeaderText="Observación" />
                </Columns>
            </asp:GridView>
        </div>

        <div class="paginador">
            <asp:Label ID="lblResumenDetalle" runat="server" CssClass="info" />
        </div>
    </div>

</asp:Content>