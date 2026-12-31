//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-12
// Desc: 牌型、叫分、春天、三台电脑打完，以及一包公开局面能走通局域网
//---

using System;
using System.Threading;
using MyGame;

namespace DouDiZhu.Common
{

    /// <summary>和局内同一套规则。返回 null 就是过了。</summary>
    public static class DdzCheck
    {

        /// <summary>牌型、一局流程、电脑对打、公开包。</summary>
        public static string Prove()
        {
            var rules = Rules();
            if (rules != null)
            {
                return rules;
            }

            var slide = Slide();
            if (slide != null)
            {
                return slide;
            }

            var hint = HintOrder();
            if (hint != null)
            {
                return hint;
            }

            var flow = Flow();
            if (flow != null)
            {
                return flow;
            }

            var minds = Minds();
            if (minds != null)
            {
                return minds;
            }

            var wire = Wire();
            if (wire != null)
            {
                return wire;
            }

            return Net();
        }

        private static string Slide()
        {
            var dest = new int[20];
            var withGap = new[]
            {
                DdzCard.Make(0, 0), DdzCard.Make(1, 0), DdzCard.Make(2, 0), DdzCard.Make(3, 0), DdzCard.Make(4, 0),
                DdzCard.Make(6, 0),
            };
            var straight = DdzSlide.Pick(withGap, 6, default, dest);
            if (straight != 5 || RankAt(dest, 5, 6))
            {
                return "滑牌顺子带上了隔张";
            }

            var pairs = new int[12];
            var at = 0;
            for (var rank = 0; rank <= 5; rank++)
            {
                pairs[at++] = DdzCard.Make(rank, 0);
                pairs[at++] = DdzCard.Make(rank, 1);
            }

            if (DdzSlide.Pick(pairs, 12, default, dest) != 12)
            {
                return "同长度时连对没有压过顺子";
            }

            var mixed = new[]
            {
                DdzCard.Make(0, 0), DdzCard.Make(0, 1), DdzCard.Make(1, 0), DdzCard.Make(1, 1),
                DdzCard.Make(2, 0), DdzCard.Make(2, 1), DdzCard.Make(3, 0), DdzCard.Make(4, 0),
            };
            if (DdzSlide.Pick(mixed, 8, default, dest) != 5)
            {
                return "短连对不该压过顺子";
            }

            var plane = new[]
            {
                DdzCard.Make(0, 0),
                DdzCard.Make(5, 0), DdzCard.Make(5, 1), DdzCard.Make(5, 2),
                DdzCard.Make(6, 0), DdzCard.Make(6, 1), DdzCard.Make(6, 2),
                DdzCard.Make(8, 0), DdzCard.Make(8, 1),
                DdzCard.Make(9, 0), DdzCard.Make(9, 1),
            };
            if (DdzSlide.Pick(plane, 11, default, dest) != 10 || RankAt(dest, 10, 0))
            {
                return "滑牌没有挑出飞机带对";
            }

            var only = new[] { DdzCard.Make(4, 0), DdzCard.Make(4, 1) };
            if (DdzSlide.Pick(only, 2, default, dest) != 2)
            {
                return "滑一对应该两张都留下";
            }

            if (!DdzPattern.TryParse(new[] { DdzCard.Make(0, 0), DdzCard.Make(0, 1) }, 2, out var pair))
            {
                return "对子没有认出来";
            }

            var follow = new[] { DdzCard.Make(1, 0), DdzCard.Make(1, 1), DdzCard.Make(3, 0) };
            var beaten = DdzSlide.Pick(follow, 3, pair, dest);
            if (beaten != 2 || DdzCard.Rank(dest[0]) != 1 || DdzCard.Rank(dest[1]) != 1)
            {
                return "跟牌没有挑最小的一对";
            }

            if (!DdzPattern.TryParse(new[] { DdzCard.Make(12, 0) }, 1, out var two))
            {
                return "单张 2 没有认出来";
            }

            var kept = DdzSlide.Pick(withGap, 6, two, dest);
            if (kept != 5)
            {
                return "压不住的顺子不该被拆成单张";
            }

            return null;
        }

