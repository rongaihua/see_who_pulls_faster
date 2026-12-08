//---------------------------------------------------------------------------------------
// Copyright (c) rongaihua 2023-2030
// Author: rongaihua
// Date: 2026-12-07
// Desc: 关卡核心的离线自检工具，不依赖 Unity，直接 dotnet run
//---------------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using SeeWho.Common;
using SeeWho.Common.Balls;
using SeeWho.Common.Level;

namespace LevelLab
{
    /// <summary>
    /// 命令行自检：规则、求解器、生成器、球堆玩法
    /// </summary>
    internal static class Program
    {
        private static int sFailures;

        private static void Main()
        {
            TestStraightBoarding();
            TestUnsolvableColor();
            TestParkThenBoard();
            TestWaitingOverflow();
            TestIncompleteBusDeadlock();
            TestReplayGeneratedSolutions();
            TestGeneratorDeterminism();
            TestGeneratedLevelsAreSolvable();
            TestLargeLevelPerformance();
            PrintSamples();

            TestBallAbsorbAndDrop();
            TestBallRoadDropAndRefill();
            TestEnergy();
            TestWallet();
            TestLevelPack();
            TestBallGeneration();
            PrintBallSample();

            Console.WriteLine();
            Console.WriteLine(sFailures == 0 ? "全部通过" : "失败 " + sFailures + " 项");
            Environment.Exit(sFailures == 0 ? 0 : 1);
        }

        /// <summary>
        /// 三个人一辆车，一步一个，三步通关
        /// </summary>
        private static void TestStraightBoarding()
        {
            var level = MakeLevel(3, 3, 1, 5, new[] { 0, 0, 0 }, new[] { 0 });
            var result = LevelSolver.Solve(level);

            Check("直接上车：有解", result.Solvable);
            Check("直接上车：三步", result.Moves.Count == 3);
            Check("直接上车：全是队头上车",
                result.Moves.Count == 3 && result.Moves.All(m => m.Kind == MoveKind.BoardFromQueue));
        }

        /// <summary>
        /// 队伍里只有蓝色，车全是红色，永远上不去
        /// </summary>
        private static void TestUnsolvableColor()
        {
            var level = MakeLevel(3, 2, 1, 5, new[] { 1, 1 }, new[] { 0 });
            var result = LevelSolver.Solve(level);

            Check("颜色对不上：无解", !result.Solvable && !result.Aborted);
        }

        /// <summary>
        /// 蓝色的人先站到候车区，等红色车装满开走、蓝色车进站之后再上
        /// </summary>
        private static void TestParkThenBoard()
        {
            var level = MakeLevel(3, 3, 1, 5, new[] { 1, 1, 1, 0, 0, 0 }, new[] { 0, 1 });
            var result = LevelSolver.Solve(level);

            Check("候车转运：有解", result.Solvable);
            Check("候车转运：九步", result.Moves.Count == 9);
            Check("候车转运：前三步是候车",
                result.Moves.Count == 9 && result.Moves.Take(3).All(m => m.Kind == MoveKind.ParkFromQueue));
            Check("候车转运：最后三步从候车区上车",
                result.Moves.Count == 9 && result.Moves.Skip(6).All(m => m.Kind == MoveKind.BoardFromWaiting));
        }

        /// <summary>
        /// 候车区只有一个位置，第三个人没地方站就卡死
        /// </summary>
        private static void TestWaitingOverflow()
        {
            var level = MakeLevel(3, 3, 1, 1, new[] { 1, 1, 1 }, new[] { 0 });
            var result = LevelSolver.Solve(level);

            Check("候车区溢出：无解", !result.Solvable && !result.Aborted);
        }

        /// <summary>
        /// 前一色人不够坐满车时，那辆车一直占着车位，后面的颜色永远等不到车
        /// </summary>
        private static void TestIncompleteBusDeadlock()
        {
            var level = MakeLevel(3, 3, 1, 5, new[] { 0, 0, 1, 1, 1 }, new[] { 0, 1 });
            var result = LevelSolver.Solve(level);

            Check("车等不满：无解", !result.Solvable && !result.Aborted);
        }

