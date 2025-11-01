using stackArray1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stackArray1
{
    internal class Pila
    {
        private int _tamaño; //Tamaño del arreglo
        private Node[] array; //arreglo donde se guardan los nodos
        private int top; //Puntero del ultimo elemento

        public Pila(int tamaño)
        {
            //Verificar que el tamaño sea positivo
            if (tamaño <= 0)
                throw new ArgumentException("El tamaño de la pila debe ser un número positivo.");

            _tamaño = tamaño; //guardar el tamaño
            array = new Node[tamaño]; //crea el arreglo con el tamaño 
            top = -1; // inicializa pila vacía
        }

        // Agregar (Push)
        public void Push(Node node)
        {
            // Verifica si la pila está llena
            if (IsFull())
                throw new InvalidOperationException("La pila está llena (Overflow).");

            top++; // Mueve el puntero hacia el ultimo elemento
            array[top] = node; // Agrega el nodo en el tope
        }

        // Eliminar y devolver el elemento en la cima (Pop)
        public Node Pop()
        {
            // Verifica si la pila está vacía
            if (IsEmpty())
                return null;

            Node nodo = array[top]; // Obtiene el nodo en la cima
            array[top] = null; // limpia referencia
            top--; // Decrementa el puntero
            return nodo;
        }

        // Ver el elemento en la cima sin retirarlo (Peek)
        public Node Peek()
        {
            // Verifica si la pila está vacía
            if (IsEmpty())
                return null;

            //Devuelve el nodo actual en el tope
            return array[top];
        }

        // Verifica si la pila está vacía
        public bool IsEmpty()
        {
            return top == -1;
        }

        // Verifica si la pila está llena
        public bool IsFull()
        {
            return top == _tamaño - 1;
        }

        // Vacía toda la pila
        public void Clear()
        {
            // Reinicia el puntero
            top = -1;
        }

        // Buscar por ID
        public bool Contains(int idABuscar)
        {
            // Recorre los elementos en busca del ID
            for (int i = 0; i <= top; i++)
            {
                //Si encuentra el ID, devuelve true
                if (array[i] != null && array[i].Id == idABuscar)
                    return true;
            }
            return false; // No se encontró el ID
        }

        public int Count()
        {
            // Si top = -1 (vacía), retorna -1 + 1 = 0
            // Si top = 0 (1 elemento), retorna 0 + 1 = 1
            // Si top = 4 (5 elementos), retorna 4 + 1 = 5
            return top + 1;
        }

        internal void ShowList()
        {
            if (IsEmpty())
            {
                //Si la pila está vacía, muestra mensaje
                Console.WriteLine("Pila vacía.");
                return;
            }
            //si no está vacía, imprime los elementos
            Console.WriteLine("Contenido actual de la pila (de abajo hacia arriba):");
            for (int i = 0; i <= top; i++)
            {
                Console.WriteLine($"  [{i}] {array[i]}");
            }
        }
    }
}
