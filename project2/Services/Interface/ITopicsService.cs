using project2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project2.Services.Interface
{
    public interface ITopicsService
    {
        public List<Topic> showByCategoryId(int CategoryId);

        public int AddTopic(Topic topic);
        public bool DeleteTopic(Topic topic);
        public Topic FindTopicById(int TopicId);
        public List<Topic> ShowAllTopic();
        public bool UpdateTopic(Topic topic);
    }
}
