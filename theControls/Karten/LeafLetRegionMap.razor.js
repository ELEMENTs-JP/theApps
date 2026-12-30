const instances = new Map();
let leafletReadyPromise = null;

function loadScript(src, globalCheck) {
    return new Promise((resolve, reject) => {
        if (globalCheck()) {
            resolve();
            return;
        }

        const existing = document.querySelector(`script[data-lrm-src="${src}"]`);
        if (existing) {
            if (existing.dataset.lrmLoaded === "true") {
                resolve();
                return;
            }
            existing.addEventListener("load", () => resolve(), { once: true });
            existing.addEventListener("error", () => reject(new Error(`Script fehlgeschlagen: ${src}`)), { once: true });
            return;
        }

        const script = document.createElement("script");
        script.src = src;
        script.async = true;
        script.dataset.lrmSrc = src;
        script.onload = () => {
            script.dataset.lrmLoaded = "true";
            resolve();
        };
        script.onerror = () => reject(new Error(`Script fehlgeschlagen: ${src}`));
        document.head.appendChild(script);
    });
}

function loadStyle(href) {
    if (document.querySelector(`link[data-lrm-href="${href}"]`)) {
        return;
    }

    const link = document.createElement("link");
    link.rel = "stylesheet";
    link.href = href;
    link.dataset.lrmHref = href;
    document.head.appendChild(link);
}

export async function ensureLeafletLoaded(options = {}) {
    const leafletJsUrl = options.leafletJsUrl || "https://unpkg.com/leaflet@1.7.1/dist/leaflet.js";
    const leafletCssUrl = options.leafletCssUrl || "https://unpkg.com/leaflet@1.7.1/dist/leaflet.css";
    const geocoderJsUrl = options.geocoderJsUrl || "https://unpkg.com/leaflet-control-geocoder/dist/Control.Geocoder.js";
    const geocoderCssUrl = options.geocoderCssUrl || "https://unpkg.com/leaflet-control-geocoder/dist/Control.Geocoder.css";

    if (leafletReadyPromise) {
        await leafletReadyPromise;
        return;
    }

    leafletReadyPromise = (async () => {
        loadStyle(leafletCssUrl);
        await loadScript(leafletJsUrl, () => typeof window.L !== "undefined");

        loadStyle(geocoderCssUrl);
        await loadScript(
            geocoderJsUrl,
            () => typeof window.L !== "undefined" && window.L.Control && typeof window.L.Control.Geocoder !== "undefined"
        );
    })();

    try {
        await leafletReadyPromise;
    } catch (err) {
        leafletReadyPromise = null;
        throw err;
    }
}

export async function initMap(elementId, options) {
    await ensureLeafletLoaded(options);

    const container = document.getElementById(elementId);
    if (!container) {
        throw new Error(`Karten-Container '${elementId}' wurde im DOM nicht gefunden.`);
    }

    if (instances.has(elementId)) {
        const existing = instances.get(elementId);
        scheduleInvalidateSize(existing.map);
        return;
    }

    const map = L.map(container, { preferCanvas: true }).setView([20, 0], 2);
    const tileLayer = L.tileLayer(options.tileUrlTemplate, {
        attribution: options.tileAttribution,
        maxZoom: 19
    }).addTo(map);

    const featureGroup = L.featureGroup().addTo(map);

    instances.set(elementId, {
        map,
        tileLayer,
        featureGroup
    });

    scheduleInvalidateSize(map);
}

export function resetView(elementId) {
    const entry = instances.get(elementId);
    if (!entry) {
        return;
    }

    entry.featureGroup.clearLayers();
    entry.map.setView([20, 0], 2);
    scheduleInvalidateSize(entry.map);
}

