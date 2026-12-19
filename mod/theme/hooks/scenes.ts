// One slow backdrop per look. Pure vector, motion in CSS only, every moving part
// drawn at rest in the markup so Reduce Motion still shows a finished picture.
// The art keeps to the top and the sides: the words sit in the middle, the
// message box at the foot.
import type { ThemeSlug } from './palettes'

const TURUNCU = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1600 1000" preserveAspectRatio="xMidYMid slice">
<style>
.bg{fill:#f0e6d8}.a{fill:#eeb08a}.b{fill:#f5cfae}.c{fill:#e08a62}
.s{animation:sway 48s ease-in-out infinite alternate}
.t{animation:sway2 62s ease-in-out infinite alternate}
@keyframes sway{from{transform:translate(0px,0px)}to{transform:translate(-70px,45px)}}
@keyframes sway2{from{transform:translate(0px,0px)}to{transform:translate(55px,-35px)}}
@media (prefers-color-scheme: dark){.bg{fill:#1f1915}.a{fill:#6a3420}.b{fill:#47291c}.c{fill:#8a4026}}
</style>
<defs><filter id="soft" x="-50%" y="-50%" width="200%" height="200%"><feGaussianBlur stdDeviation="60"/></filter></defs>
<rect class="bg" width="1600" height="1000"/>
<g filter="url(#soft)" opacity="0.7">
<circle class="b s" cx="1440" cy="110" r="280"/>
<circle class="a t" cx="1540" cy="300" r="170"/>
<circle class="c s" cx="110" cy="70" r="140"/>
<circle class="b t" cx="40" cy="620" r="190"/>
</g>
</svg>`

const GECE = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1600 1000" preserveAspectRatio="xMidYMid slice">
<style>
.s0{stop-color:#c9d6ea}.s1{stop-color:#e3e9f2}
.moon{fill:#ffffff;opacity:0.7}.cloud{fill:#ffffff;opacity:0.55}.star{fill:#ffffff;opacity:0}
.tw{animation:tw 9s ease-in-out infinite alternate}
.d1{animation-delay:-3s}.d2{animation-delay:-6s}
.drift{animation:drift 90s linear infinite alternate}
@keyframes tw{from{opacity:0.35}to{opacity:0.9}}
@keyframes drift{from{transform:translate(0px,0px)}to{transform:translate(-120px,0px)}}
@media (prefers-color-scheme: dark){
.s0{stop-color:#070c18}.s1{stop-color:#0f1626}
.moon{fill:#e9eef8;opacity:0.85}.cloud{fill:#25304a;opacity:0.5}.star{opacity:0.6}
}
@media (prefers-color-scheme: light){.tw{animation:none}}
</style>
<defs><linearGradient id="sky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" class="s0"/><stop offset="1" class="s1"/></linearGradient>
<mask id="cut"><rect width="400" height="400" fill="#fff"/><circle cx="318" cy="70" r="40" fill="#000"/></mask></defs>
<rect width="1600" height="1000" fill="url(#sky)"/>
<g class="star">
<circle class="tw" cx="90" cy="60" r="2"/><circle class="tw d1" cx="210" cy="140" r="1.5"/><circle class="tw d2" cx="330" cy="40" r="2"/>
<circle class="tw d1" cx="470" cy="110" r="1.5"/><circle class="tw" cx="600" cy="30" r="1.5"/><circle class="tw d2" cx="760" cy="90" r="2"/>
<circle class="tw" cx="880" cy="160" r="1.5"/><circle class="tw d1" cx="1010" cy="50" r="2"/><circle class="tw d2" cx="1130" cy="130" r="1.5"/>
<circle class="tw" cx="1250" cy="200" r="1.5"/><circle class="tw d1" cx="60" cy="260" r="1.5"/><circle class="tw d2" cx="140" cy="420" r="2"/>
<circle class="tw" cx="40" cy="560" r="1.5"/><circle class="tw d2" cx="1560" cy="420" r="1.5"/><circle class="tw d1" cx="1500" cy="560" r="2"/>
<circle class="tw" cx="1420" cy="330" r="1.5"/><circle class="tw d1" cx="380" cy="220" r="1.5"/><circle class="tw d2" cx="1340" cy="40" r="1.5"/>
</g>
<g class="cloud drift"><ellipse cx="260" cy="230" rx="200" ry="26"/><ellipse cx="1220" cy="260" rx="240" ry="22"/><ellipse cx="700" cy="180" rx="150" ry="16"/></g>
<svg width="100%" height="100%" viewBox="0 0 400 400" preserveAspectRatio="xMaxYMin meet">
<circle class="moon" cx="300" cy="80" r="46" mask="url(#cut)"/>
</svg>
</svg>`

const ORMAN = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1600 1000" preserveAspectRatio="xMidYMid slice">
<style>
.bg{fill:#e4eadf}.far{fill:#c3d2bb}.near{fill:#9fb796}.mist{fill:#ffffff;opacity:0.35}.fly{fill:#e8f0a0;opacity:0}
.glow{animation:glow 7s ease-in-out infinite alternate}
.g1{animation-delay:-2s}.g2{animation-delay:-4.5s}
.rise{animation:rise 30s ease-in-out infinite alternate}
.mv{animation:mv 70s ease-in-out infinite alternate}
@keyframes glow{from{opacity:0.15}to{opacity:0.85}}
@keyframes rise{from{transform:translate(0px,0px)}to{transform:translate(18px,-40px)}}
@keyframes mv{from{transform:translate(0px,0px)}to{transform:translate(80px,0px)}}
@media (prefers-color-scheme: dark){
.bg{fill:#121a14}.far{fill:#1a261c}.near{fill:#0c130e}.mist{fill:#2c3b2e;opacity:0.35}.fly{opacity:0.5}
}
@media (prefers-color-scheme: light){.glow{animation:none}}
</style>
<defs><symbol id="pine" viewBox="-60 0 120 260" overflow="visible">
<path d="M0 0L34 64H16L46 120H22L56 190H-56L-22 120H-46L-16 64H-34Z"/><rect x="-7" y="188" width="14" height="40"/>
</symbol></defs>
<rect class="bg" width="1600" height="1000"/>
<g class="far">
<use href="#pine" x="-10" y="120" width="140" height="300"/><use href="#pine" x="90" y="60" width="160" height="340"/>
<use href="#pine" x="1380" y="80" width="160" height="340"/><use href="#pine" x="1480" y="140" width="140" height="300"/>
<use href="#pine" x="40" y="430" width="150" height="320"/><use href="#pine" x="1430" y="420" width="150" height="320"/>
</g>
<g class="near">
<use href="#pine" x="-70" y="200" width="200" height="440"/><use href="#pine" x="1470" y="180" width="200" height="440"/>
<use href="#pine" x="-40" y="560" width="180" height="400"/><use href="#pine" x="1480" y="580" width="180" height="400"/>
</g>
<g class="mist mv"><ellipse cx="300" cy="330" rx="380" ry="30"/><ellipse cx="1300" cy="300" rx="360" ry="26"/></g>
<g class="fly">
<g class="rise"><circle class="glow" cx="220" cy="300" r="4"/><circle class="glow g1" cx="300" cy="520" r="3"/><circle class="glow g2" cx="160" cy="700" r="3.5"/></g>
<g class="rise g1"><circle class="glow g2" cx="1350" cy="260" r="3.5"/><circle class="glow" cx="1290" cy="480" r="3"/><circle class="glow g1" cx="1410" cy="660" r="4"/></g>
</g>
</svg>`

const GUNBATIMI = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1600 1000" preserveAspectRatio="xMidYMid slice">
<style>
.sink{animation:sink 80s ease-in-out infinite alternate}
.drift{animation:drift 60s ease-in-out infinite alternate}
.tw{animation:tw 10s ease-in-out infinite alternate}
.d1{animation-delay:-4s}
@keyframes sink{from{transform:translate(0px,0px)}to{transform:translate(0px,24px)}}
@keyframes drift{from{transform:translate(0px,0px)}to{transform:translate(-90px,0px)}}
@keyframes tw{from{opacity:0.3}to{opacity:0.8}}
</style>
<defs>
<linearGradient id="sky" x1="0" y1="0" x2="0" y2="1">
<stop offset="0" stop-color="#3a1d4a"/><stop offset="0.35" stop-color="#2a1838"/><stop offset="1" stop-color="#1d1325"/>
</linearGradient>
<linearGradient id="sun" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffc27a"/><stop offset="1" stop-color="#e8605a"/></linearGradient>
<mask id="bands"><rect width="400" height="400" fill="#fff"/>
<rect y="104" width="400" height="5" fill="#000"/><rect y="118" width="400" height="7" fill="#000"/><rect y="134" width="400" height="9" fill="#000"/></mask>
</defs>
<rect width="1600" height="1000" fill="url(#sky)"/>
<g fill="#f6e9ee"><circle class="tw" cx="120" cy="70" r="1.6" opacity="0.5"/><circle class="tw d1" cx="260" cy="140" r="1.4" opacity="0.5"/><circle class="tw" cx="420" cy="60" r="1.6" opacity="0.5"/><circle class="tw d1" cx="80" cy="300" r="1.4" opacity="0.5"/><circle class="tw" cx="200" cy="460" r="1.4" opacity="0.5"/></g>
<g class="drift" fill="#e8875a" opacity="0.22"><rect x="900" y="120" width="420" height="6" rx="3"/><rect x="1020" y="170" width="300" height="5" rx="2.5"/><rect x="40" y="210" width="340" height="5" rx="2.5"/></g>
<svg width="100%" height="100%" viewBox="0 0 400 400" preserveAspectRatio="xMaxYMin meet">
<g class="sink" opacity="0.9"><circle cx="290" cy="110" r="62" fill="url(#sun)" mask="url(#bands)"/></g>
<path d="M150 200L210 160L250 182L300 140L360 176L400 160V230H150Z" fill="#160d1d" opacity="0.85"/>
</svg>
</svg>`

export const SCENES: Record<ThemeSlug, { svg: string; alt: string }> = {
  turuncu: { svg: TURUNCU, alt: 'Köşelerde yavaşça süzülen sıcak turuncu ışık lekeleri' },
  gece: { svg: GECE, alt: 'Hilal ay, yavaşça parlayan yıldızlar ve süzülen bulutlar' },
  orman: { svg: ORMAN, alt: 'Kenarlarda çam ağaçları, sis ve yavaşça yanıp sönen ateş böcekleri' },
  gunbatimi: { svg: GUNBATIMI, alt: 'Mor gökyüzünde batan çizgili güneş ve tepeler' },
}
