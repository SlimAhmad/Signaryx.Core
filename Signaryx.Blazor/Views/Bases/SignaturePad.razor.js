const inkColor = "#1b2f7a";
const writtenFont = '600 120px "Signaryx Signature", cursive';
let fontLoad = null;

export function start(canvas) {
    const context = canvas.getContext("2d", { willReadFrequently: true });
    context.strokeStyle = inkColor;
    context.lineWidth = 5;
    context.lineCap = "round";
    context.lineJoin = "round";
    let last = null;

    const locate = event => {
        const bounds = canvas.getBoundingClientRect();

        return {
            x: (event.clientX - bounds.left) * canvas.width / bounds.width,
            y: (event.clientY - bounds.top) * canvas.height / bounds.height
        };
    };

    canvas.addEventListener("pointerdown", event => {
        canvas.setPointerCapture(event.pointerId);
        last = locate(event);
    });

    canvas.addEventListener("pointermove", event => {
        if (last === null) {
            return;
        }

        const next = locate(event);
        context.beginPath();
        context.moveTo(last.x, last.y);
        context.lineTo(next.x, next.y);
        context.stroke();
        last = next;
    });

    for (const name of ["pointerup", "pointercancel"]) {
        canvas.addEventListener(name, () => last = null);
    }
}

export function clear(canvas) {
    canvas.getContext("2d").clearRect(0, 0, canvas.width, canvas.height);
}

// The page needs no style sheet for it. If the font can't load, the browser's own cursive font is used.
function loadFont() {
    fontLoad ??= new FontFace(
        "Signaryx Signature",
        `url("${new URL("../../fonts/dancing-script.woff2", import.meta.url)}")`,
        { weight: "600" })
        .load()
        .then(font => document.fonts.add(font), error => console.warn("Signaryx signature font:", error));

    return fontLoad;
}

export async function write(canvas, text) {
    await loadFont();
    clear(canvas);
    const context = canvas.getContext("2d");
    context.fillStyle = inkColor;
    context.textAlign = "center";
    context.textBaseline = "middle";
    context.font = writtenFont;
    context.fillText(text, canvas.width / 2, canvas.height / 2, canvas.width - 40);
}

function findInk(canvas) {
    const { width, height } = canvas;
    const pixels = canvas.getContext("2d").getImageData(0, 0, width, height).data;
    let left = width, top = height, right = -1, bottom = -1;

    for (let y = 0; y < height; y++) {
        for (let x = 0; x < width; x++) {
            if (pixels[(y * width + x) * 4 + 3] > 0) {
                left = Math.min(left, x);
                right = Math.max(right, x);
                top = Math.min(top, y);
                bottom = Math.max(bottom, y);
            }
        }
    }

    return right < 0 ? null : { left, top, right, bottom };
}

export function hasInk(canvas) {
    return findInk(canvas) !== null;
}

// Returns a PNG of the ink without the empty space around it. Call it only when there is ink.
export async function read(canvas) {
    const { left, top, right, bottom } = findInk(canvas);
    const signature = document.createElement("canvas");
    signature.width = right - left + 1;
    signature.height = bottom - top + 1;
    signature.getContext("2d").drawImage(canvas, -left, -top);
    const image = await new Promise(resolve => signature.toBlob(resolve, "image/png"));

    return new Uint8Array(await image.arrayBuffer());
}
