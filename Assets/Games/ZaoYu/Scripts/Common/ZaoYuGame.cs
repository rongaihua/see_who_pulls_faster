//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 遭遇的一局。兵在这里，走一格和打一下都不另分配
//---

namespace ZaoYu.Common
{

    /// <summary>
    /// 一局遭遇。调用方持有这一份。地形留在 ZaoYuMaps 那一张上，这里只记下标和兵。
    /// </summary>
    public sealed class ZaoYuGame
    {

        private readonly int mGoal;
        private readonly int mMaxTurn;
        private readonly int mHoldTurn;
        private readonly int mFlag;
        private readonly int mExit;
        private readonly byte[] mGround;
        private readonly byte[] mKind;
        private readonly byte[] mTeam;
        private readonly byte[] mX;
        private readonly byte[] mY;
        private readonly byte[] mHp;
        private readonly byte[] mActed;
        private readonly byte[] mMoved;
        private readonly byte[] mSteps;
        private readonly int[] mCost;
        private readonly int[] mStepBuf;
        private readonly int[] mWorkCost;
        private readonly int[] mWorkStep;
        private readonly int[] mOrder;
        private int mCount;
        private int mTurn;
        private int mSide;
        private int mPhase;
        private int mReady;

        /// <summary>哪一张。下标从 0 开始。</summary>
        public int MapIndex { get; }

        /// <summary>图名。</summary>
        public string MapName { get; }

        /// <summary>过关方式。</summary>
        public int Goal => mGoal;

        /// <summary>回合上限。</summary>
        public int MaxTurn => mMaxTurn;

        /// <summary>坚守要超过的回合。</summary>
        public int HoldTurn => mHoldTurn;

        /// <summary>旗。没有是 -1。</summary>
        public int Flag => mFlag;

        /// <summary>出口。没有是 -1。</summary>
        public int Exit => mExit;

        /// <summary>现在第几回合。从 1 开始。</summary>
        public int Turn => mTurn;

        /// <summary>谁在动。</summary>
        public int Side => mSide;

        /// <summary>进行、赢或输。</summary>
        public int Phase => mPhase;

        /// <summary>开局有几支。阵亡的也还占这个下标。</summary>
        public int UnitCount => mCount;

        /// <summary>从这一张开一局。</summary>
        public ZaoYuGame(int mapIndex)
        {
            var map = ZaoYuMaps.Get(mapIndex);
            MapIndex = mapIndex;
            MapName = map.Name;
            mGoal = map.Goal;
            mMaxTurn = map.MaxTurn;
            mHoldTurn = map.HoldTurn;
            mFlag = map.Flag;
            mExit = map.Exit;
            mGround = map.Ground;
            mCount = map.Count;
            if (mCount > ZaoYuCatalog.MaxUnits)
            {
                mCount = ZaoYuCatalog.MaxUnits;
            }

            mKind = new byte[ZaoYuCatalog.MaxUnits];
            mTeam = new byte[ZaoYuCatalog.MaxUnits];
            mX = new byte[ZaoYuCatalog.MaxUnits];
            mY = new byte[ZaoYuCatalog.MaxUnits];
            mHp = new byte[ZaoYuCatalog.MaxUnits];
            mActed = new byte[ZaoYuCatalog.MaxUnits];
            mMoved = new byte[ZaoYuCatalog.MaxUnits];
            mSteps = new byte[ZaoYuCatalog.MaxUnits];
            for (var i = 0; i < mCount; i++)
            {
                mKind[i] = map.Kind[i];
                mTeam[i] = map.Team[i];
                mX[i] = map.X[i];
                mY[i] = map.Y[i];
                mHp[i] = (byte)ZaoYuCatalog.MaxHp(map.Kind[i]);
            }

            mCost = new int[ZaoYuCatalog.CellCount];
            mStepBuf = new int[ZaoYuCatalog.CellCount];
            mWorkCost = new int[ZaoYuCatalog.CellCount];
            mWorkStep = new int[ZaoYuCatalog.CellCount];
            mOrder = new int[ZaoYuCatalog.MaxUnits];
            mTurn = 1;
            mSide = ZaoYuCatalog.TeamPlayer;
            mPhase = ZaoYuCatalog.PhasePlay;
        }

