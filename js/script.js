const apibaseurl = "http://localhost:5281/api";

const mensagemP = document.getElementById("mensagem");

// --- Liga Elements ---
const btnListarLigas = document.getElementById("btnListarLigas");
const listaLigasDiv = document.getElementById("listaLigas");
const ligaForm = document.getElementById("ligaForm");
const ligaIdInput = document.getElementById("ligaId");
const nomeLigaInput = document.getElementById("nomeLiga");

// --- Time Elements ---
const btnListarTimes = document.getElementById("btnListarTimes");
const listaTimesDiv = document.getElementById("listaTimes");
const timeForm = document.getElementById("timeForm");
const timeIdInput = document.getElementById("timeId");
const nomeTimeInput = document.getElementById("nomeTime");
const ligaSelect = document.getElementById("ligaSelect");

// --- Helper para fetch ---
async function fetchJson(url, options) {
  const res = await fetch(url, options);
  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || "Erro de requisição");
  }
  try {
    return await res.json();
  } catch {
    return null;
  }
}

// --- Mensagens ---
function mostrarMensagem(texto, tipo = "success") {
  mensagemP.textContent = texto;
  mensagemP.className = `mensagem ${tipo}`;
}

// --- Liga ---
async function listarLigas() {
  try {
    const ligas = await fetchJson(`${apibaseurl}/liga`);
    listaLigasDiv.innerHTML = "";

    ligas.forEach(liga => {
      const div = document.createElement("div");
      div.classList.add("list-item");
      div.innerHTML = `<span>ID: ${liga.id} | Nome: ${liga.nome}</span>`;

      const btnEditar = document.createElement("button");
      btnEditar.textContent = "Editar";
      btnEditar.onclick = () => carregarLigaPorId(liga.id);

      const btnDeletar = document.createElement("button");
      btnDeletar.textContent = "Deletar";
      btnDeletar.onclick = () => deletarLiga(liga.id);

      div.append(btnEditar, btnDeletar);
      listaLigasDiv.appendChild(div);
    });

    carregarLigasSelect();
  } catch (err) {
    mostrarMensagem(err.message, "error");
  }
}

async function carregarLigaPorId(id) {
  try {
    const liga = await fetchJson(`${apibaseurl}/liga/${id}`);
    ligaIdInput.value = liga.id;
    nomeLigaInput.value = liga.nome;
    mostrarMensagem(`Editando Liga ID ${liga.id}`);
  } catch (err) {
    mostrarMensagem(err.message, "error");
  }
}

ligaForm.addEventListener("submit", async e => {
  e.preventDefault();

  const id = ligaIdInput.value;
  const nome = nomeLigaInput.value.trim();
  if (!nome) return mostrarMensagem("Informe o nome da liga", "error");

  const method = id ? "PUT" : "POST";
  const url = id ? `${apibaseurl}/liga/${id}` : `${apibaseurl}/liga`;

  try {
    await fetchJson(url, {
      method,
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ id: Number(id) || 0, nome })
    });
    mostrarMensagem(`Liga ${id ? "atualizada" : "criada"} com sucesso!`);
    ligaForm.reset();
    ligaIdInput.value = "";
    listarLigas();
  } catch (err) {
    mostrarMensagem("Erro: " + err.message, "error");
  }
});

async function deletarLiga(id) {
  if (!confirm("Tem certeza que quer deletar essa liga?")) return;
  try {
    await fetchJson(`${apibaseurl}/liga/${id}`, { method: "DELETE" });
    mostrarMensagem("Liga deletada com sucesso");
    listarLigas();
  } catch (err) {
    mostrarMensagem(err.message, "error");
  }
}

// --- Time ---
async function listarTimes() {
  try {
    const times = await fetchJson(`${apibaseurl}/time`);
    listaTimesDiv.innerHTML = "";

    times.forEach(time => {
      const div = document.createElement("div");
      div.classList.add("list-item");
      div.innerHTML = `<span>ID: ${time.id} | Nome: ${time.nome} | Liga: ${time.ligaNome || "N/A"}</span>`;

      const btnEditar = document.createElement("button");
      btnEditar.textContent = "Editar";
      btnEditar.onclick = () => carregarTimePorId(time.id);

      const btnDeletar = document.createElement("button");
      btnDeletar.textContent = "Deletar";
      btnDeletar.onclick = () => deletarTime(time.id);

      div.append(btnEditar, btnDeletar);
      listaTimesDiv.appendChild(div);
    });
  } catch (err) {
    mostrarMensagem(err.message, "error");
  }
}

async function carregarTimePorId(id) {
  try {
    const time = await fetchJson(`${apibaseurl}/time/${id}`);
    timeIdInput.value = time.id;
    nomeTimeInput.value = time.nome;
    ligaSelect.value = time.ligaId || "";
    mostrarMensagem(`Editando Time ID ${time.id}`);
  } catch (err) {
    mostrarMensagem(err.message, "error");
  }
}

timeForm.addEventListener("submit", async e => {
  e.preventDefault();

  const id = timeIdInput.value;
  const nome = nomeTimeInput.value.trim();
  const ligaId = Number(ligaSelect.value);
  if (!nome || !ligaId) return mostrarMensagem("Informe nome e selecione liga", "error");

  const method = id ? "PUT" : "POST";
  const url = id ? `${apibaseurl}/time/${id}` : `${apibaseurl}/time`;

  try {
    await fetchJson(url, {
      method,
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ id: Number(id) || 0, nome, ligaId })
    });
    mostrarMensagem(`Time ${id ? "atualizado" : "criado"} com sucesso!`);
    timeForm.reset();
    timeIdInput.value = "";
    listarTimes();
  } catch (err) {
    mostrarMensagem("Erro: " + err.message, "error");
  }
});

async function deletarTime(id) {
  if (!confirm("Tem certeza que quer deletar esse time?")) return;
  try {
    await fetchJson(`${apibaseurl}/time/${id}`, { method: "DELETE" });
    mostrarMensagem("Time deletado com sucesso");
    listarTimes();
  } catch (err) {
    mostrarMensagem(err.message, "error");
  }
}

// --- Carregar Ligas no select ---
async function carregarLigasSelect() {
  try {
    const ligas = await fetchJson(`${apibaseurl}/liga`);
    ligaSelect.innerHTML = '<option value="">Selecione uma Liga</option>';
    ligas.forEach(liga => {
      const option = document.createElement("option");
      option.value = liga.id;
      option.textContent = liga.nome;
      ligaSelect.appendChild(option);
    });
  } catch {
    mostrarMensagem("Erro ao carregar ligas", "error");
  }
}

// --- Inicialização ---
btnListarLigas.addEventListener("click", listarLigas);
btnListarTimes.addEventListener("click", listarTimes);

window.addEventListener("DOMContentLoaded", () => {
  listarLigas();
  listarTimes();
  carregarLigasSelect();
});
