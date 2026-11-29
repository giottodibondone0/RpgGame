using System;
using System.Collections.Generic;
using System.Text;

namespace RpgGame.Story
{
    public class StoryLevel
    {
        public string LevelName { get; }
        public string Dialogue { get; }
        public List<Round> Rounds { get; }

        public StoryLevel(string levelName, string dialogue, List<Round> rounds)
        {
            LevelName = levelName;
            Dialogue = dialogue;
            Rounds = rounds;
        }
    }
}
