using Raylib_cs;
using static Raylib_cs.Raylib; 
using System.Numerics;

using MonJeuRaylib.Entites;
using System.Reflection.Metadata.Ecma335;

namespace MonJeuRaylib
{
    public enum GameState 
    {
        Menu,
        Playing,
        Victory,
        Defeat
    }

    class Program
    {
        static void Main()
        {
            int largeur = 1900;
            int hauteur = 1000;
            int tailleBloc = 100;
            int vitesse = 50;
            Vector2 Depart = new Vector2(200 , 450);
            InitWindow(largeur, hauteur, "Angry Bird");
            SetTargetFPS(60);

            Texture2D Terre = Raylib.LoadTexture("resources/terre.png");
            Texture2D Herbe = Raylib.LoadTexture("resources/herbe.png");
            Texture2D HerbeDroite = Raylib.LoadTexture("resources/herbeDroite.png");
            Texture2D HerbeGauche = Raylib.LoadTexture("resources/herbeGauche.png");
            Texture2D HerbeSansContour = Raylib.LoadTexture("resources/herbeSansContour.png");
            Texture2D SupportCanon = Raylib.LoadTexture("resources/supportCanon.png");
            Texture2D Canon = Raylib.LoadTexture("resources/canon.png");
            Texture2D background = Raylib.LoadTexture("resources/background.jpg");
            Texture2D imgVictoire = Raylib.LoadTexture("resources/victoire.png");

            int currentLevel = 1;
            GameState etat = GameState.Menu;
            List<Boulet> listeDesBoulets;
            List<Enemies> listeEnemies;
            int score;
            int[,] Carte;
            int munitions;
            
            InitLevel(currentLevel, out listeDesBoulets, out listeEnemies, out score, out munitions, out Carte);
            bool wasInMenu = true;

            while (!WindowShouldClose())
            { 
                BeginDrawing();
                ClearBackground(Color.Black);

                if (etat == GameState.Menu)
                {
                    if (!wasInMenu) {
                        InitLevel(currentLevel, out listeDesBoulets, out listeEnemies, out score, out munitions, out Carte);
                        wasInMenu = true;
                    }
                    AfficherMenu(ref etat, largeur, hauteur, background);
                }
                else if (etat == GameState.Playing || etat == GameState.Victory || etat == GameState.Defeat)
                {
                    wasInMenu = false;
                    Vector2 mousePos = Raylib.GetMousePosition();
                    Vector2 directionBrute = mousePos - Depart;
                    Vector2 direction = Vector2.Normalize(directionBrute) * vitesse;

                    if (etat == GameState.Playing)
                    {
                        if (Raylib.IsMouseButtonPressed(MouseButton.Left) && directionBrute.LengthSquared() > 0 && munitions > 0)
                        {
                            listeDesBoulets.Add(new Boulet(Depart.X, Depart.Y, Color.Blue, direction));
                            munitions--;
                        }
                        
                        for (int i = listeDesBoulets.Count - 1; i >= 0; i--)
                        {
                            Boulet b = listeDesBoulets[i];
                            if (b.MajGravite(Carte, tailleBloc, listeEnemies, ref score)){
                                listeDesBoulets.RemoveAt(i);
                            }
                        }
                        
                        bool enemiesRestants = false;
                        bool mouvementsRestants = false;
                        for (int i = listeEnemies.Count - 1; i >= 0; i--)
                        {
                            Enemies b = listeEnemies[i];
                            if (b.MajGravite(Carte, tailleBloc , listeEnemies)){
                                listeEnemies.RemoveAt(i);
                            }
                            else 
                            {
                                if (!b.IsStructure) enemiesRestants = true;
                                if (b.GraviteActive) mouvementsRestants = true;
                            }
                        }

                        if (!enemiesRestants)
                        {
                            if (score < 0) {
                                etat = GameState.Defeat;
                            } else {
                                etat = GameState.Victory;
                            }
                        }
                        else if (munitions <= 0)
                        {
                            bool enMouvement = mouvementsRestants;
                            foreach (var boulet in listeDesBoulets)
                            {
                                if (MathF.Abs(boulet.Gravite.X) > 3.0f || MathF.Abs(boulet.Gravite.Y) > 3.0f)
                                {
                                    enMouvement = true;
                                    break;
                                }
                            }
                            
                            if (!enMouvement)
                            {
                                etat = GameState.Defeat;
                            }
                        }
                    }

                    // Affichage Jeu
                    Raylib.DrawTextureEx(background, new Vector2(0,0), 0.0f, 2.0f, Color.White);
                    
                    if (etat == GameState.Playing) {
                        Raylib.DrawLineEx(Depart, Depart + direction, 2.0f, Color.White);
                    }

                    //draw Canon
                    Rectangle sourceRec = new Rectangle(0, 0, Canon.Width, Canon.Height);
                    Rectangle destRec = new Rectangle(200, 450, Canon.Width, Canon.Height);
                    Vector2 origin = new Vector2(Canon.Width / 2.0f, Canon.Height / 2.0f);
                    float rotation = 0;
                    if (etat == GameState.Playing) {
                        rotation = (float)(Math.Atan2(directionBrute.Y, directionBrute.X) * (180.0 / Math.PI));
                    }
                    Raylib.DrawTexturePro(Canon, sourceRec, destRec, origin, rotation, Color.White);
                    Raylib.DrawTexture(SupportCanon,120,395,Color.White);

                    foreach(var b in listeDesBoulets) b.Dessiner();
                    foreach(var b in listeEnemies) b.Dessiner();

                    Raylib.DrawText("Score:" + score, 20, 20, 30, Color.White);
                    Raylib.DrawText("Munitions: " + munitions, 20, 60, 30, Color.White);
                    
                    for (int y = 0; y < Carte.GetLength(0); y++) {
                        for (int x = 0; x < Carte.GetLength(1); x++) 
                        {
                            int positionX = x * tailleBloc;
                            int positionY = y * tailleBloc;

                            if (Carte[y, x] == 1) 
                            {
                                if (y-1 >0 && y-1 < Carte.GetLength(0) && Carte[y-1 , x] == 1){
                                    Raylib.DrawTexture(Terre,positionX, positionY,Color.White);
                                }else if (Carte[y , x] == 1)
                                {
                                    if (x-1 >0 && x+1 < Carte.GetLength(1) && Carte[y , x - 1] == 1 && Carte[y , x + 1] == 1){  
                                        Raylib.DrawTexture(Herbe,positionX, positionY,Color.White);
                                    }
                                    else if (x-1 >0 && x+1 < Carte.GetLength(1) && Carte[y , x - 1] == 1)
                                    {
                                        Raylib.DrawTexture(HerbeGauche,positionX, positionY,Color.White);
                                    }
                                    else if (x-1 >0 && x+1 < Carte.GetLength(1) && Carte[y , x + 1] == 1)
                                    {
                                        Raylib.DrawTexture(HerbeDroite,positionX, positionY,Color.White);
                                    }else
                                    {
                                        Raylib.DrawTexture(HerbeSansContour,positionX, positionY,Color.White);
                                    }
                                }
                            }
                        }
                    }

                    if (etat == GameState.Victory)
                    {
                        AfficherFinDePartie(ref etat, ref currentLevel, largeur, hauteur, imgVictoire, true);
                    }
                    else if (etat == GameState.Defeat)
                    {
                        AfficherFinDePartie(ref etat, ref currentLevel, largeur, hauteur, imgVictoire, false);
                    }
                }
                EndDrawing();
            }
            CloseWindow();
        }

