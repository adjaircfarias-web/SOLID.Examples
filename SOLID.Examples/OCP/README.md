# O — Open/Closed Principle (OCP)

> *"Entidades de software devem ser abertas para extensão, mas fechadas para modificação."*
> — Bertrand Meyer / Robert C. Martin

## O que é?

O **Princípio Aberto/Fechado** determina que uma classe deve poder ter seu comportamento **estendido sem que seu código-fonte precise ser alterado**. Toda vez que adicionar uma nova funcionalidade exige editar uma classe existente, há risco de introduzir bugs em algo que já funcionava.

A solução clássica é depender de **abstrações**: a classe base define o contrato, e cada nova variação é implementada em uma nova classe derivada.

---

## O problema: `CalculadoraFormasWrong`

```csharp
public enum TipoForma { Circulo, Retangulo }

public class CalculadoraFormasWrong
{
    public double CalcularArea(TipoForma tipo, double valor1, double valor2 = 0)
    {
        switch (tipo)
        {
            case TipoForma.Circulo:    return Math.PI * valor1 * valor1;
            case TipoForma.Retangulo:  return valor1 * valor2;
            default: throw new ArgumentException("Tipo de forma não suportado.");
        }
    }
}
```

Para adicionar suporte a `Triangulo` é obrigatório:

1. Incluir `Triangulo` no enum `TipoForma`
2. Abrir `CalculadoraFormasWrong` e adicionar um novo `case`

Isso viola o OCP: **a classe precisa ser modificada a cada nova forma**.

### Por que isso é problemático?

- Cada modificação re-expõe o código existente a novos bugs.
- O `switch` cresce indefinidamente conforme novas formas são adicionadas.
- Testar uma forma em isolamento obriga instanciar a classe inteira.
- Em sistemas maiores, essa classe tende a se tornar um ponto central de falha.

---

## A solução: `FormaGeometrica` + classes derivadas

```csharp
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
    public Retangulo(double largura, double altura) { _largura = largura; _altura = altura; }

    public override double CalcularArea() => _largura * _altura;
}

// Nova forma adicionada sem tocar em nenhuma classe existente.
public class Triangulo : FormaGeometrica
{
    private readonly double _base;
    private readonly double _altura;
    public Triangulo(double @base, double altura) { _base = @base; _altura = altura; }

    public override double CalcularArea() => (_base * _altura) / 2;
}
```

`FormaGeometrica` define o contrato (`CalcularArea`) e **nunca precisa mudar**. Adicionar `Triangulo` — ou qualquer outra forma futura — é apenas criar uma nova classe. O código existente não é tocado.

---

## O que mudou entre os dois exemplos?

| | `CalculadoraFormasWrong` | `FormaGeometrica` + derivadas |
|---|---|---|
| Adicionar nova forma | Modificar classe existente | Criar nova classe |
| Risco ao existente | Alto — `switch` reabre código testado | Nenhum |
| Testabilidade | Acoplada a todos os tipos | Cada forma testada isoladamente |
| Crescimento | `switch` cresce sem limite | Novas classes independentes |

---

## Identificando violações do OCP na prática

- Métodos com `switch` ou longos `if/else` baseados em tipo ou enum.
- Strings ou constantes que controlam qual "variante" de lógica executar.
- A mesma classe sendo alterada repetidamente a cada novo requisito de negócio.
- Comentários do tipo `// adicionar novo caso aqui` no meio de um `switch`.

---

## Benefícios

- **Estabilidade**: código que funciona não é reaberto para alteração.
- **Extensibilidade**: novas formas, novos comportamentos — sempre via classes novas.
- **Testabilidade**: cada implementação concreta pode ser testada de forma totalmente isolada.
- **Escalabilidade**: o contrato abstrato permanece estável independente de quantas formas existam.

---

📂 Implementação: [`OCPExample.cs`](./OCPExample.cs)

← [Voltar para o projeto principal](../../README.md)
