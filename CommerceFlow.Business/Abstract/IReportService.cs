using CommerceFlow.Business.Reports;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommerceFlow.Business.Abstract
{
    public interface IReportService
    {
        GeneralStatisticsReport GetGeneralStatistics();
        OrderStatusReport GetOrderStatusReport();
        SalesReport GetSalesReport();
        StockReport GetStockReport();
        CategoryProductReport GetCategoryProductReport();
    }
}
