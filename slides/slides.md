---
theme: default
title: "Antes que o usuário avise: o que a telemetria conta sobre a sua aplicação"
colorSchema: auto
transition: slide-left
routerMode: hash   # GitHub Pages has no SPA fallback: /slides/12 would 404, /slides/#/12 works
fonts:
  sans: Inter
  mono: JetBrains Mono
  weights: '400,600,800'
drawings:
  persist: false
layout: default
class: title-slide
---

<div
  class="flex flex-col gap-[0.8rem]"
  v-motion
  :initial="{ y: 30, opacity: 0 }"
  :enter="{ y: 0, opacity: 1, transition: { delay: 150 } }"
>
<h1>Antes que o usuário <span class="accent">avise</span></h1>
<p class="lead big">O que a telemetria conta sobre a sua aplicação</p>
</div>

<p class="byline">Rodrigo Nascimento</p>

<!--
**Antes que o usuário avise. O que a telemetria conta sobre a sua aplicação.**

Vou começar com uma história.
-->

---

# Quinta-feira, uma mensagem

<p class="lead big">"Renovar meu empréstimo <em>demora uma eternidade</em>."</p>

<div class="cols mt-8">
<div v-click class="card">

### Na nossa máquina

Renovou em 0,2 segundo

</div>
<div v-click class="card">

### Em produção

Nada caiu, nenhum erro

</div>
</div>

<!--
**Quinta-feira, uma mensagem.**

É o sistema de uma biblioteca pública. Quem pega livros emprestados pode renovar pelo app.

**"Renovar meu empréstimo demora uma eternidade."**

A gente faz o que todo mundo faz: abre o app e renova um empréstimo.

[click] **Na nossa máquina: renovou em 0,2 segundo.**

Então a gente procura a falha.

[click] **Em produção: nada caiu, nenhum erro.**

Todas as renovações funcionaram.
-->

---

# Três perguntas sem resposta

<div class="grid grid-cols-3 gap-5 mt-8">
<div v-click class="card">

### 1

<p class="lead big">Está mesmo acontecendo? Desde quando?</p>

</div>
<div v-click class="card">

### 2

<p class="lead big">Onde o tempo está indo?</p>

</div>
<div v-click class="card">

### 3

<p class="lead big">Por quê?</p>

</div>
</div>

<!--
**Três perguntas sem resposta.**

[click] **1: está mesmo acontecendo? Desde quando?**

Pode ser todo mundo, ou pode ser uma pessoa com o Wi-Fi ruim.

[click] **2: onde o tempo está indo?**

[click] **3: por quê?**

Essas três perguntas são o mapa de hoje.
-->

---
class: title-slide
---

# Só sabemos porque<br><span class="accent">alguém reclamou</span>.

<p v-click class="lead big">Quantas pessoas não reclamaram?</p>

<!--
**Só sabemos porque alguém reclamou.**

[click] **Quantas pessoas não reclamaram?**

A aplicação estava lá em cada uma dessas renovações. Ela só não contou nada para a gente.
-->

---

# Em produção, não dá para pausar e olhar

<div class="cols">
<div class="card">

### Na nossa máquina

O depurador pausa o código e mostra tudo por dentro

</div>
<div v-click class="card card-accent">

### Em produção

A renovação lenta já acabou

</div>
</div>

<p v-click class="lead big !mt-8">Só sabemos o que a aplicação contou <em>enquanto acontecia</em>.</p>

<!--
**Em produção, não dá para pausar e olhar.**

**Na nossa máquina, o depurador pausa o código e mostra tudo por dentro.**

[click] **Em produção, a renovação lenta já acabou.**

E ninguém vai pausar o sistema com gente usando.

[click] **Só sabemos o que a aplicação contou enquanto acontecia.**
-->

---

# Telemetria: a aplicação conta como está

<p class="lead">No carro, ninguém abre o capô na estrada: o motor avisa o painel.</p>

<div class="grid grid-cols-3 gap-5 mt-6">
<div v-click class="card">

### Métricas

Está mesmo acontecendo?

</div>
<div v-click class="card">

### Traces

Onde?

</div>
<div v-click class="card">

### Logs

Por quê?

</div>
</div>

<p v-click class="lead big !mt-8"><em>Observabilidade</em>: conseguir responder olhando de fora.</p>

