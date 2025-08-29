using ControleDeMedicamentos.WebApp.Models;
using Microsoft.AspNetCore.Mvc;
using ControleDeMedicamentos.Dominio.ModuloPaciente;
using ControleDeMedicamentos.Infraestrutura.Arquivos.ModuloPaciente;

namespace ControleDeMedicamentos.WebApp.Controllers
{
    public class PacienteController : Controller
    {
        private readonly RepositorioPacienteEmArquivo repositorioPaciente;

        // Inversão de controle
        public PacienteController(RepositorioPacienteEmArquivo repositorioPaciente)
        {
            this.repositorioPaciente = repositorioPaciente;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var pacientes = repositorioPaciente.SelecionarRegistros();

            var visualizarVm = new VisualizarPacienteViewModel(pacientes);

            return View(visualizarVm);
        }

        [HttpGet]
        public IActionResult Cadastrar()
        {
            var cadastrarVm = new CadastrarPacienteViewModel();

            return View(cadastrarVm);
        }

        [HttpPost]
        public IActionResult Cadastrar(CadastrarPacienteViewModel cadastrarVm)
        {
            if (!ModelState.IsValid)
                return View(cadastrarVm);

            var entidade = new Paciente(
                cadastrarVm.Nome,
                cadastrarVm.Telefone,
                cadastrarVm.Cpf,
                cadastrarVm.Cartao
            );

            repositorioPaciente.CadastrarRegistro(entidade);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Editar(Guid id)
        {
            var registro = repositorioPaciente.SelecionarRegistroPorId(id);

            var editarVm = new EditarPacienteViewModel(
                registro.Id,
                registro.Nome,
                registro.Telefone,
                registro.Cpf,
                registro.Cartao
            );

            return View(editarVm);
        }

        [HttpPost]
        public IActionResult Editar(EditarPacienteViewModel editarVm)
        {
            if (!ModelState.IsValid)
                return View(editarVm);

            var PacienteEditado = new Paciente(
                editarVm.Nome,
                editarVm.Telefone,
                editarVm.Cpf,
                editarVm.Cartao

            );

            repositorioPaciente.EditarRegistro(editarVm.Id, PacienteEditado);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Excluir(Guid id)
        {
            var registro = repositorioPaciente.SelecionarRegistroPorId(id);

            var excluirVm = new ExcluirPacienteViewModel(
                registro.Id,
                registro.Nome
            );

            return View(excluirVm);
        }

        [HttpPost]
        public IActionResult Excluir(ExcluirPacienteViewModel excluirVm)
        {
            repositorioPaciente.ExcluirRegistro(excluirVm.Id);

            return RedirectToAction(nameof(Index));
        }
    }

}
