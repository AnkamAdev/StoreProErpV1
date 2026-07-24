using StoreProERP.Data.Entities;
using StoreProERP.Services.Session;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.Authentication;

public class LoginResult
{
    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    public UserSession? Session { get; init; }
}