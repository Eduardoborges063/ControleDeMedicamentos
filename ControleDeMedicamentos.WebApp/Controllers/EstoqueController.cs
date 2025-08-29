using ControleDeMedicamentos.Dominio.ModuloEstoque;
using ControleDeMedicamentos.Dominio.ModuloPaciente;
using ControleDeMedicamentos.Infraestrutura.Arquivos.ModuloFuncionario;
using ControleDeMedicamentos.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ControleDeMedicamentos.WebApp.Controllers
{
    public class EstoqueController : Controller
    {
        private readonly RepositorioEstoqueEmArquivo repositorioEstoque;

        // Inversão de controle
        public EstoqueController(RepositorioEstoqueEmArquivo repositorioEstoque)
        {
            this.repositorioEstoque = repositorioEstoque;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var estoque = repositorioEstoque.SelecionarRegistros();

            var visualizarVm = new VisualizarEstoqueViewModel(estoque);

            return View(visualizarVm);
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            var cadastrarVm = new CadastrarEstoqueViewModel();

            return View(cadastrarVm);
        }

        [HttpPost]
        public IActionResult Cadastrar(CadastrarEstoqueViewModel cadastrarVm)
        {
            if (!ModelState.IsValid)
                return View(cadastrarVm);

            var entidade = new Estoque(
                cadastrarVm.Data,
                cadastrarVm.Funcionario,
                cadastrarVm.Medicamento,
                cadastrarVm.Quantidade
            );

            repositorioEstoque.CadastrarRegistro(entidade);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Editar(Guid id)
        {
            var registro = repositorioEstoque.SelecionarRegistroPorId(id);

            var editarVm = new EditarEstoqueViewModel(
                registro.Data,
                registro.Funcionario,
                registro.Medicamento,
                registro.Quantidade
            );

            return View(editarVm);
        }

        [HttpPost]
        public IActionResult Editar(EditarEstoqueViewModel editarVm)
        {
            if (!ModelState.IsValid)
                return View(editarVm);

            var EstoqueEditado = new Estoque(
                editarVm.Data,
                editarVm.Funcionario,
                editarVm.Medicamento,
                editarVm.Quantidade
            );

            repositorioEstoque.EditarRegistro(editarVm.Id, EstoqueEditado);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Excluir(Guid id)
        {
            var registro = repositorioEstoque.SelecionarRegistroPorId(id);

            var excluirVm = new ExcluirEstoqueViewModel(
                registro.Id,
                registro.Medicamento
            );

            return View(excluirVm);
        }

        [HttpPost]
        public IActionResult Excluir(ExcluirEstoqueViewModel excluirVm)
        {
            repositorioEstoque.ExcluirRegistro(excluirVm.Id);

            return RedirectToAction(nameof(Index));
        }
    }

}
