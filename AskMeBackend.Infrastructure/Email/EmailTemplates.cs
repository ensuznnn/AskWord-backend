using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMeBackend.Infrastructure.Email
{
    public static class EmailTemplates
    {
        public static string PasswordReset(string userName, string resetUrl)
        {
            return $@"
<html>
<head>
    <style>
        body {{
            font-family: Arial, sans-serif;
            background-color: #f4f4f4;
        }}
        .container {{
            background-color: #fff;
            margin: 40px auto;
            padding: 20px;
            width: 600px;
            border-radius: 8px;
        }}
        .btn {{
            display: inline-block;
            padding: 10px 15px;
            background: #007bff;
            color: white;
            text-decoration: none;
            border-radius: 5px;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <h2>Password Reset</h2>

        <p>Hi {userName},</p>

        <p>We received a request to reset your password.</p>

        <a class='btn' href='{resetUrl}'>Reset Password</a>

        <p>If you didn’t request this, ignore this email.</p>

        <hr />

        <small>© {DateTime.UtcNow.Year} AskMe</small>
    </div>
</body>
</html>";
        }
    }
}
