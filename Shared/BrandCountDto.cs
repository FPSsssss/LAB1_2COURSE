namespace Shared
{
    /// <summary>
    /// DTO строки отчёта: количество бутылок воды указанного бренда.
    /// </summary>
    public class BrandCountDto
    {
        /// <summary>Создать строку отчёта.</summary>
        /// <param name="brand">Бренд воды.</param>
        /// <param name="count">Количество бутылок.</param>
        public BrandCountDto(string brand, int count)
        {
            Brand = brand;
            Count = count;
        }

        /// <summary>Бренд воды.</summary>
        public string Brand { get; }

        /// <summary>Количество бутылок данного бренда.</summary>
        public int Count { get; }
    }
}
