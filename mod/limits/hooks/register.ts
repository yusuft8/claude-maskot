import type { EngineInterface, Register, SessionRateLimit } from 'claude-code'

// Perch, the desktop mascot (app/), reads this file; the account's limits are the same
// in every session, so whichever session measured last simply wins.
async function save($: EngineInterface, limits: SessionRateLimit[]): Promise<void> {
  if (limits.length === 0) return
  try {
    const home = (await $.env.get('USERPROFILE')) ?? (await $.env.get('HOME'))
    if (home === undefined) return
    const pick = (kind: string) => {
      const l = limits.find(r => r.kind === kind)
      return l === undefined ? null : { percent: l.percentUsed, resetsAt: l.resetsAt ?? null }
    }
    const body = { five_hour: pick('five_hour'), seven_day: pick('seven_day'), updatedAt: new Date().toISOString() }
    await $.fs.write(`${home}/.claude/perch-usage.json`, JSON.stringify(body))
  } catch {
    // The mascot is decoration; never let it break a session.
  }
}

export const register: Register = on => {
  on('session.start', async ($, e, next) => {
    try {
      void save($, (await $.session.usage()).rateLimits)
    } catch {
      // No reading yet: the first measure brings one.
    }
    return next(e)
  })

  on('session.measure', async ($, e, next) => {
    await save($, e.rateLimits)
    return next(e)
  })
}
