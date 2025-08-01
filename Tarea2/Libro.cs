
namespace Tarea2
{
    public class Libro
    {
        public required string Titulo { get; set; }
        public required string Autor { get; set; }
        public int AñoPublicacion { get; set; }


        public void MostrarInformacion()
        {
            Console.WriteLine($"Título: {Titulo}, Autor: {Autor}, Año: {AñoPublicacion}");
        }
    }
}

