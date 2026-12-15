// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿using System.ComponentModel.DataAnnotations.Schema;

namespace Financisto.DataAccess.Data
{
    public abstract class TagBase : Entity, IIdentity
    {
        [Column(Backup.IdColumn)]
        public int Id { get; set; } = -1;

        [Column(Backup.IsActiveColumn)]
        public bool IsActive { get; set; } = true;

        [Column(Backup.TitleColumn)]
        public string Title { get; set; }

        [Column(Backup.UpdatedOnColumn)]
        public long UpdatedOn { get; set; }

        [Column(Backup.SortOrderColumn)]
        public int SortOrder { get; set; }
    }
}
