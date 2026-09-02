using System.Text.Json;
using PortalPropedeutica.Models.ViewModels;

namespace PortalPropedeutica.Services
{
    public class MaestroMockDataService : IMaestroDataService
    {
        private readonly string _mockPath;
        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true 
        };

        public MaestroMockDataService(IWebHostEnvironment env)
        {
            _mockPath = Path.Combine(env.WebRootPath, "mock-data", "maestro.json");
        }

        public List<AlumnoItem> GetAlumnos()
        {
            if (!File.Exists(_mockPath)) return new List<AlumnoItem>();

            var json = File.ReadAllText(_mockPath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            return JsonSerializer.Deserialize<List<AlumnoItem>>(
                root.GetProperty("alumnos").GetRawText(), 
                JsonOpts
            ) ?? new List<AlumnoItem>();
        }

        public void ActualizarCalificacion(string matricula, decimal calificacion)
        {
            
            var alumnos = GetAlumnos();

            // 2. Find the student and update their grade
            var student = alumnos.FirstOrDefault(a => a.Matricula == matricula);
            if (student != null)
            {
                student.Calificacion = calificacion;

                // 3. Wrap the list back into an object to match your JSON structure {"alumnos": [...]}
                var rootObject = new { alumnos = alumnos };

                // 4. Serialize back to a JSON string
                var updatedJson = JsonSerializer.Serialize(rootObject, JsonOpts);

                // 5. Overwrite the file with the new data
                File.WriteAllText(_mockPath, updatedJson);
            }
        }
    }
}