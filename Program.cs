// Console.WriteLine ("Digite o login");
// string login = Console.ReadLine();
// Console.WriteLine ("Digite a senha");
// string senha = Console.ReadLine();
// int tentativas =0;

// if (login == "admin" && senha == "1234")
// {
//     Console.WriteLine ("usuario logado");
// }

// while ( login != "admin" || senha != "1234")
// {
//     Console.WriteLine ("tente novamente");
//     Console.WriteLine ("Digite o login");
//  login = Console.ReadLine();
// Console.WriteLine ("Digite a senha");
//  senha = Console.ReadLine();
//  tentativas++;

//  if (tentativas==3)
//  break;

// }
// if (tentativas == 3)
// {
//     Console.WriteLine("acesso negado");
//  }
// Console.WriteLine("DIGITE SEU NOME");
// string nome1= Console.ReadLine();
// Console.WriteLine("digite sua idade");
// int idade1= int.Parse(Console.ReadLine());

// Console.WriteLine("DIGITE SEU NOME");
// string nome2= Console.ReadLine();
// Console.WriteLine("digite sua idade");
// int idade2= int.Parse(Console.ReadLine());

// if (idade1 > idade2)
// {
//     Console.WriteLine( nome1 +" é mais velho que " + nome2);
// }

// else

// {
//     Console.WriteLine( nome2 +" é mais velho que " + nome1);
// }

//  1 Entrada, Processamento e Saída 

//Peça ao usuário dois números e mostre a soma, subtração, multiplicação e divisão entre eles.
// Console.WriteLine ("digite o primeiro numero");
// double n1 = int.Parse(Console.ReadLine());
// Console.WriteLine ("digite o segundo numero");
// double n2 = int.Parse(Console.ReadLine());

// Console.WriteLine ($"Soma = {n1 + n2}");
// Console.WriteLine ($"Subtração = {n1 - n2}");
// Console.WriteLine ($"Divisão = {n1 / n2}");

//Leia um número e mostre o seu dobro e o seu triplo.
// Console.WriteLine ("digite o  numero");
// double numero = double.Parse(Console.ReadLine());
// Console.WriteLine($"Dobro = {numero*2}");
// Console.WriteLine($"Triplo = {numero*3}");

//Leia o nome de uma pessoa e exiba uma mensagem de boas-vindas personalizada.

// Console.WriteLine("Digite seu nome");
// string nome = Console.ReadLine();
// Console.WriteLine("Bem vindo(a) "  + nome);

//Leia a idade de uma pessoa e informe quantos anos ela terá daqui a 10 anos.
// Console.WriteLine ("digite sua idade");
// int idade = int.Parse(Console.ReadLine());
// Console.WriteLine($"Sua idade daqui há 10 anos será {idade+10}");

//2. Estruturas Condicionais (if / else)

//Leia um número e informe se ele é par ou ímpar.
// Console.WriteLine ("digite o  numero");
// double numeropi= double.Parse(Console.ReadLine());
// if (numeropi % 2 == 0)
// {
//     Console.WriteLine ("O numero é par");
// }
// else
// {
//         Console.WriteLine ("O numero é impar");
// }


//Leia dois números e mostre qual é o maior ou informe se são iguais.
// Console.WriteLine ("digite o primeiro numero");
// double nu1 = int.Parse(Console.ReadLine());
// Console.WriteLine ("digite o segundo numero");
// double nu2 = int.Parse(Console.ReadLine());
// if (nu1 == nu2)
// {
//     Console.WriteLine("Eles são iguais");
// }
// else if (nu1 > nu2)
// {
//     Console.WriteLine("O primeiro numero é maior");
// }

// else
// {
//     Console.WriteLine(" o segundo numero é maior");
// }


//Leia a nota de um aluno e informe se ele está aprovado, em recuperação ou reprovado.
// Console.WriteLine ("digite sua nota final");
// double nota = double.Parse(Console.ReadLine());     

// if (nota>= 6)
// {
//     Console.WriteLine("Você está aprovado");
// }
// else if(nota <= 3)
// {
//     Console.WriteLine ("Você está reprovado");
// }
// else
// {
//     Console.WriteLine ("Voce está de recuperação");
// }
//Leia a idade de uma pessoa e informe se ela é menor de idade, adulta ou idosa.
// Console.WriteLine ("Informe sua idade");
// int  idadep = int.Parse(Console.ReadLine());

// if (idadep< 18)
// {
//     Console.WriteLine("Você é menor de idade");
// }
// else if (idadep>= 60) 
// {
//     Console.WriteLine("Você é idoso");
// }

// else
// {
//     Console.WriteLine ("Voce é adulto");
// }



//Leia um número e informe se ele é positivo, negativo ou zero.

// Console.WriteLine ("Informe um numero");
// double npnz= double.Parse(Console.ReadLine());
// if (npnz == 0)
// {
//     Console.WriteLine("O número é = 0");
// }
// else if (npnz > 0){
//      Console.WriteLine("O número é maior que 0");
// }
// else
// {
//     Console.WriteLine("O número é negativo");
// }

//3. Estruturas de Repetição (for / while)

//Mostre os números de 1 a 10 usando um laço.
// for (int i =0; i<11; i++)
// {
//     Console.WriteLine(i);
// }

//Mostre os números pares de 1 a 50.
// for (int i =0; i<51; i++)
// {
//     if (i % 2 == 0)
//     {
//         Console.WriteLine (i);
//     }

