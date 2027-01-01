using MiniMarket.Web.Data;

namespace MiniMarket.Web.Services
{
    // Símbolo de moneda definido en Configuración, para usar en las vistas.
    public class MonedaService
    {
        private readonly ApplicationDbContext _context;
        private string _simbolo;

        public MonedaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public string Simbolo => _simbolo ??= Leer();

        private string Leer()
        {
            var simbolo = _context.Configuraciones.Select(c => c.MonedaSimbolo).FirstOrDefault();
            return string.IsNullOrWhiteSpace(simbolo) ? "L" : simbolo;
        }
    }
}
