using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tiendaVirtual
{
    internal class Cliente
    {
        #region Atributos
        private string nombre;
        private string mail;
        #endregion

        #region Propiedades
        public string Nombre { get => nombre; set => nombre = value; }
        public string Mail { get => mail; set => mail = value; }
        #endregion

        #region Constructores
        public Cliente(string nombre, string mail)
        {
            this.Nombre = nombre;
            this.Mail = mail;
        }
        #endregion
    }
}
