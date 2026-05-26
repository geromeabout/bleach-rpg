namespace bleach_rpg.Models;
public class PlayerData
{
    public string playerName;
    public FactionType faction;
    public FactionType previousFaction;
    public string fullbringObjectName = "";
    public ReiatsuRank currentRank = ReiatsuRank.Human;
    public int weeklyEventWins;
    public int reiatsuLevel = 1;

    [Header("Shinigami")]
    public string zanpakutoName = "";
    public bool hasBankai = false;

    [Header("Arrancar")]
    public int espadaRank = 0;
    public string resurreccionName = "";
    public bool hasSegundaEtapa = false;
    [Header("Quincy")]
    public string schriftLetter ="";
    public string schriftAbilityName = "";
    public bool hasVollstandig = false;

    [Header("Fullbringer")]
    public string fullbringObjectNameActive = "";
    public string fullbringType="";

    [Header("Soul King Status")]
    public bool isLegend = false;
    public string soulKingTitle = "";

    [Header("Shared Trackers")]
    public float hollowInfluence = 0f;
    public float quincyHeritage = 0f;
    public Playstyle playstyle = Playstyle.Balanced;
    public int totalDamageDealt;
    public int totalHealingDone;
}