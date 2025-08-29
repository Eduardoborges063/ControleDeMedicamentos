using ControleDeMedicamentos.Dominio.Compartilhado;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace ControleDeMedicamentos.Dominio.ModuloPaciente;

public class Fornecedor : EntidadeBase<Fornecedor>
{
    public string Nome { get; set; }
    public string CNPJ { get; set; }
    public string Telefone { get; set; }

    protected Fornecedor() { }

    public Fornecedor(string nome,string cnpj, string telefone) : this()
    {
        Id = Guid.NewGuid();

        Nome = nome;

        CNPJ = cnpj;

        Telefone = telefone;
    }

    public override void AtualizarRegistro(Fornecedor registroEditado)
    {
        Nome = registroEditado.Nome;
        CNPJ = registroEditado.CNPJ;
        Telefone = registroEditado.Telefone;
    }

    public override string Validar()
    {
        string erros = "";

        if (string.IsNullOrWhiteSpace(Nome))
            erros += "O campo 'Nome' é obrigatório.\n";

        else if (Nome.Length < 2 || Nome.Length > 100)
            erros += "O campo 'Nome' deve conter entre 2 e 100 caracteres.\n";

        else if (!Regex.IsMatch(Telefone, @"^\(?\d{2}\)?\s?(9\d{4}|\d{4})-?\d{4}$"))
            erros += "O campo 'Telefone' deve seguir o padrão (DDD) 0000-0000 ou (DDD) 00000-0000.\n";

        if (string.IsNullOrWhiteSpace(CNPJ))
            erros += "O campo 'CPF' é obrigatório.\n";

        else if (!Regex.IsMatch(CNPJ, @"^\d{3}\.\d{3}\.\d{3}-\d{2}$"))
            erros += "O campo 'CNPJ' deve seguir o formato 000.000.000-00.\n";

        return erros;
    }
}
