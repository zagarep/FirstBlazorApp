using System;

namespace HarshaBank.Configaration
{
    /// <summary>
    /// Project level configration setting
    /// </summary>
    public static class Setting
    {
        /// <summary>
        /// Customer number start from 1001 and increamentsd by 1
        /// </summary>
        public static long BaseCustomerNo { get; set; } = 1000;
    }
}
