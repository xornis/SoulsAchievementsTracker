# Dark Souls Remastered Achievement Requirements

> Research document for SoulsAchievementsTracker. This document records the actual requirements of the Steam achievements, independently of whether those requirements can be detected from save data. Detection feasibility belongs to the separate research issue.

- **Game:** DARK SOULS™: REMASTERED
- **Steam App ID:** `570940`
- **Achievement count:** 41
- **Research status:** Public-source requirement research complete; unresolved implementation-level questions deferred to #3
- **Last reviewed:** 2026-12-14

## Research conventions

For each achievement, record:

- **Steam name:** Exact achievement name shown by Steam.
- **Steam description:** Exact short description shown by Steam.
- **Unlock condition:** The actual in-game condition that awards the achievement.
- **Individual requirements:** Separate items, actions, flags, or prerequisite states that make up the condition.
- **Dependencies / missability:** Relevant NPC states, route choices, playthrough requirements, or mutually exclusive conditions.
- **Sources:** Evidence supporting the finding.
- **Confidence:** `Confirmed`, `Likely`, or `Unverified`. A guide is useful secondary evidence, but important or ambiguous claims should be corroborated.

Do not infer save-data detection from these requirements. That analysis belongs to the detection-feasibility research.

## Achievement inventory

The Steam listing currently shows 41 achievements. The categories below are a working classification for research, not a claim about how the game internally groups achievements.

| Group | Count | Status |
|---|---:|---|
| Story progression | 9 | First pass complete |
| Boss defeats | 6 | First pass complete |
| Endings | 2 | First pass complete |
| Covenants | 9 | First pass complete |
| Weapon reinforcement | 10 | First pass complete |
| Spell collections | 3 | First pass complete |
| Rare weapons collection | 1 | First pass complete; 47-item list likely; verification in progress |
| Completion | 1 | First pass complete |
| **Total** | **41** | |

> Note: `Wisdom of a Sage`, `Bond of a Pyromancer`, and `Prayer of a Maiden` are three separate spell-collection achievements. `The Dark Soul` is the final completion achievement.

## 1. Story progression

These achievements concern early and main-path progression, or acquiring key progression items. A community guide groups these as story achievements and describes them as normally obtainable during a first playthrough. Individual requirements still need to be verified against the game and reliable references.

### Enkindle

- **Steam description:** Light bonfire flame.
- **Preliminary unlock condition:** Light a bonfire for the first time; the tutorial-area bonfire is sufficient.
- **Individual requirements:**
  - Interact with an unlit bonfire and complete the lighting action.
- **Dependencies / missability:** No known missability.
- **Confidence:** Likely; verify whether any specific bonfire or state is required.

### Estus Flask

- **Steam description:** Acquire Estus Flask.
- **Preliminary unlock condition:** Receive the Estus Flask from Oscar of Astora in the Undead Asylum.
- **Individual requirements:**
  - Reach the encounter with Oscar.
  - Receive the Estus Flask.
- **Dependencies / missability:** No known missability in a normal playthrough.
- **Confidence:** Likely.

### Reach Lordran

- **Steam description:** Arrive in Lordran.
- **Preliminary unlock condition:** Complete the Undead Asylum sequence and arrive at Firelink Shrine after being carried by the crow.
- **Individual requirements:**
  - Leave the Undead Asylum.
  - Arrive in the Lordran hub area (Firelink Shrine).
- **Dependencies / missability:** No known missability.
- **Confidence:** Likely.

### Ring the Bell (Undead Church)

- **Steam description:** Ring Bell of Awakening at Undead Church.
- **Preliminary unlock condition:** Ring the Bell of Awakening in the Undead Parish bell tower.
- **Individual requirements:**
  - Reach the Undead Parish bell tower.
  - Activate the bell lever.
- **Dependencies / missability:** Defeating the Bell Gargoyles is the normal route to the bell, but the achievement's direct condition is ringing the bell.
- **Confidence:** Likely.

### Ring the Bell (Quelaag's Domain)

- **Steam description:** Ring Bell of Awakening in Quelaag's domain.
- **Preliminary unlock condition:** Ring the Bell of Awakening after the Chaos Witch Quelaag encounter.
- **Individual requirements:**
  - Reach the bell mechanism beyond Quelaag's boss arena.
  - Activate the bell lever.
- **Dependencies / missability:** Defeating Quelaag is the normal route to the bell, but the achievement's direct condition is ringing the bell.
- **Confidence:** Likely.

### Rite of Kindling

- **Steam description:** Acquire the Rite of Kindling.
- **Preliminary unlock condition:** Obtain the Rite of Kindling, normally received after defeating Pinwheel in the Catacombs.
- **Individual requirements:**
  - Reach Pinwheel in the Catacombs.
  - Defeat Pinwheel.
  - Obtain the Rite of Kindling.
- **Dependencies / missability:** No known missability.
- **Confidence:** Likely; verify whether the achievement is awarded on the boss event, item acquisition, or both.

### Art of Abysswalking

- **Steam description:** Acquire the Art of Abysswalking.
- **Preliminary unlock condition:** Obtain the Covenant of Artorias ring after defeating Great Grey Wolf Sif.
- **Individual requirements:**
  - Reach Great Grey Wolf Sif.
  - Defeat Sif.
  - Obtain the Covenant of Artorias ring.
- **Dependencies / missability:** The ring is required to survive in the Abyss and fight the Four Kings.
- **Confidence:** Likely; verify whether the achievement is tied to the boss event or the ring acquisition.

### Reach Anor Londo

- **Steam description:** Arrive in Anor Londo.
- **Preliminary unlock condition:** Defeat the Iron Golem and arrive in Anor Londo through the post-boss transport.
- **Individual requirements:**
  - Defeat the Iron Golem at the end of Sen's Fortress.
  - Complete the transition to Anor Londo.
- **Dependencies / missability:** No known missability.
- **Confidence:** Likely.

### Lordvessel

- **Steam description:** Acquire the Lordvessel.
- **Preliminary unlock condition:** Defeat Ornstein and Smough, then receive the Lordvessel from Gwynevere.
- **Individual requirements:**
  - Reach Anor Londo.
  - Defeat Ornstein and Smough.
  - Speak with Gwynevere and receive the Lordvessel.
