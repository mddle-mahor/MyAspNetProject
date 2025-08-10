using project2.Models;
using project2.Models.Context;
using project2.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project2.Services
{
    public class TopicsService : ITopicsService
    {
        private MahoorContext _context;
        public TopicsService(MahoorContext context)
        {
            _context = context;
        }

        public int AddTopic(Topic topic)
        {
            _context.Add(topic);
            _context.SaveChanges();
            return topic.TopicId;
       
        }

        public bool DeleteTopic(Topic topic)
        {
            try
            {
                _context.topics.Remove(topic);
                _context.SaveChanges();
                return true;
            }
            catch { return false; }

         }

        public Topic FindTopicById(int TopicId)
        {
            return _context.topics.Find(TopicId);
        }

        public List<Topic> ShowAllTopic()
        {
            return _context.topics.ToList();
        }

        public List<Topic> showByCategoryId(int CategoryId)
        {
            return _context.topics.Where(x => x.CategoryId == CategoryId).ToList();
            
        }

        public bool UpdateTopic(Topic topic)
        {
            _context.topics.Update(topic);
            _context.SaveChanges();
            return true;
        }

       
    }
}
