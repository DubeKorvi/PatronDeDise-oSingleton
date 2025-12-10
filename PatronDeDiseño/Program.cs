//TODO patron Singlenton

using System;

public class logger 
{
    private static logger _instancia = new logger();

    //Usamos el constructor como privado para evitar new desde fuera de la clase
    private logger() 
    { 
      
    }

    //Usamos una propiedad publica parar acceder a la instancia

    public static logger Instancia
    {
        get
        {
            return _instancia;
        }
    }


    public void Log(string mensaje)
    {
        Console.WriteLine($"[Log] {mensaje}");
    }

}
 // el patron singleton evita que se instancie mas de una vez 
class Program
{
    static void Main()
    {
        logger log1 = logger.Instancia;
        logger log2 = logger.Instancia;

        log1.Log("Hola desde el log");

        Console.WriteLine($"Es la misma instancia? {object.ReferenceEquals(log1,log2)}");
    }
}
