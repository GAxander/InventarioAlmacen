using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace InventarioAlmacen.Helpers
{
    public static class HtmlExtensions
    {
        /// <summary>
        /// Muestra el valor como entero si no tiene decimales,
        /// o con hasta 2 decimales si los tiene.
        /// </summary>
        public static IHtmlContent MostrarNumero(this IHtmlHelper html, decimal valor)
        {
            var texto = valor % 1 == 0 ? ((int)valor).ToString() : valor.ToString("0.##");
            return new HtmlString(texto);
        }
    }
}
