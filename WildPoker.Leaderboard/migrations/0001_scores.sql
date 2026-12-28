CREATE TABLE scores (
    game_id TEXT PRIMARY KEY,
    nickname TEXT NOT NULL,
    score INTEGER NOT NULL,
    castles INTEGER NOT NULL,
    saved_at TEXT NOT NULL
) WITHOUT ROWID;

-- The top scores are read from the index, so opening the leaderboard does not scan the whole table.
CREATE INDEX scores_by_score ON scores (score DESC, saved_at);
