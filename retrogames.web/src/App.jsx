import { Navigate, Route, Routes } from 'react-router-dom'
import Layout from './components/Layout'
import RotaProtegida from './components/RotaProtegida'
import Catalogo from './pages/Catalogo/Catalogo'
import DetalheJogo from './pages/Catalogo/DetalheJogo'
import Login from './pages/Autenticacao/Login'
import Cadastro from './pages/Autenticacao/Cadastro'
import Carrinho from './pages/Compras/Carrinho'
import MeusPedidos from './pages/Compras/MeusPedidos'
import DetalhePedido from './pages/Compras/DetalhePedido'
import ListaDesejos from './pages/ListaDesejos/ListaDesejos'
import NaoEncontrada from './pages/NaoEncontrada'
import Jogos from './pages/Administracao/Jogos'
import FormularioJogo from './pages/Administracao/FormularioJogo'
import Plataforma from './pages/Auxiliares/Plataforma'
import Generos from './pages/Administracao/Generos'
import PedidosAdmin from './pages/Administracao/Pedidos'

export default function App() {
  return <Routes><Route element={<Layout />}>
    <Route path="/" element={<Catalogo />} />
    <Route path="/lista-desejos" element={<ListaDesejos />} />
    <Route path="/jogos/:id" element={<DetalheJogo />} />
    <Route path="/login" element={<Login />} />
    <Route path="/cadastro" element={<Cadastro />} />
    <Route element={<RotaProtegida />}>
      <Route path="/carrinho" element={<Carrinho />} />
      <Route path="/meus-pedidos" element={<MeusPedidos />} />
      <Route path="/meus-pedidos/:id" element={<DetalhePedido />} />
    </Route>
    <Route element={<RotaProtegida somenteAdministrador />}>
      <Route path="/admin" element={<Navigate to="/admin/jogos" replace />} />
      <Route path="/admin/jogos" element={<Jogos />} />
      <Route path="/admin/jogos/novo" element={<FormularioJogo />} />
      <Route path="/admin/jogos/:id/editar" element={<FormularioJogo />} />
      <Route path="/admin/plataformas" element={<Plataforma />} />
      <Route path="/admin/pedidos" element={<PedidosAdmin />} />
      <Route path="/admin/generos" element={<Generos />} />
    </Route>
    <Route path="*" element={<NaoEncontrada />} />
  </Route></Routes>
}
