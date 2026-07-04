using System;
using System.Drawing;

namespace VehicleTicketSystem.Services
{
    /// <summary>
    /// Generador de códigos QR para los tickets
    /// </summary>
    public class QRCodeGenerator
    {
        /// <summary>
        /// Genera un código QR en formato de imagen
        /// </summary>
        public static Bitmap GenerarCodigoQR(string datos)
        {
            try
            {
                var writer = new ZXing.BarcodeWriter()
                {
                    Format = ZXing.BarcodeFormat.QR_CODE,
                    Options = new ZXing.Common.EncodingOptions
                    {
                        Width = 300,
                        Height = 300,
                        Margin = 0
                    }
                };

                Bitmap bitmap = writer.Write(datos);
                return bitmap;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar código QR: {ex.Message}");
            }
        }

        /// <summary>
        /// Genera un string codificado en Base64 del código QR
        /// </summary>
        public static string GenerarCodigoQRString(string datos)
        {
            try
            {
                var bitmap = GenerarCodigoQR(datos);
                using (var ms = new System.IO.MemoryStream())
                {
                    bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    byte[] bytes = ms.ToArray();
                    return Convert.ToBase64String(bytes);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar string QR: {ex.Message}");
            }
        }
    }
}
