using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_Bibliotec_MVC.ViewModels;
using Projeto_MusicHUB_MVC_1.Data;
using Projeto_MusicHUB_MVC_1.Models;
using Projeto_MusicHUB_MVC_1.ViewModels;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuarioController : Controller
{
    private readonly AppDbContext _context;

    // Permite acessar as informações do ambiente da aplicação, como o caminho da pasta wwwroot
    private readonly IWebHostEnvironment _environment;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuarioController(
        AppDbContext context,
        IWebHostEnvironment environment,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _environment = environment;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public IActionResult Cadastrar()
    {
        return View(new CadastrarUsuarioViewModel());
    }


    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarUsuarioViewModel model)
    {
        // Verifica se o tipo selecionado é válido
        if (model.TipoUsuario != "Ouvinte" &&
            model.TipoUsuario != "Administrador")
        {
            ModelState.AddModelError("TipoUsuario", "Tipo de usuário inválido.");
            return View(model);
        }

        

        // A PARTIR DAQUI, O CADASTRO É DE USUÁRIO
        if (string.IsNullOrWhiteSpace(model.Email))
        {
            ModelState.AddModelError("Email", "Informe o e-mail.");
        }
        else if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute()
            .IsValid(model.Email))
        {
            ModelState.AddModelError("Email", "Informe um e-mail válido.");
        }
        else
        {
            bool emailExiste = await _context.Usuario
                .AnyAsync(u => u.Email == model.Email);

            if (emailExiste)
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
            }
        }

        if (string.IsNullOrWhiteSpace(model.Senha))
        {
            ModelState.AddModelError("Senha", "Informe a senha.");
        }
        else if (model.Senha.Length < 6)
        {
            ModelState.AddModelError(
                "Senha",
                "A senha deve possuir pelo menos 6 caracteres."
            );
        }

        // Valida campos específicos do ouvinte
        if (model.TipoUsuario == "Ouvinte")
        {
            if (!model.DataNascimento.HasValue)
            {
                ModelState.AddModelError(
                    "DataNascimento",
                    "Informe a data de nascimento."
                );
            }
            else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError(
                    "DataNascimento",
                    "Data de nascimento inválida."
                );
            }
        }

        // Valida campos específicos do administrador
        if (model.TipoUsuario == "Administrador")
        {
            if (string.IsNullOrWhiteSpace(model.NIF))
            {
                ModelState.AddModelError("NIF", "Informe o NIF.");
            }
            else
            {
                bool nifExiste = await _context.Administrador
                    .AnyAsync(a => a.Nif == model.NIF);

                if (nifExiste)
                {
                    ModelState.AddModelError(
                        "NIF",
                        "Este NIF já está cadastrado."
                    );
                }
            }
        }

        // Verifica a extensão da imagem
        if (model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            string[] extensoesPermitidas =
            {
            ".jpg", ".jpeg", ".png", ".webp"
        };

            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "Formato de imagem inválido.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Cria o usuário
        Usuario usuario = new Usuario
        {
            Nome = model.Nome,
            Email = model.Email,
            DataCadastro = DateTime.Now,
            Excluido = false
        };

<<<<<<< HEAD
        // gera o hash da senha
        usuario.SenhaHash = _passwordHasher.HashPassword(usuario, model.SenhaHash);
=======
        usuario.SenhaHash = _passwordHasher.HashPassword(
            usuario,
            model.Senha
        );
>>>>>>> develop

        // Salva a foto do usuário, se houver
        if (model.Foto != null)
        {
            var pasta = Path.Combine(
                _environment.WebRootPath,
                "imgs",
                "usuarios"
            );

            Directory.CreateDirectory(pasta);

            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
            var nomeArquivo = Guid.NewGuid().ToString() + extensao;
            var caminho = Path.Combine(pasta, nomeArquivo);

            using (var stream = new FileStream(caminho, FileMode.Create))
            {
                await model.Foto.CopyToAsync(stream);
            }

<<<<<<< HEAD
            // Define o caminho da foto no banco de dados
            usuario.ImagemUsuario = "/imgs/usuarios/" + nomeArquivo;

=======
            usuario.ImagemUsuario = "/imgs/usuarios/" + nomeArquivo;
>>>>>>> develop
        }

        _context.Usuario.Add(usuario);

<<<<<<< HEAD
// *******************************************************************************************************

        // Cria o registro específico do ouvinte
        if(model.TipoUsuario == "Ouvinte")
=======
        // Cria o registro específico do ouvinte
        if (model.TipoUsuario == "Ouvinte")
>>>>>>> develop
        {
            Ouvinte ouvinte = new Ouvinte
            {
                IdUsuarioNavigation = usuario,
                Celular = model.Celular,
                DataNascimento = model.DataNascimento!.Value
            };

            _context.Ouvinte.Add(ouvinte);
        }

<<<<<<< HEAD

        if(model.TipoUsuario == "Administrador")
        {
            Administrador administrador = new Administrador
            {
                IdAdministradorNavigation = usuario,
=======
        // Cria o registro específico do administrador
        if (model.TipoUsuario == "Administrador")
        {
            Administrador administrador = new Administrador
            {
                IdUsuarioNavigation = usuario,
>>>>>>> develop
                Nif = model.NIF!
            };

            _context.Administrador.Add(administrador);
        }

<<<<<<< HEAD
 // *******************************************************************************************************

        // Salva o usuário e seu respectivo perfil (adm ou aluno)
=======
>>>>>>> develop
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário cadastrado com sucesso!";

        return RedirectToAction("Index");
    }


    [HttpGet]
    public async Task<IActionResult> Index(string? busca, string? tipoUsuario, bool? excluido)
    {
        var consulta = _context.Usuario
            .Include(u => u.Ouvinte)
            .Include(u => u.Administrador)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            consulta = consulta.Where(u =>
                u.Nome.Contains(busca) ||
                u.Email.Contains(busca) ||
<<<<<<< HEAD
                (u.Ouvinte != null && 
                    u.Ouvinte.Celular.Contains(busca)) 
=======
                (u.Ouvinte != null && u.Ouvinte.Celular != null && u.Ouvinte.Celular.Contains(busca)) ||
                (u.Administrador != null && u.Administrador.Nif.Contains(busca))
>>>>>>> develop
            );
        }

        // Filtra pelo tipo de usuário
        if (tipoUsuario == "Ouvinte")
        {
            consulta = consulta.Where(u => u.Ouvinte != null);
        }
        else if (tipoUsuario == "Administrador")
        {
            consulta = consulta.Where(u => u.Administrador != null);
        }

        // Filtra pelo status do usuário
        if (excluido.HasValue)
        {
            consulta = consulta.Where(u => u.Excluido == excluido.Value);
        }

        ViewBag.Busca = busca;
        ViewBag.TipoUsuario = tipoUsuario;
        ViewBag.Excluido = excluido;

        var usuarios = await consulta
            .OrderBy(u => u.Nome)
            .ToListAsync();

        return View(usuarios);
    }

    [HttpPost]
    public async Task<IActionResult> Excluir(int id)
    {
        var idUsuarioLogado = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (idUsuarioLogado == id.ToString())
        {
            TempData["Erro"] = "Você não pode excluir sua própria conta.";
            return RedirectToAction("Index");
        }

        var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound();
        }

        usuario.Excluido = true;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário excluído com sucesso!";

        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var usuario = await _context.Usuario
            .Include(u => u.Ouvinte)
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound();
        }

