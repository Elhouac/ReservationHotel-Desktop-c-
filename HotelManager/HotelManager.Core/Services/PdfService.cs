using HotelManager.Core.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HotelManager.Core.Services
{
    public class PdfService
    {
        private readonly QRCodeService qrCodeService = new QRCodeService();

        public void GenererBon(Reservation reservation, Client client, string numeroChambre,
            string typeChambre, string chemin)
        {
            if (reservation is null || client is null) throw new ArgumentNullException();
            if (string.IsNullOrWhiteSpace(chemin)) throw new ArgumentException("Le chemin du PDF est obligatoire.");

            QuestPDF.Settings.License = LicenseType.Community;
            byte[] qrCode = qrCodeService.Generer(reservation.Reference);
            int nuits = (reservation.DateDepart - reservation.DateArrivee).Days;

            Document.Create(document => document.Page(page =>
            {
                page.Margin(40);
                page.Header().Text("HOTELMANAGER").FontSize(24).Bold().FontColor(Colors.Blue.Darken2);
                page.Content().Column(col =>
                {
                    col.Spacing(10);
                    col.Item().Text("Bon de réservation").FontSize(18).Bold();
                    col.Item().Text($"Référence : {reservation.Reference}");
                    col.Item().Text($"Client : {client.NomComplet()}");
                    col.Item().Text($"Chambre : {numeroChambre} ({typeChambre})");
                    col.Item().Text($"Séjour : {reservation.DateArrivee:d} au {reservation.DateDepart:d} ({nuits} nuit(s))");
                    col.Item().Text($"Nombre de personnes : {reservation.NbPersonnes}");
                    col.Item().Text($"Tarif par nuit : {reservation.TarifNuit:N2} DH");
                    col.Item().Text($"Montant total : {reservation.MontantTotal:N2} DH").Bold();
                    col.Item().Text($"Statut : {reservation.Statut}");
                    col.Item().Image(qrCode).FitWidth();
                    col.Item().Text("QR Code : référence de réservation uniquement.").FontSize(9);
                });
                page.Footer().AlignCenter().Text("Document généré par HotelManager").FontSize(9);
            })).GeneratePdf(chemin);
        }
    }
}
