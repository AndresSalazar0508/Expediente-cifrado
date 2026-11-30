using System;
using System.Windows.Forms;
using Expediente_cifrado.UI;

namespace Expediente_cifrado
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Portada: si se cierra con la X, la aplicación termina
            using (FormPortada portada = new FormPortada())
            {
                if (portada.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new FormPrincipal());
        }
    }
}
