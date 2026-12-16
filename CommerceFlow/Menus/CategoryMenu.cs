using CommerceFlow.ConsoleUI.Helpers;
using CommerceFlow.ConsoleUI.Screens;

namespace CommerceFlow.ConsoleUI.Menus
{
    public class CategoryMenu
    {
        private readonly CategoryScreens _categoryScreens;

        public CategoryMenu(CategoryScreens categoryScreens)
        {
            _categoryScreens = categoryScreens;
        }

        public void Show()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleDesign.WriteHeader("Kategori Yönetimi");

                ConsoleDesign.WriteMenuItem(
                    1, "Kategorileri Listele");

                ConsoleDesign.WriteMenuItem(
                    2, "Kategori Detayını Görüntüle");

                ConsoleDesign.WriteMenuItem(
                    3, "Yeni Kategori Ekle");

                ConsoleDesign.WriteMenuItem(
                    4, "Kategori Güncelle");

                ConsoleDesign.WriteMenuItem(
                    5, "Kategori Sil");

                ConsoleDesign.WriteMenuItem(
                    0, "Ana Menüye Dön");

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("  Seçiminiz: ");
                Console.ResetColor();

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        _categoryScreens.ShowCategories();
                        break;

                    case "2":
                        _categoryScreens.ShowCategoryDetail();
                        break;

                    case "3":
                        _categoryScreens.AddCategory();
                        break;

                    case "4":
                        _categoryScreens.UpdateCategory();
                        break;

                    case "5":
                        _categoryScreens.DeleteCategory();
                        break;

                    case "0":
                        isRunning = false;
                        break;

                    default:
                        ConsoleDesign.WriteError(
                            "Geçersiz seçim yaptınız.");

                        ConsoleDesign.WaitForKey();
                        break;
                }
            }
        }
    }
}
