using System;
using Practica01;

public class Program
{
    private static Random unicoRandomGlobal = new Random();
    public static void Main(string[] args)
    {
        /*...........EJERCICIO 7...........................
         Icoleccionable miPila = new Pila();
         Icoleccionable cola = new Cola();
         llenar(miPila);
         llenar(cola);
         informar(miPila); 
         informar(cola);
        */

        /*............Ejercicio 9 .....................
        Pila pila = new Pila();
        Cola cola = new Cola();
        ColeccionMultiple multiple = new ColeccionMultiple(pila, cola);
        llenar(pila);
        llenar(cola);
        informar(pila);
        informar(cola);
        informar(multiple);
        */


        //...........EJERCICIO 14 ...........................
        Pila pila = new Pila();
        Cola cola = new Cola();
        ColeccionMultiple multiple = new ColeccionMultiple(pila, cola);
        llenarAlumnos(pila);
        llenarAlumnos(cola);
        informar(multiple);
        












    }

    //FUNCIONES 
    public static void llenar(Icoleccionable coleccionable)
    {
        Random random = new Random();
        for (int i = 0; i < 20; i++)
        {
            int valor = random.Next(1, 101); // Genera un número aleatorio entre 1 y 100
            Icomparable numero = new Numero(valor);
            coleccionable.agregar(numero);
        }
    }//Ejercicio 5

    
    public static void informar(Icoleccionable coleccionable)
    {
        Console.WriteLine("Cantidad de elementos: " + coleccionable.cuantos());
        Console.WriteLine("Valor minimo: " + coleccionable.minimo());
        Console.WriteLine("Valor maximo: " + coleccionable.maximo());

        if (coleccionable.cuantos() > 0)
        {
            // voy a usar el elemento minimo para determinar el tipo de la colección
            Icomparable elemento = coleccionable.minimo();
            

            Console.WriteLine("Ingresar valor para comparar:");
            string entradaUsuario = Console.ReadLine();

            // ----------------------------------------------------
            // Lógica para colecciones de NUMEROS
            // ----------------------------------------------------
            if (elemento is Numero)
            {
                int valorNumerico;
                if (int.TryParse(entradaUsuario, out valorNumerico))
                {
                    Icomparable valorAComparar = new Numero(valorNumerico);
                    if (coleccionable.contiene(valorAComparar))
                    {
                        Console.WriteLine("El numero leído está en la colección");
                    }
                    else
                    {
                        Console.WriteLine("El numero leído no está en la colección");
                    }
                }
                else
                {
                    Console.WriteLine("El valor ingresado no es un numero válido.");
                }
            }
            // ----------------------------------------------------
            // Lógica para colecciones de PERSONAS
            // ----------------------------------------------------
            else if (elemento is Persona)
            {
                // Asumiendo que la comparación de Personas se hace por DNI
                int dni;
                if (int.TryParse(entradaUsuario, out dni))
                {
                    // Crear un objeto Persona temporal para la comparación
                    Icomparable valorAComparar = new Alumno("", dni,1,1); // Nombre vacío porque solo necesitamos el DNI para la comparación
                    if (coleccionable.contiene(valorAComparar))
                    {
                        Console.WriteLine("La persona con ese DNI está en la colección");
                    }
                    else
                    {
                        Console.WriteLine("La persona con ese DNI no está en la colección");
                    }
                }
                else
                {
                    Console.WriteLine("El valor ingresado no es un DNI válido.");
                }
            }
        }
        else
        {
            Console.WriteLine("La colección está vacía.");
        }   
    }// Ejercicio 6 diferencia Alumno de Numero.
    
    public static void llenarAlumnos(Icoleccionable coleccionable)//EJERCICIO 13
    {
        string[] nombres = { "Ana", "Luis", "Sofía", "Pedro", "María", "José", "Lucía", "Carlos", "Elena", "Diego", "Paula", "Andrés", "Valeria", "Jorge", "Isabel", "Gabriel", "Laura", "Fernando", "Carolina", "Manuel" };
        for (int i = 0; i < 20; i++)
        {
            //utilizo el random unico global para que no se repitan los numeros

            int dni = unicoRandomGlobal.Next(10000000, 50000000);
            int legajo = unicoRandomGlobal.Next(1000, 9999);
            double promedio = unicoRandomGlobal.NextDouble() * 10;

            string nombreAleatorio = nombres[unicoRandomGlobal.Next(nombres.Length)];


            Alumno nuevoAlumno = new Alumno(nombreAleatorio, dni, legajo, promedio);
            coleccionable.agregar(nuevoAlumno);

        }

    }
}


    

