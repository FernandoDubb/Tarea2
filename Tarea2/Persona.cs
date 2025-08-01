

namespace Tarea2
{
    public class Persona
    {
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public int Edad { get; set; }

        public void Saludar()
        {
            Console.WriteLine($"¡Hola! Soy {Nombre} {Apellido} y tengo {Edad} años.");
        }
    }
}
