namespace PARCIAL2.P3.Domain
{
    public class DestinoCandidato
    {
        public int X { get; }
        public int Y { get; }
        public int Grado { get; }

        public DestinoCandidato(int x, int y, int grado)
        {
            X = x;
            Y = y;
            Grado = grado;
        }
    }
}