        /// <summary>验证用的一局。地形和兵由调用方给，仍是这一份在打。</summary>
        public ZaoYuGame(int goal, int maxTurn, int holdTurn, int flag, int exit, byte[] ground, byte[] kind,
            byte[] team, byte[] x, byte[] y)
        {
            MapIndex = -1;
            MapName = "试";
            mGoal = goal;
            mMaxTurn = maxTurn;
            mHoldTurn = holdTurn;
            mFlag = flag;
            mExit = exit;
            mGround = ground;
            mCount = kind.Length;
            if (mCount > ZaoYuCatalog.MaxUnits)
            {
                mCount = ZaoYuCatalog.MaxUnits;
            }

            mKind = new byte[ZaoYuCatalog.MaxUnits];
            mTeam = new byte[ZaoYuCatalog.MaxUnits];
            mX = new byte[ZaoYuCatalog.MaxUnits];
            mY = new byte[ZaoYuCatalog.MaxUnits];
            mHp = new byte[ZaoYuCatalog.MaxUnits];
            mActed = new byte[ZaoYuCatalog.MaxUnits];
            mMoved = new byte[ZaoYuCatalog.MaxUnits];
            mSteps = new byte[ZaoYuCatalog.MaxUnits];
            for (var i = 0; i < mCount; i++)
            {
                mKind[i] = kind[i];
                mTeam[i] = team[i];
                mX[i] = x[i];
                mY[i] = y[i];
                mHp[i] = (byte)ZaoYuCatalog.MaxHp(kind[i]);
            }

            mCost = new int[ZaoYuCatalog.CellCount];
            mStepBuf = new int[ZaoYuCatalog.CellCount];
            mWorkCost = new int[ZaoYuCatalog.CellCount];
            mWorkStep = new int[ZaoYuCatalog.CellCount];
            mOrder = new int[ZaoYuCatalog.MaxUnits];
            mTurn = 1;
            mSide = ZaoYuCatalog.TeamPlayer;
            mPhase = ZaoYuCatalog.PhasePlay;
        }

        /// <summary>兵种。</summary>
        public int Kind(int unit)
        {
            return mKind[unit];
        }

        /// <summary>哪一方。</summary>
        public int Team(int unit)
        {
            return mTeam[unit];
        }

        /// <summary>现在的格子。</summary>
        public int Cell(int unit)
        {
            return mY[unit] * ZaoYuCatalog.Width + mX[unit];
        }

        /// <summary>横坐标。</summary>
        public int X(int unit)
        {
            return mX[unit];
        }

        /// <summary>纵坐标。</summary>
        public int Y(int unit)
        {
            return mY[unit];
        }

        /// <summary>当前生命。</summary>
        public int Hp(int unit)
        {
            return mHp[unit];
        }

        /// <summary>还活着。</summary>
        public bool Alive(int unit)
        {
            return unit >= 0 && unit < mCount && mHp[unit] > 0;
        }

        /// <summary>这一回合已经打完或待命。</summary>
        public bool Acted(int unit)
        {
            return mActed[unit] != 0;
        }

        /// <summary>这一回合已经走过。</summary>
        public bool Moved(int unit)
        {
            return mMoved[unit] != 0;
        }

        /// <summary>这一回合走过几格。用来算冲锋。</summary>
        public int Steps(int unit)
        {
            return mSteps[unit];
        }

        /// <summary>这一格的地形。</summary>
        public int GroundAt(int cell)
        {
            if (cell < 0 || cell >= mGround.Length)
            {
                return ZaoYuCatalog.GroundWall;
            }

            return mGround[cell];
        }

        /// <summary>把生命改成这个数。验证用来摆残血。</summary>
        public void SetHp(int unit, int hp)
        {
            if (unit < 0 || unit >= mCount)
            {
                return;
            }

            if (hp < 0)
            {
                hp = 0;
            }

            var max = ZaoYuCatalog.MaxHp(mKind[unit]);
            if (hp > max)
            {
                hp = max;
            }

            mHp[unit] = (byte)hp;
        }

        /// <summary>这一方还活着的、这一回合还没动完的，按弓、法、枪、步、骑排。返回支数。</summary>
        public int FillReady()
        {
            mReady = 0;
            for (var pass = 0; pass < 5; pass++)
            {
                for (var i = 0; i < mCount; i++)
                {
                    if (mHp[i] == 0 || mTeam[i] != mSide || mActed[i] != 0)
                    {
                        continue;
                    }

                    if (Rank(mKind[i]) != pass)
                    {
                        continue;
                    }

                    mOrder[mReady] = i;
                    mReady++;
                }
            }

            return mReady;
        }

        /// <summary>FillReady 排好的第几个。</summary>
        public int Ready(int index)
        {
            return mOrder[index];
        }

