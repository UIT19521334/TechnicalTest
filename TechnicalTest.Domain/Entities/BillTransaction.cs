using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalTest.Domain.Entities
{
    public class BillTransaction
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int BillId { get; set; }
        public int ProductId { get; set; }
        public string Description { get; set; }
        public int ProductTransactionHeadId { get; set; }
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }

        // Navigation Properties
        public virtual Bill Bill { get; set; }
        public virtual ProductService Product { get; set; }
        public virtual ICollection<BillTransactionTax> BillTransactionTaxes { get; set; }
    }
}
