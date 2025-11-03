namespace InventoryWebApp.Utilities
{
    public class IdentityDefaultOptions
    {
        public bool PasswordRequireDigit { get; set; }
        public bool PasswordRequireLowercase { get; set; }
        public bool PasswordRequireNonAlphanumeric { get; set; }
        public bool PasswordRequireUppercase { get; set; }
        public int PasswordRequiredLength { get; set; }
        public int PasswordRequiredUniqueChars { get; set; }
        public bool SignInRequireConfirmedEmail { get; set; }
        public bool SignInRequireConfirmedAccount {  get; set; }
        public bool SignInRequireConfirmedPhoneNumber { get; set; }
        public bool UserRequireUniqueEmail { get; set; }
        public string LoginPath { get; set; }
        public string LogoutPath { get; set; }
        public string AccessDeniedPath { get; set; }
        public bool SlidingExpiration { get; set; }
        public int CookieExpiration {  get; set; }
        public int LockoutMaxFailedAccessAttempts { get; set; }
        public int LockoutDefaultLockoutTimeSpanInMinutes { get; set; }
        public bool LockoutAllowedForNewUsers { get; set; }
    }
}
