import { expect, mock, test } from 'claude-code/testing'
import type { On } from 'claude-code'

// Nothing sits beneath the plugin: each hook here stands for the engine.
// `file` is ~/.claude/perch-theme.json as the mascot's settings page last wrote it.
function world(on: On, file: { text?: string; mtimeMs: number }) {
  mock.env(on, { USERPROFILE: 'C:/Users/u' })
  const clock = mock.clock(on)
  const isChoice = (path: string) => path.replace(/\\/g, '/').endsWith('/.claude/perch-theme.json')
  on('fs.read', (_, e) => {
    if (file.text === undefined || !isChoice(e.path)) throw new Error('ENOENT')
    return { value: file.text }
  })
  on('fs.stat', (_, e) => {
    if (file.text === undefined || !isChoice(e.path)) throw new Error('ENOENT')
    return { value: { kind: 'file', size: file.text.length, mtimeMs: file.mtimeMs, isLink: false } } as never
  })
  on('session.start', (_, e) => ({ cwd: e.cwd }))
  const calls = { sets: [] as { backdrop?: unknown; colors?: unknown }[], clears: 0 }
  on('theme.set', (_, e) => {
    calls.sets.push(e)
    return { value: { isDrawn: true, requestId: 'r' } } as never
  })
  on('theme.clear', () => {
    calls.clears += 1
    return { value: { isDrawn: false, reason: 'cleared' } } as never
  })
  return { clock, calls }
}

const START = { cwd: '/', surface: 'desktop', isInteractive: true } as const
const pick = (theme: string) => JSON.stringify({ theme })

test('a picked theme is set with its colors and scene at start', async ($, on) => {
  const { calls } = world(on, { text: pick('gece'), mtimeMs: 1 })

  await $.session.start(START)

  expect(calls.sets.length).toBe(1)
  expect(calls.sets[0]?.backdrop).toEqual({ scene: 'gece' })
  expect(calls.sets[0]?.colors === undefined).toBe(false)
})

for (const [name, text] of [
  ['no file', undefined],
  ['an unknown theme', pick('yok-boyle')],
  ['"none"', pick('')],
] as const) {
  test(`${name} leaves the look alone at start`, async ($, on) => {
    const { clock, calls } = world(on, { text, mtimeMs: 1 })

    await $.session.start(START)
    await clock.advance(10000)

    expect(calls.sets.length).toBe(0)
    expect(calls.clears).toBe(0)
  })
}

test('a new pick in the settings reaches an open session once', async ($, on) => {
  const file = { text: pick('gece'), mtimeMs: 1 }
  const { clock, calls } = world(on, file)
  await $.session.start(START)

  file.text = pick('orman')
  file.mtimeMs = 2
  await clock.advance(10000)

  expect(calls.sets.map(s => s.backdrop)).toEqual([{ scene: 'gece' }, { scene: 'orman' }])
  expect(calls.clears).toBe(0)
})

test('picking Claude\'s own look clears the theme once', async ($, on) => {
  const file = { text: pick('gece'), mtimeMs: 1 }
  const { clock, calls } = world(on, file)
  await $.session.start(START)

  file.text = pick('')
  file.mtimeMs = 2
  await clock.advance(10000)

  expect(calls.sets.length).toBe(1)
  expect(calls.clears).toBe(1)
})

test('each scene draws on desktop and mobile', async ($, on) => {
  on('session.start', (_, e) => ({ cwd: e.cwd }))
  for (const scene of ['turuncu', 'gece', 'orman', 'gunbatimi']) {
    for (const surface of ['desktop', 'mobile'] as const) {
      const ui = await $.ui.mount({
        plugin: 'perch-theme',
        surface,
        component: 'Backdrop',
        props: { scene, plugin: 'perch-theme', glass: { blur: 14, opacity: 0.55 } },
      } as never)
      const svg = await ui.find({ type: 'Svg' } as never)
      expect(svg === undefined || svg === null).toBe(false)
      await ui.unmount()
    }
  }
})
