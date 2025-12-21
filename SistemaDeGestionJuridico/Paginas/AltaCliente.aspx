<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AltaCliente.aspx.cs" Inherits="SistemaDeGestionJuridico.Paginas.AltaCliente" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    <div class="card text-bg-secondary mb-3" id="FormularioDeAltaCLiente" style="max-width: 50rem;">
        <div class="card-header">Alta de Cliente</div>
        <div class="card-body">
            <h5 class="card-title mb-4">Ingrese un cliente nuevo</h5>

            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">Nombre</label>
                <asp:TextBox  class="form-control" rows="3" ID="NombreCliente" runat="server"></asp:TextBox>
            </div>


            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">Apellido</label>
                <asp:TextBox  class="form-control" rows="3" ID="ApellidoCliente" runat="server"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">Email</label>
                <asp:TextBox  class="form-control" type="email" Rows="3" ID="EmailCliente" runat="server"></asp:TextBox>
            </div>



            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">Direccion</label>
                <asp:TextBox  class="form-control" rows="3" ID="DireccionCliente" runat="server"></asp:TextBox>
            </div>


            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">Telefono</label>
                <asp:TextBox  class="form-control" TextMode="Number" rows="3" ID="Telefono" runat="server"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">DNI</label>
                <asp:TextBox  class="form-control" TextMode="Number" rows="3" ID="DNI" runat="server"></asp:TextBox>
            </div>

  

            <asp:Button ID="DarDeAlta" CssClass="btn btn-dark mt-5 " runat="server" OnClick="DarDeAlta_Click" Text="Dar de Alta" />

            </div>

        </div>

</asp:Content>
