using System.Collections.Generic;

namespace CarScannerMaui;

public delegate void ProductsReceivedEvent(List<IProduct> products, string DebugString = "");
