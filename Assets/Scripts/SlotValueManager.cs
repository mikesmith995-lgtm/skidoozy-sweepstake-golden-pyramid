using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using System.Threading;

public class SpinResult
{
    public List<int> result;
    public List<List<int>> playedSpin;
    public bool isFreeSpin;
    public bool isBonusGame;
}

public class PaytableEntry
{
    public OnData on { get; set; }
    public double[] pay { get; set; }
}

public class OnData
{
    public int[] occurs { get; set; }
    public int of { get; set; }
    public string mode { get; set; }
}
namespace Mkey
{


    public class SlotValueManager : MonoBehaviour
    {
        private int POOL_AMOUNT = 10;
        public delegate void CallBackAction();
        public delegate void ReelPosCallback(List<int> reelPos);
        private static SlotValueManager _instance = null;

        public static SlotValueManager Instance()
        {
            if (_instance == null)
            {
                _instance = new SlotValueManager();
            }
            return _instance;
        }

        void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }

            ChangeReelTextToNumber();
        }

        private int isComputing = 0;
        private bool isCompueted = false;
        private List<List<int>> reelPositionResult = new List<List<int>>();
        private static System.Random random = new System.Random();
        private List<int> reelCount = new List<int>();

        private string[] symbols = new string[] { "wild-egypt-girl", "A", "K", "Q", "J", "Ten", "Wick", "Ankh", "Eye", "Lotus", "Shen", "free-spin", "bonus-game" };
        private int[][] paylines = new int[][] {
        new int[] { 1, 1, 1, 1, 1 },
        new int[] { 0, 0, 0, 0, 0 },
        new int[] { 2, 2, 2, 2, 2 },
        new int[] { 0, 1, 2, 1, 0 },
        new int[] { 2, 1, 0, 1, 2 },
        new int[] { 1, 0, 1, 0, 1 },
        new int[] { 1, 2, 1, 2, 1 },
        new int[] { 0, 0, 1, 2, 2 },
        new int[] { 2, 2, 1, 0, 0 },
        new int[] { 1, 2, 1, 0, 1 },
        new int[] { 1, 0, 1, 2, 1 },
        new int[] { 0, 1, 1, 1, 0 },
        new int[] { 2, 1, 1, 1, 2 },
        new int[] { 0, 1, 0, 1, 0 },
        new int[] { 2, 1, 2, 1, 2 },
        new int[] { 1, 1, 0, 1, 1 },
        new int[] { 1, 1, 2, 1, 1 },
        new int[] { 0, 0, 2, 0, 0 },
        new int[] { 2, 2, 0, 2, 2 },
        new int[] { 0, 2, 2, 2, 0 }
    };

        private List<PaytableEntry> paytable = new List<PaytableEntry> {
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 1, mode = "line" }, pay = new double[] { 5, 5.5, 6 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 2, mode = "line" }, pay = new double[] { 4, 4.5, 5 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 3, mode = "line" }, pay = new double[] { 3, 3.5, 4 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 4, mode = "line" }, pay = new double[] { 2, 2.5, 3 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 5, mode = "line" }, pay = new double[] { 1, 1.5, 2 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 6, mode = "line" }, pay = new double[] { 10, 10.5, 11 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 7, mode = "line" }, pay = new double[] { 9, 9.5, 10 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 8, mode = "line" }, pay = new double[] { 8, 8.5, 9 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 9, mode = "line" }, pay = new double[] { 7, 7.5, 8 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 10, mode = "line" }, pay = new double[] { 6, 6.5, 7 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 11, mode = "scatter" }, pay = new double[] { 5, 30, 90 } },
        new PaytableEntry { on = new OnData { occurs = new int[] { 3, 4, 5 }, of = 12, mode = "scatter" }, pay = new double[] { 1, 2, 3 } }
    };

        private List<List<string>> reels = new List<List<string>>
    {
        new List<string>
        {
            "J", "J", "bonus-game", "Q", "Ankh", "free-spin", "Lotus", "Q", "Q", "J", "Ten", "Ten", "J", "J", "J", "J", "Ten", "Ten", "Ten", "Eye", "Ankh", "Ten", "A", "K", "Q", "Wick", "Q", "Wick", "J", "K", "J", "Ten", "Ten", "Q", "K", "A", "Q", "J", "J", "Ten", "Ten", "K", "J", "K", "Ten", "K", "Ankh", "Q", "Shen", "Q", "Lotus", "A", "Shen", "Ankh", "Ankh", "Eye", "Q", "Ten", "Wick", "K", "Q", "K", "Q", "Q", "Ten", "Ten", "Lotus", "Ankh", "Ten", "Wick", "J", "A", "Shen", "K", "Wick", "Ten", "A", "J", "Ten", "Ten", "Ten", "Q", "J", "A", "Q", "J", "Ten", "J", "Ten", "Ten", "Lotus", "Ten", "K", "Ten", "J", "Q", "Eye", "Ten", "J", "Shen", "A", "K", "Ten", "J", "Eye", "J", "Ten", "Q", "Ankh", "Ten", "J", "Wick", "Eye", "Ten", "Q", "J", "K", "J", "K", "Q", "K", "Lotus", "Q", "K", "wild-egypt-girl", "Eye", "Ten", "Shen", "J"
        },
        new List<string>
        {
            "A","Eye","bonus-game","J","Ten","free-spin","Q","Q","Ten","A","J","Ten","J","K","Lotus","Ten","Q","Shen","wild-egypt-girl","Shen","J","Ten","Shen","Wick","Ten","Q","A","Q","Ankh","Ten","Q","Ankh","Ten","J","Ten","Q","Q","Wick","Wick","J","J","K","Lotus","J","J","Ten","J","Lotus","Wick","J","Ankh","Ten","K","K","Q","Eye","Ankh","Q","Q","Ten","J","J","J","J","Eye","Eye","Ankh","Eye","Q","K","Ten","J","Ten","Ankh","Ten","Ten","K","J","Ten","Lotus","K","K","Ten","K","Q","Wick","K","Q","J","Ten","K","K","Ten","Lotus","J","Wick","Ten","Q","Ten","Ten","K","Lotus","J","Lotus","Eye","Ten","Shen","Ten","Ten","Ten","Q","J","Q","K","Ten","Ten","Shen","K","Q","Q","J","J","J","Shen","Ten","Lotus","A","Q","J"
        },
        new List<string>
        {
            "Lotus","wild-egypt-girl","bonus-game","Ten","J","free-spin","Q","J","Ten","Ten","K","Shen","Ankh","Lotus","A","Q","Ten","J","Q","Ten","K","J","Q","Q","Ten","Eye","Q","Ankh","Ten","Ten","Ten","Shen","J","J","Q","K","Ten","Q","Q","K","K","J","Ten","K","Q","J","Q","J","Eye","Eye","Wick","Ten","Ten","Q","Q","Ten","Ten","Eye","Ten","Wick","Ten","J","Ten","J","K","J","K","J","A","Ten","J","Wick","J","Ankh","K","Ten","Shen","J","Ten","J","Ten","K","Q","Shen","Ten","J","Q","Q","J","Q","Wick","Eye","Ten","Lotus","Ten","Lotus","Ten","J","Lotus","Ankh","Shen","Eye","K","J","J","Ankh","K","A","Ten","J","K","A","Q","Q","A","Shen","A","Shen","J","Ankh","Ten","J","K","Q","Ankh","Ten","K","Ten"
        },
        new List<string>
        {
            "Ten", "Ten", "bonus-game", "Ten", "Shen", "free-spin", "Shen", "J", "Q", "J", "Ten", "Ankh", "Q", "Q", "Shen", "Ten", "Ten", "Eye", "Ten", "J", "J", "Ten", "J", "Q", "Wick", "Ten", "J", "Ten", "J", "Ankh", "K", "J", "Q", "K", "J", "Ankh", "K", "Shen", "J", "Ten", "J", "J", "Q", "J", "K", "K", "Q", "Lotus", "K", "J", "Q", "K", "J", "K", "Q", "Ten", "K", "A", "K", "Ten", "Q", "J", "Wick", "J", "Eye", "J", "Q", "Wick", "J", "J", "K", "Ten", "J", "A", "K", "Q", "K", "Q", "Shen", "Ten", "J", "Ten", "Ten", "A", "Ten", "Lotus", "Ten", "Ten", "A", "Q", "Q", "Ten", "Ankh", "Ten", "J", "Q", "Eye", "Wick", "Ankh", "Q", "Ten", "J", "K", "Eye", "Lotus", "Ten", "J", "Wick", "Q", "Ten", "wild-egypt-girl", "Lotus", "Eye", "K", "Q", "Ten", "Ten", "Ten", "Ten", "Ankh", "Lotus", "Q", "Ten", "Eye", "Shen"
        },
        new List<string>
        {
            "Q","K","bonus-game","K","J","free-spin","Wick","Shen","Ten","Ankh","Wick","K","Ankh","Q","Ten","Ten","A","Ten","Wick","Q","J","K","Q","Shen","J","A","Q","Wick","K","K","Ten","A","J","A","Eye","Shen","K","Ten","J","J","J","Ten","J","Q","Q","J","K","J","Ten","Wick","J","Q","Ten","Eye","wild-egypt-girl","Ten","Ten","Q","Ten","Q","Lotus","Ten","Shen","Ten","Lotus","Q","Ten","J","Ten","Shen","Ten","Eye","Ten","Ten","K","J","Ten","J","Shen","J","Ankh","K","Q","A","Q","J","Eye","J","J","J","J","Ten","Ten","Ten","Q","K","Q","Lotus","Ankh","Ten","K","Q","J","Ten","Ten","Ten","K","Ten","K","Shen","Q","J","Lotus","Q","Ten","J","Ten","K","J","Lotus","Eye","J","Q","Wick","Ankh","A","Q"
        }
    };

        private List<List<int>> reelNumbers = new List<List<int>>();



        void Start()
        {



            for (int i = 0; i < 5; i++)
            {
                reelCount.Add(reels[i].Count);
                Debug.Log("<<<<" + reels[i].Count);
            }

            SpinResult spinResult = FindPlayedSpin(new List<int> { 12, 60, 44, 89, 109 });

            for (int i = 0; i < 5; i++) for (int j = 0; j < spinResult.playedSpin[i].Count; j++) Debug.LogWarning("<<" + spinResult.playedSpin[i][j] + ">>");

            // Debug.LogWarning("--------------------");

            for (int i = 0; i < spinResult.result.Count; i++)
            {
                // Debug.LogWarning("==" + spinResult.result[i]);
            }

        }

        void Update()
        {
            if (isComputing == POOL_AMOUNT && isCompueted == false)
            {
                isCompueted = true;
                isComputing = 0;

                Global.Instance().LoadDataEnded();
                Global.Instance().AddPositionList(reelPositionResult);
                // Debug.LogError("Stop coroutine");
            }
        }


        public void LoadData(int lines = 20)
        {

            // Debug.LogError("Start coroutine");
            ConstractValues(lines);
        }

        private async void ConstractValues(int lines = 20)
        {


            List<int> rands = new List<int>();
            List<List<int>> posList = new List<List<int>>();

            for (int i = 0; i < POOL_AMOUNT; i++)
            {
                // Generate random numbers on the main thread
                int rand = UnityEngine.Random.Range(1, lines + 1);
                if (i == 0) rand = 2;
                if (i == 1) rand = 2;
                rands.Add(rand);
            }
            // Debug.Log("===== Constract Values get randoms===== ");
            Global.Instance().AddPoolResultList(rands);

            List<int> pos = new List<int>();

            isComputing = 0;
            isCompueted = false;
            reelPositionResult.Clear();

            int index = 0;

            foreach (var rand in rands)
            {

                // Debug.Log("--" + rand);
                await Task.Run(() => GetReelPositionsThread(index++, lines, rand));
                // yield return StartCoroutine(GetReelPositionsCoroutine(index++, lines, rand));

                // Thread thread = new Thread(new ParameterizedThreadStart(GetReelPositionsThread));
                // thread.Start(new GetReelPositionParams(0, 20, rand));

                //pos = GetReelPositionsCoroutine(20, rand);
                //posList.Add(pos);
            }
        }


        private int CheckBonusGame(List<List<int>> playedSpin)
        {
            int count = 0;
            foreach (var reel in playedSpin)
            {
                foreach (var item in reel)
                {
                    if (item == 12) count++;
                }
            }
            return count >= 3 ? count : 0;
        }

        private int CheckFreeSpin(List<List<int>> playedSpin)
        {
            int count = 0;
            foreach (var reel in playedSpin)
            {
                foreach (var item in reel)
                {
                    if (item == 11) count++;
                }
            }
            return count >= 3 ? count : 0;
        }

        private int IsSameValues(List<int> values)
        {
            values.RemoveAll(item => item == 0);
            if (values.Count == 0) return 0;
            values.Sort();
            return values[0] == values[values.Count - 1] ? values[0] : 0;
        }

        private double GetValues(int number, int count)
        {
            foreach (var item in paytable)
            {
                if (item.on.of == number)
                {
                    return item.pay[count - 3];
                }
            }
            return 0;
        }

        private List<int> CalculatePlayedSpinValue(List<List<int>> playedSpin)
        {
            List<int> result = new List<int> { 0 };
            double winEntries = 0;

            for (int index = 0; index < paylines.Length; index++)
            {
                int currentNumber;
                if ((currentNumber = IsSameValues(new List<int> {
                playedSpin[0][paylines[index][0]], playedSpin[1][paylines[index][1]],
                playedSpin[2][paylines[index][2]], playedSpin[3][paylines[index][3]],
                playedSpin[4][paylines[index][4]]
            })) != 0)
                {
                    winEntries += GetValues(currentNumber, 5);
                }
                else if ((currentNumber = IsSameValues(new List<int> {
                playedSpin[0][paylines[index][0]], playedSpin[1][paylines[index][1]],
                playedSpin[2][paylines[index][2]], playedSpin[3][paylines[index][3]]
            })) != 0)
                {
                    winEntries += GetValues(currentNumber, 4);
                }
                else if ((currentNumber = IsSameValues(new List<int> {
                playedSpin[0][paylines[index][0]], playedSpin[1][paylines[index][1]],
                playedSpin[2][paylines[index][2]]
            })) != 0)
                {
                    winEntries += GetValues(currentNumber, 3);
                }

                result.Add((int)Math.Floor(winEntries * 2 + 0.01f));
            }

            return result;
        }

        private SpinResult FindPlayedSpin(List<int> reelPos)
        {
            List<List<int>> playedSpin = new List<List<int>>();

            for (int index = 0; index < reelPos.Count; index++)
            {
                List<int> temp = new List<int>();
                temp.Add(reelNumbers[index][(reelPos[index] + 2) % reelNumbers[index].Count]);
                temp.Add(reelNumbers[index][(reelPos[index] + 1) % reelNumbers[index].Count]);
                temp.Add(reelNumbers[index][reelPos[index]]);

                playedSpin.Add(temp);
            }

            List<int> result = CalculatePlayedSpinValue(playedSpin);
            bool isFreeSpin = CheckFreeSpin(playedSpin) > 0;
            bool isBonusGame = CheckBonusGame(playedSpin) > 0;

            return new SpinResult { result = result, playedSpin = playedSpin, isFreeSpin = isFreeSpin, isBonusGame = isBonusGame };
        }

        private int GetRandomNumber(int index)
        {

            if (reelCount.Count == 0)
            {
                for (int i = 0; i < 5; i++) reelCount.Add(reels[i].Count);
            }

            int randomNumber = random.Next(0, reelCount[index]);
            return randomNumber;
        }

        private void ChangeReelTextToNumber()
        {

            if (reels == null || reels.Count == 0)
            {
                Debug.LogError("Reels list is null or empty.");
                return;
            }

            if (symbols == null || symbols.Length == 0)
            {
                Debug.LogError("Symbols array is null or empty.");
                return;
            }

            try
            {
                foreach (var reel in reels)
                {
                    List<int> temp = new List<int>();

                    foreach (var item in reel)
                    {
                        int itemIndex = Array.FindIndex(symbols, s => s.Equals(item));

                        if (itemIndex == -1)
                        {
                            Debug.LogError($"Item '{item}' not found in symbols array.");
                            // Handle the error appropriately, e.g., skip the item or use a default index.
                            continue;
                        }

                        temp.Add(itemIndex);
                    }

                    reelNumbers.Add(temp);
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Exception occurred in ChangeReelTextToNumber: " + e.ToString());
                throw;  // Rethrow the exception to handle it further up if needed
            }
        }

        public void GetReelPositionsThread(int threadIndex, int line, int targetNumber)
        {
            List<int> reelPos = new List<int>();

            while (true)
            {
                reelPos.Clear();

                // Generate reel positions
                for (int i = 0; i < 5; i++)
                {
                    reelPos.Add(GetRandomNumber(i));

                    // Debug.LogError(reelPos[i] + "   ===    " + line + "   >><<   " + targetNumber);
                }

                // Check if the condition is met
                SpinResult result = FindPlayedSpin(reelPos);

                if (targetNumber == 3)
                {
                    if (result.isBonusGame && result.result[line] == 0)
                    {
                        reelPositionResult.Add(reelPos);
                        isComputing++;
                        // Debug.LogError("{"+threadIndex+"}--->" + targetNumber + " :: " + reelPos[0] + ", " + reelPos[1] + ", " + reelPos[2] + ", " + reelPos[3] + ", " + reelPos[4]);

                        return;
                    }

                }
                else if (targetNumber == 2)
                {
                    if (result.isFreeSpin && result.result[line] == 0)
                    {
                        reelPositionResult.Add(reelPos);
                        isComputing++;
                        // Debug.LogError("{"+threadIndex+"}--->" + targetNumber + " :: " + reelPos[0] + ", " + reelPos[1] + ", " + reelPos[2] + ", " + reelPos[3] + ", " + reelPos[4]);

                        return;
                    }

                }
                else if (result.result[line] == targetNumber * 2)
                {
                    reelPositionResult.Add(reelPos);
                    isComputing++;
                    // Debug.LogError("("+threadIndex+")--->" + targetNumber + " :: " + reelPos[0] + ", " + reelPos[1] + ", " + reelPos[2] + ", " + reelPos[3] + ", " + reelPos[4]);
                    return;
                }
            }
        }

        public class GetReelPositionParams
        {
            public int index { get; private set; }
            public int line { get; private set; }
            public int targetNumber { get; private set; }

            public GetReelPositionParams(int _index, int _line, int _targetNumber)
            {
                index = _index;
                line = _line;
                targetNumber = _targetNumber;
            }
        }


    }
}