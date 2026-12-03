import { useState } from 'react'
import './App.css'

export default function App() {
  const [dem, setDem] = useState(0)

  return (
    <main>
      <h1>Website React của Võ Gia Kiệt</h1>
      <p>Thực hành triển khai tự động — Bài 3.</p>

      <button onClick={() => setDem(giaTri => giaTri + 1)}>
        Bạn đã bấm {dem} lần
      </button>
    </main>
  )
}