        static int[,] GenererMap(int niveau)
        {
            int lvl = niveau % 4;
            if (lvl == 1)
            {
                return new int[,] 
                {
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0 },
                    { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
                    { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
                    { 1, 1, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0, 1 },
                    { 1, 1, 0, 0, 0, 0, 0, 0, 2, 3, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
                    { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 ,1 ,1, 1, 1, 1, 1, 1, 1, 1 },
                };
            }
            else if (lvl == 2)
            {
                return new int[,] 
                {
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 1, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 2, 0, 0, 0, 0, 0, 1 },
                    { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 1 },
                    { 1, 1, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
                    { 1, 1, 0, 0, 0, 0, 0, 2, 2, 0, 3, 0, 0, 0, 0, 0, 0, 0, 1 },
                    { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 ,1 ,1, 1, 1, 1, 1, 1, 1, 1 },
                };
            }
            else if (lvl == 3)
            {
                return new int[,] 
                {
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 2, 2, 0, 0, 0, 0, 0, 0 },
                    { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 3, 2, 0, 0, 0, 0, 0, 1 },
                    { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 2, 2, 2, 0, 0, 0, 0, 0, 1 },
                    { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 0, 0, 0, 1, 1, 1 },
                    { 1, 1, 0, 0, 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1 },
                    { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1 },
                    { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 ,1 ,1, 1, 1, 1, 1, 1, 1, 1 },
                };
            }
            return new int[,] 
            {
                { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 1 },
                { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 1 },
                { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 0, 0, 0, 1, 1, 1 },
                { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 1, 1, 1 },
                { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 1, 1, 1, 1 },
                { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 ,1 ,1, 1, 1, 1, 1, 1, 1, 1 },
            };
        }

        static void InitLevel(int niveau, out List<Boulet> listeDesBoulets, out List<Enemies> listeEnemies, out int score, out int munitions, out int[,] carte)
        {
            listeDesBoulets = new List<Boulet>();
            listeEnemies = new List<Enemies>();
            score = 0;
            munitions = 20;
            carte = GenererMap(niveau);
            
            int tailleBloc = 100;
            
            for (int y = 0; y < carte.GetLength(0); y++)
            {
                for (int x = 0; x < carte.GetLength(1); x++)
                {
                    if (carte[y, x] == 2)
                    {
                        listeEnemies.Add(new Enemies(x * tailleBloc, y * tailleBloc, 90, true));
                        carte[y, x] = 0; // On retire de la carte visuelle
                    }
                    else if (carte[y, x] == 3)
                    {
                        listeEnemies.Add(new Enemies(x * tailleBloc, y * tailleBloc, 90, false));
                        carte[y, x] = 0; // On retire de la carte visuelle
                    }
                }
            }
        }

        static void AfficherMenu(ref GameState etat, int largeur, int hauteur, Texture2D background)
        {
            Raylib.DrawTextureEx(background, new Vector2(0,0), 0.0f, 2.0f, Color.White);
            Raylib.DrawText("ANGRY BIRDS", largeur / 2 - 200, hauteur / 4, 60, Color.Black);
            
            Rectangle btnPlay = new Rectangle(largeur / 2 - 100, hauteur / 2, 200, 60);
            Vector2 mousePos = Raylib.GetMousePosition();
            bool hover = Raylib.CheckCollisionPointRec(mousePos, btnPlay);
            
            Raylib.DrawRectangleRec(btnPlay, hover ? Color.DarkGreen : Color.Green);
            Raylib.DrawText("JOUER", (int)btnPlay.X + 50, (int)btnPlay.Y + 15, 30, Color.White);
            
            if (hover && Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                etat = GameState.Playing;
            }
        }

        static void AfficherFinDePartie(ref GameState etat, ref int currentLevel, int largeur, int hauteur, Texture2D imgVictoire, bool isVictory)
        {
            Raylib.DrawRectangle(0, 0, largeur, hauteur, new Color(0, 0, 0, 150));

            if (isVictory)
            {
                if (imgVictoire.Id != 0) {
                    Raylib.DrawTexture(imgVictoire, largeur / 2 - imgVictoire.Width / 2, hauteur / 2 - imgVictoire.Height / 2 - 100, Color.White);
                } else {
                    Raylib.DrawText("VICTOIRE !", largeur / 2 - 150, hauteur / 2 - 100, 60, Color.Yellow);
                }
            }
            else
            {
                Raylib.DrawText("DEFAITE !", largeur / 2 - 150, hauteur / 2 - 100, 60, Color.Red);
            }
            
            Rectangle btnMenu = new Rectangle(largeur / 2 - 100, hauteur / 2 + 50, 200, 60);
            Vector2 mousePos = Raylib.GetMousePosition();
            bool hover = Raylib.CheckCollisionPointRec(mousePos, btnMenu);
            
            Raylib.DrawRectangleRec(btnMenu, hover ? Color.DarkGray : Color.Gray);
            Raylib.DrawText("MENU", (int)btnMenu.X + 60, (int)btnMenu.Y + 15, 30, Color.White);
            
            if (hover && Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                etat = GameState.Menu;
                if (isVictory) currentLevel++; // Passe au niveau suivant
                else currentLevel = 1; // Retourne au niveau 1
            }
        }

        static void AjouterMob(List<Enemies> listeEnemies,int nbEnemies)
        {
            listeEnemies.Add(new Enemies(1100,500,90,false));
            nbEnemies += 1;
        }
    }
    
}