import React from 'react'
import ReactDOM from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom'
import 'bootstrap/dist/css/bootstrap.min.css'
import 'bootstrap/dist/js/bootstrap.bundle.min.js'
import './index.css'
import App from './App.jsx'
import { ListaDesejosProvider } from './contexts/ListaDesejosContext'
import { AutenticacaoProvider } from './contexts/AutenticacaoContext'
import { CarrinhoProvider } from './contexts/CarrinhoContext'

ReactDOM.createRoot(document.getElementById('root')).render(
  <React.StrictMode><BrowserRouter><AutenticacaoProvider><CarrinhoProvider><ListaDesejosProvider><App /></ListaDesejosProvider></CarrinhoProvider></AutenticacaoProvider></BrowserRouter></React.StrictMode>
)