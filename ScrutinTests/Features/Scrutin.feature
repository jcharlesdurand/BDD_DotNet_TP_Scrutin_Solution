Feature: Scrutin Majoritaire

En tant que client de l'API à la clôture d'un scrutin
	Je souhaite calculer le résultat du scrutin
	Pour obtenir le vainqueur du vote

	- Pour obtenir un vainqueur, le scrutin doit être clôturé
	- Si un candidat obtient > 50% des voix, il est déclaré vainqueur
	- On veut pouvoir afficher le nombre de votes pour chaque candidat et le pourcentage correspondant à la clôture du scrutin.
	- Si aucun candidat n'a plus de 50%, alors on garde les 2 candidats correspondants aux meilleurs pourcentages et il y aura un deuxième tour de scrutin
	- Il ne peut y avoir que deux tours de scrutins maximums
	- Sur le dernier tour de scrutin, le vainqueur est le candidat ayant le pourcentage de vote le plus élevé
	- Si on a une égalité sur un dernier tour, on ne peut pas déterminer de vainqueur

	Evolution
	- Gestion des égalités sur le 2ème et 3ème candidat sur un premier tour
		- Règle métier choisie: en cas d'égalité au premier tour, le candidat le plus âgé est qualifié au deuxième tour
	- Gestion du vote blanc
		- Règle métier choisie: les votes blancs ou nuls ne sont pas comptabilisés dans les suffrages exprimés
								, mais ils sont décomptés à part et on veut pouvoir en connaître le nombre pour chaque tour 

Scenario: Aucun vainqueur ne peut être désigné avant la clôture
  Given les candidats suivants
    | Nom        | DateDeNaissance |
    | candidat 1 | Jan 1, 1990     |
    | candidat 2 | Jun 15, 1995    |
  And le tour de scrutin est ouvert
  And le vote des electeurs est le suivant
    | Nom        | Nombre de vote |
    | candidat 1 | 6              |
    | candidat 2 | 2              |
  Then tant que le scrutin n'est pas clôturé, aucun vainqueur ne peut être désigné

Scenario: Un candidat obtient plus de 50% des voix au premier tour
  Given les candidats suivants
    | Nom        | DateDeNaissance |
    | candidat 1 | Jan 1, 1990     |
    | candidat 2 | Jun 15, 1995    |
    | candidat 3 | Feb 3, 1988     |
  And le tour de scrutin est ouvert
  And le vote des electeurs est le suivant
    | Nom        | Nombre de vote |
    | candidat 1 | 6              |
    | candidat 2 | 3              |
    | candidat 3 | 1              |
  When le scrutin est clôturé
  Then le vainqueur du scrutin est candidat 1
  And le résultat du scrutin est le suivant
    | Nom        | Nombre de vote | pourcentage |
    | candidat 1 | 6              | 60          |
    | candidat 2 | 3              | 30          |
    | candidat 3 | 1              | 10          |

Scenario: Aucune majorité absolue, les deux meilleurs sont qualifiés
  Given les candidats suivants
    | Nom        | DateDeNaissance |
    | candidat 1 | Jan 1, 1990     |
    | candidat 2 | Jun 15, 1995    |
    | candidat 3 | Feb 3, 1988     |
  And le tour de scrutin est ouvert
  And le vote des electeurs est le suivant
    | Nom        | Nombre de vote |
    | candidat 1 | 5              |
    | candidat 2 | 3              |
    | candidat 3 | 2              |
  When le scrutin est clôturé
  Then il n'y a pas de vainqueur
  And le résultat du scrutin est le suivant
    | Nom        | Nombre de vote | pourcentage |
    | candidat 1 | 5              | 50          |
    | candidat 2 | 3              | 30          |
    | candidat 3 | 2              | 20          |
  And un autre tour de scrutin est possible
  And les candidats suivants sont qualifiés
    | Nom        |
    | candidat 1 |
    | candidat 2 |

Scenario: Le vainqueur est désigné au second tour
  Given les candidats suivants
    | Nom        | DateDeNaissance |
    | candidat 1 | Jan 1, 1990     |
    | candidat 2 | Jun 15, 1995    |
    | candidat 3 | Feb 3, 1988     |
  And le tour de scrutin est ouvert
  And le vote des electeurs est le suivant
    | Nom        | Nombre de vote |
    | candidat 1 | 5              |
    | candidat 2 | 3              |
    | candidat 3 | 2              |
  When le scrutin est clôturé
  Then il n'y a pas de vainqueur
  When un nouveau tour de scrutin est ouvert
  And le vote des electeurs est le suivant
    | Nom        | Nombre de vote |
    | candidat 1 | 4              |
    | candidat 2 | 6              |
  And le scrutin est clôturé
  Then le vainqueur du scrutin est candidat 2

Scenario: Égalité au second tour, aucun vainqueur ne peut être déterminé
  Given les candidats suivants
    | Nom        | DateDeNaissance |
    | candidat 1 | Jan 1, 1990     |
    | candidat 2 | Jun 15, 1995    |
    | candidat 3 | Feb 3, 1988     |
  And le tour de scrutin est ouvert
  And le vote des electeurs est le suivant
    | Nom        | Nombre de vote |
    | candidat 1 | 5              |
    | candidat 2 | 3              |
    | candidat 3 | 2              |
  When le scrutin est clôturé
  Then il n'y a pas de vainqueur
  When un nouveau tour de scrutin est ouvert
  And le vote des electeurs est le suivant
    | Nom        | Nombre de vote |
    | candidat 1 | 5              |
    | candidat 2 | 5              |
  And le scrutin est clôturé
  Then il n'y a pas de vainqueur
  And aucun autre tour de scrutin n'est possible

##############  Evolutions ##############

Scenario: Égalité sur les 2ème et 3ème candidats, le plus âgé est qualifié
  Given les candidats suivants
    | Nom        | DateDeNaissance |
    | candidat 1 | Jan 1, 1999     |
    | candidat 2 | Jun 15, 1995    |
    | candidat 3 | Jan 2, 1999     |
  And le tour de scrutin est ouvert
  And le vote des electeurs est le suivant
    | Nom        | Nombre de vote |
    | candidat 1 | 2              |
    | candidat 2 | 3              |
    | candidat 3 | 2              |
  When le scrutin est clôturé
  Then il n'y a pas de vainqueur
  And le résultat du scrutin est le suivant
    | Nom        | Nombre de vote | pourcentage |
    | candidat 1 | 2              | 28.57       |
    | candidat 2 | 3              | 42.86       |
    | candidat 3 | 2              | 28.57       |
  And un autre tour de scrutin est possible
  And les candidats suivants sont qualifiés
    | Nom        |
    | candidat 2 |
    | candidat 1 |

Scenario: Les votes blancs sont exclus des suffrages exprimés mais décomptés
  Given les candidats suivants
    | Nom        | DateDeNaissance |
    | candidat 1 | Jan 1, 1990     |
    | candidat 2 | Jun 15, 1995    |
  And le tour de scrutin est ouvert
  And le vote des electeurs est le suivant
    | Nom        | Nombre de vote |
    | candidat 1 | 6              |
    | candidat 2 | 2              |
  And il y a 2 votes blancs
  When le scrutin est clôturé
  Then le vainqueur du scrutin est candidat 1
  And le résultat du scrutin est le suivant
    | Nom        | Nombre de vote | pourcentage |
    | candidat 1 | 6              | 75          |
    | candidat 2 | 2              | 25          |
  And le nombre de votes blancs pour ce tour est 2