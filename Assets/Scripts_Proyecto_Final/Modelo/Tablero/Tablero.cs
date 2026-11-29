using System;
using System.Collections.Generic;


    public class Tablero
    {
        private Celda[,] tablero;
        private int ancho_x;
        private int ancho_z;

        public Tablero()
        {
            this.ancho_x = 20;
            this.ancho_z = 20;

            tablero = new Celda[ancho_x, ancho_z];

            for (int i = 0; i < ancho_x; i++)
            {
                for (int j = 0; j < ancho_z; j++)
                {
                    tablero[i, j] = new Celda(i, j);
                }
            }
        }

        public Celda Obtener_Celda(int x, int z)
        {
            if (x >= 0 && x < ancho_x && z >= 0 && z < ancho_z)
            {
                return tablero[x, z];
            }
            return null; 
        }

        public List<Celda> Obtener_Celdas_Libres()
        {
            List<Celda> celdas_libres = new List<Celda>();

            for (int i = 0; i < ancho_x; i++)
            {
                for (int j = 0; j < ancho_z; j++)
                {
                    if (tablero[i, j].Esta_Libre() == true)
                    {
                        celdas_libres.Add(tablero[i, j]);
                    }
                }
            }

            return celdas_libres;
        }
        public Celda Obtener_Celda_Libre(Celda origen)
        {
            if (origen == null) return null;

            
            if (origen.Esta_Libre())
            {
                return origen;
            }

            int ox = origen.Obtener_Posicion_X();
            int oz = origen.Obtener_Posicion_Z();
            int maxRadio = System.Math.Max(ancho_x, ancho_z);

            for (int radio = 1; radio < maxRadio; radio++)
            {
                for (int dx = -radio; dx <= radio; dx++)
                {
                    for (int dz = -radio; dz <= radio; dz++)
                    {
                        if (System.Math.Abs(dx) != radio && System.Math.Abs(dz) != radio)
                        {
                            continue;
                        }

                        int nx = ox + dx;
                        int nz = oz + dz;

                        if (Esta_Dentro_Del_Tablero(nx, nz))
                        {
                            Celda candidata = Obtener_Celda(nx, nz);
                            if (candidata != null && candidata.Esta_Libre())
                            {
                                return candidata;
                            }
                        }
                    }
                }
            }

            return null; 
        }
    public Celda Obtener_Celda_Moneda_Mas_Cercana(Celda origen)
    {
        if (origen == null || tablero == null)
        {
            return null;
        }

        Celda masCercana = null;
        int menorDistancia = int.MaxValue;

        foreach (Celda candidata in tablero)
        {
            if (candidata == null) continue;

            bool tieneMoneda = candidata.Obtener_Entidades().Exists(e => e is Moneda);

            if (tieneMoneda)
            {
                int distancia = Math.Abs(candidata.Obtener_Posicion_X() - origen.Obtener_Posicion_X())
                              + Math.Abs(candidata.Obtener_Posicion_Z() - origen.Obtener_Posicion_Z());

                if (distancia < menorDistancia)
                {
                    menorDistancia = distancia;
                    masCercana = candidata;
                }
            }
        }

        return masCercana;
    }
    public List<Celda> Obtener_Celdas_Vecinas(Celda celda)
        {
            List<Celda> vecinas = new List<Celda>();
            if (celda == null)
            {
                return vecinas;
            }

            int x = celda.Obtener_Posicion_X();
            int z = celda.Obtener_Posicion_Z();
            Celda[] candidatas =
            {
                Obtener_Celda(x + 1, z),
                Obtener_Celda(x - 1, z),
                Obtener_Celda(x, z + 1),
                Obtener_Celda(x, z - 1)
            };

            foreach (Celda candidata in candidatas)
            {
                if (candidata != null)
                {
                    vecinas.Add(candidata);
                }
            }

            return vecinas;
        }
        public List<Celda> Obtener_Celdas_En_Cruz(Celda centro, int radio)
        {
            List<Celda> celdasAfectadas = new List<Celda>();
            if (centro == null) return celdasAfectadas;

            int cx = centro.Obtener_Posicion_X();
            int cz = centro.Obtener_Posicion_Z();

            celdasAfectadas.Add(centro);

            int[] dirX = { 1, -1, 0, 0 };
            int[] dirZ = { 0, 0, 1, -1 };

            for (int d = 0; d < 4; d++)
            {
                for (int paso = 1; paso <= radio; paso++)
                {
                    int nx = cx + dirX[d] * paso;
                    int nz = cz + dirZ[d] * paso;


                    if (!Esta_Dentro_Del_Tablero(nx, nz))
                    {
                        break; 
                    }

                    Celda celdaVecina = Obtener_Celda(nx, nz);

                    celdasAfectadas.Add(celdaVecina);
                }
            }

            return celdasAfectadas;
        }
        public bool Esta_Dentro_Del_Tablero(int x, int z)
        {
            return x >= 0 && x < ancho_x && z >= 0 && z < ancho_z;
        }

        public int Obtener_Ancho_X()
        {
                return ancho_x;
        }
        public int Obtener_Ancho_Z()
        {
                return ancho_z;
        }

        public List<Celda> Obtener_Celdas_Vecinas_Diagonales(Celda celda)
        {
            List<Celda> vecinas = new List<Celda>();
            if (celda == null)
            {
                return vecinas;
            }

            int x = celda.Obtener_Posicion_X();
            int z = celda.Obtener_Posicion_Z();
            Celda[] candidatas =
            {
                Obtener_Celda(x + 1, z + 1),
                Obtener_Celda(x - 1, z + 1),
                Obtener_Celda(x + 1, z - 1),
                Obtener_Celda(x - 1, z - 1)
            };

            foreach (Celda candidata in candidatas)
            {
                if (candidata != null)
                {
                    vecinas.Add(candidata);
                }
            }

            return vecinas;
        }

         public List<Celda> Obtener_Todas_Las_Celdas()
         { 
        
            List<Celda> todas = new List<Celda>(ancho_x * ancho_z);

            for (int i = 0; i < ancho_x; i++)
            {
                for (int j = 0; j < ancho_z; j++)
                {
                    if (tablero[i, j] != null)
                    {
                        todas.Add(tablero[i, j]);
                    }
                }
            }

            return todas;
        }
    }