        /// <summary>跟牌提示从最小的普通牌开始，再往上，炸弹排在对子后面。</summary>
        private static string HintOrder()
        {
            if (!DdzPattern.TryParse(new[] { DdzCard.Make(1, 0), DdzCard.Make(1, 1) }, 2, out var pair))
            {
                return "对4没有认出来";
            }

            var hand = new[]
            {
                DdzCard.Make(5, 0), DdzCard.Make(5, 1),
                DdzCard.Make(7, 0), DdzCard.Make(7, 1),
                DdzCard.Make(0, 0), DdzCard.Make(0, 1), DdzCard.Make(0, 2), DdzCard.Make(0, 3),
            };
            var moves = new DdzMoves();
            DdzMoves.Collect(hand, hand.Length, pair, moves);
            var buf = new int[20];
            var first = moves.NextFollow(-1);
            var n = moves.Copy(first, buf);
            if (n != 2 || DdzCard.Rank(buf[0]) != 5 || DdzCard.Rank(buf[1]) != 5)
            {
                return "跟对4时第一次提示不是对8";
            }

            var second = moves.NextFollow(first);
            n = moves.Copy(second, buf);
            if (n != 2 || DdzCard.Rank(buf[0]) != 7 || DdzCard.Rank(buf[1]) != 7)
            {
                return "跟对4时第二次提示不是对10";
            }

            var third = moves.NextFollow(second);
            if (third < 0 || moves.Pattern(third).Kind != DdzPattern.Bomb)
            {
                return "对子提示完应该才到炸弹";
            }

            return null;
        }

        private static bool RankAt(int[] cards, int count, int rank)
        {
            for (var i = 0; i < count; i++)
            {
                if (DdzCard.Rank(cards[i]) == rank)
                {
                    return true;
                }
            }

            return false;
        }

