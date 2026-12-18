# ValidadoresBR

Validadores brasileiros em C# (.NET Standard 2.0), sem dependências: CPF, CNPJ (inclusive o novo CNPJ alfanumérico) e formato de CEP.

Pensado para dados fictícios de testes e desenvolvimento: a validação confere apenas os dígitos verificadores e o formato, nunca a existência real do documento.

## Instalação

```bash
dotnet add package ValidadoresBR
```

## Uso

```csharp
using ValidadoresBR;

Validadores.CpfValido("529.982.247-25");        // true
Validadores.CpfValido("52998224725");           // true (sem máscara)
Validadores.CpfValido("111.111.111-11");        // false

Validadores.CnpjValido("11.222.333/0001-81");   // true
Validadores.CnpjValido("12.ABC.345/01DE-35");   // true (alfanumérico)
Validadores.CnpjValido("11.222.333/0001-82");   // false

Validadores.CepFormatoValido("01310-100");      // true
Validadores.CepFormatoValido("0131-100");       // false
```

## Como funciona

- **CPF**: os dois dígitos verificadores são recalculados por módulo 11; sequências com todos os dígitos iguais são rejeitadas.
- **CNPJ**: aceita o formato numérico e o novo formato alfanumérico — 12 caracteres (letras ou dígitos, valor = código ASCII - 48) mais 2 dígitos verificadores numéricos, com pesos de 2 a 9.
- **CEP**: confere somente o formato (8 dígitos, com ou sem hífen). Não confirma se o CEP existe de fato.

Para [consultar e gerar CEP para testes](https://utiliprobr.com/gerador-de-cep) por cidade e estado, direto no navegador e sem cadastro, use a ferramenta gratuita.

## Licença

MIT
