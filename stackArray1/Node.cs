using stackArray1;
using System;

namespace stackArray1
{
    public class Node
    {
        public int Id { get; set; }
        public string Nombre { get; set; }       //declaramos las propiedades del nodo
        public string Telefono { get; set; }

        public Node(int id, string nombre, string telefono)        //Constructor para inicializar las propiedades
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Nombre: {Nombre}, Telefono: {Telefono}";
        }
    }
}
