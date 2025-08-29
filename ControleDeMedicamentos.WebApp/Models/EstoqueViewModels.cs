using ControleDeMedicamentos.Dominio.ModuloEstoque;
using ControleDeMedicamentos.Dominio.ModuloPaciente;
using System.ComponentModel.DataAnnotations;


namespace ControleDeMedicamentos.WebApp.Models;

public class CadastrarEstoqueViewModel
{
    [Required(ErrorMessage = "O campo 'Data' é obrigatório.")]
    public string Data { get; set; }

    [Required(ErrorMessage = "O campo 'Funcionario' deve estar cadastrado.")]
    public string Funcionario { get; set; }

    [Required(ErrorMessage = "O campo 'Medicamento' é obrigatório.")]
    public string Medicamento { get; set; }

    [Required(ErrorMessage = "O campo 'Quantidade' deve conter pelomenos 1 intem cadastrado")]
    public string Quantidade { get; set; }

    public CadastrarEstoqueViewModel() { }

    public CadastrarEstoqueViewModel(string data, string funcionario, string medicamneto, string quantidade) : this()
    {
        Data = data;
        Funcionario = funcionario;
        Medicamento = medicamneto;
        Quantidade = quantidade;
    }
}

public class EditarEstoqueViewModel
{
    public Guid Id { get; set; }
    [Required(ErrorMessage = "O campo 'Data' é obrigatório.")]
    public string Data { get; set; }

    [Required(ErrorMessage = "O campo 'Funcionario' deve estar cadastrado.")]
    public string Funcionario { get; set; }

    [Required(ErrorMessage = "O campo 'Medicamento' é obrigatório.")]
    public string Medicamento { get; set; }

    [Required(ErrorMessage = "O campo 'Quantidade' deve conter pelomenos 1 intem cadastrado")]
    public string Quantidade { get; set; }


    public EditarEstoqueViewModel() { }
    public EditarEstoqueViewModel(string data, string funcionario, string medicamento, string quantidade)
    {
        Data = data;
        Funcionario = funcionario;
        Medicamento = medicamento;
        Quantidade = quantidade;
    }
}

public class ExcluirEstoqueViewModel
{
    public Guid Id { get; set; }
    public string Medicamento { get; set; }
    public ExcluirEstoqueViewModel() { }

    public ExcluirEstoqueViewModel(Guid id, string medicamneto) : this()
    {
        Id = id;
        Medicamento = medicamneto;
    }
}

public class VisualizarEstoqueViewModel
{
    public List<DetalhesEstoqueViewModel> Registros { get; }

    public VisualizarEstoqueViewModel(List<Estoque> estoque)
    {
        Registros = [];

        foreach (var f in estoque)
        {
            var detalhesVM = new DetalhesEstoqueViewModel(
                f.Id,
                f.Data,
                f.Funcionario,
                f.Medicamento,
                f.Quantidade
            );

            Registros.Add(detalhesVM);
        }
    }
}
public class DetalhesEstoqueViewModel
{
    public Guid Id { get; set; }
    public string Data { get; set; }
    public string Funcionario { get; set; }
    public string Medicamento { get; set; }
    public string Quantidade { get; set; }

    public DetalhesEstoqueViewModel(Guid id, string data, string funcionario, string medicamento, string quantidade)
    {
        Id = id;
        Data = data;
        Funcionario = funcionario;
        Medicamento = medicamento;
        Quantidade = quantidade;
    }
}