<!--
**Telemetria: a aplicação conta como está.**

São dados que ela envia sobre o próprio comportamento.

**No carro, ninguém abre o capô na estrada: o motor avisa o painel.**

Hoje vamos ver três tipos de telemetria, um para cada pergunta.

[click] **Métricas: está mesmo acontecendo?**

[click] **Traces: onde?**

[click] **Logs: por quê?**

[click] **Observabilidade: conseguir responder olhando de fora.**

É outra palavra que aparece muito, e quer dizer isso. Então vamos para a primeira pergunta.
-->

---

# A média esconde o problema

<p class="lead">Quanto tempo leva uma renovação</p>

<div class="chart mt-6">
<svg viewBox="0 0 100 100" preserveAspectRatio="none">
<polyline class="average" points="0,95.6 35,95.6 36,91 100,91" />
</svg>
<svg v-click viewBox="0 0 100 100" preserveAspectRatio="none">
<polyline class="slowest" points="0,93 8,92 16,94 25,92.5 35,93 36,5 48,4 60,6 74,4.5 88,5.5 100,5" />
</svg>
<i data-label="seg" style="position: absolute; left: 12.5%; top: calc(100% + 0.3rem)"></i>
<i data-label="ter" style="position: absolute; left: 37.5%; top: calc(100% + 0.3rem)"></i>
<i data-label="qua" style="position: absolute; left: 62.5%; top: calc(100% + 0.3rem)"></i>
<i data-label="qui" style="position: absolute; left: 87.5%; top: calc(100% + 0.3rem)"></i>
<i data-label="4 s" style="position: absolute; left: -1.6rem; top: 6%"></i>
<i data-label="0 s" style="position: absolute; left: -1.6rem; top: 92%"></i>
<p class="line-name" style="top: 86%">Média:<br>0,4 s</p>
<p v-click="1" class="line-name accent" style="top: -1%">As mais lentas:<br>4,3 s</p>
</div>

<!--
**A média esconde o problema.**

**Quanto tempo leva uma renovação.**

Este gráfico mostra a semana, de segunda a quinta.

**Média: 0,4 s.**

Antes era 0,2. Ninguém olharia duas vezes para essa linha.

[click] **As mais lentas: 4,3 s.**

Agora dá para ver. Na terça, às duas da tarde, alguma coisa mudou.
-->

---

# Métrica: um número medido no tempo

<p class="lead">Quantas renovações? Quanto tempo cada uma leva? Quanta memória em uso?</p>

<div class="cols mt-6">
<div v-click class="card">

### 95 renovações

<p class="lead big">0,2 s</p>

</div>
<div v-click class="card card-accent">

### 5 renovações

<p class="lead big">4,3 s</p>

</div>
</div>

<p v-click class="lead big !mt-8">A média dá 0,4 s. <em>Ninguém esperou 0,4 s.</em></p>

<!--
**Métrica: um número medido no tempo.**

**Quantas renovações? Quanto tempo cada uma leva? Quanta memória em uso?**

E por que a média escondeu o problema?

[click] **95 renovações: 0,2 s.**

[click] **5 renovações: 4,3 s.**

[click] **A média dá 0,4 s. Ninguém esperou 0,4 s.**

Por isso vale olhar também para as renovações mais lentas.
-->

---

# É real, e começou na terça

<div class="cols">
<div class="card">

### Quantas?

<p class="lead big">5 em cada 100 renovações</p>

</div>
<div v-click class="card">

### Desde quando?

<p class="lead big">Terça, às 14h</p>

</div>
</div>

<p v-click class="lead big !mt-8">A mensagem chegou na quinta: <em>dois dias depois</em>.</p>

<!--
**É real, e começou na terça.**

**Quantas? 5 em cada 100 renovações.**

[click] **Desde quando? Terça, às 14h.**

[click] **A mensagem chegou na quinta: dois dias depois.**

Primeira pergunta respondida.
-->

---
class: title-slide
---

# A métrica diz que algo está errado. Não diz <span class="accent">onde</span>.

<p v-click class="lead big">Ela é um total: não mostra <em>uma</em> renovação.</p>

<!--
**A métrica diz que algo está errado. Não diz onde.**

[click] **Ela é um total: não mostra uma renovação.**

