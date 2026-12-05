# DownCraft V4 – RTM Tool pour Minecraft PS3

Outil de modding en temps réel (RTM) pour **Minecraft: PlayStation 3 Edition**, en C# WinForms (.NET Framework 4.7.2).
Il se connecte à la console par **TMAPI**, **CCAPI** ou **PS3MAPI (HEN)** et modifie la mémoire du jeu pour activer des options : Host, Non-Host, Visions, Mini-Games, Name Changer, Real-Time Editing, SPRX…

## Version du jeu prise en charge

- **Minecraft: PlayStation 3 Edition – BLES01976** (disque européen), avec la **dernière mise à jour (1.84)**.
- Les options écrivent à des adresses mémoire fixes. Avec une autre version du jeu (BLUS, NPEB/NPUB, jeu pas à jour…), elles ne fonctionnent pas ou font planter Minecraft.

## Prérequis

- Windows avec **.NET Framework 4.7.2** ou plus récent.
- Une PS3 en **CFW** ou **HEN** sur le même réseau local que le PC, et selon le mode de connexion :
  - **CCAPI** : CCAPI installé sur le PC et sur la console ;
  - **TMAPI** : ProDG Target Manager (SN Systems) installé, console DEX ;
  - **HEN** : PS3MAPI (webMAN MOD) actif sur la console. CCAPI doit aussi être installé sur le PC, car l'outil lit la température et le firmware par CCAPI.

## Utilisation

1. Télécharge le `.zip` dans l'onglet [Releases](../../releases), puis extrais-le dans un dossier.
2. Lance `DownCraftUI.exe`. Les fichiers `Guna.UI.dll` et `Guna.UI2.dll` doivent rester à côté de l'exe.
3. Clique sur **Connect** et choisis le mode : **Oui** = TMAPI, **Non** = CCAPI, **Annuler** = HEN.
4. Choisis la console ou entre son IP, puis active les options une fois dans un monde.

## Compiler

1. Ouvre `DownCraftUI.sln` dans Visual Studio 2019 ou plus récent, avec la charge de travail « Développement .NET Desktop ».
2. Lance la génération en **Release**. L'exe est produit dans `DownCraftUI/bin/Release/`.

Ou bien, en ligne de commande :

```powershell
msbuild DownCraftUI.sln /p:Configuration=Release
```

Les DLL Guna sont dans `DownCraftUI/lib/`. Aucun paquet NuGet n'est nécessaire.

## Avertissements

- **Risque de bannissement** : utiliser des mods en ligne sur le PSN va à l'encontre des conditions d'utilisation de Sony et de Mojang, et peut faire bannir ta console. Plusieurs options (gel ou renvoi au XMB d'autres joueurs, etc.) gênent les autres joueurs. Utilise l'outil de préférence dans tes propres mondes, hors ligne ou entre amis consentants.
- Logiciel fourni **tel quel**, sans garantie. Utilisation à tes propres risques.
- **Guna.UI / Guna.UI2** sont des bibliothèques d'interface tierces de Sobatdata Software, soumises à leur propre licence.

## Crédits

- **DownCraft RTM** : auteur original *Misakiii*.
- **PS3Lib** (CCAPI, TMAPI) : iMCSx. **PS3ManagerAPI** : _NzV_.
