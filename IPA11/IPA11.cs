using System;

namespace IPA11
{
    public class Solution
    {
        public static void Main(string[] args)
        {
            Player[] players = new Player[4];
            for (int i = 0; i < players.Length; i++)
            {
                int id = int.Parse(Console.ReadLine());
                string skill = Console.ReadLine();
                string level = Console.ReadLine();
                int points = int.Parse(Console.ReadLine());
                players[i] = new Player(id, skill, level, points);
            }

            string skillInput = Console.ReadLine();
            string levelInput = Console.ReadLine();

            int total = findPointsForGivenSkill(players, skillInput);
            Console.WriteLine(total > 0 ? total.ToString() : "The given Skill is not available");

            Player result = getPlayerBasedOnLevel(players, levelInput, skillInput);
            if (result != null)
                Console.WriteLine(result.PlayerId);
            else
                Console.WriteLine("No player is available with specified level, skill and eligibility points");
        }

        public static int findPointsForGivenSkill(Player[] players, string skill)
        {
            int sum = 0;
            foreach (Player player in players)
            {
                if (string.Equals(player.Skill, skill, StringComparison.OrdinalIgnoreCase))
                    sum += player.Points;
            }
            return sum;
        }

        public static Player getPlayerBasedOnLevel(Player[] players, string level, string skill)
        {
            foreach (Player player in players)
            {
                if (string.Equals(player.Level, level, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(player.Skill, skill, StringComparison.OrdinalIgnoreCase) &&
                    player.Points >= 20)
                    return player;
            }
            return null;
        }
    }

    public class Player
    {
        private int playerId;
        private string skill;
        private string level;
        private int points;

        public Player(int playerId, string skill, string level, int points)
        {
            this.playerId = playerId;
            this.skill = skill;
            this.level = level;
            this.points = points;
        }

        public int PlayerId { get { return playerId; } set { playerId = value; } }
        public string Skill { get { return skill; } set { skill = value; } }
        public string Level { get { return level; } set { level = value; } }
        public int Points { get { return points; } set { points = value; } }
    }
}
