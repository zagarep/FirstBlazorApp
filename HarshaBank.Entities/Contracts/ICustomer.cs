using System;
namespace HarshaBank.Entities.Contracts
{
    /// <summary>
    /// Represent the Customer Entity
    /// </summary>
    public class ICustomer
    {
        #region properties
        Guid CustomerID { get; set; }
        long CustomerCode { get; set; }
        string CustomerName { get; set; }
        string Address { get; set; }
        string LandMark { get; set; }
        string city { get; set; }
        string country { get; set; }
        string Mobile { get; set; }
        #endregion
    }

}
