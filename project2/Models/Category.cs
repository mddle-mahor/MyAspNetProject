using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace project2.Models
{
    public class 
        Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Display(Name = "عنوان دسته بندی")]
        [MaxLength(200)]
        public string CategoryTitle { get; set; }

        [Display(Name = "توضیحات دسته بندی")]
        [MaxLength(200)]

        public string CategoryDescription { get; set; }

        [Display(Name = "عکس دسته بندی")]
        [MaxLength(200)]
        public string CategoryImage { get; set; }





        //Relations
        public List<Topic> topics { get; set; }
    }
}
