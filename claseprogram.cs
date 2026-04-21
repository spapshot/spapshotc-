using System;
using thomiger;
class Program
{
    public static void Main(string[] args)
    {
        SuperHeroe sh = new SuperHeroe("Batman");
        sh.SetDescripcion("Traje negro");
        sh.SetCapa(true);

        Dimension d = new Dimension(10, 5, 3);

        Figura f = new Figura("A1", 1000, d, sh);

        Coleccion c = new Coleccion("DC");
        c.AnadirFigura(f);

        Console.WriteLine(c.ToString());

        Console.ReadKey();
    }
}