        /// <summary>
        /// 生成的解必须真能一步步走通
        /// </summary>
        private static void TestReplayGeneratedSolutions()
        {
            foreach (var difficulty in new[] { LevelDifficulty.Easy, LevelDifficulty.Medium, LevelDifficulty.Hard })
            {
                for (var seed = 1; seed <= 3; seed++)
                {
                    var generated = LevelGenerator.Generate(LevelGeneratorOptions.For(difficulty, seed));
                    Check(difficulty + " #" + seed + "：生成成功", generated != null);
                    if (generated == null)
                    {
                        continue;
                    }

                    Check(difficulty + " #" + seed + "：回放能通关",
                        Replay(generated.Level, generated.Solution.Moves, out var reason), reason);
                }
            }
        }

        /// <summary>
        /// 同一个种子每次生成的关卡要一样
        /// </summary>
        private static void TestGeneratorDeterminism()
        {
            var options = LevelGeneratorOptions.For(LevelDifficulty.Medium, 42);
            var a = LevelGenerator.Build(options, 42);
            var b = LevelGenerator.Build(options, 42);

            Check("生成器：同种子同关卡",
                a.Passengers.SequenceEqual(b.Passengers) && a.BusDeck.SequenceEqual(b.BusDeck));
        }

        /// <summary>
        /// 三档难度各生成若干关，全部有解，且候车区确实被用上
        /// </summary>
        private static void TestGeneratedLevelsAreSolvable()
        {
            var watch = Stopwatch.StartNew();

            foreach (var difficulty in new[] { LevelDifficulty.Easy, LevelDifficulty.Medium, LevelDifficulty.Hard })
            {
                for (var seed = 1; seed <= 5; seed++)
                {
                    var generated = LevelGenerator.Generate(LevelGeneratorOptions.For(difficulty, seed));
                    Check(difficulty + " #" + seed + "：有解", generated != null && generated.Solution.Solvable);
                    if (generated == null)
                    {
                        continue;
                    }

                    Check(difficulty + " #" + seed + "：回放能通关",
                        Replay(generated.Level, generated.Solution.Moves, out var reason), reason);

                    if (difficulty != LevelDifficulty.Easy)
                    {
                        Check(difficulty + " #" + seed + "：用到了候车区", generated.Stats.PeakWaiting > 0);
                    }
                }
            }

            watch.Stop();
            Console.WriteLine("生成 + 求解 15 关耗时 " + watch.ElapsedMilliseconds + " ms");
        }

        /// <summary>
        /// 大关的求解耗时，顺便压一下搜索上限
        /// </summary>
        private static void TestLargeLevelPerformance()
        {
            var options = new LevelGeneratorOptions
            {
                Seed = 3, ColorCount = 4, PassengerCount = 48, DockCount = 3,
                WaitingSlots = 5, MinParks = 2, MaxAttempts = 50,
            };

            var watch = Stopwatch.StartNew();
            var generated = LevelGenerator.Generate(options);
            watch.Stop();

            Check("48 人关卡：生成成功", generated != null);
            if (generated == null)
            {
                return;
            }

            Console.WriteLine("  48 人关卡：" + generated.Stats + "，搜索 " + generated.Solution.Visited +
                              " 个局面，耗时 " + watch.ElapsedMilliseconds + " ms");
        }

        /// <summary>
        /// 打几关出来看看手感
        /// </summary>
        private static void PrintSamples()
        {
            Console.WriteLine();
            Console.WriteLine("样例关卡：");

            foreach (var difficulty in new[] { LevelDifficulty.Easy, LevelDifficulty.Medium, LevelDifficulty.Hard })
            {
                var generated = LevelGenerator.Generate(LevelGeneratorOptions.For(difficulty, 7));
                if (generated == null)
                {
                    Console.WriteLine("  " + difficulty + "：生成失败");
                    continue;
                }

                var level = generated.Level;
                Console.WriteLine("  " + difficulty + " " + level + " " + generated.Stats);
                Console.WriteLine("    队伍 " + string.Join(",", level.Passengers));
                Console.WriteLine("    车队 " + string.Join(",", level.BusDeck));
            }
        }

