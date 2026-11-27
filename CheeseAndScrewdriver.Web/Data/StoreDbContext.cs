using Microsoft.EntityFrameworkCore;

namespace CheeseAndScrewdriver.Web.Data;

public class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options);
