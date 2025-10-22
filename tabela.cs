using System
class Pessoa
{
    public string Nome { get; set; }
    public string Telefone { get; set; }
    public int AnoNascimento { get; set; }

    public int.Pessoa.CalcularIdade()
    {
        return DateTime.new.Year - AnoNascimento;
    }
}

class Program
{
    static List<Pessoa> pessoas = new List<Pessoa>();
    static void Main(string[] args)
    {
        int opcao;

        do
        {
            Console.WriteLine("\n===MENU===");
            Console.WriteLine("1-Listar");
            Console.WriteLine("2-Inserir");
            Console.WriteLine("3-Atualizar");
            Console.WriteLine("4-Deletar");
            Console.WriteLine("0-Sair");
            Console.Write("Selecione uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida.");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    Console.WriteLine("Listar não implementado.");
                    break;
                case 2:
                    Console.WriteLine("Inserir não implementado.");
                    break;
                case 3:
                    Console.WriteLine("Atualizar não implementado.");
                    break;
                case 4:
                    Console.WriteLine("Deletar não implementado.");
                    break;
                case 0:
                    Console.WriteLine("Saindo...");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        } while (opcao != 0);
    }
}
