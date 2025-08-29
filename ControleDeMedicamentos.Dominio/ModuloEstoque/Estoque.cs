using ControleDeMedicamentos.Dominio.Compartilhado;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace ControleDeMedicamentos.Dominio.ModuloEstoque;

public class Estoque : EntidadeBase<Estoque>
{
    public string Data { get; set; }
    public string Funcionario { get; set; }
    public string Medicamento { get; set; }
    public string Quantidade { get; set; }

    protected Estoque() { }

    public Estoque(string data, string funcionario, string medicamento, string quantidade) : this()
    {
        Id = Guid.NewGuid();

        Data = data;
        Funcionario = funcionario;
        Medicamento = medicamento;
        Quantidade = quantidade;
    }

    public override void AtualizarRegistro(Estoque registroEditado)
    {
        Data = registroEditado.Data;
        Funcionario = registroEditado.Funcionario;
        Medicamento = registroEditado.Medicamento;
        Quantidade = registroEditado.Quantidade;
    }

    public override string Validar()
    {
        string erros = "";

        if (string.IsNullOrWhiteSpace(Data))
            erros += "O campo 'Data' é obrigatório.\n";

        else if (string.IsNullOrEmpty(Funcionario))
            erros += "O campo 'Funcionario' deve estar cadastrado .\n";

        if (string.IsNullOrWhiteSpace(Medicamento))
            erros += "O campo 'Medicamento' é obrigatório.\n";

        else if (string.IsNullOrWhiteSpace(Medicamento))
            erros += "O campo 'Medicamento' deve estar cadastrado\n";

        else if (string.IsNullOrWhiteSpace(Quantidade))
            erros += "O campo 'Quantidade' deve conter pelomenos 1 intem cadastrado\n";

        return erros;
    }
}
