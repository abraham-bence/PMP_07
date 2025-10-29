using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMP_07
{
    enum Status
    {
        Scheduled,
        Delayed,
        Canceled
    }
    internal class Flight
    {
        private string flightNumber;
        private string destination;
        private DateTime departure;
        private int delay; // perc
        private Status status;

        public Flight(string flightNumber, string destination, DateTime departure, int delay)
        {
            this.flightNumber = flightNumber;
            this.destination = destination;
            this.departure = departure;
            this.delay = delay;
            this.status = Status.Delayed;
        }

        public Flight(string flightNumber, string destination, DateTime departure)
        {
            this.flightNumber = flightNumber;
            this.destination = destination;
            this.departure = departure;
            this.delay = 0;
        }

        public string AllData()
        {
            string dataString = $"Flight {this.flightNumber} is ";
            if (status == Status.Scheduled)
            {
                dataString += $"on time. ({this.destination} {this.departure})";
            }
            else if (status == Status.Delayed)
            {
               
                dataString += $"is delayed by {this.delay} minutes. ({this.destination} {this.EstimatedDeparture()})";
            }


                return dataString;
        } 

        public DateTime EstimatedDeparture()
        {
            return this.Departure.AddMinutes(this.delay);
        }

        private void UpdateStatus(Status status)
        {
            this.status = status;
        }

        private void UpdateStatus()
        {
            if (this.delay == 0)
            {
                this.status = Status.Scheduled;
            }
            else
            {
                this.status = Status.Delayed;
            }
        }

        public void Cancel()
        {
            this.status = Status.Canceled;
        }

        public void Delay(int amount) // perc
        {
            this.delay = amount; //perc
            UpdateStatus();
        }

        public string FlightNumber { get => flightNumber; }
        public string Destination { get => destination; }
        public DateTime Departure { get => departure; }
        public int GetDelay { get => delay; }
        internal Status Status { get => status; }
    }



    
}
