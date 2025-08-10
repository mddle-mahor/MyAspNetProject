using project2.Models;
using project2.Models.Context;
using project2.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace project2.Services
{
    public class LinksService : ILinksService
    {
        private MahoorContext _context;
        public LinksService(MahoorContext context)
        {
            _context = context;
        }
        public int AddLink(Link link)
        {
            _context.Add(link);
            _context.SaveChanges();
            return link.LinkId;
        }

        public bool DeleteLink(Link link)
        {
            try
            {
                _context.Remove(link);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public Link FindLinkById(int linkId)
        {
            return _context.links.Find(linkId);
        }

        public List<Link> ShowAllLink()
        {
            return _context.links.ToList();
        }

        public bool UpdateLink(Link link)
        {
            try
            {
                _context.links.Update(link);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
