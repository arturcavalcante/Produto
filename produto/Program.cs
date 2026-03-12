using System;
using System.Globalization;
namespace produto 
{
    class Program 
    {
        static void Main(string[] args) 
        {
            Produto p = new Produto("TV", 500.00, 10);
            p.Nome = "TV 4K";
            Console.WriteLine(p.Nome);
            Console.WriteLine(p.Preco);
            Console.WriteLine(p.Quantidade);


            //Console.WriteLine("Entre os dados do produto:");
            //Console.Write("Nome: ");
            //string nome = Console.ReadLine();
            //Console.Write("Preço: ");
            //double preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            ////Console.Write("Quantidade no estoque: ");
            ////int quantidade = int.Parse(Console.ReadLine());

            ////Produto p = new Produto(nome, preco, quantidade);
            //Produto p = new Produto(nome, preco);
            ////Após criar um construtor de classe é impossível usar o construtor padrão sem parâmetros se ele não for criado na classe manualmente
            //Produto p2 = new Produto();

            ////Diferente método de instanciar um objeto mesmo que a classe não tenha construtor definido.
            ////Se for definido um construtor se torna impossível usar o construtor padrão e a sintexe alternativa sem criar o construtor padrão manualmente.
            //Produto p3 = new Produto
            //{
            //    Nome = "TV",
            //    Preco = 900.00,
            //    Quantidade = 10
            //};
            //Produto p4 = new Produto() { Nome = "TV", Preco = 900.00, Quantidade = 10 };

            //Console.WriteLine();
            //Console.WriteLine("Dados do produto: " + p);
            //Console.WriteLine();
            //Console.Write("Digite o número de produtos a ser adicionado ao estoque: ");
            //int qte = int.Parse(Console.ReadLine());
            //p.AdicionarProdutos(qte);
            //Console.WriteLine();
            //Console.WriteLine("Dados atualizados: " + p);
            //Console.WriteLine();
            //Console.Write("Digite o número de produtos a ser removido do estoque: ");
            //qte = int.Parse(Console.ReadLine());
            //p.RemoverProdutos(qte);
            //Console.WriteLine();
            //Console.WriteLine("Dados atualizados: " + p);
        }
    }
}