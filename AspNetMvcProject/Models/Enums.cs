namespace AspNetMvcProject.Models
{
    public enum VakfikebirDurum
    {
        Annem = 1,
        Babam = 2,
        Ikiside = 3,
        VakfikebirliDegilim = 4
    }

    public enum Sinif
    {
        Hazirlik = 1,
        Birinci = 2,
        Ikinci = 3,
        Ucuncu = 4,
        Dorduncu = 5,
        Besinci = 6,
        Altinci = 7,
        YuksekLisans = 8,
        ArtikYil = 9,
        Diger = 10
    }

    public enum NotOrtalamaDurum
    {
        YeniKazandim = 1,
        Diger = 2
    }

    public enum SinifTekrarDurum
    {
        Evet = 1,
        Hayir = 2,
        Diger = 3
    }

    public enum EvDurum
    {
        OturdugunuzEvBizim = 1,
        BirdenFazlaEvimizVar = 2,
        Kira = 3,
        Lojman = 4
    }

    public enum KardesDurum
    {
        Hayir = 1,
        Evet = 2
    }
}