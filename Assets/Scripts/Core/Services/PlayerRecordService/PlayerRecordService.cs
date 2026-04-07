using UnityEngine;

namespace Asteroids.Core.Services.PlayerRecordService
{
    public class PlayerRecordService : IPlayerRecordService
    {
        private const string RecordKey = "HighScore";

        public int GetRecord()
        {
            return PlayerPrefs.GetInt(RecordKey, 0);
        }

        public bool TryUpdateRecord(int score)
        {
            int currentRecord = GetRecord();
            if (score <= currentRecord)
            {
                return false;
            }

            PlayerPrefs.SetInt(RecordKey, score);
            PlayerPrefs.Save();
            return true;
        }
    }
}
