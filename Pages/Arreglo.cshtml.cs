using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProgramasRazorASP.Pages
{
    public class ArregloModel : PageModel
    {
        public int[] arreglo = new int[20];

        public int suma;
        public double promedio;
        public string moda;
        public double mediana;

        public int[] arregloOrdenado;

        public void OnGet()
        {
            GenerarArreglo();
        }

        public void GenerarArreglo()
        {
            Random random = new Random();

            for (int i = 0; i < arreglo.Length; i++)
            {
                arreglo[i] = random.Next(0, 101);
            }

   
            suma = 0;

            foreach (int numero in arreglo)
            {
                suma += numero;
            }

            
            promedio = (double)suma / arreglo.Length;

         
            arregloOrdenado = arreglo.OrderBy(x => x).ToArray();


            mediana =
                (arregloOrdenado[9] + arregloOrdenado[10]) / 2.0;

           
            Dictionary<int, int> frecuencias =
                new Dictionary<int, int>();

            foreach (int numero in arreglo)
            {
                if (frecuencias.ContainsKey(numero))
                {
                    frecuencias[numero]++;
                }
                else
                {
                    frecuencias[numero] = 1;
                }
            }

            int maxFrecuencia = frecuencias.Values.Max();

            var modas = frecuencias
                .Where(x => x.Value == maxFrecuencia && maxFrecuencia > 1)
                .Select(x => x.Key)
                .OrderBy(x => x)
                .ToList();

            if (modas.Count > 0)
            {
                moda = string.Join(", ", modas);
            }
            else
            {
                moda = "No hay moda";
            }
        }
    }
}
