<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MiProfile.aspx.cs" Inherits="SistemaDeGestionJuridico.MiProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Mi Perfil</h1>
    <div class="col-md-4">

        <div class="mb-3 row">
            <label for="staticEmail" class="col-sm-2 col-form-label">Email</label>
            <div class="col-sm-10">
                <input type="text" readonly class="form-control-plaintext" id="staticEmail" runat="server" value="email@example.com">
            </div>
            <label for="staticNombre" class="col-sm-2 col-form-label" >Nombre</label>
            <div class="col-sm-10">
                <input type="text" readonly class="form-control-plaintext" id="nombre" runat="server" value="email@example.com">
            </div>
            <label for="staticApellido" class="col-sm-2 col-form-label">apellido</label>
            <div class="col-sm-10">
                <input type="text" readonly class="form-control-plaintext" id="apellido" runat="server" value="email@example.com">
            </div>
        </div>
    </div>
    <div class="col-md-4">

        <div class="mb-3">
            <label for="formFile" class="form-label">Foto de perfil</label>
            <input class="form-control mt-3" type="file" id="fotoPerfil" runat ="server">
            <asp:Image ID="PerfilImagen" CssClass="card-img mt-4 shadow-lg " runat="server" />
            <asp:Button ID="BotonGuardar1" runat="server" Text="Guardar" OnClick="BotonGuardar1_Click" CssClass="btn btn-primary mt-4" />
        </div>


    </div>

</asp:Content>
