import Quill from 'quill';
import 'quill/dist/quill.snow.css';

interface PublishResponse {
    Id: string;
}

// Inline text-align instead of ql-align-* classes, so pastes render without Quill's stylesheet.
Quill.register(Quill.import('attributors/style/align') as Parameters<typeof Quill.register>[0], true);

const toolbar = [
    [{ header: [1, 2, 3, 4, 5, 6, false] }],
    ['bold', 'italic', 'underline', 'strike'],
    ['blockquote', 'code-block'],
    [{ list: 'ordered' }, { list: 'bullet' }],
    [{ indent: '-1' }, { indent: '+1' }],
    [{ align: [] }],
    ['link', 'image'],
    ['clean'],
];

const formats = [
    'header', 'bold', 'italic', 'underline', 'strike',
    'blockquote', 'code-block', 'list', 'indent', 'align', 'link', 'image',
];

/**
 * Quill 2.0.3's getSemanticHTML() writes every space as &nbsp;, which stops text from wrapping.
 * Make the last &nbsp; of every run a normal space: a line can break there, and a run of several
 * spaces keeps its width (the &nbsp;s before it do not collapse).
 */
function toPublishedHtml(html: string): string {
    return html.replace(/&nbsp;(?!&nbsp;)/g, ' ');
}

function clipboardImage(data: DataTransfer): File | null {
    for (const item of Array.from(data.items)) {
        if (item.kind === 'file' && item.type.startsWith('image/')) {
            return item.getAsFile();
        }
    }
    return null;
}

async function drawImage(canvas: HTMLCanvasElement, file: File): Promise<void> {
    const bitmap = await createImageBitmap(file);
    canvas.width = bitmap.width;
    canvas.height = bitmap.height;
    canvas.getContext('2d')?.drawImage(bitmap, 0, 0);
    bitmap.close();
}

function initEditor(): void {
    const editorEl = document.getElementById('editor');
    const canvas = document.getElementById('img_canvas') as HTMLCanvasElement | null;
    const publishBtn = document.getElementById('publish') as HTMLButtonElement | null;
    const expirationSelect = document.getElementById('expiration') as HTMLSelectElement | null;
    if (!editorEl || !canvas || !publishBtn || !expirationSelect) return;

    const publishUrl = publishBtn.dataset.publishUrl ?? '/Copy/Publish';
    const pasteUrl = publishBtn.dataset.pasteUrl ?? '/Copy/Paste';

    const imagePreview = document.getElementById('image-preview');

    const quill = new Quill(editorEl, {
        theme: 'snow',
        modules: { toolbar },
        // Only what the toolbar offers: text pasted from elsewhere loses its fixed colours and fonts,
        // so it stays readable in both the light and the dark theme.
        formats,
        placeholder: 'Write or paste text here. Paste a screenshot anywhere on the page.',
    });

    let imageSet = false;
    let inProgress = false;

    const hasText = (): boolean => quill.getLength() > 1; // an empty editor still holds one newline
    const updateButton = (): void => {
        publishBtn.disabled = inProgress || (!imageSet && !hasText());
        expirationSelect.disabled = inProgress;
    };

    quill.on('text-change', updateButton);
    updateButton();

    // A pasted image goes to the canvas above the editor, wherever the focus is.
    // Capture phase, so it runs before Quill's own paste handling.
    document.addEventListener(
        'paste',
        (e: ClipboardEvent) => {
            const data = e.clipboardData;
            const file = data ? clipboardImage(data) : null;
            if (!data || !file) return;

            drawImage(canvas, file)
                .then(() => {
                    imageSet = true;
                    imagePreview?.removeAttribute('hidden');
                    updateButton();
                })
                .catch((err: unknown) => {
                    // e.g. a format the browser cannot decode (HEIC, TIFF) or a broken clipboard file
                    console.error(err);
                    alert('Could not read the pasted image. Try a PNG or JPEG screenshot.');
                });

            // Clipboard with text as well (e.g. cells from a spreadsheet): let the editor paste the text.
            if (data.getData('text/plain').trim() === '') {
                e.preventDefault();
                e.stopPropagation();
            }
        },
        true,
    );

    publishBtn.addEventListener('click', async () => {
        inProgress = true;
        updateButton();
        try {
            const response = await fetch(publishUrl, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    html: hasText() ? toPublishedHtml(quill.getSemanticHTML()) : null,
                    image: imageSet ? canvas.toDataURL() : null,
                    expiration: expirationSelect.value,
                    // set by theme.ts; the paste is shown in the theme it was written in
                    theme: document.documentElement.dataset.theme === 'dark' ? 'dark' : 'light',
                }),
            });
            if (!response.ok) throw new Error(`Publish failed with HTTP ${response.status}`);

            const item = (await response.json()) as PublishResponse;
            window.location.assign(`${pasteUrl}/${encodeURIComponent(item.Id)}`);
        } catch (err) {
            console.error(err);
            alert('Publishing failed. Please try again.');
            inProgress = false;
            updateButton();
        }
    });
}

initEditor();
