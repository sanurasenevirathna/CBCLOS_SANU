using CBCFLOS_Backend.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace CBCFLOS_Backend.Models.Configuration
{
    public class SecondOpinionAmount
    {
        [Key]
        public int secondOpinionId { get; set; }
        [Range(0, 999999999.99)]
        [Required(ErrorMessage = "Amount is required")]
        public decimal SecondOpinionAmt { get; set; }

        [Required(ErrorMessage = "Effective Date is required")]
        [DataType(DataType.Date)]
        public string? EffectiveDate { get; set; }

        [Required]
        public int Status { get; set; }
        public string? Remark { get; set; }
        public UserAudit? userAudit { get; set; }
    }
}
