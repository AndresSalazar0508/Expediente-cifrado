using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Expediente_cifrado.Fases
{
    public static class FileReader
    {
        public static string Leer(string ruta)
        {
            return File.ReadAllText(ruta);
        }
    }
}
