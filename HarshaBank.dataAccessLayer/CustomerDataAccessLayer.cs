using System;
using System.Collections.Generic;
using HarshaBank.Entities;
using HarshaBank_Exception;
using HarshaBank.dataAccessLayer.DALContracts;
using System.ComponentModel.Design;
namespace HarshaBank.dataAccessLayer
{
    /// <summary>
    /// Repesent  DAL for bank cutomers
    /// </summary>
    public class CustomerDataAccessLayer : ICustomerDataAccessLayer
    {
        #region fields
       private static List<Customer>_customers;
        #endregion

        #region Constructor
        static CustomerDataAccessLayer()
        {
            _customers = new List<Customer>();
        }
        #endregion

        #region Proprties
        private static List<Customer>Customers
        {
            set => _customers = value;
            get => _customers;
        }
        #endregion

        /// <summary>
        /// return the all exsting customers
        /// </summary>
        /// <returns></returns>
        #region Method
        public List<Customer> GetCustomers()
        {
            try
            {
                List<Customer> customersList = new List<Customer>();

                Customers.ForEach(item => customersList.Add(item.Clone() as Customer));
                return customersList;
            }
            catch(CustomerException)
            {
                throw;
            }
            catch (Exception )
            {
                throw ;
            }
        }
        

        
        public List<Customer>GetCustomersByCondition(Predicate<Customer> predicate)
        {
            try
            {
                //Creating new customer list
                List<Customer> customersList = new List<Customer>();

                //filter the collection
                List<Customer> FiltereCustomers = Customers.FindAll(predicate);

                //copy all cutomers from source collection int new customer list
              FiltereCustomers.ForEach(item => customersList.Add(item.Clone() as Customer));
                return customersList;
            }
            catch(CustomerException)
            {
                throw;
            }
            catch (Exception )
            {
                throw ;
            }
     


            
        }
        /// <summary>
        /// Add new customers to exsiting list
        /// </summary>
        /// <param name="customer">Customer object to add</param>
        /// <returns>return the new guid newly created customer id</returns>
        public Guid AddCustomer(Customer customer)
        {
            try
            {
                //genrate new GUId
                customer.CustomerID = Guid.NewGuid();
                Customers.Add(customer);
                return customer.CustomerID;
            }
            catch(CustomerException)
            {
                throw;
            }
            catch(Exception)
            {
                throw;
            }

        }

        public bool UpdateCustomer(Customer customer)
        {
            try
            {


                Customer existingCustomer = Customers.Find(item => item.CustomerID == customer.CustomerID);
                if (existingCustomer != null)
                {
                    existingCustomer.CustomerCode = customer.CustomerCode;
                    existingCustomer.CustomerName = customer.CustomerName;
                    existingCustomer.Address = customer.Address;
                    existingCustomer.City = customer.City;
                    existingCustomer.Country = customer.Country;
                    existingCustomer.LandMark = customer.LandMark;
                    return true;//indicated customer updated
                } 
                else
                {
                    return false;
                }


                
            }
            catch(CustomerException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }

            

           
        }

        public bool DeleteCustomer(Guid customerID)
        {
            try
            {
                if (Customers.RemoveAll(item => item.CustomerID == customerID) > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (CustomerException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion




    }
}
