using System;
using System.Collections.Generic;

namespace PARCIAL2.P3.Domain
{
    public class SimuladorVuelo
    {
        private readonly int _n;
        private readonly int[,] _matriz;
        private readonly List<Coordenada> _secuenciaCompleta;
        private int _celdasAlcanzablesTotales;

        private readonly int[] _dx = { -2, -2, -1, -1, 1, 1, 2, 2 };
        private readonly int[] _dy = { -1, 1, -2, 2, -2, 2, -1, 1 };

        public int[,] Matriz => _matriz;
        public List<Coordenada> SecuenciaCompleta => _secuenciaCompleta;

        public SimuladorVuelo(int n)
        {
            _n = n;
            _matriz = new int[_n, _n];
            _secuenciaCompleta = new List<Coordenada>();

            int i = 0;
            while (i < _n)
            {
                int j = 0;
                while (j < _n)
                {
                    _matriz[i, j] = -1;
                    j++;
                }
                i++;
            }
        }

        private bool EsCeldaValidaYLibre(int x, int y)
        {
            return x >= 0 && x < _n && y >= 0 && y < _n && _matriz[x, y] == -1;
        }

        public bool Resolver(int inicioX, int inicioY)
        {
            _celdasAlcanzablesTotales = PrecalcularCeldasAlcanzables(inicioX, inicioY);
            _matriz[inicioX, inicioY] = 0;
            _secuenciaCompleta.Add(new Coordenada(inicioX, inicioY));

            return BacktrackingVuelo(inicioX, inicioY, 1);
        }

        private bool BacktrackingVuelo(int x, int y, int pasoActual)
        {
            if (pasoActual == _celdasAlcanzablesTotales) return true;

            List<DestinoCandidato> candidatos = ObtenerCandidatosOrdenados(x, y);

            int idx = 0;
            while (idx < candidatos.Count)
            {
                DestinoCandidato c = candidatos[idx];

                _matriz[c.X, c.Y] = pasoActual;
                _secuenciaCompleta.Add(new Coordenada(c.X, c.Y));

                if (BacktrackingVuelo(c.X, c.Y, pasoActual + 1)) return true;

                _matriz[c.X, c.Y] = -1;
                _secuenciaCompleta.RemoveAt(_secuenciaCompleta.Count - 1);

                idx++;
            }
            return false;
        }

        private List<DestinoCandidato> ObtenerCandidatosOrdenados(int x, int y)
        {
            List<DestinoCandidato> candidatos = new List<DestinoCandidato>();
            
            int i = 0;
            while (i < 8)
            {
                int nx = x + _dx[i];
                int ny = y + _dy[i];
                if (EsCeldaValidaYLibre(nx, ny))
                {
                    int grado = CalcularGradoFuturo(nx, ny);
                    candidatos.Add(new DestinoCandidato(nx, ny, grado));
                }
                i++;
            }

            int m = 0;
            while (m < candidatos.Count - 1)
            {
                int j = 0;
                while (j < candidatos.Count - m - 1)
                {
                    if (candidatos[j].Grado > candidatos[j + 1].Grado)
                    {
                        var temp = candidatos[j];
                        candidatos[j] = candidatos[j + 1];
                        candidatos[j + 1] = temp;
                    }
                    j++;
                }
                m++;
            }
            return candidatos;
        }

        private int CalcularGradoFuturo(int x, int y)
        {
            int conteo = 0;
            int i = 0;
            while (i < 8)
            {
                if (EsCeldaValidaYLibre(x + _dx[i], y + _dy[i])) 
                {
                    conteo++;
                }
                i++;
            }
            return conteo;
        }

        private int PrecalcularCeldasAlcanzables(int startX, int startY)
        {
            bool[,] visitados = new bool[_n, _n];
            Queue<Coordenada> cola = new Queue<Coordenada>();
            cola.Enqueue(new Coordenada(startX, startY));
            visitados[startX, startY] = true;
            int total = 0;

            while (cola.Count > 0)
            {
                Coordenada actual = cola.Dequeue();
                total++;
                
                int i = 0;
                while (i < 8)
                {
                    int nx = actual.X + _dx[i];
                    int ny = actual.Y + _dy[i];
                    if (nx >= 0 && nx < _n && ny >= 0 && ny < _n && !visitados[nx, ny])
                    {
                        visitados[nx, ny] = true;
                        cola.Enqueue(new Coordenada(nx, ny));
                    }
                    i++;
                }
            }
            return total;
        }
    }
}