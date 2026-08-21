using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinBank.Core.Models;

public class Account : Base
{
    public string AccountNo { get; set; }
    public string Name { get; set; }
    public decimal Balance { get; set; }
    public string Val { get; set; } = "GEL";
    public int UserId { get; set; }
    public List<Transaction>? SentTransactions { get; set; }
    public List<Transaction>? ReceivedTransactions { get; set; }
}
