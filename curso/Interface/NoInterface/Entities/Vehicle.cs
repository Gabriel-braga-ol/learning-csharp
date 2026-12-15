using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Interface.NoInterface.Entities
{
    class Vehicle
    {
        public string Model { get; set; }

        public Vehicle(string model)
        {
            Model = model;
        }
    }
}
