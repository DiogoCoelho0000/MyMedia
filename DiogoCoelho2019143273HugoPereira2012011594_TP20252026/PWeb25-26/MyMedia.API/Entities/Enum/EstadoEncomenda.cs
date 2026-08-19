namespace MyMedia.API.Entities.Enum
{
    public enum EstadoEncomenda
    {
        Pendente = 0,      // Criada pelo cliente
        Confirmada = 1,    // Confirmada pelo admin
        Rejeitada = 2,     // Rejeitada pelo admin
        Expedida = 3       // Produtos enviados
    }
}
