using System.Security.Principal;

namespace ApiDDD.API.Models;

public class Login
{
    public string email { get; set; }
    public string senha { get; set; }
    public int idade { get; set; }
    public string celular { get; set; }
}