- **Dependencies / missability:** The later choice of where to place the Lordvessel affects access to Frampt or Kaathe and can affect other objectives. This is separate from simply acquiring the Lordvessel.
- **Confidence:** Likely.

## 2. Boss defeats

The Steam achievement descriptions explicitly name the boss defeat. The access conditions below are contextual prerequisites and should not be confused with the direct achievement trigger.

### Defeat Crossbreed Priscilla

- **Steam description:** Defeat Crossbreed Priscilla, the Lifehunter.
- **Preliminary unlock condition:** Defeat Crossbreed Priscilla in the Painted World of Ariamis.
- **Individual requirements:**
  - Gain access to the Painted World of Ariamis.
  - Defeat Priscilla.
- **Dependencies / missability:** Access normally requires the Peculiar Doll from the Undead Asylum. Priscilla is optional; do not leave the Painted World before defeating her if the goal is this achievement.
- **Confidence:** Likely.

### Defeat the Dark Sun Gwyndolin

- **Steam description:** Defeat Dark Sun Gwyndolin, the Darkmoon God.
- **Preliminary unlock condition:** Defeat Dark Sun Gwyndolin in Anor Londo.
- **Individual requirements:**
  - Gain access to the Darkmoon Tomb / Gwyndolin encounter.
  - Defeat Gwyndolin.
- **Dependencies / missability:** Optional boss. Access conditions and the effect of killing Gwynevere or Gwyndolin on covenant availability need separate verification.
- **Confidence:** Likely.

### Defeat Seath the Scaleless

- **Steam description:** Defeat Seath the Scaleless, inheritors of souls.
- **Preliminary unlock condition:** Defeat Seath the Scaleless in the Crystal Cave.
- **Individual requirements:**
  - Progress through the Duke's Archives.
  - Reach the Crystal Cave.
  - Defeat Seath.
- **Dependencies / missability:** Required Lord Soul boss.
- **Confidence:** Likely.

### Defeat the Four Kings

- **Steam description:** Defeat the Four Kings, inheritors of souls.
- **Preliminary unlock condition:** Defeat the Four Kings in the Abyss.
- **Individual requirements:**
  - Obtain the Covenant of Artorias ring.
  - Gain access to New Londo Ruins and drain the water.
  - Enter the Abyss and defeat the Four Kings.
- **Dependencies / missability:** Required Lord Soul boss. The Covenant of Artorias ring is necessary to survive the Abyss.
- **Confidence:** Likely.

### Defeat Bed of Chaos

- **Steam description:** Defeat the Soul Lord Bed of Chaos.
- **Preliminary unlock condition:** Defeat the Bed of Chaos in Lost Izalith.
- **Individual requirements:**
  - Gain access to Lost Izalith.
  - Defeat the Bed of Chaos.
- **Dependencies / missability:** Required Lord Soul boss.
- **Confidence:** Likely.

### Defeat Gravelord Nito

- **Steam description:** Defeat the Soul Lord Gravelord Nito.
- **Preliminary unlock condition:** Defeat Gravelord Nito in the Tomb of the Giants.
- **Individual requirements:**
  - Progress through the Catacombs and Tomb of the Giants.
  - Defeat Gravelord Nito.
- **Dependencies / missability:** Required Lord Soul boss. Killing Nito also prevents joining the Gravelord Servant covenant on that playthrough; this matters to the separate covenant achievement.
- **Confidence:** Likely.

## 3. Endings

The two ending achievements are mutually exclusive within a single ending choice. The Lordvessel route and the final choice after defeating Gwyn must be treated as separate events. A source reviewed during this pass appears to conflate Lordvessel placement with the ending itself; that claim is not accepted as confirmed.

### To Link the Fire

- **Steam description:** Reach "To Link the Fire" ending.
- **Preliminary unlock condition:** Defeat Gwyn, Lord of Cinder, and choose to link the First Flame.
- **Individual requirements:**
  - Obtain access to the Kiln of the First Flame by fulfilling the Lordvessel progression.
  - Defeat Gwyn.
  - Interact with the bonfire in the boss arena to link the fire.
- **Dependencies / missability:** Mutually exclusive with `Dark Lord` for the same ending sequence. A new playthrough is normally required for the other ending.
- **Confidence:** Likely; verify the exact trigger and whether the game records a distinct ending event.

### Dark Lord

- **Steam description:** Reach "The Dark Lord" ending.
- **Preliminary unlock condition:** Defeat Gwyn, Lord of Cinder, and leave the arena without linking the First Flame.
- **Individual requirements:**
  - Obtain access to the Kiln of the First Flame by fulfilling the Lordvessel progression.
  - Defeat Gwyn.
  - Leave the boss arena without interacting with the bonfire to link the fire.
- **Dependencies / missability:** Mutually exclusive with `To Link the Fire` for the same ending sequence. A new playthrough is normally required for the other ending. The route used to obtain the Lordvessel (Frampt or Kaathe) should not be assumed to be the ending trigger.
- **Confidence:** Likely; verify the exact trigger and whether the game records a distinct ending event.

## 4. Covenant achievements

All nine covenant achievements use the Steam description `Discover [covenant] covenant`. For the achievement trigger, the strongest directly relevant references agree that selecting `Join Covenant` and waiting for the confirmation prompt is sufficient: the player does not need to choose `Yes`, actually change membership, or abandon their current covenant. This is distinct from the gameplay state of being a covenant member, which is still required for certain covenant rewards and spell acquisitions. One newer achievement walkthrough describes the trigger as actual membership; this conflicts with the more specific prompt-level descriptions in the Dark Souls Wiki and established achievement guides, so the prompt-level trigger is used here. The individual access requirements below describe how to reach the joining interaction, not covenant rank requirements unless explicitly stated.

### Covenant: Way of White

- **Steam description:** Discover Way of White covenant.
- **Unlock condition:** Initiate the joining interaction with Petrus of Thorolund at Firelink Shrine, or with Reah of Thorolund after rescuing her.
- **Individual requirements:**
  - Speak to Petrus at Firelink Shrine; alternatively rescue Reah from the Tomb of the Giants and speak to her.
  - Do not kill the available covenant leader before using them.
