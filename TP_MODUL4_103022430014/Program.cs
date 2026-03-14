using System;

class Program
{
    static void Main(string[] args)
    {
        KodePos kodePos = new KodePos();
        Console.WriteLine("Kode Pos Batununggal: " + kodePos.getKodePos("Batununggal"));

        DoorMachine pintu = new DoorMachine();
        pintu.BukaPintu();
        pintu.KunciPintu();
        Console.ReadLine();
    }
}