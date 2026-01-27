using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ApiDDD.API.Token;

public class JwtSecurityKey
{
    public static SymmetricSecurityKey Create(string secret)
    {
        return new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secret));
    }
}
