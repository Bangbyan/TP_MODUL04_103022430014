using System;

class Program
{
    static void Main(string[] args)
    {
        KodePos kodePos = new KodePos();
        Console.WriteLine("Kode Pos Batununggal: " + kodePos.getKodePos("Batununggal"));
        Console.ReadLine();
    }
}