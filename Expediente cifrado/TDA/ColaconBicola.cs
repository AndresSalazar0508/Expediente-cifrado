using System;
using System.Collections.Generic;
using System.Text;

namespace Expediente_cifrado.TDA
{
    public class ColaconBicola<T>
    {
        private readonly Bicola<T> bicola = new Bicola<T>();

        public int Cantidad => bicola.Cantidad;

        public bool vacia() => bicola.vacia();

        public void encolar(T dato) => bicola.InsertarFinal(dato);

        public T desencolar() => bicola.EliminarFrente();

        public T frente() => bicola.Verfrente();

        public void Recorrer(Action<T> accion) => bicola.Recorrer(accion);
    }
}
