
/**************************************************************************
 * EJERCICIO #5: Sistema de Reservas de Hotel
 **************************************************************************/

// StreamWriter: Se usa para escribir datos en un flujo (stream). Te permite escribir poco a poco, 
// lo cual es más eficiente para archivos pesados

// StreamReader: Se usa para leer un archivo línea por línea 
// o carácter por carácter mientras el archivo permanece abierto

using System;                      // Permite usar clases básicas del sistema
using System.Collections.Generic;  // Permite utilizar List<T>
using System.IO;                   // Permite manejar archivos .txt
using System.Linq;                 // Permite realizar búsquedas y filtros

// Clase que representa una habitación del hotel
public class Habitacion
{
    // Encapsulamiento
    public int Numero { get; set; }          // Número de habitación
    public string Tipo { get; set; }         // Tipo de habitación
    public decimal Precio { get; set; }      // Precio por noche
    public bool Disponible { get; set; }     // Estado de disponibilidad

    // Constructor
    public Habitacion(int numero, string tipo, decimal precio, bool disponible = true)
    {
        
        Numero = numero;                     // Número
        Tipo = tipo;                         // Tipo
        Precio = precio;                     // Precio
        Disponible = disponible;             // Disponible
    }

    // La palabra clave void, significa que el método
    // realiza una acción pero no devuelve ningún valor al finalizar su ejecución

    // Muestra información de la habitación
    public void MostrarInformacion()
    {
        Console.WriteLine($"Habitación: {Numero} | Tipo: {Tipo} | Precio: {Precio:C} | Disponible: {Disponible}"); // La parte :C significa formato moneda
    }
}

// Clase cliente
public class Cliente
{
    // Encapsulamiento
    public string Nombre { get; set; }        // Nombre de cliente
    public string Cedula { get; set; }        // Número de cedula
    public string Telefono { get; set; }      // Número de telefono

    // Constructor
    public Cliente(string nombre, string cedula, string telefono)
    {
        Nombre = nombre;                      // Nombre
        Cedula = cedula;                      // Cedula
        Telefono = telefono;                  // Telefono
    }
}

// Clase reserva
public class Reserva
{
    // Encapsulamiento
    public Cliente Cliente { get; set; }      // Cliente que reserva
    public Habitacion Habitacion { get; set; }// La habitación que reserva
    public DateTime FechaEntrada { get; set; }// La fecha de entrada
    public DateTime FechaSalida { get; set; } // La fecha de salida

    // Constructor
    public Reserva(Cliente cliente, Habitacion habitacion, DateTime entrada, DateTime salida)
    {
        Cliente = cliente;                    // Cliente
        Habitacion = habitacion;              // Habitación
        FechaEntrada = entrada;               // Fecha de entrada
        FechaSalida = salida;                 // Fecha de salida
    }

    // Calcula el costo total
    public decimal CalcularTotal()
    {
        // FechaSalida - FechaEntrada: Al restar dos objetos de tipo DateTime en C#, el 
        // resultado es un objeto de tipo TimeSpan. Este objeto representa un intervalo de tiempo (una duración)

        // .Days: Es una propiedad del objeto TimeSpan que extrae específicamente la cantidad de 
        // días completos que hay en esa diferencia de tiempo

        // int dias = ...: El resultado (un número entero) se almacena en la variable llamada dias
        int dias = (FechaSalida - FechaEntrada).Days;
        return dias * Habitacion.Precio;
    }

    // Muestra la reserva
    public void MostrarReserva()
    {
        Console.WriteLine($"Cliente: {Cliente.Nombre}");
        Console.WriteLine($"Habitación: {Habitacion.Numero}");
        Console.WriteLine($"Entrada: {FechaEntrada:d}");
        Console.WriteLine($"Salida: {FechaSalida:d}");
        Console.WriteLine($"Total: {CalcularTotal():C}");
        Console.WriteLine("--------------------------------");
    }
}

// Clase principal del hotel
public class Hotel
{
    // List<Habitacion> Indica que es una lista genérica que contendrá exclusivamente objetos de ese tipo
    public List<Habitacion> Habitaciones { get; set; }
    public List<Reserva> Reservas { get; set; }