        /// <summary>
        /// 从开局把操作重放一遍，看是否每步合法、最后是否通关
        /// </summary>
        private static bool Replay(LevelDefinition level, List<Move> moves, out string reason)
        {
            reason = null;
            var state = GameRules.CreateInitial(level);

            for (var i = 0; i < moves.Count; i++)
            {
                if (!GameRules.Apply(level, state, moves[i]))
                {
                    reason = "第 " + (i + 1) + " 步非法：" + moves[i];
                    return false;
                }
            }

            if (!GameRules.IsWin(level, state))
            {
                reason = "走完没通关，队头 " + state.QueueIndex + "，候车 " + state.WaitingCount() + " 人";
                return false;
            }

            return true;
        }

        /// <summary>
        /// 造一个测试关卡
        /// </summary>
        private static LevelDefinition MakeLevel(int colors, int capacity, int docks, int waiting, int[] passengers, int[] deck)
        {
            return new LevelDefinition
            {
                Id = "test",
                ColorCount = colors,
                BusCapacity = capacity,
                DockCount = docks,
                WaitingSlots = waiting,
                Passengers = passengers,
                BusDeck = deck,
            };
        }

        /// <summary>
        /// 球堆：吸球和下落
        /// </summary>
        private static void TestBallAbsorbAndDrop()
        {
            // 3 宽 3 高，第 0 行在最下面
            // 行 2: 0 1 1
            // 行 1: 1 1 0
            // 行 0: 0 0 1
            var level = new BallLevel
            {
                Id = "ball-test",
                Width = 3,
                Height = 3,
                ColorCount = 2,
                Columns = 2,
                Visible = 2,
                Cells = new[] { 0, 0, 1, 1, 1, 0, 0, 1, 1 },
                Deck = new[] { new BusCard(0, 10), new BusCard(1, 10) },
            };

            var game = BallGame.Create(level);
            Check("球堆：开局 9 个球", game.Remaining() == 9);
            Check("球堆：预览能吸 4 个", game.PreviewAbsorb(0) == 4);

            var got = game.Dispatch(0);
            Check("球堆：吸到 4 个", got == 4);
            Check("球堆：剩 5 个", game.Remaining() == 5);

            // 第 0 列原来的 1 落到最底下，上面空了
            var bottomLeft = game.Cells[level.Index(0, 0)];
            var middleLeft = game.Cells[level.Index(0, 1)];
            Check("球堆：吸完会下落", bottomLeft == 1 && middleLeft == -1);
        }

