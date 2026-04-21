using System;

namespace thomiger{

class Figura
{
    private string codigo;
    private double precio;
    private SuperHeroe superHeroe;
    private Dimension dimension;

    public Figura(string codigo, double precio, Dimension dimension, SuperHeroe superHeroe)
    {
        this.codigo = codigo;
        this.precio = precio;
        this.dimension = dimension;
        this.superHeroe = superHeroe;
    }

    public string GetCodigo() { return codigo; }
    public void SetCodigo(string codigo) { this.codigo = codigo; }

    public double GetPrecio() { return precio; }
    public void SetPrecio(double precio) { this.precio = precio; }

    public SuperHeroe GetSuperHeroe() { return superHeroe; }
    public void SetSuperHeroe(SuperHeroe sh) { this.superHeroe = sh; }

    public Dimension GetDimension() { return dimension; }
    public void SetDimension(Dimension d) { this.dimension = d; }

    public void SubirPrecio(double cantidad)
    {
        precio += cantidad;
    }

    public override string ToString()
    {
        return "Codigo: " + codigo +
               "\nPrecio: " + precio +
               "\n" + superHeroe.ToString() +
               "\n" + dimension.ToString();
    }
}
}