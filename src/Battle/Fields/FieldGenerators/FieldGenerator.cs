using Cyvatar.src.Battle.Warriors;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Cyvatar.src.Battle.Fields
{
    public abstract class FieldGenerator
    {
        #region Properties 

        protected BattleField FieldReference;

        protected List<Type> EnemyTypes;
        protected Type PlayerType;

        protected int MaxEnemyCount;
        protected int MinEnemyCount;

        protected int MaxEnemyLevel;
        protected int MinEnemyLevel;

        #endregion Properties

        public FieldGenerator(BattleField fieldReference) { FieldReference = fieldReference; }

        protected static List<Point> GetAvailableWarriorCoordinates(FieldSide side)
        {
            return BattleField.Grid
                .SelectMany(column => column)
                .Where(cell => cell.Side == side && cell.warrior == null)
                .Select(cell => new Point(cell.X, cell.Y))
                .ToList();
        }

        /// <summary>
        /// Create a certain amount of Enemies. Each enemy has a unique position.
        /// The probability of a certain type of Enemy to be created depends on the associated weight.
        /// </summary>
        /// <param name="enemyCount">Number of enemies to create.</param>
        /// <param name="enemyTypesWeights">The weights associated to each Type of enemy in the EnemyTypes list.</param>
        /// <exception cref="InvalidOperationException"></exception>
        protected List<Enemy> CreateRandomEnemies(int enemyCount, List<float> enemyTypesWeights)
        {
            List<(Type type, float weight)> weightedTypes = new List<(Type item, float weight)>();
            if (enemyTypesWeights.Count == EnemyTypes.Count)
                for (int i = 0; i < EnemyTypes.Count; i++)
                {
                    weightedTypes.Add((EnemyTypes[i], enemyTypesWeights[i]));
                }

            List<Point> availableCoordinates = GetAvailableWarriorCoordinates(FieldSide.Enemy);

            if (availableCoordinates.Count < enemyCount)
                throw new InvalidOperationException("Not enough available coordinates to spawn all enemies.");

            List<Enemy> enemies = new List<Enemy>();
            for (int i=0; i < enemyCount; i++)
            {
                // Choose and reserve a random coordinate.
                int coordinateIndex = Utils.Random.RandInt(availableCoordinates.Count);
                Point spawnPoint = availableCoordinates[coordinateIndex];

                availableCoordinates.RemoveAt(coordinateIndex);

                // Choose enemy type.
                Type enemyType = weightedTypes.Count > 0
                    ? Utils.Random.ChooseWeighted(weightedTypes)
                    : Utils.Random.ChooseRandom(EnemyTypes);

                Enemy enemy = (Enemy)Activator.CreateInstance(enemyType, spawnPoint.X, spawnPoint.Y);
                enemies.Add(enemy);
            }

            return enemies;
        }

        /// <summary>
        /// Prepares the instance of BattleField that the FieldGenerator holds as reference.
        /// </summary>
        public abstract void GenerateBattleField();
    }
}

// 0002 0000 3617 9408 1012 1