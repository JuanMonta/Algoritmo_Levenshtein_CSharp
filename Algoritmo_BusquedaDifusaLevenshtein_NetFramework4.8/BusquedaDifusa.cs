using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Algoritmo_BusquedaDifusaLevenshtein_NetFramework4._8
{
    internal class BusquedaDifusa
    {

        public int AlgoritmoMatematicoLevenshtein(string word1, string word2)
        {
            // CREACIÓN DE LA MATRIZ (NUESTRA TABLA)
            // Se suma +1 al tamaño porque necesitamos una fila y columna extra 
            // para representar el "texto vacío" (cadena vacía '' ).
            // dp significa "Dynamic Programming" (o la tabla para nuetras distancias).
            int[,] dp = new int[word1.Length + 1, word2.Length + 1];

            //LLENADO INICIAL (CASOS BASE)
            for (int i = 0; i <= word1.Length; i++)
            {
                for (int j = 0; j <= word2.Length; j++)
                {

                    // Si word1 está vacío (i==0), la única forma de llegar a word2 
                    // es INSERTANDO todas las letras de word2. El costo es 'j'.
                    if (i == 0)
                    {
                        dp[i,j] = j;
                    } // Si word2 está vacío (j==0), la única forma de transformar word1 
                      // es BORRANDO todas sus letras. El costo es 'i'.
                    else if (j == 0)
                    {
                        dp[i,j] = i;
                    } //CÁLCULO DEL NÚCLEO (LETRAS INTERMEDIAS)
                    else
                    {
                        // Paso A: ¿Las letras actuales son iguales?
                        // Nota: usamos i-1 y j-1 porque los Strings empiezan en índice 0, 
                        // pero nuestra matriz dp empieza en índice 1 (el 0 es para vacío).
                        // Si son iguales, el costo es 0. Si son distintas, cuesta 1 cambiarlas.
                        int costo = (word1[i - 1]) == word2[j - 1] ? 0 : 1;
                        // Paso B: Elegir el camino más barato/corto/de menor esfuezo.
                        int[] nums = new int[] 
                        {
                         dp[i - 1,j - 1] + costo, // OPCIÓN 1: SUSTITUCIÓN (Diagonal). Si eran iguales, no suma nada.
                                dp[i - 1,j] + 1,         // OPCIÓN 2: ELIMINACIÓN (Arriba). Cuesta +1 operación.
                                dp[i,j - 1] + 1          // OPCIÓN 3: INSERCIÓN (Izquierda). Cuesta +1 operación.
                        };
                        dp[i,j] = Min(nums);
                    }

                }
            }

            return dp[word1.Length,word2.Length];
        }

        private int Min(int[] numbers)
        {
            int min = int.MaxValue;//Asegurándonos de tener un valor, elegimos uno alto.
            foreach (int num in numbers)
            {
                if (num < min)
                {
                    min = num;//Si encontamos un más bajo, entonces será el nuevo mínimo.
                }
            }
            return min;
        }

        //===============SOLO PARA MEJORAR AÚN MÁS LAS BÚSQUEDAS====================
        /// <summary>
        /// Normaliza el texto especificado convirtiéndolo a minúsculas, eliminando marcas diacríticas y filtrando caracteres no alfanuméricos y símbolos.
        /// </summary>
        /// <remarks>Este método es util preparando el texto para la búsqueda u operaciones comparativas, asegurando consistencia
        ///  formateando y removiendo acentos y caracteres especiales.</remarks>
        /// <param name="texto">Texto a normalizar. Si es nulo retorna un string vacío "".</param>
        /// <returns>string normalizado que contiene solo letras en lowercase. Devuelve un string vacío "" si el texto de entrada es null o está vacío.</returns>
        public String NormalizarTexto(String texto)
        {
           if(string.IsNullOrEmpty(texto)) return "";

            string resultado = texto.ToLower();
            //Separar las tildes de las letras, descomposición canónica.
            resultado = resultado.Normalize(NormalizationForm.FormD);
            //Quitando las tildes  y otros diacríticos usando regex
            resultado = Regex.Replace(resultado, @"\p{Mn}", "");
            //Quitando símbolos raros dejando solo letras a-z, número 0-9 y espacios
            resultado = Regex.Replace(resultado,@"[^a-z0-9\s]", "");
            //Trim y regresar a normalización estándar(FormC)
            //asegura que sea compatible con otros controles de la interfaz de Windows Forms.
            return resultado.Trim().Normalize(NormalizationForm.FormC);
        }


        /// <summary>
        /// Intenta convertir un texto plural básico al singular eliminando sufijos comunes como "s" o "es".
        /// </summary>
        /// <param name="texto"></param>
        /// <returns>La palabra en singular básico en lowercase</returns>
        public string SingularBasico(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return "";

            texto = texto.Trim().ToLower();
            
            if (texto.EndsWith("es"))
            {
                return texto.Substring(0, texto.Length - 2);
            }
            else if (texto.EndsWith("s"))
            {
                return texto.Substring(0, texto.Length - 1);
            }

            return texto;
        }
    }
}
