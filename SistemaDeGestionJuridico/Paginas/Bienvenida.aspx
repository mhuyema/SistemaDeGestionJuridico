<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Bienvenida.aspx.cs" Inherits="SistemaDeGestionJuridico.Paginas.Bienvenida" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="card mt-5" style="width: 30rem;">
        <img src="../Images/nuevoestudioJuridico.png" class="card-img-top" alt="...">
        <div class="card-body">
            <h5 class="card-title">Crear Estudio Juridico</h5>
            <p class="card-text">Un nuevo espacio para administrar tu negocio</p>
            <a href="AltaEstudio.aspx" class="btn btn-primary">Crear Estudio</a>
        </div>
    </div>


    <div class="card mt-5" style="width: 30rem;">
        <img src="../Images/estudioJuridicoNuevo.png" class="card-img-top" alt="...">
        <div class="card-body">
            <h5 class="card-title">Unirme a equipo</h5>
            <p class="card-text"> Encontra a tus compañeros del dia a dia en la plataforma.</p>
            <a href="#" class="btn btn-primary">Unirme con codigo</a>
        </div>
    </div>
</asp:Content>
