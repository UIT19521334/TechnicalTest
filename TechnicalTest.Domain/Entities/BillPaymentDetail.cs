using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalTest.Domain.Entities
{
    public class BillPaymentDetail
    {
        public int Id { get; set; }
        public int BillId { get; set; }
        public decimal Amount { get; set; }
    }
}
