using System;

public class Computadora: Maquina, Imensaje 
{
    public override void Prender()
    {
    Console.WriteLine("LA COMPUTADORA ESTA ENCENDIENDO");
    } 
public override void Apagar()
{    
    Console.WriteLine("LA COMPUTADORA ESTA PRENDER");
}
public  void EnviarMensaje(string Mensaje)
{

    Console.WriteLine($"{Nombre}BIENVENIDO A TU COMPU");
}
}