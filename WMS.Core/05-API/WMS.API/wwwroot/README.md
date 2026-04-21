# wwwroot Folder Structure

This folder is for static files (images, CSS, JS, etc.)

## Subfolders:
- `/temp` - Temporary files for LINE image uploads (auto-cleanup by BackgroundService)

## Important Notes:
- Files in `/temp` will be automatically deleted after retention period
- All files must be accessible via HTTPS for LINE API
- Ensure proper permissions for IIS/Kestrel to write files