Por ser um total, ela é barata de guardar. Mas uma renovação faz várias coisas, e a gente quer saber qual delas está lenta.
-->

---

# Uma renovação lenta, por dentro

<div class="trace mt-8">
<div class="span">
<p>Renovação</p>
<div class="track"><div class="bar"></div></div>
<p class="time">4,3 s</p>
</div>
<div v-click class="span child">
<p>Chamada ao catálogo</p>
<div class="track"><div class="bar" style="--from: 1%; --len: 46.5%"></div></div>
<p class="time">2 s</p>
</div>
<div v-click class="span child">
<p>Chamada ao catálogo</p>
<div class="track"><div class="bar" style="--from: 47.5%; --len: 46.5%"></div></div>
<p class="time">2 s</p>
</div>
<div v-click class="span child">
<p>Chamada ao catálogo</p>
<div class="track"><div class="bar" style="--from: 94%; --len: 4.7%"></div></div>
<p class="time">0,2 s</p>
</div>
</div>

<p v-click class="lead big !mt-8">Esperávamos uma chamada. São <em>três</em>.</p>

<!--
**Uma renovação lenta, por dentro.**

**Renovação: 4,3 s.**

Antes de renovar, a aplicação pergunta ao catálogo se outra pessoa está esperando o livro.

[click] **Chamada ao catálogo: 2 s.**

[click] **Chamada ao catálogo: 2 s.**

[click] **Chamada ao catálogo: 0,2 s.**

[click] **Esperávamos uma chamada. São três.**
-->

---

# Trace: o caminho de uma requisição

<div class="trace">
<div class="span">
<p>Renovação</p>
<div class="track"><div class="bar"></div></div>
<p class="time">4,3 s</p>
</div>
<div class="span child">
<p>Chamada ao catálogo</p>
<div class="track"><div class="bar" style="--from: 1%; --len: 46.5%"></div></div>
<p class="time">2 s</p>
</div>
</div>

<div class="grid grid-cols-3 gap-5 mt-8">
<div v-click class="card">

### Span

Cada barra: uma etapa, com nome, início e duração

</div>
<div v-click class="card">

### Span pai

A etapa dentro da qual a outra aconteceu

</div>
<div v-click class="card card-accent">

### Trace id

O número aleatório que todos os spans do trace têm em comum

</div>
</div>

<!--
**Trace: o caminho de uma requisição.**

É a figura inteira, do começo ao fim.

**Renovação: 4,3 s. Chamada ao catálogo: 2 s.**

[click] **Span. Cada barra: uma etapa, com nome, início e duração.**

[click] **Span pai. A etapa dentro da qual a outra aconteceu.**

Aqui, a renovação é o span pai das chamadas ao catálogo.

[click] **Trace id. O número aleatório que todos os spans do trace têm em comum.**

É assim que as barras se encontram. Mas um sistema tem várias partes. Quem cria esse número?
-->

---

# O primeiro a participar cria o trace id

<div class="flow mt-8">
<div class="card card-accent">

### App

**Cria** o id

</div>
<div v-click class="card">

### API de empréstimos

Recebe o id e **usa**

</div>
<div v-click class="card">

### API do catálogo

Recebe o id e **usa**

</div>
<div v-click class="card">

### Redis e banco

Quem chama registra o span

</div>
</div>

<p v-click class="lead big !mt-8">O id viaja num cabeçalho HTTP: <code>traceparent</code>.</p>

<!--
**O primeiro a participar cria o trace id.**

Participar é ter o código que envia telemetria. O nome disso é ser instrumentado.

**App: cria o id.**

Ele nasce ali, no toque do botão.

[click] **API de empréstimos: recebe o id e usa.**

[click] **API do catálogo: recebe o id e usa.**

[click] **Redis e banco: quem chama registra o span.**

Normalmente eles não criam spans. A API que chama o banco registra essa chamada, com o mesmo id.

[click] **O id viaja num cabeçalho HTTP: `traceparent`.**

É um padrão da web, então funciona entre linguagens e ferramentas diferentes.
-->

---

# Se o app não participa, a API cria

<div class="flow mt-8">
<div class="card">

### App

Não manda id

</div>
<div v-click class="card card-accent">

### API de empréstimos

**Cria** o id

</div>
<div v-click class="card">

### API do catálogo

Recebe o id e **usa**

</div>
<div class="card">

