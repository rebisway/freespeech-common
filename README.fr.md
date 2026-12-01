<p align="right"><a href="README.md">English</a></p>

<p align="center"><img src=".github/readme/banner-fr.svg" width="100%" alt="FreeSpeech · Protocole. Spécification, API et bibliothèque partagée."></p>

Ce dépôt définit comment les clients et les serveurs [FreeSpeech](https://github.com/rebisway/freespeech), messagerie chiffrée de bout en bout, communiquent. Il contient la spécification, la référence de l’API et la bibliothèque .NET `FreeSpeech.Protocol`.

## Protocole

Le transport repose sur un WebSocket et des trames JSON, sans cadriciel imposé : un client ou un serveur peut être écrit dans n’importe quel langage. Le relais lit l’enveloppe (expéditeur et destinataire), jamais le contenu.

- [Spécification du protocole](doc/fr/PROTOCOL.fr.md)
- [Référence de l’API](doc/fr/PROTOCOL_API.fr.md), avec un exemple par appel
- [Modèle de sécurité et limites connues](doc/fr/ARCHITECTURE.fr.md)

![Inscription signée auprès d’un relais](doc/diagrams/11-signed-registration-fr.svg)

## Cryptographie

| Usage | Primitive |
|---|---|
| Identité, dérivée de phrases de récupération | Argon2id, puis HKDF-SHA256 |
| Accord de clé, à chaque message | X25519 éphémère, HKDF-SHA256 |
| Chiffrement | ChaCha20-Poly1305 |
| Signature | Ed25519, liée à l’expéditeur, au destinataire et au type de message |
| Groupes | Clé partagée par époque, renouvelée à chaque changement de composition |
| Fichiers | Blocs de 48 Kio, arbre de Merkle SHA-256 |
| Liaison entre serveurs | ECDSA P-256, appels signés, protection contre le rejeu |

## Bibliothèque `FreeSpeech.Protocol`

Sans dépendance, elle réunit ce que clients et serveurs doivent partager : trames, enveloppe, texte signé à l’inscription et liste signée d’un annuaire.

## Documentation

| Sujet | Français | English |
|---|---|---|
| Protocole | [PROTOCOL.fr.md](doc/fr/PROTOCOL.fr.md) | [PROTOCOL.en.md](doc/en/PROTOCOL.en.md) |
| Référence de l’API du protocole | [PROTOCOL_API.fr.md](doc/fr/PROTOCOL_API.fr.md) | [PROTOCOL_API.en.md](doc/en/PROTOCOL_API.en.md) |
| Architecture, chiffrement, stockage | [ARCHITECTURE.fr.md](doc/fr/ARCHITECTURE.fr.md) | [ARCHITECTURE.en.md](doc/en/ARCHITECTURE.en.md) |
| Fonctionnement : serveurs, clients, réveil du mobile | [HOW_IT_WORKS.fr.md](doc/fr/HOW_IT_WORKS.fr.md) | [HOW_IT_WORKS.en.md](doc/en/HOW_IT_WORKS.en.md) |
| Parcours d’un message, entre contacts et en groupe | [MESSAGE_FLOWS.fr.md](doc/fr/MESSAGE_FLOWS.fr.md) | [MESSAGE_FLOWS.en.md](doc/en/MESSAGE_FLOWS.en.md) |
| Schémas et diagrammes de classes | [doc/diagrams/](doc/diagrams/) | [doc/diagrams/](doc/diagrams/) |
| Compiler la bibliothèque | [BUILD.fr.md](doc/fr/BUILD.fr.md) | [BUILD.en.md](doc/en/BUILD.en.md) |

## Les autres dépôts

| Dépôt | Contenu |
|---|---|
| [freespeech](https://github.com/rebisway/freespeech) | Présentation du projet |
| [freespeech-server](https://github.com/rebisway/freespeech-server) | Relais, passerelle de notifications, annuaire |
| [freespeech-client](https://github.com/rebisway/freespeech-client) | Applications Android, Windows et Linux |

## Contribuer

Les signalements, les relectures, les tests et les corrections sont les bienvenus. Pour signaler une faille de sécurité, écrivez à <contact@rebisway.com>.

## Licence

[GNU AGPL v3.0 ou ultérieure](LICENSE) · © 2024-2026 Thomas Gourgnier
