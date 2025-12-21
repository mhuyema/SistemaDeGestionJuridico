<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AltaEmpleado.aspx.cs" Inherits="SistemaDeGestionJuridico.Paginas.AltaEmpleado" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card text-bg-secondary mb-3" id="FormularioDeAltaCLiente" style="max-width: 50rem;">

    <%--            public int Sueldo {  get; set; }
        public Areas Area {  get; set; }

        public ICategoria CategoriaEmpleado { get; set; }

        public int IdCategoria{get; set; }

        public int IdArea {  get; set; }

        public int Iduser { get; set; }--%>
        <div class="card-header">Alta Empleado</div>
        <div class="card-body">
            <h5 class="card-title mb-4">Ingrese un cliente nuevo</h5>

            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">Nombre</label>
                <asp:TextBox class="form-control" Rows="3" ID="NombreEmpleado" runat="server"></asp:TextBox>
            </div>


            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">Apellido</label>
                <asp:TextBox class="form-control" Rows="3" ID="ApellidoEmpleado" runat="server"></asp:TextBox>
            </div>



            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">Direccion</label>
                <asp:TextBox class="form-control" Rows="3" ID="DireccionEmpleado" runat="server"></asp:TextBox>
            </div>


            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">Telefono</label>
                <asp:TextBox class="form-control" TextMode="Number" Rows="3" ID="Telefono" runat="server"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">Sueldo</label>
                <asp:TextBox class="form-control" TextMode="Number" Rows="3" ID="Sueldo" runat="server"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label for="exampleFormControlTextarea1" class="form-label">DNI</label>
                <asp:TextBox class="form-control" TextMode="Number" Rows="3" ID="DNI" runat="server"></asp:TextBox>
            </div>
            <div class ="mb-3">



            <asp:DropDownList ID="Categorias" runat="server" CssClass="dropdown-toggle mt-4">  

                <asp:ListItem Text="Junior" Value="1"></asp:ListItem>

                <asp:ListItem Text="SemiSenior" Value="2"></asp:ListItem>

                <asp:ListItem Text="Senior" Value="3"></asp:ListItem>

            </asp:DropDownList>



            </div>

            <div class="mb-3">




            <asp:DropDownList ID="Area" runat="server" CssClass="dropdown-toggle mt-4 mt-4">  
                <asp:ListItem Text="Recursos Humanos"  Value="1"></asp:ListItem>

                <asp:ListItem Text="Administracion" Value="2"></asp:ListItem>

                <asp:ListItem Text="Legales" Value="3" ></asp:ListItem>

                <asp:ListItem Text="Marketing" Value="4"></asp:ListItem>

            </asp:DropDownList>


            <div class="mb-3">


            <asp:Button ID="DarDeAlta" CssClass="btn btn-dark mt-5 " runat="server" Text="Dar de Alta" OnClick="DarDeAlta_Click" />

            </div>

            <div class="mb-3">

            </div>



            </div>

        </div>

    </div>
</asp:Content>