export async function showLocation(elementId, request) {
    await ensureLeafletLoaded(request);

    const entry = instances.get(elementId);
    if (!entry) {
        return "Karte ist nicht initialisiert.";
    }

    const params = new URLSearchParams({
        format: "jsonv2",
        q: request.query,
        limit: "1",
        addressdetails: "1"
    });

    if (request.showBoundaryPolygon) {
        params.set("polygon_geojson", "1");
    }
    if (request.language) {
        params.set("accept-language", request.language);
    }
    if (request.countryCodes) {
        params.set("countrycodes", request.countryCodes);
    }

    const response = await fetch(`${request.geocodingUrl}?${params.toString()}`, {
        headers: { "Accept": "application/json" }
    });

    if (!response.ok) {
        return `Geocoding-Fehler (HTTP ${response.status}).`;
    }

    const results = await response.json();
    if (!Array.isArray(results) || results.length === 0) {
        return `Kein Gebiet gefunden für „${request.query}“.`;
    }

    const hit = results[0];
    const lat = parseFloat(hit.lat);
    const lon = parseFloat(hit.lon);

    entry.featureGroup.clearLayers();

    let fittedToBoundary = false;

    if (request.showBoundaryPolygon && hit.geojson && (hit.geojson.type === "Polygon" || hit.geojson.type === "MultiPolygon")) {
        const boundary = L.geoJSON(hit.geojson, {
            style: {
                color: "#0d6efd",
                weight: 3,
                opacity: 0.95,
                fillColor: "#0d6efd",
                fillOpacity: 0.12
            }
        });
        boundary.addTo(entry.featureGroup);

        const bounds = boundary.getBounds();
        if (bounds && bounds.isValid()) {
            const latSpan = Math.abs(bounds.getNorth() - bounds.getSouth());
            const lngSpan = Math.abs(bounds.getEast() - bounds.getWest());

            if (latSpan > 25 || lngSpan > 60) {
                entry.map.setView([lat, lon], getFallbackZoom(request.itemType, latSpan));
            } else {
                entry.map.fitBounds(bounds, {
                    padding: [36, 36],
                    maxZoom: getMaxZoom(request.itemType)
                });
            }
            fittedToBoundary = true;
        }
    }

    const title = hit.display_name ? hit.display_name.split(",")[0] : request.query;
    const marker = L.marker([lat, lon]).bindPopup(
        `<strong>${escapeHtml(title)}</strong><br/><span class="small">${escapeHtml(hit.display_name || request.query)}</span>`
    );
    marker.addTo(entry.featureGroup);

    if (!fittedToBoundary) {
        if (Array.isArray(hit.boundingbox) && hit.boundingbox.length === 4) {
            const southWest = [parseFloat(hit.boundingbox[0]), parseFloat(hit.boundingbox[2])];
            const northEast = [parseFloat(hit.boundingbox[1]), parseFloat(hit.boundingbox[3])];
            const bounds = L.latLngBounds(southWest, northEast);
            const latSpan = Math.abs(bounds.getNorth() - bounds.getSouth());
            const lngSpan = Math.abs(bounds.getEast() - bounds.getWest());

            if (latSpan > 25 || lngSpan > 60) {
                entry.map.setView([lat, lon], getFallbackZoom(request.itemType, latSpan));
            } else {
                entry.map.fitBounds(bounds, {
                    padding: [36, 36],
                    maxZoom: getMaxZoom(request.itemType)
                });
            }
        } else {
            entry.map.setView([lat, lon], getFallbackZoom(request.itemType, 0));
        }
    }

    marker.openPopup();
    scheduleInvalidateSize(entry.map);
    return null;
}

export function disposeMap(elementId) {
    const entry = instances.get(elementId);
    if (!entry) {
        return;
    }

    entry.map.remove();
    instances.delete(elementId);
}

function scheduleInvalidateSize(map) {
    setTimeout(() => {
        if (map && typeof map.invalidateSize === "function") {
            map.invalidateSize();
        }
    }, 0);
}

function getMaxZoom(itemType) {
    switch (itemType) {
        case "Stadt":
            return 13;
        case "Region":
            return 10;
        case "Land":
            return 7;
        default:
            return 12;
    }
}

function getFallbackZoom(itemType, latSpan) {
    if (itemType === "Stadt") return 12;
    if (itemType === "Region") return 8;
    if (latSpan > 30) return 4;
    return 5;
}

function escapeHtml(value) {
    return String(value)
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll("\"", "&quot;");
}