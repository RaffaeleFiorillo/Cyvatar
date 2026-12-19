using Cyvatar.src.Battle.Effects;
using Cyvatar.src.Battle.Interactables.Damagers;
using Cyvatar.src.Battle.Interactables;
using Cyvatar.src.Battle.Warriors;
using Cyvatar.src.Battle.Warriors.Player;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Cyvatar.src.Battle.Interactables.Buffs;

namespace Cyvatar.src.Battle
{
    public class BattleField : IDisposable
    {
        #region Properties

        public const int ColumnCount = 10;
        public const int RowCount = 4;
        public static List<List<FieldCell>> Grid = new List<List<FieldCell>>();

        // Game Actors
        private BasePlayer _player;
        // private EnemyGenerator _enemyGenerator;
        public static List<Enemy> Enemies = new List<Enemy>();
        public static List<Damager> Damagers = new List<Damager>();
        public static List<Buff> Buffs = new List<Buff>();
        public static List<FieldCellEffect> FieldEffects = new List<FieldCellEffect>();

        // Assets
        private Texture2D _background;
        private Texture2D _gridImage;
        private Vector2 _gridCoo = new Vector2(0, 430);
        private Texture2D _frontBase;

        #endregion Properties

        public BattleField()
        {
            List<Type> enemyTypes = new List<Type>() { typeof(Goblin) };
            for (int x = 0; x < ColumnCount; x++)
            {
                List<FieldCell> column = new List<FieldCell>();

                for (int y = 0; y < RowCount; y++)
                {
                    var cellSide = x < (int)ColumnCount / 2 ? FieldSide.Player : FieldSide.Enemy;
                    column.Add(new FieldCell(x, y, cellSide));
                }
                    
                Grid.Add(column);
            }
        }

        public void PrintGrid()
        {
            for (int c = 3; c >= 0; c--)
            {
                string line = "";
                for (int r = 0; r < 10; r++)
                    line += Grid[r][c].warrior != null ? "1" : "0";

                Debug.WriteLine(line);
            }
            Debug.WriteLine("\n");
        }

        public void Load()
        {
            // === Load images (runtime loading style) ===
            _background = GraphicManager.LoadImage(Path.Combine("Battle", "Fields", "GrassField", "Field.png"));
            _gridImage = GraphicManager.LoadImage(Path.Combine("Battle", "Fields", "Grid.png"));
            _frontBase = GraphicManager.LoadImage(Path.Combine("Battle", "Fields", "GrassField", "Base.png"));

            // Create player
            _player = new BlasterPlayer();
            Grid[_player.X][_player.Y].warrior = _player;

            // Field.PrintGrid();

            // AddToBattleField(new SpearGoblin());
            // AddToBattleField(new ArcherGoblin());
            //  AddToBattleField(new ArcherGoblin());
            AddToBattleField(new ShamanGoblin());
            AddToBattleField(new ShamanGoblin());

            // AddToBattleField(new LavaFloorEffect(0, 0));
            // AddToBattleField(new LavaFloorEffect(6, 2));
        }

        #region Warrior

        /// <summary>
        /// If the Warrior is an Enemy, it is also added to the active Enemies (the list BattleField.Enemies).
        /// </summary>
        /// <param name="warrior"></param>
        public static void AddToBattleField(Warrior warrior)
        {
            if (warrior is Enemy) Enemies.Add((Enemy)warrior);
            Grid[warrior.X][warrior.Y].warrior = warrior; // Add warrior to grid (specific cell)
        }

        /// <summary>
        /// Checks if a Warrior is allowed to be (moved) on a Cell.
        /// </summary>
        /// <param name="warrior"></param>
        /// <param name="x">X coordinate of the cell that is being checked</param>
        /// <param name="y">Y coordinate of the cell that is being checked</param>
        /// <returns>true: The warrior can be placed on the Cell; false: The warrior cannot be placed on the Cell</returns>
        public static bool IsAllowedOnCell(Warrior warrior, int x, int y)
        {
            if (x >= 0 && x < ColumnCount && y >= 0 && y < RowCount)
                return !Grid[x][y].IsUnoccupied && warrior.Side == Grid[x][y].Side;
            return false;
        }

