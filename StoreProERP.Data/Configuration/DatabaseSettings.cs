using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Data.Configuration;

public class DatabaseSettings
{
    public string ServerName { get; set; }
        = string.Empty;

    public string DatabaseName { get; set; }
        = string.Empty;

    public string Authentication { get; set; }
        = "Windows";

    public bool TrustServerCertificate { get; set; }
        = true;
}
