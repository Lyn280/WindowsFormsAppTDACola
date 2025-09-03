using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppTDACola
{
    internal class Cola
    {
            private int[] elementos;
            private int frente;
            private int rear;
            private int max;
            private int count;

            public Cola(int tamaño)
            {
                max = tamaño;
                elementos = new int[max];
                frente = 0;
                rear = -1;
                count = 0;
            }

            // Insertar un elemento al final de la cola
            public void Insertar(int dato)
            {
                if (count < max)
                {
                    rear = (rear + 1) % max;  // Comportamiento circular
                    elementos[rear] = dato;
                    count++;
                }
                else
                {
                    Console.WriteLine("La cola está llena");
                }
            }

            // Eliminar un elemento desde el frente de la cola
            public int Eliminar()
            {
                if (EstaVacia())
                {
                    Console.WriteLine("La cola está vacía");
                    return -1;  // Si la cola está vacía, retornamos -1.
                }
                else
                {
                    int eliminado = elementos[frente]; 
                    frente = (frente + 1) % max;  
                    count--;  
                    return eliminado;
                }
            }

           
            public int Peek()
            {
                if (EstaVacia())
                {
                    Console.WriteLine("La cola está vacía");
                    return -1;  
                }
                return elementos[frente];  
            }

            // Verificar si la cola está vacía
            public bool EstaVacia()
            {
                return count == 0;
            }

            public string MostrarCola()
            {
                if (EstaVacia())
                {
                    return "La cola está vacía.";
                }

                StringBuilder resultado = new StringBuilder("Cola: [");
                int i = frente;
                for (int j = 0; j < count; j++)
                {
                    resultado.Append(elementos[i]);
                    if (j < count - 1) // Prevent trailing comma
                    {
                        resultado.Append(", ");
                    }
                    i = (i + 1) % max;  // Comportamiento circular
                }
                resultado.Append("]");
                return resultado.ToString();
            }

    }

}