using System;

namespace YoklamaTakipSistemi.Core.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
/*
 * 
 

Id: Primary Key
CreatedAt: Oluşturulma tarihi
UpdatedAt: Güncellenme tarihi (nullable)
IsActive: Soft delete için

 */
