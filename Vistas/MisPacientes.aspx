<%@ Page Title="Mis pacientes - Clínica San Rafael" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MisPacientes.aspx.cs" Inherits="Vistas.MisPacientes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Contenido" runat="server">

    <div class="migas"><a href="MisTurnos.aspx">Inicio</a> / Mis pacientes</div>

    <div class="titulo-pagina">
        <div>
            <h1>Mis pacientes</h1>
            <p>Pacientes que tienen o tuvieron turnos con el profesional.</p>
        </div>
    </div>

    <div class="tarjeta">
        <div class="tarjeta-cab">
            <h2>Pacientes atendidos</h2>
            <asp:Label ID="lblRegistros" runat="server" CssClass="nota" />
        </div>

        <div class="filtros">
            <div class="fila">
                <div class="campo">
                    <asp:Label ID="lblBuscar" runat="server" AssociatedControlID="txtBuscar" Text="Buscar" />
                    <asp:TextBox ID="txtBuscar" runat="server" placeholder="DNI, apellido o nombre..." />
                </div>
                <div class="campo">
                    <asp:Label ID="lblUltimoTurno" runat="server" AssociatedControlID="ddlUltimoTurno" Text="Último turno" />
                    <asp:DropDownList ID="ddlUltimoTurno" runat="server">
                        <asp:ListItem Text="Todos" Value="" />
                        <asp:ListItem Text="Este mes" Value="ESTE" />
                        <asp:ListItem Text="Mes anterior" Value="ANTERIOR" />
                    </asp:DropDownList>
                </div>
                <div class="acciones-filtro">
                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-azul" OnClick="btnBuscar_Click" />
                    <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CssClass="btn btn-secundario" CausesValidation="false" OnClick="btnLimpiar_Click" />
                </div>
            </div>
        </div>

        <div class="tabla-scroll">
            <asp:GridView ID="gvMisPacientes" runat="server"
                AutoGenerateColumns="false"
                CssClass="grid"
                GridLines="None"
                UseAccessibleHeader="true"
                ShowHeaderWhenEmpty="true"
                EmptyDataText="No se encontraron pacientes."
                DataKeyNames="DNI"
                AllowPaging="true"
                PageSize="8"
                OnPageIndexChanging="gvMisPacientes_PageIndexChanging">
                <Columns>
                    <asp:BoundField DataField="DNI" HeaderText="DNI" ItemStyle-CssClass="principal" />
                    <asp:BoundField DataField="Paciente" HeaderText="Paciente" />
                    <asp:BoundField DataField="Sexo" HeaderText="Sexo" />
                    <asp:BoundField DataField="Localidad" HeaderText="Localidad" />
                    <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                    <asp:BoundField DataField="CantidadTurnos" HeaderText="Turnos" />
                    <asp:TemplateField HeaderText="Último turno">
                        <ItemTemplate><%# ((DateTime)Eval("UltimoTurno")).ToString("dd/MM/yyyy HH:mm") %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Acciones" HeaderStyle-CssClass="acciones" ItemStyle-CssClass="acciones">
                        <ItemTemplate>
                            <asp:HyperLink ID="lnkVerTurnos" runat="server" CssClass="btn-link" Text="Ver turnos"
                                NavigateUrl='<%# "MisTurnos.aspx?dni=" + Eval("DNI") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

        <div class="paginador">
            <asp:Label ID="lblResumen" runat="server" CssClass="info" />
        </div>
    </div>

</asp:Content>
