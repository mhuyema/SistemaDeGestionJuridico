<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VistaDeCasos.aspx.cs" Inherits="SistemaDeGestionJuridico.Paginas.VistaDeCasos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:GridView ID="dvgAutos" runat="server" class="table table-striped mt-3" OnSelectedIndexChanged="dvgAutos_SelectedIndexChanged" AutoGenerateColumns="false">


    <Columns>
        <asp:BoundField HeaderText="NUMERO DE EXPEDIENTE" DataField="NumeroDeExpediente" HeaderStyle-CssClass="oculto" ItemStyle-CssClass="oculto" />
        <asp:BoundField HeaderText="DESCRIPCION GENERAL" DataField="DescripcionGeneral" />
        <asp:BoundField HeaderText="ID CLIENTE" DataField="idCliente" />
        <asp:BoundField HeaderText="JUZGADO O TRIBUNAL" DataField="JuzgadoOTribunal" />


        <asp:CommandField ShowSelectButton="true" SelectText="Seleccionar" HeaderText="Seleccionar" />

    </Columns>



</asp:GridView>
<div class="mb-3 mt-5">

    <asp:Button runat="server" Text="Agregar Empleado" CssClass="btn btn-primary" OnClick="AgregarAuto_Click" ID ="AgregarAuto" />
    </div>
</asp:Content>
