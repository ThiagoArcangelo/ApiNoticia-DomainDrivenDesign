using ApiDDD.Entities.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiDDD.Entities.Entities;
public class ApplicationUser : IdentityUser
{
    [Column("USR_IDADE")]
    public int Idade { get; set; }
    [Column("USR_CLULAR")]
    public string Celular { get; set; }
    [Column("USR_TIPO")]
    public TipoUsuario? MyProperty { get; set; }
}
