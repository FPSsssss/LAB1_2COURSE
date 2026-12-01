namespace Shared
{
    /// <summary>
    /// Data Transfer Object бутылки воды.
    /// Используется для передачи данных между Model/Presenter и View,
    /// чтобы View не зависел от доменной модели.
    /// </summary>
    public class WaterBottleDto
    {
        /// <summary>Идентификатор бутылки.</summary>
        public int ID { get; set; }

        /// <summary>Название бутылки воды.</summary>
        public string Name { get; set; }

        /// <summary>Бренд (производитель) воды.</summary>
        public string Brand { get; set; }

        /// <summary>Объём бутылки в литрах.</summary>
        public decimal Volume { get; set; }

        /// <summary>Цена бутылки в рублях.</summary>
        public decimal Price { get; set; }
    }
}
