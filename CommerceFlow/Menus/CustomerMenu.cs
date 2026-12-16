using CommerceFlow.ConsoleUI.Helpers;
using CommerceFlow.ConsoleUI.Screens;


namespace CommerceFlow.ConsoleUI.Menus
{
    public class CustomerMenu
    {
        private readonly CustomerScreens _customerScreens;

        public CustomerMenu(CustomerScreens customerScreens)
        {
            _customerScreens = customerScreens;
        }

        public void Show()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleDesign.WriteHeader("Müşteri Yönetimi");

                ConsoleDesign.WriteMenuItem(
                    1, "Müşterileri Listele");

                ConsoleDesign.WriteMenuItem(
                    2, "Müşteri Detayını Görüntüle");

                ConsoleDesign.WriteMenuItem(
                    3, "Yeni Müşteri Ekle");

                ConsoleDesign.WriteMenuItem(
                    4, "Müşteri Güncelle");

                ConsoleDesign.WriteMenuItem(
                    5, "Müşteri Sil");

                ConsoleDesign.WriteMenuItem(
                    6, "E-Posta Adresiyle Müşteri Ara");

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
                        _customerScreens.ShowCustomers();
                        break;

                    case "2":
                        _customerScreens.ShowCustomerDetail();
                        break;

                    case "3":
                        _customerScreens.AddCustomer();
                        break;

                    case "4":
                        _customerScreens.UpdateCustomer();
                        break;

                    case "5":
                        _customerScreens.DeleteCustomer();
                        break;

                    case "6":
                        _customerScreens.SearchCustomerByEmail();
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