// }

//Leia um número e mostre a tabuada dele.
// Console.WriteLine("Escreva um número");
// double numero5 = double.Parse(Console.ReadLine());
// for (int i =0; i<11; i++)
// {
//     Console.WriteLine($"{numero5} x {i} = {numero5*i}");
// }

//Leia vários números até que o usuário digite 0 e mostre a soma de todos.



// double numerod = 1;
// double soma =0 ;
// while (numerod != 0)     EEEEEEEEEEEEEEEERRRRRRRRRRRRRRRROOOOOOOOOOOOOOOOr
// {
//     Console.WriteLine ("digite um número e 0 pra sair");
//  numerod = double.Parse(Console.ReadLine());
//   soma = soma+numerod;
// }
// Console.WriteLine ("A soma de todos os números são " + soma);

//Leia 5 números e informe quantos são positivos.
// int tentativas =0;
// for (int i=0; i<5; i++)
// {
//     Console.WriteLine("digite o numero");
//     double numeros= double.Parse(Console.ReadLine());
//     if (numeros > 0)
//     {
//         tentativas++;
//     }
// }
// Console.WriteLine ($"{tentativas} numeros são positivos");

//Estrutura de Decisão Múltipla (switch / case)

//Crie um menu com as opções:
//1 – Somar
//2 – Subtrair
//3 – Multiplicar
//4 – Dividir

//O usuário escolhe a opção e informa dois números.

// using System.Reflection;

// Console.WriteLine ("Escolha as opcões:");
// Console.WriteLine ("1 – Somar");
// Console.WriteLine ("2 – Subtrair");
// Console.WriteLine ("3 – Multiplicar");
// Console.WriteLine ("4 – Dividir");
// double opcao = double.Parse(Console.ReadLine());




// switch (opcao)
// {
//     case 1: 
//     Console.WriteLine ("digite o 1º numero");
// double nn1 = double.Parse(Console.ReadLine());
// Console.WriteLine ("digite o 2º numero");
// double nn2 = double.Parse(Console.ReadLine());
// double somar = nn1+nn2;
// Console.WriteLine("O resultado é " + somar);
// break;
//   case 2: 
//     Console.WriteLine ("digite o 1º numero");
//  nn1 = double.Parse(Console.ReadLine());
// Console.WriteLine ("digite o 2º numero");
//  nn2 = double.Parse(Console.ReadLine());
//  double subtrair = nn1-nn2;
//  Console.WriteLine("O resultado é " + subtrair);
// break;

//  case 3: 
//     Console.WriteLine ("digite o 1º numero");
//  nn1 = double.Parse(Console.ReadLine());
// Console.WriteLine ("digite o 2º numero");
//  nn2 = double.Parse(Console.ReadLine());
//  double multiplicar = nn1*nn2;
//   Console.WriteLine("O resultado é " + multiplicar);
// break;
// case 4: 
//     Console.WriteLine ("digite o 1º numero");
//  nn1 = double.Parse(Console.ReadLine());
// Console.WriteLine ("digite o 2º numero");
//  nn2 = double.Parse(Console.ReadLine());
//  double dividir = nn1/nn2;
//   Console.WriteLine("O resultado é " + dividir);
// break;
   
   
// }

//Leia um número de 1 a 7 e informe o dia da semana correspondente

// Console.WriteLine ("me diga o dia da semana");
// int dia = int.Parse(Console.ReadLine());

// switch (dia)
// {
//     case 1:
//     Console.WriteLine("Domingo");
//     break;
//         case 2:
//     Console.WriteLine("Segunda");
//     break;
//         case 3:
//     Console.WriteLine("terça");
//     break;
//         case 4:
//     Console.WriteLine("quarta");
//     break;
//         case 5:
//     Console.WriteLine("quinta");
//     break;
//         case 6:
//     Console.WriteLine("sexta");
//     break;
//         case 7:
//     Console.WriteLine("sábado");
//     break;

// }
// Console.WriteLine ("Códigos cadastrados: ");
// Console.WriteLine ("700 ");
// Console.WriteLine ("703 ");
// Console.WriteLine ("302 ");
// Console.WriteLine ("311");
// Console.WriteLine ("270 ");
// Console.WriteLine ("230 ");
// Console.WriteLine ("digite um código para saber se ele é bebida, alimento ou limpeza");
// int código = int.Parse(Console.ReadLine());
// switch (código)
// {
//     case 700:
//     Console.WriteLine ("Alimento");
//     break;
//     case 703:
//         Console.WriteLine ("Alimento");
//         break;
//          case 302:
//         Console.WriteLine ("Bebida");
//         break;
//          case 311:
//         Console.WriteLine ("Bebida");
//         break;
//         case 270:
//         Console.WriteLine ("Limpeza");
//         break;
//         case 230:
//         Console.WriteLine ("Limpeza");
//         break;


// }

//5. Lógica com Acumuladores e Contadores

//Leia 10 números e informe:

//a soma

//a média

//o maior número

//Leia idades até que seja digitado um valor negativo e informe a média das idades.

//Leia vários números e informe quantos são pares e quantos são ímpares.
for (int i =0; i<11; i++)
{
    Console.WriteLine("digite um número ");
    double numeross = double.Parse(Console.ReadLine());
    double maior = double.MinValue;

    if (numeross > maior)
    {
        maior = numeross;
    }
    double soma =0;
    double somar = soma+numeross;
    double media = somar /10;


}