        /// <summary>算这支现在能走到哪。结果留在 CostAt、StepsAt。</summary>
        public void Prepare(int unit)
        {
            Fill(mKind[unit], mX[unit], mY[unit], ZaoYuCatalog.Move(mKind[unit]), unit, -1, -1, mCost, mStepBuf);
        }

        /// <summary>走到这一格要花的力。255 是走不到。</summary>
        public int CostAt(int cell)
        {
            return mCost[cell];
        }

        /// <summary>走到这一格经过几格。</summary>
        public int StepsAt(int cell)
        {
            return mStepBuf[cell];
        }

        /// <summary>从这一格、带这个步数，能不能打到那支。</summary>
        public bool CanAttack(int unit, int fromCell, int target)
        {
            if (!Alive(unit) || !Alive(target) || mTeam[unit] == mTeam[target])
            {
                return false;
            }

            var dist = Manhattan(fromCell, Cell(target));
            if (dist <= 0)
            {
                return false;
            }

            var range = ZaoYuCatalog.Range(mKind[unit], GroundAt(fromCell));
            if (dist > range)
            {
                return false;
            }

            if (dist > 1 && !ClearLos(fromCell, Cell(target)))
            {
                return false;
            }

            return true;
        }

        /// <summary>从这一格打出去的伤害。</summary>
        public int Preview(int unit, int fromCell, int steps, int target)
        {
            var dist = Manhattan(fromCell, Cell(target));
            return ZaoYuCatalog.Damage(mKind[unit], mKind[target], dist, steps, GroundAt(Cell(target)));
        }

        /// <summary>对方还活着时的反击。远程和法没有反击。</summary>
        public int PreviewCounter(int unit, int fromCell, int steps, int target)
        {
            var dist = Manhattan(fromCell, Cell(target));
            var dmg = ZaoYuCatalog.Damage(mKind[unit], mKind[target], dist, steps, GroundAt(Cell(target)));
            if (dmg >= mHp[target] || dist > 1 || mKind[target] == ZaoYuCatalog.KindMage)
            {
                return 0;
            }

            return ZaoYuCatalog.Damage(mKind[target], mKind[unit], 1, 0, GroundAt(fromCell));
        }

        /// <summary>
        /// 这支假如站在 standCell，对方下一回合最重的一击能打多少。
        /// deadUnit 当作已经不在场。自己原来的格子让出来。
        /// </summary>
        public int Incoming(int unit, int standCell, int deadUnit)
        {
            var best = 0;
            var kind = mKind[unit];
            var ground = GroundAt(standCell);
            for (var i = 0; i < mCount; i++)
            {
                if (i == unit || i == deadUnit || mHp[i] == 0 || mTeam[i] == mTeam[unit])
                {
                    continue;
                }

                Fill(mKind[i], mX[i], mY[i], ZaoYuCatalog.Move(mKind[i]), unit, deadUnit, standCell, mWorkCost,
                    mWorkStep);
                var cells = ZaoYuCatalog.CellCount;
                for (var cell = 0; cell < cells; cell++)
                {
                    if (mWorkCost[cell] == 255)
                    {
                        continue;
                    }

                    var dist = Manhattan(cell, standCell);
                    if (dist <= 0)
                    {
                        continue;
                    }

                    var range = ZaoYuCatalog.Range(mKind[i], GroundAt(cell));
                    if (dist > range)
                    {
                        continue;
                    }

                    if (dist > 1 && !ClearLos(cell, standCell))
                    {
                        continue;
                    }

                    var dmg = ZaoYuCatalog.Damage(mKind[i], kind, dist, mWorkStep[cell], ground);
                    if (dmg > best)
                    {
                        best = dmg;
                    }
                }
            }

            return best;
        }

        /// <summary>走到这一格。还没打，这一回合还能打一下。</summary>
        public int TryMove(int unit, int cell)
        {
            if (mPhase != ZaoYuCatalog.PhasePlay)
            {
                return ZaoYuCatalog.ActEnded;
            }

            if (!Alive(unit) || mActed[unit] != 0 || mMoved[unit] != 0 || mTeam[unit] != mSide)
            {
                return ZaoYuCatalog.ActBusy;
            }

            Prepare(unit);
            if (cell < 0 || cell >= ZaoYuCatalog.CellCount || mCost[cell] == 255)
            {
                return ZaoYuCatalog.ActRange;
            }

            if (cell != Cell(unit) && Occupied(cell, unit, -1, -1))
            {
                return ZaoYuCatalog.ActBusy;
            }

            mX[unit] = (byte)(cell % ZaoYuCatalog.Width);
            mY[unit] = (byte)(cell / ZaoYuCatalog.Width);
            mSteps[unit] = (byte)mStepBuf[cell];
            mMoved[unit] = 1;
            AfterAction();
            return ZaoYuCatalog.ActOk;
        }

