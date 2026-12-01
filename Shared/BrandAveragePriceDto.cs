namespace Shared
{
    /// <summary>
    /// DTO строки отчёта: средняя цена бутылок указанного бренда.
    /// </summary>
    public class BrandAveragePriceDto
    {
        /// <summary>Создать строку отчёта.</summary>
        /// <param name="brand">Бренд воды.</param>
        /// <param name="averagePrice">Средняя цена бутылок бренда.</param>
        public BrandAveragePriceDto(string brand, decimal averagePrice)
        {
            Brand = brand;
            AveragePrice = averagePrice;
        }

        /// <summary>Бренд воды.</summary>
        public string Brand { get; }

        /// <summary>Средняя цена бутылок данного бренда.</summary>
        public decimal AveragePrice { get; }
    }
}