        /// <summary>
        /// 盘内跑道：跑道格永远不站人。同一片空地里的人靠向跑道，可以横着靠，不穿过路面。
        /// </summary>
        private static void TestBallRoadDropAndRefill()
        {
            // 3 宽 4 高，第 1 行是一条横穿每一列的跑道
            // 行 3: 0 . .
            // 行 2: 0 . .
            // 行 1: # # #（跑道）
            // 行 0: 0 1 .
            var cells = new int[12];
            for (var i = 0; i < cells.Length; i++)
            {
                cells[i] = -1;
            }

            cells[0] = 0;
            cells[2 * 3 + 0] = 0;
            cells[3 * 3 + 0] = 0;
            cells[1] = 1;

            var roadCells = new int[12];
            for (var x = 0; x < 3; x++)
            {
                roadCells[1 * 3 + x] = 1;
            }

            var level = new BallLevel
            {
                Id = "ball-road",
                Width = 3,
                Height = 4,
                ColorCount = 2,
                Columns = 2,
                Visible = 1,
                Cells = cells,
                Refill = new int[0],
                Deck = new[] { new BusCard(0, 10), new BusCard(1, 10) },
                RoadCells = roadCells,
                RoadPath = new[] { new RoadPoint(0f, 0f), new RoadPoint(2f, 0f), new RoadPoint(2f, 0f) },
            };

            Check("盘内跑道：关卡数据自洽", level.IsValid(out var error), error);
            Check("盘内跑道：一列 3 个槽位", level.SlotCount(0) == 3);
            Check("盘内跑道：槽位跳过跑道格",
                level.SlotY(0, 0) == 0 && level.SlotY(0, 1) == 2 && level.SlotY(0, 2) == 3);

            var game = BallGame.Create(level);
            Check("盘内跑道：开局路上没人", RoadEmpty(game));
            Check("盘内跑道：开局 4 个人", CountPeople(game) == 4);
            // 最上排那个人横着靠到路肩，不再堆在自己那一列
            Check("盘内跑道：开局靠到路肩",
                game.Cells[level.Index(0, 2)] == 0 && game.Cells[level.Index(1, 2)] == 0 &&
                game.Cells[level.Index(0, 3)] == -1 &&
                game.Cells[level.Index(0, 0)] == 0 && game.Cells[level.Index(1, 0)] == 1);

            // 取掉横过来的那个人。剩下的人留在路肩，不会掉到跑道上，也不会穿过跑道
            Check("盘内跑道：取人成功", game.Take(1, 2));
            Check("盘内跑道：取完路上还是没人", RoadEmpty(game));
            Check("盘内跑道：剩下的还在路肩",
                game.Cells[level.Index(0, 0)] == 0 && game.Cells[level.Index(1, 0)] == 1 &&
                game.Cells[level.Index(0, 2)] == 0 && game.Cells[level.Index(1, 2)] == -1 &&
                game.Cells[level.Index(0, 3)] == -1);
            Check("盘内跑道：取完剩 3 个", CountPeople(game) == 3);

            // 再取跑道下沿的人：上面那一片的人不过来
            Check("盘内跑道：取最下面成功", game.Take(0, 0));
            Check("盘内跑道：不穿过跑道",
                game.Cells[level.Index(0, 0)] == 1 && game.Cells[level.Index(1, 0)] == -1 &&
                game.Cells[level.Index(0, 1)] == -1 &&
                game.Cells[level.Index(0, 2)] == 0 && game.Cells[level.Index(0, 3)] == -1);

            // 跑道在最上面。下面两个人，取走近跑道的那个，剩下的人往上靠
            var upperRoad = new int[12];
            for (var x = 0; x < 3; x++)
            {
                upperRoad[3 * 3 + x] = 1;
            }

            var lower = new int[12];
            for (var i = 0; i < lower.Length; i++)
            {
                lower[i] = -1;
            }

            lower[0] = 1;
            lower[1 * 3 + 0] = 0;
            var toward = BallGame.Create(new BallLevel
            {
                Id = "ball-road-up",
                Width = 3,
                Height = 4,
                ColorCount = 2,
                Columns = 1,
                Visible = 1,
                Cells = lower,
                Refill = new int[0],
                Deck = new[] { new BusCard(0, 10) },
                RoadCells = upperRoad,
                RoadPath = new[] { new RoadPoint(0f, 3f), new RoadPoint(2f, 3f), new RoadPoint(2f, 3f) },
            });
            // 开局两个人都已经横着靠到最上排。取走近跑道的那个，另一个留在路肩
            Check("盘内跑道：开局就靠到最上排",
                toward.Cells[toward.Level.Index(0, 2)] == 0 &&
                toward.Cells[toward.Level.Index(1, 2)] == 1 &&
                toward.Cells[toward.Level.Index(0, 0)] == -1 &&
                toward.Cells[toward.Level.Index(0, 1)] == -1);
            // 取走左边那个之后，右边的人补进空出来的路肩格子
            Check("盘内跑道：往上靠向跑道", toward.Take(0, 2) &&
                toward.Cells[toward.Level.Index(0, 2)] == 1 &&
                toward.Cells[toward.Level.Index(1, 2)] == -1 &&
                toward.Cells[toward.Level.Index(0, 0)] == -1 &&
                toward.Cells[toward.Level.Index(0, 1)] == -1);

            // 补位：新来的人从这一列最上面进来
            var refillLevel = new BallLevel
            {
                Id = "ball-road-refill",
                Width = 3,
                Height = 4,
                ColorCount = 2,
                Columns = 2,
                Visible = 1,
                Cells = (int[])cells.Clone(),
                Refill = new[] { 1, 1 },
                Deck = new[] { new BusCard(0, 10), new BusCard(1, 10) },
                RoadCells = roadCells,
                RoadPath = new[] { new RoadPoint(0f, 0f), new RoadPoint(2f, 0f), new RoadPoint(2f, 0f) },
            };

            var refillGame = BallGame.Create(refillLevel);
            Check("盘内跑道：补位前路上没人", RoadEmpty(refillGame));
            Check("盘内跑道：补位取人成功", refillGame.Take(0, 2));
            // 新来的人先落在某一列的空位，再和原地的人一起靠到路肩，不留在更远的那一排
            Check("盘内跑道：补位靠到路肩",
                refillGame.Cells[refillLevel.Index(0, 2)] == 0 &&
                refillGame.Cells[refillLevel.Index(1, 2)] == 1 &&
                refillGame.Cells[refillLevel.Index(2, 2)] == 1 &&
                refillGame.Cells[refillLevel.Index(0, 3)] == -1 &&
                refillGame.Cells[refillLevel.Index(0, 0)] == 0 &&
                refillGame.Cells[refillLevel.Index(1, 0)] == 1);
            Check("盘内跑道：补完路上还是没人", RoadEmpty(refillGame));
            Check("盘内跑道：补完 5 个人", CountPeople(refillGame) == 5);

            // 人站在弯路旁边，和路肩是同一片空地。聚拢后要靠到路肩，不能留在自己那一列
            var pocketCells = new int[8];
            for (var i = 0; i < pocketCells.Length; i++)
            {
                pocketCells[i] = -1;
            }

            pocketCells[1 * 4 + 3] = 2;
            var pocketRoad = new int[8];
            pocketRoad[0] = 1;
            pocketRoad[4] = 1;
            var pocket = BallGame.Create(new BallLevel
            {
                Id = "ball-road-pocket",
                Width = 4,
                Height = 2,
                ColorCount = 3,
                Columns = 1,
                Visible = 1,
                Cells = pocketCells,
                Refill = new int[0],
                Deck = new[] { new BusCard(2, 10) },
                RoadCells = pocketRoad,
                RoadPath = new[] { new RoadPoint(0f, 0f), new RoadPoint(0f, 1f), new RoadPoint(0f, 1f) },
            });
            Check("盘内跑道：弯路旁边的人靠到路肩",
                pocket.Cells[pocket.Level.Index(1, 0)] == 2 &&
                pocket.Cells[pocket.Level.Index(3, 1)] == -1);
            Check("盘内跑道：弯路旁边没人站在路上", RoadEmpty(pocket));
        }

