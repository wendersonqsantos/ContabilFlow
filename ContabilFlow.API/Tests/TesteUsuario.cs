
using System;
using ContabilFlow.API.Domain.Administracao;

namespace ContabilFlow.API.Tests
{
    public class TesteUsuario
    {
        public static void Executar()
        {
            TestarCriacao();
            TestarAtivacao();
            TestarBloqueio();
            TestarDesbloqueio();
            TestarInativacao();
            TestarAtivacaoDuplicada();
            TestarBloqueioUsuarioPendente();
            TestarDesbloqueioInvalido();
            TestarInativacaoDuplicada();
            TestarAtualizacaoUsuarioInativo();
            TestarAcessoUsuarioPendente();
            TestarAcessoUsuarioAtivo();
        }

        private static void TestarCriacao()
        {
            Console.WriteLine("\n--- TESTE CRIACAO USUARIO ---");

            var escritorio = new EscritorioContabil(
                "Escritorio Contabil Exemplo LTDA",
                "Contabil Exemplo",
                "12.ABC.345/01DE-35",
                "contato@email.com",
                "31999999999"
            );

            escritorio.Ativar();

            var usuario = new Usuario(
                escritorio,
                "Joao da Silva",
                "joao@email.com",
                "31988887777"
            );

            Console.WriteLine($"Nome: {usuario.Nome}");
            Console.WriteLine($"Email: {usuario.Email}");
            Console.WriteLine($"Status: {usuario.Status}");

            Console.WriteLine(
                $"Escritorio: {usuario.EscritorioContabil.RazaoSocial}"
            );

            Console.WriteLine(
                $"Relacionamento correto: " +
                $"{ReferenceEquals(usuario.EscritorioContabil, escritorio)}"
            );

            Console.WriteLine(
                $"Resultado: {usuario.Status == StatusUsuario.Pendente}"
            );
        }

        private static Usuario CriarUsuario()
        {
            var escritorio = new EscritorioContabil(
                "Escritorio Contabil Exemplo LTDA",
                "Contabil Exemplo",
                "12.ABC.345/01DE-35",
                "contato@email.com",
                "31999999999"
            );

            escritorio.Ativar();

            return new Usuario(
                escritorio,
                "Joao da Silva",
                "joao@email.com",
                "31988887777"
            );
        }

        private static void TestarAtivacao()
        {
            Console.WriteLine("\n--- TESTE ATIVACAO ---");

            var usuario = CriarUsuario();

            usuario.Ativar();

            Console.WriteLine($"Status: {usuario.Status}");
            Console.WriteLine(
                $"Resultado: {usuario.Status == StatusUsuario.Ativo}"
            );
        }

        private static void TestarBloqueio()
        {
            Console.WriteLine("\n--- TESTE BLOQUEIO ---");

            var usuario = CriarUsuario();

            usuario.Ativar();
            usuario.Bloquear();

            Console.WriteLine($"Status: {usuario.Status}");
            Console.WriteLine(
                $"Resultado: {usuario.Status == StatusUsuario.Bloqueado}"
            );
        }

        private static void TestarDesbloqueio()
        {
            Console.WriteLine("\n--- TESTE DESBLOQUEIO ---");

            var usuario = CriarUsuario();

            usuario.Ativar();
            usuario.Bloquear();
            usuario.Desbloquear();

            Console.WriteLine($"Status: {usuario.Status}");
            Console.WriteLine(
                $"Resultado: {usuario.Status == StatusUsuario.Ativo}"
            );
        }

        private static void TestarInativacao()
        {
            Console.WriteLine("\n--- TESTE INATIVACAO ---");

            var usuario = CriarUsuario();

            usuario.Ativar();
            usuario.Inativar();

            Console.WriteLine($"Status: {usuario.Status}");
            Console.WriteLine(
                $"Resultado: {usuario.Status == StatusUsuario.Inativo}"
            );
        }

        private static void TestarAtivacaoDuplicada()
        {
            Console.WriteLine("\n--- TESTE ATIVACAO DUPLICADA ---");

            var usuario = CriarUsuario();
            usuario.Ativar();

            try
            {
                usuario.Ativar();
                Console.WriteLine("Resultado: FALHOU");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Resultado: TRUE");
            }
        }

        private static void TestarBloqueioUsuarioPendente()
        {
            Console.WriteLine("\n--- TESTE BLOQUEIO USUARIO PENDENTE ---");

            var usuario = CriarUsuario();

            try
            {
                usuario.Bloquear();
                Console.WriteLine("Resultado: FALHOU");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Resultado: TRUE");
            }
        }

        private static void TestarDesbloqueioInvalido()
        {
            Console.WriteLine("\n--- TESTE DESBLOQUEIO INVALIDO ---");

            var usuario = CriarUsuario();

            try
            {
                usuario.Desbloquear();
                Console.WriteLine("Resultado: FALHOU");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Resultado: TRUE");
            }
        }

        private static void TestarInativacaoDuplicada()
        {
            Console.WriteLine("\n--- TESTE INATIVACAO DUPLICADA ---");

            var usuario = CriarUsuario();
            usuario.Inativar();

            try
            {
                usuario.Inativar();
                Console.WriteLine("Resultado: FALHOU");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Resultado: TRUE");
            }
        }
        private static void TestarAtualizacaoUsuarioInativo()
        {
            Console.WriteLine("\n--- TESTE ATUALIZACAO USUARIO INATIVO ---");

            var usuario = CriarUsuario();
            usuario.Inativar();

            try
            {
                usuario.AtualizarDados(
                    "Novo Nome",
                    "novo@email.com",
                    "31977776666"
                );

                Console.WriteLine("Resultado: FALHOU");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Resultado: TRUE");
            }
        }
        private static void TestarAcessoUsuarioPendente()
        {
            Console.WriteLine("\n--- TESTE ACESSO USUARIO PENDENTE ---");

            var usuario = CriarUsuario();

            try
            {
                usuario.RegistrarAcesso();

                Console.WriteLine("Resultado: FALHOU");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Resultado: TRUE");
            }
        }
        private static void TestarAcessoUsuarioAtivo()
        {
            Console.WriteLine("\n--- TESTE ACESSO USUARIO ATIVO ---");

            var usuario = CriarUsuario();
            usuario.Ativar();

            usuario.RegistrarAcesso();

            Console.WriteLine(
                $"Último acesso registrado: {usuario.UltimoAcesso}"
            );

            Console.WriteLine(
                $"Resultado: {usuario.UltimoAcesso.HasValue}"
            );
        }
    }
}
