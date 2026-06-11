using System.ComponentModel.DataAnnotations;

namespace MtbBikeShop.Web.Models
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Будь ласка, вкажіть ваше ПІБ")]
        [StringLength(100, ErrorMessage = "Ім'я надто довге")]
        [Display(Name = "ПІБ Отримувача")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Номер телефону обов'язковий для зв'язку")]
        [Phone(ErrorMessage = "Некоректний формат номера телефону")]
        [Display(Name = "Контактний телефон")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть адресу для доставки (Місто, Нова Пошта / Вулиця)")]
        [StringLength(255, ErrorMessage = "Адреса надто довга")]
        [Display(Name = "Адреса доставки")]
        public string DeliveryAddress { get; set; } = string.Empty;
    }
}