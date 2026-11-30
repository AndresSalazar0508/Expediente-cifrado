using Expediente_cifrado.TDA;
using System;
using System.Collections.Generic;
using System.Text;

namespace Expediente_cifrado.Fases
{
    public static class StoryBuilder
    {
        public static (Bicola<Pagina> bicolaPaginas, string audiobase64) Construir(
            ColaconBicola<Registro> colaGuardado, out int imagenesInvalidas)
        {
            Bicola<Pagina> bicolaPaginas = new Bicola<Pagina>();
            Image? imagenActual = null;
            string audiobase64 = "";
            int num = 1;
            imagenesInvalidas = 0;

            while (!colaGuardado.vacia())
            {
                Registro reg = colaGuardado.desencolar();

                switch (reg.Operacion)
                {
                    case "AUDIO":
                        audiobase64 = reg.Payload;
                        break;
                    case "IMAGEN":
                        Image? nueva = DecodificarImagen(reg.Payload);
                        if (nueva != null)
                            imagenActual = nueva;
                        else
                            imagenesInvalidas++;
                        break;
                    case "TEXTO":
                        string texto = Descifrador.Invertir(reg.Payload);
                        Pagina pagina = new Pagina(num++, imagenActual, texto);
                        bicolaPaginas.InsertarFinal(pagina);
                        break;
                }
            }

            return (bicolaPaginas, audiobase64);
        }

        private static Image? DecodificarImagen(string base64)
        {
            try
            {
                int coma = base64.IndexOf(',');
                if (base64.StartsWith("data:", StringComparison.OrdinalIgnoreCase) && coma >= 0)
                    base64 = base64.Substring(coma + 1);

                byte[] bytes = Convert.FromBase64String(base64);
                using (MemoryStream ms = new MemoryStream(bytes))
                using (Image img = Image.FromStream(ms))
                {
                    return new Bitmap(img);
                }
            }
            catch (Exception) 
            {
                return null;
            }
        }
    }
}
