using Microsoft.AspNetCore.Mvc;
using pasteBin.Models;
using pasteBin.Repositories;

namespace pasteBin.Controllers
{
    public class CopyController : Controller
    {
        private readonly ItemRepository _itemRepository;

        public CopyController(ItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        public class PublishRequest
        {
            public string? Html { get; set; }
            public string? Image { get; set; }
            /// <summary>One of the <see cref="Expiration.Options"/> keys; defaults to 1 hour.</summary>
            public string? Expiration { get; set; }
            /// <summary>"light" or "dark": the theme the paste is shown in; defaults to light.</summary>
            public string? Theme { get; set; }
        }

        [HttpPost]
        public IActionResult Publish([FromBody] PublishRequest? request)
        {
            // Empty or malformed JSON body: the binder leaves request null.
            if (request == null || !ModelState.IsValid) return BadRequest("The request body must be a JSON object.");

            if (string.IsNullOrWhiteSpace(request.Html) && string.IsNullOrEmpty(request.Image))
                return BadRequest("A paste needs text or an image.");

            var item = new Item
            {
                Text = request.Html,
                Ip = HttpContext.Connection.RemoteIpAddress?.ToString(),
                Image = request.Image,
                Description = string.Empty // reserved
            };

            item.ExpiresAt = Models.Expiration.ExpiresAt(request.Expiration ?? Models.Expiration.Default, item.Date);
            if (item.ExpiresAt == null) return BadRequest($"Unknown expiration '{request.Expiration}'.");

            item.Theme = request.Theme ?? Models.Theme.Light;
            if (!Models.Theme.IsValid(item.Theme)) return BadRequest($"Unknown theme '{request.Theme}'.");

            return Json(_itemRepository.Add(item));
        }

        public IActionResult Paste(string id)
        {
            ViewBag.Layout = "_NoLayout";

            var now = DateTime.Now;
            // Expired pastes are hidden at once, even before the cleanup job deletes them.
            var item = _itemRepository.GetAll().FirstOrDefault(x => x.Id == id && (x.ExpiresAt == null || x.ExpiresAt > now));
            if (item == null) return View("Paste");

            // A paste is shown in the theme it was written in (older pastes: light).
            ViewBag.Theme = Models.Theme.IsValid(item.Theme) ? item.Theme : Models.Theme.Light;
            ViewBag.IsHtml = false;
            ViewBag.Text = item.Text;

            var htmlTags = new List<string> { "<html>", "<body>", "<head>", "</html>", "</body>", "</head>" };
            if (!string.IsNullOrEmpty(item.Text) && htmlTags.All(x => item.Text.Contains(x)))
            {
                ViewBag.IsHtml = true;
                ViewBag.Layout = "_TrueHtml";
                return View("Paste");
            }

            ViewBag.Image = item.Image;

            return View("Paste");
        }

    }
}
