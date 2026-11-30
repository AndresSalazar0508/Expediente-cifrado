using System;
using System.Collections.Generic;
using System.Text;
using Expediente_cifrado;
using Expediente_cifrado.TDA;

namespace Expediente_cifrado.Fases
{
    public static class ChannelEnqueuer
    {
        public static (ColaconBicola<Registro> canal1, ColaconBicola<Registro> canal2, ColaconBicola<Registro> canal3)
            Encolar(string contenido, out int lineasInvalidas)
        {
            ColaconBicola<Registro> canal1 = new ColaconBicola<Registro>();
            ColaconBicola<Registro> canal2 = new ColaconBicola<Registro>();
            ColaconBicola<Registro> canal3 = new ColaconBicola<Registro>();
            lineasInvalidas = 0;

            string[] lineas = contenido.Split('\n');
            for (int n = 0; n < lineas.Length; n++)
            {
                string linea = lineas[n];
                if (linea.Trim().Length == 0)
                    continue;

                if (!ExtraerLinea(linea, out Registro? reg) || reg == null)
                {
                    lineasInvalidas++;
                    continue;
                }

                switch (reg.Canal)
                {
                    case 1: canal1.encolar(reg); break;
                    case 2: canal2.encolar(reg); break;
                    default: canal3.encolar(reg); break;
                }
            }
            return (canal1, canal2, canal3);

        }

        private static char Cierre(char apertura)
        {
            switch (apertura)
            {
                case '(': return ')';
                case '[': return ']';
                case '<': return '>';
                default: return '}';
            }
        }

        private static bool EsApertura(char c)
        {
            return c == '(' || c == '[' || c == '<' || c == '{';
        }

        private static bool ExtraerLinea(string linea, out Registro? registro)
        {
            registro = null;
            PilaconBicola<char> pila = new PilaconBicola<char>();
            StringBuilder sb = new StringBuilder();

            int id = -1, canal = -1;
            string? operacion = null, payload = null;

            for (int i = 0; i < linea.Length; i++)
            {
                char c = linea[i];

                if (pila.vacia())
                {
                    if (EsApertura(c))
                    {
                        pila.apilar(c);
                        sb.Clear();
                    }
                    continue; 
                }

                if (c == Cierre(pila.Tope()))
                {
                    char apertura = pila.desapilar();
                    string valor = sb.ToString();
                    sb.Clear();

                    switch (apertura)
                    {
                        case '(':
                            if (!int.TryParse(valor.Trim(), out id)) return false; 
                            break;
                        case '[':
                            if (!int.TryParse(valor.Trim(), out canal)) return false;
                            break;
                        case '<':
                            operacion = valor.Trim().ToUpperInvariant();
                            break;
                        default:
                            payload = valor;
                            break;
                    }
                }
                else if (c != '\r')
                {
                    sb.Append(c);
                }
            }
            if (id < 0 || canal < 1 || canal > 3 || operacion == null)
                return false;

            registro = new Registro(id, canal, operacion, payload ?? "");
            return true;
        }
    }
}
