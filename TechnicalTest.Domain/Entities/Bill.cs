using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalTest.Domain.Entities
{
    public class Bill
    {
        public int Id { get; set; }
        public Guid Guid { get; set; } = Guid.NewGuid();
        public int CompanyId { get; set; }
        public int HeadTransactionVendorId { get; set; }
        public int Status { get; set; } // Sẽ được thay bằng Enum
        public string InvoiceNo { get; set; }
        public string PoNumber { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Price { get; set; }
        public DateTime BillAt { get; set; }
        public DateTime DueAt { get; set; }
        public string Currency { get; set; }
        public string Notes { get; set; }
        public bool IsArchive { get; set; }
        public DateTime Created { get; set; }
        public DateTime? Deleted { get; set; }

        // Navigation Properties
        public virtual Company Company { get; set; }
        public virtual Vendor Vendor { get; set; }
        public virtual ICollection<BillTransaction> BillTransactions { get; set; } = new List<BillTransaction>();
        public virtual ICollection<BillPaymentDetail> BillPaymentDetails { get; set; } = new List<BillPaymentDetail>();
    }
}
