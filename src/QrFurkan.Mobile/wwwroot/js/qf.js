/* QR FURKAN — istemci yardımcıları: SVG → PNG/JPG, okuma testi pikselleri, karo harita, tema, pano */
(function () {
  "use strict";

  const svgUrl = (svg) => "data:image/svg+xml;base64," + btoa(unescape(encodeURIComponent(svg)));

  function gorsel(svg) {
    return new Promise((ok, hata) => {
      const img = new Image();
      img.onload = () => ok(img);
      img.onerror = () => hata(new Error("SVG çizilemedi"));
      img.src = svgUrl(svg);
    });
  }

  const haritalar = new Map();

  window.qf = {
    /** SVG'yi verilen piksel boyutunda PNG/JPEG'e çevirir (JPEG için beyaz zemin). */
    async svgRaster(svg, w, h, mime, kalite) {
      const img = await gorsel(svg);
      const cv = document.createElement("canvas");
      cv.width = Math.max(1, Math.round(w)); cv.height = Math.max(1, Math.round(h));
      const c = cv.getContext("2d");
      if (mime === "image/jpeg") { c.fillStyle = "#FFFFFF"; c.fillRect(0, 0, cv.width, cv.height); }
      c.imageSmoothingEnabled = false;
      c.drawImage(img, 0, 0, cv.width, cv.height);
      return cv.toDataURL(mime || "image/png", kalite || 0.92);
    },

    /** Okuma testi: SVG'yi kare canvas'a basar, RGBA baytlarını base64 döndürür (şeffaf alan beyaz kabul edilir). */
    async svgPiksel(svg, boyut) {
      try {
        const img = await gorsel(svg);
        const oran = img.height / img.width || 1;
        const cv = document.createElement("canvas");
        cv.width = boyut; cv.height = Math.round(boyut * oran);
        const c = cv.getContext("2d", { willReadFrequently: true });
        c.fillStyle = "#FFFFFF"; c.fillRect(0, 0, cv.width, cv.height);
        c.drawImage(img, 0, 0, cv.width, cv.height);
        const d = c.getImageData(0, 0, cv.width, cv.height).data;
        let s = ""; const parca = 0x8000;
        for (let i = 0; i < d.length; i += parca) s += String.fromCharCode.apply(null, d.subarray(i, i + parca));
        return btoa(s);
      } catch (e) { return null; }
    },

    tema(ad, vurgu, azAnimasyon) {
      document.body.setAttribute("data-theme", ad);
      document.body.setAttribute("data-vurgu", vurgu);
      document.body.classList.toggle("az-animasyon", !!azAnimasyon);
      try { localStorage.setItem("qf-tema", ad); localStorage.setItem("qf-vurgu", vurgu); } catch (e) { }
    },
    geri() { history.back(); },
    yukari() { window.scrollTo({ top: 0, behavior: "smooth" }); },
    odakla(id) { const el = document.getElementById(id); if (el) el.focus(); },

    /* ---------- Karo harita (CARTO/OSM karoları, harici kütüphane yok) ---------- */
    harita: {
      olustur(id, enlem, boylam, zoom, net, koyu) {
        const kap = document.getElementById(id);
        if (!kap) return;
        const h = { kap, net, z: zoom || 12, lat: enlem, lon: boylam, isaret: null, karolar: new Map(), koyu: !!koyu, dok: new Map() };
        kap.innerHTML = '<div class="atif">© OpenStreetMap katkıcıları © CARTO</div><div class="zoom"><button data-z="1">+</button><button data-z="-1">−</button></div>';
        kap.querySelectorAll(".zoom button").forEach((b) => b.addEventListener("click", (e) => { e.stopPropagation(); this._zoom(h, +b.dataset.z); }));
        haritalar.set(id, h);
        this._bagla(h);
        this._ciz(h);
      },
      ayarla(id, enlem, boylam, zoom, isaretle) {
        const h = haritalar.get(id); if (!h) return;
        h.lat = enlem; h.lon = boylam; if (zoom) h.z = zoom;
        if (isaretle) h.isaret = [enlem, boylam];
        this._ciz(h);
      },
      yokEt(id) { haritalar.delete(id); },
      _px(lat, lon, z) {
        const n = 256 * Math.pow(2, z), r = lat * Math.PI / 180;
        return [(lon + 180) / 360 * n, (1 - Math.log(Math.tan(r) + 1 / Math.cos(r)) / Math.PI) / 2 * n];
      },
      _ll(x, y, z) {
        const n = 256 * Math.pow(2, z);
        return [Math.atan(Math.sinh(Math.PI * (1 - 2 * y / n))) * 180 / Math.PI, x / n * 360 - 180];
      },
      _ciz(h) {
        const W = h.kap.clientWidth, H = h.kap.clientHeight;
        const [cx, cy] = this._px(h.lat, h.lon, h.z);
        const n = Math.pow(2, h.z), kullanilan = new Set();
        const sol = cx - W / 2, ust = cy - H / 2;
        for (let tx = Math.floor(sol / 256); tx <= Math.floor((sol + W) / 256); tx++)
          for (let ty = Math.floor(ust / 256); ty <= Math.floor((ust + H) / 256); ty++) {
            if (ty < 0 || ty >= n) continue;
            const ax = ((tx % n) + n) % n, anahtar = `${h.z}/${ax}/${ty}`;
            kullanilan.add(anahtar);
            let img = h.karolar.get(anahtar);
            if (!img) {
              img = document.createElement("img");
              const alt = "abcd"[(ax + ty) % 4];
              img.src = `https://${alt}.basemaps.cartocdn.com/${h.koyu ? "dark_all" : "light_all"}/${h.z}/${ax}/${ty}.png`;
              img.alt = ""; h.kap.prepend(img); h.karolar.set(anahtar, img);
            }
            img.style.left = (tx * 256 - sol) + "px"; img.style.top = (ty * 256 - ust) + "px";
          }
        for (const [k, img] of h.karolar) if (!kullanilan.has(k)) { img.remove(); h.karolar.delete(k); }
        let m = h.kap.querySelector(".isaret");
        if (h.isaret) {
          if (!m) { m = document.createElement("div"); m.className = "isaret"; m.innerHTML = '<svg viewBox="0 0 24 24" width="30" height="30"><path d="M12 2a7 7 0 0 0-7 7c0 5 7 13 7 13s7-8 7-13a7 7 0 0 0-7-7z" fill="#FF3DCB" stroke="#fff" stroke-width="1.5"/><circle cx="12" cy="9" r="2.6" fill="#fff"/></svg>'; h.kap.appendChild(m); }
          const [mx, my] = this._px(h.isaret[0], h.isaret[1], h.z);
          m.style.left = (mx - sol) + "px"; m.style.top = (my - ust) + "px";
        } else if (m) m.remove();
      },
      _zoom(h, d) { h.z = Math.max(2, Math.min(19, h.z + d)); this._ciz(h); },
      _bagla(h) {
        const k = h.kap; let surukle = null, sikistir = null;
        const konum = (e) => { const r = k.getBoundingClientRect(); return [e.clientX - r.left, e.clientY - r.top]; };
        k.addEventListener("pointerdown", (e) => {
          k.setPointerCapture(e.pointerId); h.dok.set(e.pointerId, konum(e));
          if (h.dok.size === 1) surukle = { p: konum(e), lat: h.lat, lon: h.lon, hareket: false, zaman: performance.now() };
          if (h.dok.size === 2) { const [a, b] = [...h.dok.values()]; sikistir = Math.hypot(a[0] - b[0], a[1] - b[1]); surukle = null; }
        });
        k.addEventListener("pointermove", (e) => {
          if (!h.dok.has(e.pointerId)) return;
          h.dok.set(e.pointerId, konum(e));
          if (sikistir && h.dok.size === 2) {
            const [a, b] = [...h.dok.values()], m = Math.hypot(a[0] - b[0], a[1] - b[1]);
            if (m / sikistir > 1.35) { this._zoom(h, 1); sikistir = m; } else if (sikistir / m > 1.35) { this._zoom(h, -1); sikistir = m; }
            return;
          }
          if (!surukle) return;
          const p = konum(e), dx = p[0] - surukle.p[0], dy = p[1] - surukle.p[1];
          if (Math.abs(dx) + Math.abs(dy) > 6) surukle.hareket = true;
          if (!surukle.hareket) return;
          const [cx, cy] = this._px(surukle.lat, surukle.lon, h.z);
          [h.lat, h.lon] = this._ll(cx - dx, cy - dy, h.z);
          this._ciz(h);
        });
        const birak = (e) => {
          h.dok.delete(e.pointerId);
          if (h.dok.size < 2) sikistir = null;
          if (surukle && !surukle.hareket && performance.now() - surukle.zaman < 400) {
            const p = konum(e), W = k.clientWidth, H = k.clientHeight, [cx, cy] = this._px(h.lat, h.lon, h.z);
            const [lat, lon] = this._ll(cx - W / 2 + p[0], cy - H / 2 + p[1], h.z);
            h.isaret = [lat, lon]; this._ciz(h);
            if (h.net) h.net.invokeMethodAsync("HaritadanSecildi", lat, lon).catch(() => { });
          }
          if (h.dok.size === 0) surukle = null;
        };
        k.addEventListener("pointerup", birak); k.addEventListener("pointercancel", birak);
        k.addEventListener("wheel", (e) => { e.preventDefault(); this._zoom(h, e.deltaY < 0 ? 1 : -1); }, { passive: false });
        new ResizeObserver(() => this._ciz(h)).observe(k);
      }
    }
  };
})();
