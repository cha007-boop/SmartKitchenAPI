using KitchenLib.Models;

namespace SmartKitchenAPI.Models
{
    /// <summary>Represents a barcode scan request.</summary>
    /// <param name="Barcode">The scanned barcode.</param>
    /// <param name="Mode">The inventory operation.</param>
    public record ScanRequestDTO(
        string Barcode,
        ScanMode Mode
    )
    {
    }
}
