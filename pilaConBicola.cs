using System;
using System.Collections.Generic;
using System.Collections;

namespace ProyectoDatosIII_
{
    // =====================================================================
    // TDA PILA (implementada con bicola)
    // Usada en: Fase 2 (parseo de líneas con pilaConBicola<char>),
    //           Fase 3 (invertir colaGuardado con pilaConBicola<Registro>),
    //           Fase 5 (invertir texto con pilaConBicola<char>)
    // =====================================================================
    public class pilaConBicola<T> : IEnumerable<T>
    {
        private readonly bicola<T> interna = new bicola<T>();
        public int Cantidad
        {
            get { return interna.Cantidad; }
        }
        public bool estaVacia()
        {
            return interna.estaVacia();
        }
        public void apilar(T elemento)
        {
            interna.insertarAlFrente(elemento);
        }
        public T desapilar()
        {
            return interna.eliminarDelFrente();
        }
        public T tope()
        {
            return interna.verFrente();
        }
        public IEnumerator<T> GetEnumerator()
        {
            return interna.GetEnumerator();
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
