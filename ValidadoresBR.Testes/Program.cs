using System;
using ValidadoresBR;

class Program
{
    static int falhas = 0;

    static void Espera(bool obtido, bool esperado, string nome)
    {
        if (obtido != esperado)
        {
            falhas++;
            Console.WriteLine("FALHOU: " + nome + " (esperado " + esperado + ", obtido " + obtido + ")");
        }
        else
        {
            Console.WriteLine("ok: " + nome);
        }
    }

    static int Main()
    {
        Espera(Validadores.CpfValido("529.982.247-25"), true, "CPF valido com mascara");
        Espera(Validadores.CpfValido("52998224725"), true, "CPF valido sem mascara");
        Espera(Validadores.CpfValido("529.982.247-26"), false, "CPF dv errado");
        Espera(Validadores.CpfValido("111.111.111-11"), false, "CPF repetido");
        Espera(Validadores.CpfValido("123"), false, "CPF curto");
        Espera(Validadores.CpfValido(null), false, "CPF nulo");

        Espera(Validadores.CnpjValido("11.222.333/0001-81"), true, "CNPJ numerico valido");
        Espera(Validadores.CnpjValido("11222333000181"), true, "CNPJ sem mascara");
        Espera(Validadores.CnpjValido("12.ABC.345/01DE-35"), true, "CNPJ alfanumerico valido");
        Espera(Validadores.CnpjValido("12abc34501de35"), true, "CNPJ alfanumerico minusculo");
        Espera(Validadores.CnpjValido("11.222.333/0001-82"), false, "CNPJ dv errado");
        Espera(Validadores.CnpjValido("12.ABC.345/01DE-36"), false, "CNPJ alfanumerico dv errado");
        Espera(Validadores.CnpjValido("11.222.333/0001-8A"), false, "CNPJ dv nao numerico");
        Espera(Validadores.CnpjValido(""), false, "CNPJ vazio");

        Espera(Validadores.CepFormatoValido("01310-100"), true, "CEP com hifen");
        Espera(Validadores.CepFormatoValido("01310100"), true, "CEP sem hifen");
        Espera(Validadores.CepFormatoValido("0131-100"), false, "CEP curto");
        Espera(Validadores.CepFormatoValido("01310-1000"), false, "CEP longo");
        Espera(Validadores.CepFormatoValido("01310-10A"), false, "CEP com letra");
        Espera(Validadores.CepFormatoValido(null), false, "CEP nulo");

        Console.WriteLine(falhas == 0 ? "TODOS OS TESTES PASSARAM" : falhas + " FALHAS");
        return falhas == 0 ? 0 : 1;
    }
}
