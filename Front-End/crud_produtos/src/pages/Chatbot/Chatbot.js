import React, { useState, useRef, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import './Chatbot.css';

const API_URL = 'http://localhost:4567';

// ---------------------------------------------------------------------------
// Detecção de intenção (intent detection) por palavras-chave
// ---------------------------------------------------------------------------
function detectarIntencao(texto) {
  const t = texto.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '');

  const saudacoes = ['oi', 'ola', 'bom dia', 'boa tarde', 'boa noite', 'hey', 'hi', 'hello', 'tudo bem', 'e ai', 'iae'];
  if (saudacoes.some(p => t.includes(p))) return 'saudacao';

  const despedidas = ['tchau', 'ate logo', 'ate mais', 'ate breve', 'adeus', 'obrigado', 'obrigada', 'valeu', 'flw', 'bye'];
  if (despedidas.some(p => t.includes(p))) return 'despedida';

  const padroesAssunto = ['assunto', 'categoria', 'genero', 'tema', 'sobre', 'area', 'tipo'];
  if (padroesAssunto.some(p => t.includes(p))) return 'buscar_assunto';

  const padroesAutor = ['autor', 'escritor', 'escrito por', 'de autoria'];
  if (padroesAutor.some(p => t.includes(p))) return 'buscar_autor';

  const padresTitulo = ['titulo', 'livro', 'nome do livro', 'buscar', 'procurar', 'tem o', 'quero', 'existe'];
  if (padresTitulo.some(p => t.includes(p))) return 'buscar_titulo';

  return 'desconhecido';
}

// Extrai a entidade (o valor que o usuário quer buscar) da mensagem
function extrairEntidade(texto, intencao) {
  const t = texto.toLowerCase().normalize('NFD').replace(/[\u0300-\u036f]/g, '');

  const remover = {
    buscar_titulo: ['buscar livro por titulo', 'buscar por titulo', 'procurar livro', 'tem o livro', 'quero o livro', 'buscar', 'livro', 'titulo', 'o livro'],
    buscar_assunto: ['buscar livro por assunto', 'buscar por assunto', 'livros sobre', 'livros de', 'livros do assunto', 'assunto', 'categoria', 'genero', 'tema', 'sobre', 'area'],
    buscar_autor:   ['buscar livro por autor', 'buscar por autor', 'livros do autor', 'livros de', 'escritor', 'autor'],
  };

  let resultado = t;
  const padroes = remover[intencao] || [];
  for (const p of padroes) {
    resultado = resultado.replace(new RegExp(p, 'gi'), '');
  }
  return resultado.replace(/[?!.,]/g, '').trim();
}

// ---------------------------------------------------------------------------
// Chamadas à API
// ---------------------------------------------------------------------------
async function buscarPorTitulo(titulo) {
  const res = await fetch(`${API_URL}/produtos/buscar?nome=${encodeURIComponent(titulo)}`);
  if (!res.ok) throw new Error('Erro na busca');
  return res.json();
}

async function buscarPorAssunto(assunto) {
  const res = await fetch(`${API_URL}/produtos/buscar?assunto=${encodeURIComponent(assunto)}`);
  if (!res.ok) throw new Error('Erro na busca');
  return res.json();
}

// ---------------------------------------------------------------------------
// Formatar lista de livros para exibir no chat
// ---------------------------------------------------------------------------
function formatarResultados(livros) {
  if (!livros || livros.length === 0) return 'Nenhum livro encontrado com esse critério.';
  return livros.map((l, i) =>
    `${i + 1}. **${l.nome}**${l.categoria ? ` — Assunto: ${l.categoria.nome}` : ''}`
  ).join('\n');
}

