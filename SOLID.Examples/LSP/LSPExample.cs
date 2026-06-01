namespace SOLID.Examples.LSP;

// O Princípio da Substituição de Liskov (LSP) afirma que objetos de uma subclasse devem poder
// substituir objetos da superclasse sem alterar a corretude do programa.
// Uma classe derivada nunca deve lançar exceções para métodos herdados nem enfraquecer contratos
// definidos pela classe base — caso contrário, o polimorfismo se torna uma armadilha.

#region Wrong Implementation

// Contrato base: toda forma de pagamento pode ser processada e estornada.
public abstract class FormaPagamentoWrong
{
    public abstract void ProcessarPagamento(decimal valor);
    public abstract void EstornarPagamento(decimal valor);
}

public class CartaoCreditoWrong : FormaPagamentoWrong
{
    public override void ProcessarPagamento(decimal valor)
    {
        // Processa cobrança no cartão
    }

    public override void EstornarPagamento(decimal valor)
    {
        // Estorna o valor no cartão — funciona normalmente
    }
}

// Viola o LSP: BoletoBancario não suporta estorno direto, mas herda o contrato que promete suportá-lo.
// Qualquer código que itere sobre uma lista de FormaPagamentoWrong e chame EstornarPagamento vai quebrar.
public class BoletoBancarioWrong : FormaPagamentoWrong
{
    public override void ProcessarPagamento(decimal valor)
    {
        // Registra o boleto para pagamento
    }

    public override void EstornarPagamento(decimal valor)
    {
        throw new NotSupportedException("Boleto bancário não suporta estorno direto.");
    }
}

#endregion

#region Correct Implementation

// Contrato base: toda forma de pagamento sabe ser processada.
// Estorno é uma capacidade opcional, declarada em interface separada.
public abstract class FormaPagamento
{
    public abstract void ProcessarPagamento(decimal valor);
}

public interface IEstornavel
{
    void EstornarPagamento(decimal valor);
}

// CartaoCredito suporta pagamento e estorno — implementa os dois contratos.
public class CartaoCredito : FormaPagamento, IEstornavel
{
    public override void ProcessarPagamento(decimal valor)
    {
        // Processa cobrança no cartão
    }

    public void EstornarPagamento(decimal valor)
    {
        // Estorna o valor no cartão
    }
}

// BoletoBancario suporta apenas pagamento — substitui FormaPagamento sem quebrar nada.
public class BoletoBancario : FormaPagamento
{
    public override void ProcessarPagamento(decimal valor)
    {
        // Registra o boleto para pagamento
    }
}

// Código consumidor: usa o contrato correto para cada operação.
public class ProcessadorDePagamento
{
    public void Processar(FormaPagamento pagamento, decimal valor)
    {
        pagamento.ProcessarPagamento(valor);
    }

    public void Estornar(FormaPagamento pagamento, decimal valor)
    {
        if (pagamento is IEstornavel estornavel)
            estornavel.EstornarPagamento(valor);
        else
            throw new InvalidOperationException($"{pagamento.GetType().Name} não suporta estorno.");
    }
}

#endregion
