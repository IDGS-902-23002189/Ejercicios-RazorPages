using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProgramasRazorASP.Pages
{
    public class SumatoriaModel : PageModel
    {
        [BindProperty]
        public int a { get; set; }

        [BindProperty]
        public int b { get; set; }

        [BindProperty]
        public int x { get; set; }

        [BindProperty]
        public int y { get; set; }

        [BindProperty]
        public int n { get; set; }

        public string resultado { get; set; }

        public void OnGet()
        {

        }

        public void OnPost()
        {
            resultado = CalcularBinomio();
        }

        public string CalcularBinomio()
        {
            double suma = 0;

            string desarrollo = "";

            for (int k = 0; k <= n; k++)
            {
                int combinacion =
                    Factorial(n) /
                    (Factorial(k) * Factorial(n - k));

                double termino =
                    combinacion *
                    Math.Pow(a * x, n - k) *
                    Math.Pow(b * y, k);

                suma += termino;

                desarrollo += termino;

                if (k < n)
                {
                    desarrollo += " + ";
                }
            }

            desarrollo += " = " + suma;

            return desarrollo;
        }

        public int Factorial(int numero)
        {
            int factorial = 1;

            for (int i = 1; i <= numero; i++)
            {
                factorial *= i;
            }

            return factorial;
        }
    }
}
