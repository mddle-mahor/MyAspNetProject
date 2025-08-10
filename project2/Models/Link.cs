using System;
using System.ComponentModel.DataAnnotations;

namespace project2.Models
{
    public class Link
    {
        [Key]
        public int LinkId { get; set; }

        [Display(Name = "عنوان لینک")]
        [MaxLength(200)]
        public string LinkTitle { get; set; }


        [Display(Name = "توضیحات لینک")]
        [MaxLength(200)]
        public string LinkDescription { get; set; }


        [Display(Name = "آدرس لینک")]
        [MaxLength(200)]
        public string LinkUrl { get; set; }



        [Display(Name = "بازدید لینک")]
        
        public int LinkView { get; set; } = 0;

        [Display(Name = "تاریخ درج")]
        public DateTime LinkdateTime { get; set; }
     
    }
}
