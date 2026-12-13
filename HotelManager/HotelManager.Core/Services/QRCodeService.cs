using QRCoder;

namespace HotelManager.Core.Services
{
    public class QRCodeService
    {
        public byte[] Generer(string reference)
        {
            if (string.IsNullOrWhiteSpace(reference))
                throw new ArgumentException("La référence est obligatoire.", nameof(reference));

            using var generateur = new QRCodeGenerator();
            using var donnees = generateur.CreateQrCode(reference, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new PngByteQRCode(donnees);
            return qrCode.GetGraphic(10);
        }
    }
}
