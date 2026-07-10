using System.ComponentModel.DataAnnotations;

namespace Golabgiri.Domain.Enums;

public enum CustomerType
{
    [Display(Name ="شخص")]
    person=1,
    [Display(Name ="شرکت")]
    company=2
}