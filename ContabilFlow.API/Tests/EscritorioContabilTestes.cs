
using System;
using ContabilFlow.API.Domain.Administracao;

namespace ContabilFlow.API.Tests
{
    public class TesteEscritorioContabil
    {
        // Executa todos os testes relacionados à classe EscritorioContabil
        public static void Executar()
        {
            TestarCriacao();
            TestarCNPJInvalido();
            TestarAtivacao();
            TestarSuspensao();
            TestarReativacao();
            TestarEncerramento();
            TestarAtivacaoInvalida();
            TestarReativacaoInvalida();
            TestarAtualizacaoCadastral();
            TestarAlteracaoAposEncerramento();
            TestarAtualizacaoInvalida();
            TestarEncerramentoPendente();
            TestarEncerramentoSuspenso();
            TestarEncerramentoDuplicado();
        }
        // Cria um escritório contábil de exemplo para os testes
        private static EscritorioContabil CriarEscritorio()
        {
            return new EscritorioContabil(
                "Escritorio Contabil Exemplo LTDA",
                "Contabil Exemplo",
                "12.ABC.345/01DE-35",
                "contato@email.com",
                "31999999999"
            );
        }
        // Testes individuais
        private static void TestarCriacao()
        {
            Console.WriteLine("\n--- TESTE CRIACAO ---");

            var escritorio = CriarEscritorio();

            Console.WriteLine($"Razao social: {escritorio.RazaoSocial}");
            Console.WriteLine($"CNPJ: {escritorio.CNPJ}");
            Console.WriteLine($"Status: {escritorio.Status}");

            Console.WriteLine(
                $"Resultado: {escritorio.Status == StatusEscritorio.Pendente}"
            );
        }
        // Testa a criação de um escritório contábil com CNPJ inválido
        private static void TestarCNPJInvalido()
        {
            Console.WriteLine("\n--- TESTE CNPJ INVALIDO ---");

            try
            {
                var escritorio = new EscritorioContabil(
                    "Empresa Teste",
                    "Teste",
                    "12345678901234",
                    "teste@email.com",
                    "31999999999"
                );

                Console.WriteLine("FALHA: CNPJ inválido foi aceito.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"CNPJ rejeitado: {ex.Message}");
                Console.WriteLine("Resultado: PASSOU");
            }
        }
        // Testa a criação de um escritório contábil com CNPJ inválido
        private static void TestarAtivacao()
        {
            Console.WriteLine("\n--- TESTE ATIVACAO ---");

            var escritorio = CriarEscritorio();

            escritorio.Ativar();

            Console.WriteLine($"Status: {escritorio.Status}");
            Console.WriteLine(
                $"Resultado: {escritorio.Status == StatusEscritorio.Ativo}"
            );
        }
        // Testa a criação de um escritório contábil com CNPJ inválido
        private static void TestarSuspensao()
        {
            Console.WriteLine("\n--- TESTE SUSPENSAO ---");

            var escritorio = CriarEscritorio();

            escritorio.Ativar();
            escritorio.Suspender();

            Console.WriteLine($"Status: {escritorio.Status}");
            Console.WriteLine(
                $"Resultado: {escritorio.Status == StatusEscritorio.Suspenso}"
            );
        }
        // Testa a criação de um escritório contábil com CNPJ inválido
        private static void TestarReativacao()
        {
            Console.WriteLine("\n--- TESTE REATIVACAO ---");

            var escritorio = CriarEscritorio();

            escritorio.Ativar();
            escritorio.Suspender();
            escritorio.Reativar();

            Console.WriteLine($"Status: {escritorio.Status}");
            Console.WriteLine(
                $"Resultado: {escritorio.Status == StatusEscritorio.Ativo}"
            );
        }
        // Testa a criação de um escritório contábil com CNPJ inválido
        private static void TestarEncerramento()
        {
            Console.WriteLine("\n--- TESTE ENCERRAMENTO ---");

            var escritorio = CriarEscritorio();

            escritorio.Ativar();
            escritorio.Encerrar();

            Console.WriteLine($"Status: {escritorio.Status}");
            Console.WriteLine(
                $"Resultado: {escritorio.Status == StatusEscritorio.Encerrado}"
            );
        }
        // Testa a criação de um escritório contábil com CNPJ inválido
        private static void TestarAtivacaoInvalida()
        {
            Console.WriteLine("\n--- TESTE ATIVACAO INVALIDA ---");

            var escritorio = CriarEscritorio();

            escritorio.Ativar();

            try
            {
                escritorio.Ativar();

                Console.WriteLine("FALHA: ativação duplicada permitida.");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Resultado: PASSOU");
            }
        }
        // Testa a criação de um escritório contábil com CNPJ inválido
        private static void TestarReativacaoInvalida()
        {
            Console.WriteLine("\n--- TESTE REATIVACAO INVALIDA ---");

            var escritorio = CriarEscritorio();

            try
            {
                escritorio.Reativar();

                Console.WriteLine("FALHA: reativação indevida permitida.");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Resultado: PASSOU");
            }
        }
        
        private static void TestarAtualizacaoCadastral()
        {
            Console.WriteLine("\n--- TESTE ATUALIZACAO CADASTRAL ---");

            var escritorio = CriarEscritorio();

            escritorio.AtualizarDados(
                "Novo Escritorio Contabil LTDA",
                "Novo Nome",
                "novo@email.com",
                "31988887777"
            );

            Console.WriteLine($"Razao social: {escritorio.RazaoSocial}");
            Console.WriteLine($"Email: {escritorio.Email}");
            Console.WriteLine($"Telefone: {escritorio.Telefone}");

            Console.WriteLine(
                $"Data atualizada: {escritorio.DataAtualizacao.HasValue}"
            );
        }

        private static void TestarAlteracaoAposEncerramento()
        {
            Console.WriteLine("\n--- TESTE ALTERACAO APOS ENCERRAMENTO ---");

            var escritorio = CriarEscritorio();

            escritorio.Ativar();
            escritorio.Encerrar();

            try
            {
                escritorio.AtualizarDados(
                    "Novo Nome LTDA",
                    "Novo Nome",
                    "novo@email.com",
                    "31988887777"
                );

                Console.WriteLine("FALHA: alteração permitida.");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Resultado: PASSOU");
            }
        }

        private static void TestarAtualizacaoInvalida()
        {
            Console.WriteLine("\n--- TESTE ATUALIZACAO INVALIDA ---");

            var escritorio = CriarEscritorio();

            string razaoSocialAnterior = escritorio.RazaoSocial;

            try
            {
                escritorio.AtualizarDados(
                    "Nova Razao Social LTDA",
                    "Novo Nome",
                    "email-invalido",
                    "31988887777"
                );

                Console.WriteLine("FALHA: atualização inválida permitida.");
            }
            catch (ArgumentException)
            {
                bool permaneceuIgual =
                    escritorio.RazaoSocial == razaoSocialAnterior;

                Console.WriteLine(
                    $"Razao social preservada: {permaneceuIgual}"
                );

                Console.WriteLine(
                    permaneceuIgual
                        ? "Resultado: PASSOU"
                        : "Resultado: FALHOU"
                );
            }
        }


        private static void TestarEncerramentoPendente()
        {
            Console.WriteLine("\n--- TESTE ENCERRAMENTO PENDENTE ---");

            var escritorio = CriarEscritorio();

            escritorio.Encerrar();

            Console.WriteLine($"Status: {escritorio.Status}");
            Console.WriteLine(
                $"Resultado: {escritorio.Status == StatusEscritorio.Encerrado}"
            );
        }

        private static void TestarEncerramentoSuspenso()
        {
            Console.WriteLine("\n--- TESTE ENCERRAMENTO SUSPENSO ---");

            var escritorio = CriarEscritorio();

            escritorio.Ativar();
            escritorio.Suspender();
            escritorio.Encerrar();

            Console.WriteLine($"Status: {escritorio.Status}");
            Console.WriteLine(
                $"Resultado: {escritorio.Status == StatusEscritorio.Encerrado}"
            );
        }

        private static void TestarEncerramentoDuplicado()
        {
            Console.WriteLine("\n--- TESTE ENCERRAMENTO DUPLICADO ---");

            var escritorio = CriarEscritorio();

            escritorio.Encerrar();

            try
            {
                escritorio.Encerrar();

                Console.WriteLine("FALHA: encerramento duplicado permitido.");
            }
            catch (InvalidOperationException)
            {
                Console.WriteLine("Resultado: PASSOU");
            }
        }

    }
}
