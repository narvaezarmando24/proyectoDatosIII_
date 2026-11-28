using System;
using System.Collections.Generic;
using System.Collections;

namespace ProyectoDatosIII_
{
    // =====================================================================
    // TDA BICOLA (Deque doblemente encadenada)
    // Usada en: Fase 3 (invertir colaGuardado), Fase 5 (bicolaPaginas),
    //           Fase 6 (navegación del carrusel)
    // =====================================================================
    public class bicola<T> : IEnumerable<T>
    {
        private class nodo
        {
            public T Dato
                ;
            public nodo siguiente;
            public nodo anterior;
            public nodo(T dato)
            {
                Dato = dato;
            }
        }
        private nodo frente;
        private nodo final;
        private int cantidad;
        public int Cantidad
        {
            get { return cantidad; }
        }
        public bool estaVacia()
        {
            return cantidad == 0;
        }
        public void insertarAlFrente(T dato)
        {
            nodo nuevoNodo = new nodo(dato);
            if (estaVacia())
            {
                frente = final = nuevoNodo;
            }
            else
            {
                nuevoNodo.siguiente = frente;
                frente.anterior = nuevoNodo;
                frente = nuevoNodo;
            }
            cantidad++;
        }
        public void insertarAlFinal(T dato)
        {
            nodo nuevoNodo = new nodo(dato);
            if (estaVacia())
            {
                frente = final = nuevoNodo;
            }
            else
            {
                final.siguiente = nuevoNodo;
                nuevoNodo.anterior = final;
                final = nuevoNodo;
            }
            cantidad++;
        }
        public T eliminarDelFrente()
        {
            if (estaVacia())
                throw new InvalidOperationException("La bicola está vacía.");
            T valor = frente.Dato;
            frente = frente.siguiente;
            if (frente != null)
                frente.anterior = null;
            else
                final = null;
            cantidad--;
            return valor;
        }
        public T eliminarDelFinal()
        {
            if (estaVacia())
                throw new InvalidOperationException("La bicola está vacía.");
            T valor = final.Dato;
            final = final.anterior;
            if (final != null)
                final.siguiente = null;
            else
                frente = null;
            cantidad--;
            return valor;
        }
        public T verFrente()
        {
            if (estaVacia())
                throw new InvalidOperationException("La bicola está vacía.");
            return frente.Dato;
        }
        public T verFinal()
        {
            if (estaVacia())
                throw new InvalidOperationException("La bicola está vacía.");
            return final.Dato;
        }
        public IEnumerator<T> GetEnumerator()
        {
            nodo actual = frente;
            while (actual != null)
            {
                yield return actual.Dato;
                actual = actual.siguiente;
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
