using YoklamaTakipSistemi.Core.Enums;

namespace YoklamaTakipSistemi.Core.DTOs
{
    public class YoklamaDuzenlemeDTO
    {
        public int YoklamaDetayId { get; set; }
        public YoklamaDurum Durum { get; set; }
        public string? Not { get; set; }
    }
}




