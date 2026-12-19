// The four looks Perch's settings page offers. The slugs are the ones
// app/ClaudeTheme.cs writes to ~/.claude/perch-theme.json: keep the two lists in step.
export const PALETTES = {
  turuncu: {
    label: 'Turuncu Claude',
    roles: { accent: '#c96442', danger: '#b8392f', success: '#5a7d3a', warning: '#b07414', pro: '#7a5a9a' },
    light: {
      gray: {
        anchors: {
          'surface-0': '#f0e6d8',
          'surface-1': '#f5ede1',
          'surface-2': '#faf5ec',
          'text-primary': '#2b211a',
          'text-secondary': '#55463a',
          'text-muted': '#6b5a4b',
        },
      },
    },
    dark: {
      gray: {
        anchors: {
          'surface-0': '#1f1915',
          'surface-1': '#28201b',
          'surface-2': '#302722',
          'surface-3': '#372d27',
          'text-primary': '#f2e8dc',
          'text-secondary': '#d3c5b6',
          'text-muted': '#ae9e8e',
        },
      },
    },
  },
  gece: {
    label: 'Gece mavisi',
    roles: { accent: '#3b7bd4', danger: '#c0443c', success: '#3f8a5a', warning: '#b07a1c', pro: '#7a62c4' },
    light: {
      gray: {
        anchors: {
          'surface-0': '#e3e9f2',
          'surface-1': '#eaf0f7',
          'surface-2': '#f3f6fb',
          'text-primary': '#142033',
          'text-secondary': '#3a4a63',
          'text-muted': '#516079',
        },
      },
    },
    dark: {
      gray: {
        anchors: {
          'surface-0': '#0f1626',
          'surface-1': '#151d30',
          'surface-2': '#1b2439',
          'surface-3': '#212b42',
          'text-primary': '#e6edf8',
          'text-secondary': '#bcc8db',
          'text-muted': '#93a1b8',
        },
      },
    },
  },
  orman: {
    label: 'Orman',
    roles: { accent: '#3f8c5e', danger: '#b4442f', success: '#4f8a2f', warning: '#a8761a', pro: '#7d5c94' },
    light: {
      gray: {
        anchors: {
          'surface-0': '#e4eadf',
          'surface-1': '#ebf0e6',
          'surface-2': '#f4f7f0',
          'text-primary': '#1a2419',
          'text-secondary': '#3e4c3b',
          'text-muted': '#55634f',
        },
      },
    },
    dark: {
      gray: {
        anchors: {
          'surface-0': '#121a14',
          'surface-1': '#18221a',
          'surface-2': '#1e2920',
          'surface-3': '#243026',
          'text-primary': '#e5eee2',
          'text-secondary': '#bfcdb9',
          'text-muted': '#97a891',
        },
      },
    },
  },
  // Made for the dark alone: a sunset has no daytime version.
  gunbatimi: {
    label: 'Gün batımı',
    only: 'dark',
    roles: { accent: '#e8875a', danger: '#d14b4b', success: '#5f9e6a', warning: '#d49a2a', pro: '#b07ad6' },
    dark: {
      gray: {
        anchors: {
          'surface-0': '#1d1325',
          'surface-1': '#24182e',
          'surface-2': '#2b1d37',
          'surface-3': '#31223e',
          'text-primary': '#f6e9ee',
          'text-secondary': '#d8c3d0',
          'text-muted': '#b39cad',
        },
      },
    },
  },
} as const

export type ThemeSlug = keyof typeof PALETTES

export function isThemeSlug(value: unknown): value is ThemeSlug {
  return typeof value === 'string' && Object.hasOwn(PALETTES, value)
}
