<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VistaDeClientes.aspx.cs" Inherits="SistemaDeGestionJuridico.Paginas.VistaDeClientes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .oculto {
            display: none;
        }
    </style>


        <input class="form-control me-2" type="search" placeholder="Search" aria-label="Search" />
        <button class="btn btn-outline-primary mt-3" type="submit">Buscar</button>


    <asp:GridView ID="dvgClientes" runat="server" class="table table-striped mt-3" OnSelectedIndexChanged="dvgClientes_SelectedIndexChanged" AutoGenerateColumns="false">

        <Columns>
            <asp:BoundField HeaderText="id" DataField="id" HeaderStyle-CssClass="oculto" ItemStyle-CssClass="oculto" />
            <asp:BoundField HeaderText="Dni" DataField="dni" />
            <asp:BoundField HeaderText="Nombre" DataField="Nombre" />
            <asp:BoundField HeaderText="Apellido" DataField="Apellido" />
            <asp:CommandField ShowSelectButton="true" SelectText="Seleccionar" HeaderText="Seleccionar" />

        </Columns>

    </asp:GridView>
    <asp:Button ID="AgregarCliente" runat="server" Text="Agregar Nuevo"  OnClick="AgregarCliente_Click1" />
</asp:Content>