<<<<<<< HEAD

        var model = new EditarUsuarioViewModel 
=======
        var model = new EditarUsuarioViewModel
>>>>>>> develop
        {
            IdUsuario = usuario.IdUsuario,
            Nome = usuario.Nome,
            Email = usuario.Email,
<<<<<<< HEAD
            CaminhoFoto = usuario.ImagemUsuario,
=======
            ImagemUsuario = usuario.ImagemUsuario,
>>>>>>> develop

            TipoUsuario = usuario.Administrador != null
                ? "Administrador"
                : "Ouvinte",

            Celular = usuario.Ouvinte?.Celular,
            DataNascimento = usuario.Ouvinte?.DataNascimento,
            NIF = usuario.Administrador?.Nif
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(EditarUsuarioViewModel model)
    {
        var usuario = await _context.Usuario
            .Include(u => u.Ouvinte)
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == model.IdUsuario);

        if (usuario == null)
        {
            return NotFound();
        }

        model.TipoUsuario = usuario.Administrador != null
            ? "Administrador"
            : "Ouvinte";

<<<<<<< HEAD
        // Mantem o caminho da foto atual // *******************************************************************
        model.CaminhoFoto = usuario.ImagemUsuario;
=======
        // Mantém o caminho da foto atual
        model.ImagemUsuario = usuario.ImagemUsuario;
>>>>>>> develop

        bool emailExiste = await _context.Usuario
            .AnyAsync(a =>
                a.Email == model.Email &&
                a.IdUsuario != model.IdUsuario);

        if (emailExiste)
        {
            ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
        }

        if (usuario.Ouvinte != null)
        {
            if (!model.DataNascimento.HasValue)
            {
                ModelState.AddModelError("DataNascimento", "Informe a data de nascimento.");
            }
            else if (model.DataNascimento.Value >= DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError("DataNascimento", "Data de nascimento inválida.");
            }
        }

        if (usuario.Administrador != null)
        {
            if (string.IsNullOrWhiteSpace(model.NIF))
            {
                ModelState.AddModelError("NIF", "Informe o NIF.");
            }
            else
            {
                bool nifExiste = await _context.Administrador
                    .AnyAsync(a =>
                        a.Nif == model.NIF &&
<<<<<<< HEAD
                        a.IdAdministrador != model.IdUsuario);
=======
                        a.IdUsuario != model.IdUsuario);
>>>>>>> develop

                if (nifExiste)
                {
                    ModelState.AddModelError("NIF", "Este NIF já está cadastrado.");
                }
            }
        }

