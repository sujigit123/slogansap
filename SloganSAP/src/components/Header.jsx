import React from "react";
import { useState } from "react";
export default function Header() {
  const [menuName, setMenuName] = useState("Select Menu");
    function handleClick(text) 
    {
      alert(text + " section clicked!");
      setMenuName(text);
    }
      
  return (
    <header className="bg-slate-950 text-white shadow-lg">
      <div className="mx-auto flex max-w-7xl items-center justify-between px-6 py-4">
        <a href="/" className="text-xl font-bold tracking-wide">
          SloganSAP - Product Management Application
        </a>
        <nav aria-label="Main navigation">
          <ul className="flex items-center gap-6 text-sm font-medium">
            <li>
              <a href="#products" className="transition-colors hover:text-indigo-300" 
              onClick={() => handleClick("Products")}>
                Products
              </a>
            </li>
            <li>
              <a href="#about" className="transition-colors hover:text-indigo-300" onClick={() => handleClick("About")}>
                About
              </a>
            </li>
            <li>
              &emsp;&emsp;&emsp;<label>{menuName}</label>
            </li>
          </ul>
        </nav>
      </div>
    </header>
  )
}
