using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProgramasRazorASP.Pages
{
    public class MensajeCifradoModel : PageModel
    {
        [BindProperty]
        public string mensaje { get; set; }

        [BindProperty]
        public int n { get; set; }

        public string resultado { get; set; }

        public void OnGet()
        {

        }

        public void OnPost(string accion)
        {
            if (accion == "codificar")
            {
                resultado = Codificar(mensaje, n);
                mensaje = resultado;
            }
            else if (accion == "decodificar")
            {
                resultado = Decodificar(mensaje, n);
                mensaje = resultado;
            }

            ModelState.Clear();
        }

        public string Codificar(string texto, int n)
        {
            string resultado = "";

            texto = texto.ToUpper();

            foreach (char letra in texto)
            {
                if (letra >= 'A' && letra <= 'Z')
                {
                    int posicion = letra - 'A';

                    int nuevaPosicion =
                        (posicion + n) % 26;

                    resultado +=
                        (char)(nuevaPosicion + 'A');
                }
                else
                {
                    resultado += letra;
                }
            }

            return resultado;
        }

        public string Decodificar(string texto, int n)
        {
            string resultado = "";

            texto = texto.ToUpper();

            foreach (char letra in texto)
            {
                if (letra >= 'A' && letra <= 'Z')
                {
                    int posicion = letra - 'A';

                    int nuevaPosicion =
                        (posicion - n + 26) % 26;

                    resultado +=
                        (char)(nuevaPosicion + 'A');
                }
                else
                {
                    resultado += letra;
                }
            }

            return resultado;
        }
    }
}

