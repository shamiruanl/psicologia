using PortalPropedeutica.Models.ViewModels;

namespace PortalPropedeutica.Services
{
    public interface IMaestroDataService
    {
        List<AlumnoItem> GetAlumnos();
        void ActualizarCalificacion(string matricula, decimal calificacion);
    }
}