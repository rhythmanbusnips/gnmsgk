// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Financisto.DataAccess.Data
{
    [Keyless]
    [Table(Backup.CATEGORY_ATTRIBUTE_TABLE)]
    public class CategoryAttribute : Entity
    {
        [Column("category_id")]
        public int CategoryId { get; set; }

        [Column("attribute_id")]
        public int AttributeId { get; set; }
    }
}
