using SistemaDeGestionJuridico.Datos;
using SistemaDeGestionJuridico.Entidades;
using SistemaDeGestionJuridico.Negocio;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SistemaDeGestionJuridico
{
    public partial class MiProfile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!SeguridadService.SesionActiva(Session["usuario"]))
            {
                Response.Redirect("Login.aspx", false);

            }
            else
            {
                User usuario = (User)Session["usuario"];
                staticEmail.Value = usuario.Usuario;
                PerfilImagen.ImageUrl = usuario.RutaImagenperfil;

            }

        }


        protected void BotonGuardar1_Click(object sender, EventArgs e)
        {
            try
            {
                User usuario = (User)Session["usuario"];
                string rutaVirtual = Server.MapPath("~/Images/");
                string extension = System.IO.Path.GetExtension(fotoPerfil.PostedFile.FileName);
                string nombreArchivo = usuario.Id + extension;
                string rutaFisica = rutaVirtual + nombreArchivo;
                fotoPerfil.PostedFile.SaveAs(rutaFisica);


                string rutaVirtualURL = "~/Images/" + nombreArchivo;
                usuario.RutaImagenperfil = rutaVirtualURL;
                UserRepository service = new UserRepository();
                service.actualizarImagenPerfil(usuario);
                Image img = (Image)Master.FindControl("ImagenPerfil");
                if (img != null)
                {
                    img.ImageUrl = rutaVirtualURL;
                }

                PerfilImagen.ImageUrl = rutaVirtualURL;
                PerfilImagen.Visible = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}