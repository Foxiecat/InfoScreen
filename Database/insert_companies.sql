SET NOCOUNT ON;

IF OBJECT_ID(N'dbo.Company', N'U') IS NULL
BEGIN
    RETURN;
END;

MERGE [Company] AS target
USING (
    VALUES
        (N'Bekk og Bruse Kommunikasjon', N'images/logos/bekkogbruse.png', N'3 etg', N'Heis opp i 3 etg. Gå rett frem og til venstre.', N'tirill@bekkogbruse.no', N'977 12 215', N'images/maps/bekkogbruse.png'),
        (N'Berg Allum', N'images/logos/bergallum.png', N'1,5 etg', N'Gå rett frem. Ta trapp opp ved heisen.', N'post@bergallum.no', N'982 66 334', N'images/maps/bergallum.png'),
        (N'Biodata', N'images/logos/InfoScreen.png', N'2 etg', N'Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.', N'dag-viggo.benjaminsen@storaenso.com', N'913 64 544', N'images/maps/biodata.png'),
        (N'Calu Invest', N'images/logos/InfoScreen.png', N'1,5 etg', N'Gå rett frem. Ta trapp opp ved heisen.', N'cato@calu.no', N'416 01 838', N'images/maps/Caluinvest.png'),
        (N'Centrum Reisebyrå / Bennett', N'images/logos/centrumreisebyraa.png', N'2 etg', N'Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.', N'ostnorge@bennettnorway.no', N'214 99 120', N'images/maps/bennett.png'),
        (N'Dafa Norge', N'images/logos/dafa.png', N'3 etg', N'Heis opp i 3 etg. Gå rett frem og til venstre.', N'dafa@dafa.no', N'482 09 900', N'images/maps/dafanorge.png'),
        (N'Det Norske Meieri', N'images/logos/InfoScreen.png', N'3 etg', N'Heis opp i 3 etg. Gå rett frem og til venstre.', N'christopher@macai.no', N'00000000', N'images/maps/dnm.png'),
        (N'Elden Advokatfirma', N'images/logos/elden.jpg', N'3 etg', N'Heis opp i 3 etg. Resepsjon i enden av gangen.', N'sandefjord@elden.no', N'335 03 870', N'images/maps/elden.png'),
        (N'Elevate People', N'images/logos/elevatepeople.png', N'1 etg', N'Ta til høyre.', N'post@elevatepeople.no', N'922 59 250', N'images/maps/ElevatePeopleAS.png'),
        (N'Enfinity', N'images/logos/enfinity.jpg', N'2 etg', N'Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg. Eller heis høyre side.', N'post@enfinity.no', N'454 85 700', N'images/maps/enfinity.png'),
        (N'Execu Lederutvikling', N'images/logos/execu.png', N'3 etg', N'Heis opp i 3 etg. Gå rett frem og til venstre.', N'ellen@execu.no', N'915 53 230', N'images/maps/execu.png'),
        (N'Intertek Inspection Services Scandinavia', N'images/logos/intertek.png', N'2 etg', N'Gå rett til høyre. Ta trappen opp i 2 etg. Til høyre i 2 etg.', N'inspection.scandinavia@intertek.com', N'334 20 040', N'images/maps/intertek.png'),
        (N'AGR', N'images/logos/AGR_logo_svg.svg', N'1,5 etg', N'Gå rett frem. Ta trapp opp ved heisen, og deretter rett frem.', N'missing@email.com', N'913 43 571', N'images/maps/agr.png'),
        (N'Ly Forsikring', N'images/logos/lyforsikring.jpg', N'2 etg', N'Gå rett til høyre. Ta trappen opp i 2 etg. Til høyre i 2 etg.', N'kma@lyforsikring.no', N'901 55 959', N'images/maps/LYforsikring.png'),
        (N'Medivox', N'images/logos/medivox.png', N'2 etg', N'Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.', N'post@medivox.ai', N'332 21 277', N'images/maps/medivox.png'),
        (N'Novus Råd og Regnskap', N'images/logos/Novus.png', N'1 etg', N'Ta til høyre.', N'stian@novusregnskap.no', N'902 70 101', N'images/maps/Novusraadogregnskap.png'),
        (N'Overlock Development', N'images/logos/overclock.jpg', N'3 etg', N'Heis opp i 3 etg. Gå rett frem og til venstre.', N'anders@overlock.dev', N'930 09 123', N'images/maps/overclock.png'),
        (N'Park Spa', N'images/logos/InfoScreen.png', N'Kjeller', N'Ta til høyre. Trapp ned i kjelleren.', N'irene@park-spa.no', N'934 29 580', N'images/maps/parkspa.png'),
        (N'Proqode', N'images/logos/proqode.png', N'3 etg', N'Heis opp i 3 etg. Gå rett frem og til venstre.', N'post@proqode.net', N'415 69 676', N'images/maps/proqode.png'),
        (N'Prospect Finder', N'images/logos/prospectfinder.jpg', N'2 etg', N'Heis opp. Velg 2 etg på venstre side i heisen.', N'kontakt@prospectfinder.ai', N'905 18 300', N'images/maps/prospectfinder.png'),
        (N'Sandefjord Byen Vår', N'images/logos/sandefjordbyenvar.jpg', N'1 etg', N'Ta til høyre.', N'post@sfjbv.no', N'414 63 674', N'images/maps/sandefjordbyenvar.png'),
        (N'Stora Enso Skog / Biodata', N'images/logos/storaenso.jpg', N'2 etg', N'Gå rett til høyre. Ta trappen opp i 2 etg. Til venstre i 2 etg.', N'dag-viggo.benjaminsen@storaenso.com', N'913 64 544', N'images/maps/biodata.png'),
        (N'Telemark Kompetanse og Digidrift', N'images/logos/telemark.png', N'2 etg', N'Heis opp. Velg 2 etg på venstre side i heisen.', N'kristine@tkas.no', N'403 87 879', N'images/maps/digidriftogtelemark.png')
) AS source ([Name], [Logo], [Floor], [Info], [Email], [Phone], [Map])
    ON target.[Name] = source.[Name]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Id], [Name], [Logo], [Floor], [Info], [Email], [Phone], [Map])
    VALUES (NEWID(), source.[Name], source.[Logo], source.[Floor], source.[Info], source.[Email], source.[Phone], source.[Map]);
