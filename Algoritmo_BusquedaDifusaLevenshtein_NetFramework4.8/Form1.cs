using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Algoritmo_BusquedaDifusaLevenshtein_NetFramework4._8
{
    public partial class Form1 : Form
    {

        private List<Producto> productos;
        private BusquedaDifusa busquedaDifusa = new BusquedaDifusa();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.CargarDatos();
        }

        private void CargarDatos()
        {
            string rutaJson = AppDomain.CurrentDomain.BaseDirectory + "MOCK_DATA.json";
            if (File.Exists(rutaJson))
            {
                string contenidoJson = File.ReadAllText(rutaJson);
                productos = JsonConvert.DeserializeObject<List<Producto>>(contenidoJson);
                dgvProductos.DataSource = productos;
            }
        }

        private void Filtrar(object sender, EventArgs e)
        {
            string textoBusqueda = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(textoBusqueda)) 
            { 
                dgvProductos.DataSource = productos; 
                return;
            }
            // Para mejorar la búsqueda.
            textoBusqueda = this.busquedaDifusa.NormalizarTexto(textoBusqueda);
            textoBusqueda = this.busquedaDifusa.SingularBasico(textoBusqueda);

            List<Producto> resultados = new List<Producto>();
            foreach (Producto p in productos)
            {
                string nombreProducto = p.nombre_producto.Trim().ToLower();
                //Si de por sí hay una coincidencia exacta o parcial
                if (nombreProducto.Contains(textoBusqueda))
                {
                    resultados.Add(p);
                }
                else// Por búsqueda difusa usando Levenshtein
                {
                    int distancia = this.busquedaDifusa.AlgoritmoMatematicoLevenshtein(textoBusqueda, nombreProducto);
                    // Tolerancia error de escritura: permitimos  2 o 3 errores dependiendo del largo.
                    int tolerancia = (textoBusqueda.Length > 4) ? 3:1;
                    if (distancia <= tolerancia) resultados.Add(p);

                }
            }
            Console.WriteLine("Resultados encontrados: " + resultados.Count);
            dgvProductos.DataSource = resultados;
        }

        private void filtrar(object sender, EventArgs e)
        {

        }
    }
}
