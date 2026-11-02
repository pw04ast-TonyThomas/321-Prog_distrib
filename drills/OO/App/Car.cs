using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OODrills
{
    public class Car
    {
        public string Brand;
        public string Owner { get; set {
                RemainingOwnerChanges--; 
                if (int.IsNegative(RemainingOwnerChanges)) throw new InvalidOperationException(); 
            } }
        private int _maxOwnerChanges;

        public int Mileage;
        public int RemainingOwnerChanges;

        public static int Count;
        public static int TotalKilometers;

        public Car(string brand)
        {
            this.Brand = brand;

            Count++;
        }

        public Car(string brand, string owner, int maxOwnerChanges)
        {
            if (int.IsNegative(maxOwnerChanges))
            {
                throw new ArgumentOutOfRangeException();
            }

            this.Brand = brand;
            this.Owner = owner;
            this._maxOwnerChanges = maxOwnerChanges;
            RemainingOwnerChanges = _maxOwnerChanges;

            Count++;
        }

        public void Drive(int km)
        {
            Mileage += km;
            TotalKilometers += km;
        }
    }
}
