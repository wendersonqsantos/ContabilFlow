
using System;
using System.Linq;

namespace ContabilFlow.API.Models
{
    public class Cliente
    {
        // Identificação
        public int Id { get; set; }
        public string Nome { get; private set; }
        public string Documento { get; private set; } = string.Empty;
        public TipoPessoa TipoPessoa { get; private set; }

        // Datas
        public DateTime DataNascimento { get; private set; }
        public DateTime DataSituacaoCadastral { get; private set; }

        // Contato
        public string Email { get; private set; }
        public string Telefone { get; private set; }

        // Controle
        public bool Ativo { get; private set; }
        public Endereco Endereco { get; private set; }

        // Construtor
        public Cliente(
            string nome,
            string documento,
            DateTime dataNascimento,
            string email,
            string telefone,
            Endereco endereco)
        {
            Nome = nome;
            DataNascimento = dataNascimento;
            Email = email;
            Telefone = telefone;
            Endereco = endereco;

            Ativo = true;
            DataSituacaoCadastral = DateTime.UtcNow;

            AlterarDocumento(documento);
        }

        // Alterar dados cadastrais
        public void AlterarCliente(
            string nome,
            DateTime dataNascimento,
            string email,
            string telefone)
        {
            Nome = nome;
            DataNascimento = dataNascimento;
            Email = email;
            Telefone = telefone;
        }

        // Ativar cliente
        public void AtivarCliente()
        {
            if (Ativo)
                throw new InvalidOperationException(
                    "O cliente já está ativo.");

            Ativo = true;
            DataSituacaoCadastral = DateTime.UtcNow;
        }

        // Desativar cliente
        public void DesativarCliente()
        {
            if (!Ativo)
                throw new InvalidOperationException(
                    "O cliente já está inativo.");

            Ativo = false;
            DataSituacaoCadastral = DateTime.UtcNow;
        }

        // Alterar endereço
        public void AlterarEndereco(Endereco endereco)
        {
            Endereco = endereco
                ?? throw new ArgumentNullException(nameof(endereco));
        }

        // Alterar contato
        public void AlterarContato(string email, string telefone)
        {
            Email = email;
            Telefone = telefone;
        }

        //  Alterar documento

        public void AlterarDocumento(string novoDocumento)
        {
            if (!string.IsNullOrEmpty(Documento))
                throw new InvalidOperationException(
                    "Não é permitido alterar o documento após o cadastro.");

            if (string.IsNullOrWhiteSpace(novoDocumento))
                throw new ArgumentException("O documento é obrigatório.");

            string numeroDocumento = new string(
                novoDocumento.Where(char.IsDigit).ToArray());

            TipoPessoa = IdentificarTipoPessoa(numeroDocumento);

            Documento = numeroDocumento;
        }
        // Validação de CPF
        private bool ValidarCPF(string cpf)
        {
            if (cpf.Distinct().Count() == 1)
                return false;

            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += (cpf[i] - '0') * (10 - i);

            int primeiroDigito = soma % 11;
            primeiroDigito = primeiroDigito < 2 ? 0 : 11 - primeiroDigito;

            if (primeiroDigito != cpf[9] - '0')
                return false;

            soma = 0;

            for (int i = 0; i < 10; i++)
                soma += (cpf[i] - '0') * (11 - i);

            int segundoDigito = soma % 11;
            segundoDigito = segundoDigito < 2 ? 0 : 11 - segundoDigito;

            return segundoDigito == cpf[10] - '0';
        }
        // Validação de CNPJ    
        private bool ValidarCNPJ(string cnpj)
        {
            if (cnpj.Distinct().Count() == 1)
                return false;

            int[] pesosPrimeiro = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            int soma = 0;

            for (int i = 0; i < 12; i++)
                soma += (cnpj[i] - '0') * pesosPrimeiro[i];

            int primeiroDigito = soma % 11;
            primeiroDigito = primeiroDigito < 2 ? 0 : 11 - primeiroDigito;

            if (primeiroDigito != cnpj[12] - '0')
                return false;

            int[] pesosSegundo = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            soma = 0;

            for (int i = 0; i < 13; i++)
                soma += (cnpj[i] - '0') * pesosSegundo[i];

            int segundoDigito = soma % 11;
            segundoDigito = segundoDigito < 2 ? 0 : 11 - segundoDigito;

            return segundoDigito == cnpj[13] - '0';
        }

        // Identificar tipo de pessoa
        private TipoPessoa IdentificarTipoPessoa(string documento)
        {
            if (documento.Length == 11 && ValidarCPF(documento))
                return TipoPessoa.PessoaFisica;

            if (documento.Length == 14 && ValidarCNPJ(documento))
                return TipoPessoa.PessoaJuridica;

            throw new ArgumentException("CPF ou CNPJ inválido.");
        }

    }
}