- **Dependencies / missability:** Knight and Cleric starting classes begin as members, but starting membership alone does not unlock the achievement. They must leave the covenant and initiate the joining interaction with Petrus or Reah. Killing Petrus before Reah is available, then losing access to Reah, can block the covenant.
- **Confidence:** Confirmed for the starting-class exception and the need to initiate the joining interaction; the exact prompt-level achievement trigger is supported by the general covenant achievement references.

### Covenant: Princess's Guard

- **Steam description:** Discover Princess's Guard covenant.
- **Unlock condition:** Speak to Gwynevere in Anor Londo after defeating Ornstein and Smough and initiate the joining interaction.
- **Individual requirements:**
  - Defeat Ornstein and Smough.
  - Reach Gwynevere's chamber above the boss arena.
  - Speak to Gwynevere and select the covenant option.
- **Dependencies / missability:** Gwynevere's illusion must remain available. Attacking her dispels the illusion and darkens Anor Londo, preventing the normal joining interaction.
- **Confidence:** Confirmed for access and leader conditions; the exact Steam achievement trigger within the join prompt is Likely.

### Covenant: Blade of the Darkmoon

- **Steam description:** Discover Blade of the Darkmoon covenant.
- **Unlock condition:** Kneel at the covenant prompt before Gwyndolin's fog gate in the Darkmoon Tomb.
- **Individual requirements:**
  - Obtain the Darkmoon Seance Ring from the Catacombs.
  - Reach the Darkmoon Tomb bonfire in Anor Londo.
  - Wear the ring to reveal the passage behind Gwyn's statue (or use the alternate access created by dispelling Gwynevere's illusion, subject to the absolution requirement noted by the covenant reference).
  - Approach the fog gate and kneel when prompted by Gwyndolin.
- **Dependencies / missability:** Gwyndolin must remain alive to join. Killing Gwyndolin prevents joining through the normal route for that playthrough. Killing Gwynevere changes Anor Londo and can require absolution before joining.
- **Confidence:** Likely.

### Covenant: Warrior of Sunlight

- **Steam description:** Discover Warrior of Sunlight covenant.
- **Unlock condition:** Pray at the Sunlight Altar in Undead Parish after meeting its Faith requirement.
- **Individual requirements:**
  - Reach the altar beside the bonfire beneath the Hellkite Dragon bridge.
  - Have 25 Faith. The requirement is reduced by 5 for each boss defeated while summoned as a white phantom.
  - Pray at the altar and initiate the joining interaction.
- **Dependencies / missability:** The Faith requirement can be reduced through online co-op. No covenant leader must be kept alive.
- **Confidence:** Confirmed for location and Faith requirement.

### Covenant: Forest Hunter

- **Steam description:** Discover Forest Hunter covenant.
- **Unlock condition:** Speak to Alvina in Darkroot Garden and accept her initial covenant questions.
- **Individual requirements:**
  - Reach Alvina in the ruined building in Darkroot Garden.
  - The direct route uses the Crest of Artorias, purchased from Andre; an alternate route reaches the area without the crest.
  - Do not attack Alvina.
  - Answer `Yes` to both initial questions to join.
- **Dependencies / missability:** Answering `No` to Alvina's first question makes her refuse further conversation until absolution. Attacking her causes her to disappear and counts as betrayal.
- **Confidence:** Confirmed for the dialogue and hostility conditions.

### Covenant: Chaos Servant

- **Steam description:** Discover Chaos Servant covenant.
- **Unlock condition:** Speak to Quelaag's Sister (the Fair Lady) in the hidden chamber beneath Quelaag's Domain and initiate the joining interaction.
- **Individual requirements:**
  - Defeat Chaos Witch Quelaag to reach the chamber beneath the second bell.
  - Find the illusory wall in the cobweb-covered chamber and pass Eingyi.
  - Speak to the Fair Lady and select the covenant option.
- **Dependencies / missability:** The Fair Lady must remain alive. Killing her blocks the covenant for that playthrough. Eingyi's question and services are relevant to access and pyromancy purchases, but killing Eingyi does not itself prevent joining.
- **Confidence:** Confirmed for access and leader conditions.

### Covenant: Gravelord Servant

- **Steam description:** Discover Gravelord Servant covenant.
- **Unlock condition:** Enter the coffin in the Catacombs and pray to Gravelord Nito in the covenant chamber.
- **Individual requirements:**
  - Possess at least one Eye of Death.
  - Reach the row of coffins near the Titanite Demon in the Catacombs.
  - Enter the open coffin and wait for the transport sequence.
  - Pray to Nito.
- **Dependencies / missability:** Nito must not have been defeated. Killing Nito prevents joining or rejoining until the next playthrough. Eyes of Death can be found near the coffin or obtained elsewhere.
- **Confidence:** Confirmed for the Eye of Death, coffin, and Nito conditions.

### Covenant: Path of the Dragon

- **Steam description:** Discover Path of the Dragon covenant.
- **Unlock condition:** Speak to the Stone Dragon in Ash Lake and initiate the joining interaction.
- **Individual requirements:**
  - Reach Ash Lake, normally by descending through The Great Hollow from Blighttown.
  - Speak to the Stone Dragon.
- **Dependencies / missability:** No special joining requirement is documented. Cutting the dragon's tail for the Dragon Greatsword is a separate Knight's Honor requirement and does not normally prevent joining.
- **Confidence:** Confirmed for the lack of joining prerequisites and the joining location.

### Covenant: Darkwraith

- **Steam description:** Discover Darkwraith covenant.
- **Unlock condition:** Speak to Darkstalker Kaathe in the Abyss after defeating the Four Kings and initiate the joining interaction.
- **Individual requirements:**
  - Obtain the Covenant of Artorias ring from Sif.
  - Drain the water in New Londo Ruins and reach the Abyss.
  - Obtain the Lordvessel, but do not place it with Frampt.
  - Defeat the Four Kings. Kaathe appears if the player has not committed the Lordvessel to Frampt.
  - Speak to Kaathe and follow his route to the Firelink Altar; return to the Abyss and speak to him to join.