        private static string Rules()
        {
            var straight = Row(0, 1, 2, 3, 4);
            var higher = Row(1, 2, 3, 4, 5);
            var longer = Row(0, 1, 2, 3, 4, 5);
            var withTwo = Row(8, 9, 10, 11, 12);
            var toAce = Row(7, 8, 9, 10, 11);
            if (Kind(straight) != DdzPattern.Straight)
            {
                return "34567 不是顺子";
            }

            if (!DdzPattern.TryParse(straight, 5, out var low) || !DdzPattern.TryParse(higher, 5, out var high))
            {
                return "顺子没有认出来";
            }

            if (!DdzPattern.Beats(high, low) || DdzPattern.Beats(low, high))
            {
                return "大顺子没有压过小顺子";
            }

            if (!DdzPattern.TryParse(longer, 6, out var six))
            {
                return "六张顺子没有认出来";
            }

            if (DdzPattern.Beats(six, low))
            {
                return "长顺子不该压短顺子";
            }

            if (DdzPattern.TryParse(withTwo, 5, out _))
            {
                return "带 2 的顺子不该算";
            }

            if (Kind(toAce) != DdzPattern.Straight)
            {
                return "到 A 的顺子没有认出来";
            }

            if (Kind(Pairs(0, 1, 2)) != DdzPattern.PairRun)
            {
                return "三连对没有认出来";
            }

            if (DdzPattern.TryParse(Pairs(10, 11, 12), 6, out _))
            {
                return "带 2 的连对不该算";
            }

            if (Kind(Triples(0, 1)) != DdzPattern.Plane)
            {
                return "飞机没有认出来";
            }

            var planeSingle = Join(Triples(0, 1), Row(2, 3));
            if (Kind(planeSingle) != DdzPattern.PlaneSingle)
            {
                return "飞机带单没有认出来";
            }

            var planeAsPair = Join(Triples(0, 1), Pair(2));
            if (Kind(planeAsPair) != DdzPattern.PlaneSingle)
            {
                return "一对当两张翅膀时不该算带对";
            }

            var planePair = Join(Triples(0, 1), Pair(2), Pair(3));
            if (Kind(planePair) != DdzPattern.PlanePair)
            {
                return "飞机带对没有认出来";
            }

            var fourTwo = Join(Bomb(0), Row(1, 2));
            if (Kind(fourTwo) != DdzPattern.FourTwo)
            {
                return "四带二没有认出来";
            }

            var fourPairs = Join(Bomb(0), Pair(1), Pair(2));
            if (Kind(fourPairs) != DdzPattern.FourPairs)
            {
                return "四带两对没有认出来";
            }

            if (DdzPattern.TryParse(Join(Bomb(0), Pair(1)), 6, out _))
            {
                return "四带一对不该算";
            }

            if (Kind(new[] { DdzCard.JokerSmall, DdzCard.JokerBig }) != DdzPattern.Rocket)
            {
                return "王炸没有认出来";
            }

            if (DdzPattern.TryParse(new[] { DdzCard.JokerSmall, DdzCard.Make(0, 0) }, 2, out _))
            {
                return "王和一张牌不该算对子";
            }

            if (DdzPattern.TryParse(new[] { 0, 0 }, 2, out _))
            {
                return "同一张牌出了两次";
            }

            if (!DdzPattern.TryParse(Bomb(3), 4, out var bomb) || !DdzPattern.Beats(bomb, low))
            {
                return "炸弹没有压过顺子";
            }

            if (!DdzPattern.TryParse(new[] { DdzCard.JokerSmall, DdzCard.JokerBig }, 2, out var rocket) ||
                !DdzPattern.Beats(rocket, bomb))
            {
                return "王炸没有压过炸弹";
            }

            var triple = Triples(4);
            var tripleOne = Join(Triples(4), Row(6));
            if (Kind(triple) != DdzPattern.Triple || Kind(tripleOne) != DdzPattern.TripleOne)
            {
                return "三张或三带一没有认出来";
            }

            if (!DdzPattern.TryParse(triple, 3, out var three) || !DdzPattern.TryParse(tripleOne, 4, out var with) ||
                DdzPattern.Beats(with, three))
            {
                return "三带一不该压三张";
            }

            var alone = new[] { DdzCard.Make(0, 0), DdzCard.Make(1, 0), DdzCard.Make(2, 0), DdzCard.Make(3, 0), DdzCard.Make(4, 0) };
            var dest = new int[20];
            if (DdzAi.ChoosePlay(alone, 5, default, 10, dest) != 5)
            {
                return "一手顺子没有一次走完";
            }

            if (DdzAi.Timeout(alone, 5, true, dest) != 1 || dest[0] != alone[0])
            {
                return "超时没有出最小的一张";
            }

            if (DdzAi.Timeout(alone, 5, false, dest) != 0)
            {
                return "跟牌超时不该出牌";
            }

            var lead = new[]
            {
                DdzCard.Make(6, 0), DdzCard.Make(6, 1),
                DdzCard.Make(DdzCard.Two, 0), DdzCard.Make(DdzCard.Two, 1), DdzCard.Make(DdzCard.Two, 2),
                DdzCard.Make(7, 0), DdzCard.Make(7, 1),
                DdzCard.Make(9, 0), DdzCard.Make(10, 0),
                DdzCard.Make(DdzCard.Ace, 0), DdzCard.Make(DdzCard.Ace, 1),
                DdzCard.JokerSmall,
            };
            var leadCount = DdzAi.ChoosePlay(lead, lead.Length, default, 10, dest);
            if (leadCount <= 0)
            {
                return "先出没有出牌";
            }

            for (var i = 0; i < leadCount; i++)
            {
                if (DdzCard.Rank(dest[i]) >= DdzCard.Two)
                {
                    return "先出把 2 或王先甩出去了";
                }
            }

            return null;
        }

