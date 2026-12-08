//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-08
// Desc: 小地牢一层的墙、楼梯、怪物、物品和视野。缓冲跟这一层走
//---

using System;
using MyGame;

namespace LittleRogue.Common
{

    /// <summary>一只怪。种类 0 表示这个格子空着。</summary>
    public struct RogueMonster
    {

        /// <summary>种类。</summary>
        public byte Kind;

        /// <summary>列。</summary>
        public byte X;

        /// <summary>行。</summary>
        public byte Y;

        /// <summary>生命。</summary>
        public short Hp;
    }

    /// <summary>地上的一件物品。</summary>
    public struct RogueItem
    {

        /// <summary>种类。</summary>
        public byte Kind;

        /// <summary>列。</summary>
        public byte X;

        /// <summary>行。</summary>
        public byte Y;
    }

    /// <summary>
    /// 一层地图。墙和楼梯由种子决定，怪和物品由这一局填。
    /// </summary>
    public sealed class RogueMap
    {

        /// <summary>列数。</summary>
        public const int Width = 28;

        /// <summary>行数。</summary>
        public const int Height = 18;

        /// <summary>格子数。</summary>
        public const int CellCount = Width * Height;

        private const int MaxRooms = 8;
        private const int MaxMonsters = 16;
        private const int MaxItems = 10;

        private readonly byte[] mTile = new byte[CellCount];
        private readonly byte[] mSeen = new byte[CellCount];
        private readonly byte[] mInView = new byte[CellCount];
        private readonly int[] mQueue = new int[CellCount];
        private readonly int[] mParent = new int[CellCount];
        private readonly int[] mOrder = new int[CellCount];
        private readonly int[] mRoomX = new int[MaxRooms];
        private readonly int[] mRoomY = new int[MaxRooms];
        private readonly int[] mRoomW = new int[MaxRooms];
        private readonly int[] mRoomH = new int[MaxRooms];

        private readonly RogueMonster[] mMonsters = new RogueMonster[MaxMonsters];
        private readonly RogueItem[] mItems = new RogueItem[MaxItems];

        private int mMonsterCount;
        private int mItemCount;

        /// <summary>上楼楼梯列。</summary>
        public int UpX { get; private set; }

        /// <summary>上楼楼梯行。</summary>
        public int UpY { get; private set; }

        /// <summary>下楼楼梯列。</summary>
        public int DownX { get; private set; }

        /// <summary>下楼楼梯行。</summary>
        public int DownY { get; private set; }

        /// <summary>怪的数量。</summary>
        public int MonsterCount => mMonsterCount;

        /// <summary>地上物品数量。</summary>
        public int ItemCount => mItemCount;

        /// <summary>这一格是不是地板。越界是墙。</summary>
        public bool IsFloor(int x, int y)
        {
            if ((uint)x >= Width || (uint)y >= Height)
            {
                return false;
            }

            return mTile[y * Width + x] == 1;
        }

        /// <summary>看见过。</summary>
        public bool Seen(int x, int y)
        {
            if ((uint)x >= Width || (uint)y >= Height)
            {
                return false;
            }

            return mSeen[y * Width + x] != 0;
        }

        /// <summary>这一拍在视野里。</summary>
        public bool InView(int x, int y)
        {
            if ((uint)x >= Width || (uint)y >= Height)
            {
                return false;
            }

            return mInView[y * Width + x] != 0;
        }

        /// <summary>按下标取怪。调用方保证下标有效。</summary>
        public RogueMonster MonsterAt(int index)
        {
            return mMonsters[index];
        }

        /// <summary>按下标取地上物品。</summary>
        public RogueItem ItemAt(int index)
        {
            return mItems[index];
        }

