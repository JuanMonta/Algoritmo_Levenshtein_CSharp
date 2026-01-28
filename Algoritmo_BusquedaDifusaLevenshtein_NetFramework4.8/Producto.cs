using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Algoritmo_BusquedaDifusaLevenshtein_NetFramework4._8
{
    internal class Producto
    {
        [JsonProperty("id")]
        public int id { get; set; }
        [JsonProperty("product_name")]
        public string nombre_producto { get; set; }
        [JsonProperty("category")]
        public string categoria{ get; set; }
        [JsonProperty("description")]
        public string descripcion { get; set; }
        [JsonProperty("price")]
        public string precio { get; set; }
        [JsonProperty("quantity")]
        public string cantidad { get; set; }

    }

}
