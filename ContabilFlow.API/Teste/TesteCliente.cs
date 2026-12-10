
using System;
using ContabilFlow.API.Models;

namespace ContabilFlow.API.Testes
{
    public class TesteCliente
    {
        public static void Executar()
        {
            TestarCPF();
            TestarCNPJ();
            TestarDocumentoInvalido();
        }

        private static Endereco CriarEndereco()
        {
            return new Endereco(
                "35430000",
                "Rua Central",
                "100",
                "Casa",
                "Centro",
                "Rio Piracicaba",
                "MG"
            );
        }

        private static void TestarCPF()
        {
            Console.WriteLine("\n--- TESTE CPF ---");

            var cliente = new Cliente(
                "João da Silva",
                "529.982.247-25",
                new DateTime(1990, 5, 10),
                "joao@email.com",
                "31999999999",
                CriarEndereco()
            );

            Console.WriteLine($"Tipo identificado: {cliente.TipoPessoa}");
            Console.WriteLine($"Resultado: {cliente.TipoPessoa == TipoPessoa.PessoaFisica}");
        }

        private static void TestarCNPJ()
        {
            Console.WriteLine("\n--- TESTE CNPJ ---");

            var cliente = new Cliente(
                "Empresa Exemplo",
                "04.252.011/0001-10",
                new DateTime(2000, 1, 1),
                "empresa@email.com",
                "3133333333",
                CriarEndereco()
            );

            Console.WriteLine($"Tipo identificado: {cliente.TipoPessoa}");
            Console.WriteLine($"Resultado: {cliente.TipoPessoa == TipoPessoa.PessoaJuridica}");
        }

        private static void TestarDocumentoInvalido()
        {
            Console.WriteLine("\n--- TESTE DOCUMENTO INVÁLIDO ---");

            try
            {
                var cliente = new Cliente(
                    "Cliente Inválido",
                    "123.456.789-00",
                    new DateTime(1990, 5, 10),
                    "teste@email.com",
                    "31999999999",
                    CriarEndereco()
                );

                Console.WriteLine("FALHA: documento inválido foi aceito.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Documento rejeitado: {ex.Message}");
                Console.WriteLine("Resultado: PASSOU");
            }
        }
    }
}
