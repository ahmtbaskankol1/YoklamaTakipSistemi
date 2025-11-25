using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.Generic;

namespace YoklamaTakipSistemi.Core.Entities
{
    public class Fakulte : BaseEntity
    {
        public string FakulteAdi { get; set; } = string.Empty;
        public string? Aciklama { get; set; }

        // İlişkiler
        public int? DekanId { get; set; }
        public ApplicationUser? Dekan { get; set; }

        public ICollection<Bolum> Bolumler { get; set; } = new List<Bolum>();
    }
}