using System.Text.Encodings.Web;
using NorthwindLab.Models;

namespace NorthwindLab.Services;

internal static class OrderCreatedEmail
{
    public static string Render(Order order, DateTimeOffset generatedAt)
    {
        static string Field(string? value) =>
            string.IsNullOrWhiteSpace(value) ? "Sin especificar" : HtmlEncoder.Default.Encode(value);

        var destination = string.Join(", ", new[] { order.ShipAddress, order.ShipCity,
            order.ShipRegion, order.ShipPostalCode, order.ShipCountry }.Where(s => !string.IsNullOrWhiteSpace(s)));

        return $"""
            <!doctype html>
            <html lang="es"><head><meta charset="utf-8"><title>Pedido registrado</title></head>
            <body style="margin:0;background:#eef3f7;font-family:Arial,sans-serif;color:#17324a">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0"><tr><td align="center" style="padding:24px 10px">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="max-width:580px;background:#ffffff">
              <tr><td style="background:#123451;color:white;padding:20px 24px;font-size:22px"><strong>Northwind</strong></td></tr>
              <tr><td style="padding:24px">
                <h1 style="font-size:23px;margin:0;color:#10675d">Pedido #{order.OrderId} registrado</h1>
                <p>Se guardó un nuevo pedido en Northwind con los siguientes datos.</p>
                <table width="100%" cellpadding="8" cellspacing="0" style="text-align:left;font-size:15px">
                  <tr bgcolor="#eef3f7"><th scope="row">Cliente</th><td>{Field(order.CustomerId)}</td></tr>
                  <tr><th scope="row">Empleado</th><td>{Field(order.EmployeeId?.ToString())}</td></tr>
                  <tr bgcolor="#eef3f7"><th scope="row">Fecha del pedido</th><td>{Field(order.OrderDate?.ToString("dd/MM/yyyy"))}</td></tr>
                  <tr><th scope="row">Destinatario</th><td>{Field(order.ShipName)}</td></tr>
                  <tr bgcolor="#eef3f7"><th scope="row">Dirección</th><td>{Field(destination)}</td></tr>
                  <tr><th scope="row">Flete</th><td>{Field(order.Freight?.ToString("N2"))}</td></tr>
                </table>
              </td></tr>
              <tr><td style="padding:18px 24px;background:#e0eaf0;font-size:13px">
                Aviso automático de Northwind generado el {generatedAt.UtcDateTime:dd/MM/yyyy HH:mm} UTC.
                Consulta el módulo de pedidos para revisar los detalles.
              </td></tr>
            </table></td></tr></table></body></html>
            """;
    }
}
