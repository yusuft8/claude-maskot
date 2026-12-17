import { expect, test } from 'claude-code/testing'

test('a measure writes both limits for the desktop mascot', async ($, on) => {
  const writes: { path: string; text: string }[] = []
  on('env.get', (_, e) => ({ value: e.name === 'USERPROFILE' ? 'C:/Users/u' : undefined }))
  on('fs.write', (_, e) => {
    writes.push({ path: e.path, text: e.text })
    return { value: undefined }
  })

  on('session.measure', () => ({ changed: [] }) as never)
  await $.session.measure({
    context: { window: 200000 },
    rateLimits: [
      { kind: 'five_hour', percentUsed: 42.5, resetsAt: '2026-12-18T01:00:00Z' },
      { kind: 'seven_day', percentUsed: 12 },
    ],
  } as never)

  expect(writes.length).toBe(1)
  expect(writes[0]?.path.replace(/\\/g, '/')).toBe('C:/Users/u/.claude/maskot-usage.json')
  const body = JSON.parse(writes[0]?.text ?? "")
  expect(body.five_hour).toEqual({ percent: 42.5, resetsAt: '2026-12-18T01:00:00Z' })
  expect(body.seven_day).toEqual({ percent: 12, resetsAt: null })
})

test('no reading yet leaves the file alone', async ($, on) => {
  let wrote = false
  on('env.get', () => ({ value: 'C:/Users/u' }))
  on('fs.write', () => {
    wrote = true
    return { value: undefined }
  })

  on('session.measure', () => ({ changed: [] }) as never)
  await $.session.measure({ context: { window: 200000 }, rateLimits: [] } as never)

  expect(wrote).toBe(false)
})
