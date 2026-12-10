//---
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-10
// Desc: 一局弹幕。自机、敌弹、自机弹和敌人都在这一份里
//---

namespace DanMu.Common
{

    /// <summary>
    /// 一关的身体。入口持有这一份，存档只抄关卡和残机，不另养一局。
    /// 坐标内部是像素乘 Scale，对外读像素。
    /// </summary>
    public sealed class DanMuGame
    {

        public const int PhasePlay = 0;

        public const int PhaseWon = 1;

        public const int PhaseLost = 2;

        private readonly int[] mBx = new int[DanMuCatalog.MaxBullets];
        private readonly int[] mBy = new int[DanMuCatalog.MaxBullets];
        private readonly int[] mBvx = new int[DanMuCatalog.MaxBullets];
        private readonly int[] mBvy = new int[DanMuCatalog.MaxBullets];
        private readonly int[] mBon = new int[DanMuCatalog.MaxBullets];
        private readonly int[] mBgraze = new int[DanMuCatalog.MaxBullets];

        private readonly int[] mSx = new int[DanMuCatalog.MaxShots];
        private readonly int[] mSy = new int[DanMuCatalog.MaxShots];
        private readonly int[] mSon = new int[DanMuCatalog.MaxShots];

        private readonly int[] mEx = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mEy = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mEhp = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mEkind = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mEinterval = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mEradius = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mEage = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mEcool = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mEon = new int[DanMuCatalog.MaxEnemies];

        private readonly int[] mSpecAt = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mSpecX = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mSpecY = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mSpecHp = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mSpecKind = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mSpecInterval = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mSpecRadius = new int[DanMuCatalog.MaxEnemies];
        private readonly int[] mSpecOn = new int[DanMuCatalog.MaxEnemies];

        private static readonly int[] RingVx = { 0, 2, 2, 2, 0, -2, -2, -2 };

        private static readonly int[] RingVy = { -2, -2, 0, 2, 2, 2, 0, -2 };

        private int mStage;
        private int mPx;
        private int mLives;
        private int mGraze;
        private int mStageGraze;
        private int mScore;
        private int mTick;
        private int mPhase;
        private int mInvuln;
        private int mFire;
        private int mLimit;
        private int mSpecs;
        private int mQuiet;

        /// <summary>从这一关、满残机开一局。</summary>
        public DanMuGame(int stage)
        {
            Begin(stage, DanMuCatalog.StartLives, 0, 0);
        }

        /// <summary>第几关。</summary>
        public int Stage => mStage;

        /// <summary>0 打着，1 过关，2 失败。</summary>
        public int Phase => mPhase;

        /// <summary>自机横坐标，像素。</summary>
        public int PlayerX => mPx / DanMuCatalog.Scale;

        /// <summary>自机纵坐标，像素。这一版不上下移动。</summary>
        public int PlayerY => DanMuCatalog.PlayerY;

        /// <summary>还能挨几次。到 0 这一关就输。</summary>
        public int Lives => mLives;

        /// <summary>这一局里的擦弹，过关会累进下一关。</summary>
        public int Graze => mGraze;

        /// <summary>只算这一关的擦弹。</summary>
        public int StageGraze => mStageGraze;

        /// <summary>分数。擦弹和击破都加在这里。</summary>
        public int Score => mScore;

        /// <summary>这一关已经走了多少拍。</summary>
        public int Tick => mTick;

        /// <summary>无敌还剩多少拍。</summary>
        public int Invuln => mInvuln;

        /// <summary>敌弹槽位数。空的也占着，读的人看 On。</summary>
        public int BulletSlots => DanMuCatalog.MaxBullets;

        /// <summary>自机弹槽位。</summary>
        public int ShotSlots => DanMuCatalog.MaxShots;

        /// <summary>敌人槽位。</summary>
        public int EnemySlots => DanMuCatalog.MaxEnemies;

        /// <summary>这一发敌弹还在。</summary>
        public int BulletOn(int index)
        {
            return index >= 0 && index < mBon.Length ? mBon[index] : 0;
        }

        /// <summary>敌弹横坐标，内部单位。</summary>
        public int BulletX(int index)
        {
            return mBx[index];
        }

        /// <summary>敌弹纵坐标，内部单位。</summary>
        public int BulletY(int index)
        {
            return mBy[index];
        }

        /// <summary>自机弹还在。</summary>
        public int ShotOn(int index)
        {
            return index >= 0 && index < mSon.Length ? mSon[index] : 0;
        }

        /// <summary>自机弹横坐标，内部单位。</summary>
        public int ShotX(int index)
        {
            return mSx[index];
        }

        /// <summary>自机弹纵坐标，内部单位。</summary>
        public int ShotY(int index)
        {
            return mSy[index];
        }