        /// <summary>打这一支。打完这支这一回合就结束。</summary>
        public int TryAttack(int unit, int target)
        {
            if (mPhase != ZaoYuCatalog.PhasePlay)
            {
                return ZaoYuCatalog.ActEnded;
            }

            if (!Alive(unit) || mActed[unit] != 0 || mTeam[unit] != mSide)
            {
                return ZaoYuCatalog.ActBusy;
            }

            if (!CanAttack(unit, Cell(unit), target))
            {
                return ZaoYuCatalog.ActRange;
            }

            var from = Cell(unit);
            var dist = Manhattan(from, Cell(target));
            var dmg = ZaoYuCatalog.Damage(mKind[unit], mKind[target], dist, mSteps[unit], GroundAt(Cell(target)));
            Hurt(target, dmg);
            if (mHp[target] > 0 && dist <= 1 && mKind[target] != ZaoYuCatalog.KindMage)
            {
                var back = ZaoYuCatalog.Damage(mKind[target], mKind[unit], 1, 0, GroundAt(from));
                Hurt(unit, back);
            }

            mActed[unit] = 1;
            AfterAction();
            return ZaoYuCatalog.ActOk;
        }

        /// <summary>这支这一回合不再动。</summary>
        public int TryWait(int unit)
        {
            if (mPhase != ZaoYuCatalog.PhasePlay)
            {
                return ZaoYuCatalog.ActEnded;
            }

            if (!Alive(unit) || mActed[unit] != 0 || mTeam[unit] != mSide)
            {
                return ZaoYuCatalog.ActBusy;
            }

            mActed[unit] = 1;
            mMoved[unit] = 1;
            return ZaoYuCatalog.ActOk;
        }

        /// <summary>结束这一方。对方的回合由调用方再让他们动。</summary>
        public void EndTurn()
        {
            if (mPhase != ZaoYuCatalog.PhasePlay)
            {
                return;
            }

            for (var i = 0; i < mCount; i++)
            {
                if (mTeam[i] == mSide)
                {
                    mActed[i] = 1;
                }
            }

            if (mSide == ZaoYuCatalog.TeamPlayer)
            {
                mSide = ZaoYuCatalog.TeamEnemy;
                Wake(ZaoYuCatalog.TeamEnemy);
                return;
            }

            mSide = ZaoYuCatalog.TeamPlayer;
            mTurn++;
            Wake(ZaoYuCatalog.TeamPlayer);
            OnPlayerTurn();
        }

        /// <summary>抄出还在打的兵。数组由调用方准备，长度是兵数。</summary>
        public void Write(int[] kind, int[] team, int[] x, int[] y, int[] hp, int[] acted, int[] moved, int[] steps)
        {
            for (var i = 0; i < mCount; i++)
            {
                kind[i] = mKind[i];
                team[i] = mTeam[i];
                x[i] = mX[i];
                y[i] = mY[i];
                hp[i] = mHp[i];
                acted[i] = mActed[i];
                moved[i] = mMoved[i];
                steps[i] = mSteps[i];
            }
        }

