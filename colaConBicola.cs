using System;
using System.Collections.Generic;
using System.Collections;   

namespace ProyectoDatosIII_
{
    // =====================================================================
    // TDA COLA (implementada con bicola)
    // Usada en: Fase 2 (canal1, canal2, canal3),
    //           Fase 3 (colaGuardado, colaEliminados),
    //           Fase 4 (vaciado de colaEliminados)
    // =====================================================================
    public class colaConBicola<T> : IEnumerable<T>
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
        public void Encolar(T elemento)
        {
            interna.insertarAlFinal(elemento);
        }
        public T Desencolar()
        {
            return interna.eliminarDelFrente();
        }
        public T verFrente()
        {
            return interna.verFrente();
        }
        public void recorrer(Action<T> accion)
        {
            if (accion == null)
                return;
            foreach (T elemento in interna)
            {
                accion(elemento);
            }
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
