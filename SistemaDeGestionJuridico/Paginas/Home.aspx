<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="SistemaDeGestionJuridico.Home" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h1 class="badge text-bg-secondary">Bienvenidos a DigiEstudio</h1>

    <div id="carouselExample" class="carousel slide" style="border-radius: 10px; box-shadow: initial;">
        <div class="carousel-inner">
            <div class="carousel-item active">
                <img src="../Images/1.png" class="d-block w-100" alt="...">
            </div>
            <div class="carousel-item">
                <img src="../Images/2.png" class="d-block w-100" alt="...">
            </div>
            <div class="carousel-item">
                <img src="../Images/3.png" class="d-block w-100" alt="...">
            </div>
            <div class="carousel-item">
                <img src="../Images/4.png" class="d-block w-100" alt="...">
            </div>
            <div class="carousel-item">
                <img src="../Images/5.png" class="d-block w-100" alt="...">
            </div>
        </div>

        <button class="carousel-control-prev" type="button" data-bs-target="#carouselExample" data-bs-slide="prev">
            <span class="carousel-control-prev-icon" aria-hidden="true"></span>
            <span class="visually-hidden">Previous</span>
        </button>
        <button class="carousel-control-next" type="button" data-bs-target="#carouselExample" data-bs-slide="next">
            <span class="carousel-control-next-icon" aria-hidden="true"></span>
            <span class="visually-hidden">Next</span>
        </button>
    </div>

    <figure class="text-center mt-5 mb-5">
  <blockquote class="blockquote">
    <p>"La justicia tardía no es justicia."</p>
  </blockquote>
  <figcaption class="blockquote-footer">
    Cámara de los Comunes - 16 de marzo de 1868. <cite title="William E. Gladstone">William E. Gladstone</cite>
  </figcaption>
</figure>

    <div class="container text-center mt-5">
        <div class="row align-items-center">
            <div class="col">

                <div class="card h-100"" style="width: 20rem;">
                    <div class="card-body  d-flex flex-column">
                        <h5 class="card-title h-100">Tu Estudio, Donde Estés</h5>
                        <h6 class="card-subtitle mb-2 text-body-secondary">Acceso seguro 24/7</h6>
                        <p class="card-text">Consulta expedientes, agenda y clientes desde cualquier dispositivo con conexión a internet. La información de tu estudio siempre a tu alcance.</p>
                        <a href="Login.aspx" class="card-link">Conocer la plataforma</a>
                        <a href="#" class="card-link">Preguntas frecuentes</a>
                    </div>
                </div>

            </div>
            <div class="col">
                <div class="card h-100"" style="width: 20rem;">
                    <div class="card-body  d-flex flex-column">
                        <h5 class="card-title h-100">Eficiencia Comprobada</h5>
                        <h6 class="card-subtitle mb-2 text-body-secondary">Optimiza tu flujo de trabajo</h6>
                        <p class="card-text">Automatiza tareas repetitivas, gestiona plazos y reduce el tiempo administrativo. Dedica más tiempo a tus clientes y menos al papeleo.</p>
                        <a href="#" class="card-link">Ver características</a>
                        <a href="#" class="card-link">Solicitar demo</a>
                    </div>
                </div>

            </div>
            <div class="col">


                <div class="card h-100"" style="width: 20rem;">
                    <div class="card-body d-flex flex-column">
                        <h5 class="card-title h-100">Máxima Seguridad</h5>
                        <h6 class="card-subtitle mb-2 text-body-secondary">Protegemos tus datos</h6>
                        <p class="card-text">Tus datos y los de tus clientes están seguros con los más altos estándares de encriptación y respaldo. Cumplimos con las normativas de protección de datos.</p>
                        <a href="#" class="card-link">Política de seguridad</a>
                        <a href="#" class="card-link">Contáctanos</a>

                    </div>
                </div>
            </div>
        </div>
        <div class="card shadow-sm mb-3 mt-5">
  <div class="card-body">
    <p class="card-text">
      Este sistema permite gestionar usuarios, permisos y registros
      de forma centralizada y segura.
    </p>
  </div>
</div>
    </div>

</asp:Content>
