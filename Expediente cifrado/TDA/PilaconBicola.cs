using System;
using System.Collections.Generic;
using System.Text;

namespace Expediente_cifrado.TDA
{
    public class PilaconBicola<T>
    {
        private readonly Bicola<T> bicola = new Bicola<T>();

        public int Cantidad => bicola.Cantidad;

        public bool vacia() => bicola.vacia();

        public void apilar(T dato) => bicola.InsertarFrente(dato);

        public T desapilar() => bicola.EliminarFrente();

        public T Tope() => bicola.Verfrente();

        public void Recorrer(Action<T> accion) => bicola.Recorrer(accion);
    }
}
