Console.WriteLine("Qual a senha?");
int senha = int.Parse(Console.ReadLine());

if (senha == 123456)
{
    Console.WriteLine("Login realizado");
}
else if (senha != 123456)
{
    Console.WriteLine("senha incorreta");
}