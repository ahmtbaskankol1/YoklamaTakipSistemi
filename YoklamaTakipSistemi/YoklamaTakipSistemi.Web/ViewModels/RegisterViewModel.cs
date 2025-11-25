using System.ComponentModel.DataAnnotations;
using YoklamaTakipSistemi.Core.Enums;

namespace YoklamaTakipSistemi.Web.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ad Soyad zorunludur")]
        [Display(Name = "Ad Soyad")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Öðrenci No")]
        [StringLength(20)]
        public string? OgrenciNo { get; set; }

        [Required(ErrorMessage = "Kullanýcý tipi seçmelisiniz")]
        [Display(Name = "Kullanýcý Tipi")]
        public UserType UserType { get; set; }

        [Required(ErrorMessage = "Þifre zorunludur")]
        [StringLength(100, ErrorMessage = "Þifre en az {2} karakter olmalýdýr", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Þifre")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Þifre Tekrar")]
        [Compare("Password", ErrorMessage = "Þifreler eþleþmiyor")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}