# CRONOPOL · Patrulha do Tempo

![Cae e TIC na tela inicial de CRONOPOL](imagens/title.png)

Em 2891, a Delegacia do Tempo Zero chama o inspetor aposentado Caetano Vortex de volta ao serviço. A bordo da Kombi Temporal, Cae e seu relógio falante TIC seguem os Revisionistas por sete eras para recuperar o Núcleo Cronos.

## Jogar no Windows

[Baixe o executável da campanha](https://github.com/Arisnaldo/cronopol-patrulha-do-tempo/raw/refs/heads/main/Cronopol.exe), abra **Cronopol.exe** e pressione **Enter** em **Iniciar patrulha**. O jogo roda offline com o .NET Framework do Windows. As âncoras salvam seu progresso automaticamente.

## Por dentro da patrulha

Congele um projétil para usá-lo como plataforma, rebobine uma ponte quebrada ou deixe um Eco acionando uma placa enquanto atravessa a sala. Usar poderes em sequência eleva o paradoxo e atrai caçadores. Capture adversários com a cronopistola para recuperar energia.

O prólogo abre caminho para Paris, Amazônia, Egito, Era Glacial, Lua, Marte e Nexus. Cada missão traz um chefe e um pedido de ajuda que afeta a integridade da linha do tempo. Entre missões, visite a oficina da Kombi para comprar gadgets e distribuir pontos de habilidade. A campanha tem três finais.

| Paris, 1906 | Lua, 1969 |
| --- | --- |
| ![Cae nos telhados de Paris](imagens/stage1.png) | ![Módulo lunar e medidor de oxigênio](imagens/stage5.png) |

## Controles

| Ação | Tecla |
| --- | --- |
| Andar e pular | A/D e Espaço |
| Disparar algemas | Segurar J |
| Interagir ou restaurar uma fenda | E |
| Parar o tempo, piscar e rebobinar | Q, K e R |
| Marcar ou retornar à âncora pessoal | X |
| Câmera lenta e Eco | C e V |
| Café, gadget e troca de gadget | F, B e Tab |
| Pausa e tela cheia | Esc e F11 |

O [guia de campo](Guia.txt) reúne controles de gamepad, acessibilidade e dicas dos puzzles e chefes.

## Compilar e testar

A arte, a fonte pixelada e o áudio são gerados em C#. Em um Windows de 64 bits com o compilador do .NET Framework 4.x, abra o PowerShell na raiz do projeto.

```powershell
.\src\build.ps1
.\src\build.ps1 -Test
```

A compilação gera **src/Cronopol.exe**. A suíte percorre as oito etapas com comandos simulados e verifica chefes, salvamento, poderes e finais. Consulte as [notas do código-fonte](src/LEIA-ME.txt) para localizar cada sistema.

