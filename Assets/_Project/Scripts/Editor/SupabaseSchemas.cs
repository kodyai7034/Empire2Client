using UnityEngine;
using UnityEditor;

/// <summary>
/// Documents Supabase SQL schemas needed for Empire2.
/// Run these in the Supabase dashboard SQL editor.
/// </summary>
public static class SupabaseSchemas
{
    public const string GameServersTable = @"
-- Game Servers Table
-- Tracks all game world servers, their status, and population.
-- Game servers update their own row via heartbeat (SERVICE_KEY).
-- Clients read the list via authenticated JWT (anon key).

CREATE TABLE IF NOT EXISTS game_servers (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name TEXT NOT NULL UNIQUE,
    host TEXT NOT NULL,
    port INT NOT NULL DEFAULT 7777,
    status TEXT NOT NULL DEFAULT 'offline',
    population INT NOT NULL DEFAULT 0,
    max_population INT NOT NULL DEFAULT 100,
    region TEXT NOT NULL DEFAULT 'us-east',
    version TEXT,
    is_test BOOLEAN NOT NULL DEFAULT false,
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

-- RLS: authenticated users can read, only service role can write
ALTER TABLE game_servers ENABLE ROW LEVEL SECURITY;

CREATE POLICY ""Authenticated users can view servers""
    ON game_servers FOR SELECT
    TO authenticated
    USING (true);

-- Insert initial server(s)
INSERT INTO game_servers (name, host, port, status, region, is_test) VALUES
    ('Valhalla', '44.250.32.90', 7777, 'offline', 'us-west', false),
    ('Test Server', '127.0.0.1', 7777, 'offline', 'local', true)
ON CONFLICT (name) DO NOTHING;
";

    [MenuItem("Empire2/Show Supabase SQL Schemas")]
    public static void ShowSchemas()
    {
        Debug.Log("[SupabaseSchemas] Copy the SQL below and run it in your Supabase dashboard SQL editor:\n" + GameServersTable);
    }
}
