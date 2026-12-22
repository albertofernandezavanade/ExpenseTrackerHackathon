export async function downloadCsv(fileName, contentStreamReference) {
    if (!/^[A-Za-z0-9][A-Za-z0-9._-]*\.csv$/i.test(fileName)) {
        throw new Error("The CSV export returned an invalid filename.");
    }

    const bytes = new Uint8Array(await contentStreamReference.arrayBuffer());
    const blob = new Blob([bytes], { type: "text/csv;charset=utf-8" });
    const downloadUrl = URL.createObjectURL(blob);
    const link = document.createElement("a");

    link.href = downloadUrl;
    link.download = fileName;
    link.hidden = true;
    document.body.appendChild(link);
    link.click();
    link.remove();
    window.setTimeout(() => URL.revokeObjectURL(downloadUrl), 1000);
}
