
namespace Tarea2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Libros
            Libro libro1 = new Libro { Titulo = "El Principito", Autor = "Antoine de Saint-Exupéry", AñoPublicacion = 1943 };
            Libro libro2 = new Libro { Titulo = "Cien Años de Soledad", Autor = "Gabriel García Márquez", AñoPublicacion = 1967 };
            Libro libro3 = new Libro { Titulo = "Don Quijote", Autor = "Miguel de Cervantes", AñoPublicacion = 1605 };

            // Personas
            Persona persona1 = new Persona { Nombre = "Sofía", Apellido = "García", Edad = 25 };
            Persona persona2 = new Persona { Nombre = "Luis", Apellido = "Martínez", Edad = 30 };

            // Estante
            Estante estante = new Estante { NumeroEstante = 1, CapacidadMaxima = 5 };
            estante.LibrosEnEstante.Add(libro1);
            estante.LibrosEnEstante.Add(libro2);
            estante.LibrosEnEstante.Add(libro3);

            // Mostrar información
            Console.WriteLine("== LIBROS ==");
            libro1.MostrarInformacion();
            libro2.MostrarInformacion();
            libro3.MostrarInformacion();

            Console.WriteLine("\n== PERSONAS ==");
            persona1.Saludar();
            persona2.Saludar();

            Console.WriteLine("\n== ESTANTE ==");
            estante.MostrarContenido();
        }
    }
}
