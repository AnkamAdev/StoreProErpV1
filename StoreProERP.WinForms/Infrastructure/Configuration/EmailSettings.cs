using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Infrastructure.Configuration;

public class EmailSettings
{
    public const string SectionName = "EmailSettings";

    public string SmtpServer { get; set; }
        = "smtp.gmail.com";

    public int SmtpPort { get; set; }
        = 587;

    public bool UseSsl { get; set; }
        = true;

    public string SenderEmail { get; set; }
        = string.Empty;

    public string SenderName { get; set; }
        = "StorePro ERP";

    public string AppPassword { get; set; }
        = string.Empty;
}