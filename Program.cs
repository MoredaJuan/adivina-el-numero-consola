Random random= new Random();
int numero=random.Next(1,101);
int numeroElegido;
String respuesta;
Console.WriteLine("estoy pensado un numero entre el 1 y el 100, tienes 7 intentos para adivinar");
for(int intentos=7;intentos>0;intentos--)
{
    Console.Write("adivina: ");
    while(!int.TryParse(Console.ReadLine(), out numeroElegido)|| numeroElegido<1|| numeroElegido>100)
    {
        Console.WriteLine("ingresaste un valor no valido, intentalo de nuevo");
    }
    int diferencia=Math.Abs(numero-numeroElegido);
    if(diferencia<=2 && numero!=numeroElegido)
    {
        Console.WriteLine("ya casi lo adivinas");
    }
    if(numeroElegido==numero)
    {
        Console.WriteLine($"adivinaste, estaba pensando en el {numero}");
        Console.WriteLine("quieres volver a jugar? (si/no)");
        respuesta=Console.ReadLine();
        while(respuesta!= "si" && respuesta!="no")
        {
            Console.WriteLine("responda con si o no ");
            respuesta=Console.ReadLine();
        }
        switch (respuesta)
        {
            case "si":
            {
                Console.WriteLine("estoy pensado un numero entre el 1 y el 100, tienes 7 intentos para adivinar");
                numero=random.Next(1,101);
                intentos=8;
                break;
            }
            case "no":
            {
                Console.WriteLine("juego terminado");
                intentos=-1;
                break;
            }
            
        }

    }
    else if(numeroElegido<numero)
    {
        Console.WriteLine($"el numero es mayor que {numeroElegido}");
    }
    else
    {
        Console.WriteLine($"el numero es menor que {numeroElegido}");
    }

    if(intentos==1)
    {
        Console.WriteLine($"perdiste, estaba pensando en el {numeroElegido}");
        Console.WriteLine("quieres volver a jugar? (si/no)");
        respuesta=Console.ReadLine();
        while(respuesta!= "si" && respuesta!="no")
        {
            Console.WriteLine("responda con si o no ");
            respuesta=Console.ReadLine();
        }
        switch (respuesta)
        {
            case "si":
            {
                Console.WriteLine("estoy pensado un numero entre el 1 y el 100, tienes 7 intentos para adivinar");
                numero=random.Next(1,101);
                intentos=8;
                break;
            }
            case "no":
            {
                Console.WriteLine("juego terminado");
                intentos=-1;
                break;
            }
            
        }
    }
}



