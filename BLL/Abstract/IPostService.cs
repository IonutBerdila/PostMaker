using DataContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Abstract
{
    public interface IPostService
    {
        IList<PostDto> GetPosts();

        void CreatePost(PostDto post);
    }
}
