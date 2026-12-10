using System;
using System.Collections.Generic;
using System.IO;
using _Project.Scripts.Core;
using _Project.Scripts.Data;
using UnityEngine;

namespace _Project.Scripts.Managers
{
    /// <summary>
    /// Quản lý lưu và tải tiến trình người chơi (ngày, vàng, sao, nâng cấp) dưới dạng JSON tại Application.persistentDataPath.
    /// </summary>
    public sealed class SaveLoadManager : MonoBehaviour
    {
        public static SaveLoadManager Instance { get; private set; }

        public static string SavePath => Path.Combine(Application.persistentDataPath, "PlayerData.json");

        private const string WebGLSaveKey = "CT239_PlayerData_JSON";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public bool HasSaveData()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return PlayerPrefs.HasKey(WebGLSaveKey);
#else
            return File.Exists(SavePath);
#endif
        }

        public bool SaveGame()
        {
            var day = DayManager.Instance;
            var upgrades = UpgradeManager.Instance;
            if (day == null || upgrades == null || !day.CanSaveProgress) return false;

            // Nếu đã kết thúc Ngày 7 (ngày cuối cùng của vòng lặp game), xóa save để hoàn tất game, không lưu sang Ngày 8
            if (day.CurrentDayIndex >= 7)
            {
                DeleteSaveData();
                return true;
            }

            var snapshot = new PlayerData
            {
                currentDayIndex = Mathf.Clamp(day.CurrentDayIndex + 1, 1, 7),
                playerGold = day.PlayerGold,
                totalReputationStars = day.TotalReputationStars,
                unlockedUpgradeIDs = new List<int>(),
                playerUpgrades = upgrades.ExportPlayerUpgrades(),

                daysHistory = new List<Player_DayHistory>(day.AllDaysHistory)
            };
            snapshot.playerUpgrades.RemoveAll(record => record.CurrentLevel == 0);
            foreach (var record in snapshot.playerUpgrades)
                snapshot.unlockedUpgradeIDs.Add(record.UpgradeID);

            try
            {
                WriteSnapshot(SavePath, snapshot);
                return true;
            }
            catch (Exception e) when (IsFileError(e))
            {
                Debug.LogError($"[SaveLoadManager] Không thể lưu tiến trình. {e.Message}");
                return false;
            }
        }

        public bool LoadGame()
        {
            var day = DayManager.Instance;
            var upgrades = UpgradeManager.Instance;
            if (day == null || upgrades == null || day.CurrentDayIndex > 0) return false;

            PlayerData snapshot;
            try
            {
                snapshot = ReadSnapshot(SavePath);
                if (snapshot == null) return false;

                // Nếu file save có ngày vượt quá Ngày 7 (do lỗi phiên bản cũ hoặc test dở Ngày 7)
                if (snapshot.currentDayIndex > 7)
                {
                    Debug.LogWarning(
                        "[SaveLoadManager] Dữ liệu lưu đã vượt quá Ngày 7. Đang xóa save cũ để bắt đầu vòng chơi mới từ Ngày 1.");
                    DeleteSaveData();
                    return false;
                }

                foreach (var record in snapshot.playerUpgrades)
                {
                    var definition = upgrades.GetUpgradeData(record.UpgradeID);
                    if (definition != null && record.CurrentLevel > definition.MaxLevel)
                        throw new InvalidDataException("Cấp nâng cấp vượt quá giới hạn.");
                }
            }
            catch (Exception e) when (e is InvalidDataException || e is ArgumentException)
            {
                QuarantineSave();
                Debug.LogWarning($"[SaveLoadManager] Dữ liệu lưu bị hỏng. {e.Message}");
                return false;
            }
            catch (Exception e) when (IsFileError(e))
            {
                Debug.LogError($"[SaveLoadManager] Không thể đọc tiến trình. {e.Message}");
                return false;
            }

            snapshot.playerUpgrades.RemoveAll(record => upgrades.GetUpgradeData(record.UpgradeID) == null);
            upgrades.ImportPlayerUpgrades(snapshot.playerUpgrades);
            GridManager.Instance?.RestoreVehicleCapacity(upgrades.GetBonusGridColumns());
            day.RestoreProgress(snapshot.currentDayIndex, snapshot.playerGold, snapshot.daysHistory,
                snapshot.totalReputationStars);
            return true;
        }

        // Thêm vào trong class SaveLoadManager
        public static void DeleteSaveData()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            PlayerPrefs.DeleteKey(WebGLSaveKey);
            PlayerPrefs.Save();
#else
            try
            {
                if (File.Exists(SavePath))
                {
                    File.Delete(SavePath);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveLoadManager] Không thể xóa file save: {e.Message}");
            }
#endif
        }

        private static PlayerData ReadSnapshot(string path)
        {
            string json;
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!PlayerPrefs.HasKey(WebGLSaveKey)) return null;
            json = PlayerPrefs.GetString(WebGLSaveKey, string.Empty);
            if (string.IsNullOrEmpty(json)) return null;
#else
            try
            {
                json = File.ReadAllText(path);
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }
#endif

            var snapshot = JsonUtility.FromJson<PlayerData>(json);
            if (snapshot == null || snapshot.currentDayIndex < 1 || snapshot.currentDayIndex == int.MaxValue ||
                snapshot.playerGold < 0 || snapshot.totalReputationStars < 0 || snapshot.playerUpgrades == null ||
                snapshot.unlockedUpgradeIDs == null)
                throw new InvalidDataException("Thiếu dữ liệu bắt buộc hoặc giá trị không hợp lệ.");

            var ids = new HashSet<int>();
            foreach (var record in snapshot.playerUpgrades)
            {
                if (record == null || record.UpgradeID <= 0 || record.CurrentLevel <= 0 || !ids.Add(record.UpgradeID))
                    throw new InvalidDataException("Bản ghi nâng cấp không hợp lệ.");
            }

            if (snapshot.unlockedUpgradeIDs.Count != ids.Count || !ids.SetEquals(snapshot.unlockedUpgradeIDs))
                throw new InvalidDataException("Danh sách ID nâng cấp không khớp với cấp độ đã lưu.");

            return snapshot;
        }

        private static void WriteSnapshot(string path, PlayerData snapshot)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            PlayerPrefs.SetString(WebGLSaveKey, JsonUtility.ToJson(snapshot, true));
            PlayerPrefs.Save();
#else
            // giữ nguyên toàn bộ code ghi File cũ của bạn ở đây
#endif
        }

        private static void QuarantineSave()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            DeleteSaveData();
#else
            // giữ nguyên code File.Move cũ
#endif
        }

        private static bool IsFileError(Exception e) => e is IOException || e is UnauthorizedAccessException;
    }
}