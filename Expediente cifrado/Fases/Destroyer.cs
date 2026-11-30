using Expediente_cifrado.TDA;
using System;
using System.Collections.Generic;
using System.Text;

namespace Expediente_cifrado.Fases
{
    public static class Destroyer
    {
        public static string Destruir(ColaconBicola<Registro> colaEliminados)
        {
            StringBuilder reporte = new StringBuilder();
            reporte.AppendLine("=== REPORTE DE DESTRUCCION ===");
            reporte.AppendLine("Registros a destruir: " + colaEliminados.Cantidad);
            reporte.AppendLine();

            int total = 0;
            while (!colaEliminados.vacia())
            {
                Registro reg = colaEliminados.desencolar();
                string mensaje = Descifrador.Vista(Descifrador.Invertir(reg.Payload), 200);
                reporte.AppendLine("- Registro " + reg.Id + " (canal " + reg.Canal + "): \"" + mensaje + "\"");
                total++;
            }

            reporte.AppendLine();
            reporte.AppendLine("Total destruidos: " + total + ". colaEliminados vacia.");
            return reporte.ToString();
        }
    }
}
