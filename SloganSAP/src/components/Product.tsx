interface ProductProps  {
  name: string
  category: string
  price: string
  image: string
}



export default function Product(props: ProductProps) {
  return (    
    <article
      className="w-full max-w-sm overflow-hidden rounded-3xl bg-white shadow-xl ring-1 ring-slate-200"
      style={{ zoom: 0.7 }}
    >
      <div className="aspect-square overflow-hidden bg-white">
        <img
          className="h-full w-full object-contain"
          src={props.image}
          alt={props.name}
        />
      </div>

      <div className="p-6">
        <p className="mb-2 text-sm font-semibold uppercase tracking-wider text-indigo-600">
          {props.category}
        </p>
        <h2 className="text-2xl font-bold text-slate-900">{props.name}</h2>
        <div className="mt-6 flex items-end justify-between gap-4">
          <p className="text-3xl font-bold text-slate-950">{props.price}</p>
          <button
            type="button"
            className="cursor-pointer rounded-xl bg-indigo-600 px-4 py-2 text-sm font-semibold text-white transition-colors hover:bg-indigo-700"
          >
            Add to cart
          </button>
        </div>
      </div>
    </article>
    
  )
}
