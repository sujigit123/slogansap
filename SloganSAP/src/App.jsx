import {prodItems} from './services/productData.js'
import Product from './components/Product'
import Header from './components/Header'
import Footer from './components/Footer'
function Samples(props)
{
  return(
    <div className="flex flex-wrap gap-4">
      My name is Sample propsq  $ {props.nam}
      </div>
  ); 
}

function User({name,age,city}) {
    return (
        <div>
            <h1>{name}</h1>
            <p>Age: {age}</p>
            <p>City: {city}</p>
        </div>
    );
}

function App() {
  return (
    <div className="flex min-h-screen flex-col bg-slate-100">
      <Header />

      <Samples nam="John Doe" />

      <main
        id="products"
        className="flex flex-1 flex-wrap items-start justify-start gap-8 p-6"
      >
        {prodItems.map((pi)=>(
          <Product key={pi.name} {...pi}  />))
        }       
      </main>

      <Footer />
    </div>
  )
}

export default App
