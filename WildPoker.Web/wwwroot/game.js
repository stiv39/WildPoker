// Page scaling, the browser's back button, saved scores and the animations of the battle page.
// Called from Services/GameScript.cs. Loaded in Program.cs, with the version of the game in the address.
window.wildPoker = (() => {
    const cardAnimationMs = 250;
    const flightMs = 400;
    const damageStepMs = 40;
    const maxDamageCountMs = 1000;
    const pauseBeforeStrikeMs = 250;
    const collapseMs = 800;
    const pauseAfterCollapseMs = 400;
    const delayBetweenCardsMs = 70;
    const delayBetweenStrikesMs = 40;
    const gatheredCardScale = 0.8;
    const gatheredCardSpacing = 90;
    const damageLabelWidth = 130;

    // Size of the castle pictures, and the height of the strip of grass at their bottom that stays in place.
    const castlePictureHeight = 260;
    const castleGroundHeight = 12;
    const castlePieceColumns = 7;
    const castlePieceRows = 5;

    const cubicIn = 'cubic-bezier(0.32, 0, 0.67, 0)';
    const cubicOut = 'cubic-bezier(0.33, 1, 0.68, 1)';

    const scoresKey = 'wildpoker.top_scores';
    const nicknameKey = 'wildpoker.nickname';

    // Smallest size at which everything on a page fits; smaller windows get a scaled down page.
    const landscapeSize = { width: 900, height: 660 };
    const portraitSize = { width: 430, height: 740 };

    // Players who asked their device for less motion get the result without the movement.
    const reducedMotion = matchMedia('(prefers-reduced-motion: reduce)');

    let app = null;
    let isMenu = true;
    let isGameRunning = false;
    let scale = 1;

    const wait = ms => new Promise(resolve => setTimeout(resolve, ms));

    // Ends also when the animation is stopped or stalls, so it can never block the game.
    function animate(element, keyframes, { duration, delay = 0, easing = 'linear' }) {
        if (reducedMotion.matches) {
            duration = 0;
            delay = 0;
        }

        const animation = element.animate(keyframes, { duration, delay, easing, fill: 'both' });

        return Promise.race([animation.finished.catch(() => { }), wait(duration + delay + 2000)]);
    }

    function fitStage() {
        const area = document.getElementById('stage-area');
        const stage = document.getElementById('stage');
        const isPortrait = area.clientWidth < area.clientHeight * 0.85;
        const size = isPortrait ? portraitSize : landscapeSize;

        scale = Math.min(1, area.clientWidth / size.width, area.clientHeight / size.height);
        stage.classList.toggle('portrait', isPortrait);
        stage.style.width = `${area.clientWidth / scale}px`;
        stage.style.height = `${area.clientHeight / scale}px`;
        stage.style.transform = `scale(${scale})`;
    }

    function start(appReference) {
        app = appReference;
        fitStage();
        new ResizeObserver(fitStage).observe(document.getElementById('stage-area'));

        addEventListener('popstate', () => {
            if (!isMenu) {
                history.pushState('page', '');
                app.invokeMethodAsync('OnBrowserBack');
            }
        });

        addEventListener('beforeunload', e => {
            if (isGameRunning) {
                e.preventDefault();
            }
        });
    }

    function setPage(menu, gameRunning) {
        isMenu = menu;
        isGameRunning = gameRunning;

        // An extra entry in the history, so the back button returns to the menu instead of leaving the website.
        if (!isMenu && history.state !== 'page') {
            history.pushState('page', '');
        }
    }

    // Position inside the given element, in the units of the page before it is scaled.
    function boundsIn(container, element) {
        const outer = container.getBoundingClientRect();
        const inner = element.getBoundingClientRect();

        return {
            x: (inner.left - outer.left) / scale,
            y: (inner.top - outer.top) / scale,
            width: inner.width / scale,
            height: inner.height / scale
        };
    }

    const centerOf = bounds => ({ x: bounds.x + bounds.width / 2, y: bounds.y + bounds.height / 2 });

    // Waits for cards that are still arriving, so two animations never move the same card.
    async function getCards(names) {
        const cards = names.map(x => document.querySelector(`[data-card="${x}"]`)).filter(x => x);
        const arriving = cards.flatMap(x => x.getAnimations()).map(x => x.finished.catch(() => { }));
        await Promise.race([Promise.all(arriving), wait(2000)]);

        return cards;
    }

    async function animateCardsLeaving(names) {
        const cards = await getCards(names);

        await Promise.all(cards.map(x =>
            animate(x, [{ transform: 'none', opacity: 1 }, { transform: 'scale(0.3)', opacity: 0 }], { duration: cardAnimationMs, easing: cubicIn })));
    }

    function flyTo(flyer, target, targetScale, delay, easing) {
        const from = flyer.position;
        flyer.position = `translate(${target.x - flyer.center.x}px, ${target.y - flyer.center.y}px) scale(${targetScale})`;

        return animate(flyer.element, [{ transform: from }, { transform: flyer.position }], { duration: flightMs, delay, easing });
    }

    function addFlyer(layer, element, bounds) {
        element.style.cssText = `left: ${bounds.x}px; top: ${bounds.y}px; width: ${bounds.width}px; height: ${bounds.height}px;`;
        layer.append(element);

        return { element, center: centerOf(bounds), position: 'none' };
    }

    // Played cards gather in the middle, add up their damage and then strike the castle.
    // Copies are flown over the page while the original cards are hidden.
    async function animateAttack(names, damage) {
        const cards = await getCards(names);
        const layer = document.getElementById('flying-cards');
        const playArea = document.getElementById('play-area');

        // The player left the page in the meantime.
        if (!layer || !playArea) {
            return;
        }

        const flyers = cards.map(x => {
            const picture = x.querySelector('img');
            const flyer = addFlyer(layer, picture.cloneNode(), boundsIn(layer, picture));
            x.style.visibility = 'hidden';
            return flyer;
        });

        // The damage is counted to the right of the cards, so the cards move a little to the left.
        const area = boundsIn(layer, playArea);
        const middle = centerOf(area);
        const spacing = Math.min(gatheredCardSpacing, (area.width - damageLabelWidth - 10) / flyers.length);
        const rowCenter = middle.x - damageLabelWidth / 2;

        await Promise.all(flyers.map((x, index) =>
            flyTo(x, { x: rowCenter + (index - (flyers.length - 1) / 2) * spacing, y: middle.y }, gatheredCardScale, index * delayBetweenCardsMs, cubicOut)));

        const label = document.createElement('div');
        label.className = 'damage';
        label.textContent = '0';
        flyers.push(addFlyer(layer, label, { x: rowCenter + flyers.length * spacing / 2, y: middle.y - 40, width: damageLabelWidth, height: 80 }));

        await countUp(label, damage);
        await wait(pauseBeforeStrikeMs);

        const castle = centerOf(boundsIn(layer, document.getElementById('castle') ?? layer));
        await Promise.all(flyers.map(async (x, index) => {
            await flyTo(x, castle, 0.4, index * delayBetweenStrikesMs, cubicIn);
            x.element.remove();
        }));
    }

    // Counts one by one. Big numbers count faster, so the player never waits longer than the maximum.
    async function countUp(label, damage) {
        const duration = reducedMotion.matches ? 0 : Math.min(damage * damageStepMs, maxDamageCountMs);
        const startTime = performance.now();
        let progress = 0;

        while (progress < 1) {
            await wait(10);
            progress = duration > 0 ? Math.min((performance.now() - startTime) / duration, 1) : 1;
            label.textContent = Math.floor(damage * progress);
        }
    }

    async function animateCastleHit() {
        const castle = document.getElementById('castle');

        if (castle) {
            await animate(castle, [0, -14, 14, -9, 9, -4, 0].map(x => ({ transform: `translateX(${x}px)` })), { duration: 300 });
        }
    }

    function bounceOut(x) {
        const n = 7.5625;
        const d = 2.75;

        if (x < 1 / d) {
            return n * x * x;
        }

        if (x < 2 / d) {
            return n * (x -= 1.5 / d) * x + 0.75;
        }

        if (x < 2.5 / d) {
            return n * (x -= 2.25 / d) * x + 0.9375;
        }

        return n * (x -= 2.625 / d) * x + 0.984375;
    }

    // The castle rumbles, breaks into pieces that fall to the ground, and stays a pile of rubble until the next battle.
    async function animateCastleCollapse() {
        await animateCastleHit();

        const castle = document.getElementById('castle');
        const rubble = document.getElementById('rubble');

        if (!castle || !rubble) {
            return;
        }

        const width = castle.offsetWidth;
        const height = castle.offsetHeight;
        const groundTop = height - castleGroundHeight * height / castlePictureHeight;
        const piece = { width: width / castlePieceColumns, height: groundTop / castlePieceRows };

        // The layer is centred like the castle, so the rubble stays in place when the window is resized.
        rubble.style.width = `${width}px`;

        const pieces = [];

        for (let row = 0; row < castlePieceRows; row++) {
            for (let column = 0; column < castlePieceColumns; column++) {
                const area = { x: column * piece.width, y: row * piece.height, ...piece };
                pieces.push({ element: addCastlePiece(castle, rubble, area), area });
            }
        }

        addCastlePiece(castle, rubble, { x: 0, y: groundTop, width, height: height - groundTop });
        castle.style.visibility = 'hidden';

        await Promise.all([...pieces.map(x => dropCastlePiece(x, groundTop)), raiseDust(rubble, width, groundTop)]);
        await wait(pauseAfterCollapseMs);
    }

    function addCastlePiece(castle, rubble, area) {
        const element = new Image();
        element.src = castle.src;
        element.alt = '';
        element.style.width = `${castle.offsetWidth}px`;
        element.style.height = `${castle.offsetHeight}px`;
        element.style.clipPath = `polygon(${[[0, 0], [1, 0], [1, 1], [0, 1]].map(([x, y]) => `${area.x + x * area.width}px ${area.y + y * area.height}px`).join(', ')})`;

        // Turn around the middle of the piece, not of the whole picture.
        const center = centerOf(area);
        element.style.transformOrigin = `${center.x}px ${center.y}px`;
        rubble.append(element);

        return element;
    }

    function dropCastlePiece({ element, area }, groundTop) {
        // Lower pieces give way first.
        const height = groundTop - area.y - area.height;
        const delay = height / groundTop * 200 + Math.random() * 80;

        const fall = height - Math.random() * area.height * 0.9;
        const drift = (Math.random() - 0.5) * area.width * 1.6;
        const angle = Math.random() * 150 - 75;
        const steps = 24;

        const keyframes = Array.from({ length: steps + 1 }, (_, i) => {
            const bounce = bounceOut(i / steps);
            const turn = 1 - (1 - i / steps) ** 3;

            return { transform: `translate(${drift * bounce}px, ${fall * bounce}px) rotate(${angle * turn}deg)` };
        });

        return animate(element, keyframes, { duration: collapseMs, delay });
    }

    function raiseDust(rubble, width, groundTop) {
        const cloudCount = 7;
        const size = width / 4;

        return Promise.all(Array.from({ length: cloudCount }, async (_, i) => {
            const cloud = document.createElement('div');
            cloud.className = 'dust';
            cloud.style.cssText = `left: ${width * (i + 0.5) / cloudCount - size / 2}px; top: ${groundTop - size * 0.7}px; width: ${size}px; height: ${size}px;`;
            rubble.append(cloud);

            await animate(cloud, [
                { transform: 'scale(0.3)', opacity: 0.5 },
                { transform: `translateY(${-size * 0.4}px) scale(1.4)`, opacity: 0 }
            ], { duration: collapseMs, delay: 200, easing: cubicOut });

            cloud.remove();
        }));
    }

    function restoreCastle() {
        document.getElementById('rubble')?.replaceChildren();
        document.getElementById('castle')?.style.removeProperty('visibility');
    }

    // The browser can refuse to store anything, for example in a private window. The game must work without it.
    function load(key) {
        try {
            return localStorage.getItem(key) ?? '';
        } catch {
            return '';
        }
    }

    function save(key, text) {
        try {
            localStorage.setItem(key, text);
        } catch (error) {
            console.warn('The browser did not save the data.', error);
        }
    }

    return {
        start, setPage, animateAttack, animateCardsLeaving, animateCastleHit, animateCastleCollapse, restoreCastle,
        loadScores: () => load(scoresKey),
        saveScores: scores => save(scoresKey, scores),
        loadNickname: () => load(nicknameKey),
        saveNickname: nickname => save(nicknameKey, nickname)
    };
})();

// Replaces the styles from index.html, which can still be from an older version, with the ones of this version.
await new Promise(resolve => {
    const current = document.querySelector('link[rel="stylesheet"]');
    const styles = current.cloneNode();
    styles.href = `game.css${new URL(import.meta.url).search}`;
    styles.onload = () => {
        current.remove();
        resolve();
    };
    styles.onerror = resolve;
    current.after(styles);
});