        /// <summary>这只敌人还在。</summary>
        public int EnemyOn(int index)
        {
            return index >= 0 && index < mEon.Length ? mEon[index] : 0;
        }

        /// <summary>敌人横坐标，内部单位。</summary>
        public int EnemyX(int index)
        {
            return mEx[index];
        }

        /// <summary>敌人纵坐标，内部单位。</summary>
        public int EnemyY(int index)
        {
            return mEy[index];
        }

        /// <summary>敌人种类。环和扇是 Boss。</summary>
        public int EnemyKind(int index)
        {
            return mEkind[index];
        }

        /// <summary>敌人半径，像素。</summary>
        public int EnemyRadius(int index)
        {
            return mEradius[index];
        }

        /// <summary>自机内部横坐标。</summary>
        public int PlayerRaw => mPx;

        /// <summary>敌弹横向速度，内部单位/拍。</summary>
        public int BulletVx(int index)
        {
            return mBvx[index];
        }

        /// <summary>敌弹纵向速度，内部单位/拍。向下是负的。</summary>
        public int BulletVy(int index)
        {
            return mBvy[index];
        }

        /// <summary>按存档里的残机和累计分重新开这一关。弹幕不抄，从这一关开头打。</summary>
        public void Begin(int stage, int lives, int score, int graze)
        {
            if (stage < 0)
            {
                stage = 0;
            }

            if (stage >= DanMuCatalog.StageCount)
            {
                stage = DanMuCatalog.StageCount - 1;
            }

            mStage = stage;
            mLives = lives < 1 ? 1 : lives;
            mScore = score < 0 ? 0 : score;
            mGraze = graze < 0 ? 0 : graze;
            mStageGraze = 0;
            mTick = 0;
            mPhase = PhasePlay;
            mInvuln = 0;
            mFire = 0;
            mQuiet = 0;
            mLimit = DanMuCatalog.TimeLimit(stage);
            mPx = DanMuCatalog.OpeningX(stage) * DanMuCatalog.Scale;
            ClearShots();
            ClearBullets();
            ClearEnemies();
            LoadSpecs(stage);
        }

        /// <summary>过了这一关就进下一关。残机和累计擦弹留着。</summary>
        public bool Advance()
        {
            if (mPhase != PhaseWon || mStage + 1 >= DanMuCatalog.StageCount)
            {
                return false;
            }

            Begin(mStage + 1, mLives, mScore, mGraze);
            return true;
        }

        /// <summary>验证用。清掉敌人和弹，不再刷人，方便单测擦弹和挨打。</summary>
        public void Quiet()
        {
            mQuiet = 1;
            mLimit = 100000;
            ClearBullets();
            ClearShots();
            ClearEnemies();
            for (var i = 0; i < mSpecs; i++)
            {
                mSpecOn[i] = 1;
            }
        }

        /// <summary>验证用。放一发不动的敌弹，坐标是像素。</summary>
        public void PlaceBullet(int xPx, int yPx)
        {
            AddBullet(xPx * DanMuCatalog.Scale, yPx * DanMuCatalog.Scale, 0, 0);
        }

        /// <summary>走一拍。dx 是像素，正数向右，范围会收到自机速度里。</summary>
        public void Step(int dx)
        {
            if (mPhase != PhasePlay)
            {
                return;
            }

            if (mQuiet == 0)
            {
                SpawnDue();
            }

            MovePlayer(dx);
            MoveShots();
            MoveBullets();
            ShotsHit();
            if (mQuiet == 0)
            {
                EnemyFire();
            }

            TouchPlayer();
            if (mPhase != PhasePlay)
            {
                return;
            }

            if (mQuiet == 0 && AllDown())
            {
                mPhase = PhaseWon;
                return;
            }

            mTick++;
            if (mInvuln > 0)
            {
                mInvuln--;
            }

            if (mTick >= mLimit)
            {
                mPhase = PhaseLost;
            }
        }

        private void LoadSpecs(int stage)
        {
            mSpecs = DanMuCatalog.SpecCount(stage);
            if (mSpecs > mSpecAt.Length)
            {
                mSpecs = mSpecAt.Length;
            }

            for (var i = 0; i < mSpecAt.Length; i++)
            {
                mSpecOn[i] = 0;
                mSpecAt[i] = 0;
                mSpecX[i] = 0;
                mSpecY[i] = 0;
                mSpecHp[i] = 0;
                mSpecKind[i] = 0;
                mSpecInterval[i] = 0;
                mSpecRadius[i] = 0;
            }

            for (var i = 0; i < mSpecs; i++)
            {
                DanMuCatalog.TrySpec(stage, i, out mSpecAt[i], out mSpecX[i], out mSpecY[i], out mSpecHp[i],
                    out mSpecKind[i], out mSpecInterval[i], out mSpecRadius[i]);
            }
        }

