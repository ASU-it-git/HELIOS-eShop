using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DF.Helios.HelperAPI.DTO
{
    /// <summary>
    /// Payload for creating new customer - both FO and PO
    /// </summary>
    public class NewCustomerDto
    {
        public bool IsFirm { get; set; }
        public Address BillingAddress { get; set; }
        public Address? ShippingAddress { get; set; }

        public string? Phone { get; set; }
        public string? Email { get; set; }

        public string? FirmName { get; set; }

        public string? IC { get; set; }
        public string? DIC { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? TitleBefore { get; set; }
        public string? TitleAfter { get; set; } 

        public string Position { get; set; }
        public string Department { get; set; }

        public string LoginEmail { get; set; }

        public string Note { get; set; }

        /*
Vytvoření oraganizace obnášelo z eshopu udělat toto
do tabulky TabCisOrg vložit tyto sloupce
'ICO'
'DIC'
'Nazev'
'Jmeno'
'Prijmeni'
'Misto'
'Ulice'
'PopCislo'
'OrCislo'
'PSC'

do tabulky TabCisOrg_EXT
ID
_WEB = 1

do tabulky TabCisKOs
'Cislo'
'Jmeno'
'Prijmeni'

do tabulky **TabVztahOrgKOs **
'IDOrg' => $newOrg->ID,
'IDCisKOs' => $newKOS->ID,
'Funkce' => $Funkce,
'Oddeleni' => $Oddeleni,
'Poznamka' => $Poznamka

do tabulky TabKontakty
// kontakt - username
'IDOrg' => $newOrg->ID,
'IDCisKOs' => $newKOS->ID,
'Druh' => 4,
'Spojeni' => $Email

// kontakt - email
'IDOrg' => $newOrg->ID,
'IDCisKOs' => $newKOS->ID,
'Druh' => 6,
'Spojeni' => $Email

// kontakt - email
'IDOrg' => $newOrg->ID,
'IDCisKOs' => $newKOS->ID,
'Druh' => 2,
'Spojeni' => $Phone

                */
    }
}