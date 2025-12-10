<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FormsEmpleado.aspx.cs" Inherits="Practiacc4.FormsEmpleado" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <section>

        <h1 class ="card-title align-content-center btn-light"> Alta de Empleado</h1>

       
        
        <div class="mb-3">

            <asp:Label ID="Titulo1" runat="server" Text="Label" class="form-label">Direccion de Email</asp:Label>

            <asp:TextBox ID="email1" type="email" class="form-control" placeholder="name@example.com" runat="server" ></asp:TextBox>


        </div>
        <div class="mb-3">

            <label for="exampleFormControlTextarea1" class="form-label">Nombre</label>

            
            <asp:TextBox ID="Nombre" class="form-control" rows="3"  runat="server"></asp:TextBox>

            </div>
        <div class="mb-3">

            <label for="exampleFormControlTextarea1" class="form-label">DNI</label>

            
            <asp:TextBox ID="DNI" class="form-control" rows="3"  runat="server"></asp:TextBox>

            </div>

        <div class="mb-3">

            <label for="exampleFormControlTextarea1" class="form-label">Apellido</label>

            
            <asp:TextBox ID="Apellido" class="form-control" rows="3"  runat="server"></asp:TextBox>

            </div>

        <div class="mb-3">

            <label for="exampleFormControlTextarea1" class="form-label">Numero de Telefono</label>

            
            <asp:TextBox ID="NumeroDeTelefono" class="form-control" rows="3"  runat="server"  type ="number"></asp:TextBox>

            </div>

        <div class="mb-3">

            <label for="exampleFormControlTextarea1" class="form-label">Direccion</label>

            
            <asp:TextBox ID="Direccion" class="form-control" rows="3"  runat="server"  type ="number"></asp:TextBox>

            </div>

        <div class= "col-2">

            <label for="exampleFormControlTextarea1" class="card-title align-content-center" style ="padding: 10px" >Categoria Empleado</label>
            <asp:DropDownList ID="ListaDeCategorias" CssClass="btn btn-outline-dark dropdown-toggle  mt-2" runat="server">
      <%--          <asp:ListItem Text ="JUNIOR" ></asp:ListItem>
                <asp:ListItem Text ="SEMISENIOR"  ></asp:ListItem>
                <asp:ListItem Text ="SENIOR"  > </asp:ListItem> --%>
            </asp:DropDownList>

            </div>

        <div class= "col-2">

            <label for="exampleFormControlTextarea1" class="card-title align-content-center" style ="padding: 10px" >Area de trabajo</label>
            <asp:DropDownList ID="ListaDeAreas" CssClass="btn btn-succes dropdown-toggle  mt-2" runat="server">
                <asp:ListItem Text ="RECURSOS HUMANOS" ></asp:ListItem>
                <asp:ListItem Text ="LEGALES"  ></asp:ListItem>
                <asp:ListItem Text ="ADMINISTRATIVOS"  > </asp:ListItem> 
            </asp:DropDownList>

            </div>

        <div class ="col 2">

            <asp:Button ID="EnviarFormulario" CssClass="btn btn-outline-primary mt-4" runat="server" OnClick="EnviarFormulario_Click" Text="Enviar" />

        </div>




    </section>

</asp:Content>
