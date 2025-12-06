using Microsoft.Extensions.Configuration;

namespace BankApplication.WEB.Repositories
{
    /// <summary>
    /// Uygulama başlangıcında yapılandırılan veritabanı bağlantı dizesini tutar.
    /// </summary>
    public static class DbConfig
    {
        private static string? _connStr;

        public static void Configure(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("BankDb")
                ?? throw new InvalidOperationException("ConnectionStrings:BankDb ayarı bulunamadı.");
        }

        public static string ConnStr =>
            _connStr ?? throw new InvalidOperationException("DbConfig yapılandırılmadı. Program.cs içinde DbConfig.Configure çağrılmalı.");
    }
}
