import type { EngineInterface, Register, ThemeSetArgs } from 'claude-code'

import { makeColors } from './make-colors.js'
import { isThemeSlug, PALETTES, type ThemeSlug } from './palettes'
import { SCENES } from './scenes'

// Perch's settings page writes the chosen look here: { "theme": "gece" },
// or an empty theme for Claude's own look.
const CHOICE_FILE = '.claude/perch-theme.json'
const POLL_MS = 3000

async function choiceFile($: EngineInterface): Promise<string | undefined> {
  const home = (await $.env.get('USERPROFILE')) ?? (await $.env.get('HOME'))
  return home === undefined ? undefined : `${home}/${CHOICE_FILE}`
}

// undefined: no file or a slug this version does not know, so leave the look alone.
// null: the person picked Claude's own look.
async function readChoice($: EngineInterface, path: string): Promise<ThemeSlug | null | undefined> {
  try {
    const theme: unknown = JSON.parse(await $.fs.read(path)).theme
    if (theme === '' || theme === null) return null
    return isThemeSlug(theme) ? theme : undefined
  } catch {
    return undefined
  }
}

const looks = new Map<ThemeSlug, ThemeSetArgs>()

function lookOf(slug: ThemeSlug): ThemeSetArgs {
  let look = looks.get(slug)
  if (look === undefined) {
    look = { colors: makeColors(PALETTES[slug]).theme, backdrop: { scene: slug } }
    looks.set(slug, look)
  }
  return look
}

// What this session shows now; starts over on a reload, which runs session.start again.
let shown: ThemeSlug | null | undefined

async function apply($: EngineInterface, choice: ThemeSlug | null | undefined): Promise<void> {
  if (choice === undefined || choice === shown) return
  // Clear only on the person's own pick of "none", never at start: another
  // plugin's look may stand.
  if (choice === null) {
    if (shown !== undefined) await $.theme.clear()
  } else {
    await $.theme.set(lookOf(choice))
  }
  shown = choice
}

export const register: Register = on => {
  on('session.start', async ($, e, next) => {
    try {
      const path = await choiceFile($)
      if (path !== undefined) {
        const first = await readChoice($, path)
        // "none" at start means nothing to do.
        if (first !== null) await apply($, first)
        let seen = 0
        $.clock.every(POLL_MS, () => {
          void (async () => {
            try {
              const { mtimeMs } = await $.fs.stat(path)
              if (mtimeMs === seen) return
              seen = mtimeMs
              await apply($, await readChoice($, path))
            } catch {
              // No file yet: nothing picked.
            }
          })()
        })
      }
    } catch (error) {
      // A look is decoration; never let it break a session.
      $.ui.log(String(error))
    }
    return next(e)
  })

  on('ui.render', { component: 'Backdrop' }, ($, e, next) => {
    if (e.surface !== 'desktop' && e.surface !== 'mobile') return next(e)
    if (e.props.plugin !== 'perch-theme' || !isThemeSlug(e.props.scene)) return next(e)
    const { Svg } = $.ui.resolve(e)
    const scene = SCENES[e.props.scene]
    return <Svg source={scene.svg} alt={scene.alt} />
  })
}
