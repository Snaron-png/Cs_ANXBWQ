let allTrails = [];
let sortKey = "name";
let selectedTrailId = null;
let selectedRow = null;

async function loadTrails(attempt = 1) {
    const count = document.getElementById("count");
    count.textContent = attempt === 1
        ? "Betöltés…"
        : `Az adatbázis ébred, újrapróbálás (${attempt}. kísérlet)…`;

    try {
        const response = await fetch("/api/trails");
        if (!response.ok) throw new Error(response.status);
        allTrails = await response.json();
        render();
    } catch {
        if (attempt < 5) {
            setTimeout(() => loadTrails(attempt + 1), 5000);
        } else {
            count.textContent = "Nem sikerült betölteni az adatokat. Frissítsd az oldalt!";
        }
    }
}

function getVisibleTrails() {
    const text = document.getElementById("filter").value.toLowerCase();

    return allTrails.filter(t =>
            t.name.toLowerCase().includes(text) ||
            t.regionName.toLowerCase().includes(text)).sort((a, b) => {
            const x = a[sortKey], y = b[sortKey];
            return typeof x === "number" ? x - y : String(x).localeCompare(String(y), "hu");
        });
}

function render() {
    const tbody = document.getElementById("trails");
    tbody.innerHTML = "";

    const trails = getVisibleTrails();
    for (const t of trails) {
        const row = document.createElement("tr");
        row.innerHTML = `
            <td class="mark">${t.markCode ?? ""}</td>
            <td>${t.name}</td>
            <td>${t.regionName}</td>
            <td>${t.lengthKm}</td>
            <td class="difficulty">${"●".repeat(t.difficulty)}${"○".repeat(5 - t.difficulty)}</td>`;
        row.addEventListener("click", () => showDetails(t.trailId, row));
        tbody.appendChild(row);
    }

    document.getElementById("count").textContent = `${trails.length} útvonal`;
}

async function showDetails(id, row) {
    selectedTrailId = id;
    selectedRow = row;
    document.querySelectorAll("tbody tr").forEach(r => r.classList.remove("selected"));
    row.classList.add("selected");

    const [trailRes, hutRes] = await Promise.all([
        fetch(`/api/trails/${id}`),
        fetch(`/api/trails/${id}/nearest-hut`)
    ]);
    const data = await trailRes.json();
    const hut = hutRes.ok ? await hutRes.json() : null;
    const t = data.trail;

    document.getElementById("details").innerHTML = `
        <h2>${t.markCode ?? ""} ${data.from ?? t.name}</h2>
        <p><b>Honnan:</b> ${data.from ?? "–"}<br><b>Hova:</b> ${data.to ?? "–"}</p>
        <p><b>Tájegység:</b> ${t.regionName}<br><b>Hossz:</b> ${t.lengthKm} km</p>

        ${hut ? `
        <div class="hut">
            <b>Legközelebbi szállás:</b><br>
            ${hut.name} (${hut.distanceKm} km)
            ${hut.phone ? `<br>☎ ${hut.phone}` : ""}
            <br><button class="danger" id="deleteHut">Törlés</button>
        </div>` : ""}

        <h3>Új ház a(z) ${t.regionName} tájegységben</h3>
        <form id="hutForm">
            <input name="name" placeholder="Név" required>
            <input name="lat" type="number" step="0.000001" value="${t.startLat}" required>
            <input name="lon" type="number" step="0.000001" value="${t.startLon}" required>
            <input name="capacity" type="number" min="1" placeholder="Férőhely (nem kötelező)">
            <input name="phone" type="tel" maxlength="30" placeholder="Telefon, pl. +36 30 123 4567 (nem kötelező)">
            <button type="submit">Hozzáadás</button>
        </form>
        <p id="message"></p>`;

    if (hut) {
        document.getElementById("deleteHut")
            .addEventListener("click", () => deleteHut(hut.hutId, hut.name));
    }
    document.getElementById("hutForm")
        .addEventListener("submit", e => addHut(e, t.regionId));
}

async function addHut(event, regionId) {
    event.preventDefault();
    const form = event.target;

    const response = await fetch("/api/huts", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            regionId: regionId,
            name: form.name.value,
            lat: parseFloat(form.lat.value),
            lon: parseFloat(form.lon.value),
            capacity: form.capacity.value ? parseInt(form.capacity.value) : null,
            phone: form.phone.value.trim() || null
        })
    });

    if (response.ok) {
        await showDetails(selectedTrailId, selectedRow);
        showMessage("Ház felvéve.", false);
    } else {
        showMessage("Hiba: " + await response.text(), true);
    }
}

async function deleteHut(hutId, name) {
    if (!confirm(`Biztosan törlöd: ${name}?`)) return;

    const response = await fetch(`/api/huts/${hutId}`, { method: "DELETE" });

    if (response.ok) {
        await showDetails(selectedTrailId, selectedRow);
        showMessage("Ház törölve.", false);
    } else {
        showMessage("A törlés nem sikerült.", true);
    }
}

function showMessage(text, isError) {
    const p = document.getElementById("message");
    p.textContent = text;
    p.className = isError ? "error" : "ok";
}

document.getElementById("filter").addEventListener("input", render);

document.querySelectorAll("th[data-sort]").forEach(th => {
    th.addEventListener("click", () => {
        sortKey = th.dataset.sort;
        document.querySelectorAll("th").forEach(h => h.classList.remove("sorted"));
        th.classList.add("sorted");
        render();
    });
});

loadTrails();