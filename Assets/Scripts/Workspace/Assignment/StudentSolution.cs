using AssignmentSystem.Services;
using Codice.Client.BaseCommands;
using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;
using Debug = AssignmentSystem.Services.AssignmentDebugConsole;

namespace Assignment
{
    public class StudentSolution : MonoBehaviour, IAssignment
    {

        #region Lecture

        public void LCT01_SyntaxArray()
        {
            string[] ironManSuit = new string[2];
            ironManSuit[0] = "Mark I";
            ironManSuit[1] = "Mark II";
            string tonyStarkWear = ironManSuit[0];
            Debug.Log($"TonyStark Wear: {tonyStarkWear}");
            Debug.Log($"Room size: {ironManSuit.Length}");
            Debug.Log(ironManSuit[0]);
            Debug.Log(ironManSuit[1]);
        }

        public void LCT02_ArrayInitialize()
        {
            string[] spiderMan = {
                "Classic SpiderMan", //0
                "Black Suit", //1
                "Iron Spider Suit" //2
            };
            int size = spiderMan.Length;
            Debug.Log($"Room size: {size}");
            Debug.Log(spiderMan[0]);
            Debug.Log(spiderMan[1]);
            Debug.Log(spiderMan[2]);

            string[] batMan = {
                "Classic BatMan", //0
                "White bat" //1
            };
            int size2 = batMan.Length;
            Debug.Log($"Room size: {size2}");
            Debug.Log(batMan[0]);
            Debug.Log(batMan[1]);
        }

        public void LCT03_SyntaxLoop()
        {
            for (int i = 0; i < 10; i++) //i < 10
            {
                Debug.Log("<10 : " + i);
            }
            Debug.Log("===");
            for (int i = 1; i <= 10; i++) //i <= 10
            {
                Debug.Log("<=10 : " + i);
            }
        }

        public void LCT04_LoopAndArray(string[] ironManSuitNames)
        {
            for (int i = 0; i < ironManSuitNames.Length; i++)
            {
                Debug.Log(ironManSuitNames[i]);
            }
            Debug.Log("===");
            for (int i = 0; i < ironManSuitNames.Length; i += 2)
            {
                Debug.Log(ironManSuitNames[i]);
            }
        }

        public void LCT05_Syntax2DArray()
        {
            int[,] my2DArray;
            my2DArray = new int[2, 2] {
                { 1, 2 },
                { 3, 4 }
            };
            Debug.Log($"my2DArray[0, 0] = {my2DArray[0, 0]}");
            Debug.Log($"my2DArray[0, 1] = {my2DArray[0, 1]}");
            Debug.Log($"my2DArray[1, 0] = {my2DArray[1, 0]}");
            Debug.Log($"my2DArray[1, 1] = {my2DArray[1, 1]}");

            my2DArray[0, 1] = 6;
            my2DArray[1, 1] = 8;

            Debug.Log("After change value");
            Debug.Log($"my2DArray[0, 1] = {my2DArray[0, 1]}");
            Debug.Log($"my2DArray[1, 1] = {my2DArray[1, 1]}");
        }

        public void LCT06_SizeOf2DArray(int[,] my2DArray)
        {
            int[,] testArray = { { 1, 2, 3, 4, 5}, { 1, 2, 3, 4, 5 }, { 1, 2, 3, 4, 5 } };
            Debug.Log($"rows = {my2DArray.GetLength(0)}");
            Debug.Log($"cols = {my2DArray.GetLength(1)}");

        }

        public void LCT07_SyntaxNestedLoop(int columns, int rows)
        {
            for (int i = 0; i < rows; i++)
            {
                string row = "";
                for (int j = 0; j < columns; j++)
                {
                    row += "*";
                }
                Debug.Log(row);
            }

        }

        #endregion

        #region Assignment

        public void AS01_RandomItemDrop(GameObject[] items)
        {
            if (items.Length == 0)
            {
                Debug.Log("No items");
                return;
            }
            int itemsIndex = UnityEngine.Random.Range(0, items.Length); //random odject
            GameObject selectedItem = items[itemsIndex];
            Instantiate(selectedItem, new Vector2(0, 0), Quaternion.identity);
            Debug.Log($"Got item: {selectedItem.name}");

        }

        public void AS02_NestedLoopForCreate2DMap(GameObject[] floorTiles, int columns, int rows)
        {
            for (int x = 0; x < columns; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    GameObject floorPrefeb = floorTiles[UnityEngine.Random.Range(0, floorTiles.Length)];
                    GameObject nameTitles = Instantiate(floorPrefeb, new Vector2(x, y), Quaternion.identity);
                    nameTitles.name = $"[{x}:{y}]";
                    Debug.Log(nameTitles.name);
                }
            }
        }

