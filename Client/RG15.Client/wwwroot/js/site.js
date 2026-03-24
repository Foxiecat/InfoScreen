// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// TODO: Remove when info is no longer needed to look at. (hardCodedFirmaer is not actually used in the Client or the Api at all)
const hardCodedFirmaer = [
  {
    navn: "Bekk og Bruse Kommunikasjon",
    logo: "gfx/logo/bekkogbruse.png",
    etasje: "3 etg",
    info: "Heis opp i 3 etg. Gå rett frem og til venstre.",
    kontakt: "tirill@bekkogbruse.no",
    telefon: "977 12 215",
    kart: "gfx/companies/bekkogbruse.png",
  },
  {
    navn: "Berg Allum",
    logo: "gfx/logo/bergallum.png",
    etasje: "1,5 etg",
    info: "Gå rett frem. Ta trapp opp ved heisen.",
    kontakt: "post@bergallum.no",
    telefon: "982 66 334",
    kart: "gfx/companies/bergallum.png",
  },
  {
    navn: "Biodata",
    logo: "gfx/logo/RG15.png",
    etasje: "2 etg",
    info: "Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.",
    kontakt: "dag-viggo.benjaminsen@storaenso.com",
    telefon: "913 64 544",
    kart: "gfx/companies/biodata.png",
  },
  {
    navn: "Calu Invest",
    logo: "gfx/logo/RG15.png",
    etasje: "1,5 etg",
    info: "Gå rett frem. Ta trapp opp ved heisen.",
    kontakt: "cato@calu.no",
    telefon: "416 01 838",
    kart: "gfx/companies/caluinvest.png",
  },
  {
    navn: "Centrum Reisebyrå / Bennett",
    logo: "gfx/logo/centrumreisebyraa.png",
    etasje: "2 etg",
    info: "Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.",
    kontakt: "ostnorge@bennettnorway.no",
    telefon: "214 99 120",
    kart: "gfx/companies/bennett.png",
  },
  {
    navn: "Dafa Norge",
    logo: "gfx/logo/dafa.png",
    etasje: "3 etg",
    info: "Heis opp i 3 etg. Gå rett frem og til venstre.",
    kontakt: "dafa@dafa.no",
    telefon: "482 09 900",
    kart: "gfx/companies/dafanorge.png",
  },
  {
    navn: "Det Norske Meieri",
    logo: "gfx/logo/RG15.png",
    etasje: "3 etg",
    info: "Heis opp i 3 etg. Gå rett frem og til venstre.",
    kontakt: "christopher@macai.no",
    telefon: "",
    kart: "gfx/companies/dnm.png",
  },
  {
    navn: "Elden Advokatfirma",
    logo: "gfx/logo/elden.jpg",
    etasje: "3 etg",
    info: "Heis opp i 3 etg. Resepsjon i enden av gangen.",
    kontakt: "sandefjord@elden.no",
    telefon: "335 03 870",
    kart: "gfx/companies/elden.png",
  },
  {
    navn: "Elevate People",
    logo: "gfx/logo/elevatepeople.png",
    etasje: "1 etg",
    info: "Ta til høyre.",
    kontakt: "post@elevatepeople.no",
    telefon: "922 59 250",
    kart: "gfx/companies/ElevatePeopleAS.png",
  },
  {
    navn: "Enfinity",
    logo: "gfx/logo/enfinity.jpg",
    etasje: "2 etg",
    info: "Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg. Eller heis høyre side.",
    kontakt: "post@enfinity.no",
    telefon: "454 85 700",
    kart: "gfx/companies/enfinity.png",
  },
  {
    navn: "Execu Lederutvikling",
    logo: "gfx/logo/execu.png",
    etasje: "3 etg",
    info: "Heis opp i 3 etg. Gå rett frem og til venstre.",
    kontakt: "ellen@execu.no",
    telefon: "915 53 230",
    kart: "gfx/companies/execu.png",
  },
  //{
  //    navn: "Foin",
  //    logo: "gfx/logo/RG15.png",
  //    etasje: "2 etg",
  //    info: "Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.",
  //    kontakt: "beate@foin.no",
  //    telefon: "932 35 569",
  //    kart: "gfx/companies/foin.png"
  //},
  {
    navn: "Intertek Inspection Services Scandinavia",
    logo: "gfx/logo/intertek.png",
    etasje: "2 etg",
    info: "Gå rett til høyre. Ta trappen opp i 2 etg. Til høyre i 2 etg.",
    kontakt: "inspection.scandinavia@intertek.com",
    telefon: "334 20 040",
    kart: "gfx/companies/intertek.png",
  },
  {
    navn: "AGR",
    logo: "gfx/logo/AGR_logo_svg.svg",
    etasje: "1,5 etg",
    info: "Gå rett frem. Ta trapp opp ved heisen, og deretter rett frem.",
    kontakt: "",
    telefon: "913 43 571",
    kart: "gfx/companies/agr.png",
  },
  //{
  //    navn: "Kenson",
  //    logo: "gfx/logo/RG15.png",
  //    etasje: "3 etg",
  //    info: "Heis opp i 3 etg. Gå rett frem og til venstre.",
  //    kontakt: "",
  //    telefon: "",
  //    kart: "img/kart24.png"
  //},
  {
    navn: "Ly Forsikring",
    logo: "gfx/logo/lyforsikring.jpg",
    etasje: "2 etg",
    info: "Gå rett til høyre. Ta trappen opp i 2 etg. Til høyre i 2 etg.",
    kontakt: "kma@lyforsikring.no | lf@lyforsikring.no",
    telefon: "901 55 959, Ken Magne Amundsen | 971 88 550, Lars Freberg",
    kart: "gfx/companies/LYforsikring.png",
  },
  {
    navn: "Medivox",
    logo: "gfx/logo/medivox.png",
    etasje: "2 etg",
    info: "Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.",
    kontakt: "post@medivox.ai",
    telefon: "332 21 277",
    kart: "gfx/companies/medivox.png",
  },
  {
    navn: "Novus Råd og Regnskap",
    logo: "gfx/logo/Novus.png",
    etasje: "1 etg",
    info: "Ta til høyre.",
    kontakt: "stian@novusregnskap.no",
    telefon: "902 70 101",
    kart: "gfx/companies/Novusraadogregnskap.png",
  },
  {
    navn: "Overlock Development",
    logo: "gfx/logo/overclock.jpg",
    etasje: "3 etg",
    info: "Heis opp i 3 etg. Gå rett frem og til venstre.",
    kontakt: "anders@overlock.dev",
    telefon: "930 09 123",
    kart: "gfx/companies/overclock.png",
  },
  {
    navn: "Park Spa",
    logo: "gfx/logo/RG15.png",
    etasje: "Kjeller",
    info: "Ta til høyre. Trapp ned i kjelleren.",
    kontakt: "irene@park-spa.no",
    telefon: "934 29 580",
    kart: "gfx/companies/parkspa.png",
  },
  {
    navn: "Proqode",
    logo: "gfx/logo/proqode.png",
    etasje: "3 etg",
    info: "Heis opp i 3 etg. Gå rett frem og til venstre.",
    kontakt: "post@proqode.net",
    telefon: "415 69 676",
    kart: "gfx/companies/proqode.png",
  },
  {
    navn: "Prospect Finder",
    logo: "gfx/logo/prospectfinder.jpg",
    etasje: "2 etg",
    info: "Heis opp. Velg 2 etg på venstre side i heisen.",
    kontakt: "kontakt@prospectfinder.ai",
    telefon: "905 18 300",
    kart: "gfx/companies/prospectfinder.png",
  },
  {
    navn: "Sandefjord Byen Vår",
    logo: "gfx/logo/sandefjordbyenvar.jpg",
    etasje: "1 etg",
    info: "Ta til høyre.",
    kontakt: "post@sfjbv.no",
    telefon: "414 63 674",
    kart: "gfx/companies/sandefjordbyenvar.png",
  },
  {
    navn: "Stora Enso Skog / Biodata",
    logo: "gfx/logo/storaenso.jpg",
    etasje: "2 etg",
    info: "Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.",
    kontakt: "dag-viggo.benjaminsen@storaenso.com",
    telefon: "913 64 544",
    kart: "gfx/companies/biodata.png",
  },
  {
    navn: "Telemark Kompetanse og Digidrift",
    logo: "gfx/logo/telemark.png",
    etasje: "2 etg",
    info: "Heis opp. Velg 2 etg på venstre side i heisen.",
    kontakt: "kristine@tkas.no",
    telefon: "403 87 879",
    kart: "gfx/companies/digidriftogtelemark.png",
  },
];
let firmaer = [];
const baseUrl = "http://localhost:5051/api";

