using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tiendaVirtual
{
    internal class Categoria
    {
        List<Categoria> categorias = new List<Categoria>()
        {
            new Categoria("Frutas","Frutas frescas de campo."),
            new Categoria("Verduras","Verduras frescas de campo."),
            new Categoria("Frutos secos","Frutos secos huerto."),
            new Categoria("Vinos","Vino tinto de estancia.")
        };


        #region Atributos
        private string nombre;
        private string descripcion;
        #endregion

        #region Propiedades
        public string Nombre { get => nombre; set => nombre = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        #endregion

        #region Constructores
        public Categoria(string nombre, string descripcion)
        {
            this.Nombre = nombre;
            this.Descripcion = descripcion;
        }
        #endregion
    }
}