- **Dependencies / missability:** Placing the Lordvessel with Frampt prevents Kaathe from appearing in that playthrough and blocks the normal Darkwraith route. Joining does not require placing the Lordvessel with Kaathe; the player can leave the altar without placing it and return to Kaathe.
- **Confidence:** Confirmed for the Kaathe/Four Kings and Frampt route dependency.

## 5. Weapon reinforcement achievements

Each achievement requires obtaining a weapon at the maximum level of the named reinforcement path. The path can be applied to a compatible ordinary weapon; the player does not need a specific named weapon. The smith and upgrade path matter because the achievement is associated with the resulting weapon tier.

| Achievement | Required result | Smith / key requirement |
|---|---|---|
| Strongest Weapon | Standard +15 | Andre; Large Ember for progression past +5 and Very Large Ember for progression past +10 |
| Raw Weapon | Raw +5 | Andre; ascend a standard +5 weapon to Raw, then reinforce to +5 |
| Occult Weapon | Occult +5 | Andre; first make a Divine +5 weapon, then ascend with the Dark Ember and reinforce Occult to +5 |
| Divine Weapon | Divine +10 | Andre; ascend a standard +5 weapon with the Divine Ember, then use the Large Divine Ember to reach +10 |
| Lightning Weapon | Lightning +5 | Giant Blacksmith; ascend a standard +10 weapon and reinforce to +5 |
| Crystal Weapon | Crystal +5 | Giant Blacksmith; give him the Crystal Ember, ascend a standard +10 weapon, then reinforce to +5 |
| Enchanted Weapon | Enchanted +5 | Rickert of Vinheim; first make a Magic +5 weapon, then ascend with the Enchanted Ember and reinforce to +5 |
| Magic Weapon | Magic +10 | Rickert of Vinheim; ascend a standard +5 weapon with the Large Magic Ember and reinforce to +10 |
| Fire Weapon | Fire +10 | Vamos; ascend a standard +5 weapon, then use the Large Flame Ember to reach +10 |
| Chaos Weapon | Chaos +5 | Vamos; first make a Fire +5 weapon, then ascend with the Chaos Flame Ember and reinforce Chaos to +5 |

- **Dependencies / missability:** The relevant embers must be found and given to the correct blacksmith. Slabs are limited per playthrough but can also be farmed or obtained through other means. Crystal weapons have limited durability and cannot be repaired normally; this does not change the achievement's required tier.
- **Confidence:** Confirmed for the ten paths and terminal tiers. The Crystal path specifically requires giving the Crystal Ember to the Giant Blacksmith; this was missing from the earlier table and is now corrected. Individual material counts are intentionally omitted because they are not necessary to define the achievement condition.

## 6. Spell collection achievements

The three spell achievements concern the base game's spell collections. Artorias of the Abyss spells are excluded from these achievement requirements. The lists below identify the required spells and their main acquisition sources; alternate vendors and drops are noted where they materially affect missability.

### Wisdom of a Sage

- **Steam description:** Acquire all sorceries.
- **Unlock condition:** Acquire all 24 base-game sorceries.
- **Required sorceries:**
  1. Soul Arrow
  2. Great Soul Arrow
  3. Heavy Soul Arrow
  4. Great Heavy Soul Arrow
  5. Homing Soulmass
  6. Homing Crystal Soulmass
  7. Soul Spear
  8. Crystal Soul Spear
  9. White Dragon Breath
  10. Magic Weapon
  11. Great Magic Weapon
  12. Crystal Magic Weapon
  13. Magic Shield
  14. Strong Magic Shield
  15. Aural Decoy
  16. Hush
  17. Fall Control
  18. Hidden Weapon
  19. Hidden Body
  20. Repair
  21. Cast Light
  22. Chameleon
  23. Remedy
  24. Resist Curse
- **Dependencies / missability:**
  - Griggs must be rescued from Lower Undead Burg. He sells his unique stock at Firelink Shrine; his standard spells have alternate sellers, but Aural Decoy and Fall Control are his unique purchases. His shop requires the appropriate Intelligence threshold.
  - Big Hat Logan must be freed in Sen's Fortress. His Firelink stock requires 15 Intelligence; after moving to the Duke's Archives, he sells without that requirement. Free him from the Archives prison and buy his expanded crystal-sorcery stock before killing Seath. After his stock is exhausted and his quest advances, defeat him in Seath's first arena to obtain White Dragon Breath.
  - Dusk of Oolacile must be freed from the Golden Crystal Golem after killing the Hydra; summon her by the lake to buy her five sorceries. Elizabeth provides an alternative source for relevant Dusk spells in the DLC, but DLC sorceries themselves are not required.
  - Ingward sells Resist Curse. Hush, Great Magic Weapon, Strong Magic Shield, and Remedy have world pickups; do not assume every sorcery is NPC-exclusive.
  - The four Abyss sorceries from the DLC — Dark Orb, Dark Bead, Dark Fog, and Pursuers — are not required.
- **Character / cycle scope:** The achievement requires the 24 spells on one character. They do not all need to be acquired in a single NG cycle; progress can be completed over successive cycles on that same character.
- **Confidence:** Confirmed for the 24-spell base-game set and DLC exclusion. The same-character requirement is supported by the Dark Souls Wiki achievement notes; the NG+ carry-over behavior is reflected by the achievement tracker and guides.

### Bond of a Pyromancer

- **Steam description:** Acquire all pyromancies.
- **Unlock condition:** Acquire all 19 base-game pyromancies.
- **Required pyromancies:**
  1. Fireball
  2. Fire Orb
  3. Great Fireball
  4. Great Chaos Fireball
  5. Firestorm
  6. Fire Tempest
  7. Chaos Storm
  8. Combustion
  9. Great Combustion
  10. Fire Surge
  11. Fire Whip
  12. Chaos Fire Whip
  13. Poison Mist
  14. Toxic Mist
  15. Acid Surge
  16. Flash Sweat
  17. Iron Flesh
  18. Power Within
  19. Undead Rapport
