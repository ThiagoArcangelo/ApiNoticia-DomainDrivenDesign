using System.ComponentModel.DataAnnotations.Schema;

namespace ApiDDD.Entities.Notifications;

public class Notifica
{
    public Notifica()
    {
        Notificacoes = new List<Notifica>();
    }

    [NotMapped]
    public string NomePropriedade { get; set; }

    [NotMapped]
    public string Mensagem { get; set; }

    [NotMapped]
    public List<Notifica> Notificacoes { get; set; }
     
    /// <summary>
    /// Valida a propriedade string
    /// </summary>
    /// <param name="valor"></param>
    /// <param name="nomePropriedade"></param>
    /// <returns></returns>
    public bool ValidarPropriedadeString(string valor, string nomePropriedade)
    {
        if (string.IsNullOrWhiteSpace(valor) || string.IsNullOrWhiteSpace(nomePropriedade))
        {
            Notificacoes.Add(new Notifica
            {
                Mensagem = "Campo obrigatório",
                NomePropriedade = nomePropriedade
            });

            return false;
        }

        return true;
    }

    /// <summary>
    /// Validar valores numéricos decimais
    /// </summary>
    /// <param name="valor"></param>
    /// <param name="nomePropriedade"></param>
    /// <returns></returns>
    public bool ValidarPropriedadeDecimal(decimal valor, string nomePropriedade)
    {
        if(valor < 1 || string.IsNullOrWhiteSpace(nomePropriedade))
        {
            Notificacoes.Add(new Notifica
            {
                Mensagem = "Valor deve ser maior que 0",
                NomePropriedade = nomePropriedade
            });

            return false;
        }

        return true;
    }
}