using HotelManager.Core.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace HotelManager.Core.Services
{
    public class EmailService
    {
        public async Task<bool> EnvoyerConfirmationAsync(Client client, Reservation reservation, string? cheminPdf = null, CancellationToken cancellationToken = default)
        {
            string? hote = Environment.GetEnvironmentVariable("SMTP_HOST");
            string? portTexte = Environment.GetEnvironmentVariable("SMTP_PORT");
            string? utilisateur = Environment.GetEnvironmentVariable("SMTP_USER");
            string? motDePasse = Environment.GetEnvironmentVariable("SMTP_PASSWORD");
            string? expediteur = Environment.GetEnvironmentVariable("SMTP_FROM");
            if (string.IsNullOrWhiteSpace(hote) || !int.TryParse(portTexte, out int port) ||
                string.IsNullOrWhiteSpace(utilisateur) || string.IsNullOrWhiteSpace(motDePasse) ||
                string.IsNullOrWhiteSpace(expediteur))
                return false;

            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(expediteur));
            message.To.Add(MailboxAddress.Parse(client.Email));
            message.Subject = $"Confirmation de réservation {reservation.Reference}";
            var corps = new BodyBuilder
            {
                TextBody = $"Bonjour {client.Prenom},\n\nVotre réservation {reservation.Reference} est enregistrée.\n" +
                    $"Séjour du {reservation.DateArrivee:d} au {reservation.DateDepart:d}.\n" +
                    $"Montant total : {reservation.MontantTotal:N2} DH."
            };
            if (!string.IsNullOrWhiteSpace(cheminPdf) && File.Exists(cheminPdf)) corps.Attachments.Add(cheminPdf);
            message.Body = corps.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(hote, port, SecureSocketOptions.Auto, cancellationToken);
            await smtp.AuthenticateAsync(utilisateur, motDePasse, cancellationToken);
            await smtp.SendAsync(message, cancellationToken);
            await smtp.DisconnectAsync(true, cancellationToken);
            return true;
        }
    }
}
