using System;
using System.Text;

namespace EDD_ListaEnlazada_Alessandro_Gerardo_Gonzalez_Barrera
{
    public class Nodo
    {
        //campos
        private int dato;
        private Nodo? siguiente;   

        //metodos
        public Nodo(int dato)
        {
            this.dato = dato;
            this.siguiente = null;
        }

        //propiedades
        public int Dato
        {
            get { return dato; }
            set { dato = value; }
        }

        public Nodo? Siguiente
        {
            get { return siguiente; }
            set { siguiente = value; }
        }
    }
}