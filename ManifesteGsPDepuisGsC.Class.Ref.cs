/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using GalacticShrine.Modele.Configuration.GsC;
using GalacticShrine.Stockage.GsP;

namespace GalacticShrine.Configuration.GsP {

	/**
	 * <summary>
	 *   [FR] Fournit les helpers d'intégration entre le manifeste GsP officiel et le format GsC.<br/>
	 *   [EN] Provides integration helpers between the official GsP manifest and the GsC format.
	 * </summary>
	 * <remarks>
	 *   [FR] Cette classe se trouve volontairement dans GalacticShrine.Configuration afin de garder GalacticShrine indépendant de GsC/GsCc.<br/>
	 *   [EN] This class intentionally lives in GalacticShrine.Configuration to keep GalacticShrine independent from GsC/GsCc.
	 * </remarks>
	 **/
	public static class ManifesteGsPDepuisGsC {

		/**
		 * <summary>
		 *   [FR] Section principale du manifeste GsP en GsC.<br/>
		 *   [EN] Main GsP manifest section in GsC.
		 * </summary>
		 **/
		public const string SectionPackage = "Package";

		/**
		 * <summary>
		 *   [FR] Section auteur du manifeste GsP en GsC.<br/>
		 *   [EN] GsP manifest author section in GsC.
		 * </summary>
		 **/
		public const string SectionAuteur = "Package::Auteur";

		/**
		 * <summary>
		 *   [FR] Section des métadonnées libres du manifeste GsP en GsC.<br/>
		 *   [EN] GsP manifest free metadata section in GsC.
		 * </summary>
		 **/
		public const string SectionMetadonnees = "Package::Metadonnees";

		/**
		 * <summary>
		 *   [FR] Convertit un manifeste GsP en données GsC.<br/>
		 *   [EN] Converts a GsP manifest into GsC data.
		 * </summary>
		 **/
		public static DonneesGsC ConvertirEnDonnees(ManifesteGsP Manifeste) {

			ManifesteGsP.Valider(Manifeste);

			DonneesGsC Donnees = new();

			SectionGsC Package = new(Nom: SectionPackage);
			Package.Ajouter(Cle: "Format", Valeur: ValeurGsC.DepuisChaine(Valeur: Manifeste.Format));
			Package.Ajouter(Cle: "VersionFormat", Valeur: ValeurGsC.DepuisEntier(Valeur: Manifeste.VersionFormat));
			Package.Ajouter(Cle: "Nom", Valeur: ValeurGsC.DepuisChaine(Valeur: Manifeste.Nom));
			Package.Ajouter(Cle: "Version", Valeur: ValeurGsC.DepuisChaine(Valeur: Manifeste.Version));
			Package.Ajouter(Cle: "Type", Valeur: ValeurGsC.DepuisChaine(Valeur: Manifeste.Type));
			Package.Ajouter(Cle: "Description", Valeur: ValeurGsC.DepuisChaine(Valeur: Manifeste.Description));
			Package.Ajouter(Cle: "DateCreationUtc", Valeur: ValeurGsC.DepuisChaine(Valeur: Manifeste.DateCreationUtc.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture)));
			Donnees.AjouterSection(Section: Package);

			SectionGsC Auteur = new(Nom: "Auteur");
			Auteur.Ajouter(Cle: "Nom", Valeur: ValeurGsC.DepuisChaine(Valeur: Manifeste.Auteur));
			Donnees.AjouterSectionParChemin(CheminDeSection: SectionAuteur, Section: Auteur);

			if(Manifeste.Metadonnees.Count > 0) {

				SectionGsC Metadonnees = new(Nom: "Metadonnees");

				foreach(KeyValuePair<string, string> Entree in Manifeste.Metadonnees) {

					Metadonnees.Ajouter(Cle: Entree.Key, Valeur: ValeurGsC.DepuisChaine(Valeur: Entree.Value));
				}

				Donnees.AjouterSectionParChemin(CheminDeSection: SectionMetadonnees, Section: Metadonnees);
			}

			return Donnees;
		}

		/**
		 * <summary>
		 *   [FR] Convertit un manifeste GsP en texte GsC canonique.<br/>
		 *   [EN] Converts a GsP manifest into canonical GsC text.
		 * </summary>
		 **/
		public static string ConvertirEnGsC(ManifesteGsP Manifeste) {

			global::GalacticShrine.Configuration.GsC Configuration = new();
			return Configuration.Formater(Donnees: ConvertirEnDonnees(Manifeste: Manifeste));
		}

