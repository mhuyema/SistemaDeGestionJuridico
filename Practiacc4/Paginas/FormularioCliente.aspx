<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FormularioCliente.aspx.cs" Inherits="Web.FormularioCliente" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <div class="row">
            <div class="col-6">
                <div>
                    <h1 class="card-title" style ="padding: 5px 5px 15px 5px">Registro</h1>
                </div>
                <div class="mb-3">
                    <label for="formDireccionDeEmail" class="form-label">Ingrese su email</label>
                    <asp:TextBox ID="emailAdress" type="email" class="form-control" placeholder="name@example.com"  runat="server"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label for="Nombre" class="form-label">Ingrese su nombre</label>
                    <asp:TextBox ID="nombreCliente" class="form-control" placeholder="Nombre"  runat="server"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label for="formApellidoCliente" class="form-label">Ingrese su apellido</label>
                    <asp:TextBox ID="ApellidoCliente" class="form-control" placeholder="Apellido"  runat="server"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label for="formDireccionCliente" class="form-label">Ingrese su direccion</label>
                    <asp:TextBox ID="DireccionCliente" class="form-control" runat="server" placeholder="Direccion"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label for="formTelefonoCLiente" class="form-label">Ingrese su numero de telefono</label>
                    <asp:TextBox ID="TelefonoCliente" class="form-control" runat="server" placeholder="Telefono"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label for="exampleFormControlTextarea1" class="form-label">¿Como nos conocio?</label>
                    <asp:TextBox ID="DescripcionDeComoNosConocio" class="form-control" runat="server" rows="3" ></asp:TextBox>
                </div>
                <div class="mb-3">
                    <asp:Button ID="Button1" class="btn btn-primary" type="submit" runat="server" OnClick="Button1_Click" Text="Enviar" />
                    <a href ="Default.aspx" class="btn btn-secundary" style ="padding-left: 10px">Cancelar</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
