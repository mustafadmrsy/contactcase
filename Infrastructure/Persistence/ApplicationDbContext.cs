using ContactCase.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContactCase.Infrastructure.Persistence;

// Bu DbContext: ef core'un sql server ile konuştuğu ana katman ContactForm entitysi burada dbset olarak tanımlı.
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<ContactForm> ContactForms => Set<ContactForm>();
}
