# tgdrive (MVP)

Projeto inicial para criar um aplicativo Windows que monte a pasta **Mensagens Salvas** do Telegram como uma unidade de armazenamento (ex.: `T:`).

## Objetivo

Permitir que arquivos enviados para *Mensagens Salvas* sejam acessados no Explorer do Windows como se fossem arquivos locais, com upload/download sob demanda.

## Arquitetura proposta

- **Cliente Telegram**: [WTelegramClient](https://github.com/wiz0u/WTelegramClient) para autenticação e acesso à API MTProto.
- **Sistema de arquivos virtual**: [Dokan.NET](https://github.com/dokan-dev/dokany) para expor uma letra de drive no Windows.
- **Cache local**: metadados em SQLite e blobs em pasta local para reduzir chamadas ao Telegram.
- **Serviços de sincronização**:
  - *Read-through*: ao abrir arquivo, baixa do Telegram e entrega ao Windows.
  - *Write-back*: ao salvar arquivo, escreve no cache e agenda upload assíncrono para Mensagens Salvas.

## Fluxo resumido

1. Usuário inicia o app e faz login no Telegram.
2. App lista mensagens com mídia em Mensagens Salvas.
3. Driver Dokan monta `T:`.
4. Arquivos aparecem no Explorer.
5. Leitura/escrita vira operação de API + cache local.

## Roadmap MVP

1. Login Telegram com sessão persistente.
2. Listagem de arquivos de Mensagens Salvas.
3. Montagem read-only via Dokan.
4. Download sob demanda com cache.
5. Escrita (upload) + renomear/excluir com semântica consistente.

## Segurança

- Criptografar sessão e cache com DPAPI (escopo usuário).
- Não armazenar credenciais em texto puro.
- Registrar telemetria opcional sem dados sensíveis.

## Limitações da API Telegram

- Telegram não é um filesystem real: operações como lock, append e atributos NTFS devem ser mapeadas com cuidado.
- Algumas operações precisam ser emulada no cache local antes de sincronizar.
- Deve existir estratégia para conflitos (arquivo alterado localmente e remotamente).

## Próximos passos

- Implementar `ITelegramStorageClient` completo.
- Implementar `SavedMessagesFileSystem` com operações Dokan.
- Adicionar UI mínima (WPF/WinUI) para login, estado de sync e logs.
