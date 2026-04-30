using System;
using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace MonJeuRaylib.Entites 
{
    public class Boulet
    {
        public Vector2 Position;
        public Vector2 Gravite; 
        public Color Couleur;
        public float Taille = 40f;
        public float Rayon;

        public Boulet(float x, float y, Color couleur,Vector2 direction)
        {
            Rayon = Taille / 2f;
            Position = new Vector2(x, y);
            Couleur = couleur;
            Gravite = direction;
        }

        public void Dessiner()
        {
            DrawCircleV(Position, Rayon, Couleur);
            DrawCircleV(Position, 2f, Color.Red);
        }

        public bool MajGravite(int[,] carte, int tailleBloc,List<Enemies> listeEnemies, ref int score)
        {
            try{
                int indexX = (int)(Position.X / tailleBloc);

                if (Gravite.Y >= 0)
                {
                    int futurIndexY = (int)((Position.Y + Rayon + Gravite.Y) / tailleBloc);

                    if (carte[futurIndexY, indexX] != 1)
                    {
                        Position.Y += Gravite.Y;
                        Gravite.Y += 1f; 
                    }
                    else 
                    {
                        Gravite.Y = -Gravite.Y * 0.6f;
                        if (MathF.Abs(Gravite.Y) < 2f) Gravite.Y = 0f;
                        Position.Y = (futurIndexY * tailleBloc) - Rayon;
                        Gravite.X *= 0.98f;
                        if (MathF.Abs(Gravite.X) < 0.1f) Gravite.X = 0f;
                    }
                }
                else if (Gravite.Y < 0)
                {
                    int futurIndexY = (int)((Position.Y - Rayon + Gravite.Y) / tailleBloc);

                    if (carte[futurIndexY, indexX] != 1)
                    {
                        Position.Y += Gravite.Y;
                        Gravite.Y += 1f; 
                    }
                    else
                    {
                        Gravite.Y = -Gravite.Y * 0.6f;
                        Position.Y = (futurIndexY * tailleBloc) + tailleBloc + Rayon;
                    }
                }

                int indexY = (int)(Position.Y / tailleBloc);

                if (Gravite.X > 0)
                {
                    int futurIndexX = (int)((Position.X + Rayon + Gravite.X) / tailleBloc);

                    if (carte[indexY, futurIndexX] != 1)
                    {
                        Position.X += Gravite.X;
                    }
                    else 
                    {
                        Gravite.X = -Gravite.X * 0.6f; 
                        Position.X = (futurIndexX * tailleBloc) - Rayon;
                    }
                }
                else if (Gravite.X < 0)
                {
                    int futurIndexX = (int)((Position.X - Rayon + Gravite.X) / tailleBloc);

                    if (carte[indexY, futurIndexX] != 1)
                    {
                        Position.X += Gravite.X;
                    }
                    else
                    {
                        Gravite.X = -Gravite.X * 0.6f;
                        Position.X = (futurIndexX * tailleBloc) + tailleBloc + Rayon;
                    }
                }
                for (int i = listeEnemies.Count - 1; i >= 0; i--)
                {
                    Rectangle enemyRect = new Rectangle(
                        listeEnemies[i].Position.X, 
                        listeEnemies[i].Position.Y, 
                        listeEnemies[i].Taille.X, 
                        listeEnemies[i].Taille.Y
                    );

                    bool collision = Raylib.CheckCollisionCircleRec(Position, Rayon, enemyRect);

                    if (collision)
                    {
                        listeEnemies[i].GraviteActive = true;
                        listeEnemies[i].Gravite = Gravite;
                        listeEnemies[i].Pdv -= 1;
                        if (listeEnemies[i].IsStructure)
                        {
                            score -= 1;
                        }
                        else
                        {
                            score += 5;                             
                        }
                        Gravite.Y = -MathF.Abs(Gravite.Y) * 1.3f; // rebond plus fort
                        if (listeEnemies[i].Pdv == 0)
                        {
                            if (listeEnemies[i].IsStructure)
                            {
                                score -= 3;
                            }
                            else
                            {
                                score += 15;                             
                            }

                            // Réveiller les blocs au-dessus avant de détruire celui-ci
                            foreach (var enemy in listeEnemies)
                            {
                                if (enemy == listeEnemies[i] || enemy.GraviteActive) continue;
                                float thisTop = listeEnemies[i].Position.Y;
                                float enemyBottom = enemy.Position.Y + enemy.Taille.Y;
                                bool horizontalOverlap = (enemy.Position.X + enemy.Taille.X > listeEnemies[i].Position.X) && (enemy.Position.X < listeEnemies[i].Position.X + listeEnemies[i].Taille.X);
                                if (horizontalOverlap && Math.Abs(thisTop - enemyBottom) <= 15f)
                                {
                                    enemy.GraviteActive = true;
                                }
                            }

                            listeEnemies.RemoveAt(i);
                            return true;
                        }
                        else
                        {
                            listeEnemies[i].Texture = listeEnemies[i].listeTexture[listeEnemies[i].Pdv - 1];
                            return true;
                        }
                    }
                }
                return false;
            }
            catch
            {
                return true;
            }
        }
    }
    public class Enemies
    {
        public Vector2 Position;
        public Vector2 Gravite; 
        public bool GraviteActive = true; // Pour désactiver la gravité jusqu'à la première collision
        public Texture2D Texture;
        public Vector2 Taille;
        public bool IsStructure;
        public int Pdv = 5;
        public List<Texture2D> listeTexture;

        public Enemies(float x, float y,int taille,bool structure)
        {
            Taille = new Vector2(taille,taille);
            Position = new Vector2(x, y);
            if (structure)
            {
                listeTexture = new List<Texture2D> {
                    Raylib.LoadTexture("resources/plaches-5.png"),
                    Raylib.LoadTexture("resources/plaches-4.png"),
                    Raylib.LoadTexture("resources/plaches-3.png"),
                    Raylib.LoadTexture("resources/plaches-2.png"),
                    Raylib.LoadTexture("resources/planche.png")
                };
            }else
            {
                listeTexture = new List<Texture2D> {Raylib.LoadTexture("resources/noir.png"),Raylib.LoadTexture("resources/rouge.png"),Raylib.LoadTexture("resources/orange.png"),Raylib.LoadTexture("resources/jaune.png"),Raylib.LoadTexture("resources/vert.png")};
            }
            Texture = listeTexture[Pdv - 1];
            IsStructure = structure;
            GraviteActive = false; // Tous les entités commencent statiques pour tester leur support
        }

        public void Dessiner()
        {
            Raylib.DrawTexture(Texture,(int)Position.X,(int)Position.Y,Color.White);
        }

        public bool MajGravite(int[,] carte, int tailleBloc, List<Enemies> listeEnemies)
        {
            try
            {
                int indexX_gauche = (int)(Position.X / tailleBloc);
                int indexX_droite = (int)((Position.X + Taille.X - 1) / tailleBloc);

                if (!GraviteActive)
                {
                    // Vérifier si la structure en dessous est en train de tomber
                    bool supportActif = false;
                    foreach (var enemy in listeEnemies)
                    {
                        if (enemy == this) continue;

                        float thisBottom = Position.Y + Taille.Y;
                        float enemyTop = enemy.Position.Y;
                        
                        bool horizontalOverlap = (Position.X + Taille.X > enemy.Position.X) && (Position.X < enemy.Position.X + enemy.Taille.X);

                        if (horizontalOverlap && Math.Abs(enemyTop - thisBottom) <= 15f)
                        {
                            if (enemy.GraviteActive)
                            {
                                supportActif = true;
                                break;
                            }
                        }
                    }

                    if (supportActif)
                    {
                        GraviteActive = true;
                    }
                    else
                    {
                        return false;
                    }
                }

                int indexX = (int)(Position.X / tailleBloc);

                if (Gravite.Y >= 0)
                {
                    int futurIndexY = (int)((Position.Y + Taille.Y + Gravite.Y) / tailleBloc);
                    if (carte[futurIndexY, indexX_gauche] != 1 && carte[futurIndexY, indexX_droite] != 1)
                    {
                        Position.Y += Gravite.Y;
                        if (IsStructure){
                            Gravite.Y += 2f;
                        }else{
                            Gravite.Y += 1f;
                        }
                         

                    }
                    else 
                    {
                        Gravite.Y = 0f;
                        Position.Y = (futurIndexY * tailleBloc) - Taille.Y;
                        // Appliquer une friction progressive sur X
                        Gravite.X *= 0.98f;
                        if (MathF.Abs(Gravite.X) < 0.1f) Gravite.X = 0f;
                    }
                }
                else if (Gravite.Y < 0)
                {
                    int futurIndexY = (int)((Position.Y + Gravite.Y) / tailleBloc);
                    if (carte[futurIndexY, indexX_gauche] != 1 && carte[futurIndexY, indexX_droite] != 1)
                    {
                        Position.Y += Gravite.Y;
                        Gravite.Y += 1f; 
                    }
                    else
                    {
                        Gravite.Y = -Gravite.Y * 0.2f;
                        Position.Y = (futurIndexY * tailleBloc) + tailleBloc;
                    }
                }

                int indexY = (int)(Position.Y / tailleBloc);

                if (Gravite.X > 0)
                {
                    int futurIndexX = (int)((Position.X + Taille.X + Gravite.X) / tailleBloc);
                    if (carte[indexY, futurIndexX] != 1 && carte[indexY, futurIndexX] != 1)
                    {
                        Position.X += Gravite.X;
                    }
                    else 
                    {
                        Gravite.X = -Gravite.X * 0.2f; 
                        Position.X = (futurIndexX * tailleBloc) - Taille.X;
                    }
                }
                else if (Gravite.X < 0)
                {
                    int futurIndexX = (int)((Position.X + Gravite.X) / tailleBloc);
                    if (carte[indexY, futurIndexX] != 1 && carte[indexY, futurIndexX] != 1)
                    {
                        Position.X += Gravite.X;
                    }
                    else
                    {
                        Gravite.X = -Gravite.X * 0.2f;
                        Position.X = (futurIndexX * tailleBloc) + tailleBloc;
                    }
                }

                
                Rectangle rect = new Rectangle(Position.X, Position.Y, Taille.X, Taille.Y);

                for (int i = listeEnemies.Count - 1; i >= 0; i--)
                {
                    if (listeEnemies[i] == this) continue;

                    Rectangle enemyRect = new Rectangle(
                        listeEnemies[i].Position.X, 
                        listeEnemies[i].Position.Y, 
                        listeEnemies[i].Taille.X, 
                        listeEnemies[i].Taille.Y
                    );

                    if (Raylib.CheckCollisionRecs(rect, enemyRect))
                    {
                        this.GraviteActive = true;
                        listeEnemies[i].GraviteActive = true;
                        
                        Vector2 tempGravite = this.Gravite;
                        this.Gravite = listeEnemies[i].Gravite;
                        listeEnemies[i].Gravite = tempGravite;

                        
                        Vector2 centreActuel = new Vector2(Position.X + Taille.X / 2f, Position.Y + Taille.Y / 2f);
                        Vector2 centreAutre = new Vector2(listeEnemies[i].Position.X + listeEnemies[i].Taille.X / 2f, listeEnemies[i].Position.Y + listeEnemies[i].Taille.Y / 2f);
                        
                        
                        Vector2 directionRepulsion = Vector2.Normalize(centreActuel - centreAutre);
                        
                        
                        if (float.IsNaN(directionRepulsion.X)) directionRepulsion = new Vector2(1, 0);

                        
                        float forceEcartement = 2f;
                        this.Position += directionRepulsion * forceEcartement;
                        listeEnemies[i].Position -= directionRepulsion * forceEcartement;
                    }
                }
                return false;
            }
            catch
            {
                return true; // Sortie de map
            }
        }
    }
}