        private void SpawnDue()
        {
            for (var i = 0; i < mSpecs; i++)
            {
                if (mSpecOn[i] != 0 || mSpecAt[i] < 0)
                {
                    continue;
                }

                if (mTick >= mSpecAt[i])
                {
                    SpawnEnemy(i);
                }
            }

            if (LivingCount() > 0)
            {
                return;
            }

            for (var i = 0; i < mSpecs; i++)
            {
                if (mSpecOn[i] == 0 && mSpecAt[i] >= 0)
                {
                    return;
                }
            }

            for (var i = 0; i < mSpecs; i++)
            {
                if (mSpecOn[i] == 0 && mSpecAt[i] < 0)
                {
                    SpawnEnemy(i);
                    return;
                }
            }
        }

        private void SpawnEnemy(int spec)
        {
            var slot = -1;
            for (var i = 0; i < mEon.Length; i++)
            {
                if (mEon[i] == 0)
                {
                    slot = i;
                    break;
                }
            }

            if (slot < 0)
            {
                return;
            }

            mSpecOn[spec] = 1;
            mEon[slot] = 1;
            mEx[slot] = mSpecX[spec] * DanMuCatalog.Scale;
            mEy[slot] = mSpecY[spec] * DanMuCatalog.Scale;
            mEhp[slot] = mSpecHp[spec];
            mEkind[slot] = mSpecKind[spec];
            mEinterval[slot] = mSpecInterval[spec] < 1 ? 1 : mSpecInterval[spec];
            mEradius[slot] = mSpecRadius[spec];
            mEage[slot] = 0;
            mEcool[slot] = 1;
        }

        private void MovePlayer(int dx)
        {
            if (dx > DanMuCatalog.PlayerSpeed)
            {
                dx = DanMuCatalog.PlayerSpeed;
            }

            if (dx < -DanMuCatalog.PlayerSpeed)
            {
                dx = -DanMuCatalog.PlayerSpeed;
            }

            mPx += dx * DanMuCatalog.Scale;
            var min = 12 * DanMuCatalog.Scale;
            var max = (DanMuCatalog.Width - 12) * DanMuCatalog.Scale;
            if (mPx < min)
            {
                mPx = min;
            }

            if (mPx > max)
            {
                mPx = max;
            }

            mFire++;
            if (mFire >= DanMuCatalog.FireGap)
            {
                mFire = 0;
                AddShot(mPx, (DanMuCatalog.PlayerY + 8) * DanMuCatalog.Scale);
            }
        }

        private void MoveShots()
        {
            var speed = DanMuCatalog.ShotSpeed * DanMuCatalog.Scale;
            var top = DanMuCatalog.Height * DanMuCatalog.Scale;
            for (var i = 0; i < mSon.Length; i++)
            {
                if (mSon[i] == 0)
                {
                    continue;
                }

                mSy[i] += speed;
                if (mSy[i] > top)
                {
                    mSon[i] = 0;
                }
            }
        }

        private void MoveBullets()
        {
            var left = -40 * DanMuCatalog.Scale;
            var right = (DanMuCatalog.Width + 40) * DanMuCatalog.Scale;
            var bottom = -40 * DanMuCatalog.Scale;
            var top = (DanMuCatalog.Height + 40) * DanMuCatalog.Scale;
            for (var i = 0; i < mBon.Length; i++)
            {
                if (mBon[i] == 0)
                {
                    continue;
                }

                mBx[i] += mBvx[i];
                mBy[i] += mBvy[i];
                if (mBx[i] < left || mBx[i] > right || mBy[i] < bottom || mBy[i] > top)
                {
                    mBon[i] = 0;
                }
            }
        }

        private void ShotsHit()
        {
            for (var s = 0; s < mSon.Length; s++)
            {
                if (mSon[s] == 0)
                {
                    continue;
                }

                for (var e = 0; e < mEon.Length; e++)
                {
                    if (mEon[e] == 0)
                    {
                        continue;
                    }

                    var reach = (mEradius[e] + DanMuCatalog.ShotPx) * DanMuCatalog.Scale;
                    if (Dist2(mSx[s], mSy[s], mEx[e], mEy[e]) > (long)reach * reach)
                    {
                        continue;
                    }

                    mSon[s] = 0;
                    mEhp[e]--;
                    if (mEhp[e] <= 0)
                    {
                        mEon[e] = 0;
                        mScore += 100;
                    }

                    break;
                }
            }
        }

        private void EnemyFire()
        {
            for (var i = 0; i < mEon.Length; i++)
            {
                if (mEon[i] == 0)
                {
                    continue;
                }

                mEage[i]++;
                mEcool[i]--;
                if (mEcool[i] > 0)
                {
                    continue;
                }

                mEcool[i] = mEinterval[i];
                Fire(i);
            }
        }

