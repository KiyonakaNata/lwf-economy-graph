// LWF Economy Graph — アイコンの代表色（自動生成）
//
// 自動生成。**手で編集しないこと**（作り直すと消える）。
//
// 実機でテクスチャの画素を読むには isReadable が要り、ゲームの絵は false なので、
// アイコンの代表色は先に求めて焼き込んである。
// レシピは「そのレシピが作る物」の絵から取っている（ゲーム内のアイコンの引き方と同じ）。

using System;
using System.Collections.Generic;
using UnityEngine;

namespace LwfEconomyGraph
{
    /// <summary>アイコンの代表色。無いIDは呼び出し側の既定色に落ちる。</summary>
    internal static class ChartColors
    {
        private static Dictionary<string, Color> _map;

        internal static bool TryGet(string id, out Color color)
        {
            color = Color.white;
            if (string.IsNullOrEmpty(id)) { return false; }
            if (_map == null) { Build(); }
            return _map.TryGetValue(id, out color);
        }

        private static void Build()
        {
            _map = new Dictionary<string, Color>(Ids.Length, StringComparer.Ordinal);
            for (int i = 0; i < Ids.Length; i++)
            {
                uint packed = Rgb[i];
                _map[Ids[i]] = new Color(
                    ((packed >> 16) & 0xFF) / 255f,
                    ((packed >> 8) & 0xFF) / 255f,
                    (packed & 0xFF) / 255f,
                    1f);
            }
        }