- **Dependencies / missability:**
  - Great Chaos Fireball is received by joining Chaos Servant; Chaos Storm requires rank +2 (30 Humanity offered in total). Quelaag's Sister must remain alive for these covenant rewards.
  - Laurentius must be rescued from the Depths. Iron Flesh and Flash Sweat are unique to his shop. If he asks whether the player learned advanced pyromancy in Blighttown/Izalith, answering `Yes` makes him leave and become hostile; buy those two spells before answering Yes. Answering `No` keeps his shop available. Fireball, Fire Orb, and Combustion have an alternate seller in Quelana.
  - Quelana appears when a Pyromancy Flame is at least +10, provided the Bed of Chaos has not already been defeated. Meet her and open her shop before killing the Bed of Chaos. After the boss is defeated, return to her to receive Fire Tempest. A multiplayer visitor with a +10 flame can also cause her to appear, according to community references.
  - Toxic Mist is sold by Eingyi only after the egg-infection dialogue condition. Poison Mist also has a world pickup alternative. Do not kill Eingyi before obtaining Toxic Mist.
  - Fire Surge and Acid Surge are found in the Painted World; Power Within is found in Blighttown; Chaos Fire Whip is found in Lost Izalith.
  - The DLC pyromancy Black Flame is not required.
- **Character / cycle scope:** The 19 spells can be accumulated across NG cycles. Whether Steam DSR aggregates this collection across different characters is unresolved: one Wikidot achievement page says only Prayer of a Maiden is cross-character, while another Wikidot trophy page says both Prayer of a Maiden and Bond of a Pyromancer are cross-character. A Steam achievement guide says all three spell collections require one character. Keep one-character collection as the safe assumption; defer the actual Steam DSR behavior to technical verification in #3.
- **Confidence:** Confirmed for the 19-spell set and covenant rewards; Quelana's timing and Laurentius's unique stock are significant missability conditions. Cross-character aggregation is Unverified.

### Prayer of a Maiden

- **Steam description:** Acquire all miracles.
- **Unlock condition:** Acquire all 23 base-game miracles.
- **Required miracles:**
  1. Heal
  2. Great Heal Excerpt
  3. Great Heal
  4. Soothing Sunlight
  5. Replenishment
  6. Bountiful Sunlight
  7. Force
  8. Wrath of the Gods
  9. Emit Force
  10. Magic Barrier
  11. Great Magic Barrier
  12. Homeward
  13. Seek Guidance
  14. Karmic Justice
  15. Vow of Silence
  16. Tranquil Walk of Peace
  17. Lightning Spear
  18. Great Lightning Spear
  19. Sunlight Spear
  20. Sunlight Blade
  21. Darkmoon Blade
  22. Gravelord Sword Dance
  23. Gravelord Greatsword Dance
- **Dependencies / missability:**
  - Soothing Sunlight and Bountiful Sunlight are dropped by Pisacas in the Duke's Archives and require Princess's Guard membership to use; the spells themselves must be acquired.
  - Lightning Spear and Great Lightning Spear are Warrior of Sunlight covenant rewards. Sunlight Spear additionally requires rank +1 and offering the Soul of Gwyn.
  - Darkmoon Blade requires Blade of the Darkmoon rank +1.
  - Gravelord Sword Dance is obtained by joining Gravelord Servant; Gravelord Greatsword Dance requires rank +1.
  - Sunlight Blade is found in Anor Londo after the Gwyndolin encounter.
  - Reah's quest is missable: after she reaches the Undead Parish church, Petrus kills her after two qualifying bosses are defeated unless the player kills Petrus first or buys all of Reah's miracles and her Divine Blessing in time. Reah is the only seller of Great Heal, Wrath of the Gods, and Magic Barrier; Petrus (and alternate vendors for some basic miracles) cannot replace her unique stock.
  - Replenishment is given by Reah in the Tomb of the Giants after her two hollowed companions are defeated.
  - Emit Force is a reward from Siegmeyer's questline, so his survival and quest progression matter.
  - Soothing Sunlight and Bountiful Sunlight are rare drops from the two passive Pisacas in the Duke's Archives prison tower; these enemies do not respawn.
  - Sunlight Spear requires Warrior of Sunlight rank 1 and offering Gwyn's Soul; this normally means a later NG cycle after defeating Gwyn.
  - Great Lightning Spear requires Warrior of Sunlight rank 1; Darkmoon Blade requires Blade of the Darkmoon rank 1; Gravelord Greatsword Dance requires Gravelord Servant rank 1. Gravelord Sword Dance is the joining reward.
  - DLC miracles are not part of the 23 base-game spells.
- **Character / cycle scope:** One Wikidot achievement page says Prayer of a Maiden is the only spell collection that can aggregate across characters; another Wikidot trophy page says both Prayer of a Maiden and Bond of a Pyromancer can. A Steam achievement guide says all three collections require one character. The conflict is unresolved for Steam DSR. Keep one-character collection as the safe assumption; verify actual Steam DSR aggregation technically in #3. The set can be completed across NG cycles on the same character.
- **Confidence:** Confirmed for the 23-spell set and covenant rank dependencies. Reah's and Siegmeyer's quest conditions are supported by multiple guides. Cross-character aggregation is Unverified.

## 7. Knight's Honor

- **Steam description:** Acquire all rare weapons.
- **Unlock condition:** Acquire the base-game rare-weapon set. Shields are included. Artorias of the Abyss equipment is not required. The exact membership of the set is still disputed; `47` is a provisional candidate count, not a confirmed total.
- **Current assessment:** The sources do not support an `any one of these three` rule. They treat Gargoyle Tail Axe, Demon's Catalyst, and Izalith Catalyst as separate entries: some checklists include all three, some exclude all three, and Fandom's current list includes Gargoyle Tail Axe and Izalith Catalyst but not Demon's Catalyst. No source found describes them as interchangeable alternatives. The 47-item Wikidot list and Goldphantom tracker agree on a 47 count, but Goldphantom's agreement should not be treated as independent proof without knowing its source. A 50-item Steam checklist includes all three but explicitly labels them unconfirmed. **Working approach:** use the 47-item list as the provisional core and retain all three disputed weapons as `precautionary items` to collect if practical. Do not treat them as confirmed mandatory requirements or encode them as required tracker conditions yet. If the uncertainty remains when implementation reaches Knight's Honor, validate the three items through technical inspection and/or controlled in-game testing. The total required set remains `Unverified`.
- **Important dependencies:**
  - Boss-soul weapons are created by the Giant Blacksmith in Anor Londo from the relevant boss soul and a compatible +10 base weapon. Tin Darkmoon Catalyst is the exception: its catalyst base does not need reinforcement.
  - Soul of Sif is needed three times for Greatsword of Artorias, Greatsword of Artorias (Cursed), and Greatshield of Artorias. In solo play this normally means obtaining Sif's soul in NG, NG+, and NG++.
  - Ornstein's Soul and Smough's Soul require defeating them in different orders on separate cycles.
  - The provisional 47-item set contains five tail-cut weapons. Other lists contain a sixth, Gargoyle Tail Axe; its requirement status remains disputed. The opportunity to obtain any required tail weapon is lost if the relevant enemy is killed before the tail is severed.
  - Gravelord Sword and Dark Hand are covenant-related weapons. Dark Hand also has a Darkwraith enemy-drop source.
  - Several enemy drops are rare. Guaranteed NPC drops and fixed pickups should be distinguished from random drops when planning acquisition.