        /// <summary>把存档读回这一局。长度不对就不动。</summary>
        public void Read(int turn, int side, int[] kind, int[] team, int[] x, int[] y, int[] hp, int[] acted,
            int[] moved, int[] steps)
        {
            if (kind == null || team == null || x == null || y == null || hp == null || acted == null || moved == null ||
                steps == null || kind.Length != mCount || team.Length != mCount || x.Length != mCount ||
                y.Length != mCount || hp.Length != mCount || acted.Length != mCount || moved.Length != mCount ||
                steps.Length != mCount)
            {
                return;
            }

            mTurn = turn < 1 ? 1 : turn;
            mSide = side == ZaoYuCatalog.TeamEnemy ? ZaoYuCatalog.TeamEnemy : ZaoYuCatalog.TeamPlayer;
            mPhase = ZaoYuCatalog.PhasePlay;
            for (var i = 0; i < mCount; i++)
            {
                mKind[i] = (byte)kind[i];
                mTeam[i] = team[i] == ZaoYuCatalog.TeamEnemy ? (byte)ZaoYuCatalog.TeamEnemy : (byte)ZaoYuCatalog.TeamPlayer;
                var px = x[i];
                var py = y[i];
                if (px < 0)
                {
                    px = 0;
                }

                if (py < 0)
                {
                    py = 0;
                }

                if (px >= ZaoYuCatalog.Width)
                {
                    px = ZaoYuCatalog.Width - 1;
                }

                if (py >= ZaoYuCatalog.Height)
                {
                    py = ZaoYuCatalog.Height - 1;
                }

                mX[i] = (byte)px;
                mY[i] = (byte)py;
                var hpValue = hp[i];
                var max = ZaoYuCatalog.MaxHp(mKind[i]);
                if (hpValue < 0)
                {
                    hpValue = 0;
                }

                if (hpValue > max)
                {
                    hpValue = max;
                }

                mHp[i] = (byte)hpValue;
                mActed[i] = acted[i] == 0 ? (byte)0 : (byte)1;
                mMoved[i] = moved[i] == 0 ? (byte)0 : (byte)1;
                mSteps[i] = (byte)(steps[i] < 0 ? 0 : steps[i]);
            }
        }

