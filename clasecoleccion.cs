using System;
using System.Collections.Generic;

namespace thomiger{

class Coleccion
{
    private string nombreColeccion;
    private List<Figura> listaFiguras;

    public Coleccion(string nombre)
    {
        nombreColeccion = nombre;
        listaFiguras = new List<Figura>();
    }

    public string GetNombre() { return nombreColeccion; }
    public void SetNombre(string nombre) { nombreColeccion = nombre; }

    public void AnadirFigura(Figura fig)
    {
        listaFiguras.Add(fig);
    }

    public void SubirPrecio(double cantidad, string id)
    {
        foreach (Figura f in listaFiguras)
        {
            if (f.GetCodigo() == id)
            {
                f.SubirPrecio(cantidad);
            }
        }
    }

    public string ConCapa()
    {
        string resultado = "";
        foreach (Figura f in listaFiguras)
        {
            if (f.GetSuperHeroe().GetCapa())
            {
                resultado += f.ToString() + "\n\n";
            }
        }
        return resultado;
    }

    public Figura MasValioso()
    {
        Figura max = null;
        foreach (Figura f in listaFiguras)
        {
            if (max == null || f.GetPrecio() > max.GetPrecio())
            {
                max = f;
            }
        }
        return max;
    }

    public double GetValorColeccion()
    {
        double total = 0;
        foreach (Figura f in listaFiguras)
        {
            total += f.GetPrecio();
        }
        return total;
    }

    public double GetVolumenColeccion()
    {
        double total = 0;
        foreach (Figura f in listaFiguras)
        {
            total += f.GetDimension().GetVolumen();
        }
        return total + 200;
    }

    public override string ToString()
    {
        string resultado = "Coleccion: " + nombreColeccion + "\n";
        foreach (Figura f in listaFiguras)
        {
            resultado += f.ToString() + "\n\n";
        }
        return resultado;
    }
}
}