        /// <summary>
        /// Moves the Warrior to a specific Cell of the Grid.
        /// </summary>
        public static void MoveToCell(Warrior warrior, int newX, int newY)
        {
            Grid[warrior.X][warrior.Y].warrior = null; // Remove warrior from previous position
            Grid[newX][newY].warrior = warrior;  // Place warrior into new position
        }

        /// <summary>
        /// Removes the Warrior from the BattleField (the specific Cell of the Grid where it was placed).
        /// If the Warrior is an Enemy, it is also removed from the active Enemies (the list BattleField.Enemies).
        /// </summary>
        public static void RemoveFromCell(Warrior warrior)
        {
            Grid[warrior.X][warrior.Y].warrior = null; // Remove warrior from previous position
        }

        #endregion Warrior

        #region Effects

        /// <summary>
        /// Adds the Effect to the BattleField, in a specific Cell of the Grid.
        /// The Effect is also added to the active Effects (the list BattleField.FieldEffects).
        /// </summary>
        public static void AddToBattleField(FieldCellEffect effect)
        {
            Grid[effect.X][effect.Y].Effect?.Dispose();  // Remove Eventual Effect that was on Cell
            FieldEffects.Add(effect);
            Grid[effect.X][effect.Y].Effect = effect; // Add effect to grid (specific cell)
        }

        /// <summary>
        /// Checks if an Effect is allowed to be (moved) on a Cell.
        /// </summary>
        /// <param name="x">X coordinate of the cell that is being checked</param>
        /// <param name="y">Y coordinate of the cell that is being checked</param>
        /// <returns>true: The Effect can be placed on the Cell; false: The Effect cannot be placed on the Cell</returns>
        public static bool IsAllowedOnCell(FieldCellEffect effect, int x, int y)
        {
            return Grid[x][y].Effect == null;
        }

        /// <summary>
        /// Removes the Effect from the BattleField (the specific Cell of the Grid where it was placed).
        /// The Effect is also removed from the active Effects (the list BattleField.FieldEffects).
        /// </summary>
        public static void RemoveFromCell(FieldCellEffect effect)
        {
            Grid[effect.X][effect.Y].RemoveFieldEffect();
        }

        #endregion Effects

        public static void SetDangerZone(int x, int y, bool isDanger)
        {
            Grid[x][y].IsDangerZone = isDanger;
        }

        public void Update(List<string> pressedButtons)
        {
            // Player actions
            _player.Act(pressedButtons);
            _player.Update();

            foreach (var enemy in Enemies) { enemy.Update(); }
            foreach (var effect in FieldEffects) { effect.Update(); }
            // foreach (var buff in Buffs.Where(b => !b.ToBeDeleted)){buff.Update();}

            // Go through all Damagers on the Player's side (The ones that damage the Enemies)
            foreach (var damager in Damagers.Where(d => d.Origin == OriginType.FriendlyFire && !d.ToBeDeleted))
            {
                damager.Update();

                // Collision Logic for Enemy-Damager
                foreach (var enemy in Enemies.Where(e => !e.IsDead && e.Y == damager.Y))
                {
                    if (enemy.CollidesWith(damager.GetHitbox()))
                    {
                        enemy.TakeDamageFrom(damager);
                        damager.ApplyHitEffect();
                    }
                }
            }

            // Go through all Damagers on the Enemies' side (The ones that damage the Player)
            foreach (var damager in Damagers.Where(d => d.Origin == OriginType.EnemyFire && !d.ToBeDeleted))
            {
                // Updating the damager
                damager.Update();

                // Collision Logic for Enemy-Damager
                if (_player.Y == damager.Y && _player.CollidesWith(damager.GetHitbox()))
                {
                    _player.TakeDamageFrom(damager);
                    damager.ApplyHitEffect();
                }
            }

            // Apply all Cell Effects
            foreach (var cell in Grid.SelectMany(cl => cl).Where(c => c.warrior != null && c.Effect != null))
            {
                if (cell.Effect.State == CellEffectState.Active)
                    cell.Effect.ApplyEffect(cell.warrior);
                else if (cell.Effect.State == CellEffectState.Dead)
                    cell.RemoveFieldEffect();
            }

            // Remove all "dead" Damagers, Enemies and Effects
            Damagers = Damagers.Where(d => !d.ToBeDeleted).ToList();
            Buffs =  Buffs.Where(d => !d.ToBeDeleted).ToList();
            FieldEffects = FieldEffects.Where(e => !e.HasEnded).ToList();
            Enemies = Enemies.Where(e => !e.IsDead).ToList();
        }

