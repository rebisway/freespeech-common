/*******************************************************************
 * FreeSpeech - P2P Encrypted Messaging
 * -----------------------------------------------------------------------
 * Copyright (c) 2024-2026 Thomas Gourgnier
 * Licensed under the GNU Affero General Public License v3.0 or later.
 * SPDX-License-Identifier: AGPL-3.0-or-later
 *******************************************************************/

using System.Text;

namespace FreeSpeech.Protocol;

/// <summary>The proof of identity at registration (protocol §11): what the client signs and the relay verifies.</summary>
public static class RegistrationProof
{
    private const string Context = "freespeech-register-v1";

    /// <summary>The exact bytes signed: context, the server's nonce, and the discovery id in lowercase.</summary>
    public static byte[] Challenge(string nonce, string discoveryId) => Encoding.UTF8.GetBytes($"{Context}|{nonce}|{discoveryId.ToLowerInvariant()}");
}
