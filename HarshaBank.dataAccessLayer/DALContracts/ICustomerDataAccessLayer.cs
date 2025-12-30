using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarshaBank.Entities;

namespace HarshaBank.dataAccessLayer.DALContracts
{
    /// <summary>
    /// Interface that representcustomer data access layer
    /// </summary>
   public interface ICustomerDataAccessLayer
    {
        /// <summary>
        /// Returns allthe existing customers
        /// </summary>
        /// <returns></returns>
        /// 
        List<Customer> GetCustomers();

        /// <summary>
        /// return the set of customer that matches with specific criteria
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        List<Customer> GetCustomersByCondition(Predicate<Customer>predicate);


        /// <summary>
        /// Add new customer that exsting in the list
        /// </summary>
        /// <param name="customer">the customer object to add</param>
        /// <returns>
        /// which return true is customer added sucsessfully
        /// </returns>
        Guid AddCustomer(Customer customer);

        /// <summary>
        /// updated the exsisting customer
        /// </summary>
        /// <param name="customerId">Customer objetc contains customer details to updated</param>
        /// <returns>return true that customer updated sucssfully</returns>
        bool UpdateCustomer(Customer customer);
        
        /// <summary>
        /// Delete the exsiting custoemr
        /// </summary> deleted the exsiting customer
        /// <param name="customerId">Customer Id to deleted</param>
        /// <returns> return true by deleting the customer</returns>
        bool DeleteCustomer(Guid customerId);
        

    }
}
