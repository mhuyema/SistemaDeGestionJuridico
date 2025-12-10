<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FormsCategorias.aspx.cs" Inherits="Practiacc4.FormsCategorias" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    <h1 class="card-title btn-light">Alta de Categoría</h1>

    <!-- SUELDO -->
    <div class="mb-3">
        <label class="form-label">Sueldo</label>
        <asp:TextBox
            ID="Sueldo"
            CssClass="form-control"
            TextMode="Number"
            runat="server">
        </asp:TextBox>
    </div>

    <!-- CATEGORÍA -->
    <div class="col-3">
        <label class="form-label">Categoría Empleado</label>

        <asp:DropDownList
            ID="ListaDeCategorias"
            CssClass="form-select mt-2"
            runat="server">
            <asp:ListItem Text="JUNIOR" Value="1" />
            <asp:ListItem Text="SEMISENIOR" Value="2" />
            <asp:ListItem Text="SENIOR" Value="3" />
        </asp:DropDownList>
    </div>

    <!-- BOTÓN -->
    <div class="col-3">
        <asp:Button
            ID="EnviarFormulario"
            CssClass="btn btn-outline-primary mt-4"
            runat="server"
            Text="Enviar"
            OnClick="EnviarFormulario_Click" />
    </div>




</asp:Content>
