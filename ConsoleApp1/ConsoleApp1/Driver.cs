using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class Driver
    {
        private string FullName;
        private string PhoneNumber;
        private string DriverId;

        public string FULLNAME
        {
            get
            {
                if (!(this.FullName == "") || (string.IsNullOrEmpty(this.FullName)))
                {

                    return this.FullName;

                }
                else
                {
                    string result = "please enter a valid name";
                    return result;
                }
            }
            set
            {
                if (!(this.FullName == "") || (string.IsNullOrEmpty(this.FullName))) { this.FullName = value; }

            }

        }
        public string PHONENUMBER
        {
            get
            {
                if (!(this.PhoneNumber == "") || (string.IsNullOrEmpty(this.PhoneNumber)))
                {

                    return this.PhoneNumber;

                }
                else
                {
                    string result = "please enter a valid name";
                    return result;
                }
            }
            set
            {
                if (!(this.PhoneNumber == "") || (string.IsNullOrEmpty(this.PhoneNumber))) { this.PhoneNumber = value; }

            }
        }
        public string DRIVER_ID
        {
            get
            {
                if (!(this.DriverId == "") || (string.IsNullOrEmpty(this.DriverId)))
                {

                    return this.DriverId;

                }
                else
                {
                    string result = "please enter a valid name";
                    return result;
                }
            }
            set
            {
                if (!(this.DriverId == "") || (string.IsNullOrEmpty(this.DriverId))) { this.DriverId = value; }

            }
        }
    }
}