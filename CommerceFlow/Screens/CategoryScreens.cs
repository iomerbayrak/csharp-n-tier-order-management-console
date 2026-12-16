using CommerceFlow.Business.Abstract;
using CommerceFlow.ConsoleUI.Helpers;
using CommerceFlow.Entities.Entities;

namespace CommerceFlow.ConsoleUI.Screens
{
    public class CategoryScreens
    {
        private readonly ICategoryService _categoryService;

        public CategoryScreens(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public void ShowCategories()
        {
            ConsoleDesign.WriteHeader("Kategori Listesi");

            List<Category> categories =
                _categoryService.GetAllCategories();

            if (categories.Count == 0)
            {
                ConsoleDesign.WriteInfo(
                    "Kayıtlı kategori bulunamadı.");

                ConsoleDesign.WaitForKey();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("  ---------------------------------------------");
            Console.WriteLine("  ID      KATEGORİ ADI");
            Console.WriteLine("  ---------------------------------------------");

            Console.ResetColor();

            foreach (Category category in categories)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"  {category.CategoryId,-8}");

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(category.CategoryName);
            }

            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  ---------------------------------------------");
            Console.ResetColor();

            ConsoleDesign.WriteSuccess(
                $"Toplam {categories.Count} kategori listelendi.");

            ConsoleDesign.WaitForKey();
        }

        public void ShowPlaceholder(string title)
        {
            ConsoleDesign.WriteHeader(title);

            ConsoleDesign.WriteInfo(
                "Bu işlemin geliştirilmesine daha sonra başlanacak.");

            ConsoleDesign.WaitForKey();
        }
        public void AddCategory()
        {
            ConsoleDesign.WriteHeader("Yeni Kategori Ekle");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  Kategori Adı: ");
            Console.ResetColor();

            string? categoryName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                ConsoleDesign.WriteError(
                    "Kategori adı boş bırakılamaz.");

                ConsoleDesign.WaitForKey();
                return;
            }

            Category category = new Category
            {
                CategoryName = categoryName.Trim()
            };

            _categoryService.AddCategory(category);

            ConsoleDesign.WaitForKey();
        }
        public void ShowCategoryDetail()
        {
            ConsoleDesign.WriteHeader("Kategori Detayı");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  Kategori ID: ");
            Console.ResetColor();

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int categoryId) || categoryId <= 0)
            {
                ConsoleDesign.WriteError(
                    "Geçerli bir kategori ID değeri giriniz.");

                ConsoleDesign.WaitForKey();
                return;
            }

            Category? category = _categoryService.GetCategoryById(categoryId);

            if (category == null)
            {
                ConsoleDesign.WriteError(
                    "Belirtilen ID değerine ait kategori bulunamadı.");

                ConsoleDesign.WaitForKey();
                return;
            }

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ---------------------------------------------");
            Console.WriteLine("                 KATEGORİ BİLGİLERİ");
            Console.WriteLine("  ---------------------------------------------");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  Kategori ID   : ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(category.CategoryId);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  Kategori Adı  : ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(category.CategoryName);

            Console.ResetColor();

            Console.WriteLine();

            ConsoleDesign.WriteSuccess(
                "Kategori bilgileri başarıyla getirildi.");

            ConsoleDesign.WaitForKey();
        }
        public void DeleteCategory()
        {
            ConsoleDesign.WriteHeader("Kategori Silme");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  Silinecek Kategori ID: ");
            Console.ResetColor();

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int categoryId) || categoryId <= 0)
            {
                ConsoleDesign.WriteError(
                    "Geçerli bir kategori ID değeri giriniz.");

                ConsoleDesign.WaitForKey();
                return;
            }

            Category? category = _categoryService.GetCategoryById(categoryId);

            if (category == null)
            {
                ConsoleDesign.WriteError(
                    "Silinecek kategori bulunamadı.");

                ConsoleDesign.WaitForKey();
                return;
            }

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ---------------------------------------------");
            Console.WriteLine("              SİLİNECEK KATEGORİ");
            Console.WriteLine("  ---------------------------------------------");
            Console.ResetColor();

            Console.WriteLine($"  Kategori ID  : {category.CategoryId}");
            Console.WriteLine($"  Kategori Adı : {category.CategoryName}");

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("  Bu kategoriyi silmek istediğinize emin misiniz? (E/H): ");
            Console.ResetColor();

            string? confirmation = Console.ReadLine();

            if (!string.Equals(confirmation?.Trim(), "E",
                StringComparison.OrdinalIgnoreCase))
            {
                ConsoleDesign.WriteInfo(
                    "Kategori silme işlemi iptal edildi.");

                ConsoleDesign.WaitForKey();
                return;
            }

            try
            {
                _categoryService.DeleteCategory(categoryId);
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException)
            {
                ConsoleDesign.WriteError(
                    "Kategori silinemedi. İlişkili ürün kayıtları bulunuyor olabilir.");
            }

            ConsoleDesign.WaitForKey();
        }
        public void UpdateCategory()
        {
            ConsoleDesign.WriteHeader("Kategori Güncelleme");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  Güncellenecek Kategori ID: ");
            Console.ResetColor();

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int categoryId) || categoryId <= 0)
            {
                ConsoleDesign.WriteError(
                    "Geçerli bir kategori ID değeri giriniz.");

                ConsoleDesign.WaitForKey();
                return;
            }

            Category? category = _categoryService.GetCategoryById(categoryId);

            if (category == null)
            {
                ConsoleDesign.WriteError(
                    "Güncellenecek kategori bulunamadı.");

                ConsoleDesign.WaitForKey();
                return;
            }

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  ---------------------------------------------");
            Console.WriteLine("             MEVCUT KATEGORİ BİLGİLERİ");
            Console.WriteLine("  ---------------------------------------------");
            Console.ResetColor();

            Console.WriteLine($"  Kategori ID  : {category.CategoryId}");
            Console.WriteLine($"  Kategori Adı : {category.CategoryName}");

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  Yeni Kategori Adı: ");
            Console.ResetColor();

            string? newCategoryName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(newCategoryName))
            {
                ConsoleDesign.WriteError(
                    "Yeni kategori adı boş bırakılamaz.");

                ConsoleDesign.WaitForKey();
                return;
            }

            string oldCategoryName = category.CategoryName;

            category.CategoryName = newCategoryName.Trim();

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  -------- GÜNCELLEME ÖZETİ --------");
            Console.ResetColor();

            Console.WriteLine($"  Eski Kategori Adı : {oldCategoryName}");
            Console.WriteLine($"  Yeni Kategori Adı : {category.CategoryName}");

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  Değişiklikleri kaydetmek istiyor musunuz? (E/H): ");
            Console.ResetColor();

            string? confirmation = Console.ReadLine();

            if (!string.Equals(
                confirmation?.Trim(),
                "E",
                StringComparison.OrdinalIgnoreCase))
            {
                ConsoleDesign.WriteInfo(
                    "Kategori güncelleme işlemi iptal edildi.");

                ConsoleDesign.WaitForKey();
                return;
            }

            _categoryService.UpdateCategory(category);

            ConsoleDesign.WaitForKey();
        }
    }
}
