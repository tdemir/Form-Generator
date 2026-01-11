using FormGenerator.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FormGenerator.Server.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

 
         public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IServiceProvider serviceProvider = null) : base(options)
        {
            _httpContextAccessor = serviceProvider?.GetService<IHttpContextAccessor>();
        }

        public DbSet<FormDefinition> Forms { get; set; }
        public DbSet<FormField> FormFields { get; set; }
        public DbSet<FormFieldGroup> FormFieldGroups { get; set; }
        public DbSet<FormData> FormDatas { get; set; }
        
        public DbSet<AppUser> Users { get; set; }
        public DbSet<AppRole> Roles { get; set; }
        public DbSet<AppUserRole> UserRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseAuditEntity).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(GetIsDeletedFilter(entityType.ClrType));
                }
            }
        }

        private static dynamic GetIsDeletedFilter(Type type)
        {
            var parameter = System.Linq.Expressions.Expression.Parameter(type, "e");
            var property = System.Linq.Expressions.Expression.Property(parameter, nameof(BaseAuditEntity.IsDeleted));
            var condition = System.Linq.Expressions.Expression.Equal(property, System.Linq.Expressions.Expression.Constant(false));
            return System.Linq.Expressions.Expression.Lambda(condition, parameter);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var currentUserId = GetCurrentUserId();

            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is BaseAuditEntity && (
                        e.State == EntityState.Added
                        || e.State == EntityState.Modified
                        || e.State == EntityState.Deleted));

            foreach (var entityEntry in entries)
            {
                var entity = (BaseAuditEntity)entityEntry.Entity;

                if (entityEntry.State == EntityState.Added)
                {
                    entity.CreatedDate = DateTime.Now;
                    entity.CreatedBy = currentUserId;
                }
                else if (entityEntry.State == EntityState.Modified)
                {
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = currentUserId;

                    // Check if this is a soft delete
                    if (entity.IsDeleted && entityEntry.OriginalValues.GetValue<bool>(nameof(BaseAuditEntity.IsDeleted)) == false)
                    {
                        entity.DeletedDate = DateTime.Now;
                        entity.DeletedBy = currentUserId;
                    }
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor?.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            return null;
        }
    }
}
