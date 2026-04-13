INSERT INTO "Company" ("Id", "Name", "Logo", "Floor", "Info", "Email", "Phone", "Map")
SELECT
    (
        substr(md5(v."Name"), 1, 8)
        || '-'
        || substr(md5(v."Name"), 9, 4)
        || '-'
        || substr(md5(v."Name"), 13, 4)
        || '-'
        || substr(md5(v."Name"), 17, 4)
        || '-'
        || substr(md5(v."Name"), 21, 12)
    )::uuid,
    v."Name",
    v."Logo",
    v."Floor",
    v."Info",
    v."Email",
    v."Phone",
    v."Map"
FROM (
    VALUES
        ('Bekk og Bruse Kommunikasjon', 'images/logos/bekkogbruse.png', '3 etg', 'Heis opp i 3 etg. Gå rett frem og til venstre.', 'tirill@bekkogbruse.no', '977 12 215', 'images/maps/bekkogbruse.png'),
        ('Berg Allum', 'images/logos/bergallum.png', '1,5 etg', 'Gå rett frem. Ta trapp opp ved heisen.', 'post@bergallum.no', '982 66 334', 'images/maps/bergallum.png'),
        ('Biodata', 'images/logos/InfoScreen.png', '2 etg', 'Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.', 'dag-viggo.benjaminsen@storaenso.com', '913 64 544', 'images/maps/biodata.png'),
        ('Calu Invest', 'images/logos/InfoScreen.png', '1,5 etg', 'Gå rett frem. Ta trapp opp ved heisen.', 'cato@calu.no', '416 01 838', 'images/maps/Caluinvest.png'),
        ('Centrum Reisebyrå / Bennett', 'images/logos/centrumreisebyraa.png', '2 etg', 'Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.', 'ostnorge@bennettnorway.no', '214 99 120', 'images/maps/bennett.png'),
        ('Dafa Norge', 'images/logos/dafa.png', '3 etg', 'Heis opp i 3 etg. Gå rett frem og til venstre.', 'dafa@dafa.no', '482 09 900', 'images/maps/dafanorge.png'),
        ('Det Norske Meieri', 'images/logos/InfoScreen.png', '3 etg', 'Heis opp i 3 etg. Gå rett frem og til venstre.', 'christopher@macai.no', '00000000', 'images/maps/dnm.png'),
        ('Elden Advokatfirma', 'images/logos/elden.jpg', '3 etg', 'Heis opp i 3 etg. Resepsjon i enden av gangen.', 'sandefjord@elden.no', '335 03 870', 'images/maps/elden.png'),
        ('Elevate People', 'images/logos/elevatepeople.png', '1 etg', 'Ta til høyre.', 'post@elevatepeople.no', '922 59 250', 'images/maps/ElevatePeopleAS.png'),
        ('Enfinity', 'images/logos/enfinity.jpg', '2 etg', 'Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg. Eller heis høyre side.', 'post@enfinity.no', '454 85 700', 'images/maps/enfinity.png'),
        ('Execu Lederutvikling', 'images/logos/execu.png', '3 etg', 'Heis opp i 3 etg. Gå rett frem og til venstre.', 'ellen@execu.no', '915 53 230', 'images/maps/execu.png'),
        ('Intertek Inspection Services Scandinavia', 'images/logos/intertek.png', '2 etg', 'Gå rett til høyre. Ta trappen opp i 2 etg. Til høyre i 2 etg.', 'inspection.scandinavia@intertek.com', '334 20 040', 'images/maps/intertek.png'),
        ('AGR', 'images/logos/AGR_logo_svg.svg', '1,5 etg', 'Gå rett frem. Ta trapp opp ved heisen, og deretter rett frem.', 'missing@email.com', '913 43 571', 'images/maps/agr.png'),
        ('Ly Forsikring', 'images/logos/lyforsikring.jpg', '2 etg', 'Gå rett til høyre. Ta trappen opp i 2 etg. Til høyre i 2 etg.', 'kma@lyforsikring.no', '901 55 959', 'images/maps/LYforsikring.png'),
        ('Medivox', 'images/logos/medivox.png', '2 etg', 'Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.', 'post@medivox.ai', '332 21 277', 'images/maps/medivox.png'),
        ('Novus Råd og Regnskap', 'images/logos/Novus.png', '1 etg', 'Ta til høyre.', 'stian@novusregnskap.no', '902 70 101', 'images/maps/Novusraadogregnskap.png'),
        ('Overlock Development', 'images/logos/overclock.jpg', '3 etg', 'Heis opp i 3 etg. Gå rett frem og til venstre.', 'anders@overlock.dev', '930 09 123', 'images/maps/overclock.png'),
        ('Park Spa', 'images/logos/InfoScreen.png', 'Kjeller', 'Ta til høyre. Trapp ned i kjelleren.', 'irene@park-spa.no', '934 29 580', 'images/maps/parkspa.png'),
        ('Proqode', 'images/logos/proqode.png', '3 etg', 'Heis opp i 3 etg. Gå rett frem og til venstre.', 'post@proqode.net', '415 69 676', 'images/maps/proqode.png'),
        ('Prospect Finder', 'images/logos/prospectfinder.jpg', '2 etg', 'Heis opp. Velg 2 etg på venstre side i heisen.', 'kontakt@prospectfinder.ai', '905 18 300', 'images/maps/prospectfinder.png'),
        ('Sandefjord Byen Vår', 'images/logos/sandefjordbyenvar.jpg', '1 etg', 'Ta til høyre.', 'post@sfjbv.no', '414 63 674', 'images/maps/sandefjordbyenvar.png'),
        ('Stora Enso Skog / Biodata', 'images/logos/storaenso.jpg', '2 etg', 'Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.', 'dag-viggo.benjaminsen@storaenso.com', '913 64 544', 'images/maps/biodata.png'),
        ('Telemark Kompetanse og Digidrift', 'images/logos/telemark.png', '2 etg', 'Heis opp. Velg 2 etg på venstre side i heisen.', 'kristine@tkas.no', '403 87 879', 'images/maps/digidriftogtelemark.png')
) AS v("Name", "Logo", "Floor", "Info", "Email", "Phone", "Map")
WHERE NOT EXISTS (
    SELECT 1
    FROM "Company" c
    WHERE c."Name" = v."Name"
);
