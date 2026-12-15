using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Interface.Ex002.Devices
{
    class ComboDevice : Device, IScanner, IPrinter
    {
        public override void ProcessDoc(string document)
        {
            Console.WriteLine("Combodevice processing: " + document);
        }

        public string Scan()
        {
            return "Combodevice scan result";
        }

        public void Print(string document)
        {
            Console.WriteLine("ComboDevice print " + document);
        }
    }
}