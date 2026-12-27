export default function Footer() {
  return (
    <footer id="about" className="bg-slate-950 text-slate-300">
      <div className="mx-auto flex max-w-7xl flex-col gap-2 px-6 py-6 text-sm sm:flex-row sm:items-center sm:justify-between">
        <p>&copy; {new Date().getFullYear()} SloganSAP. All rights reserved.</p>
        <p>Product Management Application</p>
      </div>
    </footer>
  )
}
