using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace student_management_be_dotnet.ViewModels.Student;

public class StudentCreateViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ")]
    [StringLength(100, ErrorMessage = "Họ tối đa {1} ký tự")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên")]
    [StringLength(100, ErrorMessage = "Tên tối đa {1} ký tự")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    public long PhoneNumber { get; set; }

    [StringLength(255, ErrorMessage = "CCCD tối đa {1} ký tự")]
    public string? IdentificationNumber { get; set; }

    public string? Address { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    [StringLength(255, ErrorMessage = "Email tối đa {1} ký tự")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn lớp")]
    public long? ClassId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã học viên")]
    [StringLength(10, ErrorMessage = "Mã học viên tối đa {1} ký tự")]
    [Display(Name = "Mã học viên")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn ngày sinh")]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateOnly DateOfBirth { get; set; }

    public string? gender { get; set; }

    // Danh sách lớp để đổ vào <select>
    public IEnumerable<SelectListItem> ClassOptions { get; set; } = [];
}