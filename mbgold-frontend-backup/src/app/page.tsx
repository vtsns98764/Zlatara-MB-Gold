import Link from 'next/link';
import { Card } from '@/components/ui/Card';

export default function HomePage() {
  return (
    <main className="mx-auto max-w-7xl px-6 py-12 lg:px-10 lg:py-16">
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
          <div className="relative space-y-4">
            <p className="text-xs uppercase tracking-[0.35em] text-gold-300">Glavni tok</p>
            <div className="grid gap-4 text-sm text-white/80">
              <div className="rounded-2xl border border-white/10 bg-white/5 p-4">1. Upload slike preko sajta</div>
              <div className="rounded-2xl border border-white/10 bg-white/5 p-4">2. Backend šalje na Cloudinary</div>
              <div className="rounded-2xl border border-white/10 bg-white/5 p-4">3. Replicate FLUX radi try-on</div>
            </div>
          </div>
        </Card>
      </section>
    </main>
  );
}
