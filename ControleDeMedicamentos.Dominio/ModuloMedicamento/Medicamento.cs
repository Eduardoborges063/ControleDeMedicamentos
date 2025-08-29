using ControleDeMedicamentos.Dominio.Compartilhado;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace ControleDeMedicamentos.Dominio.ModuloPaciente;

public class Medicamento : EntidadeBase<Medicamento>
{
    public string Nome { get; set; }
    public string Fornecedor { get; set; }
    public string Descricao { get; set; }
    public string QEstoque { get; set; }

    protected Medicamento() { }

    public Medicamento(string nome, string fornecedor, string Qestoque, string descricao) : this()
    {
        Id = Guid.NewGuid();
        Nome = nome;
        QEstoque = Qestoque;
        Fornecedor = fornecedor;
        Descricao = descricao;
    }

    public override void AtualizarRegistro(Medicamento registroEditado)
    {
        Nome = registroEditado.Nome;
        Fornecedor = registroEditado.Fornecedor;
        Descricao = registroEditado.Descricao;
        QEstoque = registroEditado.QEstoque;
    }

    public override string Validar()
    {
        string erros = "";

        if (string.IsNullOrWhiteSpace(Nome))
            erros += "O campo 'Nome' é obrigatório.\n";

        else if (Nome.Length < 2 || Nome.Length > 100)
            erros += "O campo 'Nome' deve conter entre 2 e 100 caracteres.\n";

        if (string.IsNullOrWhiteSpace(Descricao))
            erros += "O campo 'Nome' é obrigatório.\n";

        else if (Descricao.Length < 2 || Descricao.Length > 100)
            erros += "O campo 'Descrição' deve conter entre 2 e 100 caracteres.\n";

        if (string.IsNullOrWhiteSpace(QEstoque))
            erros += "O campo 'Estoque' é obrigatório.\n";

        if (string.IsNullOrWhiteSpace(Fornecedor))
            erros += "O campo 'Fornecedor' é obrigatório.\n";

        return erros;
    }
}