### Redis e banco

Quem chama registra o span

</div>
</div>

<p v-click class="lead big !mt-8">O trace só começa <em>um passo depois</em>.</p>

<!--
**Se o app não participa, a API cria.**

**App: não manda id.**

**Redis e banco: quem chama registra o span.**

Essa parte não muda.

[click] **API de empréstimos: cria o id.**

[click] **API do catálogo: recebe o id e usa.**

[click] **O trace só começa um passo depois.**

E continua útil do mesmo jeito.
-->

---
class: title-slide
---

# Recebeu um id? <span class="accent">Use.</span><br>Não recebeu? <span class="accent">Crie.</span>

<p v-click class="lead big">As bibliotecas de telemetria já fazem isso por nós.</p>

<!--
**Recebeu um id? Use. Não recebeu? Crie.**

Vale para qualquer parte do sistema. Cada uma envia os próprios spans, e o id em comum junta tudo depois.

[click] **As bibliotecas de telemetria já fazem isso por nós.**
-->

---

# O mesmo trace, numa ferramenta de verdade

<img src="/trace.png" class="shot" alt="Trace de uma renovação lenta: três chamadas da API de empréstimos ao catálogo, as duas primeiras marcadas como erro" />

<p v-click class="lead !mt-5">As duas primeiras chamadas falharam. A renovação, <em>não</em>.</p>

<!--
**O mesmo trace, numa ferramenta de verdade.**

Este veio do exemplo que está no repositório. Dá para ver os spans das duas APIs, a de empréstimos e a do catálogo, no mesmo trace.

[click] **As duas primeiras chamadas falharam. A renovação, não.**

Por isso ninguém viu erro. Então o tempo está indo para o catálogo. Mas o nosso código só chama uma vez. Quem pediu as outras duas?
-->

---

# Log: o registro de algo que aconteceu

<p class="lead">Com a hora e os detalhes. Quinta de manhã, tudo misturado:</p>

<pre class="card logs font-mono mt-5"><span class="other">09:14:02  Empréstimo 8123 renovado
09:14:02  Empréstimo 5530 renovado</span>
<span :class="$clicks ? 'accent font-bold' : 'other'">09:14:03  O catálogo não respondeu em 2 s. Tentando de novo (2 de 3)</span>
<span class="other">09:14:03  Empréstimo 9917 renovado
09:14:04  Empréstimo 1046 recusado: outra pessoa espera o livro</span>
<span :class="$clicks ? 'accent font-bold' : 'other'">09:14:05  O catálogo não respondeu em 2 s. Tentando de novo (3 de 3)</span>
<span class="other">09:14:05  Empréstimo 7302 renovado</span></pre>

<p v-click class="lead big !mt-6">O trace id leva às <em>linhas certas</em>.</p>

<!--
**Log: o registro de algo que aconteceu.**

Dos três, é o que todo mundo aqui já usou.

**Com a hora e os detalhes. Quinta de manhã, tudo misturado.**

São milhares de linhas, das renovações de todo mundo.

[click] **O trace id leva às linhas certas.**

A gente filtra pelo id daquela renovação lenta, e sobram duas linhas. O catálogo não respondeu, e o código tentou de novo. Duas vezes.
-->

---
class: title-slide
---

# A nova tentativa funcionou.<br>E <span class="accent">escondeu o problema</span>.

<p v-click class="lead big">O time do catálogo recebe um trace, não um "está lento".</p>

<!--
**A nova tentativa funcionou. E escondeu o problema.**

Ela fez o trabalho dela: a renovação deu certo no final. Por isso nunca apareceu um erro.

[click] **O time do catálogo recebe um trace, não um "está lento".**

E continua dali, com as métricas, os traces e os logs do próprio catálogo.
-->

---
class: title-slide
---

<p class="lead big"><span class="accent font-bold">Métricas</span> dizem que algo está errado.</p>

<p v-click class="lead big"><span class="accent font-bold">Traces</span> dizem onde.</p>

<p v-click class="lead big"><span class="accent font-bold">Logs</span> dizem por quê.</p>

<!--
**Métricas dizem que algo está errado.**

[click] **Traces dizem onde.**

[click] **Logs dizem por quê.**

Três perguntas, três respostas. Mas nada disso aparece por mágica. O que a gente precisa escrever?
-->