        private static readonly string[] Ids = new string[]
        {
            "Adamantite",
            "AddPortalServe",
            "All",
            "AllCritByTime",
            "Amethyst",
            "Ash",
            "BuffGemMagic",
            "CancelGetFam",
            "CaretakerCraftCount",
            "CaretakerDebugLemon",   // Lemon の絵から
            "CaretakerDebugLemonade",   // Lemonade の絵から
            "CaretakerDebugSoup",   // ServedSalt の絵から
            "Cash",
            "CashByLandTime",
            "ChainExplosion",   // DestructionIncome の絵から
            "Chemical",
            "Cinnabar",
            "ClonePlant",   // 交配 - 植物（木の印）
            "CloneRock",   // 交配 - 鉱物（岩の印）
            "CloneSafe",   // 交配 - 金庫（金庫の印）
            "Cobalt",
            "Coin",
            "Compost",
            "Construction",
            "ConsumeFarmer",
            "ConsumeHarvestable",
            "ConvertOnRAllFuel",
            "Conveyor2Supplies",
            "ConveyorSpeedByTime",
            "ConveyorSupplies",
            "Crafter",   // Summon-Crafter の絵から
            "CrimeContract",
            "Debug1",   // Orichalcum の絵から
            "Debug2",   // Pickaxe の絵から
            "Debug3",   // Lye の絵から
            "Debug4",   // Coin の絵から
            "Debug5",   // MagicChunk の絵から
            "DestructionIncome",
            "FakeCoin",
            "FakeStamp",
            "FamIncome",
            "Farmer",   // Summon-Farmer の絵から
            "FasterOrder",
            "Fertilizer",
            "FertilizerFree",
            "FreeChemical",   // Chemical の絵から
            "FreeLand",
            "FreeLandSupplies",
            "FreeOrder",
            "Fuel",
            "GemPowder",
            "Gold",
            "GoldOre",
            "Grocery",
            "Gunpowder",
            "HDAStamp",
            "HarvestableSale",   // Cash の絵から
            "Hourglass",
            "IntervalChemical",
            "IntervalCrafter",
            "IntervalFarmer",
            "IntervalFuel",
            "IntervalGrocery",
            "IntervalMagic",
            "IntervalSmelter",
            "IntervalSummoner",
            "IntervalTransporter",
            "IntervalWorker",
            "Iron",
            "IronOre",
            "Jade",
            "Lemon",
            "Lemonade",
            "LoseTransportSpeed",
            "Luxury",
            "Lye",
            "Magic",
            "MagicChunk",
            "MagicToCash",   // Coin の絵から
            "Meat",
            "MeatSummoner",   // Meat の絵から
            "Mercury",
            "MinePlant",
            "MineRock",
            "MineSafe",
            "Monitoring",
            "MostFam",
            "Mushroom",
            "Mythril",
            "Nitro",
            "Oil",
            "Olive",
            "OnCloneRefundRock",
            "OnCloneRefundSafe",
            "OnConsumeFarmerConveyor",
            "OnCraftBackItem",
            "OnDeliveryPatronResources",
            "OnGetFam3Splitter",
            "OnGetFamGrocery",
            "OnOpenSafeCash",
            "OnPurchaseFam3",
            "OnPurchasePortal",
            "OnPurchaseSafe3",
            "OnPurchaseTag1",
            "OnPurchaseTag6",
            "OnPurchaseTelephone",
            "OnServeFreeOrder",
            "OrderTag6ByAll",
            "Orichalcum",
            "Pickaxe",
            "ReduceSkillCost",
            "RelicAddConsumeCobaltRuby",
            "RelicAllSmelter",
            "RelicAmethyst",
            "RelicCobalt",
            "RelicCritCash",
            "RelicJade",
            "RelicLye",
            "RelicOrderTag1",
            "RelicOrderTag6",
            "RelicRepaymentTag4",
            "RelicRuby",
            "RelicTag2X10",
            "RelicTag3X10",
            "RelicTag6X10",
            "RepaymentLoseCash",
            "RoyalStraightFlush",   // Mythril の絵から
            "Ruby",
            "Safe",
            "SaleGrocery",
            "Salt",
            "SellAllHarvestablePact",   // 絶頂（アスモデウスの顔）
            "ServeIron",   // Iron の絵から
            "ServeLemon",   // Lemonade の絵から
            "ServeMeat",   // Meat の絵から
            "ServeMushroom",   // ServedMushroom の絵から
            "ServeOlive",   // ServedOlive の絵から
            "ServeSalt",   // ServedSalt の絵から
            "ServeSteak",   // Steak の絵から
            "ServeWax",   // はちみつ（ServedWax の絵）
            "ServedMushroom",
            "ServedOlive",
            "ServedSalt",
            "ServedWax",
            "SetAllPriceTag4",   // 独占（マモンの顔）
            "SingleDirectionMining",
            "Smelter",   // Summon-Smelter の絵から
            "SmelterSpeedByTime",
            "Smuggling",
            "Soda",
            "Splitter",   // Summon-Splitter の絵から
            "Stamp",
            "Steak",
            "Sulfur",
            "Summon-Caretaker",
            "Summon-Conveyor",
            "Summon-Conveyor2",
            "Summon-Crafter",
            "Summon-Farmer",
            "Summon-Smelter",
            "Summon-Splitter",
            "Summon-Splitter2",
            "Summon-Summoner",
            "Summon-Transporter",
            "Summon-TransporterExit",
            "Summon-Worker",
            "SummonCrafterFromMagicPellet",   // Summon-Crafter の絵から
            "SummonSmelterFromMagicPellet",   // Summon-Smelter の絵から
            "SummonTransporterFromMagicPellet",   // Summon-Transporter の絵から
            "SummonWorkerFromMagicPellet",   // Summon-Worker の絵から
            "Summoner",   // Summon-Summoner の絵から
            "SummonerSpeed",
            "SusPowder",
            "TradeCrafterAmethystCoin",   // Coin の絵から
            "TradeCrafterAmethystFuelGold",   // Gold の絵から
            "TradeCrafterAmethystWoodGold",   // Gold の絵から
            "TradeCrafterCinnabarFuelSoda",   // Soda の絵から
            "TradeCrafterCinnabarGold",   // Gold の絵から
            "TradeCrafterCobaltFuelMercury",   // Mercury の絵から
            "TradeCrafterCobaltSoda",   // Soda の絵から
            "TradeCrafterCobaltWoodMercury",   // Mercury の絵から
            "TradeCrafterCoinFuelGold",   // Gold の絵から
            "TradeCrafterCoinWoodGold",   // Gold の絵から
            "TradeCrafterComplexCoin",   // Coin の絵から
            "TradeCrafterComplexNitro",   // Nitro の絵から
            "TradeCrafterComplexPickaxe",   // Pickaxe の絵から
            "TradeCrafterComplexSoda",   // Soda の絵から
            "TradeCrafterConstructionSplitter2",   // Summon-Splitter2 の絵から
            "TradeCrafterFuelCoin",   // Coin の絵から
            "TradeCrafterFuelSplitter2",   // Summon-Splitter2 の絵から
            "TradeCrafterGoldOreCoin",   // Coin の絵から
            "TradeCrafterGunpowderFuel",   // Fuel の絵から
            "TradeCrafterIronCoin",   // Coin の絵から
            "TradeCrafterIronOreFuelPickaxe",   // Pickaxe の絵から
            "TradeCrafterIronOreGold",   // Gold の絵から
            "TradeCrafterJadeFuelIron",   // Iron の絵から
            "TradeCrafterJadePickaxe",   // Pickaxe の絵から
            "TradeCrafterJadeWoodIron",   // Iron の絵から
            "TradeCrafterLuxurySplitter2",   // Summon-Splitter2 の絵から
            "TradeCrafterMagicSplitter2",   // Summon-Splitter2 の絵から
            "TradeCrafterNitroFuel",   // Fuel の絵から
            "TradeCrafterOliveFuelGunpowder",   // Gunpowder の絵から
            "TradeCrafterOliveWoodGunpowder",   // Gunpowder の絵から
            "TradeCrafterRubyFuel",   // Fuel の絵から
            "TradeCrafterRubyFuelGunpowder",   // Gunpowder の絵から
            "TradeCrafterRubyNitro",   // Nitro の絵から
            "TradeCrafterRubyWoodGunpowder",   // Gunpowder の絵から
            "TradeCrafterSaltMercury",   // Mercury の絵から
            "TradeCrafterSulfurFuelGunpowder",   // Gunpowder の絵から
            "TradeCrafterSulfurNitro",   // Nitro の絵から
            "TradeCrafterSulfurWoodGunpowder",   // Gunpowder の絵から
            "TradeCrafterWaxFuelGunpowder",   // Gunpowder の絵から
            "TradeCrafterWaxWoodGunpowder",   // Gunpowder の絵から
            "TradeCrafterWoodCoin",   // Coin の絵から
            "TradeCrafterWoodFuel",   // Fuel の絵から
            "TradeCrafterWoodIron",   // Iron の絵から
            "TradeSmelterBlueSoda",   // Soda の絵から
            "TradeSmelterChemicalCinnabar",   // Cinnabar の絵から
            "TradeSmelterChemicalCompost",   // Compost の絵から
            "TradeSmelterChemicalConveyor",   // Summon-Conveyor の絵から
            "TradeSmelterChemicalGemPowder",   // GemPowder の絵から
            "TradeSmelterChemicalLemonade",   // Lemonade の絵から
            "TradeSmelterChemicalLye",   // Lye の絵から
            "TradeSmelterChemicalSalt",   // Salt の絵から
            "TradeSmelterChemicalSulfur",   // Sulfur の絵から
            "TradeSmelterConstructionCompost",   // Compost の絵から
            "TradeSmelterConstructionConveyor",   // Summon-Conveyor の絵から
            "TradeSmelterConstructionGemPowder",   // GemPowder の絵から
            "TradeSmelterConstructionLemonade",   // Lemonade の絵から
            "TradeSmelterConstructionLye",   // Lye の絵から
            "TradeSmelterConstructionSoda",   // Soda の絵から
            "TradeSmelterConveyorLye",   // Lye の絵から
            "TradeSmelterFertilizerCompost",   // Compost の絵から
            "TradeSmelterFertilizerConveyor",   // Summon-Conveyor の絵から
            "TradeSmelterFertilizerGemPowder",   // GemPowder の絵から
            "TradeSmelterFertilizerLemonade",   // Lemonade の絵から
            "TradeSmelterFertilizerLye",   // Lye の絵から
            "TradeSmelterFertilizerSoda",   // Soda の絵から
            "TradeSmelterFromTransporter",   // Summon-Smelter の絵から
            "TradeSmelterFromWorker",   // Summon-Smelter の絵から
            "TradeSmelterFuelCompost",   // Compost の絵から
            "TradeSmelterFuelConveyor",   // Summon-Conveyor の絵から
            "TradeSmelterFuelGemPowder",   // GemPowder の絵から
            "TradeSmelterFuelLemonade",   // Lemonade の絵から
            "TradeSmelterFuelLye",   // Lye の絵から
            "TradeSmelterFuelSoda",   // Soda の絵から
            "TradeSmelterGoldSulfur",   // Sulfur の絵から
            "TradeSmelterGroceryCompost",   // Compost の絵から
            "TradeSmelterGroceryConveyor",   // Summon-Conveyor の絵から
            "TradeSmelterGroceryGemPowder",   // GemPowder の絵から
            "TradeSmelterGroceryLemonade",   // Lemonade の絵から
            "TradeSmelterGroceryLye",   // Lye の絵から
            "TradeSmelterGrocerySoda",   // Soda の絵から
            "TradeSmelterIntervalSmelter",   // IntervalSmelter の絵から
            "TradeSmelterIronOreCinnabar",   // Cinnabar の絵から
            "TradeSmelterIronOreSalt",   // Salt の絵から
            "TradeSmelterLuxuryCompost",   // Compost の絵から
            "TradeSmelterLuxuryConveyor",   // Summon-Conveyor の絵から
            "TradeSmelterLuxuryGemPowder",   // GemPowder の絵から
            "TradeSmelterLuxuryLemonade",   // Lemonade の絵から
            "TradeSmelterLuxuryLye",   // Lye の絵から
            "TradeSmelterLuxurySoda",   // Soda の絵から
            "TradeSmelterMagicCompost",   // Compost の絵から
            "TradeSmelterMagicConveyor",   // Summon-Conveyor の絵から
            "TradeSmelterMagicGemPowder",   // GemPowder の絵から
            "TradeSmelterMagicLemonade",   // Lemonade の絵から
            "TradeSmelterMagicLye",   // Lye の絵から
            "TradeSmelterMagicSoda",   // Soda の絵から
            "TradeSmelterNoneMushroom",   // Mushroom の絵から
            "TradeSmelterRelicOrderTag6Long",   // RelicOrderTag6 の絵から
            "TradeSmelterRelicOrderTag6Short",   // RelicOrderTag6 の絵から
            "TradeSmelterWoodMushroom",   // Mushroom の絵から
            "TradeSummoneCreateFam2",   // Summon-Worker の絵から
            "TradeSummoneCreateFam4",   // Summon-Transporter の絵から
            "TradeSummoneCreateFam5",   // Summon-Farmer の絵から
            "TradeSummoneCreateFam6",   // Summon-Smelter の絵から
            "TradeSummoneCreateFam8",   // Summon-Crafter の絵から
            "TradeSummoneMercuryIntervalMagic",   // IntervalMagic の絵から
            "TradeSummoneSaleFam2",   // FamIncome の絵から
            "TradeSummoneSaleFam4",   // FamIncome の絵から
            "TradeSummoneSaleFam6",   // FamIncome の絵から
            "TradeSummoneSaleFam7",   // FamIncome の絵から
            "TradeSummoneSaleFam8",   // FamIncome の絵から
            "TradeSummonerAdamantite",   // Adamantite の絵から
            "TradeSummonerAmethystFromBuff",   // Amethyst の絵から
            "TradeSummonerAmethystIncrease",   // Amethyst の絵から
            "TradeSummonerAmethystRock",   // Amethyst の絵から
            "TradeSummonerAmethystTag",   // Amethyst の絵から
            "TradeSummonerCheapRelicAmethyst",   // RelicAmethyst の絵から
            "TradeSummonerCheapRelicCobalt",   // RelicCobalt の絵から
            "TradeSummonerCheapRelicJade",   // RelicJade の絵から
            "TradeSummonerCheapRelicRuby",   // RelicRuby の絵から
            "TradeSummonerCobaltFromBuff",   // Cobalt の絵から
            "TradeSummonerCobaltIncrease",   // Cobalt の絵から
            "TradeSummonerCobaltRock",   // Cobalt の絵から
            "TradeSummonerCobaltTag",   // Cobalt の絵から
            "TradeSummonerGemPowderIntervalMagic",   // IntervalMagic の絵から
            "TradeSummonerJadeFromBuff",   // Jade の絵から
            "TradeSummonerJadeIncrease",   // Jade の絵から
            "TradeSummonerJadeRock",   // Jade の絵から
            "TradeSummonerJadeTag",   // Jade の絵から
            "TradeSummonerMythril",   // Mythril の絵から
            "TradeSummonerNoneItemAmethyst",   // Magic の絵から
            "TradeSummonerNoneItemCobalt",   // Magic の絵から
            "TradeSummonerNoneItemJade",   // Magic の絵から
            "TradeSummonerNoneItemRuby",   // Magic の絵から
            "TradeSummonerNoneTagChemical",   // Magic の絵から
            "TradeSummonerNoneTagConstruction",   // Magic の絵から
            "TradeSummonerNoneTagFuel",   // Magic の絵から
            "TradeSummonerNoneTagLuxury",   // Magic の絵から
            "TradeSummonerRelicAmethyst_Cobalt",   // RelicAmethyst の絵から
            "TradeSummonerRelicAmethyst_Jade",   // RelicAmethyst の絵から
            "TradeSummonerRelicAmethyst_Ruby",   // RelicAmethyst の絵から
            "TradeSummonerRelicCobalt_Amethyst",   // RelicCobalt の絵から
            "TradeSummonerRelicCobalt_Jade",   // RelicCobalt の絵から
            "TradeSummonerRelicCobalt_Ruby",   // RelicCobalt の絵から
            "TradeSummonerRelicJade_Amethyst",   // RelicJade の絵から
            "TradeSummonerRelicJade_Cobalt",   // RelicJade の絵から
            "TradeSummonerRelicJade_Ruby",   // RelicJade の絵から
            "TradeSummonerRelicRuby_Amethyst",   // RelicRuby の絵から
            "TradeSummonerRelicRuby_Cobalt",   // RelicRuby の絵から
            "TradeSummonerRelicRuby_Jade",   // RelicRuby の絵から
            "TradeSummonerRubyFromBuff",   // Ruby の絵から
            "TradeSummonerRubyIncrease",   // Ruby の絵から
            "TradeSummonerRubyRock",   // Ruby の絵から
            "TradeSummonerRubyTag",   // Ruby の絵から
            "Transporter",   // Summon-Transporter の絵から
            "Wand",
            "WandDestroyGetChemical",   // 溶解液（魔法のワンド）
            "WandDestroyGetFuel",   // ファイアーボール（魔法のワンド）
            "WandDestroyGetGrocery",   // 燻製（魔法のワンド）
            "Wax",
            "Wood",
            "Worker",   // Summon-Worker の絵から
            "WorkerIncome",
            "WorkerSpeedByTime",
        };

