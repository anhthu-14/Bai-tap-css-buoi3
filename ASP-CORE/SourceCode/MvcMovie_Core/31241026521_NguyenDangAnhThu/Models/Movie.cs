
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using _31241026521_NguyenDangAnhThu.Validation;

namespace _31241026521_NguyenDangAnhThu.Models;

public class Movie
{
    public int ID { get; set; }

    [Display(Name = "Tiêu đề")]
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Tóm tắt")]
    [StringLength(int.MaxValue, MinimumLength = 3)]
    public string Summary { get; set; } = string.Empty;

    [Display(Name = "Ngày phát hành")]
    [DataType(DataType.Date)]
    [DisplayFormat(
        DataFormatString = "{0:yyyy-MM-dd}",
        ApplyFormatInEditMode = true)]
    [CheckDateGreaterThanTodayAttribute]
    public DateTime ReleaseDate { get; set; }

    [StringLength(10)]
    [Display(Name = "Thể loại")]
    public string Genre { get; set; } = string.Empty;

    [ForeignKey("GenreObj")]
    [GenreAttribute]
    public int? GenreID { get; set; }

    public virtual Genre GenreObj { get; set; }

    [Display(Name = "Giá")]
    [Range(5000, double.MaxValue)]
    [DisplayFormat(DataFormatString = "{0:0,000}")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Display(Name = "Xếp hạng")]
    [Range(1, 5)]
    public double Rated { get; set; }

    public string PicturePath { get; set; } = string.Empty;

    [NotMapped]
    [Display(Name = "Hình ảnh")]
    public IFormFile? PictureUpload { get; set; }
}
