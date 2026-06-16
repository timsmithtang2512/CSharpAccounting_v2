/*
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Text_record_demo_v2
{
    class Transaction
    {
    }
}
 */
using System;

namespace AccountingSystem
{
    public class Transaction
    {
        public DateTime Date { get; set; }

        public TransactionType Type { get; set; }

        public decimal Amount { get; set; }

        public string Category { get; set; }

        public string Remark { get; set; }
    }
}
