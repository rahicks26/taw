namespace Taw.Core.Niqqud

/// Defined a Hebrew letter marked like you would see it in
/// texts based on the Leningrad Codex like BHS. This will be our
/// basic building block for parsing.
type NiqqudLetter =
    | ConsonantOnly of Consonant
    | VowelOnlyMarked of VowelOnlyMarked
    | CantillationOnlyMarked of CantillationOnlyMarked
    | VowelAndCantillationMarked of VowelAndCantillationOnlyMarked

/// Defines a marked consonant for Biblical Hebrew which is
/// used to build up to a fully marked Niqqud letter.
and Consonant =
    | ShinSinMarked of UnmarkedConsonant
    | DagheshMarked of UnmarkedConsonant
    | ShinSinAndDagheshMarked of UnmarkedConsonant
    | Raphe of UnmarkedConsonant
    | Plain of UnmarkedConsonant

and VowelOnlyMarked =
    {
        consonant : Consonant
        vowel : VowelMark
    }

and CantillationOnlyMarked =
    {
        consonant : Consonant
        cantillation : AccentMark
    }

and VowelAndCantillationOnlyMarked =
    {
        consonant : Consonant
        vowel : VowelMark
        cantillation : AccentMark
    }

/// Captures a fully inflected Niqqud word which may
/// contain multiple suffixes or prefixes, and optionally
/// punctuation.
type NiqqudWord =
    {
        letters : NiqqudLetter list
        option : PunctuationMark
    }

/// Captures an entire line of fully marked Hebrew.
type NiqqudLine = { text : NiqqudWord list }
