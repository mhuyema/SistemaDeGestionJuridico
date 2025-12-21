<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VistaDeEmpleados.aspx.cs" Inherits="SistemaDeGestionJuridico.Paginas.VistaDeEmpleados" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:GridView ID="dvgEmpleados" runat="server" class="table table-striped mt-3" OnSelectedIndexChanged="dvgEmpleados_SelectedIndexChanged" AutoGenerateColumns="false">

        <Columns>
            <asp:BoundField HeaderText="id" DataField="id" HeaderStyle-CssClass="oculto" ItemStyle-CssClass="oculto" />
            <asp:BoundField HeaderText="Dni" DataField="dni" />
            <asp:BoundField HeaderText="Nombre" DataField="Nombre" />
            <asp:BoundField HeaderText="Apellido" DataField="Apellido" />
            <asp:BoundField HeaderText ="Categoria" DataField ="CategoriaEmpleadoNombre" />
            <asp:BoundField HeaderText ="Area" DataField ="NombreArea" />

            <asp:CommandField ShowSelectButton="true" SelectText="Seleccionar" HeaderText="Seleccionar" />

        </Columns>



    </asp:GridView>
    <div class="mb-3 mt-5">

        <asp:Button runat="server" Text="Agregar Empleado" CssClass="btn btn-primary" OnClick="AgregarEmpleado_Click" ID ="AgregarEmpleado" />
    </div>
</asp:Content>
