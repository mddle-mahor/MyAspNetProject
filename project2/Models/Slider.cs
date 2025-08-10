using System.ComponentModel.DataAnnotations;

namespace project2.Models
{
    public class Slider
    {
        [Key]
        public int sliderId { get; set; }


        [Display(Name = "عنوان اسلاید")]
        [Required(ErrorMessage = "وارد کردن {0} اجباری می باشد .")]
        [MinLength(10, ErrorMessage = "{0} نمیتواند کمتر از {1} باشد")]
        [MaxLength(300, ErrorMessage = "{0} نمیتواند بیشتر از {1} باشد")]
        public string Title { get; set; }


        [Display(Name = "توضیحات اسلاید")]
        [MaxLength(400)]
        public string Description { get; set; }
        [Display(Name = "لینک اسلاید")]
        [MaxLength(400)]
        public string Url { get; set; }

        [Display(Name = "مکان اسلایدر")]
        [MaxLength(20)]
        public string Place { get; set; }


        [Display(Name = "تصویر")]
        [MaxLength(50)]

        public string Image { get; set; }
    }
}
