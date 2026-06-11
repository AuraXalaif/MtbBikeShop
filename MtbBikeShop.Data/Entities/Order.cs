using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MtbBikeShop.Data.Entities
{
    public enum OrderStatus
    {
        [Display(Name = "Новий")]
        New,
        [Display(Name = "В обробці")]
        Processing,
        [Display(Name = "Відправлено")]
        Shipped,
        [Display(Name = "Доставлено")]
        Delivered,
        [Display(Name = "Скасовано")]
        Cancelled
    }

    public class Order
    {
        public int Id { get; set; }

        public string? UserId { get; set; } 

        [Required(ErrorMessage = "Поле обов'язкове для заповнення")]
        [Display(Name = "ПІБ Отримувача")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Номер телефону обов'язковий")]
        [Phone(ErrorMessage = "Некоректний формат телефону")]
        [Display(Name = "Контактний телефон")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть адресу для доставки")]
        [Display(Name = "Адреса доставки")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalPrice { get; set; }

        public DateTime OrderDate { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.New;

        // --- НОВОЕ ПОЛЕ ДЛЯ ПРИЧИНЫ ОТМЕНЫ ---
        [Display(Name = "Примітка адміністратора")]
        public string? AdminNote { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}