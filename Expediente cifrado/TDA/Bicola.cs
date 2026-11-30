using System;
using System.Collections.Generic;
using System.Text;

namespace Expediente_cifrado.TDA
{
    public class Bicola<T>
    {
        private Nodo<T>? frente;
        private Nodo<T>? final;
        private int cantidad;

        public int Cantidad => cantidad;

        public bool vacia() => cantidad == 0;

        public void InsertarFrente(T dato)
        {
            Nodo<T> nuevo = new Nodo<T>(dato);
            if (frente == null)
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                nuevo.Sig = frente;
                frente.Ant = nuevo;
                frente = nuevo;
            }
            cantidad++;
        }

        public void InsertarFinal(T dato)
        {
            Nodo<T> nuevo = new Nodo<T>(dato);
            if (final == null)
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                nuevo.Ant = final;
                final.Sig = nuevo;
                final = nuevo;
            }
            cantidad++;
        }

        public T EliminarFrente()
        {
            if (frente == null)
            {
                throw new InvalidOperationException("La bicola esta vacia");
            }

            T dato = frente.Dato;
            frente = frente.Sig;

            if (frente == null)
            {
                final = null;
            }
            else
            {
                frente.Ant = null;
            }

            cantidad--;
            return dato;
        }

        public T EliminarFinal()
        {
            if (final == null)
            {
                throw new InvalidOperationException("La bicola esta vacia");
            }

            T dato = final.Dato;
            final = final.Ant;

            if (final == null)
            {
                frente = null;
            }
            else
            {
                final.Sig = null;
            }

            cantidad--;
            return dato;
        }

        public T Verfrente()
        {
            if (frente == null)
            {
                throw new InvalidOperationException("La bicola esta vacia");
            }
            return frente.Dato;
        }

        //Recorre sin sacar elementos
        public void Recorrer(Action<T> accion)
        {
            Nodo<T>? actual = frente;
            while (actual != null)
            {
                accion(actual.Dato);
                actual = actual.Sig;
            }
        }

        public void RecorrerInverso(Action<T> accion)
        {
            Nodo<T>? actual = final;
            while (actual != null)
            {
                accion(actual.Dato);
                actual = actual.Ant;
            }
        }
    }
}