async function loadFirmaer() {
  try {
    const response = await fetch(`${baseUrl}/Firma`);
    if (response.ok) {
      const companies = await response.json();
      firmaer = companies.map((c) => ({
        id: c.id,
        navn: c.navn,
        logo: `${baseUrl}/Firma/${c.id}/logo`,
        etasje: c.etasje,
        info: c.info,
        kontakt: c.epost,
        telefon: c.telefon,
        kart: `${baseUrl}/Firma/${c.id}/kart`,
      }));
      sokFirma("");
    } else {
      console.error("Failed to load firmaene");
      document.getElementById("firmaContainer").innerHTML =
        "<p>Kunne ikke laste firmaene. Prøv igjen senere.</p>";
    }
  } catch (error) {
    console.error("Error loading firmaene:", error);
    document.getElementById("firmaContainer").innerHTML =
      "<p>Kunne ikke laste firmaene. Prøv igjen senere.</p>";
  }
}

function visSkjerm(id) {
  document
    .querySelectorAll(".screen")
    .forEach((el) => el.classList.remove("active"));
  document.getElementById(id).classList.add("active");

  const slider = document.getElementById("slider");
  if (slider) slider.style.display = id === "hjem" ? "block" : "none";
}

function sokFirma(sok) {
  const container = document.getElementById("firmaContainer");
  container.innerHTML = "";
  firmaer
    .filter((f) => f.navn.toLowerCase().includes(sok.toLowerCase()))
    .forEach(visKort);
}

