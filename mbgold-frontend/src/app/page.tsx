import Link from 'next/link';
import { Card } from '@/components/ui/Card';

const promoItems = [
  { id: 'p1', title: 'Prolećna akcija -20%', desc: 'Popust na selektovane prstenove.', cta: 'Pogledaj ponudu' },
  { id: 'p2', title: 'Besplatna dostava', desc: 'Za sve porudžbine preko 30.000 RSD.', cta: 'Saznaj više' },
  { id: 'p3', title: 'Nove kolekcije', desc: 'Unikatni komadi - limitirana serija.', cta: 'Noviteti' }
];

const bestSellingMock = [
  { id: 'b1', name: 'Prsten Elegance', price: '12.500 RSD', img: 'https://via.placeholder.com/400x300?text=Prsten' },
  { id: 'b2', name: 'Ogrlica Classic', price: '22.000 RSD', img: 'https://via.placeholder.com/400x300?text=Ogrlica' },
  { id: 'b3', name: 'Narukvica Shine', price: '9.900 RSD', img: 'https://via.placeholder.com/400x300?text=Narukvica' }
];

const newsMock = [
  { id: 'n1', title: 'MB-Gold otvara novu radnju', date: '04.05.2026' },
  { id: 'n2', title: 'Saveti za negu nakita', date: '28.04.2026' },
  { id: 'n3', title: 'Trendovi za sezonu', date: '18.04.2026' }
];

const priceMock = { gold: { price: '8.450 RSD/g' }, silver: { price: '105 RSD/g' } };

export default function HomePage() {
  return (
    <main className="mx-auto max-w-7xl px-6 py-12 lg:px-10 lg:py-16 space-y-16">
      <section className="grid gap-10 lg:grid-cols-[1.2fr_0.8fr] lg:items-center">
        <div className="max-w-3xl">
          <p className="mb-4 inline-flex rounded-full bg-white/70 px-4 py-2 text-xs font-semibold uppercase tracking-[0.32em] text-ink-600 ring-1 ring-white/80">
            MB-Gold experience
          </p>
          <h1 className="text-5xl font-black tracking-tight text-ink-900 sm:text-6xl lg:text-7xl">
            Katalog nakita sa brutalno čistom luksuznom stilu.
          </h1>
          <p className="mt-6 max-w-2xl text-lg leading-8 text-ink-700">
            Pregledaj kolekciju, dodaj proizvode u korpu i testiraj AI try-on flow preko backend upload-a i cloud storage-a.
          </p>
          <div className="mt-8 flex flex-wrap gap-4">
            <Link
              href="/catalog"
              className="inline-flex items-center justify-center rounded-full bg-ink-900 px-5 py-3 text-sm font-semibold text-white shadow-luxe transition hover:-translate-y-0.5 hover:bg-ink-800"
            >
              Otvori katalog
            </Link>
            <Link
              href="/ai-try-on"
              className="inline-flex items-center justify-center rounded-full bg-white/80 px-5 py-3 text-sm font-semibold text-ink-900 ring-1 ring-ink-200 transition hover:bg-white"
            >
              Isprobaj AI try-on
            </Link>
          </div>
        </div>

        <Card className="relative overflow-hidden bg-ink-900 text-white">
          <div className="absolute inset-0 bg-[radial-gradient(circle_at_top_right,rgba(248,190,28,0.28),transparent_40%),radial-gradient(circle_at_bottom_left,rgba(255,255,255,0.06),transparent_35%)]" />
          <div className="relative p-6">
            <div className="rounded-2xl border border-white/10 bg-white/5 p-4">
              <div className="h-32 w-full rounded-lg bg-center bg-cover" style={{ backgroundImage: "url('https://via.placeholder.com/600x200?text=MB-Gold+Reklama')" }} />
              <p className="mt-4 text-xs uppercase tracking-[0.35em] text-gold-300">AI Try-On</p>
              <h4 className="mt-2 text-lg font-semibold">Isprobajte izgled pre kupovine</h4>
              <p className="mt-2 text-sm text-white/80">Upload-ujte svoju fotografiju i pozicionirajte nakit, naš AI će prikazati realističan preview pre nego što kupite.</p>

              <ol className="mt-4 list-decimal list-inside text-sm text-white/80 space-y-2">
                <li>Upload-ujte fotografiju lica (za ogrlice/ogrlice) ili zgloba (za narukvice/prstenje).</li>
                <li>Izaberite proizvod iz kataloga i podesite poziciju.</li>
                <li>AI primenjuje model i generiše preview u realnom vremenu.</li>
                <li>Sačuvajte screenshot, podelite ili dodajte proizvod u korpu.</li>
              </ol>

              <div className="mt-4">
                <Link href="/ai-try-on" className="inline-flex items-center justify-center rounded-full bg-gold-300 px-4 py-2 text-sm font-semibold text-ink-900">Probaj sada</Link>
              </div>
            </div>
          </div>
        </Card>
      </section>

      <section>
        <h2 className="text-2xl font-bold text-ink-900">Promocije</h2>
        <div className="mt-6 grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
          {promoItems.map((p) => (
            <Card key={p.id} className="p-6">
              <h3 className="text-lg font-semibold">{p.title}</h3>
              <p className="mt-2 text-sm text-ink-700">{p.desc}</p>
              <div className="mt-4">
                <button className="rounded-full bg-gold-300 px-4 py-2 text-sm font-semibold text-ink-900">{p.cta}</button>
              </div>
            </Card>
          ))}
        </div>
      </section>

      <section className="grid gap-10 lg:grid-cols-3 lg:items-start">
        <div className="lg:col-span-2">
          <h2 className="text-2xl font-bold text-ink-900">Najprodavaniji artikli</h2>
          <div className="mt-6 grid grid-cols-1 gap-6 sm:grid-cols-2 lg:grid-cols-3">
            {bestSellingMock.map((b) => (
              <Card key={b.id} className="overflow-hidden">
                <img src={b.img} alt={b.name} className="h-44 w-full object-cover" />
                <div className="p-4">
                  <h3 className="font-semibold">{b.name}</h3>
                  <div className="mt-2 text-sm text-ink-600">{b.price}</div>
                </div>
              </Card>
            ))}
          </div>
        </div>

        <aside>
          <h3 className="text-xl font-semibold">Vesti i cene</h3>
          <div className="mt-4 space-y-4">
            <Card className="p-4">
              <div className="flex items-center justify-between">
                <div>
                  <div className="text-sm font-semibold">Zlato</div>
                  <div className="text-lg font-bold text-gold-300">{priceMock.gold.price}</div>
                </div>
                <div className="text-sm text-ink-500">+0.5% dnevno</div>
              </div>
            </Card>

            <Card className="p-4">
              <div className="flex items-center justify-between">
                <div>
                  <div className="text-sm font-semibold">Srebro</div>
                  <div className="text-lg font-bold text-ink-900">{priceMock.silver.price}</div>
                </div>
                <div className="text-sm text-ink-500">-0.2% dnevno</div>
              </div>
            </Card>

            <Card className="p-4">
              <h4 className="font-semibold">Najnovije vesti</h4>
              <ul className="mt-3 space-y-2 text-sm text-ink-700">
                {newsMock.map((n) => (
                  <li key={n.id} className="flex items-center justify-between">
                    <span>{n.title}</span>
                    <small className="text-ink-500">{n.date}</small>
                  </li>
                ))}
              </ul>
            </Card>
          </div>
        </aside>
      </section>
    </main>
  );
}
