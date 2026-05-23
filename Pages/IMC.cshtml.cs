using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static System.Net.Mime.MediaTypeNames;

namespace ProgramasRazorASP.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty] public double Peso { get; set; }
        [BindProperty] public double Altura { get; set; }
        public string Imagen { get; set; }

        public double IMC { get; set; }

        public string Clasificacion { get; set; }

        public void OnGet()
        {

        }
        public void OnPost()
        {
            IMC = Peso / (Altura * Altura);


            if (IMC < 18)
            {
                Clasificacion = "Peso Bajo";
                Imagen = "/imagenes/pesobajo.png";

            }
            else if (IMC >= 18 && IMC < 25)
            {
                Clasificacion = "Peso Normal";
                Imagen = "/imagenes/peso_normal.png";

            }
            else if (IMC >= 25 && IMC < 27)
            {
                Clasificacion = "Sobrepeso";
                Imagen = "/imagenes/sobrepeso.png";

            }
            else if (IMC >= 27 && IMC < 30)
            {
                Clasificacion = "Obesidad grado I";
                Imagen = "/imagenes/obesidad1.png";

            }
            else if (IMC >= 30 && IMC < 40)
            {
                Clasificacion = "Obesidad grado II";
                Imagen = "/imagenes/obesidad2.jpg";
            }
            else
            {
                Clasificacion = "Obesidad grado III";
                Imagen = "/imagenes/obesidad3.png";

            }

            IMC = Math.Round(IMC, 2);
        }

    }
}

