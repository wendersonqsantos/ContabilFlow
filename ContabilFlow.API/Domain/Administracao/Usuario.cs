
using System;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace ContabilFlow.API.Domain.Administracao
{
    public class Usuario
    {
        // Identificacao
        public int Id { get; private set; }

        public int EscritorioContabilId { get; private set; }

        public EscritorioContabil EscritorioContabil
        {
            get;
            private set;
        } = null!;

        // Dados pessoais
        public string Nome { get; private set; } = string.Empty;

        public string Email { get; private set; } = string.Empty;

        public string Telefone { get; private set; } = string.Empty;

        // Controle de acesso
        public StatusUsuario Status { get; private set; }

        // Datas
        public DateTimeOffset DataCriacao { get; private set; }

        public DateTimeOffset? DataAtualizacao { get; private set; }

        public DateTimeOffset? UltimoAcesso { get; private set; }

        // Construtor para Entity Framework
        private Usuario()
        {
        }

        // Construtor principal
        public Usuario(
            EscritorioContabil escritorioContabil,
            string nome,
            string email,
            string telefone)
        {
            if (escritorioContabil == null)
                throw new ArgumentNullException(
                    nameof(escritorioContabil),
                    "O escritório contábil é obrigatório."
                );

            if (escritorioContabil.Status != StatusEscritorio.Ativo)
                throw new InvalidOperationException(
                    "Somente escritórios ativos podem cadastrar usuários."
                );

            EscritorioContabil = escritorioContabil;
            EscritorioContabilId = escritorioContabil.Id;

            Nome = ValidarNome(nome);
            Email = ValidarEmail(email);
            Telefone = ValidarTelefone(telefone);

            Status = StatusUsuario.Pendente;

            DataCriacao = DateTimeOffset.UtcNow;
        }

        // Atualizacao cadastral
        public void AtualizarDados(
            string nome,
            string email,
            string telefone)
        {
            VerificarSeInativo();

            string novoNome = ValidarNome(nome);
            string novoEmail = ValidarEmail(email);
            string novoTelefone = ValidarTelefone(telefone);

            Nome = novoNome;
            Email = novoEmail;
            Telefone = novoTelefone;

            RegistrarAtualizacao();
        }

        // Ativacao
        public void Ativar()
        {
            if (Status != StatusUsuario.Pendente)
                throw new InvalidOperationException(
                    "Somente usuários pendentes podem ser ativados."
                );

            Status = StatusUsuario.Ativo;
            RegistrarAtualizacao();
        }

        // Bloqueio
        public void Bloquear()
        {
            if (Status != StatusUsuario.Ativo)
                throw new InvalidOperationException(
                    "Somente usuários ativos podem ser bloqueados."
                );

            Status = StatusUsuario.Bloqueado;
            RegistrarAtualizacao();
        }

        // Desbloqueio
        public void Desbloquear()
        {
            if (Status != StatusUsuario.Bloqueado)
                throw new InvalidOperationException(
                    "Somente usuários bloqueados podem ser desbloqueados."
                );

            Status = StatusUsuario.Ativo;
            RegistrarAtualizacao();
        }

        // Inativacao
        public void Inativar()
        {
            if (Status == StatusUsuario.Inativo)
                throw new InvalidOperationException(
                    "O usuário já está inativo."
                );

            Status = StatusUsuario.Inativo;
            RegistrarAtualizacao();
        }

        // Registro de acesso
        public void RegistrarAcesso()
        {
            if (Status != StatusUsuario.Ativo)
                throw new InvalidOperationException(
                    "Somente usuários ativos podem acessar o sistema."
                );

            UltimoAcesso = DateTimeOffset.UtcNow;
        }

        // Validacoes
        private static string ValidarNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException(
                    "O nome do usuário é obrigatório."
                );

            if (nome.Trim().Length > 150)
                throw new ArgumentException(
                    "O nome deve possuir até 150 caracteres."
                );

            return nome.Trim();
        }

        private static string ValidarEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException(
                    "O e-mail é obrigatório."
                );

            email = email.Trim();

            if (email.Length > 254)
                throw new ArgumentException(
                    "O e-mail deve possuir até 254 caracteres."
                );

            try
            {
                var endereco = new MailAddress(email);

                if (!string.Equals(
                    endereco.Address,
                    email,
                    StringComparison.OrdinalIgnoreCase))
                    throw new FormatException();

                return email;
            }
            catch (FormatException)
            {
                throw new ArgumentException(
                    "Endereço de e-mail inválido."
                );
            }
        }

        private static string ValidarTelefone(string telefone)
        {
            if (string.IsNullOrWhiteSpace(telefone))
                return string.Empty;

            string valor = Regex.Replace(telefone, @"\D", "");

            if (valor.Length < 10 || valor.Length > 13)
                throw new ArgumentException(
                    "Telefone inválido."
                );

            return valor;
        }

        private void VerificarSeInativo()
        {
            if (Status == StatusUsuario.Inativo)
                throw new InvalidOperationException(
                    "Não é possível alterar um usuário inativo."
                );
        }

        private void RegistrarAtualizacao()
        {
            DataAtualizacao = DateTimeOffset.UtcNow;
        }
    }
}