---

# OpenTelemetry: um padrão aberto

<p class="lead">Antes, cada ferramenta tinha a própria biblioteca. Trocar de ferramenta era mudar o código.</p>

<div class="cols mt-6">
<div v-click class="card card-accent">

### ✓ É

Um jeito só de produzir e enviar telemetria

</div>
<div v-click class="card">

### ✘ Não é

O lugar que guarda os dados, nem a tela que mostra

</div>
</div>

<!--
**OpenTelemetry: um padrão aberto.**

**Antes, cada ferramenta tinha a própria biblioteca. Trocar de ferramenta era mudar o código.**

O OpenTelemetry define um padrão e oferece as bibliotecas. Ele funciona com muitas ferramentas e não pertence a nenhuma delas.

[click] **É um jeito só de produzir e enviar telemetria.**

[click] **Não é o lugar que guarda os dados, nem a tela que mostra.**
-->

---

# Poucas linhas ligam quase tudo

<<< @/../examples/03-logs/src/LoggedRenewals/Telemetry.cs#AddTelemetry cs {all|4-6|7-9|10|11}

<!--
**Poucas linhas ligam quase tudo.**

Isto roda uma vez, quando a aplicação inicia.

[click] As métricas: quanto tempo cada endpoint leva já vem pronto.

[click] Os traces: um span para cada requisição que chega, e um para cada chamada a outro serviço.

[click] Os logs, que passam a levar o trace id.

[click] E o envio de tudo isso para fora da aplicação.

O gráfico da terça-feira e todas as barras do trace saem daqui, sem tocar no código da renovação. O que sobra para a gente é o que só o nosso domínio sabe.
-->

---

# Na métrica, o resultado da renovação

<<< @/../examples/01-metrics/src/CountedRenewals/RenewalCounter.cs#Count cs

<p v-click class="lead big !mt-8">O framework sabe o status HTTP.<br>Só nós sabemos se foi <em>renovada ou recusada</em>.</p>

<!--
**Na métrica, o resultado da renovação.**

Este código conta mais uma renovação e diz qual foi o resultado dela.

[click] **O framework sabe o status HTTP. Só nós sabemos se foi renovada ou recusada.**
-->

---

# No trace, o id do empréstimo

<<< @/../examples/02-traces/src/TracedRenewals/LoanRenewals.cs#RenewLoan cs {all|4}

<p v-click class="lead !mt-5">Assim achamos <em>esta</em> renovação depois. No .NET, span se chama <code>Activity</code>.</p>

<!--
**No trace, o id do empréstimo.**

Este é o endpoint da renovação: acha o empréstimo, pergunta ao catálogo e renova.

[click] E esta é a única linha de telemetria. Ela coloca o id do empréstimo no span da requisição.

[click] **Assim achamos esta renovação depois. No .NET, span se chama `Activity`.**

O nome é outro porque a classe já existia antes do OpenTelemetry.
-->

---

# No log, o mesmo `ILogger` de sempre

<<< @/../examples/03-logs/src/LoggedRenewals/CatalogueClient.cs#LogRetry cs

<p v-click class="lead big !mt-8">O trace id <em>entra sozinho</em>.</p>

<!--
**No log, o mesmo `ILogger` de sempre.**

É o aviso de que o catálogo não respondeu e vamos tentar de novo.

[click] **O trace id entra sozinho.**

Ninguém precisa escrever o id na mensagem.
-->

---
class: title-slide
---

# Nada de <span class="accent">dados pessoais</span><br>na telemetria.

<p v-click class="lead big">Nome, documento, e-mail: muita gente consegue ler.</p>

<!--
**Nada de dados pessoais na telemetria.**

[click] **Nome, documento, e-mail: muita gente consegue ler.**

O id do empréstimo já basta para investigar.

Então a aplicação está falando. Quem está ouvindo?
-->

---

# Backend de observabilidade: guarda e responde

<p class="lead">Um sistema à parte. Não é o backend da nossa aplicação.</p>

<div class="grid grid-cols-3 gap-5 mt-6">
<div v-click class="card">

### Recebe

Métricas, traces e logs de todas as aplicações

</div>
<div v-click class="card">

### Guarda

Para olhar o que já passou

</div>
<div v-click class="card card-accent">

### Responde

Com buscas, gráficos e alertas

