using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace OODrills
{
    public class Fleet
    {
        private List<Car> carList = new List<Car>();

        public Fleet()
        {

        }

        public void Add(Car car)
        {
            carList.Add(car);
        }

        public List<Car> CarsOf(string owner)
        {
            return carList.Where(car => car.Owner == owner).ToList();
        }

        public Car MostDriven()
        {
            return carList.MaxBy(car => car.Mileage);
        }

        public bool Contains(Car car)
        {
            return carList.Contains(car);
        }
    }
}
