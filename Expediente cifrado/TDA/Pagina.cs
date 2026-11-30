using System;
using System.Collections.Generic;
using System.Text;

namespace Expediente_cifrado.TDA
{
    public class Pagina
    {
        public int Numero;
        public Image? Imagen;
        public string Descripcion;

        public Pagina(int numero, Image? imagen, string descripcion)
        {
            Numero = numero;
            Imagen = imagen;
            Descripcion = descripcion;
        }
    }
}
