using System.ComponentModel.DataAnnotations;

namespace RequestApp.Models
{
    public class RequestModel
    {
        [Required(ErrorMessage = "Введите имя")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Введите возраст")]
        [Range(1, 120, ErrorMessage = "Некорректный возраст")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Введите Email")]
        [EmailAddress(ErrorMessage = "Некорректный формат Email")]
        public string Email { get; set; }

        public string Phone { get; set; }
        public string Comment { get; set; }
    }
}