        private static string Flow()
        {
            var dealt = DdzTable.Start(1);
            var seen = new bool[DdzCard.Count];
            var hand = new int[20];
            for (var seat = 0; seat < 3; seat++)
            {
                if (dealt.HandCount(seat) != 17)
                {
                    return "发牌不是 17 张";
                }

                var n = dealt.CopyHand(seat, hand);
                for (var i = 0; i < n; i++)
                {
                    if (seen[hand[i]])
                    {
                        return "发牌有重复";
                    }

                    seen[hand[i]] = true;
                }
            }

            if (dealt.BidAct(0, 3) != null || dealt.Phase != DdzTable.PhasePlay || dealt.Landlord != 0)
            {
                return "叫 3 分没有当地主";
            }

            if (dealt.HandCount(0) != 20)
            {
                return "地主没有拿到底牌";
            }

            var all = new bool[DdzCard.Count];
            for (var seat = 0; seat < 3; seat++)
            {
                var n = dealt.CopyHand(seat, hand);
                for (var i = 0; i < n; i++)
                {
                    if (all[hand[i]])
                    {
                        return "底牌和手牌重复";
                    }

                    all[hand[i]] = true;
                }
            }

            for (var i = 0; i < all.Length; i++)
            {
                if (!all[i])
                {
                    return "一副牌没有发全";
                }
            }

            var passes = DdzTable.Start(4);
            for (var i = 0; i < 9; i++)
            {
                var err = passes.BidAct(passes.Turn, 0);
                if (err != null)
                {
                    return "不叫失败 " + err;
                }
            }

            if (passes.Phase != DdzTable.PhasePlay || passes.Landlord != 0 || passes.Bid != 1)
            {
                return "三次都不叫，没有让座位 0 以 1 分当地主";
            }

            var bid = DdzTable.Start(5);
            if (bid.BidAct(0, 1) != null || bid.BidAct(1, 1) == null)
            {
                return "同样的分不该叫过";
            }

            if (bid.BidAct(1, 0) != null || bid.BidAct(2, 0) != null)
            {
                return "后面两家不叫失败";
            }

            if (bid.Landlord != 0 || bid.Bid != 1 || bid.Phase != DdzTable.PhasePlay)
            {
                return "1 分之后两家不叫，地主不对";
            }

            var spring = DdzTable.Start(6);
            spring.Arrange(new[] { 0 }, new[] { 1 }, new[] { 2 }, 0, 1, 0);
            if (spring.PlayAct(0, new[] { 0 }, 1) != null || spring.Winner != 1 || spring.SpringKind != 1)
            {
                return "地主一把走完不是春天";
            }

            if (spring.Delta(0) != 4 || spring.Delta(1) != -2 || spring.Delta(2) != -2)
            {
                return "春天的分数不对";
            }

            var anti = DdzTable.Start(7);
            anti.Arrange(new[] { 0, 3 }, new[] { 1 }, new[] { 2 }, 0, 1, 0);
            if (anti.PlayAct(0, new[] { 0 }, 1) != null || anti.PlayAct(1, new[] { 1 }, 1) != null)
            {
                return "反春天这手没有打出去";
            }

            if (anti.Winner != 2 || anti.SpringKind != 2 || anti.Delta(0) != -4 || anti.Delta(1) != 2)
            {
                return "反春天的胜负或分数不对";
            }

            var trick = DdzTable.Start(8);
            var seat0 = new[]
            {
                DdzCard.Make(7, 0), DdzCard.Make(7, 1), DdzCard.Make(7, 2), DdzCard.Make(7, 3), DdzCard.Make(0, 1),
            };
            var seat1 = new[]
            {
                DdzCard.Make(0, 0), DdzCard.Make(1, 0), DdzCard.Make(2, 0), DdzCard.Make(3, 0), DdzCard.Make(4, 0),
                DdzCard.Make(8, 0),
            };
            trick.Arrange(seat0, seat1, new[] { DdzCard.Make(1, 1) }, 0, 1, 1);
            var lead = new[]
            {
                DdzCard.Make(0, 0), DdzCard.Make(1, 0), DdzCard.Make(2, 0), DdzCard.Make(3, 0), DdzCard.Make(4, 0),
            };
            if (trick.PlayAct(1, lead, 5) != null)
            {
                return "顺子没有打出去";
            }

            if (trick.ShownCount(1) != 5 || trick.ShownPass(1))
            {
                return "先出的牌没有记在这一家旁边";
            }

            if (trick.PassAct(2) != null)
            {
                return "第二家不出失败";
            }

            if (!trick.ShownPass(2) || trick.ShownCount(1) != 5)
            {
                return "不出没有留在这一家旁边";
            }

            var bomb = new[] { DdzCard.Make(7, 0), DdzCard.Make(7, 1), DdzCard.Make(7, 2), DdzCard.Make(7, 3) };
            if (trick.PlayAct(0, bomb, 4) != null || trick.Bombs != 1)
            {
                return "炸弹没有压过顺子";
            }

            if (trick.ShownCount(0) != 4 || trick.ShownCount(1) != 5 || !trick.ShownPass(2))
            {
                return "这一轮各家的牌没有各自留着";
            }

            if (trick.PlayAct(1, new[] { DdzCard.Make(8, 0) }, 1) == null)
            {
                return "单张不该压过炸弹";
            }

            if (trick.PassAct(1) != null || trick.PassAct(2) != null || trick.Turn != 0 || trick.LastCount != 0)
            {
                return "两家不出之后没有轮回先出的人";
            }

            if (trick.ShownCount(0) != 0 || trick.ShownCount(1) != 0 || trick.ShownPass(1) || trick.ShownPass(2))
            {
                return "两家不出之后这一轮的牌没有收掉";
            }

            if (trick.PassAct(0) == null)
            {
                return "先出不该能不出";
            }

            return null;
        }

