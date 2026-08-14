namespace PortalPropedeutica.Models.ViewModels
{
    /// <summary>
    /// Modelo para el partial _KpiCard.cshtml. Status controla el color del
    /// riel izquierdo de la tarjeta: "ok" | "warning" | "danger" | null (neutral).
    /// </summary>
    public class KpiCardViewModel
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string? Trend { get; set; }
        public string Status { get; set; } = "neutral";
    }

    /// <summary>
    /// Modelo para el partial _StatusBadge.cshtml. Status: "ok" | "warning" | "danger" | "neutral".
    /// Mapea directamente a los "Estados del Proceso" del diagrama general:
    /// Aceptado/Completado -> ok, En Proceso/Pendiente -> warning,
    /// Rechazado/No Aceptado -> danger, Cancelado/Liberado -> neutral.
    /// </summary>
    public class StatusBadgeViewModel
    {
        public string Text { get; set; } = string.Empty;
        public string Status { get; set; } = "neutral";
    }
}