        private static readonly uint[] Rgb = new uint[]
        {
            0xE35A33u,
            0x6D95C7u,
            0xC77E4Fu,
            0xC78421u,
            0x8754C7u,
            0xC7C7C7u,
            0xC74B59u,
            0xC71D2Eu,
            0x6D7BC7u,
            0xF2DF5Du,
            0xE2BD51u,
            0xE1B43Fu,
            0xC79D5Cu,
            0xC7A16Du,
            0xC76DB6u,
            0x3671C7u,
            0xC73B77u,
            0xD18D3Eu,
            0x6DC7A1u,
            0xB4B4C0u,
            0x2459D0u,
            0xE5B436u,
            0xC7816Du,
            0x6AC759u,
            0xC7484Fu,
            0xC79F6Du,
            0xCC4A32u,
            0x00C767u,
            0x059AC7u,
            0x0196C7u,
            0xD27175u,
            0xC73339u,
            0x6EDBE3u,
            0xC7876Du,
            0x63ADDFu,
            0xE5B436u,
            0x6DC7B2u,
            0xC76DB6u,
            0xF5B527u,
            0x8A3CF7u,
            0xC79F6Du,
            0xC76D82u,
            0xC74337u,
            0xC735B9u,
            0xEAE2DFu,
            0x3671C7u,
            0xC7A06Du,
            0xC8A16Eu,
            0xC77C3Du,
            0xCA4931u,
            0x53BCC7u,
            0xFEDE72u,
            0xC78320u,
            0xC79E35u,
            0x6DA1C7u,
            0xDF6368u,
            0xC79D5Cu,
            0xDA3038u,
            0x5087D2u,
            0x6D96C7u,
            0xC75483u,
            0xF39E16u,
            0xC77A4Du,
            0xC7515Bu,
            0x6DBBC7u,
            0xC7AB62u,
            0x806DC7u,
            0xF1C152u,
            0x85C76Du,
            0x83C76Du,
            0x51C748u,
            0xF2DF5Du,
            0xE2BD51u,
            0x84C76Du,
            0x8667C7u,
            0x63ADDFu,
            0x2BC7C7u,
            0x6DC7B2u,
            0xE5B436u,
            0xE15950u,
            0xE15950u,
            0x6DA3C7u,
            0xD1A973u,
            0xD1A973u,
            0xD1A973u,
            0xC76D85u,
            0xFBE08Au,
            0x6289C7u,
            0xC486F8u,
            0xC74D40u,
            0xF5D276u,
            0xAFC74Au,
            0x84C76Du,
            0xC79C2Eu,
            0x01C768u,
            0xEB7D82u,
            0x0C99C7u,
            0xE4DDDBu,
            0xC7A037u,
            0xC6C7C6u,
            0xC7786Du,
            0xF1DB84u,
            0xC7BF23u,
            0x866DC7u,
            0x648AC7u,
            0xCCA470u,
            0xC7AB46u,
            0x6DC0C7u,
            0x6EDBE3u,
            0xC7876Du,
            0x2AC7C7u,
            0x174DC7u,
            0x6DBFC7u,
            0x8855C7u,
            0x2357CCu,
            0xC76557u,
            0x51C748u,
            0x134EF3u,
            0xC78E31u,
            0x6DBFC7u,
            0x9322C7u,
            0xD24C5Bu,
            0x7AC76Du,
            0xFD9301u,
            0xEF7162u,
            0xC74C44u,
            0xC486F8u,
            0xDA4C5Cu,
            0xC79613u,
            0xBDC5C7u,
            0xE17C95u,
            0xC75882u,
            0x85C76Du,
            0xE2BD51u,
            0xE15950u,
            0x75D5CBu,
            0xB5C744u,
            0xE1B43Fu,
            0xC75634u,
            0xE8A142u,
            0x75D5CBu,
            0xB5C744u,
            0xE1B43Fu,
            0xE8A142u,
            0xDA78D5u,
            0xC7C1BFu,
            0x6DC1C7u,
            0x7FC765u,
            0xC5BFC7u,
            0x62D1F9u,
            0x00CBEFu,
            0xF6F5F2u,
            0xC75634u,
            0xF9BD11u,
            0xC7826Du,
            0x0094C7u,
            0x00C766u,
            0xD27175u,
            0xC76D82u,
            0x6DC1C7u,
            0x00CBEFu,
            0x01C767u,
            0x6D77C7u,
            0xBB6EC8u,
            0xC7746Du,
            0xC79B51u,
            0xD27175u,
            0x6DC1C7u,
            0xBB6EC8u,
            0xC79B51u,
            0x6D77C7u,
            0x27BBC7u,
            0x5935C7u,
            0xE5B436u,
            0xFEDE72u,
            0xFEDE72u,
            0x62D1F9u,
            0xFEDE72u,
            0x6DA3C7u,
            0x62D1F9u,
            0x6DA3C7u,
            0xFEDE72u,
            0xFEDE72u,
            0xE5B436u,
            0xC74D40u,
            0xC7876Du,
            0x62D1F9u,
            0x01C767u,
            0xE5B436u,
            0x01C767u,
            0xE5B436u,
            0xCA4931u,
            0xE5B436u,
            0xC7876Du,
            0xFEDE72u,
            0x85C76Du,
            0xC7876Du,
            0x85C76Du,
            0x01C767u,
            0x01C767u,
            0xCA4931u,
            0x6DA1C7u,
            0x6DA1C7u,
            0xCA4931u,
            0x6DA1C7u,
            0xC74D40u,
            0x6DA1C7u,
            0x6DA3C7u,
            0x6DA1C7u,
            0xC74D40u,
            0x6DA1C7u,
            0x6DA1C7u,
            0x6DA1C7u,
            0xE5B436u,
            0xCA4931u,
            0x85C76Du,
            0x62D1F9u,
            0xC73B77u,
            0xC7816Du,
            0x0094C7u,
            0x53BCC7u,
            0xE2BD51u,
            0x63ADDFu,
            0xE17C95u,
            0xF9BD11u,
            0xC7816Du,
            0x0094C7u,
            0x53BCC7u,
            0xE2BD51u,
            0x63ADDFu,
            0x62D1F9u,
            0x63ADDFu,
            0xC7816Du,
            0x0094C7u,
            0x53BCC7u,
            0xE2BD51u,
            0x63ADDFu,
            0x62D1F9u,
            0x6DC1C7u,
            0x6DC1C7u,
            0xC7816Du,
            0x0094C7u,
            0x53BCC7u,
            0xE2BD51u,
            0x63ADDFu,
            0x62D1F9u,
            0xF9BD11u,
            0xC7816Du,
            0x0094C7u,
            0x53BCC7u,
            0xE2BD51u,
            0x63ADDFu,
            0x62D1F9u,
            0x6DBBC7u,
            0xC73B77u,
            0xE17C95u,
            0xC7816Du,
            0x0094C7u,
            0x53BCC7u,
            0xE2BD51u,
            0x63ADDFu,
            0x62D1F9u,
            0xC7816Du,
            0x0094C7u,
            0x53BCC7u,
            0xE2BD51u,
            0x63ADDFu,
            0x62D1F9u,
            0x6289C7u,
            0x6DBFC7u,
            0x6DBFC7u,
            0x6289C7u,
            0xC79B51u,
            0xBB6EC8u,
            0xC76D82u,
            0x6DC1C7u,
            0xD27175u,
            0xC7515Bu,
            0xC79F6Du,
            0xC79F6Du,
            0xC79F6Du,
            0xC79F6Du,
            0xC79F6Du,
            0xE35A33u,
            0x8754C7u,
            0x8754C7u,
            0x8754C7u,
            0x8754C7u,
            0x8855C7u,
            0x2357CCu,
            0x51C748u,
            0xD24C5Bu,
            0x2459D0u,
            0x2459D0u,
            0x2459D0u,
            0x2459D0u,
            0xC7515Bu,
            0x51C748u,
            0x51C748u,
            0x51C748u,
            0x51C748u,
            0xC486F8u,
            0x2BC7C7u,
            0x2BC7C7u,
            0x2BC7C7u,
            0x2BC7C7u,
            0x2BC7C7u,
            0x2BC7C7u,
            0x2BC7C7u,
            0x2BC7C7u,
            0x8855C7u,
            0x8855C7u,
            0x8855C7u,
            0x2357CCu,
            0x2357CCu,
            0x2357CCu,
            0x51C748u,
            0x51C748u,
            0x51C748u,
            0xD24C5Bu,
            0xD24C5Bu,
            0xD24C5Bu,
            0xDA4C5Cu,
            0xDA4C5Cu,
            0xDA4C5Cu,
            0xDA4C5Cu,
            0xBB6EC8u,
            0xD4AB75u,
            0xD4AB75u,
            0xD4AB75u,
            0xD4AB75u,
            0xEEC756u,
            0xD18651u,
            0xC79B51u,
            0xCBC470u,
            0xCEAE4Cu,
        };
    }
}
