using project2.Models;
using System.Collections.Generic;

namespace project2.Services.Interface
{
    public interface ILinksService
    {
        public int AddLink(Link link);
        public bool DeleteLink(Link link);
        public Link FindLinkById(int linkId);
        public List<Link> ShowAllLink();
        public bool UpdateLink(Link link);

    }
}
