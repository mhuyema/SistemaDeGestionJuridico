<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PerfilEmpleado.aspx.cs" Inherits="SistemaDeGestionJuridico.Paginas.PerfilEmpleado" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h1>Perfil de Empleado </h1>

    <div class="mb-3 row mt-5">
        <label for="staticEmail" class="col-sm-2 col-form-label">Nombre</label>
        <div class="col-sm-10">
            <asp:Label ID="Nombre" type="text" readonlyclass="form-control-plaintext" runat="server"></asp:Label>

        </div>
    </div>


    <div class="mb-3 row">
        <label for="staticEmail" class="col-sm-2 col-form-label">Apellido</label>
        <div class="col-sm-10">
            <asp:Label ID="Apellido" type="text" readonlyclass="form-control-plaintext" runat="server"></asp:Label>

        </div>
    </div>


    <div class="mb-3 row">
        <label for="staticEmail" class="col-sm-2 col-form-label">Dni</label>
        <div class="col-sm-10">
            <asp:Label ID="Dni" type="text" readonlyclass="form-control-plaintext" runat="server"></asp:Label>

        </div>
    </div>


    <div class="mb-3 row">
        <label for="staticEmail" class="col-sm-2 col-form-label">Direccion</label>
        <div class="col-sm-10">
            <asp:Label ID="Direccion" type="text" readonlyclass="form-control-plaintext" runat="server"></asp:Label>

        </div>
    </div>


    <div class="mb-3 row">
        <label for="staticEmail" class="col-sm-2 col-form-label">Telefono</label>
        <div class="col-sm-10">
            <asp:Label ID="Telefono" type="text" readonlyclass="form-control-plaintext" runat="server"></asp:Label>

        </div>
    </div>


    <div class="mb-3 row">
        <label for="staticEmail" class="col-sm-2 col-form-label">Email</label>
        <div class="col-sm-10">
            <asp:Label ID="email" type="text" readonlyclass="form-control-plaintext" runat="server"></asp:Label>
        </div>
    </div>


    <div class="mb-3 row">
        <label for="staticEmail" class="col-sm-2 col-form-label">Categoria</label>
        <div class="col-sm-10">
            <asp:Label ID="Categoria" type="text" readonlyclass="form-control-plaintext" runat="server"></asp:Label>
        </div>
    </div>


    <div class="mb-3 row">
        <label for="staticEmail" class="col-sm-2 col-form-label">Sueldo Actual</label>
        <div class="col-sm-10">
            <asp:Label ID="SueldoActual" type="text" readonlyclass="form-control-plaintext" runat="server"></asp:Label>
        </div>
    </div>


    <div class="mb-3 row">
        <label for="staticEmail" class="col-sm-2 col-form-label">Area Laboral</label>
        <div class="col-sm-10">
            <asp:Label ID="AreaLaboral" type="text" readonlyclass="form-control-plaintext" runat="server"></asp:Label>
        </div>
    </div>



</asp:Content>