        /// <summary>这一格上的怪。没有返回 -1。</summary>
        public int MonsterOn(int x, int y)
        {
            for (var i = 0; i < mMonsterCount; i++)
            {
                if (mMonsters[i].Kind != 0 && mMonsters[i].X == x && mMonsters[i].Y == y)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>这一格上的物品。没有返回 -1。</summary>
        public int ItemOn(int x, int y)
        {
            for (var i = 0; i < mItemCount; i++)
            {
                if (mItems[i].Kind != 0 && mItems[i].X == x && mItems[i].Y == y)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// 按种子挖房间和走廊，并放好两处楼梯。上下楼不通就失败。
        /// </summary>
        public bool BuildTerrain(int seed)
        {
            var rng = new Random(seed);
            Array.Clear(mTile, 0, mTile.Length);
            var rooms = 0;
            for (var n = 0; n < 40 && rooms < MaxRooms; n++)
            {
                var w = 4 + rng.Next(4);
                var h = 3 + rng.Next(3);
                if (w >= Width - 2 || h >= Height - 2)
                {
                    continue;
                }

                var x = 1 + rng.Next(Width - w - 2);
                var y = 1 + rng.Next(Height - h - 2);
                Carve(x, y, w, h);
                mRoomX[rooms] = x;
                mRoomY[rooms] = y;
                mRoomW[rooms] = w;
                mRoomH[rooms] = h;
                rooms++;
            }

            if (rooms < 2)
            {
                return false;
            }

            for (var i = 0; i < rooms - 1; i++)
            {
                var x1 = mRoomX[i] + mRoomW[i] / 2;
                var y1 = mRoomY[i] + mRoomH[i] / 2;
                var x2 = mRoomX[i + 1] + mRoomW[i + 1] / 2;
                var y2 = mRoomY[i + 1] + mRoomH[i + 1] / 2;
                CarveLine(x1, y1, x2, y1);
                CarveLine(x2, y1, x2, y2);
            }

            UpX = mRoomX[0] + mRoomW[0] / 2;
            UpY = mRoomY[0] + mRoomH[0] / 2;
            DownX = mRoomX[rooms - 1] + mRoomW[rooms - 1] / 2;
            DownY = mRoomY[rooms - 1] + mRoomH[rooms - 1] / 2;
            if (UpX == DownX && UpY == DownY)
            {
                if (!FindOtherFloor(UpX, UpY, out var ox, out var oy))
                {
                    return false;
                }

                DownX = ox;
                DownY = oy;
            }

            return Reachable(UpX, UpY, DownX, DownY);
        }

        /// <summary>在空地板上撒怪和物品。楼梯上不放。</summary>
        public void SpawnContents(int floorIndex, Random rng)
        {
            mMonsterCount = 0;
            mItemCount = 0;
            var floors = CollectOpenFloors();
            Shuffle.FisherYates(mOrder, floors, new RandomIndexRng(rng));
            var cursor = 0;
            var monsters = 3 + floorIndex;
            if (monsters > MaxMonsters)
            {
                monsters = MaxMonsters;
            }

            var cap = floorIndex < 2 ? 2 : floorIndex < 4 ? 3 : floorIndex < 6 ? 5 : floorIndex < 8 ? 7 : 8;
            for (var i = 0; i < monsters && cursor < floors; i++)
            {
                var cell = mOrder[cursor++];
                var kind = (byte)(1 + rng.Next(cap));
                mMonsters[mMonsterCount++] = new RogueMonster
                {
                    Kind = kind,
                    X = (byte)(cell % Width),
                    Y = (byte)(cell / Width),
                    Hp = (short)RogueCatalog.HpOf(kind),
                };
            }

            var span = 8 + floorIndex;
            if (span > RogueCatalog.ItemKinds)
            {
                span = RogueCatalog.ItemKinds;
            }

            var items = 2 + floorIndex / 3;
            if (items > MaxItems)
            {
                items = MaxItems;
            }

            for (var i = 0; i < items && cursor < floors; i++)
            {
                var cell = mOrder[cursor++];
                mItems[mItemCount++] = new RogueItem
                {
                    Kind = (byte)(1 + rng.Next(span)),
                    X = (byte)(cell % Width),
                    Y = (byte)(cell / Width),
                };
            }
        }

        /// <summary>清掉怪和物品，准备把快照填回来。</summary>
        public void ClearContents()
        {
            mMonsterCount = 0;
            mItemCount = 0;
            Array.Clear(mSeen, 0, mSeen.Length);
        }

        /// <summary>从快照填怪。放不进的丢掉。</summary>
        public void AddMonster(int kind, int x, int y, int hp)
        {
            if (mMonsterCount >= MaxMonsters || kind <= 0 || !IsFloor(x, y))
            {
                return;
            }

            mMonsters[mMonsterCount++] = new RogueMonster
            {
                Kind = (byte)kind,
                X = (byte)x,
                Y = (byte)y,
                Hp = (short)hp,
            };
        }

        /// <summary>从快照填地上物品。</summary>
        public void AddItem(int kind, int x, int y)
        {
            if (mItemCount >= MaxItems || kind <= 0 || !IsFloor(x, y))
            {
                return;
            }

            mItems[mItemCount++] = new RogueItem
            {
                Kind = (byte)kind,
                X = (byte)x,
                Y = (byte)y,
            };
        }

        /// <summary>把看见过的格子写回。长度不够就停。</summary>
        public void ApplySeen(int[] seen)
        {
            Array.Clear(mSeen, 0, mSeen.Length);
            if (seen == null)
            {
                return;
            }

            var n = seen.Length < CellCount ? seen.Length : CellCount;
            for (var i = 0; i < n; i++)
            {
                if (seen[i] != 0)
                {
                    mSeen[i] = 1;
                }
            }
        }

        /// <summary>把看见过的格子抄进调用方的数组。</summary>
        public void CopySeen(int[] seen)
        {
            for (var i = 0; i < CellCount; i++)
            {
                seen[i] = mSeen[i];
            }
        }

        /// <summary>改一只怪的生命。打死就从列表里拿掉。</summary>
        public void SetMonsterHp(int index, int hp)
        {
            if (index < 0 || index >= mMonsterCount)
            {
                return;
            }

            if (hp > 0)
            {
                var monster = mMonsters[index];
                monster.Hp = (short)hp;
                mMonsters[index] = monster;
                return;
            }

            mMonsterCount--;
            mMonsters[index] = mMonsters[mMonsterCount];
        }

        /// <summary>移动一只怪。</summary>
        public void MoveMonster(int index, int x, int y)
        {
            if (index < 0 || index >= mMonsterCount)
            {
                return;
            }

            var monster = mMonsters[index];
            monster.X = (byte)x;
            monster.Y = (byte)y;
            mMonsters[index] = monster;
        }

        /// <summary>拿走地上这件物品。</summary>
        public void RemoveItem(int index)
        {
            if (index < 0 || index >= mItemCount)
            {
                return;
            }

            mItemCount--;
            mItems[index] = mItems[mItemCount];
        }

        /// <summary>本层全部标成看见过。</summary>
        public void RevealAll()
        {
            for (var i = 0; i < CellCount; i++)
            {
                mSeen[i] = 1;
            }
        }

        /// <summary>只把楼梯标成看见过。</summary>
        public void RevealStairs()
        {
            mSeen[UpY * Width + UpX] = 1;
            mSeen[DownY * Width + DownX] = 1;
        }

        /// <summary>从玩家位置算视野。半径之外和墙后面都不算。</summary>
        public void ComputeFov(int px, int py, int radius)
        {
            Array.Clear(mInView, 0, mInView.Length);
            MarkVisible(px, py);
            var radiusSq = radius * radius;
            for (var y = py - radius; y <= py + radius; y++)
            {
                for (var x = px - radius; x <= px + radius; x++)
                {
                    var dx = x - px;
                    var dy = y - py;
                    if (dx * dx + dy * dy > radiusSq)
                    {
                        continue;
                    }

                    Trace(px, py, x, y);
                }
            }
        }

        /// <summary>
        /// 朝目标走一格。怪挡路也算能走，调用方再决定打还是进。走不通返回 false。
        /// </summary>
        public bool NextStep(int sx, int sy, int tx, int ty, out int nx, out int ny)
        {
            nx = sx;
            ny = sy;
            if (sx == tx && sy == ty)
            {
                return false;
            }

            for (var i = 0; i < CellCount; i++)
            {
                mParent[i] = -1;
            }

            var start = sy * Width + sx;
            var target = ty * Width + tx;
            mParent[start] = -2;
            var head = 0;
            var tail = 0;
            mQueue[tail++] = start;
            var found = false;
            while (head < tail)
            {
                var cell = mQueue[head++];
                if (cell == target)
                {
                    found = true;
                    break;
                }

                var x = cell % Width;
                var y = cell / Width;
                PushNeighbor(x + 1, y, cell, ref tail);
                PushNeighbor(x - 1, y, cell, ref tail);
                PushNeighbor(x, y + 1, cell, ref tail);
                PushNeighbor(x, y - 1, cell, ref tail);
            }

            if (!found)
            {
                return false;
            }

            var cur = target;
            var prev = mParent[cur];
            while (prev != start && prev >= 0)
            {
                cur = prev;
                prev = mParent[cur];
            }

            nx = cur % Width;
            ny = cur / Width;
            return true;
        }

        /// <summary>随便一块没有怪的地板。没有就失败。</summary>
        public bool RandomOpenFloor(Random rng, int avoidX, int avoidY, out int x, out int y)
        {
            var floors = CollectOpenFloors();
            for (var i = 0; i < floors; i++)
            {
                var cell = mOrder[i];
                var cx = cell % Width;
                var cy = cell / Width;
                if (cx == avoidX && cy == avoidY)
                {
                    mOrder[i] = mOrder[floors - 1];
                    floors--;
                    i--;
                }
            }

            if (floors <= 0)
            {
                x = 0;
                y = 0;
                return false;
            }

            var pick = mOrder[rng.Next(floors)];
            x = pick % Width;
            y = pick / Width;
            return true;
        }

        private void PushNeighbor(int x, int y, int from, ref int tail)
        {
            if (!IsFloor(x, y))
            {
                return;
            }

            var cell = y * Width + x;
            if (mParent[cell] != -1)
            {
                return;
            }

            mParent[cell] = from;
            mQueue[tail++] = cell;
        }

        private int CollectOpenFloors()
        {
            var count = 0;
            for (var y = 0; y < Height; y++)
            {
                for (var x = 0; x < Width; x++)
                {
                    if (!IsFloor(x, y))
                    {
                        continue;
                    }

                    if ((x == UpX && y == UpY) || (x == DownX && y == DownY))
                    {
                        continue;
                    }

                    if (MonsterOn(x, y) >= 0)
                    {
                        continue;
                    }

                    mOrder[count++] = y * Width + x;
                }
            }

            return count;
        }

        private bool FindOtherFloor(int x, int y, out int ox, out int oy)
        {
            for (var i = 0; i < CellCount; i++)
            {
                var cx = i % Width;
                var cy = i / Width;
                if (mTile[i] == 1 && (cx != x || cy != y))
                {
                    ox = cx;
                    oy = cy;
                    return true;
                }
            }

            ox = x;
            oy = y;
            return false;
        }

        private bool Reachable(int sx, int sy, int tx, int ty)
        {
            for (var i = 0; i < CellCount; i++)
            {
                mParent[i] = -1;
            }

            var head = 0;
            var tail = 0;
            var start = sy * Width + sx;
            mParent[start] = -2;
            mQueue[tail++] = start;
            var target = ty * Width + tx;
            while (head < tail)
            {
                var cell = mQueue[head++];
                if (cell == target)
                {
                    return true;
                }

                var x = cell % Width;
                var y = cell / Width;
                PushNeighbor(x + 1, y, cell, ref tail);
                PushNeighbor(x - 1, y, cell, ref tail);
                PushNeighbor(x, y + 1, cell, ref tail);
                PushNeighbor(x, y - 1, cell, ref tail);
            }

            return false;
        }

        private void Carve(int x, int y, int w, int h)
        {
            for (var iy = y; iy < y + h; iy++)
            {
                for (var ix = x; ix < x + w; ix++)
                {
                    mTile[iy * Width + ix] = 1;
                }
            }
        }

        private void CarveLine(int x1, int y1, int x2, int y2)
        {
            var x = x1;
            var y = y1;
            mTile[y * Width + x] = 1;
            while (x != x2)
            {
                x += x2 > x ? 1 : -1;
                mTile[y * Width + x] = 1;
            }

            while (y != y2)
            {
                y += y2 > y ? 1 : -1;
                mTile[y * Width + x] = 1;
            }
        }

        private void Trace(int x0, int y0, int x1, int y1)
        {
            var dx = Math.Abs(x1 - x0);
            var dy = Math.Abs(y1 - y0);
            var sx = x0 < x1 ? 1 : -1;
            var sy = y0 < y1 ? 1 : -1;
            var err = dx - dy;
            var x = x0;
            var y = y0;
            while (x != x1 || y != y1)
            {
                var e2 = err * 2;
                if (e2 > -dy)
                {
                    err -= dy;
                    x += sx;
                }

                if (e2 < dx)
                {
                    err += dx;
                    y += sy;
                }

                if ((uint)x >= Width || (uint)y >= Height)
                {
                    return;
                }

                MarkVisible(x, y);
                if (mTile[y * Width + x] == 0)
                {
                    return;
                }
            }
        }

        private void MarkVisible(int x, int y)
        {
            var cell = y * Width + x;
            mInView[cell] = 1;
            mSeen[cell] = 1;
        }
    }
}
