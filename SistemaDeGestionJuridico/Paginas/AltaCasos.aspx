<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AltaCasos.aspx.cs" Inherits="SistemaDeGestionJuridico.Paginas.IngresoDeCasos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card text-bg-light mb-3" style="max-width: 50rem;">
        <div class="card-header">Alta de Casos</div>
        <div class="card-body">
            <h5 class="card-title mb-4">Ingrese un caso nuevo</h5>

            <div class="mb-3">
                <label class="form-label">Nombre</label>
                <asp:TextBox class="form-control" ID="Nombre" runat="server"></asp:TextBox>
            </div>
            <div class="mb-3">

                <asp:Button ID="SeleccionarCliente" runat="server" Text="Seleccionar Cliente" OnClick="SeleccionarCliente_Click" />

            </div>
            <div class="mb-3">

                <asp:GridView ID="DVGcLIENTES" runat="server" Visible="false" OnSelectedIndexChanged="DVGcLIENTES_SelectedIndexChanged" AutoGenerateColumns="false">
                    <Columns>
                        <asp:BoundField HeaderText="Nombre" DataField="Nombre" />
                        <asp:BoundField HeaderText="Apellido" DataField="Apellido" />
                        <asp:BoundField HeaderText="Id" DataField ="id" />
                    </Columns>

                </asp:GridView>



            </div>
            <asp:Button ID="SeleccionarEmpleadoResponsable" runat="server" Text="Seleccionar Empleado Responsable" OnClick="SeleccionarEmpleadoResponsable_Click" />
            <div class="mb-3">
                <label class="form-label">Juzgado o Tribunal</label>
                <asp:TextBox class="form-control" ID="JuzgadoTribunal" runat="server"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label class="form-label">Numero Expediente</label>
                <asp:TextBox class="form-control" ID="NumeroExpediente" runat="server"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label class="form-label">Jurisdiccion</label>
                <asp:TextBox class="form-control" ID="Jurisdiccion" runat="server"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label class="form-label">Abogado Responsable</label>
                <asp:TextBox class="form-control" ID="Responsable" runat="server"></asp:TextBox>
            </div>

            <div class="form-floating">
                <asp:Label ID="Label1" runat="server" Text="Descripcion"></asp:Label>
                <asp:TextBox class="form-control textarea-auto-expand" oninput="autoExpand(this)" placeholder="Describa el caso aqui" ID="descripcionDelCaso" runat="server"></asp:TextBox>
            </div>

            <div>
                <asp:Button ID="RegistrarCaso" CssClass="btn btn-outline-info mt-5" runat="server" Text="Registrar Caso" />
            </div>
        </div>
    </div>



</asp:Content>

