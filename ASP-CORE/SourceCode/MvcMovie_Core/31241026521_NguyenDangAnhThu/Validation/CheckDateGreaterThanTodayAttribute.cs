
using System.ComponentModel.DataAnnotations;

namespace _31241026521_NguyenDangAnhThu.Validation;

public class CheckDateGreaterThanTodayAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value == null)
        {
            return ValidationResult.Success;
        }

        if (value is not DateTime dt)
        {
            return new ValidationResult(
                ErrorMessage ?? "Ngày phát hành không hợp lệ");
        }

        if (dt.Date >= DateTime.Today)
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(
            ErrorMessage ?? "Dữ liệu ngày phải lớn hơn hoặc bằng ngày hôm nay");
    }
}
