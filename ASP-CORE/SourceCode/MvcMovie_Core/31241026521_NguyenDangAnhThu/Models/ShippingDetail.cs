
using System;
using System.ComponentModel.DataAnnotations;

namespace _31241026521_NguyenDangAnhThu.Models;

public class ShippingDetail
{
    public int ID { get; set; }

    [Display(Name = "Tên")]
    [Required]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Địa chỉ")]
    [Required]
    public string Address { get; set; } = string.Empty;

    [Display(Name = "Email")]
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Mobile")]
    [Required]
    [Phone]
    public string Mobile { get; set; } = string.Empty;

    [Display(Name = "Ngày giao")]
    [DataType(DataType.Date)]
    [DisplayFormat(
        DataFormatString = "{0:yyyy-MM-dd}",
        ApplyFormatInEditMode = true)]
    public DateTime ReleaseDate { get; set; }
}
