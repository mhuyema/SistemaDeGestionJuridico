<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Registrate.aspx.cs" Inherits="SistemaDeGestionJuridico.Registrate" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card border-dark mb-10" style="max-width: 50rem; align-content: center;">
        <div class="card-header">Registra tu perfil</div>
        <div class="card-body">
            <h5 class="card-title">Bienvenido</h5>


            <div class="mb-3">
                <label for="exampleFormControlInput1" class="form-label">Email</label>
                <asp:TextBox type="email" class="form-control" ID="emailIngresado" placeholder="name@example.com" runat="server"></asp:TextBox>

            </div>

            <label for="inputPassword5" class="form-label">Contraseña</label>
            <asp:TextBox type="password" ID="passIngresada" class="form-control" aria-describedby="passwordHelpBlock" runat="server"></asp:TextBox>


            <div id="passwordHelpBlock" class="form-text">
                Tu contraseña debe tener entre 8 y 20 caracteres, incluir letras y números, y no puede contener espacios, caracteres especiales ni emojis.           
            </div>



            <div class="form-check form-switch mb-3">
                <asp:CheckBox ID="EsAdmin" type="radio" runat="server"/>
                <label class="form-check-label" for="checkNativeSwitch">
                    Perfil De Administrador
                </label>
            </div>

            <div>

                <asp:Button class="btn btn-primary mt-3" OnClick="EnviarRegistro_Click" ID="EnviarRegistro" runat="server" Text="Enviar" />

            </div>

            <div class="alert alert-warning d-flex align-items-center mt-3" role="alert" visible="false" id="AlertError" runat="server">
                <svg xmlns="http://www.w3.org/2000/svg" class="bi flex-shrink-0 me-2" viewBox="0 0 16 16" role="img" aria-label="Warning:" width="24" height="24">
                    <path d="M8.982 1.566a1.13 1.13 0 0 0-1.96 0L.165 13.233c-.457.778.091 1.767.98 1.767h13.713c.889 0 1.438-.99.98-1.767L8.982 1.566zM8 5c.535 0 .954.462.9.995l-.35 3.507a.552.552 0 0 1-1.1 0L7.1 5.995A.905.905 0 0 1 8 5zm.002 6a1 1 0 1 1 0 2 1 1 0 0 1 0-2z" />
                </svg>
                <div>
                    <asp:Label ID="LabelError" Visible="false" runat="server" Text="Label"></asp:Label>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
