using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OODrills
{
    public class Car
    {
        public string Brand;

        private string _owner;
        public string Owner { get => _owner; set
            {
                RemainingOwnerChanges--;
                if (int.IsNegative(RemainingOwnerChanges))
                {
                    RemainingOwnerChanges++;
                    throw new InvalidOperationException();
                }
                else _owner = value;
            }
        }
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

        public Car(string brand, string owner, int maxOwnerChanges) : this(brand)
        {
            if (int.IsNegative(maxOwnerChanges))
            {
                throw new ArgumentOutOfRangeException();
            }

            this._maxOwnerChanges = maxOwnerChanges;
            RemainingOwnerChanges = _maxOwnerChanges + 1;

            this.Owner = owner;
        }

        public void Drive(int km)
        {
            Mileage += km;
            TotalKilometers += km;
        }
    }
}
