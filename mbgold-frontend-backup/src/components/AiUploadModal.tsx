import { Button } from '@/components/ui/Button';
import { Input } from '@/components/ui/Input';

export function AiUploadModal() {
  return (
    <div className="space-y-4 rounded-3xl border border-white/70 bg-white/85 p-6 shadow-luxe backdrop-blur">
      <div>
        <h2 className="text-2xl font-black text-ink-900">AI try-on upload</h2>
        <p className="mt-2 text-sm text-ink-600">Pošalji sliku korisnika i sliku nakita kroz svoj backend.</p>
      </div>
      <div className="grid gap-3">
        <Input type="file" />
        <Input placeholder="URL slike nakita ili izabrani proizvod" />
      </div>
      <Button>Generiši preview</Button>
    </div>
  );
}
