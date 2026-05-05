using System.Net.Mail;

namespace SOLID.Examples.SRP;

//O Princípio da Responsabilidade Única (SRP) afirma que uma classe deve ter apenas um motivo para mudar, o que significa que deve ter apenas um trabalho ou responsabilidade.
//Este princípio ajuda a criar um código mais sustentável e flexível, garantindo que cada classe tenha um propósito claro e focado.
//Uma classe deve ter um, e apenas um motivo para ser alterada. Isso significa que uma classe deve ter apenas uma responsabilidade ou função.
//Se uma classe tiver mais de uma responsabilidade, ela se torna mais difícil de entender, manter e modificar, pois mudanças em uma responsabilidade podem afetar as outras responsabilidades.

#region Wrong Implementation
public class PixWrongExample
{
    public void Send()
    {
        //Implementação do envio de Pix
    }

    public void GenerateQRCode()
    {
        //Implementação da geração de QR Code
    }

    public void SendEmailNotification()
    {
        var email = new MailMessage("sender@example.com", "recipient@example.com");
        //Restante da implementação do envio de email
    }
}
#endregion

#region Correct Implementation
public class PixCorrectExample
{
    private readonly IEmailNotificationService _emailNotificationService;
    private readonly IQrCodeService _qrCodeService;

    public PixCorrectExample(IEmailNotificationService emailNotificationService, IQrCodeService qrCodeService)
    {
        _emailNotificationService = emailNotificationService;
        _qrCodeService = qrCodeService;
    }

    public void Send()
    {
        //Implementação do envio de Pix
    }
    public void GenerateQRCode()
    {
        _qrCodeService.GenerateQRCode();
    }

    public void SendEmailNotification()
    {
        _emailNotificationService.SendEmailNotification();
    }
}
#endregion

#region Email Notification
public interface IEmailNotificationService
{
    void SendEmailNotification();
}
#endregion

#region QrCodeService   
public interface IQrCodeService
{
    void GenerateQRCode();
}
#endregion