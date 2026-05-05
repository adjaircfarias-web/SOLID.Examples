# S — Single Responsibility Principle (SRP)

> *"Uma classe deve ter um, e somente um, motivo para mudar."*
> — Robert C. Martin

## O que é?

O **Princípio da Responsabilidade Única** determina que cada classe deve encapsular apenas **uma responsabilidade** dentro do sistema. "Motivo para mudar" é a chave: se você consegue listar dois motivos distintos pelos quais uma classe precisaria ser alterada, ela está violando o SRP.

Isso não significa que a classe deva ter apenas um método — ela pode ter vários, desde que todos girem em torno do mesmo propósito coeso.

---

## O problema: `PixWrongExample`

```csharp
public class PixWrongExample
{
    public void Send() { ... }
    public void GenerateQRCode() { ... }
    public void SendEmailNotification() { ... }
}
```

Essa classe acumula **três responsabilidades distintas**:

| Método | Responsabilidade |
|---|---|
| `Send()` | Regra de negócio — processar o Pix |
| `GenerateQRCode()` | Infraestrutura — gerar o QR Code |
| `SendEmailNotification()` | Infraestrutura — enviar e-mail |

### Por que isso é problemático?

- Uma mudança na biblioteca de e-mail obriga a mexer na classe de Pix.
- Um novo formato de QR Code pode introduzir bugs no fluxo de envio.
- Testar o `Send()` em isolamento exige carregar a lógica de e-mail e QR Code.
- A classe cresce indefinidamente à medida que novas "conveniências" são adicionadas.

---

## A solução: `PixCorrectExample` + `IEmailNotificationService` + `IQrCodeService`

```csharp
public class PixCorrectExample
{
    private readonly IEmailNotificationService _emailNotificationService;
    private readonly IQrCodeService _qrCodeService;

    public PixCorrectExample(IEmailNotificationService emailNotificationService, IQrCodeService qrCodeService)
    {
        _emailNotificationService = emailNotificationService;
        _qrCodeService = qrCodeService;
    }

    public void Send() { ... }

    public void GenerateQRCode()
    {
        _qrCodeService.GenerateQRCode();
    }

    public void SendEmailNotification()
    {
        _emailNotificationService.SendEmailNotification();
    }
}

public interface IEmailNotificationService
{
    void SendEmailNotification();
}

public interface IQrCodeService
{
    void GenerateQRCode();
}
```

As responsabilidades de **enviar e-mail** e **gerar QR Code** foram extraídas para abstrações próprias. Agora:

- `PixCorrectExample` tem um único motivo para mudar: a regra de negócio do Pix.
- `IEmailNotificationService` tem um único motivo para mudar: a lógica de notificação por e-mail.
- `IQrCodeService` tem um único motivo para mudar: a lógica de geração de QR Code.
- Cada parte pode ser testada, substituída e evoluída de forma independente.

---

## Identificando violações do SRP na prática

Alguns sinais de alerta comuns:

- A classe importa namespaces de domínios completamente diferentes (ex.: `System.Net.Mail` dentro de uma classe de pagamento).
- O nome da classe usa "e" ou "ou" para se descrever (ex.: `OrderManagerAndNotifier`).
- Métodos do tipo `SendEmail`, `GeneratePDF`, `SaveToDatabase` convivem na mesma classe de negócio.
- A classe é modificada com frequência por desenvolvedores de equipes diferentes.

---

## Benefícios

- **Manutenibilidade**: alterações ficam contidas na classe correta.
- **Testabilidade**: dependências podem ser mockadas com facilidade via injeção de dependência.
- **Legibilidade**: classes menores e focadas são mais fáceis de compreender.
- **Reusabilidade**: `IEmailNotificationService` pode ser reutilizada em qualquer outro contexto sem arrastar lógica de Pix junto.

---

📂 Implementação: [`SRPExample.cs`](./SRPExample.cs)

← [Voltar para o projeto principal](../../README.md)
