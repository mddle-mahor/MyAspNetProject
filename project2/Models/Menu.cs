using System;
using System.ComponentModel.DataAnnotations;

namespace project2.Models
{
    public class Menu
    {

        [Key]
       
       
        public int MenuId { get; set; }

        [Display(Name = "عنوان منو")]
        [MaxLength(200)]
        public string MenuTitle { get; set; }


        [Display(Name = "توضیحات منو")]
        [MaxLength(200)]
        public string Menudescription { get; set; }

        [Display(Name = "تصویر منو")]
        [MaxLength(200)]
        public string MenuImage { get; set; }

        [Display(Name = "ترتیب نمایش منو")]
        public byte MenuSort { get; set; } = 1;
    }
}
