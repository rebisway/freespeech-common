<p align="right"><a href="README.fr.md">Français</a></p>

<p align="center"><img src=".github/readme/banner-en.svg" width="100%" alt="FreeSpeech · Protocol. Specification, API and shared library."></p>

This repository defines how [FreeSpeech](https://github.com/rebisway/freespeech) clients and servers, an end-to-end encrypted messenger, talk to each other. It holds the specification, the API reference and the `FreeSpeech.Protocol` .NET library.

## Protocol

The transport is a WebSocket carrying JSON frames, with no framework required: a client or a server can be written in any language. A relay reads the envelope (sender and recipient), never the content.

- [Protocol specification](doc/en/PROTOCOL.en.md)
- [API reference](doc/en/PROTOCOL_API.en.md), with an example for each call
- [Security model and known limits](doc/en/ARCHITECTURE.en.md)

![Signed registration with a relay](doc/diagrams/11-signed-registration-en.svg)

## Cryptography

| Use | Primitive |
|---|---|
| Identity, derived from recovery phrases | Argon2id, then HKDF-SHA256 |
| Key agreement, for each message | Ephemeral X25519, HKDF-SHA256 |
| Encryption | ChaCha20-Poly1305 |
| Signature | Ed25519, bound to the sender, the recipient and the message type |
| Groups | Shared key per epoch, renewed on every membership change |
| Files | 48 KiB chunks, SHA-256 Merkle tree |
| Server linking | ECDSA P-256, signed calls, replay protection |

## The `FreeSpeech.Protocol` library

With no dependency, it holds what clients and servers have to share: frames, envelope, the text signed at registration and a directory's signed list.

## Documentation

| Subject | French | English |
|---|---|---|
| Protocol | [PROTOCOL.fr.md](doc/fr/PROTOCOL.fr.md) | [PROTOCOL.en.md](doc/en/PROTOCOL.en.md) |
| Protocol API reference | [PROTOCOL_API.fr.md](doc/fr/PROTOCOL_API.fr.md) | [PROTOCOL_API.en.md](doc/en/PROTOCOL_API.en.md) |
| Architecture, encryption, storage | [ARCHITECTURE.fr.md](doc/fr/ARCHITECTURE.fr.md) | [ARCHITECTURE.en.md](doc/en/ARCHITECTURE.en.md) |
| How it works: servers, clients, waking a phone | [HOW_IT_WORKS.fr.md](doc/fr/HOW_IT_WORKS.fr.md) | [HOW_IT_WORKS.en.md](doc/en/HOW_IT_WORKS.en.md) |
| One message in every case, contact and group | [MESSAGE_FLOWS.fr.md](doc/fr/MESSAGE_FLOWS.fr.md) | [MESSAGE_FLOWS.en.md](doc/en/MESSAGE_FLOWS.en.md) |
| Diagrams and class diagrams | [doc/diagrams/](doc/diagrams/) | [doc/diagrams/](doc/diagrams/) |
| Building the library | [BUILD.fr.md](doc/fr/BUILD.fr.md) | [BUILD.en.md](doc/en/BUILD.en.md) |

## Other repositories

| Repository | Content |
|---|---|
| [freespeech](https://github.com/rebisway/freespeech) | Project overview |
| [freespeech-server](https://github.com/rebisway/freespeech-server) | Relay, push gateway, directory |
| [freespeech-client](https://github.com/rebisway/freespeech-client) | Android, Windows and Linux apps |

## Contributing

Bug reports, reviews, tests and fixes are welcome. To report a security vulnerability, write to <contact@rebisway.com>.

## Licence

[GNU AGPL v3.0 or later](LICENSE) · © 2024-2026 Thomas Gourgnier
