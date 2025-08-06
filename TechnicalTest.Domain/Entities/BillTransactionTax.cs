using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalTest.Domain.Entities
{
    public class BillTransactionTax
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int BillTransactionId { get; set; }
        public int TransactionHeadTaxId { get; set; }
        public string Name { get; set; }
        public decimal Rate { get; set; }

        // Navigation Properties
        public virtual BillTransaction BillTransaction { get; set; }
    }
}
