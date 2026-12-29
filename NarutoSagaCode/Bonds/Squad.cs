namespace NarutoSaga.NarutoSagaCode.Bonds;

/// <summary>小队标签. Cards with a squad can form Bonds. Basic and tailed beast cards have none.</summary>
public enum Squad
{
    None = 0,
    // Konoha (木叶系)
    Team7 = 1,
    Team10 = 2,
    Team8 = 3,
    TeamGuy = 4,
    Hokage = 5,
    // Rogue (叛忍系)
    Akatsuki = 10,
    Sound = 11,
    MistRogue = 12,
    Taka = 13,
    // Neutral (中立系)
    Sannin = 20,
    SandSiblings = 21,
    Cloud = 22,
}

/// <summary>阵营. Konoha and Rogue bonds are mutually exclusive; Neutral bonds go with either.</summary>
public enum Faction
{
    None = 0,
    Konoha = 1,
    Rogue = 2,
    Neutral = 3,
}

/// <summary>
/// 羁绊类型. Stored as an int on deck cards.
/// Pair: two cards of the same squad, of different characters. Mentor/Partner/JinchurikiPartner: the specified cross-squad pairs.
/// Trio: an upgraded Pair plus a third trio member.
/// </summary>
public enum BondKind
{
    None = 0,
    Pair = 1,
    Mentor = 2,
    Partner = 3,
    JinchurikiPartner = 4,
    Trio = 5,
}

/// <summary>The character (人物) on a card. Trios need three different characters.</summary>
public enum Shinobi
{
    None = 0,
    Protagonist,
    // Team 7
    Naruto, Sasuke, Sakura, Kakashi,
    // Team 10
    Shikamaru, Ino, Choji,
    // Team 8
    Hinata, Kiba, Shino, Kurenai,
    // Team Guy
    Lee, Neji, Tenten, Guy,
    // Hokage
    Hashirama, Tobirama, Hiruzen, Minato,
    // Akatsuki
    Nagato, Konan, Yahiko, Itachi, Kisame, Deidara, Sasori, Hidan, Kakuzu, Obito, Madara,
    // Sound
    Orochimaru, Kabuto, Kimimaro, Tayuya,
    // Mist rogues
    Zabuza, Haku,
    // Taka
    Suigetsu, Karin, Jugo,
    // Sannin
    Jiraiya, Tsunade,
    // Sand siblings
    Gaara, Temari, Kankuro,
    // Cloud
    Raikage, KillerBee, Darui,
}