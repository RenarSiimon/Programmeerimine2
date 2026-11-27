using System;

namespace KooliProjekt.Application.Features.Public
{
    public class PublicTournamentDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class PublicGameDto
    {
        public int Id { get; set; }
        public Data.Round Round { get; set; }
        public DateTime StartTime { get; set; }
        public int HomeTeamGoals { get; set; }
        public int AwayTeamGoals { get; set; }
    }

    public class PublicTeamDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
    }

    public class PublicScoreboardDto
    {
        public int Id { get; set; }
        public int Place { get; set; }
        public int Points { get; set; }
    }

    public class PublicPredictionDto
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public DateTime PredictionTime { get; set; }
        public int HomeTeamGoals { get; set; }
        public int AwayTeamGoals { get; set; }
        public int Points { get; set; }
    }

    public class PublicUserProfileDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
    }

    public class PublicPredictionStatsDto
    {
        public int PredictionCount { get; set; }
        public int Points { get; set; }
    }
}
