using ControleDeMedicamentos.Dominio.ModuloEstoque;
using ControleDeMedicamentos.Dominio.ModuloPaciente;
using ControleDeMedicamentos.Infraestrutura.Arquivos.Compartilhado;

namespace ControleDeMedicamentos.Infraestrutura.Arquivos.ModuloFuncionario;

public class RepositorioEstoqueEmArquivo : RepositorioBaseEmArquivo<Estoque>
{
    public RepositorioEstoqueEmArquivo(ContextoDados contextoDados) : base(contextoDados) { }

    protected override List<Estoque> ObterRegistros()
    {
        return contextoDados.Estoque;
    }
}
