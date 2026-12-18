using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace dethimau.Models;

[Table("TaiSan")]
public partial class TaiSan
{
    [Key]
    [Column("MaTS")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int MaTs { get; set; }

    public int MaLoai { get; set; }

    [Column("TenTS")]
    [StringLength(100)]
    [Required(ErrorMessage = "Ten khong dc de trong")]
    public string TenTs { get; set; } = null!;

    [Column(TypeName = "numeric(18, 0)")]
    [Range(1,2000,ErrorMessage ="phai nam trong khoang 1 den 2000 tr")]
    public decimal? NguyenGia { get; set; }

    [StringLength(100)]
    [Required(ErrorMessage = "file anh khong dc de trong")]
    [RegularExpression(
        @"(?i)^.+\.(jpg|jpeg|png|webp)$",
        ErrorMessage = "Anh phai co duoi .jpg, .jpeg, .png hoac .webp")]
    public string? Anh { get; set; }

    [ForeignKey("MaLoai")]
    [InverseProperty("TaiSans")]
    public virtual LoaiTaiSan MaLoaiNavigation { get; set; } = null!;
}
