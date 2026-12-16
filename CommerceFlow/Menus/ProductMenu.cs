using CommerceFlow.ConsoleUI.Helpers;
using CommerceFlow.ConsoleUI.Screens;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.ConsoleUI.Menus
{
    public class ProductMenu
    {
        private readonly ProductScreens _productScreens;

        public ProductMenu(ProductScreens productScreens)
        {
            _productScreens = productScreens;
        }

        public void Show()
        {
            bool isRunning = true;

            while (isRunning)
            {
                ConsoleDesign.WriteHeader("Ürün Yönetimi");

                ConsoleDesign.WriteMenuItem(
                    1, "Ürünleri Listele");

                ConsoleDesign.WriteMenuItem(
                    2, "Ürün Detayını Görüntüle");

                ConsoleDesign.WriteMenuItem(
                    3, "Yeni Ürün Ekle");

                ConsoleDesign.WriteMenuItem(
                    4, "Ürün Güncelle");

                ConsoleDesign.WriteMenuItem(
                    5, "Ürün Sil");

                ConsoleDesign.WriteMenuItem(
                    6, "Düşük Stoklu Ürünleri Listele");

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
                        _productScreens.ShowProducts();
                        break;

                    case "2":
                        _productScreens.ShowProductDetail();
                        break;

                    case "3":
                        _productScreens.AddProduct();
                        break;

                    case "4":
                        _productScreens.UpdateProduct();
                        break;

                    case "5":
                        _productScreens.DeleteProduct();
                        break;

                    case "6":
                        _productScreens.ShowLowStockProducts();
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
