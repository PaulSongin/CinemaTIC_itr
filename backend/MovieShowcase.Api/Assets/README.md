# Trailer Media Assets

Drop short royalty-free stock clips, thumbnails, and audio tracks here to power instant multi-clip playback, real posters, FFmpeg `.mp4` rendering, and ZIP export:

- `Clips/`: `clip-01.mp4` .. `clip-12.mp4` (4s each, 640×360, 20fps, H.264, no audio)
- `Thumbnails/`: `clip-01.jpg` .. `clip-12.jpg` (real video frame thumbnails matching `Clips/`)
- `Audio/`: `audio-01.mp3` .. `audio-04.mp3` (10s cinematic score excerpts)

The API discovers files in all three directories automatically on startup.
When FFmpeg or clip files are missing, `/api/trailers/poster` serves a real thumbnail if available (or an SVG poster fallback) and the frontend plays the server-generated `trailerManifest` directly.

## Bundled Open-License Assets (CC BY)
- `clip-01.mp4` .. `clip-05.mp4`, `audio-01.mp3`: excerpts from *Tears of Steel* © Blender Foundation (CC BY 3.0)
- `clip-06.mp4` .. `clip-09.mp4`, `audio-02.mp3`: excerpts from *Sintel* © Blender Foundation (CC BY 3.0)
- `clip-10.mp4`, `clip-11.mp4`, `audio-03.mp3`: excerpts from *Elephants Dream* © Blender Foundation (CC BY 2.5)
- `clip-12.mp4`, `audio-04.mp3`: excerpts from *Big Buck Bunny* © Blender Foundation (CC BY 3.0)
