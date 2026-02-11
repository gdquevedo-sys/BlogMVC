namespace BlogMVC.Utilidades
{
    public static class ConversorZonaHoraria
    {
        private static readonly TimeZoneInfo zonaGuatemala =
            TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time");

        public static DateTime ConvertirUtcAGuatemala(DateTime fechaUtc)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(fechaUtc, zonaGuatemala);
        }

        public static DateTime ObtenerFechaLocalActual()
        {
            return ConvertirUtcAGuatemala(DateTime.UtcNow);
        }
    }
}