    public Hotel()
    {
        // new: Es la palabra clave que reserva memoria para una nueva instancia (un nuevo objeto) en el sistema

        // List<Habitacion>(): Es el constructor de la clase List. 
        // Al ejecutar esto, se crea una instancia vacía de una lista diseñada para almacenar objetos de ese tipo
        Habitaciones = new List<Habitacion>();
        Reservas = new List<Reserva>();
    }

    // Registrar habitación
    public void AgregarHabitacion()
    {
        // try es si el código podría fallar
        try
        {
            Console.Write("Número: ");
            int numero = int.Parse(Console.ReadLine());

            if (Habitaciones.Any(h => h.Numero == numero))
            {
                Console.WriteLine("La habitación ya existe.");
                return;
            }

            Console.Write("Tipo: ");
            string tipo = Console.ReadLine();

            Console.Write("Precio: ");
            decimal precio = decimal.Parse(Console.ReadLine());

            Habitaciones.Add(new Habitacion(numero, tipo, precio));
            Console.WriteLine("Habitación agregada.");
        }
        // catch es que debe hacer el programa si ocurre un error

        // FormatException: Esta excepción ocurre cuando intentas convertir 
        // un valor de un tipo a otro, pero el formato no es válido
        catch (FormatException)
        {
            Console.WriteLine("Error: formato inválido.");
        }
        // finally es que siempre se ejecuta para liberar recursos
        finally
        {
            Console.WriteLine("Proceso finalizado.");
        }
    }

    // Mostrar disponibles
    public void MostrarHabitacionesDisponibles()
    {
        foreach (var h in Habitaciones.Where(x => x.Disponible))
            h.MostrarInformacion();
    }

