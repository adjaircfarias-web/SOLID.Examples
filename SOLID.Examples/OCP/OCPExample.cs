namespace SOLID.Examples.OCP;

// O Princípio Open/Closed afirma que entidades de software devem estar abertas para extensão, mas fechadas para modificação.
// Novas funcionalidades devem ser adicionadas criando novas classes, sem alterar o código existente.

#region Wrong Implementation

public enum TipoForma
{
    Circulo,
    Retangulo
}

// Viola o OCP: adicionar uma nova forma (ex.: Triangulo) exige modificar esta classe.
public class CalculadoraFormasWrong
{
    public double CalcularArea(TipoForma tipo, double valor1, double valor2 = 0)
    {
        switch (tipo)
        {
            case TipoForma.Circulo:
                return Math.PI * valor1 * valor1;
            case TipoForma.Retangulo:
                return valor1 * valor2;
            default:
                throw new ArgumentException("Tipo de forma não suportado.");
        }
    }
}

#endregion

#region Correct Implementation

// Classe base abstrata — fechada para modificação, aberta para extensão.
public abstract class FormaGeometrica
{
    public abstract double CalcularArea();
}

public class Circulo : FormaGeometrica
{
    private readonly double _raio;

    public Circulo(double raio) => _raio = raio;

    public override double CalcularArea() => Math.PI * _raio * _raio;
}

public class Retangulo : FormaGeometrica
{
    private readonly double _largura;
    private readonly double _altura;

    public Retangulo(double largura, double altura)
    {
        _largura = largura;
        _altura = altura;
    }

    public override double CalcularArea() => _largura * _altura;
}

// Para adicionar Triangulo basta criar uma nova classe — sem tocar em FormaGeometrica, Circulo ou Retangulo.
public class Triangulo : FormaGeometrica
{
    private readonly double _base;
    private readonly double _altura;

    public Triangulo(double @base, double altura)
    {
        _base = @base;
        _altura = altura;
    }

    public override double CalcularArea() => (_base * _altura) / 2;
}

#endregion
