using Cyvatar.src.Battle.Fields;
using Cyvatar.src.Battle.Warriors;
using Cyvatar.src.Battle.Warriors.Player;
using Cyvatar.src.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;


namespace Cyvatar.src.Battle.Fields
{
    public class RandomFieldGenerator : FieldGenerator
    {

        private List<float> EnemyWeights = new List<float>();
        private readonly List<string> FieldNames = new List<string> {"Grass", "CrystalCave"}; // , "GothicCastle", 

        public RandomFieldGenerator(BattleField fieldReference) : base(fieldReference)
        {
            FieldReference = fieldReference;

            EnemyTypes  = new List<Type> {
                typeof(ArcherGoblin),
                typeof(SpearGoblin),
                typeof(ShamanGoblin)
            };
            EnemyWeights = new List<float>
            {
                0.5f,
                0.3f,
                0.2f
            };


            PlayerType = typeof(BlasterPlayer);

            MaxEnemyCount = 20;
            MinEnemyCount = 1;

            MaxEnemyLevel = 5;
            MinEnemyLevel = 1;
        }

        public override void GenerateBattleField()
        {
            FieldReference.Name = Utils.Random.ChooseRandom(FieldNames);

            // Create player
            FieldReference.AddToBattleField( (BasePlayer)Activator.CreateInstance(PlayerType) );

            int enemyCount = Utils.Random.RandRange(MinEnemyCount, MaxEnemyCount);
            Debug.WriteLine($"Enemy Count: {enemyCount}");
            List<Enemy> enemies = CreateRandomEnemies(
                enemyCount,
                EnemyWeights
            );

            foreach(Enemy enemy in enemies)
            {
                FieldReference.AddToBattleField(enemy);
            }
        }
    }
}