		/**
		 * <summary>
		 *   [FR] Reconstruit un manifeste GsP depuis des données GsC.<br/>
		 *   [EN] Rebuilds a GsP manifest from GsC data.
		 * </summary>
		 **/
		public static ManifesteGsP DepuisDonnees(DonneesGsC Donnees) {

			ArgumentNullException.ThrowIfNull(Donnees);

			if(!Donnees.ContientSection(NomDeLaSection: SectionPackage))
				throw new FormatException(message: $"La section GsC '{SectionPackage}' est obligatoire pour construire un manifeste GsP.");

			SectionGsC Package = Donnees[SectionPackage];
			SectionGsC? Auteur = Donnees.ContientSection(NomDeLaSection: SectionAuteur) ? Donnees[SectionAuteur] : null;
			SectionGsC? Metadonnees = Donnees.ContientSection(NomDeLaSection: SectionMetadonnees) ? Donnees[SectionMetadonnees] : null;

			ManifesteGsP Manifeste = new() {
				Format = LireChaine(Section: Package, Cle: "Format", Defaut: ConstantesGsP.Signature),
				VersionFormat = (int)LireEntier(Section: Package, Cle: "VersionFormat", Defaut: ConstantesGsP.VersionManifeste),
				Nom = LireChaine(Section: Package, Cle: "Nom", Defaut: string.Empty),
				Version = LireChaine(Section: Package, Cle: "Version", Defaut: string.Empty),
				Type = LireChaine(Section: Package, Cle: "Type", Defaut: string.Empty),
				Auteur = Auteur is null ? LireChaine(Section: Package, Cle: "Auteur", Defaut: string.Empty) : LireChaine(Section: Auteur, Cle: "Nom", Defaut: string.Empty),
				Description = LireChaine(Section: Package, Cle: "Description", Defaut: string.Empty),
				DateCreationUtc = LireDateUtc(Section: Package, Cle: "DateCreationUtc", Defaut: DateTime.UtcNow)
			};

			if(Metadonnees is not null) {

				foreach(ProprieteGsC Propriete in Metadonnees.Proprietes) {

					Manifeste.Metadonnees[Propriete.Cle] = Propriete.Valeur.Chaine;
				}
			}

			ManifesteGsP.Valider(Manifeste: Manifeste);
			return Manifeste;
		}

		/**
		 * <summary>
		 *   [FR] Reconstruit un manifeste GsP depuis un texte GsC.<br/>
		 *   [EN] Rebuilds a GsP manifest from GsC text.
		 * </summary>
		 **/
		public static ManifesteGsP DepuisGsC(string ContenuGsC) {

			global::GalacticShrine.Configuration.GsC Configuration = new();
			return DepuisDonnees(Donnees: Configuration.Analyse(ChaineGsC: ContenuGsC));
		}

		/**
		 * <summary>
		 *   [FR] Alias explicite de <see cref="DepuisGsC"/>.<br/>
		 *   [EN] Explicit alias of <see cref="DepuisGsC"/>.
		 * </summary>
		 **/
		public static ManifesteGsP FromGsC(string ContenuGsC) => DepuisGsC(ContenuGsC: ContenuGsC);

		/**
		 * <summary>
		 *   [FR] Alias explicite de <see cref="ConvertirEnGsC"/>.<br/>
		 *   [EN] Explicit alias of <see cref="ConvertirEnGsC"/>.
		 * </summary>
		 **/
		public static string ToGsC(ManifesteGsP Manifeste) => ConvertirEnGsC(Manifeste: Manifeste);

		private static string LireChaine(SectionGsC Section, string Cle, string Defaut)
			=> Section.Contient(Cle: Cle) ? Section[Cle].Chaine : Defaut;

		private static long LireEntier(SectionGsC Section, string Cle, long Defaut)
			=> Section.Contient(Cle: Cle) ? Section[Cle].Entier : Defaut;

		private static DateTime LireDateUtc(SectionGsC Section, string Cle, DateTime Defaut) {

			if(!Section.Contient(Cle: Cle))
				return Defaut;

			if(DateTime.TryParse(
					Section[Cle].Chaine,
					CultureInfo.InvariantCulture,
					DateTimeStyles.RoundtripKind,
					out DateTime Date
				)) {

				return Date.ToUniversalTime();
			}

			return Defaut;
		}
	}
}
