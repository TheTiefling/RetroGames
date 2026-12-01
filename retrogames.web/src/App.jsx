import { Routes, Route } from 'react-router-dom'
import Layout from './components/Layout'
import RotaProtegida from './components/RotaProtegida'
import Catalogo from './pages/Catalogo/Catalogo'
import DetalheJogo from './pages/Catalogo/DetalheJogo'
import Login from './pages/Autenticacao/Login'
import Cadastro from './pages/Autenticacao/Cadastro'
import Carrinho from './pages/Compras/Carrinho'
import MeusPedidos from './pages/Compras/MeusPedidos'
import ListaDesejos from './pages/ListaDesejos/ListaDesejos'
import NaoEncontrada from './pages/NaoEncontrada'

function App() {
  return <Routes><Route element={<Layout />}>
    <Route path="/" element={<Catalogo />} />
    <Route path="/lista-desejos" element={<ListaDesejos />} />
    <Route path="/jogos/:id" element={<DetalheJogo />} />
    <Route path="/login" element={<Login />} />
    <Route path="/cadastro" element={<Cadastro />} />
    <Route element={<RotaProtegida />}>
      <Route path="/carrinho" element={<Carrinho />} />
      <Route path="/meus-pedidos" element={<MeusPedidos />} />
    </Route>
    <Route path="*" element={<NaoEncontrada />} />
  </Route></Routes>
}

export default App