"""Draws the app icon and writes app.png, app.ico and app.icns to Sr56.App/Assets. Needs Pillow."""
from pathlib import Path

from PIL import Image, ImageDraw

SIZE = 1024
ASSETS = Path(__file__).resolve().parent.parent / "Sr56.App" / "Assets"

icon = Image.new("RGBA", (SIZE, SIZE))
draw = ImageDraw.Draw(icon)
draw.rounded_rectangle((212, 32, 812, 992), 70, fill="#1a1d23", outline="#4a4e57", width=14)
draw.rectangle((272, 100, 752, 290), fill="#4a0508")   # display
draw.rectangle((272, 310, 752, 370), fill="#cdb36c")   # name plate
for x in (420, 530, 640):                              # the digits 333
    for line in ((x, 140, x + 60, 140), (x + 60, 140, x + 60, 250), (x, 195, x + 60, 195), (x, 250, x + 60, 250)):
        draw.line(line, fill="#ff3a24", width=16)
for row in range(5):
    for col in range(4):
        x, y = 272 + col * 126, 420 + row * 108
        orange = col == 3 or (row == 0 and col == 0)
        draw.rounded_rectangle((x, y, x + 102, y + 68), 14, fill="#f5a93f" if orange else "#4a352b" if row < 2 else "#ece3ca")

icon.resize((256, 256), Image.Resampling.LANCZOS).save(ASSETS / "app.png")
icon.save(ASSETS / "app.ico", sizes=[(16, 16), (32, 32), (48, 48), (256, 256)])
icon.save(ASSETS / "app.icns")