        public void Draw()
        {
            // Background
            GraphicManager.Draw(_background, Vector2.Zero, Color.White);
            
            foreach (var effect in FieldEffects) { effect.Draw(); }
            foreach (var cell in Grid.SelectMany(cl => cl).Where(c => c.IsDangerZone)) { cell.DisplayDangerZone(); }
            GraphicManager.Draw(_gridImage, _gridCoo, Color.White);

            // For the depth to be accurate, the drawing order of the rows is top -> bottom
            for (int y= RowCount+1; y >= -1; y--)  // There is an extra layer of depth
            {
                if (_player.Y == y) _player.Draw();

                // Drawing the Enemies
                foreach (var enemy in Enemies.Where(e => e.Y == y)) { enemy.Draw(); }

                // Drawing the Damagers
                foreach (var damager in Damagers.Where(d => d.Y == y)) { damager.Draw(); }

                // Drawing Buffs
                foreach (var buff in Buffs.Where(d => d.Y == y)) { buff.Draw(); }
            }

            // Front Base
            GraphicManager.Draw(_frontBase, new Vector2(0, GameSceneManager.ScreenHeight - _frontBase.Height), Color.White);
        }

        public void Dispose()
        {
            _background?.Dispose();
            _gridImage?.Dispose();
            _frontBase?.Dispose();

            foreach (var enemy in Enemies) enemy.Dispose();
            Enemies.Clear();
            foreach (var effect in FieldEffects) effect.Dispose();
            FieldEffects.Clear();
            foreach (var damager in Damagers) damager.Dispose();
            Damagers.Clear();
            foreach (var damager in Buffs) damager.Dispose();
            Buffs.Clear();

            _player?.Dispose();
        }
    }


    public enum FieldSide
    {
        /// <summary>
        /// The FieldCell with this FieldSide informs that only the player (and allies) can step on it when unoccupied.
        /// </summary>
        Player,

        /// <summary>
        /// The FieldCell with this FieldSide informs that only the enemies can step on it when unoccupied.
        /// </summary>
        Enemy
    }

    public class FieldCell
    {
        #region Properties

        /// <summary>
        /// Image displayed on top of a cell to inform of a DangerZone.
        /// </summary>
        public static Texture2D DangerZoneImage = GraphicManager.LoadImage(Path.Combine("Battle", "Effects", "DangerZone.png"));

        public int X;
        public int Y;
        public Vector2 Coo;

        /// <summary>
        /// Informs which kind of warriors can step on it when unoccupied.
        /// </summary>
        public FieldSide Side;

        /// <summary>
        /// The instance of Warrior that is placed on this Cell of the Grid.
        /// </summary>
        public Warrior warrior;

        /// <summary>
        /// The Cell can have a special Effect in case some Warrior steps on it.
        /// </summary>
        public FieldCellEffect Effect;

        /// <summary>
        /// There is an imminent danger coming to this cell.
        /// </summary>
        public bool IsDangerZone;

        /// <summary>
        /// This Flag informs if a Warrior can move on this Cell (true) or not (false).
        /// </summary>
        public bool IsUnoccupied { get => warrior != null; }

        #endregion Properties

        public FieldCell(int x, int y, FieldSide side)
        {
            X = x; Y = y;
            Side = side;
            Coo = GetCellCoo(X, Y);
        }

        /// <summary>
        /// The Pixel Coordinates of the center of a cell that is localized on a certain position of the BattleField's Grid.
        /// </summary>
        /// <param name="x">X coordinate of the Cell on the BattleField's Grid.</param>
        /// <param name="y">Y coordinate of the Cell on the BattleField's Grid.</param>
        /// <returns></returns>
        public static Vector2 GetCellCenterCoo(int x, int y)
        {
            Vector2 celCoo = GetCellCoo(x, y);
            return new Vector2(celCoo.X + 89, celCoo.Y + 65);
        }

        public static Vector2 GetCellCoo(int x, int y)
        {
            return new Vector2(189*x + 20, -143*y + 872);
        }

        public void RemoveFieldEffect()
        {
            Effect.Dispose();
            Effect = null; 
        }

        public void DisplayDangerZone()
        {
            GraphicManager.Draw(DangerZoneImage, Coo, Color.White * 0.5f);
        }
    }
}
