using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApiGui.Models;

namespace WebApiGui.Data
{
    public class WebApiGuiContext : DbContext
    {
        public WebApiGuiContext (DbContextOptions<WebApiGuiContext> options)
            : base(options)
        {
        }

        public DbSet<WebApiGui.Models.Product> Product { get; set; } = default!;
        public DbSet<WebApiGui.Models.Category> Category { get; set; } = default!;
    }
}