function visKort(firma) {
  const el = document.createElement("div");
  el.className = "firmakort";
  el.innerHTML = `
        <img src="${firma.logo}" class="kort-logo" />
        <div>
            <strong>${firma.navn}</strong><br>
            Etasje: ${firma.etasje}
        </div>`;
  el.onclick = () => visFirmainfo(firma);
  document.getElementById("firmaContainer").appendChild(el);
}

function visFirmainfo(firma) {
  document.getElementById("firmanavn").textContent = firma.navn;
  document.getElementById("info").innerHTML =
    `<strong>Etasje:</strong> ${firma.etasje}. ${firma.info}`;
  document.getElementById("kontakt").innerHTML =
    `<strong>E-post:</strong> ${firma.kontakt}`;
  document.getElementById("telefon").innerHTML =
    `<strong>Telefon (+47):</strong> ${firma.telefon}`;
  document.getElementById("firmalogo").src = firma.logo;
  document.getElementById("firmakart").src = firma.kart;
  document.getElementById("firmaNavnHidden").value = firma.navn;
  visSkjerm("firmainfo");
}

window.onload = () => {
  loadFirmaer();
  let index = 0;
  const slides = document.getElementById("slides");
  const slideWidth = 710;

  setInterval(() => {
    index = (index + 1) % slides.children.length;
    slides.style.transform = `translateX(-${index * slideWidth}px)`;
  }, 3000);
};

document.addEventListener("DOMContentLoaded", () => {
  const form = document.getElementById("kontaktSkjema");
  if (!form) return;

  form.addEventListener("submit", async function (e) {
    e.preventDefault();

    const data = {
      navn: form.navn.value,
      epost: form.epost.value,
      telefon: form.telefon.value,
      melding: form.melding.value,
      firmaNavn: form.firmaNavn.value,
    };

    const response = await fetch("/api/bookings", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
    });

    if (response.ok) {
      form.reset();
      document.getElementById("bekreftelse").style.display = "block";
      document.getElementById("feilmelding").style.display = "none";
    } else {
      document.getElementById("feilmelding").style.display = "block";
      document.getElementById("bekreftelse").style.display = "none";
    }
  });
});

function tilbakeFraBooking() {
  document.getElementById("kontaktSkjema").reset();
  document.getElementById("bekreftelse").style.display = "none";
  document.getElementById("feilmelding").style.display = "none";
  visSkjerm("firmainfo");
}
