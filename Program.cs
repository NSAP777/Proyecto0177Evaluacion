using System;

class program
{
    static void Main(string[] args)
    {
        Computadora Maquina = new Computadora();
        Maquina.Nombre = "ALEX";
        Maquina.Prender();
        Maquina.Apagar();
        Maquina.EnviarMensaje("BIENVENIDO perro hp");

    }
}