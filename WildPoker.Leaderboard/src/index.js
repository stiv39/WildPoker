// Leaderboard shared by all players of the web version.
//   GET  /scores  the best scores
//   POST /scores  saves the score of a game: { gameId, nickname, score, castles }

const topScoresCount = 10;
const maxBodyLength = 1000;

// The same rules as in WildPoker.Web/Services/NicknameService.cs
const nicknamePattern = /^[\p{L}\p{M}\p{Nd} _-]{3,16}$/u;
const gameIdPattern = /^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$/;

// The game rules from WildPoker.Core that limit how high a score can be
const pointsStep = 5;
const bestHandValue = 400;
const startTurns = 3;
const maxExtraTurns = 5;
const maxCardChanges = 8;
const maxCastles = 1000;

export default {
	async fetch(request, env) {
		const headers = {
			'Access-Control-Allow-Origin': env.ALLOWED_ORIGIN,
			'Access-Control-Allow-Methods': 'GET, POST',
			'Access-Control-Allow-Headers': 'Content-Type',
			'Access-Control-Max-Age': '86400',
			'Cache-Control': 'no-store',
			'Vary': 'Origin'
		};
		const reply = (status, body) => body === undefined
			? new Response(null, { status, headers })
			: Response.json(body, { status, headers });

		if (new URL(request.url).pathname !== '/scores') {
			return reply(404, { error: 'Not found' });
		}

		if (request.method === 'OPTIONS') {
			return reply(204);
		}

		if (request.method !== 'GET' && request.method !== 'POST') {
			return reply(405, { error: 'Method not allowed' });
		}

		const isSaving = request.method === 'POST';

		// Stops other websites. Programs can send any origin, so the score is checked too.
		if (isSaving && request.headers.get('Origin') !== env.ALLOWED_ORIGIN) {
			return reply(403, { error: 'Not allowed' });
		}

		const limiter = isSaving ? env.SAVE_LIMIT : env.READ_LIMIT;
		const { success } = await limiter.limit({ key: request.headers.get('CF-Connecting-IP') ?? 'unknown' });

		if (!success) {
			return reply(429, { error: 'Too many requests' });
		}

		try {
			if (!isSaving) {
				return reply(200, await getTopScores(env.DB));
			}

			const entry = await readEntry(request);

			if (!entry) {
				return reply(400, { error: 'Invalid score' });
			}

			await saveScore(env.DB, entry);
			return reply(204);
		} catch (error) {
			console.error(error);
			return reply(500, { error: 'The leaderboard is not available' });
		}
	}
};

async function getTopScores(db) {
	const { results } = await db
		.prepare('SELECT nickname, score, castles, saved_at AS date FROM scores ORDER BY score DESC, saved_at LIMIT ?')
		.bind(topScoresCount)
		.all();

	return results;
}

// A game is sent after every defeated castle, so its row grows. An older result that arrives late is ignored.
async function saveScore(db, { gameId, nickname, score, castles }) {
	await db
		.prepare(`INSERT INTO scores (game_id, nickname, score, castles, saved_at) VALUES (?, ?, ?, ?, ?)
			ON CONFLICT (game_id) DO UPDATE SET score = excluded.score, castles = excluded.castles, saved_at = excluded.saved_at
			WHERE excluded.castles > scores.castles AND excluded.score > scores.score`)
		.bind(gameId, nickname, score, castles, new Date().toISOString())
		.run();
}

// Null when the data is not a possible result of a game.
async function readEntry(request) {
	const text = await request.text();

	if (text.length > maxBodyLength) {
		return null;
	}

	let entry;

	try {
		entry = JSON.parse(text);
	} catch {
		return null;
	}

	const { gameId, nickname, score, castles } = entry ?? {};
	const isValid = typeof gameId === 'string' && gameIdPattern.test(gameId)
		&& typeof nickname === 'string' && nicknamePattern.test(nickname) && nickname === nickname.trim()
		&& Number.isInteger(castles) && castles >= 1 && castles <= maxCastles
		&& Number.isInteger(score) && score % pointsStep === 0 && score >= castles * pointsStep && score <= getMaxScore(castles);

	return isValid ? { gameId, nickname, score, castles } : null;
}

// Every castle is fought with the best hand in every turn. An extra turn can be won after each castle.
function getMaxScore(castles) {
	let max = 0;

	for (let i = 0; i < castles; i++) {
		max += (startTurns + Math.min(i, maxExtraTurns)) * bestHandValue + maxCardChanges * pointsStep;
	}

	return max;
}