- **Boss-soul weapons (15):**
  1. Moonlight Butterfly Horn — Soul of the Moonlight Butterfly + compatible +10 spear/thrusting sword.
  2. Crystal Ring Shield — Soul of the Moonlight Butterfly + compatible +10 shield.
  3. Quelaag's Furysword — Soul of Quelaag + compatible +10 curved sword.
  4. Chaos Blade — Soul of Quelaag + compatible +10 katana.
  5. Golem Axe — Core of an Iron Golem + compatible +10 axe.
  6. Dragon Bone Fist — Core of an Iron Golem + compatible +10 fist weapon.
  7. Dragonslayer Spear — Soul of Ornstein + compatible +10 spear/thrusting sword (requires killing Smough first).
  8. Smough's Hammer — Soul of Smough + compatible +10 hammer/great hammer (requires killing Ornstein first).
  9. Darkmoon Bow — Soul of Gwyndolin + compatible +10 bow.
  10. Tin Darkmoon Catalyst — Soul of Gwyndolin + a catalyst; catalyst reinforcement is not required.
  11. Lifehunt Scythe — Soul of Priscilla + compatible +10 halberd/whip.
  12. Great Lord Greatsword — Soul of Gwyn + compatible +10 dagger/greatsword/straight sword.
  13. Greatsword of Artorias — Soul of Sif + +10 Broken Straight Sword or Straight Sword Hilt.
  14. Greatsword of Artorias (Cursed) — Soul of Sif + compatible +10 dagger/greatsword/straight sword.
  15. Greatshield of Artorias — Soul of Sif + compatible +10 shield.
- **Tail-cut weapons (5):**
  1. Drake Sword — Hellkite Dragon.
  2. Dragon King Greataxe — Gaping Dragon.
  3. Dragon Greatsword — Stone Dragon in Ash Lake.
  4. Priscilla's Dagger — Crossbreed Priscilla.
  5. Moonlight Greatsword — Seath the Scaleless in the Crystal Cave encounter.
- **Static world loot (9):**
  1. Astora's Straight Sword — Valley of Drakes, near the Undead Dragon.
  2. Dragon Crest Shield — Valley of Drakes, near the Undead Dragon.
  3. Black Iron Greatshield — Anor Londo, near the giant painting.
  4. Dragon Tooth — hidden chest in Havel's room in Anor Londo.
  5. Havel's Greatshield — hidden chest in Havel's room in Anor Londo.
  6. Dragonslayer Greatbow — Anor Londo, reached through the broken window in the main hall.
  7. Velka's Rapier — Painted World of Ariamis, beyond the Annex Key door.
  8. Bloodshield — Painted World of Ariamis, near the Undead Dragon.
  9. Effigy Shield — Tomb of the Giants.
- **Covenant weapons (2):**
  1. Gravelord Sword — reward for joining Gravelord Servant.
  2. Dark Hand — reward for joining Darkwraith; also obtainable as a rare Darkwraith drop.
- **Enemy / NPC drops and purchases (16):**
  1. Black Knight Sword
  2. Black Knight Greatsword
  3. Black Knight Greataxe
  4. Black Knight Halberd
  5. Black Knight Shield
  6. Channeler's Trident
  7. Crest Shield — dropped by Oscar on the return visit to the Undead Asylum.
  8. Stone Greatsword
  9. Stone Greatshield
  10. Silver Knight Straight Sword
  11. Silver Knight Spear
  12. Silver Knight Shield
  13. Giant's Halberd — purchase from the Giant Blacksmith or drop from Sentinels.
  14. Crescent Axe — Patches' reward/drop or purchase.
  15. Grant — guaranteed drop from Paladin Leeroy.
  16. Sanctus — guaranteed drop from Paladin Leeroy.
- **Disputed items (not included in the provisional 47-item set):**
  - **Gargoyle Tail Axe:** included by Fandom and 50-item community checklists; excluded by Wikidot and the 47-item Goldphantom tracker.
  - **Demon's Catalyst:** included by the 50-item checklist; excluded by Wikidot. The Fandom Knight's Honor list does not include it among its listed drops.
  - **Izalith Catalyst:** included by Fandom and 50-item community checklists; excluded by Wikidot.
  - **Alternative-item hypothesis:** no source found says that obtaining any one of these three substitutes for the other two. The sources present them as separate weapons, not as a mutually substitutable group. This remains unverified at the game-logic level.
  - **Demon's Spear:** one detailed Steam achievement checklist explicitly lists it among weapons confirmed not required. It is therefore excluded from the provisional 47-item set; no source reviewed establishes it as a Knight's Honor requirement.
  - **Additional list inconsistency:** some broader item lists include extra weapons that achievement-specific checklists exclude. Do not expand the requirement set solely because an item is labelled rare or appears in a general rare-weapons catalogue.
