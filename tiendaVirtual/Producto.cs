using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tiendaVirtual
{
    internal class Producto
    {

        #region Atributo
        private string nombre;
        private string descripcion;
        private double precio;
        private Categoria categoria;
        private int cantInventario;
        #endregion

        #region Propiedades
        public string Nombre { get => nombre; set => nombre = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public double Precio { get => precio; set => precio = value; }
        public Categoria Categoria { get => categoria; set => categoria = value; }
        public int CantInventario { get => cantInventario; set => cantInventario = value; }
        #endregion

        #region Constructor
        public Producto(string nombre, string descripcion, double precio, Categoria categoria, int cantInventario)
        {
            this.Nombre = nombre;
            this.Descripcion = descripcion;
            this.Precio = precio;
            this.Categoria = categoria;
            this.CantInventario = cantInventario;
        }

        public Producto()
        {
            this.Nombre = "";
            this.Descripcion = "";
            this.Precio = 0;
            this.Categoria = null;
            this.CantInventario = 0;
        }
        #endregion
    }
}
