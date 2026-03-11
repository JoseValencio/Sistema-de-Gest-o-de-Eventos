namespace Sistema_de_Gestão_de_Eventos.DTOs
{
    public class EventoRequest
    {
        public string Nome { get; set; }
        public DateTime Data { get; set; }
        public string Local { get; set; }
        public string Descricao { get; set; }
        public double Preco { get; set; }
        public int VagasTotais { get; set; }
        public int VagasDisponiveis { get; set; }
        public int CapacidadeMaxima { get; set; }
    }
}
