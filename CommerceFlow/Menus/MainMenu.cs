using CommerceFlow.Business.Abstract;
using CommerceFlow.ConsoleUI.Helpers;

namespace CommerceFlow.ConsoleUI.Menus
{
    public class MainMenu
    {
        private readonly CategoryMenu _categoryMenu;
        private readonly CustomerMenu _customerMenu;
        private readonly ProductMenu _productMenu;     
        private readonly OrderMenu _orderMenu;
        private readonly ReportMenu _reportMenu;
        public MainMenu(CategoryMenu categoryMenu, CustomerMenu customerMenu,ProductMenu productMenu, OrderMenu orderMenu, ReportMenu reportMenu)
        {
            _categoryMenu = categoryMenu;
            _customerMenu = customerMenu;
            _productMenu = productMenu;
            _orderMenu = orderMenu;
            _reportMenu = reportMenu;
        }

        public void Show()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleDesign.WriteHeader("Ana Menü");

                ConsoleDesign.WriteMenuItem(1, "Ürün İşlemleri");
                ConsoleDesign.WriteMenuItem(2, "Kategori İşlemleri");
                ConsoleDesign.WriteMenuItem(3, "Müşteri İşlemleri");
                ConsoleDesign.WriteMenuItem(4, "Sipariş İşlemleri");
                ConsoleDesign.WriteMenuItem(5, "Raporlar");
                ConsoleDesign.WriteMenuItem(0, "Çıkış");

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("  Seçiminiz: ");
                Console.ResetColor();

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        _productMenu.Show();
                        break;

                    case "2":
                        _categoryMenu.Show();
                        break;

                    case "3":
                        _customerMenu.Show();
                        break;

                    case "4":
                        _orderMenu.Show();
                        break;

                    case "5":
                        _reportMenu.Show();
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

            Console.Clear();

            ConsoleDesign.WriteSuccess(
                "CommerceFlow uygulamasından çıkış yapıldı.");
        }

        private void ShowPlaceholder(string title)
        {
            ConsoleDesign.WriteHeader(title);

            ConsoleDesign.WriteInfo(
                "Bu bölümün işlemleri daha sonra eklenecek.");

            ConsoleDesign.WaitForKey();
        }
    }
}
