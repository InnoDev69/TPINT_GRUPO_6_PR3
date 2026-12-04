<%@ Page Title="Mis turnos - Clínica San Rafael" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisTurnos.aspx.cs" Inherits="Vistas.MisTurnos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">

    <div class="migas"><a href="Default.aspx">Inicio</a> / Mis turnos</div>

    <div class="titulo-pagina">
        <div>
            <h1>Mis turnos</h1>
            <p>Turnos asignados al profesional. Registro de presentes y ausentes.</p>
        </div>
    </div>

    <% if (Request.QueryString["ok"] == "1") { %>
        <div class="aviso aviso-ok" role="status">
            <span aria-hidden="true">&#10003;</span>
            <div>La atención del turno se registró correctamente.</div>
        </div>
    <% } %>

    <div class="kpis">
        <div class="kpi">
            <div class="etiqueta">Turnos asignados</div>
            <div class="valor"><asp:Literal ID="litTotalTurnos" runat="server" Text="0" /></div>
            <div class="detalle">Total histórico</div>
        </div>
        <div class="kpi ambar">
            <div class="etiqueta">Pendientes</div>
            <div class="valor"><asp:Literal ID="litPendientes" runat="server" Text="0" /></div>
            <div class="detalle">Requieren registro</div>
        </div>
        <div class="kpi verde">
            <div class="etiqueta">Presentes</div>
            <div class="valor"><asp:Literal ID="litPresentes" runat="server" Text="0" /></div>
            <div class="detalle">En el periodo consultado</div>
        </div>
        <div class="kpi rojo">
            <div class="etiqueta">Ausentes</div>
            <div class="valor"><asp:Literal ID="litAusentes" runat="server" Text="0" /></div>
            <div class="detalle">En el periodo consultado</div>
        </div>
    </div>

    <div class="tarjeta">
        <div class="tarjeta-cab">
            <h2>Mis turnos</h2>
            <span class="nota"><asp:Literal ID="litMedicoCabecera" runat="server" /></span>
        </div>

        <div class="filtros">
            <div class="fila">
                <div class="campo">
                    <label for="<%= txtBuscarPaciente.ClientID %>">Buscar paciente</label>
                    <asp:TextBox ID="txtBuscarPaciente" runat="server" placeholder="DNI o apellido y nombre..." />
                </div>
                <div class="campo">
                    <label for="<%= ddlEstado.ClientID %>">Estado</label>
                    <asp:DropDownList ID="ddlEstado" runat="server">
                        <asp:ListItem Value="0" Text="Todos" />
                        <asp:ListItem Value="2" Text="Presente" />
                        <asp:ListItem Value="3" Text="Ausente" />
                        <asp:ListItem Value="1" Text="Pendiente" />
                    </asp:DropDownList>
                </div>
                <div class="campo">
                    <label for="<%= txtDesde.ClientID %>">Desde</label>
                    <asp:TextBox ID="txtDesde" runat="server" TextMode="Date" />
                </div>
                <div class="campo">
                    <label for="<%= txtHasta.ClientID %>">Hasta</label>
                    <asp:TextBox ID="txtHasta" runat="server" TextMode="Date" />
                </div>
            </div>
            <div class="botones">
                <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-azul" OnClick="btnFiltrar_Click" />
                <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-secundario" OnClick="btnLimpiar_Click" />
            </div>
        </div>

              <div class="tabla-scroll">
            <asp:Repeater ID="rptTurnos" runat="server" OnItemCommand="rptTurnos_ItemCommand">
                <HeaderTemplate>
                    <table class="grid">
                        <thead>
                            <tr>
                                <th>Fecha</th>
                                <th>Hora</th>
                                <th>Paciente</th>
                                <th>DNI</th>
                                <th>Estado</th>
                                <th>Observación</th>
                                <th class="acciones">Acciones</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td class="principal"><%# Eval("Fecha", "{0:dd/MM/yyyy}") %></td>
                        <td><%# ((TimeSpan)Eval("Hora")).ToString(@"hh\:mm") %></td>
                        <td><%# Eval("Paciente") %></td>
                        <td><%# Eval("DNI") %></td>
                        <td>
                            <span class='<%# ObtenerClaseBadge(Convert.ToInt32(Eval("IdEstadoTurno"))) %>'>
                                <%# Eval("EstadoTurno") %>
                            </span>
                        </td>
                        <td><%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("Observacion"))) ? "-" : Eval("Observacion") %></td>
                        <td class="acciones">
                            <asp:LinkButton ID="lnkRegistrar" runat="server" CssClass="btn-link"
                                CommandName="SeleccionarTurno" CommandArgument='<%# Eval("IdTurno") %>'>
                                Registrar atención
                            </asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>

            <asp:Panel ID="pnlSinTurnos" runat="server" Visible="false" CssClass="aviso" Style="margin: 16px;">
                <div>No se encontraron turnos con los filtros seleccionados.</div>
            </asp:Panel>
        </div>

        <div class="paginador">
            <span class="info"><asp:Literal ID="litInfoPaginador" runat="server" /></span>
            <div class="paginas">
                <asp:LinkButton ID="btnAnterior" runat="server" OnClick="btnAnterior_Click" aria-label="Anterior">&laquo;</asp:LinkButton>
                <asp:Literal ID="litPaginaActual" runat="server" Text="1" />
                <asp:LinkButton ID="btnSiguiente" runat="server" OnClick="btnSiguiente_Click" aria-label="Siguiente">&raquo;</asp:LinkButton>
            </div>
        </div>
    </div>

    <div class="tarjeta" id="registrar-atencion">
        <div class="tarjeta-cab">
            <h2>Registrar atención del turno</h2>
            <span class="nota"><asp:Literal ID="litTurnoSeleccionado" runat="server" Text="Seleccione un turno de la grilla para registrar su atención." /></span>
        </div>
        <div class="tarjeta-cuerpo">
            <asp:HiddenField ID="hfIdTurnoSeleccionado" runat="server" Value="0" />

            <asp:Panel ID="pnlErrorAtencion" runat="server" Visible="false" CssClass="aviso aviso-error" role="alert" Style="margin-bottom: 16px;">
                <div><asp:Literal ID="litErrorAtencion" runat="server" /></div>
            </asp:Panel>
            <div class="fila">
                <div class="campo medio">
                    <label for="<%= ddlResultado.ClientID %>">Resultado del turno <span class="req">*</span></label>
                    <asp:DropDownList ID="ddlResultado" runat="server">
                        <asp:ListItem Value="2" Text="Presente" />
                        <asp:ListItem Value="3" Text="Ausente" />
                    </asp:DropDownList>
                </div>
                <div class="campo">
                    <label for="<%= txtObservacion.ClientID %>">Observación de la consulta</label>
                    <asp:TextBox ID="txtObservacion" runat="server" TextMode="MultiLine" Rows="4" MaxLength="300" />
                    <div class="ayuda">Obligatoria cuando el estado es Presente (máx. 300 caracteres).</div>
                </div>
            </div>
            <div class="botones">
                <asp:Button ID="btnGuardarAtencion" runat="server" Text="Guardar atención" CssClass="btn btn-primario" OnClick="btnGuardarAtencion_Click" />
                <asp:Button ID="btnCancelarAtencion" runat="server" Text="Cancelar" CssClass="btn btn-secundario" OnClick="btnCancelarAtencion_Click" CausesValidation="false" />
            </div>
        </div>
    </div>
</asp:Content>