using System;
using System.Collections.Generic;

namespace ValidadoresBR
{
    /// <summary>
    /// Validadores brasileiros: CPF, CNPJ (inclusive o novo CNPJ
    /// alfanumérico) e formato de CEP, sem dependências.
    /// Pensado para dados fictícios de testes e desenvolvimento:
    /// a validação confere apenas dígitos verificadores e formato,
    /// nunca a existência real do documento.
    /// </summary>
    public static class Validadores
    {
        private static int DvMod11(int soma)
        {
            int r = soma % 11;
            return r < 2 ? 0 : 11 - r;
        }

        private static List<int> Digitos(string s)
        {
            var d = new List<int>();
            foreach (char c in s)
            {
                if (c >= '0' && c <= '9') d.Add(c - '0');
            }
            return d;
        }

        private static bool TodosIguais<T>(IList<T> xs)
        {
            for (int i = 1; i < xs.Count; i++)
            {
                if (!xs[i].Equals(xs[0])) return false;
            }
            return xs.Count > 0;
        }

        /// <summary>
        /// Valida um CPF, com ou sem máscara ("529.982.247-25" ou
        /// "52998224725"), pelos dois dígitos verificadores (módulo 11).
        /// </summary>
        public static bool CpfValido(string cpf)
        {
            if (string.IsNullOrEmpty(cpf)) return false;
            List<int> d = Digitos(cpf);
            if (d.Count != 11 || TodosIguais(d)) return false;

            int soma1 = 0;
            for (int i = 0; i < 9; i++) soma1 += d[i] * (10 - i);
            int d1 = DvMod11(soma1);

            int soma2 = d1 * 2;
            for (int i = 0; i < 9; i++) soma2 += d[i] * (11 - i);
            int d2 = DvMod11(soma2);

            return d[9] == d1 && d[10] == d2;
        }

        /// <summary>
        /// Valida um CNPJ numérico ou alfanumérico, com ou sem máscara.
        /// No formato alfanumérico são 14 caracteres: os 12 primeiros
        /// podem ser letras ou dígitos (valor = código ASCII - 48) e os
        /// 2 últimos são os dígitos verificadores numéricos, calculados
        /// por módulo 11 com pesos de 2 a 9.
        /// </summary>
        public static bool CnpjValido(string cnpj)
        {
            if (string.IsNullOrEmpty(cnpj)) return false;

            var chars = new List<char>();
            foreach (char c in cnpj)
            {
                if (c == '.' || c == '/' || c == '-' || c == ' ') continue;
                chars.Add(char.ToUpperInvariant(c));
            }
            if (chars.Count != 14 || TodosIguais(chars)) return false;

            var vals = new int[12];
            for (int i = 0; i < 12; i++)
            {
                char c = chars[i];
                bool alnum = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z');
                if (!alnum) return false;
                vals[i] = c - 48;
            }
            if (chars[12] < '0' || chars[12] > '9') return false;
            if (chars[13] < '0' || chars[13] > '9') return false;

            int[] w1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] w2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            int soma1 = 0;
            for (int i = 0; i < 12; i++) soma1 += vals[i] * w1[i];
            int d1 = DvMod11(soma1);

            int soma2 = d1 * w2[12];
            for (int i = 0; i < 12; i++) soma2 += vals[i] * w2[i];
            int d2 = DvMod11(soma2);

            return chars[12] - '0' == d1 && chars[13] - '0' == d2;
        }

        /// <summary>
        /// Confere apenas o formato do CEP: 8 dígitos, com ou sem o
        /// hífen ("01310-100" ou "01310100"). Não confirma se o CEP
        /// existe de fato.
        /// </summary>
        public static bool CepFormatoValido(string cep)
        {
            if (string.IsNullOrEmpty(cep)) return false;
            string s = cep.Trim();

            if (s.Length == 9)
            {
                if (s[5] != '-') return false;
                s = s.Substring(0, 5) + s.Substring(6, 3);
            }
            if (s.Length != 8) return false;
            foreach (char c in s)
            {
                if (c < '0' || c > '9') return false;
            }
            return true;
        }
    }
}
