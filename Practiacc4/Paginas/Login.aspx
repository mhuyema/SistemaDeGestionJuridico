<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Web._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <div class="row">
            <div class="col 2 "></div>
            <div class="col">

                <h1>Iniciar Sesion</h1>

            </div>

            <div class="col 2"></div>

        </div>

        <div class="row">
            <div class="col 2"></div>
            <div class="col">

                <div class="mb-3">
                    <label for="exampleInputEmail1" class="form-label">Email address</label>
                    <asp:TextBox ID="Email" CssClass="form-control" runat="server" aria-describedby="emailHelp" type="email" ></asp:TextBox>
                    <div id="emailHelp" class="form-text">Recuerda nunca revelear tu contraseña.</div>
                </div>
                <div class="mb-3">
                    <label for="exampleInputPassword1" class="form-label">Password</label>
                    <asp:TextBox ID="textPassword" CssClass="form-control" runat="server" type="password" ></asp:TextBox>
                </div>

                <asp:Button ID="BotonEntra" CssClass="btn btn-primary" runat="server" OnClick="BotonEntra_Click" Text="Entrar" />
            </div>
            <div class="col 2"></div>
        </div>
        <asp:Label ID="RespuestaAcontraseña" runat="server"  Cssclass="form-label" Text=""></asp:Label>

    </main>

</asp:Content>