- **Character / playthrough scope:** The base-game rare-weapon set is expected to be collected on one character. A Steam achievement guide explicitly says all weapons must be on one character and can be dropped by another player; Wikidot's rare-weapons page contains a conflicting note that Steam may track weapons across characters. Keep same-character collection as the safe requirement; whether Steam DSR aggregates across characters remains unverified. Progress across NG+ cycles is supported.
- **Character / cycle scope:** All required weapons must be collected on a single character. They do not all need to be obtained in one NG cycle; the same character can continue collecting them in NG+ and NG++.
- **Confidence:** `Likely` for the 47-item set and the boss-soul / tail / fixed-loot acquisition methods. `Confirmed` for the same-character requirement. Do not add the three disputed items to the definitive requirement list unless stronger DSR-specific evidence confirms them.

## 8. The Dark Soul

- **Steam description:** All achievements completed. Congratulations!
- **Unlock condition:** Unlock all other 40 achievements in DARK SOULS: REMASTERED.
- **Individual requirements:** Complete the requirements documented in Sections 1–7.
- **Dependencies / missability:** This is a cumulative completion achievement. It is not a separate in-game action; it follows completion of the other achievements.
- **Confidence:** Confirmed by the Steam achievement description.

## Open questions

Only questions that can materially change the requirement list remain here. Prefer resolving them from Fextralife and Dark Souls Wiki (Fandom); use other reliable references when those pages do not settle the question. Gameplay testing is a last resort.

- **Knight's Honor disputed set:** Establish the exact DSR Steam item set. The 47-item core is provisional; Gargoyle Tail Axe, Demon's Catalyst, and Izalith Catalyst are retained as precautionary items rather than mandatory requirements. No source found supports a rule where any one substitutes for the other two. Also reconcile other list differences, including Demon's Spear. Defer technical inspection or controlled gameplay testing until implementation if public references cannot settle it.
- **Spell collection character scope:** Sources conflict about cross-character aggregation for Prayer of a Maiden and Bond of a Pyromancer. One Wikidot achievement page says Prayer alone is the exception; another Wikidot trophy page says both Prayer and Bond are exceptions; a Steam guide says all three spell collections require one character. Keep one-character collection as the safe assumption and defer the actual Steam DSR behavior to #3 technical verification. Wisdom of a Sage is consistently described as same-character.
- **Potential boss / item trigger nuances:** If an authoritative source can distinguish the event trigger from the resulting item acquisition for Rite of Kindling or Art of Abysswalking, record it. This is not necessary for the player-facing requirement if both happen together in the normal route.
- **Steam DSR collection aggregation:** Verify technically whether spell and rare-weapon collections aggregate across characters, and whether weapon drops/trades or bottomless-box transfers are recognized as acquisition events. These are implementation-relevant questions for #3, not blockers for the player-facing requirement list.

## Sources

