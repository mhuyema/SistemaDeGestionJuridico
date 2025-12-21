<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PanelMiEstudio.aspx.cs" Inherits="SistemaDeGestionJuridico.MiEstudio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="card-title align-content-lg-center">Panel de Control</h1>
    
    <div>
    <asp:Label ID="EstudioBienvenida" runat="server" ></asp:Label>
    </div>



    
    <div class="mb-3 mt-5" >
        <div class="list-group">
            <a href="PanelClientes.aspx" class="list-group-item list-group-item-action active" aria-current="true">
                <div class="d-flex w-100 justify-content-between">
                    <h5 class="mb-1">Mis Clientes</h5>
                    <small>3 days ago</small>
                </div>
                <p class="mb-1">El espacio para gestionar los clientes de tu estudio</p>
                <small>Alta,baja,modificacion de clientes</small>

            </a>


            <a href="PanelCasos.aspx" class="list-group-item list-group-item-action">
                <div class="d-flex w-100 justify-content-between">
                    <h5 class="mb-1">Mis casos</h5>
                    <small class="text-body-secondary">3 days ago</small>
                </div>
                <p class="mb-1">Mantenete al tanto de los casos de tu estudio.</p>
                <small class="text-body-secondary">Movimientos, historial y demas.</small>
            </a>


            <a href="PanelEmpleados.aspx" class="list-group-item list-group-item-action">
                <div class="d-flex w-100 justify-content-between">
                    <h5 class="mb-1">Mi Equipo</h5>
                    <small class="text-body-secondary">3 days ago</small>
                </div>
                <p class="mb-1">Todos los miembros de tu equipo en un solo lugar</p>
                <small class="text-body-secondary">Rendimiento, seguimiento y mas.</small>
            </a>


        </div>

    </div>

</asp:Content>