        private static string Minds()
        {
            var hand = new int[20];
            var buf = new int[20];
            for (var seed = 1; seed <= 30; seed++)
            {
                var table = DdzTable.Start(seed);
                var guard = 0;
                while (table.Phase != DdzTable.PhaseOver && guard < 500)
                {
                    guard++;
                    var seat = table.Turn;
                    var n = table.CopyHand(seat, hand);
                    string err;
                    if (table.Phase == DdzTable.PhaseBid)
                    {
                        err = table.BidAct(seat, DdzAi.ChooseBid(hand, n, table.Bid));
                    }
                    else
                    {
                        var count = DdzAi.ChoosePlay(hand, n, table.LastPattern, table.OtherMin(seat), buf);
                        err = count == 0 ? table.PassAct(seat) : table.PlayAct(seat, buf, count);
                    }

                    if (err != null)
                    {
                        return "种子 " + seed + " " + err;
                    }
                }

                if (table.Phase != DdzTable.PhaseOver)
                {
                    return "种子 " + seed + " 没打完";
                }

                if (table.Delta(0) + table.Delta(1) + table.Delta(2) != 0)
                {
                    return "种子 " + seed + " 分数不平";
                }
            }

            return null;
        }

        private static string Wire()
        {
            var table = DdzTable.Start(8);
            if (table.BidAct(0, 2) != null)
            {
                return "打包前没有叫上分";
            }

            var snap = new DdzSnapshot();
            table.CopyTo(snap, 0);
            var body = new byte[192];
            var n = DdzWire.WriteView(snap, body);
            var back = new DdzSnapshot();
            back.MineCount = 7;
            if (!DdzWire.ReadView(body, n, back))
            {
                return "公开包读不回来";
            }

            if (back.MineCount != 7 || back.Bid != 2 || back.Phase != snap.Phase || back.HandCount[0] != 17)
            {
                return "公开包的内容和桌上的不一致";
            }

            if (table.BidAct(1, 0) != null || table.BidAct(2, 0) != null || table.Phase != DdzTable.PhasePlay)
            {
                return "打包前没有定下地主";
            }

            var lead = new int[20];
            var held = table.CopyHand(0, lead);
            if (held < 1 || table.PlayAct(0, new[] { lead[0] }, 1) != null)
            {
                return "打包前没有打出一张";
            }

            table.CopyTo(snap, 0);
            n = DdzWire.WriteView(snap, body);
            if (!DdzWire.ReadView(body, n, back) || back.ShownCount[0] != 1 || back.Shown[0][0] != snap.Shown[0][0])
            {
                return "这一家亮出的牌没有写进公开包";
            }

            var names = new[] { "东", "西", "南" };
            var kind = new[] { DdzWire.SeatHuman, DdzWire.SeatHuman, DdzWire.SeatAi };
            var face = new[] { 2, 9, 4 };
            var roster = new byte[128];
            var rn = DdzWire.WriteRoster(kind, face, names, roster);
            var kindBack = new int[3];
            var faceBack = new int[3];
            var nameBack = new string[3];
            if (!DdzWire.ReadRoster(roster, rn, kindBack, faceBack, nameBack) || nameBack[2] != "南" ||
                kindBack[2] != DdzWire.SeatAi || faceBack[1] != 9)
            {
                return "座位名单读不回来";
            }

            return null;
        }

