namespace Biblioteca.Dominio
{
    /// <summary>
    /// Cómo terminó el envío de un <see cref="Aviso"/>.
    /// </summary>
    public enum ResultadoEnvio
    {
        /// <summary>El medio no pudo enviarlo.</summary>
        ConError,

        /// <summary>El medio lo envió.</summary>
        Enviada
    }
}