<<<<<<< HEAD
        if(model.Foto != null)
=======
        if (model.Foto != null)
>>>>>>> develop
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "Formato de imagem inválido.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Atualiza os dados do usuário
        usuario.Nome = model.Nome;
        usuario.Email = model.Email;

        if (!string.IsNullOrWhiteSpace(model.SenhaHash))
        {
<<<<<<< HEAD
            usuario.SenhaHash = _passwordHasher.HashPassword(usuario, model.SenhaHash);
=======
            usuario.SenhaHash = _passwordHasher.HashPassword(usuario, model.Senha);
>>>>>>> develop
        }

        if (usuario.Ouvinte != null)
        {
            usuario.Ouvinte.Celular = model.Celular;
            usuario.Ouvinte.DataNascimento = model.DataNascimento!.Value;
        }

        if (usuario.Administrador != null)
        {
            usuario.Administrador.Nif = model.NIF!;
        }

<<<<<<< HEAD
        if(model.Foto != null)
=======
        if (model.Foto != null)
>>>>>>> develop
        {
            var pasta = Path.Combine(_environment.WebRootPath, "imgs", "usuarios");

            Directory.CreateDirectory(pasta);

            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
            var nomeArquivo = Guid.NewGuid().ToString() + extensao;
            var caminho = Path.Combine(pasta, nomeArquivo);

            using (var stream = new FileStream(caminho, FileMode.Create))
            {
                await model.Foto.CopyToAsync(stream);
            }

            usuario.ImagemUsuario = "/imgs/usuarios/" + nomeArquivo;
<<<<<<< HEAD

=======
>>>>>>> develop
        }

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Usuário atualizado com sucesso.";

        return RedirectToAction("Index");
    }
}