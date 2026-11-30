using Expediente_cifrado.TDA;
using System;
using System.Collections.Generic;
using System.Text;

namespace Expediente_cifrado.Fases
{
    public static class Descifrador
    {
        //Invierte los caracteres con pila mas stringBuilder
        public static string Invertir(string texto)
        {
            PilaconBicola<char> pila = new PilaconBicola<char>();
            for (int i = 0; i < texto.Length; i++)
            {
                pila.apilar(texto[i]);
            }

            StringBuilder sb = new StringBuilder(texto.Length);
            while (!pila.vacia())
            {
                sb.Append(pila.desapilar());
            }
            return sb.ToString();
        }

        //vista previa para no congelar la interfaz
        public static string Vista(string texto, int max)
        {
            if (texto.Length <= max)
                return texto;
            return texto.Substring(0, max) + "... (" + texto.Length + " car.)";
        }
    }
}