</div>
</div>

<p v-click class="lead big !mt-8">Foi nele que achamos <em>a renovação lenta</em>.</p>

<!--
**Backend de observabilidade: guarda e responde.**

**Um sistema à parte. Não é o backend da nossa aplicação.**

O nome confunde, porque a gente chama de backend as nossas APIs. Aqui é outra coisa: é o sistema que fica com a telemetria.

[click] **Recebe métricas, traces e logs de todas as aplicações.**

[click] **Guarda, para olhar o que já passou.**

A renovação lenta de terça já acabou, mas o trace dela continua lá.

[click] **Responde, com buscas, gráficos e alertas.**

[click] **Foi nele que achamos a renovação lenta.**

O gráfico, o trace e a busca nos logs: tudo aquilo era o backend respondendo. Ele pode ser um programa de código aberto que a gente mesmo roda, ou um serviço pago.
-->

---

# Do código até o backend

<div class="flow mt-8">
<div class="card">

### Aplicações

Enviam telemetria

</div>
<div v-click class="card card-accent">

### Collector

Recebe, processa e passa adiante

</div>
<div class="card">

### Backend de observabilidade

Guarda e responde

</div>
</div>

<p v-click class="lead big !mt-8">O collector é <em>um programa à parte</em>, no meio do caminho.</p>

<!--
**Do código até o backend.**

**Aplicações: enviam telemetria.**

**Backend de observabilidade: guarda e responde.**

E entre os dois costuma ter mais uma peça.

[click] **Collector: recebe, processa e passa adiante.**

[click] **O collector é um programa à parte, no meio do caminho.**
-->

---

# Por que um collector no meio?

<div class="grid grid-cols-3 gap-5 mt-6">
<div class="card">

### Entrega rápida

A aplicação entrega e volta ao trabalho

</div>
<div v-click class="card">

### Limpeza

Dados sensíveis podem sair antes do envio

</div>
<div v-click class="card">

### Troca fácil

Mudou o backend? Muda a configuração, não o código

</div>
</div>

<p v-click class="lead big !mt-8">Enviar direto ao backend também é <em>um bom começo</em>.</p>

<!--
**Por que um collector no meio?**

**Entrega rápida. A aplicação entrega e volta ao trabalho.**

Se o backend não responder, quem tenta de novo é o collector.

[click] **Limpeza. Dados sensíveis podem sair antes do envio.**

[click] **Troca fácil. Mudou o backend? Muda a configuração, não o código.**

[click] **Enviar direto ao backend também é um bom começo.**

A documentação do OpenTelemetry diz isso, e em geral recomenda usar um collector.
-->

---
class: title-slide
---

# Na terça, às 14h,<br><span class="accent">ninguém estava olhando</span>.

<p v-click class="lead big">Os dados estavam lá. Faltou alguém avisar.</p>

<!--
**Na terça, às 14h, ninguém estava olhando.**

[click] **Os dados estavam lá. Faltou alguém avisar.**

Será que a gente precisa ficar olhando um gráfico o dia inteiro?
-->

---

# O dashboard mostra, o monitor avisa

<div class="cols">
<div class="card">

### Dashboard

Uma tela com os gráficos que importam

**Responde quando alguém olha**

No carro: o painel

</div>
<div v-click class="card card-accent">

### Monitor

Uma regra verificada o tempo todo

**Avisa quando ela é quebrada**

No carro: a luz que acende

</div>
</div>

<p v-click class="lead big !mt-8">O aviso é o <em>alerta</em>.</p>

<!--
**O dashboard mostra, o monitor avisa.**

**Dashboard: uma tela com os gráficos que importam. Responde quando alguém olha. No carro: o painel.**

[click] **Monitor: uma regra verificada o tempo todo. Avisa quando ela é quebrada. No carro: a luz que acende.**

[click] **O aviso é o alerta.**

Algumas ferramentas chamam o monitor de regra de alerta. A ideia é a mesma. Então, o que deve acender essa luz?
-->

---

# Alertar sobre tudo não funciona

<div class="grid grid-cols-3 gap-5 mt-6">
<div class="card">

### CPU em 90%

De madrugada, um relatório está rodando

Nenhum usuário percebe

</div>
<div v-click class="card">

### Vinte alertas depois

Ninguém lê o próximo

