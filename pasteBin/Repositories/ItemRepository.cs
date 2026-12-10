using pasteBin.Models;

namespace pasteBin.Repositories
{
    public class ItemRepository : EntityFrameworkRepository<Item>
    {
        public ItemRepository(PasteBinContext context) : base(context) { }
    }
}
