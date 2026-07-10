using System.ComponentModel.DataAnnotations;

namespace Golabgiri.Domain.Enums;

public enum TransactionType
{
    [Display(Name = "ورودی")]
    Input = 1,
    [Display(Name = "خروجی")]
    Output = 2,
    [Display(Name = "اول دوره")]
    BeginningPeriod = 3,
}