1. [Steam achievement listing for DARK SOULS™: REMASTERED](https://steamcommunity.com/achievements/570940) — primary source for the 41 achievement names and displayed descriptions.
2. [The Dark Soul - 100% Achievement Guide for Dark Souls Remastered](https://steamcommunity.com/sharedfiles/filedetails/?id=3404455528) — secondary source used for preliminary requirement breakdowns and access context. Community guide; individual claims require corroboration where noted.
3. [TrueAchievements — Dark Souls: Remastered achievements](https://www.trueachievements.com/game/dark-souls-remastered/achievements) — independent cross-check of the achievement list and descriptions.

4. [Dark Souls Wiki (Fandom) — Covenants](https://darksouls.fandom.com/wiki/Covenant) and individual covenant pages — joining conditions, leaders, prerequisites, and covenant-specific restrictions.
5. [Dark Souls Wiki (Fandom) — Sorcery](https://darksouls.fandom.com/wiki/Sorcery_(Dark_Souls)), [Pyromancy](https://darksouls.fandom.com/wiki/Pyromancy_(Dark_Souls)), and [Miracle](https://darksouls.fandom.com/wiki/Miracle_(Dark_Souls)) — base-game spell lists, acquisition sources, and DLC exclusions.
6. [Dark Souls Wiki (Fandom) — Knight's Honor](https://darksouls.fandom.com/wiki/Knight%27s_Honor) — rare-weapon categories, boss-soul crafting, tail weapons, drops, and static loot.
7. [Steam Community — Achievement Checklist](https://steamcommunity.com/sharedfiles/filedetails/?id=2672560105) — cross-check of all nine covenant achievements, ten upgrade paths, spell collection counts, and the commonly circulated 50-item rare-weapon checklist. Used as a secondary checklist, not as sole authority for disputed entries.
8. [Fextralife — Dark Souls Wiki](https://darksouls.wiki.fextralife.com/Dark+Souls+Wiki) — preferred secondary reference for item, NPC, boss, and upgrade mechanics; individual page-level citations will be added where directly used.
9. [GameFAQs — Magic Guide](https://gamefaqs.gamespot.com/pc/230460-dark-souls-remastered/faqs/81776) — supplemental cross-check for spell acquisition and NPC quest dependencies.

10. [Dark Souls Wiki (Wikidot) — Rare Weapons](https://darksouls.wikidot.com/rare-weapons) — detailed 47-item checklist; explicitly places Gargoyle Tail Axe, Demon's Catalyst, and Izalith Catalyst under `Not needed`, and notes uncertainty about Steam cross-character tracking.
11. [Goldphantom — Dark Souls Remastered Achievement Tracker](https://www.goldphantom.com/tools/ds1/achievement-tracker/) — interactive 47-entry checklist. It agrees with Wikidot's count, but its source provenance is not established here, so it is not treated as independent confirmation.
12. [Steam Community — Achievement Checklist: Dark Souls - Remastered](https://steamcommunity.com/sharedfiles/filedetails/?id=2672560105) — popular 50-item checklist; its author explicitly marks Gargoyle Tail Axe, Demon's Catalyst, and Izalith Catalyst as unconfirmed rather than established requirements.
13. [Achievement Guides — Dark Souls](https://achievementguides.com/guides/dark-souls) — explicitly labels the three disputed weapons as not required; likely corroborative community guidance, not primary evidence.
14. [Steam Community — Knight's Honor Not Working (DSR)](https://steamcommunity.com/app/570940/discussions/0/1697174779843297497) — illustrates the difficulty of interpreting failed unlock reports: the original poster had a broad collection but commenters identify other possible missing requirements, including all three Sif soul weapons.
15. [Steam Community — 100% Achievement Guide: Dark Souls - Remastered](https://steamcommunity.com/sharedfiles/filedetails/?id=2673148886) — includes the 50-item interpretation while explicitly acknowledging that the three disputed entries are unconfirmed.
16. [Dark Souls Wiki (Wikidot) — Achievements](https://darksouls.wikidot.com/achievements) — covenant achievement prompt trigger; collection achievement character-scope notes, including the Prayer of a Maiden exception.
17. [Dark Souls Wiki (Wikidot) — Covenants](https://darksouls.wikidot.com/covenants) — confirms that selecting `Join Covenant` and waiting for the confirmation prompt unlocks the achievement without choosing Yes or No.
18. [Dark Souls Wiki (Fandom) — Way of White](https://darksouls.fandom.com/wiki/Way_of_White) — Knight and Cleric starting-class exception for the Way of White achievement.
19. [Dark Souls Wiki (Fandom) — Crystal Ember](https://darksouls.fandom.com/wiki/Crystal_Ember) and [Crystal upgrade path](https://darksouls.fandom.com/wiki/Crystal_(upgrade_path)) — Crystal Ember is required for the Giant Blacksmith to ascend a +10 standard weapon to the Crystal path.
20. [Steam Community — DARK SOULS: REMASTERED 100% Guide](https://steamcommunity.com/sharedfiles/filedetails/?id=2857641453) — cross-checks the one-character spell collection guidance and covenant access routes; secondary source.
21. [Goldphantom — Dark Souls Remastered Achievement Tracker](https://www.goldphantom.com/tools/ds1/achievement-tracker/) — structured lists of the 24 sorceries, 19 pyromancies, and 23 miracles, including NPC sources, covenant ranks, and missable quest conditions; useful cross-check, not proof of internal Steam aggregation.
22. [Dark Souls Wiki (Wikidot) — Laurentius](https://darksouls.wikidot.com/laurentius) — confirms that answering Yes to Laurentius's question about advanced pyromancy causes him to leave and permanently removes access to Iron Flesh and Flash Sweat for that cycle.
23. [Hundopath — Dark Souls Remastered Missables](https://hundopath.com/games/dark-souls-remastered/missables) — detailed missable checks for Quelana, Reah, Laurentius, Logan, and collection achievements; used as a practical cross-check.
24. [Goldphantom — NPC Quest Tracker](https://www.goldphantom.com/tools/ds1/npc-quest-tracker/) — cross-checks Reah, Laurentius, Quelana, Logan, and Siegmeyer quest dependencies.
25. [Steam Community — Bond of a Pyromancer Guide](https://steamcommunity.com/sharedfiles/filedetails/?id=2072113179) — identifies Iron Flesh and Flash Sweat as missable if Laurentius is told about advanced pyromancy; confirms the Chaos Servant spell rewards.
26. [Steam Community — Dark Souls Remastered 100% Achievement Guide](https://steamcommunity.com/sharedfiles/filedetails/?id=1393232553) — states Knight's Honor and weapon ascension achievements can be earned from weapons dropped by another player, and that Knight's Honor items must be on one character.
27. [Dark Souls Wiki (Wikidot) — Trophies](https://darksouls.wikidot.com/trophies) — conflicts with the Achievements page on cross-character spell collection scope; also describes weapon-trade acquisition.
13. [TrueAchievements — Knight's Honor](https://www.trueachievements.com/a154449/knights-honor-achievement) — cross-check of weapon categories and acquisition methods; its list conflicts with Wikidot on the three disputed entries.
14. [Reddit — Is Knight's Honor Tracked Across Characters In Remastered Steam?](https://www.reddit.com/r/darksouls/comments/1bhgvoq) — DSR-specific player reports that the achievement requires all items on one character; anecdotal evidence only.
15. [Dark Souls Wiki (Fandom) — Knight's Honor](https://darksouls.fandom.com/wiki/Knight%27s_Honor) — item acquisition references and same-character statement; some listed drops conflict with the 47-item Wikidot / Goldphantom checklist.

## Change log

- **2026-12-14:** Created initial inventory and preliminary breakdown of story progression, boss defeat, and ending achievements.
- **2026-12-14:** Added first-pass requirements for all nine covenant achievements, ten weapon reinforcement achievements, three spell collection achievements, Knight's Honor, and The Dark Soul. Identified the remaining material uncertainties for a focused verification pass.
- **2026-12-14:** Verification pass revised Knight's Honor to a provisional 47-item core. Gargoyle Tail Axe, Demon's Catalyst, and Izalith Catalyst are retained as precautionary items to collect where practical; they are not treated as confirmed mandatory requirements.
- **2026-12-14:** Verified the general covenant achievement trigger: selecting `Join Covenant` and reaching the confirmation prompt is sufficient; accepting membership is not required. Clarified the Way of White starting-class exception.
- **2026-12-14:** Clarified character/cycle scope for collection achievements: Knight's Honor, Wisdom of a Sage, and Bond of a Pyromancer require one character, with collection allowed across NG cycles. Prayer of a Maiden cross-character aggregation remains unresolved due to conflicting sources.
- **2026-12-14:** Corrected the Crystal Weapon upgrade requirements to include the Crystal Ember given to the Giant Blacksmith.
- **2026-12-14:** Expanded spell missability notes: Laurentius's unique pyromancies, Quelana's appearance window and Fire Tempest reward, Logan's Archives stock and White Dragon Breath, Reah's limited survival window and unique miracles, Siegmeyer's Emit Force reward, and covenant-rank spell rewards.
- **2026-12-14:** Reclassified cross-character collection scope for Bond of a Pyromancer and Prayer of a Maiden as unresolved because two Wikidot pages and Steam guides conflict. One-character collection remains the safe assumption; Steam DSR behavior is deferred to #3.
- **2026-12-14:** Added the reported ability to obtain weapon-collection and weapon-ascension achievements through player-dropped weapons as an acquisition alternative; technical behavior remains suitable for validation in #3.
- **2026-12-14:** Recorded Demon's Spear as excluded from the provisional Knight's Honor set based on an achievement-specific checklist; the three previously disputed items remain precautionary.
