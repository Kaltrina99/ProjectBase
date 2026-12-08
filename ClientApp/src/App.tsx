import ProductModule from './modules/Product/Product';
import { swaggerUrl } from './api';
import './styles';

function App() {
  return (
    <div className="app-shell">
      <header className="hero">
        <div>
          <p className="eyebrow">Sample App</p>
          <h1>Product Manager</h1>
          <p className="hero-copy">Create, update, and delete inventory items with a modern React frontend backed by your ASP.NET Core API.</p>
        </div>
        <div className="hero-badge">
          API service
          <a className="mini" href={swaggerUrl} target="_blank" rel="noopener noreferrer">
            Open API (Swagger)
          </a>
        </div>
      </header>

      <main>
        <ProductModule />
      </main>
    </div>
  );
}

export default App;