    // Crear reserva
    public void CrearReserva()
    {
        try
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Cédula: ");
            string cedula = Console.ReadLine();

            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine();

            Console.Write("Habitación: ");
            int numero = int.Parse(Console.ReadLine());

            Habitacion hab = Habitaciones.FirstOrDefault(h => h.Numero == numero);

            if (hab == null)
            {
                Console.WriteLine("No existe.");
                return;
            }

            if (!hab.Disponible)
            {
                Console.WriteLine("Ocupada.");
                return;
            }

            Console.Write("Fecha entrada: ");
            DateTime entrada = DateTime.Parse(Console.ReadLine());

            Console.Write("Fecha salida: ");
            DateTime salida = DateTime.Parse(Console.ReadLine());

            if (salida <= entrada)
            {
                Console.WriteLine("Fecha inválida.");
                return;
            }

            Cliente cliente = new Cliente(nombre, cedula, telefono);

            Reservas.Add(new Reserva(cliente, hab, entrada, salida));

            hab.Disponible = false;

            Console.WriteLine("Reserva creada.");
        }
        // FormatException: Esta excepción ocurre cuando intentas convertir 
        // un valor de un tipo a otro, pero el formato no es válido
        catch (FormatException)
        {
            Console.WriteLine("Datos inválidos.");
        }
    }

    // Cancelar reserva
    public void CancelarReserva()
    {
        Console.Write("Número habitación: ");
        int numero = int.Parse(Console.ReadLine());

        Reserva reserva = Reservas.FirstOrDefault(r => r.Habitacion.Numero == numero);

        if (reserva != null)
        {
            reserva.Habitacion.Disponible = true;
            Reservas.Remove(reserva);
            Console.WriteLine("Reserva cancelada.");
        }
    }

    // Guardar habitaciones
    public void GuardarHabitacionesTXT()
    {
        List<string> lineas = new List<string>();

        foreach (var h in Habitaciones)
            lineas.Add($"{h.Numero},{h.Tipo},{h.Precio},{h.Disponible}");

        File.WriteAllLines("habitaciones.txt", lineas);
    }

    // Cargar habitaciones
    public void CargarHabitacionesTXT()
    {
        try
        {
            Habitaciones.Clear(); // Elimina las habitaciones actuales

            if (!File.Exists("habitaciones.txt"))
                return;

            foreach (string linea in File.ReadAllLines("habitaciones.txt"))
            {
                string[] d = linea.Split(',');

                Habitaciones.Add(new Habitacion(
                    int.Parse(d[0]),
                    d[1],
                    decimal.Parse(d[2]),
                    bool.Parse(d[3])
                ));
            }
        }
        // FileNotFoundException: Esta excepción ocurre cuando el programa intenta acceder 
        // a un archivo físico en el disco que no existe en la ruta especificada
        catch (FileNotFoundException)
        {
            Console.WriteLine("Archivo no encontrado.");
        }
        // Exception: Es la "madre" de todas las excepciones. 
        // Cualquier error que ocurra en .NET es, en última instancia, una Exception
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    // Guardar reservas
    public void GuardarReservasTXT()
    {
        List<string> lineas = new List<string>();

        foreach (var r in Reservas)
        {
            lineas.Add(
                $"{r.Cliente.Nombre},{r.Cliente.Cedula},{r.Cliente.Telefono}," +
                $"{r.Habitacion.Numero},{r.FechaEntrada:yyyy-MM-dd}," +
                $"{r.FechaSalida:yyyy-MM-dd}");
        }

        // File.WriteAllLines(ruta, listaDeStrings): Crea (o sobrescribe) un archivo 
        // y escribe una colección de cadenas de texto (un array o lista), una línea por cada elemento
        File.WriteAllLines("reservas.txt", lineas);
    }

    // Cargar reservas
    public void CargarReservasTXT()
    {
        try
        {
            Reservas.Clear(); // Elimina reservas actuales
            
            if (!File.Exists("reservas.txt"))
                return;

            // File.ReadAllLines(ruta): Lee todo el contenido de un archivo de texto 
            // y lo devuelve como un array de strings (string[]), donde cada elemento es una línea del archivo
            foreach (string linea in File.ReadAllLines("reservas.txt")) 
            {
                string[] d = linea.Split(',');

                Habitacion hab = Habitaciones.FirstOrDefault(
                    h => h.Numero == int.Parse(d[3]));

                if (hab != null)
                {
                    Cliente c = new Cliente(d[0], d[1], d[2]);

                    Reservas.Add(new Reserva(
                        c,
                        hab,
                        DateTime.Parse(d[4]),
                        DateTime.Parse(d[5])));

                    hab.Disponible = false;
                }
            }
        }
        // Exception: Es la "madre" de todas las excepciones. 
        // Cualquier error que ocurra en .NET es, en última instancia, una Exception
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    // Mostrar reservas
    public void MostrarReservas()
    {
        foreach (var r in Reservas)
            r.MostrarReserva();
    }
}

// Programa principal
class Program
{
    static void Main()
    {
        Hotel hotel = new Hotel();

        hotel.CargarHabitacionesTXT();
        hotel.CargarReservasTXT();

        int opcion;

        do
        {
            Console.WriteLine("\n===== SISTEMA HOTEL =====");
            Console.WriteLine("1. Registrar habitación");
            Console.WriteLine("2. Mostrar habitaciones disponibles");
            Console.WriteLine("3. Crear reserva");
            Console.WriteLine("4. Cancelar reserva");
            Console.WriteLine("5. Guardar datos");
            Console.WriteLine("6. Cargar datos");
            Console.WriteLine("7. Mostrar reservas");
            Console.WriteLine("8. Salir");

            Console.Write("Opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: hotel.AgregarHabitacion(); break;
                case 2: hotel.MostrarHabitacionesDisponibles(); break;
                case 3: hotel.CrearReserva(); break;
                case 4: hotel.CancelarReserva(); break;
                case 5:
                    hotel.GuardarHabitacionesTXT();
                    hotel.GuardarReservasTXT();
                    Console.WriteLine("Datos guardados.");
                    break;
                case 6:
                    hotel.CargarHabitacionesTXT();
                    hotel.CargarReservasTXT();
                    Console.WriteLine("Datos cargados.");
                    break;
                case 7:
                    hotel.MostrarReservas();
                    break;
            }

        } while (opcion != 8);
    }
}
