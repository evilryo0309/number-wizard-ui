// Plays the web build in headless Chrome, by touch on a 390 px phone or with --keys on a computer. It loses the first
// game by saying yes to the third guess, and then beats the computer with the number 731. It turns
// the phone during the second guess.
//
//   node tools/play.mjs <buildDir> [--keys] [--lang en] [--size 390x844] [--calm] [--pictures <dir>] [--record <dir>]
import { run } from './player.mjs';
import { sleep } from './web-smoke.mjs';

const NUMBER = 731;
const KEYS = { Start: ['Enter', 13], Yes: ['Enter', 13], Again: ['Enter', 13], Higher: ['ArrowUp', 38], Lower: ['ArrowDown', 40] };

await run(async (game) => {
  const choose = (choice, options) => game.choose(choice, KEYS[choice], options);

  /** Answers truthfully until `stop` holds or the computer runs out of guesses. */
  async function answer(stop) {
    let now = await game.until('the first guess', ({ step }) => step === 'Asking');
    while (now.step === 'Asking' && !stop(now)) {
      const { left } = now;
      await sleep(900);
      await game.picture(`guess-${4 - left}`);
      if (left === 2) await game.turn();
      await choose(NUMBER > now.guess ? 'Higher' : 'Lower');
      now = await game.until('the next guess', ({ step, left: after }) => step !== 'Asking' || after < left);
    }
    return now;
  }

  await sleep(1200);
  await game.picture('title');
  // The tap is quicker than a frame, which once stopped the page for good.
  await choose('Start', { quick: true });
  await answer(({ left }) => left === 1);
  await sleep(900);
  await choose('Yes');
  const lost = await game.until('the end', ({ step }) => step === 'Lost');
  game.say(`said yes to the third guess: "${lost.title}"`);
  await sleep(1400);
  await game.picture('lost');

  for (;;) {
    await choose('Again');
    await game.until('the title', ({ step }) => step === 'Title');
    await choose('Start');
    const end = await answer(({ guess }) => guess === NUMBER);
    if (end.step === 'Won') {
      game.say(`${NUMBER} got past four guesses: "${end.title}"`);
      break;
    }
    game.say('the computer hit the number, so one more game');
    await choose('Yes');
  }
  await sleep(1600);
  await game.picture('won');
});
