using ControleDeMedicamentos.Dominio.ModuloPaciente;
using ControleDeMedicamentos.Infraestrutura.Arquivos.ModuloFuncionario;
using ControleDeMedicamentos.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace ControleDeMedicamentos.WebApp.Controllers
{
    public class MedicamentoController : Controller
    {
        private readonly RepositorioMedicamentoEmArquivo repositorioMedicamento;

        // Inversão de controle
        public MedicamentoController(RepositorioMedicamentoEmArquivo repositorioMedicamento)
        {
            this.repositorioMedicamento = repositorioMedicamento;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var medicamentos = repositorioMedicamento.SelecionarRegistros();

            var visualizarVm = new VisualizarMedicamentoViewModel(medicamentos);

            return View(visualizarVm);
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            var cadastrarVm = new CadastrarMedicamentoViewModel();

            return View(cadastrarVm);
        }

        [HttpPost]
        public IActionResult Cadastrar(CadastrarMedicamentoViewModel cadastrarVm)
        {
            if (!ModelState.IsValid)
                return View(cadastrarVm);

            var entidade = new Medicamento(
                cadastrarVm.Nome,
                cadastrarVm.Descricao,
                cadastrarVm.Fornecedor,
                cadastrarVm.QEstoque
            );

            repositorioMedicamento.CadastrarRegistro(entidade);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Editar(Guid id)
        {
            var registro = repositorioMedicamento.SelecionarRegistroPorId(id);

            var editarVm = new EditarMedicamentoViewModel(
                registro.Nome,
                registro.Descricao,
                registro.Fornecedor,
                registro.QEstoque
            );

            return View(editarVm);
        }

        [HttpPost]
        public IActionResult Editar(EditarMedicamentoViewModel editarVm)
        {
            if (!ModelState.IsValid)
                return View(editarVm);

            var medicamentoEditado = new Medicamento(
                editarVm.Nome,
                editarVm.Descricao,
                editarVm.Fornecedor,
                editarVm.QEstoque
            );

            repositorioMedicamento.EditarRegistro(editarVm.Id, medicamentoEditado);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Excluir(Guid id)
        {
            var registro = repositorioMedicamento.SelecionarRegistroPorId(id);

            var excluirVm = new ExcluirMedicamentoViewModel(
                registro.Id,
                registro.Nome
            );

            return View(excluirVm);
        }

        [HttpPost]
        public IActionResult Excluir(ExcluirMedicamentoViewModel excluirVm)
        {
            repositorioMedicamento.ExcluirRegistro(excluirVm.Id);

            return RedirectToAction(nameof(Index));
        }
    }

}
