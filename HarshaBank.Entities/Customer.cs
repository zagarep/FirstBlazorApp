using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using HarshaBank.Entities.Contracts;
using HarshaBank_Exception;

namespace HarshaBank.Entities
{
    /// <summary>
    /// represent the customer entity
    /// </summary>
    public class Customer : ICustomer, ICloneable
    {
        #region Private Fields

        //all fildes
        private Guid _customerID { get; set; }
        private long _customerCode { get; set; }
        private string _customerName { get; set; }
        private string _address { get; set; }
        private string _landMark { get; set; }
        private string _city { get; set; }
        private string _country { get; set; }
        private string _mobile { get; set; }
        #endregion

        #region public proprties

        //Properties

        /// <summary>
        /// it is the unique GUID for the Customer
        /// </summary>
        public Guid CustomerID { get => _customerID; set => _customerID = value; }


        /// <summary>
        /// it is the Autogenrated code for the customer
        /// </summary>
        public long CustomerCode
        {
            get => _customerCode;

            set
            {
                if (value > 0)
                {
                    _customerCode = value;
                }
                else
                {
                    throw new CustomerException("The customer code should be positive number");
                }
            }
        }

        /// <summary>
        /// it reperesent the customer name
        /// </summary>
        public string CustomerName
        {
            get => _customerName;
            set
            {
                if (value.Length <= 40 && string.IsNullOrEmpty(value) == false)
                {
                    _customerName = value;
                }
                else
                {
                    throw new CustomerException("Cutomer name should be not null and not more than 40 character");
                }
            }
        }

        /// <summary>
        ///  reperesent the customer Address
        /// </summary>
        public string Address { get => _address; set => _address = value; }
        /// <summary>
        ///  reperesent the customer LandMark
        /// </summary>
        public string LandMark { get => _landMark; set => _landMark = value; }

        /// <summary>
        ///  reperesent the customer city
        /// </summary>
        public string City { get => _city; set => _city = value; }
        /// <summary>
        ///  reperesent the customer Country
        /// </summary>
        public string Country { get => _country; set => _country = value; }

        /// <summary>
        ///  reperesent the customer mobile of 10 digit 
        /// </summary>
        public string Mobile
        {
            get => _mobile;
            set
            {
                if (value.Length == 10)
                {
                    _mobile = value;
                }
                else
                {
                    throw new CustomerException("Mobile number should be contain the 10 digit only");




                }
            }
        }
        #endregion

        #region  Method
        public object Clone()
        {
            return new Customer()
            {
                CustomerID = this.CustomerID,
                CustomerCode = this.CustomerCode,
                City = this.City,
                Country = this.Country,
                Mobile = this.Mobile,
                CustomerName = this.CustomerName,
                Address = this.Address,
                LandMark = this.LandMark,


            };

        }
        #endregion
    }
}

