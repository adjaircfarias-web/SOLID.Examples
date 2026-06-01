# L — Liskov Substitution Principle (LSP)

> *"Objetos de uma subclasse devem poder substituir objetos da superclasse sem alterar a corretude do programa."*
> — Barbara Liskov / Robert C. Martin

## O que é?

O **Princípio da Substituição de Liskov** determina que qualquer lugar que usa uma classe base deve continuar funcionando corretamente quando recebe uma subclasse no lugar. Em outras palavras: se `B` herda de `A`, então `B` deve honrar todos os contratos de `A` — sem lançar exceções inesperadas, sem ignorar comportamentos prometidos, sem exigir que o chamador saiba qual subclasse está usando.

O teste prático é simples: substitua a classe base pela subclasse e veja se o sistema continua se comportando como esperado.

---

## O problema: `BoletoBancarioWrong`

```csharp
public abstract class FormaPagamentoWrong
{
    public abstract void ProcessarPagamento(decimal valor);
    public abstract void EstornarPagamento(decimal valor);  // contrato prometido a todos
}

public class CartaoCreditoWrong : FormaPagamentoWrong
{
    public override void ProcessarPagamento(decimal valor) { /* OK */ }
    public override void EstornarPagamento(decimal valor)  { /* OK */ }
}

public class BoletoBancarioWrong : FormaPagamentoWrong
{
    public override void ProcessarPagamento(decimal valor) { /* OK */ }
    public override void EstornarPagamento(decimal valor)
    {
        throw new NotSupportedException("Boleto bancário não suporta estorno direto.");
    }
}
```

O código abaixo funciona com `CartaoCreditoWrong` mas explode com `BoletoBancarioWrong`:

```csharp
void EstornarTodos(IEnumerable<FormaPagamentoWrong> pagamentos, decimal valor)
{
    foreach (var p in pagamentos)
        p.EstornarPagamento(valor);  // 💥 NotSupportedException quando p é boleto
}
```

### Por que isso é problemático?

- O chamador não consegue usar o polimorfismo com segurança — precisa saber o tipo concreto.
- `NotSupportedException` em um método abstrato indica que a hierarquia foi mal projetada.
- Testes que passam com a classe base podem falhar silenciosamente com a subclasse.
- Cada novo tipo de pagamento sem suporte a estorno força verificações de tipo espalhadas pelo código.

---

## A solução: separar o contrato de estorno em `IEstornavel`

```csharp
public abstract class FormaPagamento
{
    public abstract void ProcessarPagamento(decimal valor);
}

public interface IEstornavel
{
    void EstornarPagamento(decimal valor);
}

public class CartaoCredito : FormaPagamento, IEstornavel
{
    public override void ProcessarPagamento(decimal valor) { /* processa */ }
    public void EstornarPagamento(decimal valor)           { /* estorna  */ }
}

public class BoletoBancario : FormaPagamento
{
    public override void ProcessarPagamento(decimal valor) { /* processa */ }
    // Não implementa IEstornavel — honesto sobre o que suporta
}
```

O código consumidor expressa a intenção com segurança:

```csharp
public class ProcessadorDePagamento
{
    public void Processar(FormaPagamento pagamento, decimal valor)
        => pagamento.ProcessarPagamento(valor);

    public void Estornar(FormaPagamento pagamento, decimal valor)
    {
        if (pagamento is IEstornavel estornavel)
            estornavel.EstornarPagamento(valor);
        else
            throw new InvalidOperationException($"{pagamento.GetType().Name} não suporta estorno.");
    }
}
```

`BoletoBancario` é um `FormaPagamento` perfeito — substitui a base em qualquer contexto de processamento sem surpresas.

---

## O que mudou entre os dois exemplos?

| | `FormaPagamentoWrong` + subclasses | `FormaPagamento` + `IEstornavel` |
|---|---|---|
| Contrato de estorno | Prometido a todos, quebrado no boleto | Declarado apenas para quem suporta |
| Uso polimórfico seguro | Não — requer verificação de tipo | Sim — `FormaPagamento` sempre funciona |
| Descoberta de capacidade | Exceção em tempo de execução | Interface explícita em tempo de compilação |
| Adição de novo método de pagamento | Força implementação de estorno ou exceção | Implementa apenas o que suporta |

---

## Identificando violações do LSP na prática

- Subclasses que lançam `NotSupportedException` ou `NotImplementedException` para métodos herdados.
- Código que faz `if (pagamento is CartaoCredito)` antes de chamar um método da classe base.
- Pré-condições mais rígidas ou pós-condições mais fracas na subclasse em relação à base.
- Comentários do tipo `// não aplicável para este tipo` dentro de uma implementação herdada.

---

## Benefícios

- **Confiabilidade**: substituir a base pela subclasse nunca surpreende o chamador.
- **Polimorfismo real**: listas de `FormaPagamento` podem ser iteradas sem guards de tipo.
- **Design honesto**: interfaces declaram capacidades opcionais em vez de herança forçada.
- **Testabilidade**: qualquer subclasse pode ser usada nos mesmos testes da classe base.

---

📂 Implementação: [`LSPExample.cs`](./LSPExample.cs)

← [Voltar para o projeto principal](../../README.md)
