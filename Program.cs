using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXER_10_JOSEMAR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Lista de compras:" +
                "\n Maçãs" +
                "\n Pão" +
                "\n Leite" +
                "\n Ovos");

            Console.WriteLine("escolha as opções da lista de compras:");
            int lista = int.Parse(Console.ReadLine());

            switch (lista)
            {
                case 1:
                    Console.WriteLine("Adicionou maçãs a lista de compras");
                    break;
                case 2:
                    Console.WriteLine("Adicionou pão a lista de compras");
                    break;
                case 3:
                    Console.WriteLine("Adicionou leite a lista de compras");
                    break;
                case 4:
                    Console.WriteLine("Adicionou ovos a lista de compras");
                    break;
                default:
                    break;
            }
            Console.WriteLine("Deseja remover itens da lista de compras?");

            if (Console.ReadLine().ToLower() == "sim")
            {
                Console.WriteLine("Digite o nome do item que deseja remover:");
                string oqremoveu = Console.ReadLine();
                switch (oqremoveu.ToLower())
                {
                    case "maçãs":
                        Console.WriteLine("Removeu maçãs da lista de compras");
                        break;
                    case "pão":
                        Console.WriteLine("Removeu pão da lista de compras");
                        break;
                    case "leite":
                        Console.WriteLine("Removeu leite da lista de compras");
                        break;
                    case "ovos":
                        Console.WriteLine("Removeu ovos da lista de compras");
                        break;
                    default:
                        Console.WriteLine("Item não encontrado na lista de compras");
                        break;
                }
            }
            else if (Console.ReadLine().ToLower() == "não")
            {
                Console.WriteLine("Deseja adicionar mais itens a lista de compras?");

                if (Console.ReadLine().ToLower() == "sim")

                    Console.WriteLine("Digite o nome do item que deseja remover:");
                string oqadicionar = Console.ReadLine();
                switch (oqadicionar.ToLower())
                {
                    case "maçãs":
                        Console.WriteLine("adicionou maçãs da lista de compras");
                        break;
                    case "pão":
                        Console.WriteLine("adicionou pão da lista de compras");
                        break;
                    case "leite":
                        Console.WriteLine("adicionou leite da lista de compras");
                        break;
                    case "ovos":
                        Console.WriteLine("adicionou ovos da lista de compras");
                        break;
                    default:
                        Console.WriteLine("Item não encontrado na lista de compras");
                        break;
                        {

                        }
                }
            }
        }
    }
}


