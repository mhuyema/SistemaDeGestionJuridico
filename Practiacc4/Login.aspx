<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Practiacc4.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row">
        <div class="col-3">
            <h1>Iniciar Sesion</h1>

        </div>


    </div>

    <div class="row">

        <div class="mb-3 ">
            <label for="exampleFormControlInput1" class="form-label">Email</label>

            <asp:TextBox I type="email" class="form-control" ID="emailText" placeholder="name@example.com" runat="server"></asp:TextBox>
        </div>

        <div class="row g-3">

            <div>

                <label for="inputPassword6">Contraseña</label>
            </div>

            <div>

                <asp:TextBox type="password" ID="passText" class="form-control" runat="server"></asp:TextBox>

            </div>

            <div>

                <span id="passwordHelpInline" class="form-text">Must be 8-20 characters long.
                </span>
            </div>
        </div>

        <div  class ="col-2">

            <asp:Button ID="EnviarLogin" CssClass ="btn btn-secondary" OnClick="EnviarLogin_Click" runat="server" Text="Ingresar" />

        </div>









    </div>

</asp:Content>