</div>
<div v-click class="card card-accent">

### O próximo

Eram as renovações

</div>
</div>

<!--
**Alertar sobre tudo não funciona.**

A resposta óbvia é alertar sobre tudo: CPU, memória, cada erro.

**CPU em 90%. De madrugada, um relatório está rodando. Nenhum usuário percebe.**

Mas o time recebe um alerta.

[click] **Vinte alertas depois, ninguém lê o próximo.**

[click] **O próximo: eram as renovações.**
-->

---
class: title-slide
---

# Alerte sobre o que<br>o <span class="accent">usuário sente</span>.

<p v-click class="lead big">Ninguém sente CPU. Todo mundo sente <em>espera</em>.</p>

<!--
**Alerte sobre o que o usuário sente.**

[click] **Ninguém sente CPU. Todo mundo sente espera.**
-->

---

# Um monitor para as renovações lentas

<div class="card card-accent mt-6">

<p class="lead big">Mais de 1 em cada 100 renovações leva mais de 2 segundos, durante 5 minutos.</p>

</div>

<p v-click class="lead big !mt-8">Catálogo, banco ou rede: <em>o mesmo alerta</em>.</p>

<!--
**Um monitor para as renovações lentas.**

**Mais de 1 em cada 100 renovações leva mais de 2 segundos, durante 5 minutos.**

Os números são um exemplo. Cada sistema tem os seus.

[click] **Catálogo, banco ou rede: o mesmo alerta.**

A causa muda, mas para quem está usando a espera é a mesma.
-->

---

# O que merece um alerta?

<div class="cols">
<div class="card card-accent">

### ✓ Alerta

Renovações lentas

Renovações que falham

</div>
<div v-click class="card">

### ✘ Pista para investigar

CPU em 90%: no dashboard

Uma nova tentativa: no log

</div>
</div>

<p v-click class="lead big !mt-8">A pista ajuda a achar a causa, <em>depois</em> do alerta.</p>

<!--
**O que merece um alerta?**

**Alerta: renovações lentas. Renovações que falham.**

[click] **Pista para investigar. CPU em 90%: no dashboard. Uma nova tentativa: no log.**

[click] **A pista ajuda a achar a causa, depois do alerta.**

Com isso no lugar, vamos voltar para a terça-feira.
-->

---

# A mesma terça, com telemetria

<div class="grid grid-cols-3 gap-5 mt-6">
<div class="card">

### 14h

As renovações ficam lentas

</div>
<div v-click class="card card-accent">

### Minutos depois

O monitor avisa o time

</div>
<div v-click class="card">

### Na mesma tarde

O time do catálogo recebe um trace

</div>
</div>

<p v-click class="lead big !mt-8">A métrica diz desde quando. O trace, onde. O log, por quê.</p>

<!--
**A mesma terça, com telemetria.**

**14h: as renovações ficam lentas.**

O catálogo está com o mesmo problema.

[click] **Minutos depois, o monitor avisa o time.**

[click] **Na mesma tarde, o time do catálogo recebe um trace.**

[click] **A métrica diz desde quando. O trace, onde. O log, por quê.**
-->

---

# Quinta-feira, nenhuma mensagem

<p class="lead big">Ninguém reclamou.</p>

<p v-click class="lead big !mt-8">E desta vez é <em>boa notícia</em>.</p>

<!--
**Quinta-feira, nenhuma mensagem.**

**Ninguém reclamou.**

[click] **E desta vez é boa notícia.**
-->

---
class: title-slide
---

# A aplicação deve avisar <span class="accent">antes do usuário</span> que algo está errado, e mostrar <span class="accent">onde olhar</span>.

<!--
**A aplicação deve avisar antes do usuário que algo está errado, e mostrar onde olhar.**
-->

---
class: title-slide
---

<p class="eyebrow">Vamos conversar</p>

# Se algo quebrar agora, quem avisa primeiro?

<div class="mt-6">

**Artigo:** rodrigofnascimento.github.io/before-users-tell-you<br>
**Repositório:** github.com/RodrigoFNascimento/before-users-tell-you

</div>

<!--
**Vamos conversar.**

**Se algo quebrar agora, quem avisa primeiro?**

O artigo e o repositório estão aqui na tela. O último exemplo sobe tudo isso com um comando, para explorar com calma.
-->
