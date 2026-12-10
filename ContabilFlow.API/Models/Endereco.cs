
using System;
using System.ComponentModel.DataAnnotations;

namespace ContabilFlow.API.Models
{
    public class Endereco
    {
        // Identificação
        public int Id { get; private set; }

        // Dados do endereço
        [Required(ErrorMessage = "O CEP é obrigatório.")]
        [StringLength(9)]
        public string CEP { get; private set; } = string.Empty;

        [Required(ErrorMessage = "O logradouro é obrigatório.")]
        [StringLength(150)]
        public string Logradouro { get; private set; } = string.Empty;

        [Required(ErrorMessage = "O número é obrigatório.")]
        [StringLength(20)]
        public string Numero { get; private set; } = string.Empty;

        [StringLength(100)]
        public string? Complemento { get; private set; }

        [Required(ErrorMessage = "O bairro é obrigatório.")]
        [StringLength(100)]
        public string Bairro { get; private set; } = string.Empty;

        [Required(ErrorMessage = "A cidade é obrigatória.")]
        [StringLength(100)]
        public string Cidade { get; private set; } = string.Empty;

        [Required(ErrorMessage = "O estado é obrigatório.")]
        [StringLength(2)]
        public string UF { get; private set; } = string.Empty;

        [Required(ErrorMessage = "O país é obrigatório.")]
        [StringLength(100)]
        public string Pais { get; private set; } = "Brasil";

        [StringLength(7)]
        public string? codigoIBGE { get; private set; }

        // Construtor
        public Endereco(
            string cep,
            string logradouro,
            string numero,
            string? complemento = null,
            string bairro = "",
            string cidade = "",
            string uf = "",
            string pais = "Brasil",
            string? codigoIBGE = null)
        {
            AlterarEndereco(
                cep,
                logradouro,
                numero,
                complemento,
                bairro,
                cidade,
                uf,
                pais,
                codigoIBGE);
        }

        // Método para alterar endereço
        public void AlterarEndereco(
            string cep,
            string logradouro,
            string numero,
            string? complemento,
            string bairro,
            string cidade,
            string uf,
            string pais,
            string? codigoIBGE)
        {
            if (string.IsNullOrWhiteSpace(cep))
                throw new ArgumentException("CEP obrigatório.");

            string cepLimpo = cep.Replace("-", "").Trim();

            if (cepLimpo.Length != 8 ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    cepLimpo, @"^\d{8}$"))
                throw new ArgumentException("CEP inválido.");

            if (string.IsNullOrWhiteSpace(logradouro))
                throw new ArgumentException("Logradouro obrigatório.");

            if (string.IsNullOrWhiteSpace(numero))
                throw new ArgumentException("Número obrigatório.");

            if (string.IsNullOrWhiteSpace(bairro))
                throw new ArgumentException("Bairro obrigatório.");

            if (string.IsNullOrWhiteSpace(cidade))
                throw new ArgumentException("Cidade obrigatória.");

            if (string.IsNullOrWhiteSpace(uf) ||
                uf.Trim().Length != 2)
                throw new ArgumentException("UF inválida.");

            CEP = cepLimpo.Insert(5, "-");
            Logradouro = logradouro.Trim();
            Numero = numero.Trim();
            Complemento = string.IsNullOrWhiteSpace(complemento)
                ? null
                : complemento.Trim();

            Bairro = bairro.Trim();
            Cidade = cidade.Trim();
            UF = uf.Trim().ToUpper();

            Pais = string.IsNullOrWhiteSpace(pais)
                ? "Brasil"
                : pais.Trim();

            this.codigoIBGE = string.IsNullOrWhiteSpace(codigoIBGE)
                ? null
                : codigoIBGE.Trim();
        }

        // Endereço completo formatado
        public string ObterEnderecoCompleto()
        {
            string endereco = $"{Logradouro}, {Numero}";

            if (!string.IsNullOrWhiteSpace(Complemento))
                endereco += $", {Complemento}";

            string resultado =
                $"{endereco} - {Bairro}, {Cidade}/{UF} - CEP: {CEP} - {Pais}";

            if (!string.IsNullOrWhiteSpace(codigoIBGE))
                resultado += $" - IBGE: {codigoIBGE}";

            return resultado;
        }
    }
}
