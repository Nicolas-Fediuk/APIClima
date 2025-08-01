using static System.Net.WebRequestMethods;

namespace APIClima.Utilidades
{
    public class URL
    {
        private readonly IConfiguration configuration;

        public URL(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public  string ArmarURL(string lugar, string fechaInicio, string fechaFin)
        {
            string key = configuration["Key"];

            string url = $"https://weather.visualcrossing.com/VisualCrossingWebServices/rest/services/timeline/{lugar}/{fechaInicio}/{fechaFin}?key={key}&include=day&elements=tempmax,tempmin,temp,feelslike,humidity";

            return url;
        }
    }
}
