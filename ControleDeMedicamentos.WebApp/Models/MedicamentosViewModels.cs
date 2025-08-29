using ControleDeMedicamentos.Dominio.ModuloPaciente;
using ControleDeMedicamentos.WebApp.Controllers;
using System.ComponentModel.DataAnnotations;
using Medicamento = ControleDeMedicamentos.Dominio.ModuloPaciente.Medicamento;

namespace ControleDeMedicamentos.WebApp.Models;

public class CadastrarMedicamentoViewModel
{
    [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O campo 'Nome' deve conter entre 3 e 100 caracteres.")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O campo 'DEscrição' deve conter entre 3 e 100 caracteres.")]
    public string Descricao { get; set; }

    [Required(ErrorMessage = "O campo 'Quantidade em estoque' é obrigatório(número positivo).")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O campo 'Quantidade em estoque' deve conter (número positivo) caracteres.")]
    public string QEstoque { get; set; }

    [Required(ErrorMessage = "O campo 'Fornecedor' é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O campo 'Fornecedor' deve conter pelo menos um Fornecedor caracteres.")]
    public string Fornecedor { get; set; }


    public CadastrarMedicamentoViewModel() { }

    public CadastrarMedicamentoViewModel(string nome, string descricao, string Qestoque, string fornecedor) : this()
    {
        Nome = nome;
        Descricao = descricao;
        QEstoque = Qestoque;
        Fornecedor = fornecedor;
    }
}

public class EditarMedicamentoViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "O campo 'Nome' é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O campo 'Nome' deve conter entre 3 e 100 caracteres.")]
    public string Nome { get; set; }

    [Required(ErrorMessage = "O campo 'Descrição' é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O campo 'DEscrição' deve conter entre 3 e 100 caracteres.")]
    public string Descricao { get; set; }

    [Required(ErrorMessage = "O campo 'Quantidade em estoque' é obrigatório(número positivo).")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O campo 'Quantidade em estoque' deve conter (número positivo) caracteres.")]
    public string QEstoque { get; set; }

    [Required(ErrorMessage = "O campo 'Fornecedor' é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O campo 'Fornecedor' deve conter pelo menos um Fornecedor caracteres.")]
    public string Fornecedor { get; set; }


    public EditarMedicamentoViewModel() { }
    public EditarMedicamentoViewModel(string nome, string descricao, string fornecedor, string qEstoque)
    {
        Nome = nome;
        Descricao = descricao;
        Fornecedor = fornecedor;
        QEstoque = qEstoque;
    }
}

public class ExcluirMedicamentoViewModel
{
    public Guid Id { get; set; }
    public string Nome { get; set; }

    public ExcluirMedicamentoViewModel() { }

    public ExcluirMedicamentoViewModel(Guid id, string nome) : this()
    {
        Id = id;
        Nome = nome;
    }
}

public class VisualizarMedicamentoViewModel
{
    public List<DetalhesMedicamentoViewModel> Registros { get; }

    public VisualizarMedicamentoViewModel(List<Medicamento> medicamentos)
    {
        Registros = [];

        foreach (var f in medicamentos)
        {
            var detalhesVM = new DetalhesMedicamentoViewModel(
                f.Id,
                f.Nome,
                f.Descricao,
                f.QEstoque,
                f.Fornecedor
            );

            Registros.Add(detalhesVM);
        }
    }
}

public class DetalhesMedicamentoViewModel
{
    public Guid Id { get; set; }
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public string QEstoque { get; set; }

    public string Fornecedor { get; set; }

    public DetalhesMedicamentoViewModel(Guid id, string nome, string descricao, string Qestoque, string fornecedor)
    {
        Id = id;
        Nome = nome;
        Descricao = descricao;
        QEstoque = Qestoque;
        Fornecedor = fornecedor;
    }
}