        /// <summary>这一格上活着的兵。没有是 -1。</summary>
        public int UnitAt(int cell)
        {
            for (var i = 0; i < mCount; i++)
            {
                if (mHp[i] > 0 && Cell(i) == cell)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>到最近的一个敌人有多远。没有敌人就是 99。</summary>
        public int DistNearest(int unit, int fromCell)
        {
            var best = 99;
            for (var i = 0; i < mCount; i++)
            {
                if (i == unit || mHp[i] == 0 || mTeam[i] == mTeam[unit])
                {
                    continue;
                }

                var dist = Manhattan(fromCell, Cell(i));
                if (dist < best)
                {
                    best = dist;
                }
            }

            return best;
        }

        private void OnPlayerTurn()
        {
            if (mPhase != ZaoYuCatalog.PhasePlay)
            {
                return;
            }

            if (Living(ZaoYuCatalog.TeamEnemy) == 0)
            {
                mPhase = ZaoYuCatalog.PhaseWon;
                return;
            }

            if (Living(ZaoYuCatalog.TeamPlayer) == 0)
            {
                mPhase = ZaoYuCatalog.PhaseLost;
                return;
            }

            if (mGoal == ZaoYuCatalog.GoalFlag && Occupies(ZaoYuCatalog.TeamPlayer, mFlag))
            {
                mPhase = ZaoYuCatalog.PhaseWon;
                return;
            }

            if (mGoal == ZaoYuCatalog.GoalHold && mTurn > mHoldTurn)
            {
                mPhase = ZaoYuCatalog.PhaseWon;
                return;
            }

            if (mTurn > mMaxTurn)
            {
                mPhase = ZaoYuCatalog.PhaseLost;
            }
        }

        private void AfterAction()
        {
            if (mPhase != ZaoYuCatalog.PhasePlay)
            {
                return;
            }

            if (Living(ZaoYuCatalog.TeamEnemy) == 0)
            {
                mPhase = ZaoYuCatalog.PhaseWon;
                return;
            }

            if (Living(ZaoYuCatalog.TeamPlayer) == 0)
            {
                mPhase = ZaoYuCatalog.PhaseLost;
                return;
            }

            if (mGoal == ZaoYuCatalog.GoalExit && Occupies(ZaoYuCatalog.TeamPlayer, mExit))
            {
                mPhase = ZaoYuCatalog.PhaseWon;
            }
        }

        private void Wake(int team)
        {
            for (var i = 0; i < mCount; i++)
            {
                if (mTeam[i] == team && mHp[i] > 0)
                {
                    mActed[i] = 0;
                    mMoved[i] = 0;
                    mSteps[i] = 0;
                }
            }
        }

        private int Living(int team)
        {
            var n = 0;
            for (var i = 0; i < mCount; i++)
            {
                if (mHp[i] > 0 && mTeam[i] == team)
                {
                    n++;
                }
            }

            return n;
        }

        private bool Occupies(int team, int cell)
        {
            if (cell < 0)
            {
                return false;
            }

            for (var i = 0; i < mCount; i++)
            {
                if (mHp[i] > 0 && mTeam[i] == team && Cell(i) == cell)
                {
                    return true;
                }
            }

            return false;
        }

        private void Hurt(int unit, int dmg)
        {
            var hp = mHp[unit] - dmg;
            if (hp < 0)
            {
                hp = 0;
            }

            mHp[unit] = (byte)hp;
        }

        private void Fill(int kind, int x, int y, int budget, int ignore, int dead, int block, int[] cost, int[] step)
        {
            var cells = ZaoYuCatalog.CellCount;
            for (var i = 0; i < cells; i++)
            {
                cost[i] = 255;
                step[i] = 0;
            }

            var start = y * ZaoYuCatalog.Width + x;
            cost[start] = 0;
            for (var iter = 0; iter < cells; iter++)
            {
                var changed = false;
                for (var cell = 0; cell < cells; cell++)
                {
                    var spent = cost[cell];
                    if (spent >= budget)
                    {
                        continue;
                    }

                    var cx = cell % ZaoYuCatalog.Width;
                    var cy = cell / ZaoYuCatalog.Width;
                    changed |= Relax(kind, cx + 1, cy, spent, step[cell], budget, ignore, dead, block, cost, step);
                    changed |= Relax(kind, cx - 1, cy, spent, step[cell], budget, ignore, dead, block, cost, step);
                    changed |= Relax(kind, cx, cy + 1, spent, step[cell], budget, ignore, dead, block, cost, step);
                    changed |= Relax(kind, cx, cy - 1, spent, step[cell], budget, ignore, dead, block, cost, step);
                }

                if (!changed)
                {
                    break;
                }
            }
        }

        private bool Relax(int kind, int x, int y, int spent, int steps, int budget, int ignore, int dead, int block,
            int[] cost, int[] step)
        {
            if (x < 0 || y < 0 || x >= ZaoYuCatalog.Width || y >= ZaoYuCatalog.Height)
            {
                return false;
            }

            var next = y * ZaoYuCatalog.Width + x;
            if (Occupied(next, ignore, dead, block))
            {
                return false;
            }

            var enter = ZaoYuCatalog.Enter(kind, mGround[next]);
            if (enter < 0)
            {
                return false;
            }

            var nextCost = spent + enter;
            if (nextCost > budget)
            {
                return false;
            }

            var nextStep = steps + 1;
            if (nextCost < cost[next] || (nextCost == cost[next] && nextStep > step[next]))
            {
                cost[next] = nextCost;
                step[next] = nextStep;
                return true;
            }

            return false;
        }

        private bool Occupied(int cell, int ignore, int dead, int block)
        {
            if (block >= 0 && cell == block)
            {
                return true;
            }

            for (var i = 0; i < mCount; i++)
            {
                if (i == ignore || i == dead || mHp[i] == 0)
                {
                    continue;
                }

                if (Cell(i) == cell)
                {
                    return true;
                }
            }

            return false;
        }

        private bool ClearLos(int from, int to)
        {
            var x0 = from % ZaoYuCatalog.Width;
            var y0 = from / ZaoYuCatalog.Width;
            var x1 = to % ZaoYuCatalog.Width;
            var y1 = to / ZaoYuCatalog.Width;
            var dx = x1 > x0 ? x1 - x0 : x0 - x1;
            var dy = y1 > y0 ? y1 - y0 : y0 - y1;
            var sx = x0 < x1 ? 1 : -1;
            var sy = y0 < y1 ? 1 : -1;
            var err = dx - dy;
            while (x0 != x1 || y0 != y1)
            {
                var e2 = err * 2;
                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }

                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
                }

                if (x0 == x1 && y0 == y1)
                {
                    return true;
                }

                var ground = mGround[y0 * ZaoYuCatalog.Width + x0];
                if (ground == ZaoYuCatalog.GroundWall || ground == ZaoYuCatalog.GroundForest)
                {
                    return false;
                }
            }

            return true;
        }

        private static int Manhattan(int a, int b)
        {
            var ax = a % ZaoYuCatalog.Width;
            var ay = a / ZaoYuCatalog.Width;
            var bx = b % ZaoYuCatalog.Width;
            var by = b / ZaoYuCatalog.Width;
            var dx = ax > bx ? ax - bx : bx - ax;
            var dy = ay > by ? ay - by : by - ay;
            return dx + dy;
        }

        private static int Rank(int kind)
        {
            if (kind == ZaoYuCatalog.KindArcher)
            {
                return 0;
            }

            if (kind == ZaoYuCatalog.KindMage)
            {
                return 1;
            }

            if (kind == ZaoYuCatalog.KindSpear)
            {
                return 2;
            }

            if (kind == ZaoYuCatalog.KindFoot)
            {
                return 3;
            }

            return 4;
        }
    }
}
