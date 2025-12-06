<%@ Page Title="Contacto" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="Web.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">
         
       
       <div class="row row-cols-1 row-cols-md-2 g-4"> 
           <div = "col: 1"> </div>
        <div = "col">
            <h2 id="title"><%: Title %>.</h2>
        </div>
        <div = "col: 2"></div>
           </div>
        <h3>Tu pagina de contacto.</h3>
        <address>
            Calle 7 numero 4850<br />
            Berazategui, Provincia de Buenos Aires<br />
            <abbr title="Phone">Telefono</abbr>
            1138915444
        </address>

        <address>
            <asp:LinkButton ID="LinkButton1" runat="server">matiasdhuyema@gmail.com</asp:LinkButton>
        </address>
             
    </main>
</asp:Content>
