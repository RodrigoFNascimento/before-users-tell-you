// Code on slides comes from examples/ by name, with no markers in the code:
//   <<< @/../examples/02-x/src/X/File.cs#Cancel cs {1-3|5|all}
// Slidev's own `<<<` only understands region comments, so lines with a selector are
// replaced here by a fenced code block (keeping the language and highlight steps).
// Whole .cs files go through here too, so their XML doc comments are left out; +docs after the
// name or file keeps them (File.cs#Cancel+docs). Other whole files are left to Slidev.
import { definePreparserSetup } from '@slidev/types'
import { extract } from '../../scripts/snippet.mjs'

const IMPORT = /^(\s*)<<<\s*@\/\.\.\/examples\/(\S+?)(?:#([\w-]+))?(\+docs)?(?:\s+(\w+))?\s*(\{.*\})?\s*$/

export default definePreparserSetup(() => [
  {
    transformRawLines(lines) {
      for (let i = 0; i < lines.length; i++) {
        const m = IMPORT.exec(lines[i])
        if (!m) continue
        const isCSharp = m[2].endsWith('.cs')
        const [, indent, file, selector, docs, lang = isCSharp ? 'cs' : '', meta = ''] = m
        if (!selector && !docs && !isCSharp) continue
        const code = extract(file, selector, { docs: !!docs })
        if (code.includes('```'))
          throw new Error(`examples/${file}${selector ? `#${selector}` : ''} contains a code fence; it can't go on a slide this way`)
        const fence = [`${lang} ${meta}`.trim(), ...code.split('\n'), ''].map((l, j) =>
          j === 0 ? `${indent}\`\`\`${l}` : l ? `${indent}${l}` : '')
        fence[fence.length - 1] = `${indent}\`\`\``
        lines.splice(i, 1, ...fence)
        i += fence.length - 1
      }
    },
  },
])
