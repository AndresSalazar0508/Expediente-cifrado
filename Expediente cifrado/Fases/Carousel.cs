using Expediente_cifrado.TDA;

namespace Expediente_cifrado.Fases
{
    // Fase 6: Carousel(bicolaPaginas, audioBase64)
    // Efecto circular rotando la bicola directamente (sin indices ni List<T>).
    public class Carousel
    {
        private readonly Bicola<Pagina> bicolaPaginas;

        public Carousel(Bicola<Pagina> bicolaPaginas, string audioBase64)
        {
            this.bicolaPaginas = bicolaPaginas;
            // Al abrir el Carousel inicia la musica en bucle
            AudioPlayer.ReproducirBase64(audioBase64);
        }

        public int Total => bicolaPaginas.Cantidad;

        public Pagina? Actual()
        {
            return bicolaPaginas.vacia() ? null : bicolaPaginas.Verfrente();
        }

        // Siguiente >: EliminarFrente() -> InsertarFinal() -> VerFrente()
        public Pagina? Sig()
        {
            if (bicolaPaginas.vacia()) return null;
            bicolaPaginas.InsertarFinal(bicolaPaginas.EliminarFrente());
            return bicolaPaginas.Verfrente();
        }

        // < Anterior: EliminarFinal() -> InsertarFrente() -> VerFrente()
        public Pagina? Ant()
        {
            if (bicolaPaginas.vacia()) return null;
            bicolaPaginas.InsertarFrente(bicolaPaginas.EliminarFinal());
            return bicolaPaginas.Verfrente();
        }
    }
}