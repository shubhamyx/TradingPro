import { useState, useEffect } from 'react'
function App() {
    const [status, setStatus] = useState<string>('checking....')

    useEffect(() => {
        fetch('/health')
            .then(res => res.text())
            .then(text => setStatus(text))
            .catch(() => setStatus('Api unreachable'))
    }, [])

    return (
        <main style = {{ padding: 24, fontFamily: 'sans-serif' }} >
          <h1>TradinPro</h1>
          <p>API status:{ status}</p>
    </main>
  )
}

export default App
