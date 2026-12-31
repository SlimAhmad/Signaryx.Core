const smallestWidth = 0.05;
const smallestHeight = 0.02;
const steps = { ArrowLeft: [-1, 0], ArrowRight: [1, 0], ArrowUp: [0, -1], ArrowDown: [0, 1] };
const stepLength = 0.005;

// Lets people drag, resize and nudge the marks. The page moves the box at once, and .NET hears where it ended.
export function start(pages, component) {
    let gesture = null;
    let isOnMark = false;
    let nudgedMark = null;

    const report = mark => {
        const box = readBox(mark);

        component.invokeMethodAsync(
            "ChangeMarkAsync", Number(mark.dataset.index), box.left, box.top, box.width, box.height);
    };

    const reportNudge = () => {
        if (nudgedMark !== null) {
            report(nudgedMark);
            nudgedMark = null;
        }
    };

    pages.addEventListener("pointerdown", event => {
        const mark = event.target.closest(".mark");
        isOnMark = mark !== null;

        if (isOnMark && event.button === 0) {
            mark.setPointerCapture(event.pointerId);

            gesture = {
                mark,
                isResize: event.target.classList.contains("handle"),
                box: readBox(mark),
                from: locate(mark.parentElement, event)
            };
        }
    });

    pages.addEventListener("pointermove", event => {
        if (gesture !== null) {
            const to = locate(gesture.mark.parentElement, event);
            change(gesture.mark, gesture.box, to.x - gesture.from.x, to.y - gesture.from.y, gesture.isResize);
        }
    });

    for (const name of ["pointerup", "pointercancel"]) {
        pages.addEventListener(name, () => {
            if (gesture !== null) {
                report(gesture.mark);
                gesture = null;
            }
        });
    }

    pages.addEventListener("click", event => {
        const page = event.target.closest(".page.pickable");

        // Letting go of a mark also clicks the page, which would place the signature again.
        if (page !== null && isOnMark === false) {
            const point = locate(page, event);
            component.invokeMethodAsync("PickPointAsync", Number(page.dataset.number), point.x, point.y);
        }
    });

    pages.addEventListener("keydown", event => {
        const step = steps[event.key];

        if (step !== undefined && event.target.classList.contains("mark")) {
            event.preventDefault();
            nudgedMark = event.target;
            change(nudgedMark, readBox(nudgedMark), step[0] * stepLength, step[1] * stepLength, event.shiftKey);
        }
    });

    pages.addEventListener("keyup", reportNudge);
    pages.addEventListener("focusout", reportNudge);
}

function locate(page, event) {
    const bounds = page.getBoundingClientRect();

    return {
        x: (event.clientX - bounds.left) / bounds.width,
        y: (event.clientY - bounds.top) / bounds.height
    };
}

function readBox(mark) {
    return {
        left: parseFloat(mark.style.left) / 100,
        top: parseFloat(mark.style.top) / 100,
        width: parseFloat(mark.style.width) / 100,
        height: parseFloat(mark.style.height) / 100
    };
}

// The box always stays inside its page.
function change(mark, box, x, y, isResize) {
    if (isResize) {
        mark.style.width = `${100 * clamp(box.width + x, smallestWidth, 1 - box.left)}%`;
        mark.style.height = `${100 * clamp(box.height + y, smallestHeight, 1 - box.top)}%`;
    } else {
        mark.style.left = `${100 * clamp(box.left + x, 0, 1 - box.width)}%`;
        mark.style.top = `${100 * clamp(box.top + y, 0, 1 - box.height)}%`;
    }
}

function clamp(value, minimum, maximum) {
    return Math.max(minimum, Math.min(value, maximum));
}
