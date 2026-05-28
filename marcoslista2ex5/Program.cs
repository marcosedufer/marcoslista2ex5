using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace marcoslista2ex5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double baseRetangulo;
            double altura;
            double area;

            Console.WriteLine("Digite a base do retângulo:");
            baseRetangulo = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite a altura do retângulo:");
            altura = double.Parse(Console.ReadLine());

            // Cálculo da área
            area = baseRetangulo * altura;

            Console.WriteLine("A área do retângulo é: " + area);

            // Verifica se a área é maior que 100
            if (area > 100)
            {
                Console.WriteLine("Terreno grande");
            }
            else
            {
                Console.WriteLine("Terreno pequeno");
            }
        }
    }
}
