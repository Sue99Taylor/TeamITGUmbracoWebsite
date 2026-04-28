using TeamITG.Interview.Models;
using TeamITG.Interview.Website.Web.ViewModels;
using Umbraco.Cms.Web.Common;

namespace TeamITG.Interview.Website.Web.Services
{
    public class WebsiteContentService : IWebsiteContentService
    {
        private const int ItemsPerPage = 5;
        private readonly IUmbracoHelperAccessor _helper;

        public WebsiteContentService(IUmbracoHelperAccessor umbracoHelperAccessor)
        {
            _helper = umbracoHelperAccessor;
        }
        public Task<PagedNewsList> GetNewsItems(int pageNumber)
        {
            UmbracoHelper umbHelper;
            IEnumerable<NewsPage> nodes = Enumerable.Empty<NewsPage>();
            int resultingPageNumber = Math.Max(1, pageNumber);

            if (_helper.TryGetUmbracoHelper(out umbHelper))
            {
                var allNodes = umbHelper.ContentAtRoot()
                    .SelectMany(n => n.DescendantsOfType(NewsPage.ModelTypeAlias).Select(n => (NewsPage)n)
                    );

                nodes = GetPageFromNodes(resultingPageNumber, ItemsPerPage, allNodes);
            }

            var vm = new PagedNewsList()
            {
                News = nodes,
                PageNumber = resultingPageNumber
            };
            return Task.FromResult(vm);

            static IEnumerable<NewsPage> GetPageFromNodes(int pageNumber, int itemsPerPage, IEnumerable<NewsPage> allNodes)
            {
                return allNodes
                    .Skip((pageNumber - 1) * itemsPerPage)
                    .Take(itemsPerPage);
            }
        }
    }
}