// ---------------------------------------------------------------------------
// Componente principal
// ---------------------------------------------------------------------------
export default function Chatbot() {
  const navigate = useNavigate();
  const [mensagens, setMensagens] = useState([
    { de: 'bot', texto: 'Olá! Sou o assistente da Biblioteca. Posso ajudar você a buscar livros por título ou por assunto. Como posso ajudar?' }
  ]);
  const [input, setInput] = useState('');
  const [carregando, setCarregando] = useState(false);
  const fimRef = useRef(null);

  useEffect(() => {
    fimRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [mensagens]);

  async function processarMensagem(texto) {
    const intencao = detectarIntencao(texto);
    const entidade = extrairEntidade(texto, intencao);

    switch (intencao) {
      case 'saudacao':
        return 'Olá! Como posso ajudá-lo hoje? Posso buscar livros por **título** ou por **assunto**.';

      case 'despedida':
        return 'Até logo! Espero ter ajudado. Volte sempre à Biblioteca!';

      case 'buscar_titulo': {
        if (!entidade) return 'Por favor, informe o título do livro que deseja buscar. Exemplo: *buscar livro Dom Casmurro*';
        setCarregando(true);
        try {
          const livros = await buscarPorTitulo(entidade);
          return `Resultados para o título **"${entidade}"**:\n${formatarResultados(livros)}`;
        } catch {
          return 'Erro ao consultar o sistema. Verifique se o servidor está ativo.';
        } finally {
          setCarregando(false);
        }
      }

      case 'buscar_assunto': {
        if (!entidade) return 'Por favor, informe o assunto que deseja buscar. Exemplo: *livros sobre ficção científica*';
        setCarregando(true);
        try {
          const livros = await buscarPorAssunto(entidade);
          return `Resultados para o assunto **"${entidade}"**:\n${formatarResultados(livros)}`;
        } catch {
          return 'Erro ao consultar o sistema. Verifique se o servidor está ativo.';
        } finally {
          setCarregando(false);
        }
      }

      case 'buscar_autor':
        return 'A busca por autor ainda não está disponível neste sistema. Tente buscar por título ou assunto!';

      default:
        return 'Não entendi sua solicitação. Você pode:\n• Buscar por **título**: *"buscar livro Dom Casmurro"*\n• Buscar por **assunto**: *"livros sobre romance"*\n• Ou digitar **tchau** para encerrar.';
    }
  }

  async function enviar(e) {
    e.preventDefault();
    const texto = input.trim();
    if (!texto) return;

    setMensagens(prev => [...prev, { de: 'usuario', texto }]);
    setInput('');

    const resposta = await processarMensagem(texto);
    setMensagens(prev => [...prev, { de: 'bot', texto: resposta }]);
  }

  // Renderiza texto com negrito (**texto**) e quebras de linha
  function renderTexto(texto) {
    return texto.split('\n').map((linha, i) => {
      const partes = linha.split(/\*\*(.*?)\*\*/g);
      return (
        <span key={i}>
          {partes.map((parte, j) => j % 2 === 1 ? <strong key={j}>{parte}</strong> : parte)}
          <br />
        </span>
      );
    });
  }

  return (
    <div className="chatbot-page">
      <div className="chatbot-header">
        <button className="btn-voltar" onClick={() => navigate('/')}>← Voltar</button>
        <h2>Chatbot da Biblioteca</h2>
        <span className="status-badge">Online</span>
      </div>

      <div className="chatbot-intencoes">
        <span>Intenções disponíveis:</span>
        <button onClick={() => setInput('oi')}>Saudação</button>
        <button onClick={() => setInput('buscar livro ')}>Busca por Título</button>
        <button onClick={() => setInput('livros sobre ')}>Busca por Assunto</button>
        <button onClick={() => setInput('tchau')}>Despedida</button>
      </div>

      <div className="chat-area">
        {mensagens.map((msg, i) => (
          <div key={i} className={`mensagem ${msg.de}`}>
            <div className="balao">{renderTexto(msg.texto)}</div>
          </div>
        ))}
        {carregando && (
          <div className="mensagem bot">
            <div className="balao digitando"><span /><span /><span /></div>
          </div>
        )}
        <div ref={fimRef} />
      </div>

      <form className="chat-input" onSubmit={enviar}>
        <input
          type="text"
          value={input}
          onChange={e => setInput(e.target.value)}
          placeholder="Digite sua mensagem... Ex: livros sobre romance"
          disabled={carregando}
          autoFocus
        />
        <button type="submit" disabled={carregando || !input.trim()}>Enviar</button>
      </form>
    </div>
  );
}
