import { useState } from 'react'
import './App.css'

export default function App() {
  const [dem, setDem] = useState(0)

  return (
    <main>
      <h1>Website React của Võ Gia Kiệt</h1>
      <p>Phiên bản 2: React tự động cập nhật từ GitHub!</p>

      <button onClick={() => setDem(giaTri => giaTri + 1)}>
        Bạn đã bấm {dem} lần
      </button>
    </main>
  )
}