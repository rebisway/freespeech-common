/*******************************************************************
 * FreeSpeech - P2P Encrypted Messaging
 * -----------------------------------------------------------------------
 * Copyright (c) 2024-2026 Thomas Gourgnier
 * Licensed under the GNU Affero General Public License v3.0 or later.
 * SPDX-License-Identifier: AGPL-3.0-or-later
 *******************************************************************/

using System.Text.Json.Serialization;

namespace FreeSpeech.Protocol;

/// <summary>One relay offered to a client.</summary>
public sealed class ListedRelay
{
    [JsonPropertyName("url")] public string Url { get; set; } = "";
    [JsonPropertyName("country")] public string? Country { get; set; }
}

/// <summary>Answer of GET /directory/servers: the relays and the signature of the directory's key over <see cref="Canonical"/>.</summary>
public sealed class SignedRelayList
{
    [JsonPropertyName("ts")] public long Ts { get; set; }
    [JsonPropertyName("servers")] public List<ListedRelay> Servers { get; set; } = [];
    [JsonPropertyName("sig")] public string Sig { get; set; } = "";

    /// <summary>The text the directory signs and the client verifies.</summary>
    public static string Canonical(long ts, IEnumerable<ListedRelay> servers) =>
        "directory-list\n" + ts + "\n" + string.Join("\n", servers.Select(s => s.Url + "|" + s.Country));
}
