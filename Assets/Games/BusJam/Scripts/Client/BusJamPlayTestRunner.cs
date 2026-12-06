//---------------------------------------------------------------------------------------
// Copyright (c) WithMe8 2023-2030
// Author: rongaihua
// Date: 2026-12-06
// Desc: 编辑器 Play 冒烟测试的运行器（只在 Editor Play 里被 PlayerPrefs 标记唤醒）
//---------------------------------------------------------------------------------------

#if UNITY_EDITOR
using System.Collections;
using BusJam.Common;
using UnityEngine;

namespace BusJam.Client
{
    /// <summary>
    /// 由 BusJam.Editor.BusJamPlayTest 打开入口场景并进 Play 后唤醒。
    /// 跑一遍：主页 → 第 1 关 → 点几辆车 → 第 36 关 → 回主页，出三张截图，把结果写回 PlayerPrefs。
    /// 平时 PlayerPrefs 标记是 0，不会执行；构建里整段被 UNITY_EDITOR 裁掉。
    /// </summary>
    public sealed class BusJamPlayTestRunner : MonoBehaviour
    {
        private const string PendingKey = "busjam.playtest.pending";
        private const string ResultKey = "busjam.playtest.result";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (PlayerPrefs.GetInt(PendingKey, 0) != 1)
            {
                return;
            }

            PlayerPrefs.SetInt(PendingKey, 0);
            PlayerPrefs.SetInt(ResultKey, 0);
            PlayerPrefs.Save();
            var go = new GameObject("BusJamPlayTestRunner");
            DontDestroyOnLoad(go);
            go.AddComponent<BusJamPlayTestRunner>();
        }

        private void Start()
        {
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            var code = 2;
            try
            {
                yield return new WaitForSeconds(0.5f);
                var entry = BusJamGameEntry.Instance;
                if (entry == null)
                {
                    Debug.LogError("[BusJam] PLAYTEST 失败：找不到 BusJamGameEntry");
                    yield break;
                }

                Debug.Log("[BusJam] PLAYTEST 关卡数 " + entry.Levels.Count);
                if (entry.Levels.Count == 0)
                {
                    yield break;
                }

                entry.StartLevel(0);
                yield return new WaitForSeconds(0.8f);
                var game = entry.Game;
                if (game == null || game.State == null)
                {
                    Debug.LogError("[BusJam] PLAYTEST 失败：GameView 没建起来");
                    yield break;
                }

                Debug.Log("[BusJam] PLAYTEST 第 1 关状态：等待 " + game.State.Waiting() + "，车位空 " +
                          game.State.FreeSpot());
                ScreenCapture.CaptureScreenshot(ShotPath("busjam-playtest-1.png"));
                yield return new WaitForEndOfFrame();

                var solution = BusJamSolver.Solve(entry.Levels[0], 300000).Solution;
                if (solution != null)
                {
                    for (var i = 0; i < solution.Count && i < 4; i++)
                    {
                        var vid = solution[i];
                        var waited = 0f;
                        while (waited < 5f &&
                               (game.State == null || game.State.FreeSpot() < 0 ||
                                game.State.FirstBlocker(vid) != -1))
                        {
                            waited += Time.deltaTime;
                            yield return null;
                        }

                        game.Tap(vid);
                        yield return new WaitForSeconds(0.7f);
                    }
                }

                Debug.Log("[BusJam] PLAYTEST 点车后：moves " + game.State.Moves + "，上车 " +
                          game.State.Boards + "，等待 " + game.State.Waiting());
                ScreenCapture.CaptureScreenshot(ShotPath("busjam-playtest-2.png"));
                yield return new WaitForEndOfFrame();

                entry.StartLevel(35);
                yield return new WaitForSeconds(1.2f);
                if (entry.Game == null || entry.Game.State == null)
                {
                    Debug.LogError("[BusJam] PLAYTEST 失败：第 36 关没建起来");
                    yield break;
                }

                Debug.Log("[BusJam] PLAYTEST 第 36 关状态：等待 " + entry.Game.State.Waiting() + "，车位空 " +
                          entry.Game.State.FreeSpot());
                ScreenCapture.CaptureScreenshot(ShotPath("busjam-playtest-3.png"));
                yield return new WaitForEndOfFrame();

                entry.ShowHome();
                yield return new WaitForSeconds(0.4f);
                ScreenCapture.CaptureScreenshot(ShotPath("busjam-playtest-4.png"));
                yield return new WaitForEndOfFrame();
                code = 1;
                Debug.Log("[BusJam] PLAYTEST OK");
            }
            finally
            {
                Finish(code);
            }
        }

        private static string ShotPath(string name)
        {
            return Application.dataPath + "/../" + name;
        }

        private static void Finish(int code)
        {
            PlayerPrefs.SetInt(ResultKey, code);
            PlayerPrefs.Save();
        }
    }
}
#endif
