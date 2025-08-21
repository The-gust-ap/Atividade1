Console.WriteLine("Digite uma palavra");
string palavra = Console.ReadLine();

palavra.Replace(" ", "").ToLower();

if (EhPalindromo(palavra))
{
    Console.WriteLine("É um palíndromo!");
}
else
{
    Console.WriteLine("Não é um palíndromo!");
}

static bool EhPalindromo(string palavra)
{
    string invertido = "";
    for (int i = palavra.Length - 1; i >= 0; i--)
    {
        invertido += palavra[i]; 
    }

    return palavra == invertido;
}
