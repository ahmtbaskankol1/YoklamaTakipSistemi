using YoklamaTakipSistemi.Core.Entities;

namespace YoklamaTakipSistemi.Web.ViewModels
{
    public class DersIstatistikViewModel
    {
        public Ders Ders { get; set; } = null!;
        public int Toplam { get; set; }
        public int Var { get; set; }
        public int Yok { get; set; }
        public double DevamOrani { get; set; }
    }
}