        /// <summary>
        /// 盘上现在几个人
        /// </summary>
        private static int CountPeople(BallGame game)
        {
            var count = 0;
            for (var i = 0; i < game.Cells.Length; i++)
            {
                if (game.Cells[i] >= 0)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// 跑道上有没有站人
        /// </summary>
        private static bool RoadEmpty(BallGame game)
        {
            var level = game.Level;
            for (var x = 0; x < level.Width; x++)
            {
                for (var y = 0; y < level.Height; y++)
                {
                    if (level.IsRoad(x, y) && game.Cells[level.Index(x, y)] >= 0)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 体力：上限、扣费、离线回复、看广告补
        /// </summary>
        private static void TestEnergy()
        {
            const long now = 1700000000;

            var energy = Energy.FromSave(Energy.Max, 0, now);
            Check("体力：满体力 5", energy.Value == Energy.Max);
            Check("体力：第 1 关不扣", !Energy.CostsEnergy(1));
            Check("体力：第 2 关要扣", Energy.CostsEnergy(2));
            Check("体力：0 体力也能开第 1 关", Energy.FromSave(0, 0, now).CanPlay(1));
            Check("体力：0 体力不能开第 2 关", !Energy.FromSave(0, now + 900, now).CanPlay(2));

            Check("体力：扣 1 点", energy.Spend(2, now) && energy.Value == 4);
            Check("体力：从满体力扣的时候开始计时", energy.NextAt == now + Energy.RegenSeconds);
            Check("体力：差 1 秒不回复", RunRefresh(energy, now + Energy.RegenSeconds - 1) == 4);
            Check("体力：到点回 1 点", RunRefresh(energy, now + Energy.RegenSeconds) == 5);
            Check("体力：回满后不再计时", energy.NextAt == 0);

            var offline = Energy.FromSave(0, now, now + Energy.RegenSeconds * 3);
            Check("体力：离线 3 轮回 4 点（到点那一刻也算）", offline.Value == 4);
            Check("体力：回复后接着计时", offline.NextAt == now + Energy.RegenSeconds * 4);

            var capped = Energy.FromSave(4, now + Energy.RegenSeconds, now + Energy.RegenSeconds * 10);
            Check("体力：不会回超过上限", capped.Value == Energy.Max && capped.NextAt == 0);

            var empty = Energy.FromSave(0, now + Energy.RegenSeconds, now);
            Check("体力：0 体力扣不动", !empty.Spend(2, now) && empty.Value == 0);
            Check("体力：第 1 关 0 体力也扣得动", empty.Spend(1, now) && empty.Value == 0);

            empty.Add(Energy.AdReward);
            Check("体力：看广告补满", empty.Value == Energy.Max && empty.NextAt == 0);
            Check("体力：满体力倒计时是 0", empty.SecondsToNext(now) == 0);

            energy.Add(1);
            Check("体力：加体力会截断", energy.Value == Energy.Max);
            Check("体力：不满时倒计时正确",
                Energy.FromSave(3, now + 600, now).SecondsToNext(now + 300) == 300);
        }

        /// <summary>
        /// 按时间刷新一下体力，返回新的体力值
        /// </summary>
        private static int RunRefresh(Energy energy, long now)
        {
            energy.Refresh(now);
            return energy.Value;
        }

        /// <summary>
        /// 金币：加、扣、买不起不扣
        /// </summary>
        private static void TestWallet()
        {
            var wallet = new Wallet(100);
            Check("金币：初始 100", wallet.Coins == 100);
            Check("金币：提示 20 扣得起", wallet.TrySpend(Wallet.HintCost) && wallet.Coins == 80);
            Check("金币：不够不扣", !wallet.TrySpend(1000) && wallet.Coins == 80);

            wallet.Add(Wallet.FirstClearReward);
            Check("金币：首通 +50", wallet.Coins == 130);

            wallet.Add(-5);
            Check("金币：加负数不变", wallet.Coins == 130);

            var empty = new Wallet(-5);
            Check("金币：负数归零", empty.Coins == 0);
            Check("金币：买不起", !empty.CanAfford(Wallet.HintCost) && !empty.TrySpend(Wallet.HintCost));
        }

        /// <summary>
        /// 二进制关卡包：能解析、能按 id 解出关卡、解出来的数据和规则对得上
        /// </summary>
        private static void TestLevelPack()
        {
            var path = FindRepoFile("Assets/Games/SeeWho/Res/Levels.bytes");
            Check("关卡包：找到文件", path != null, "Assets/Games/SeeWho/Res/Levels.bytes");
            if (path == null)
            {
                return;
            }

            var pack = LevelPack.Parse(File.ReadAllBytes(path), out var error);
            Check("关卡包：能解析", pack != null, error);
            if (pack == null)
            {
                return;
            }

            Check("关卡包：2000 关", pack.Count == 2000, pack.Count.ToString());
            Check("关卡包：范围 1001–3000", pack.FirstId == 1001 && pack.LastId == 3000);

            foreach (var id in new[] { 1001, 1022, 1050, 3000 })
            {
                var ok = pack.TryDecode(id, out var level);
                Check("关卡包：解出 " + id, ok && level != null);
                if (!ok || level == null)
                {
                    continue;
                }

                var seats = 0;
                for (var i = 0; i < level.Deck.Length; i++)
                {
                    seats += level.Deck[i].Capacity;
                }

                var people = 0;
                for (var i = 0; i < level.Cells.Length; i++)
                {
                    if (level.Cells[i] >= 0)
                    {
                        people++;
                    }
                }

                people += level.Refill.Length;

                Check("关卡包：" + id + " 容量等于人数", seats == people, seats + " / " + people);
                Check("关卡包：" + id + " 是 40x40",
                    level.Width == 40 && level.Height == 40 && level.Cells.Length == 1600);
                Check("关卡包：" + id + " 数据自洽", level.IsValid(out var reason), reason);
            }
        }

        /// <summary>
        /// 从当前目录往上找工程里的文件
        /// </summary>
        /// <param name="relative">相对工程根目录的路径</param>
        /// <returns>绝对路径，找不到返回空</returns>
        private static string FindRepoFile(string relative)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                var candidate = Path.Combine(directory.FullName, relative);
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }

            return null;
        }

        /// <summary>
        /// 三档难度各生成几关，全部能打通
        /// </summary>
        private static void TestBallGeneration()
        {
            var watch = Stopwatch.StartNew();

            foreach (var difficulty in new[] { BallDifficulty.Easy, BallDifficulty.Medium, BallDifficulty.Hard })
            {
                for (var seed = 1; seed <= 4; seed++)
                {
                    var level = BallGenerator.Generate(BallGeneratorOptions.For(difficulty, seed));
                    Check(difficulty + " 球堆 #" + seed + "：生成成功", level != null);
                    if (level == null)
                    {
                        continue;
                    }

                    Check(difficulty + " 球堆 #" + seed + "：贪心可通关", BallGenerator.Verify(level));

                    var seats = 0;
                    for (var i = 0; i < level.Deck.Length; i++)
                    {
                        seats += level.Deck[i].Capacity;
                    }

                    var balls = 0;
                    for (var i = 0; i < level.Cells.Length; i++)
                    {
                        if (level.Cells[i] >= 0)
                        {
                            balls++;
                        }
                    }

                    Check(difficulty + " 球堆 #" + seed + "：座位和球数严格相等",
                        seats == balls + (level.Refill != null ? level.Refill.Length : 0));
                    Check(difficulty + " 球堆 #" + seed + "：每列都分得到车",
                        level.Deck.Length >= level.Columns);
                }
            }

            watch.Stop();
            Console.WriteLine("球堆生成耗时 " + watch.ElapsedMilliseconds + " ms");
        }

        /// <summary>
        /// 用字符把球堆画出来，看看色块形状
        /// </summary>
        private static void PrintBallSample()
        {
            var level = BallGenerator.Generate(BallGeneratorOptions.For(BallDifficulty.Medium, 22));
            if (level == null)
            {
                Console.WriteLine("球堆样例生成失败");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("球堆样例 " + level + "，车 " + level.Deck.Length + " 辆：");
            for (var y = level.Height - 1; y >= 0; y--)
            {
                var line = new System.Text.StringBuilder("    ");
                for (var x = 0; x < level.Width; x++)
                {
                    line.Append("0123456789"[level.Cells[level.Index(x, y)]]);
                    line.Append(' ');
                }

                Console.WriteLine(line.ToString());
            }
        }

        /// <summary>
        /// 断言
        /// </summary>
        private static void Check(string name, bool ok, string detail = null)
        {
            if (ok)
            {
                Console.WriteLine("  ok   " + name);
                return;
            }

            sFailures++;
            Console.WriteLine("  FAIL " + name + (string.IsNullOrEmpty(detail) ? string.Empty : "（" + detail + "）"));
        }
    }
}
