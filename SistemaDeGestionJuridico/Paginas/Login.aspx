<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SistemaDeGestionJuridico.Login" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card border-dark mb-10" style="max-width:  50rem; align-content: center;">
        <div class="card-header">Iniciar Sesion</div>
        <div class="card-body">
            <h5 class="card-title">Bienvenido</h5>


            <div class="mb-3">
                <label for="exampleFormControlInput1" class="form-label">Email</label>
                <asp:TextBox type="email" class="form-control" ID="emailText" placeholder="name@example.com" runat="server"></asp:TextBox>

            </div>

            <label for="inputPassword5" class="form-label">Contraseña</label>
            <asp:TextBox type="password" ID="contraseña" class="form-control" aria-describedby="passwordHelpBlock" runat="server"></asp:TextBox>


            <div id="passwordHelpBlock" class="form-text">
                Tu contraseña debe tener entre 8 y 20 caracteres, incluir letras y números, y no puede contener espacios, caracteres especiales ni emojis.           
            </div>

            <div>

                <asp:Button class="btn btn-primary mt-3" ID="EnviarLogin" OnClick="EnviarLogin_Click" runat="server" Text="Enviar" />

            </div>

            <div>

                <asp:Label ID="LabelError" runat="server"  Visible="false"  Text="Label"></asp:Label>
            </div>

        </div>
    </div>






</asp:Content>
