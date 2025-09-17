using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace sema_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for(int i = 5; i < 0; i-- )
            {
                Console.Clear();
                Console.Beep(910,675);
                Console.WriteLine(" " + i + " ");
                Thread.Sleep(600);
            }


            int aprobados = 0, desaprobados = 0;
            float Acumulado =0;
            Console.WriteLine("Cuantas notas se van a registar?: ");
            int cantidad = int.Parse(Console.ReadLine());
            for (int i = 0; i < cantidad; i++) 
            {
                Console.WriteLine("Ingrese la nota:"+(i+1)+" ");
                float nota = float.Parse(Console.ReadLine());//nota= 11.4   
                if (nota >= 11.5)
                {
                    aprobados++;
                }
                else//desaprobado
                {
                    desaprobados--;
                }
                Acumulado += nota; 

                Console.WriteLine("el Nº de aprobados es:" + aprobados);
                Console.WriteLine("el Nº de aprobados es:" + desaprobados);
                Console.WriteLine("El promedio grupal es:; "+(Acumulado /cantidad));

            }

                 Console.WriteLine("fin del programa");
        }

        
    }
}
