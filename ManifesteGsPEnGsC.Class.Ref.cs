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
using System.IO;

using GsPFacade = GalacticShrine.GsP.GsP;

using GalacticShrine.Stockage.GsP;

namespace GalacticShrine.Configuration.GsP {

	/**
	 * <summary>
	 *   [FR] Fournit une passerelle optionnelle pour intégrer un manifeste GsP au format GsC dans un paquet GsP.<br/>
	 *   [EN] Provides an optional bridge to embed a GsP manifest in GsC format inside a GsP package.
	 * </summary>
	 * <remarks>
	 *   [FR] Le manifeste JSON <c>manifest.GsP.json</c> reste le manifeste interne officiel du moteur GsP.
	 *        Cette classe ajoute seulement une représentation GsC complémentaire côté GalacticShrine.Configuration.<br/>
	 *   [EN] The JSON manifest <c>manifest.GsP.json</c> remains the official internal manifest of the GsP engine.
	 *        This class only adds a complementary GsC representation from GalacticShrine.Configuration.
	 * </remarks>
	 **/
	public static class ManifesteGsPEnGsC {

		/**
		 * <summary>
		 *   [FR] Nom interne recommandé pour le manifeste GsP optionnel au format GsC.<br/>
		 *   [EN] Recommended internal name for the optional GsP manifest in GsC format.
		 * </summary>
		 **/
		public const string NomInterneParDefaut = "manifest.GsP.GsC";

		/**
		 * <summary>
		 *   [FR] Métadonnée interne associée au fichier manifeste GsC.<br/>
		 *   [EN] Internal metadata associated with the GsC manifest file.
		 * </summary>
		 **/
		public const string MetaParDefaut = "GsP Manifest GsC";

		/**
		 * <summary>
		 *   [FR] Convertit un manifeste GsP en contenu GsC.<br/>
		 *   [EN] Converts a GsP manifest into GsC content.
		 * </summary>
		 **/
		public static string ConvertirEnGsC(ManifesteGsP Manifeste)
			=> ManifesteGsPDepuisGsC.ConvertirEnGsC(Manifeste: Manifeste);

		/**
		 * <summary>
		 *   [FR] Reconstruit un manifeste GsP depuis du contenu GsC.<br/>
		 *   [EN] Rebuilds a GsP manifest from GsC content.
		 * </summary>
		 **/
		public static ManifesteGsP DepuisGsC(string ContenuGsC)
			=> ManifesteGsPDepuisGsC.DepuisGsC(ContenuGsC: ContenuGsC);

		/**
		 * <summary>
		 *   [FR] Ajoute au paquet un manifeste GsC construit depuis les paramètres actuels du paquet.<br/>
		 *   [EN] Adds to the package a GsC manifest built from the package's current parameters.
		 * </summary>
		 * <remarks>
		 *   [FR] L'objet retourné doit rester vivant jusqu'à l'appel à <c>Enregistrer</c>, car il maintient le fichier temporaire source.<br/>
		 *   [EN] The returned object must remain alive until <c>Enregistrer</c> is called, because it keeps the temporary source file available.
		 * </remarks>
		 **/
		public static ManifesteGsPEnGsCTemporaire AjouterAuPaquetDepuisParametres(
			GsPFacade Paquet,
			string NomDuPaquet,
			string Createur,
			string NomInterne = NomInterneParDefaut
		) {

			ArgumentNullException.ThrowIfNull(Paquet);

			ManifesteGsP Manifeste = Paquet.Parametres.Manifeste.CreerManifeste(NomDuPaquet: NomDuPaquet, Createur: Createur);
			return AjouterAuPaquet(Paquet: Paquet, Manifeste: Manifeste, NomInterne: NomInterne);
		}

		/**
		 * <summary>
		 *   [FR] Ajoute au paquet un manifeste GsC construit depuis un manifeste GsP existant.<br/>
		 *   [EN] Adds to the package a GsC manifest built from an existing GsP manifest.
		 * </summary>
		 * <remarks>
		 *   [FR] L'objet retourné doit rester vivant jusqu'à l'appel à <c>Enregistrer</c>, car il maintient le fichier temporaire source.<br/>
		 *   [EN] The returned object must remain alive until <c>Enregistrer</c> is called, because it keeps the temporary source file available.
		 * </remarks>
		 **/
		public static ManifesteGsPEnGsCTemporaire AjouterAuPaquet(
			GsPFacade Paquet,
			ManifesteGsP Manifeste,
			string NomInterne = NomInterneParDefaut
		) {

			ArgumentNullException.ThrowIfNull(Paquet);
			ManifesteGsP.Valider(Manifeste: Manifeste);

			return AjouterContenuAuPaquet(
				Paquet: Paquet,
				ContenuGsC: ConvertirEnGsC(Manifeste: Manifeste),
				NomInterne: NomInterne
			);
		}