        private void Fire(int enemy)
        {
            var kind = mEkind[enemy];
            var x = mEx[enemy];
            var y = mEy[enemy];
            if (kind == DanMuCatalog.KindDown)
            {
                AddBullet(x, y, 0, -3 * DanMuCatalog.Scale);
                return;
            }

            if (kind == DanMuCatalog.KindAim)
            {
                Aim(x, y);
                return;
            }

            if (kind == DanMuCatalog.KindFan)
            {
                for (var k = -2; k <= 2; k++)
                {
                    AddBullet(x, y, k * DanMuCatalog.Scale, -3 * DanMuCatalog.Scale);
                }

                return;
            }

            var gap = kind == DanMuCatalog.KindGap ? (mEage[enemy] / 28) % 8 : -1;
            for (var k = 0; k < 8; k++)
            {
                if (k == gap)
                {
                    continue;
                }

                AddBullet(x, y, RingVx[k] * DanMuCatalog.Scale, RingVy[k] * DanMuCatalog.Scale);
            }
        }

        private void Aim(int x, int y)
        {
            var playerY = DanMuCatalog.PlayerY * DanMuCatalog.Scale;
            var dy = playerY - y;
            if (dy > -DanMuCatalog.Scale)
            {
                dy = -DanMuCatalog.Scale;
            }

            var pixels = (-dy) / DanMuCatalog.Scale;
            if (pixels < 1)
            {
                pixels = 1;
            }

            var vx = (mPx - x) * 3 / pixels;
            AddBullet(x, y, vx, -3 * DanMuCatalog.Scale);
        }

        private void TouchPlayer()
        {
            var py = DanMuCatalog.PlayerY * DanMuCatalog.Scale;
            var hit = (DanMuCatalog.HitPx + DanMuCatalog.BulletPx) * DanMuCatalog.Scale;
            var graze = DanMuCatalog.GrazePx * DanMuCatalog.Scale;
            var hit2 = (long)hit * hit;
            var graze2 = (long)graze * graze;
            for (var i = 0; i < mBon.Length; i++)
            {
                if (mBon[i] == 0)
                {
                    continue;
                }

                var dist = Dist2(mBx[i], mBy[i], mPx, py);
                if (dist <= hit2)
                {
                    if (mInvuln > 0)
                    {
                        continue;
                    }

                    mBon[i] = 0;
                    mLives--;
                    if (mLives <= 0)
                    {
                        mPhase = PhaseLost;
                        return;
                    }

                    mInvuln = DanMuCatalog.InvulnTicks;
                    return;
                }

                if (mBgraze[i] == 0 && dist <= graze2)
                {
                    mBgraze[i] = 1;
                    mGraze++;
                    mStageGraze++;
                    mScore += 10;
                }
            }
        }

        private bool AllDown()
        {
            if (mSpecs <= 0)
            {
                return false;
            }

            for (var i = 0; i < mSpecs; i++)
            {
                if (mSpecOn[i] == 0)
                {
                    return false;
                }
            }

            return LivingCount() == 0;
        }

        private int LivingCount()
        {
            var count = 0;
            for (var i = 0; i < mEon.Length; i++)
            {
                if (mEon[i] != 0)
                {
                    count++;
                }
            }

            return count;
        }

        private void AddBullet(int x, int y, int vx, int vy)
        {
            for (var i = 0; i < mBon.Length; i++)
            {
                if (mBon[i] != 0)
                {
                    continue;
                }

                mBon[i] = 1;
                mBx[i] = x;
                mBy[i] = y;
                mBvx[i] = vx;
                mBvy[i] = vy;
                mBgraze[i] = 0;
                return;
            }
        }

        private void AddShot(int x, int y)
        {
            for (var i = 0; i < mSon.Length; i++)
            {
                if (mSon[i] != 0)
                {
                    continue;
                }

                mSon[i] = 1;
                mSx[i] = x;
                mSy[i] = y;
                return;
            }
        }

        private void ClearBullets()
        {
            for (var i = 0; i < mBon.Length; i++)
            {
                mBon[i] = 0;
            }
        }

        private void ClearShots()
        {
            for (var i = 0; i < mSon.Length; i++)
            {
                mSon[i] = 0;
            }
        }

        private void ClearEnemies()
        {
            for (var i = 0; i < mEon.Length; i++)
            {
                mEon[i] = 0;
            }
        }

        private static long Dist2(int x0, int y0, int x1, int y1)
        {
            var dx = (long)x0 - x1;
            var dy = (long)y0 - y1;
            return dx * dx + dy * dy;
        }
    }
}
