using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PMP_07
{
    internal class GroundControl
    {
        private DateTime now;
        private List<Flight> flights = new List<Flight>();

        public GroundControl()
        {
            now = DateTime.Now;
        }

        public void DisplayFlightData()
        {
            foreach (Flight flight in flights)
            {
                Console.WriteLine(flight.AllData());
            }
            Console.WriteLine($"Avarage delay is {this.AvarageDelay()} minutes.");
        }

        private double AvarageDelay()
        {
            int count = 0;
            double sum = 0;
            foreach (Flight flight in flights)
            {
                if( flight.Status == Status.Delayed)
                {
                    sum += flight.GetDelay;
                    count++;
                }
            }
            if (sum == 0) { return 0; }
            return Math.Round(sum / count, 2);
            
        }

        public void AddFlight(Flight flight)
        {
            flights.Add(flight);
        }

    }
}
