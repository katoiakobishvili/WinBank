using System.ComponentModel.DataAnnotations.Schema;

namespace WinBank.Core.Models
{
    public class Transaction : Base
    {
        public string From { get; set; }
        public string To { get; set; }
        public int TransferFromAccountId { get; set; }
        public int TransferToAccountId { get; set; }

        [ForeignKey(nameof(TransferFromAccountId))]
        public Account TransferFromAccount { get; set; }

        [ForeignKey(nameof(TransferToAccountId))]
        public Account TransferToAccount { get; set; }

        public string Comment { get; set; }
        public decimal Amount { get; set; }
        public string VAL { get; set; } = "GEL";
        public DateTime CreatedOn { get; set; } = DateTime.Now;
    }
}