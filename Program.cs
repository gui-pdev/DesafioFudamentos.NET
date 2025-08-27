// See https://aka.ms/new-console-template for more information

using System.Collections;
using System.Diagnostics;



Console.WriteLine("Valor inicial do estacionamento :");
var valorInicial = Convert.ToInt32(Console.ReadLine());


Console.WriteLine("Valor do estacionamento por horas :");
var valorEstacionamento = Convert.ToInt32(Console.ReadLine());

List<string> veiculos = new List<string>();
 
while (true)
{
    Console.WriteLine("Digite sua opção: \n 1 - Cadastrar veículo \n 2 - Remover veículo \n 3 - Listar veículos \n 4 - Encerrar");
    var opcao = Console.ReadLine();


    switch (opcao)
    {


        case "1":
            Console.WriteLine("Digite a placa do seu veículo :");
            veiculos.Add(Console.ReadLine());
            Console.WriteLine("Veículo cadstrado com sucesso!");
            break;

        case "2":
            Console.WriteLine("Digite a placa do veiculo a ser removido :");
            var placaDelete = Console.ReadLine();

            if (!veiculos.Contains(placaDelete))
            {
                Console.WriteLine("Veículo não encontrado!");
            }
            else
            {
                veiculos.Remove(placaDelete);
                Console.WriteLine($"Veículo da placa {placaDelete} removido!");
                Console.WriteLine("Digite quantas horas o veiculo permaneceu estacionado");
                var horasEstacionado = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine($"O veículo com a placa : {placaDelete} , foi removido e o valor a ser pago é de : {valorEstacionamento * horasEstacionado + valorInicial}");
            }


            break;

        case "3":
            
            foreach (string veiculo in veiculos)
            {
                Console.WriteLine(veiculo);
               
            }

            break;

        case "4":
            Console.WriteLine("Programa encerrado");
            Environment.Exit(0);
            break;

    }

}