		/**
		 * <summary>
		 *   [FR] Ajoute au paquet un contenu GsC déjà préparé.<br/>
		 *   [EN] Adds already prepared GsC content to the package.
		 * </summary>
		 **/
		public static ManifesteGsPEnGsCTemporaire AjouterContenuAuPaquet(
			GsPFacade Paquet,
			string ContenuGsC,
			string NomInterne = NomInterneParDefaut
		) {

			ArgumentNullException.ThrowIfNull(Paquet);

			if(string.IsNullOrWhiteSpace(ContenuGsC))
				throw new ArgumentException("Le contenu GsC du manifeste ne peut pas être vide. / GsC manifest content cannot be empty.", nameof(ContenuGsC));

			if(string.IsNullOrWhiteSpace(NomInterne))
				throw new ArgumentException("Le nom interne du manifeste GsC ne peut pas être vide. / Internal GsC manifest name cannot be empty.", nameof(NomInterne));

			string RepertoireTemporaire = Path.Combine(Path.GetTempPath(), "GsP-Manifeste-GsC", Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(RepertoireTemporaire);

			string CheminTemporaire = Path.Combine(RepertoireTemporaire, Path.GetFileName(NomInterneParDefaut));
			File.WriteAllText(CheminTemporaire, ContenuGsC, ConstantesGsP.EncodageManifeste);

			try {

				Paquet.AjouterFichier(CheminTemporaire, NomInterne, MetaParDefaut);

				return new ManifesteGsPEnGsCTemporaire(
					RepertoireTemporaire: RepertoireTemporaire,
					CheminTemporaire: CheminTemporaire,
					NomInterne: NomInterne
				);
			}
			catch {

				SupprimerRepertoireTemporaire(RepertoireTemporaire: RepertoireTemporaire);
				throw;
			}
		}

		/**
		 * <summary>
		 *   [FR] Indique si un paquet ouvert contient le manifeste GsC optionnel.<br/>
		 *   [EN] Indicates whether an opened package contains the optional GsC manifest.
		 * </summary>
		 **/
		public static bool Contient(GsPFacade Paquet, string NomInterne = NomInterneParDefaut) {

			ArgumentNullException.ThrowIfNull(Paquet);

			foreach((string Nom, _, _) in Paquet.Lister()) {

				if(string.Equals(Nom, NomInterne, StringComparison.OrdinalIgnoreCase))
					return true;
			}

			return false;
		}

		/**
		 * <summary>
		 *   [FR] Lit le contenu GsC du manifeste optionnel depuis un paquet ouvert.<br/>
		 *   [EN] Reads the GsC content of the optional manifest from an opened package.
		 * </summary>
		 **/
		public static string LireGsC(GsPFacade Paquet, string NomInterne = NomInterneParDefaut) {

			ArgumentNullException.ThrowIfNull(Paquet);
			return Paquet.LireTexte(NomInterne: NomInterne, Encodage: ConstantesGsP.EncodageManifeste);
		}

		/**
		 * <summary>
		 *   [FR] Lit et reconstruit le manifeste GsP depuis le manifeste GsC optionnel d'un paquet ouvert.<br/>
		 *   [EN] Reads and rebuilds the GsP manifest from the optional GsC manifest of an opened package.
		 * </summary>
		 **/
		public static ManifesteGsP LireDepuisPaquet(GsPFacade Paquet, string NomInterne = NomInterneParDefaut)
			=> DepuisGsC(ContenuGsC: LireGsC(Paquet: Paquet, NomInterne: NomInterne));

		private static void SupprimerRepertoireTemporaire(string RepertoireTemporaire) {

			try {

				if(Directory.Exists(RepertoireTemporaire))
					Directory.Delete(RepertoireTemporaire, recursive: true);
			}
			catch(IOException) {
			}
			catch(UnauthorizedAccessException) {
			}
		}
	}

	/**
	 * <summary>
	 *   [FR] Représente le fichier temporaire utilisé pour injecter un manifeste GsC dans un paquet GsP.<br/>
	 *   [EN] Represents the temporary file used to inject a GsC manifest into a GsP package.
	 * </summary>
	 **/
	public sealed class ManifesteGsPEnGsCTemporaire : IDisposable {

		private bool _EstDispose;

		/**
		 * <summary>
		 *   [FR] Répertoire temporaire contenant le manifeste GsC source.<br/>
		 *   [EN] Temporary directory containing the source GsC manifest.
		 * </summary>
		 **/
		public string RepertoireTemporaire { get; }

		/**
		 * <summary>
		 *   [FR] Chemin du fichier temporaire GsC source.<br/>
		 *   [EN] Path of the temporary source GsC file.
		 * </summary>
		 **/
		public string CheminTemporaire { get; }

		/**
		 * <summary>
		 *   [FR] Nom interne du manifeste GsC dans le paquet.<br/>
		 *   [EN] Internal name of the GsC manifest inside the package.
		 * </summary>
		 **/
		public string NomInterne { get; }

		internal ManifesteGsPEnGsCTemporaire(string RepertoireTemporaire, string CheminTemporaire, string NomInterne) {

			this.RepertoireTemporaire = RepertoireTemporaire;
			this.CheminTemporaire = CheminTemporaire;
			this.NomInterne = NomInterne;
		}

		/**
		 * <summary>
		 *   [FR] Supprime le répertoire temporaire associé au manifeste GsC.<br/>
		 *   [EN] Deletes the temporary directory associated with the GsC manifest.
		 * </summary>
		 **/
		public void Dispose() {

			if(_EstDispose)
				return;

			_EstDispose = true;

			try {

				if(Directory.Exists(RepertoireTemporaire))
					Directory.Delete(RepertoireTemporaire, recursive: true);
			}
			catch(IOException) {
			}
			catch(UnauthorizedAccessException) {
			}
		}
	}
}
