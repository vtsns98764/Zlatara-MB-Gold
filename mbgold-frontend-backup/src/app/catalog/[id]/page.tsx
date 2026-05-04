type CatalogItemPageProps = {
  params: { id: string };
};

export default function CatalogItemPage({ params }: CatalogItemPageProps) {
  const { id } = params;

  return (
    <main className="mx-auto max-w-7xl px-6 py-12 lg:px-10">
      <h1 className="text-4xl font-black text-ink-900">Proizvod {id}</h1>
      <p className="mt-4 text-ink-700">Ovde će ići detalj proizvoda.</p>
    </main>
  );
}
