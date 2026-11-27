
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241026521_NguyenDangAnhThu.Data;
using _31241026521_NguyenDangAnhThu.Models;
using _31241026521_NguyenDangAnhThu.Extension;

namespace _31241026521_NguyenDangAnhThu.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        private const string CartKey = "HoaDon";
        private const string DefaultImage = "/images/no-image.jpg";
        private const long MaxImageSize = 5 * 1024 * 1024;

        private static readonly string[] AllowedExtensions =
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp"
        };

        public MoviesController(
            ApplicationDbContext context,
            IWebHostEnvironment env,
            IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        // Lưu ảnh vào wwwroot/images
        private async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            if (file.Length > MaxImageSize)
                throw new InvalidOperationException(
                    "Ảnh không được vượt quá 5 MB.");

            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException(
                    "Chỉ chấp nhận ảnh JPG, JPEG, PNG, GIF hoặc WEBP.");

            var webRoot = _env.WebRootPath
                ?? Path.Combine(_env.ContentRootPath, "wwwroot");

            var folder = Path.Combine(webRoot, "images");

            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + extension;
            var filePath = Path.Combine(folder, fileName);

            await using (var stream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write))
            {
                await file.CopyToAsync(stream);
            }

            return "/images/" + fileName;
        }

        private void LoadGenres(int? selectedId = null)
        {
            ViewData["GenreID"] = new SelectList(
                _context.Genres.OrderBy(g => g.Name),
                "ID",
                "Name",
                selectedId);
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var movies = await _context.Movies
                .Include(m => m.GenreObj)
                .OrderByDescending(m => m.ID)
                .ToListAsync();

            return View(movies);
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            LoadGenres();
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Title,Summary,ReleaseDate,GenreID,Price,Rated,PictureUpload")]
            Movie movie)
        {
            if (!ModelState.IsValid)
            {
                LoadGenres(movie.GenreID);
                return View(movie);
            }

            try
            {
                movie.PicturePath =
                    await SaveImageAsync(movie.PictureUpload)
                    ?? DefaultImage;

                _context.Movies.Add(movie);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm phim thành công.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    "Không thể lưu phim hoặc ảnh: " + ex.Message);

                LoadGenres(movie.GenreID);
                return View(movie);
            }
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            LoadGenres(movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ID,Title,Summary,ReleaseDate,GenreID,Price,Rated")]
            Movie input,
            IFormFile? PictureUpload)
        {
            if (id != input.ID)
                return NotFound();

            if (!ModelState.IsValid)
            {
                LoadGenres(input.GenreID);
                return View(input);
            }

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            try
            {
                movie.Title = input.Title;
                movie.Summary = input.Summary;
                movie.ReleaseDate = input.ReleaseDate;
                movie.GenreID = input.GenreID;
                movie.Price = input.Price;
                movie.Rated = input.Rated;

                var newImagePath = await SaveImageAsync(PictureUpload);

                if (!string.IsNullOrEmpty(newImagePath))
                {
                    movie.PicturePath = newImagePath;
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật phim thành công.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    "Không thể cập nhật phim: " + ex.Message);

                LoadGenres(input.GenreID);
                return View(input);
            }
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null)
                return NotFound();

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
                return NotFound();

            // Không xóa phim đã được sử dụng trong hóa đơn
            bool hasOrder = await _context.ChiTietHoaDons
                .AnyAsync(x => x.MaMovie == id);

            if (hasOrder)
            {
                TempData["Error"] =
                    "Không thể xóa phim đã có trong đơn hàng.";

                return RedirectToAction(nameof(Index));
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa phim thành công.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Movies/AddToCart/5
        public IActionResult AddToCart(int id)
        {
            var movie = _context.Movies
                .FirstOrDefault(x => x.ID == id);

            if (movie == null)
                return NotFound();

            var cart = HttpContext.Session.Get<HoaDon>(CartKey)
                ?? new HoaDon();

            var detail = cart.ChiTietHoaDons
                .FirstOrDefault(x => x.MaMovie == id);

            if (detail == null)
            {
                detail = new ChiTietHoaDon
                {
                    MaMovie = id,
                    MovieObj = movie,
                    SoLuong = 1
                };

                cart.ChiTietHoaDons.Add(detail);
            }
            else
            {
                detail.SoLuong++;
            }

            cart.TongTien = cart.ChiTietHoaDons
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            HttpContext.Session.Set(CartKey, cart);

            return View("AddToCart", cart);
        }

        // Xóa phim khỏi giỏ hàng
        public IActionResult RemoveFromCart(int maMovies)
        {
            var cart = HttpContext.Session.Get<HoaDon>(CartKey)
                ?? new HoaDon();

            var detail = cart.ChiTietHoaDons
                .FirstOrDefault(x => x.MaMovie == maMovies);

            if (detail != null)
                cart.ChiTietHoaDons.Remove(detail);

            cart.TongTien = cart.ChiTietHoaDons
                .Where(x => x.MovieObj != null)
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            HttpContext.Session.Set(CartKey, cart);

            return View("AddToCart", cart);
        }

        // GET: Movies/Checkout
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.Get<HoaDon>(CartKey);

            if (cart == null || cart.ChiTietHoaDons.Count == 0)
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction(nameof(Index));
            }

            return View(new ShippingDetail());
        }

        // POST: Movies/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(ShippingDetail detail)
        {
            var cart = HttpContext.Session.Get<HoaDon>(CartKey);

            if (cart == null || cart.ChiTietHoaDons.Count == 0)
            {
                ModelState.AddModelError(
                    "",
                    "Giỏ hàng của bạn đang trống.");

                return View(detail);
            }

            if (!ModelState.IsValid)
                return View(detail);

            var movieIds = cart.ChiTietHoaDons
                .Select(x => x.MaMovie)
                .Distinct()
                .ToList();

            var movies = await _context.Movies
                .Where(x => movieIds.Contains(x.ID))
                .ToDictionaryAsync(x => x.ID);

            if (movies.Count != movieIds.Count)
            {
                ModelState.AddModelError(
                    "",
                    "Một số phim trong giỏ hàng không còn tồn tại.");

                return View(detail);
            }

            var order = new HoaDon
            {
                NgayLap = DateTime.Now,
                TongTien = 0
            };

            foreach (var item in cart.ChiTietHoaDons)
            {
                var movie = movies[item.MaMovie];

                order.TongTien += movie.Price * item.SoLuong;

                order.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MaMovie = movie.ID,
                    SoLuong = item.SoLuong
                });
            }

            detail.ReleaseDate = DateTime.Today;

            _context.HoaDons.Add(order);
            _context.ShippingDetails.Add(detail);

            await _context.SaveChangesAsync();

            // Gửi email thông báo nếu đã cấu hình thông tin SMTP
            var gmail = _config["Email:Address"];
            var appPassword = _config["Email:AppPassword"];

            if (!string.IsNullOrWhiteSpace(gmail) &&
                !string.IsNullOrWhiteSpace(appPassword))
            {
                var body = new StringBuilder();

                body.AppendLine("<h3>Đơn hàng mới</h3><ul>");

                foreach (var item in cart.ChiTietHoaDons)
                {
                    var movie = movies[item.MaMovie];

                    body.AppendLine(
                        $"<li>{item.SoLuong} x " +
                        $"{System.Net.WebUtility.HtmlEncode(movie.Title)} " +
                        $"- {(movie.Price * item.SoLuong):N0}</li>");
                }

                body.AppendLine("</ul>");
                body.AppendLine(
                    $"<p>Tổng tiền: {order.TongTien:N0}</p>");

                body.AppendLine(
                    $"<p>Người nhận: " +
                    $"{System.Net.WebUtility.HtmlEncode(detail.Name)}</p>");

                await EmailServiceNew.SendMailGoogleSmtp(
                    gmail,
                    detail.Email,
                    "New order submitted!",
                    body.ToString(),
                    gmail,
                    appPassword);
            }

            HttpContext.Session.Remove(CartKey);

            return View("CheckoutCompleted");
        }
    }
}
