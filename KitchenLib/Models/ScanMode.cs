using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLib.Models
{
    /// <summary>Specifies how a scanned item changes inventory.</summary>
    public enum ScanMode
    {
        /// <summary>Adds the scanned item.</summary>
        Add,
        /// <summary>Subtracts the scanned item.</summary>
        Subtract
    }
}
