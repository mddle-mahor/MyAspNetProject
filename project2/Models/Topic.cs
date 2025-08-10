using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project2.Models
{
    public class Topic
    {
        [Key]
        public int TopicId { get; set; }

        [Display(Name = "عنوان تاپیک")]
        [MaxLength(200)]
        public string TopicTitle { get; set; }

        [Display(Name = "توضیحات")]
        public string TopicDescription { get; set; }

        [Display(Name = "تصویر")]
        [MaxLength(150)]
        public string TopicImage { get; set; }


        [Display(Name = "تعداد نمایش ")]
        public int TopicView { get; set; } = 0;

        [Display(Name = "تاریخ درج")]
        public DateTime TopicRegisterdate { get; set; }


        public int CategoryId { get; set; }

        //relation
        [ForeignKey("CategoryId")]
        public Category category { get; set; }

    }
}