        public void AS03_NestedLoopForMakingWallAround(GameObject wall, int columns, int rows)
        {

            for (int x = 0; x < columns; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    if (x == 0 || x == columns - 1 || y == 0 || y == rows - 1)
                    {
                        GameObject nameTitles =  Instantiate(wall, new Vector2(x, y), Quaternion.identity);
                        nameTitles.name = $"[{x}:{y}]";
                        Debug.Log(nameTitles.name);
                    }
                }
            }
        }

        public void AS04_AttackEnemy(int[] enemyHP, int damage, int target)
        {
            //int hp = enemyHP.Length;
            //int minLimit = 0;
            //int result = Math.Max(enemyHP.Length, minLimit);

            //int firstEnermy = enemyHP[0] -= damage;
            //int lastEnermy = enemyHP[enemyHP.Length - 1] -= damage;
            //int targetEnermy = enemyHP[target] -= damage;

            //if (firstEnermy < 0 || lastEnermy < 0 || targetEnermy < 0)
            //{
            //    enemyHP[enemyHP.Length] = 0;
            //}
            //Debug.Log($"FirstEnemy hp :{firstEnermy}");
            //Debug.Log($"LastEnemy hp :{lastEnermy}");
            //Debug.Log($"TargetEnemy {target} hp :{targetEnermy}");

            enemyHP[0] = Math.Max(0 , enemyHP[0] -= damage);
            Debug.Log ($"FirstEnemy hp :{enemyHP[0]}");
            
            enemyHP[enemyHP.Length - 1] = Math.Max(0, enemyHP[enemyHP.Length - 1] -= damage);
            Debug.Log($"LastEnemy hp :{enemyHP[enemyHP.Length - 1]}");
           
            enemyHP[target] = Math.Max(0, enemyHP[target] -= damage);
            Debug.Log($"TargetEnemy {target} hp :{enemyHP[target]}");

        }

        public void AS05_DynamicIterationLoop(int n)
        {
            for (int i = 0; i < n; i++)
            {
                Debug.Log(i);
            }
        }

        public void AS06_WhileLoopAndArray(string[] ironManSuitNames)
        {
            for (int i = 0; i < ironManSuitNames.Length; i++)
            {
                Debug.Log(ironManSuitNames[i]);
            }
            Debug.Log("===");
            for (int i = 0; i < ironManSuitNames.Length; i += 2)
            {
                Debug.Log(ironManSuitNames[i]);
            }
        }

        public void AS07_HealTargetAtIndex(int[] heroHPs, int heal, int targetIndex)
        {
            int firstHeal = heroHPs[0] += heal;
            int lastHeal = heroHPs[heroHPs.Length - 1] += heal;
            int targetHeal = heroHPs[targetIndex] += heal;

            Debug.Log($"FirstHero hp :{firstHeal}");
            Debug.Log($"LastHero hp :{lastHeal}");
            Debug.Log($"TargetHero {targetIndex} hp :{targetHeal}");
        }

        public void AS08_RandomPickingDialogue(string[] dialogues)
        {
            int randomIndex = UnityEngine.Random.Range(0, dialogues.Length);
            string dialoguesRandom = dialogues[randomIndex];
            Debug.Log(dialoguesRandom);

        }

        public void AS09_MultiplicationTable(int n)
        {
            for (int i = 1; i <= 12; i++)
            {
                Debug.Log($"{n}x{i}={n * i}");
            }
        }

        public void AS10_FindSummationFromZeroToNUsingWhileLoop(int n)
        {
            int i = 0;
            int sum = 0;
            while (i <= n)
            {
                sum += i;
                i++;
            }
            Debug.Log($"ผลรวมของ n จาก 0 ถึง {n} คือ {sum}");
        }

        public void AS11_SpawnEnemies(int[] enemyHPs, GameObject enemyPrefab)
        {
            for (int i = 0; i < enemyHPs.Length; i++)
            {
                Vector2 spaw = new Vector2(i + 1, 0);
                GameObject enemy = Instantiate(enemyPrefab, spaw, Quaternion.identity);
                Debug.Log($"new enemy at position x = {spaw.x}");
            }

        }

        public IEnumerator AS12_CountTime(float CountTime)
        {
            float timer = 0f;
            while (timer < CountTime)
            {
                timer += Time.deltaTime;
                if (timer >= CountTime)
                {
                    timer = CountTime;
                }
                Debug.Log($"timer : {timer.ToString("F2")}");
                yield return null;
            }
            Debug.Log($"End timer : {timer.ToString("F2")}");
        }

        public void AS13_SumOfNumbersInRow(int[,] matrix, int row)
        {
            int sum = 0;
            for (int i = 0; i < matrix.GetLength(1); i++)
            {
                sum += matrix[row, i];
            }
            Debug.Log(sum);
        }

        public void AS14_SumOfNumbersInColumn(int[,] matrix, int column)
        {
            int sum = 0;
            for (int i = 0; i < matrix.GetLength(1); i++)
            {
                sum += matrix[i, column];
            }
            Debug.Log(sum);
        }

        public void AS15_MakeTheTriangle(int size)
        {
            for (int i = 0; i < size; i++)
            {
                string row = "";
                for (int j = 0; j <= i; j++)
                {
                    row += "*";
                }
                Debug.Log(row);
            }
        }

        public void AS16_MultiplicationTableOf_2_3_and_4()
        {
            for (int i = 1; i <= 12; i++)
            {
                string row = "";
                row += "2 x " + i + " = " + (2 * i) + "\t";
                row += "3 x " + i + " = " + (3 * i) + "\t";
                row += "4 x " + i + " = " + (4 * i);
                Debug.Log(row);
            }
        }

        #endregion

        #region Extra assignment

        public void EX_01_TicTacToeGame_TurnPlay(string[,] board, string playerTurn, int row, int column)
        {
            throw new System.NotImplementedException();
        }

        private void PrintBoard(string[,] board)
        {
            StringBuilder sb = new();
            for (int i = 0; i < 3; i++)
            {
                sb.AppendLine("-------------");
                sb.AppendLine("| " + board[i, 0] + " | " + board[i, 1] + " | " + board[i, 2] + " |");
            }
            sb.AppendLine("-------------");
            Debug.Log(sb.ToString());
        }
        #endregion
    }

}
