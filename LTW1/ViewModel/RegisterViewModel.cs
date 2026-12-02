using System.ComponentModel.DataAnnotations;

namespace LTW1.ViewModel
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage="Vui lòng nhập họ tên")]
        public string FullName { get; set; } = string.Empty;
        
        [Required(ErrorMessage ="Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage ="Vui lòng nhập mật khẩu")]
        [StringLength(50, MinimumLength =8, ErrorMessage ="Mật khẩu tối thiểu 8 ký tự")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
       
        
        [Required(ErrorMessage ="Vui lòng nhập lại mật khẩu")]
        [Compare("Password", ErrorMessage ="Mật khẩu không khớp")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
