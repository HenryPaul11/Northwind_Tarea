using Microsoft.AspNetCore.Identity.UI.Services;
using NorthwindLab.Models;

namespace NorthwindLab.Services;

public sealed class OrderNotificationService(
    IEmailSender sender, IConfiguration configuration, ILogger<OrderNotificationService> logger)
{
    public async Task<bool> TrySendAsync(Order order)
    {
        try
        {
            var recipient = configuration["Email:NotificationRecipient"];
            if (string.IsNullOrWhiteSpace(recipient))
                recipient = configuration["Email:Username"];
            if (string.IsNullOrWhiteSpace(recipient))
                throw new InvalidOperationException("Falta el destinatario de notificaciones.");

            await sender.SendEmailAsync(recipient, $"Northwind | Pedido #{order.OrderId} registrado",
                OrderCreatedEmail.Render(order, DateTimeOffset.UtcNow));
            return true;
        }
        catch (Exception error)
        {
            // Las respuestas del servidor SMTP pueden contener datos privados.
            logger.LogWarning("Pedido {OrderId} guardado. Envío de correo sin confirmar ({ErrorType}).",
                order.OrderId, error.GetType().Name);
            return false;
        }
    }
}
