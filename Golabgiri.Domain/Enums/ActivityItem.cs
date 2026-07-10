using System.ComponentModel.DataAnnotations;

namespace Golabgiri.Domain.Enums;

public enum ActivityItem
{
    [Display(Name = "تراکنش")]
    Transaction = 1,
    [Display(Name = "تولید")]
    Production = 2,
}