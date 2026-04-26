using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Application.Settings
{
    public class TokenSettings
    {
        public string SecurityKey { get; set; } = null!;
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public int AccessTokenSeconds { get; set; } = 900;
        public int RefreshTokenSeconds { get; set; } = 604800;
    }
}
