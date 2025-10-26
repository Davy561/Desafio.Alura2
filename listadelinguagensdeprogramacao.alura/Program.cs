Console.WriteLine("Desafio Alura\n");
Console.WriteLine("Criar uma lista de linguagens de programação, com as linguagens C#, Java e JavaScript.");
List<string> linguagensdeprogramacao = new List<string>() { "C#", "Java", "JavaScript\n" };

Console.WriteLine("Ver lista:" + linguagensdeprogramacao[0]);

Console.WriteLine("Ver lista:" + linguagensdeprogramacao[1]);

Console.WriteLine("Ver lista:" + linguagensdeprogramacao[2]);

for (int i = 0; i < linguagensdeprogramacao.Count; i++)
{
    Console.WriteLine(linguagensdeprogramacao[i]);
}