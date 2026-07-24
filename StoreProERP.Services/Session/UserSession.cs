using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using StoreProERP.Data.Entities;

namespace StoreProERP.Services.Session;

public class UserSession
{
    public int UserId { get; init; }

    public string UserName { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;
}