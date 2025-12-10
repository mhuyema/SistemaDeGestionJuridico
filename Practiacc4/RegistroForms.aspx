<%@ Page Title="Registro" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RegistroForms.aspx.cs" Inherits="Practiacc4.RegistroForms" %>

<asp:Content ID="ContentFormulario" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row">
        <div class="col-3">
            <h1>Registrarse</h1>
        </div>
    </div>

    <div class="row">

        <div class="mb-3 ">
            <label for="exampleFormControlInput1" class="form-label">Email</label>
            <asp:TextBox type="email" class="form-control" ID="emailtext" placeholder="name@example.com" runat="server"></asp:TextBox>
        </div>

        <div class="row g-3">
            <div>
                <label for="inputPassword6">Contraseña</label>
            </div>
            <div>
                <asp:TextBox type="password" ID="passingresada" class="form-control" runat="server"></asp:TextBox>
            </div>
            <div>
                <span id="passwordHelpInline" class="form-text">Must be 8-20 characters long.
                </span>
            </div>
        </div>

        <div class="col-2">
            <asp:Button ID="EnviarLogin" CssClass="btn btn-secondary" OnClick="EnviarLogin_Click1" runat="server" Text="Ingresar" />
        </div>

    </div>

</asp:Content>
