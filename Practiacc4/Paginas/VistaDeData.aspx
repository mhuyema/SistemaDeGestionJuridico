<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VistaDeData.aspx.cs" Inherits="Practiacc4.VistaDeData" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:GridView ID="listarPersona" CssClass="table table-striped table-hover" OnSelectedIndexChanged="listarPersona_SelectedIndexChanged" AutogenerateColumns="false" runat="server"> 
        <Columns>
            <asp:BoundField HeaderText ="email" DataField ="email" />
            <asp:BoundField HeaderText ="telefono" DataField ="telefono" />
            <asp:CommandField HeaderText ="Baja" ShowSelectButton="true" ControlStyle-CssClass="btn btn-outline-danger" SelectText="Borrar"/>
        </Columns>
    </asp:GridView> 
    <a class="btn btn-primary" href="FormularioCliente.aspx" role="button">Agregar nuevo cliente</a>

</asp:Content>
