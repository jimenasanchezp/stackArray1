using stackArray1;
using System;
using System.Xml.Linq;

namespace stackArray1
{
    internal class Program
    {
        public static object MessageBox { get; private set; }

        static void Main(string[] args)
        {
            int tamaño = 3; // Tamaño fijo de la pila

            //Crea una instancia de la pila con el tamaño definido
            Pila pila = new Pila(tamaño);

            while (true)
            {
                Console.WriteLine("\n--- Menú de Pila ---");
                Console.WriteLine("1. Push (Agregar contacto)");
                Console.WriteLine("2. Pop (Retirar contacto)");
                Console.WriteLine("3. Peek (Ver contacto en la cima)");
                Console.WriteLine("4. Contains (Buscar contacto por ID)");
                Console.WriteLine("5. Clear (Vaciar pila)");
                Console.WriteLine("6. Count (Contar elementos en la pila)");
                Console.WriteLine("7. Salir");
                Console.WriteLine("------------------------");
                Console.Write("Seleccione una opción (1-7): ");

                if (!int.TryParse(Console.ReadLine(), out int opcion))
                {
                    Console.WriteLine("Opción inválida. Por favor, ingrese un número.");
                    continue;
                }

                switch (opcion)

                //Agrega un nuevo contacto a la pila
                {
                    case 1:
                        if (pila.IsFull())
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("\nADVERTENCIA: La pila está llena.");
                            Console.WriteLine("No se pueden agregar más contactos. Primero debe retirar uno usando la opción 2.");
                            Console.ResetColor();
                        }
                        else
                        {
                            try
                            {
                                //Solicita los datos del contacto al usuario
                                Console.Write("Ingrese el ID del contacto: ");
                                int id = Convert.ToInt32(Console.ReadLine());

                                Console.Write("Ingrese el nombre del contacto: ");
                                string nombre = Console.ReadLine();

                                Console.Write("Ingrese el teleono del contacto: ");
                                string telefono = Console.ReadLine();

                                //Crea un nuevo nodo y lo agrega a la pila
                                Node nodo = new Node(id, nombre, telefono);
                                pila.Push(nodo);
                                Console.WriteLine($"Contacto '{nodo.Nombre}' agregado a la pila.");
                            }
                            catch (FormatException)
                            {
                                //Si el ID no es un número entero
                                Console.WriteLine("Error: El ID debe ser un número entero.");
                            }
                            catch (InvalidOperationException ex)
                            {
                                //Si la pila está llena
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                        }

                        pila.ShowList();
                        break;

                    //Retira el contacto del tope de la pila
                    case 2:
                        // llama al método Pop para retirar el nodo en el tope
                        Node nodoRetirado = pila.Pop();
                        //Si se retiró un nodo, muestra sus detalles
                        if (nodoRetirado != null)
                        {
                            Console.WriteLine($"Contacto retirado: {nodoRetirado}");
                        }
                        else
                        {
                            Console.WriteLine("La pila está vacía. No hay contactos para retirar.");
                        }
                        pila.ShowList();
                        break;

                    //Muestra el contacto en la cima sin retirarlo   
                    case 3:
                        Node nodoCima = pila.Peek(); // llama al método Peek para ver el nodo en el tope
                        if (nodoCima != null)
                        {
                            Console.WriteLine($"Contacto en la cima: {nodoCima}");
                        }
                        else
                        {
                            Console.WriteLine("La pila está vacía.");
                        }
                        pila.ShowList();
                        break;

                    //Buscar un contacto por su ID
                    case 4:
                        //Verifica si la pila está vacía antes de buscar
                        if (pila.IsEmpty())
                        {
                            Console.WriteLine("La pila está vacía. No hay contactos para buscar.");
                        }
                        else
                        {
                            try
                            {
                                //Solicita el ID del contacto a buscar
                                Console.Write("Ingrese el ID del contacto a buscar: ");
                                int idBuscado = Convert.ToInt32(Console.ReadLine());

                                //Llama al método Contains para verificar si el ID existe en la pila
                                if (pila.Contains(idBuscado))
                                    Console.WriteLine($"El contacto con ID '{idBuscado}' SÍ está en la pila.");
                                else
                                    Console.WriteLine($"El contacto con ID '{idBuscado}' NO está en la pila.");
                            }
                            catch (FormatException)
                            {
                                Console.WriteLine("Error: el ID debe ser un número entero.");
                            }
                        }
                        pila.ShowList();
                        break;

                    //Vacía toda la pila
                    case 5:
                        pila.Clear(); // llama al método Clear para vaciar la pila
                        Console.WriteLine("Pila vaciada exitosamente.");
                        pila.ShowList();
                        break;

                    case 6:
                        int total = pila.Count();
                        Console.WriteLine($"Total de elementos en la pila: {total}");
                        break; // Se agregó un break para evitar el error CS0163                 

                    //Salir del programa
                    case 7:
                        Console.WriteLine("Saliendo del programa...");
                        return; // termina la ejecución del programa

                    default:
                        Console.WriteLine("Opción no válida. Por favor, seleccione entre 1 y 6.");
                        break;
                }
            }
        }


    }
}
