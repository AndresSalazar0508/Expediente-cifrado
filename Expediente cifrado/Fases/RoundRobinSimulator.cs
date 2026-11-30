using System;
using System.Collections.Generic;
using System.Text;
using Expediente_cifrado.TDA;

namespace Expediente_cifrado.Fases
{
    public static class RoundRobinSimulator
    {
        public static (ColaconBicola<Registro> colaGuardado, ColaconBicola<Registro> colaEliminados)
            Simular(ColaconBicola<Registro> canal1, ColaconBicola<Registro> canal2, ColaconBicola<Registro> canal3,
            out int inversiones)
        {
            ColaconBicola<Registro> colaGuardado = new ColaconBicola<Registro>();
            ColaconBicola<Registro> colaEliminados = new ColaconBicola<Registro>();
            inversiones = 0;

            ColaconBicola<Registro>[] canales = { canal1, canal2, canal3 };

            while (!canal1.vacia() || !canal2.vacia() || !canal3.vacia())
            {
                for (int turno = 0; turno < 3; turno++)
                {
                    ColaconBicola<Registro> canal = canales[turno];
                    if (canal.vacia())
                        continue;

                    Registro reg = canal.desencolar();

                    switch (reg.Operacion)
                    {
                        case "AUDIO":
                        case "IMAGEN":
                        case "TEXTO":
                            colaGuardado.encolar(reg);
                            break;
                        case "DESTRUIR":
                            colaEliminados.encolar(reg);
                            break;
                        case "INVERTIR":
                            InvertirCola(colaGuardado);
                            inversiones++;
                            break;
                    }
                }
            }
            return (colaGuardado, colaEliminados);
        }

        private static void InvertirCola(ColaconBicola<Registro> cola)
        {
            PilaconBicola<Registro> pila = new PilaconBicola<Registro>();
            while (!cola.vacia())
                pila.apilar(cola.desencolar());
            while (!pila.vacia())
                cola.encolar(pila.desapilar());
        }
    }
}
