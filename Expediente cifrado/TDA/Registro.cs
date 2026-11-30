using System;
using System.Collections.Generic;
using System.Text;
using Expediente_cifrado.Fases;

namespace Expediente_cifrado.TDA
{
    public class Registro
    {
        public int Id;
        public int Canal;
        public string Operacion;
        public string Payload;

        public Registro(int id, int canal, string operacion, string payload)
        {
            Id = id;
            Canal = canal;
            Operacion = operacion;
            Payload = payload;
        }

        public override string ToString()
        {
            return $"({Id}) [{Canal}] <{Operacion}> {{{Descifrador.Vista(Payload, 40)}}}";
        }
    }
}
