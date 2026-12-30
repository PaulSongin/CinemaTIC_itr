# Trailer Media Assets

Drop short royalty-free stock clips and audio tracks here to enable real FFmpeg `.mp4` trailer rendering and ZIP export:

- `Clips/`: `clip-01.mp4` .. `clip-06.mp4` (recommended: 3–5s each, 1280×720 or 1920×1080, H.264)
- `Audio/`: `audio-01.mp3` .. `audio-04.mp3` (recommended: 10–15s ambient/cinematic loops)

The API discovers files in both directories automatically on startup.
When FFmpeg or clip files are missing, `/api/trailers/poster` serves a deterministic SVG poster and the frontend plays the server-generated `trailerManifest` directly.

## Bundled Open-License Sample Clips
- `clip-01.mp4`, `clip-02.mp4`: excerpts from *Sintel* © Blender Foundation (CC BY 3.0)
- `clip-03.mp4`, `clip-04.mp4`: excerpts from *Big Buck Bunny* © Blender Foundation (CC BY 3.0)
- `clip-05.mp4`, `clip-06.mp4`: excerpts from *Jellyfish* demo footage (via `test-videos.co.uk`)
