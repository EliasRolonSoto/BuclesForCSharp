////Iteracion for para cuando sabemos la cantidad de iteraciones
//for (int i = 0; i < 10; i++)
//{
//    Console.WriteLine(i);
//}

////Iteracion for para cuando conocemos cantidad de iteraciones pero queremos iterar al reves
//for (int i = 10; i >= 0; i--)
//{
//    Console.WriteLine(i);
//}

////iteracion con el incremento modificado
//for(int i= 0; i < 10; i += 3)
//{
//    Console.WriteLine(i);
//}


////Iteracion conocida con una condicion de salida
//for (int i = 0; i < 10; i++)
//{
//    Console.WriteLine(i);
//    if (i == 5)
//    {
//        break;
//    }
//}

////Recorrer los elementos de una matriz
//string[] names = { "Elias", "Fiorella", "Pitu" }
//;
//for (int i = 0; i < names.Length; i++)
//{
//    string name = names[i];
//    Console.WriteLine(name);
//}

////Recorrer los elementos de una matriz con foreach
//string[] names2 = { "Elias", "Fiorella", "Pitu" }
//;
//foreach (string name in names2)
//{
//    Console.WriteLine(name);
//    //if (name = "Elias")
//    //{
//    //    name = "Elias Modificado"; --> No se puede hacer porque name es una variable de solo lectura dentro del foreach
//    //    }
//}


////Superar la limitacion del foreach con un for
//string[] names3 = { "Elias", "Fiorella", "Pitu" };
//for (int i=0; i < names3.Length; i++)
//{
//    if (names3[i] == "Elias")
//    {
//        names3[i] = "Elias Modificado";
//    }
//    Console.WriteLine(names3[i]);
//}


//Ejercicio Desafio FizzBuzz
//Estas son las reglas de FizzBuzz que necesita implementar en el proyecto de código:

//Valores de salida de 1 a 100, un número por línea, dentro del bloque de código de una instrucción de iteración.
//Si el valor actual es divisible por 3, se imprime el término Fizz junto al número.
//Si el valor actual es divisible por 5, se imprime el término Buzz junto al número.
//Si el valor actual es divisible por 3 y por 5, se imprime el término FizzBuzz junto al número.

for (int i=1; i <= 100; i++)
{
    if (i % 3 == 0 && i % 5 == 0)
    {
        Console.WriteLine(i + " - FizzBuzz ");
    }
    else if (i% 5 ==0)
    {
        Console.WriteLine(i + " - Buzz");
    }
    else if (i % 3 == 0) {
    Console.WriteLine(i + " - Fizz");
    }
    else
    {
        Console.WriteLine(i);
    }
}