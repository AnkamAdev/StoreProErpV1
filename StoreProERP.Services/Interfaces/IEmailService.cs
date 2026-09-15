using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.Interfaces;
public interface IEmailService
{
    Task SendInvoiceAsync(
        string recipientEmail,
        string subject,
        string body,
        IEnumerable<string> attachmentFiles);
}