        private static string Net()
        {
            App host = null;
            App guest = null;
            try
            {
                host = new App();
                guest = new App();
                if (!host.Init() || !guest.Init())
                {
                    return "局域网没有初始化";
                }

                host.Net.StartServer(29721);
                var connected = false;
                string fail = null;
                var hostGot = false;
                var peer = 0;
                var gotView = false;
                var gotHand = false;
                NetPacket view = default;
                guest.Events.On<NetConnected>(_ => connected = true);
                guest.Events.On<NetFailed>(item => fail = item.Reason);
                host.Events.On<NetPacket>(item =>
                {
                    hostGot = true;
                    peer = item.PeerId;
                });
                guest.Events.On<NetPacket>(item =>
                {
                    if (item.Type == DdzWire.Hand)
                    {
                        gotHand = true;
                    }

                    if (item.Type == DdzWire.View)
                    {
                        gotView = true;
                        view = item;
                    }
                });
                guest.Net.Connect("127.0.0.1", 29721);
                if (!Pump(host, guest, () => connected || fail != null) || !connected)
                {
                    return "连不上房主 " + fail;
                }

                var join = new byte[16];
                var jn = DdzWire.WriteJoin("客人", 5, join);
                guest.Net.Send(DdzWire.Join, join, jn);
                if (!Pump(host, guest, () => hostGot) || peer <= 0)
                {
                    return "房主没收到加入";
                }

                var table = DdzTable.Start(9);
                table.BidAct(0, 2);
                var snap = new DdzSnapshot();
                table.CopyTo(snap, 1);
                var body = new byte[192];
                var vn = DdzWire.WriteView(snap, body);
                var hand = new byte[32];
                var hn = DdzWire.WriteHand(snap.Epoch, 1, snap.Mine, 4, hand);
                host.Net.SendTo(peer, DdzWire.Hand, hand, hn);
                host.Net.Send(DdzWire.View, body, vn);
                if (!Pump(host, guest, () => gotView && gotHand))
                {
                    return "客人没收到手牌或局面";
                }

                var read = new DdzSnapshot();
                if (!DdzWire.ReadView(view.Body, view.Body.Length, read) || read.Bid != 2 || read.HandCount[1] != 17)
                {
                    return "网上的局面和桌上的不一致";
                }

                return null;
            }
            catch (Exception ex)
            {
                return "局域网 " + ex.GetBaseException().Message;
            }
            finally
            {
                if (host != null)
                {
                    host.Shutdown();
                }

                if (guest != null)
                {
                    guest.Shutdown();
                }
            }
        }

        private static bool Pump(App left, App right, Func<bool> done)
        {
            for (var i = 0; i < 200; i++)
            {
                left.Update(15);
                right.Update(15);
                if (done())
                {
                    return true;
                }

                Thread.Sleep(15);
            }

            return false;
        }

        private static int Kind(int[] cards)
        {
            if (!DdzPattern.TryParse(cards, cards.Length, out var pattern))
            {
                return 0;
            }

            return pattern.Kind;
        }

        private static int[] Row(params int[] ranks)
        {
            var cards = new int[ranks.Length];
            for (var i = 0; i < ranks.Length; i++)
            {
                cards[i] = DdzCard.Make(ranks[i], 0);
            }

            return cards;
        }

        private static int[] Pair(int rank)
        {
            return new[] { DdzCard.Make(rank, 0), DdzCard.Make(rank, 1) };
        }

        private static int[] Pairs(params int[] ranks)
        {
            var cards = new int[ranks.Length * 2];
            for (var i = 0; i < ranks.Length; i++)
            {
                cards[i * 2] = DdzCard.Make(ranks[i], 0);
                cards[i * 2 + 1] = DdzCard.Make(ranks[i], 1);
            }

            return cards;
        }

        private static int[] Triples(params int[] ranks)
        {
            var cards = new int[ranks.Length * 3];
            for (var i = 0; i < ranks.Length; i++)
            {
                cards[i * 3] = DdzCard.Make(ranks[i], 0);
                cards[i * 3 + 1] = DdzCard.Make(ranks[i], 1);
                cards[i * 3 + 2] = DdzCard.Make(ranks[i], 2);
            }

            return cards;
        }

        private static int[] Bomb(int rank)
        {
            return new[]
            {
                DdzCard.Make(rank, 0), DdzCard.Make(rank, 1), DdzCard.Make(rank, 2), DdzCard.Make(rank, 3),
            };
        }

        private static int[] Join(params int[][] parts)
        {
            var n = 0;
            for (var i = 0; i < parts.Length; i++)
            {
                n += parts[i].Length;
            }

            var cards = new int[n];
            var at = 0;
            for (var i = 0; i < parts.Length; i++)
            {
                for (var j = 0; j < parts[i].Length; j++)
                {
                    cards[at++] = parts[i][j];
                }
            }

            return cards;
        }
    }
}
