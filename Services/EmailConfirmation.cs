using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace NorthwindLab.Services;

internal static class EmailConfirmation
{
    public static Task SendAsync(IEmailSender sender, string email, string callbackUrl) =>
        SendAsync(sender, email, callbackUrl,
            subject: "Confirma tu correo electrónico | Northwind Lab",
            title: "Confirma tu correo electrónico",
            instructions: "Verifica que esta dirección de correo te pertenece para completar la configuración de tu cuenta en Northwind Lab.",
            buttonText: "Confirmar mi correo");

    public static Task SendChangeAsync(IEmailSender sender, string email, string callbackUrl) =>
        SendAsync(sender, email, callbackUrl,
            subject: "Confirma tu nuevo correo electrónico | Northwind Lab",
            title: "Confirma tu nuevo correo",
            instructions: "Confirma esta dirección para actualizar el correo electrónico asociado a tu cuenta de Northwind Lab.",
            buttonText: "Confirmar mi nuevo correo");

    private static Task SendAsync(IEmailSender sender, string email, string callbackUrl,
        string subject, string title, string instructions, string buttonText)
    {
        var confirmationLink = HtmlEncoder.Default.Encode(callbackUrl);

        var html = $"""
            <!doctype html>
            <html lang="es">
            <head>
              <meta charset="utf-8">
              <meta name="viewport" content="width=device-width, initial-scale=1">
              <title>{title}</title>
            </head>
            <body style="margin:0;padding:0;background-color:#f2f5fa;font-family:'Segoe UI',Arial,sans-serif;color:#182b49;">
              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" bgcolor="#f2f5fa" style="width:100%;">
                <tr>
                  <td align="center" style="padding:32px 16px;">
                    <!--[if mso]><table role="presentation" width="560" cellpadding="0" cellspacing="0"><tr><td><![endif]-->
                    <table role="presentation" width="100%" cellpadding="0" cellspacing="0" bgcolor="#ffffff"
                           style="width:100%;max-width:560px;border:1px solid #e0e7f0;border-radius:16px;">
                      <tr>
                        <td bgcolor="#142744" style="padding:20px 24px;border-radius:15px 15px 0 0;border-bottom:3px solid #3f75e7;">
                          <table role="presentation" cellpadding="0" cellspacing="0">
                            <tr>
                              <td aria-hidden="true" width="36" height="36" align="center" bgcolor="#386cdf"
                                  style="border-radius:9px;color:#ffffff;font-size:19px;font-weight:700;">N</td>
                              <td style="padding-left:11px;color:#ffffff;font-size:18px;font-weight:700;">Northwind Lab</td>
                            </tr>
                          </table>
                        </td>
                      </tr>
                      <tr>
                        <td style="padding:30px 24px;">
                          <h1 style="margin:0 0 12px;color:#182b49;font-size:29px;line-height:1.2;font-weight:700;">{title}</h1>
                          <p style="margin:0 0 24px;color:#40536d;font-size:16px;line-height:1.55;">{instructions}</p>
                          <table role="presentation" cellpadding="0" cellspacing="0">
                            <tr>
                              <td align="center" bgcolor="#245acb" style="border-radius:9px;mso-padding-alt:14px 20px;">
                                <a href="{confirmationLink}"
                                   style="display:inline-block;padding:14px 20px;mso-padding-alt:0;color:#ffffff;font-size:16px;line-height:20px;font-weight:700;text-decoration:none;">{buttonText}</a>
                              </td>
                            </tr>
                          </table>
                          <p style="margin:20px 0 0;color:#5c6d83;font-size:14px;line-height:1.55;">
                            Si el botón no funciona, usa el <a href="{confirmationLink}" style="color:#245acb;text-decoration:underline;">enlace de confirmación</a>.
                          </p>
                        </td>
                      </tr>
                      <tr>
                        <td bgcolor="#f8faff" style="padding:16px 24px;border-top:1px solid #e0e7f0;border-radius:0 0 15px 15px;color:#5c6d83;font-size:14px;line-height:1.5;">
                          Si no solicitaste esta confirmación, puedes ignorar este mensaje.
                        </td>
                      </tr>
                    </table>
                    <!--[if mso]></td></tr></table><![endif]-->
                  </td>
                </tr>
              </table>
            </body>
            </html>
            """;

        return sender.SendEmailAsync(email, subject, html);
    }
}
