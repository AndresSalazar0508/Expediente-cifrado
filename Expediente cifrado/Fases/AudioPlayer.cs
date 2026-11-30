using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Expediente_cifrado.Fases
{
    // Compatible desde .NET Framework 4.x hasta .NET 10 - CERO paquetes NuGet
    public static class AudioPlayer
    {
        [DllImport("winmm.dll")]
        private static extern int mciSendString(
            string command,
            StringBuilder? buffer,
            int bufferSize,
            IntPtr hwnd);

        private static int volumen = 100; //0 a 100
        private static bool silenciado = false;

        public static bool Silenciado => silenciado;

        public static void ReproducirBase64(string base64Mp3)
        {
            if (string.IsNullOrEmpty(base64Mp3))
                return;

            // Decodifica el Base64 del registro <AUDIO> a bytes reales de MP3
            // y lo guarda en la carpeta temporal de Windows (sin ensuciar el proyecto)
            string tempPath = Path.Combine(Path.GetTempPath(), "audio_bgm.mp3");
            File.WriteAllBytes(tempPath, Convert.FromBase64String(base64Mp3));

            mciSendString("close bgm", null, 0, IntPtr.Zero);
            mciSendString("open \"" + tempPath + "\" type mpegvideo alias bgm", null, 0, IntPtr.Zero);
            mciSendString("play bgm repeat", null, 0, IntPtr.Zero);
            Aplicarvolumen();
        }

        public static void Fijarvolumen(int porcentaje)
        {
            if (porcentaje < 0) porcentaje = 0;
            if (porcentaje > 100) porcentaje = 100;
            volumen = porcentaje;
            Aplicarvolumen();
        }

        public static bool Alternarsilencio()
        {
            silenciado = !silenciado;
            Aplicarvolumen();
            return silenciado;
        }

        private static void Aplicarvolumen()
        {
            int efectivo = silenciado ? 0 : volumen;
            mciSendString("setaudio bgm volume to " + (efectivo * 10), null, 0, IntPtr.Zero);
        }

        public static void Detener()
        {
            mciSendString("close bgm", null, 0, IntPtr.Zero);
        }
    }
}