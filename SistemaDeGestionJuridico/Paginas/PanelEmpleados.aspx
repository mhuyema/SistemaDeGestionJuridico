<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PanelEmpleados.aspx.cs" Inherits="SistemaDeGestionJuridico.Paginas.PanelEmpleados" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    <h1 class="card-title">Realize una accion</h1>
    <div class="card mb-5 mt-5" style="max-height: 350px;">
        <asp:ImageButton ID="listarEmpleado" CssClass="card-img-bottom w-100" OnClick="listarEmpleado_Click" src="../Images/VEREMPLEADOS.png" runat="server" />
        <div class="card-body">
            <h5 class="card-title">Ver Miembros del equipo</h5>
            <p class="card-text">Acceso a contactos, historial de servicios y detalles de expedientes. Gestión confidencial de la cartera legal.</p>
            <p class="card-text"><small class="text-body-secondary">Ver Todos</small></p>
        </div>
    </div>


    <div class="card mt-5" style="max-height: 350px;">
        <asp:ImageButton ID="DarDeAltaEmpleado" CssClass="card-img-bottom w-100" OnClick="DarDeAltaEmpleado_Click" src="../Images/ContratarEmpleado.png" runat="server" />
        <div class="card-body">
            <h5 class="card-title">Dar de Alta Empleado</h5>
            <p class="card-text">Registro de Nuevo Cliente/Asunto. Inicie el proceso de creación de expediente, recopilación de datos de contacto y asignación inicial del caso.</p>
            <p class="card-text"><small class="text-body-secondary">Nuevo cliente</small></p>
        </div>

    </div>
</asp:Content>
