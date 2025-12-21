<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AltaEstudio.aspx.cs" Inherits="SistemaDeGestionJuridico.Paginas.AltaEstudio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card">
        <div class="card-header">
            Alta de Estudio
        </div>
        <div class="card-body mt-5">
            <h5 class="card-title">Ingrese el nombre del estudio</h5>
        <asp:TextBox CssClass="form-control" Rows="3" ID="NombreEstudio" runat="server"></asp:TextBox>
            <asp:Button ID="CrearEstudio" CssClass="btn btn-outline-primary mt-5" Onclick="CrearEstudio_Click" runat="server" Text="Crear Estudio" />
        </div>
    </div>

</asp:Content>
