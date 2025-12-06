<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Web.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Pagina de Inicio</h1>


    <asp:Label ID="textoDeBienvenida" cssClass="form-label" runat="server" Text=""></asp:Label>
    <asp:LinkButton ID="IniciarSEsion" runat="server" OnClick ="IniciarSEsion_Click">Iniciar Sesion</asp:LinkButton>

  
</asp:Content>
