/// This module abstracts away unicode in favor of
/// strong types that are relevant to the creating
/// and parsing Niqqud texts.
[<AutoOpen>]
module Taw.Core.Niqqud.SimpleTypes

open Taw.Core.Shared

/// Captures all the possible errors related to
/// parsing or creating Niqqud texts.
type NiqqudError =
    | InvalidConsonant of char
    | InvalidVowelMark of char
    | InvalidAccentMark of char
    | InvalidPunctuationMark of char
    | InvalidDagheshOrMappiq of char
    | InvalidSinDot of char
    | InvalidShinDot of char
    | InvalidMeteg of char
    | InvalidRaphe of char

/// Parses unicode and determines if it is a valid character for a Hebrew Consonant.
/// At this level we are not able to distinguish from a Sin or Shin.
[<Struct>]
type UnmarkedConsonant =
    private
    | UnmarkedConsonant of char

    member this.isFinalForm () =
        UnmarkedConsonant.finalForms |> Seq.contains this

    member this.isGuttural () =
        UnmarkedConsonant.gutturals |> Seq.contains this

    member this.isBegadkephat () =
        UnmarkedConsonant.begadkephats |> Seq.contains this

    member this.isVowelLetter () =
        UnmarkedConsonant.vowelLetters |> Seq.contains this

    member this.isBump () =
        UnmarkedConsonant.bumps |> Seq.contains this

    member this.isSqnmlwy () =
        UnmarkedConsonant.sqnmlwys |> Seq.contains this

    member this.isAleph () = UnmarkedConsonant.aleph = this
    member this.isYod () = UnmarkedConsonant.yod = this
    member this.isHe () = UnmarkedConsonant.he = this
    member this.isWaw () = UnmarkedConsonant.waw = this
    member this.isResh () = UnmarkedConsonant.resh = this
    member this.isSinOrShin () = UnmarkedConsonant.shinOrSin = this

    static member finalForms =
        [|
            UnmarkedConsonant '\u05DA'
            UnmarkedConsonant '\u05DF'
            UnmarkedConsonant '\u05DD'
            UnmarkedConsonant '\u05E3'
            UnmarkedConsonant '\u05E5'
        |]

    static member gutturals =
        [|
            UnmarkedConsonant '\u05D0'
            UnmarkedConsonant '\u05D4'
            UnmarkedConsonant '\u05D7'
            UnmarkedConsonant '\u05E2'
        |]

    static member begadkephats =
        [|
            UnmarkedConsonant '\u05D1'
            UnmarkedConsonant '\u05D2'
            UnmarkedConsonant '\u05D3'
            UnmarkedConsonant '\u05DB'
            UnmarkedConsonant '\u05DA'
            UnmarkedConsonant '\u05E4'
            UnmarkedConsonant '\u05E3'
            UnmarkedConsonant '\u05EA'
        |]

    static member vowelLetters =
        [|
            UnmarkedConsonant '\u05D5'
            UnmarkedConsonant '\u05D9'
            UnmarkedConsonant '\u05D4'
        |]

    static member bumps =
        [|
            UnmarkedConsonant '\u05D1'
            UnmarkedConsonant '\u05DE'
            UnmarkedConsonant '\u05DD'
            UnmarkedConsonant '\u05E4'
            UnmarkedConsonant '\u05E3'
        |]

    static member sqnmlwys =
        [|
            UnmarkedConsonant '\u05E9'
            UnmarkedConsonant '\u05E1'
            UnmarkedConsonant '\u05E6'
            UnmarkedConsonant '\u05E5'
            UnmarkedConsonant '\u05DF'
            UnmarkedConsonant '\u05E0'
            UnmarkedConsonant '\u05DE'
            UnmarkedConsonant '\u05DD'
            UnmarkedConsonant '\u05D5'
            UnmarkedConsonant '\u05D9'
        |]

    static member aleph = UnmarkedConsonant '\u05D0'
    static member he = UnmarkedConsonant '\u05D4'
    static member yod = UnmarkedConsonant '\u05D9'
    static member waw = UnmarkedConsonant '\u05D5'
    static member resh = UnmarkedConsonant '\u05E8'
    static member shinOrSin = UnmarkedConsonant '\u05E9'
    static member parse (IsBetweenInclusive '\u05D0' '\u05EA' UnmarkedConsonant InvalidConsonant res) = res
    static member unparse (UnmarkedConsonant char) = char
    static member tryParse = UnmarkedConsonant.parse >> Result.toOption

/// Parses vowel marks if it is a valid character providing basic context.
/// Since this is too granular for syllabication Qamets is not distinguishable
/// from a Qamets Hatuf.
type VowelMark =
    private
    | VowelMark of char

    member this.isShewa () = this = VowelMark.shewa

    /// Qamets is  either Qamets (long a) or a
    /// Qamets Hatuf (short u) it will return true for
    /// multiple checks, so take care to handle each case
    member this.isQamets () = this = VowelMark.qamets

    member this.isHolem () =
        VowelMark.holemMarks |> Seq.contains this

    member this.isLong () =
        VowelMark.longVowels |> Seq.contains this

    member this.isShort () =
        VowelMark.shortVowels |> Seq.contains this

    member this.isReduced () =
        VowelMark.reducedVowels |> Seq.contains this

    member this.isAClass () =
        VowelMark.aClassVowels |> Seq.contains this

    member this.isIClass () =
        VowelMark.iClassVowels |> Seq.contains this

    member this.isUClass () =
        VowelMark.uClassVowels |> Seq.contains this

    static member longVowels =
        [|
            VowelMark '\u05B5'
            VowelMark '\u05B9'
            VowelMark '\u05BA'
            VowelMark '\u05B8'
        |]

    static member shortVowels =
        [|
            VowelMark '\u05B7'
            VowelMark '\u05BB'
            VowelMark '\u05B8'
            VowelMark '\u05B4'
            VowelMark '\u05B6'
        |]

    static member reducedVowels =
        [| VowelMark '\u05B1' ; VowelMark '\u05B2' ; VowelMark '\u05B3' |]

    static member aClassVowels =
        [| VowelMark '\u05B8' ; VowelMark '\u05B7' ; VowelMark '\u05B2' |]

    static member iClassVowels =
        [|
            VowelMark '\u05B5'
            VowelMark '\u05B6'
            VowelMark '\u05B4'
            VowelMark '\u05B1'
        |]

    static member uClassVowels =
        [|
            VowelMark '\u05BA'
            VowelMark '\u05B9'
            VowelMark '\u05BB'
            VowelMark '\u05B8'
            VowelMark '\u05B3'
        |]

    static member private holemMarks = [| VowelMark '\u05BA' ; VowelMark '\u05B9' |]
    static member shewa = '\u05B0' |> VowelMark
    static member qamets = '\u05BD' |> VowelMark
    static member parse (IsBetweenInclusive '\u05B0' '\u05BB' VowelMark InvalidVowelMark res) = res
    static member unparse (VowelMark char) = char
    static member tryParse = VowelMark.parse >> Result.toOption

/// Parses accent or cantillation marks used in Biblical Hebrew.
type AccentMark =
    private
    | AccentMark of char

    static member parse (IsBetweenInclusive '\u0591' '\u05AF' AccentMark InvalidAccentMark res) = res
    static member unparse (AccentMark char) = char
    static member tryParse = AccentMark.parse >> Result.toOption

/// Parses marks considered punctuation in general these are the simplest marks to
/// parse from unicode since they are not stacked.
type PunctuationMark =
    | Maqaf of Maqaf
    | SofPasuq of SofPasuq
    | Paseq of Paseq

    static member parse =
        function
        | '\u05C3' -> SofPasuq.zero |> SofPasuq |> Ok
        | '\u05BE' -> Maqaf.zero |> Maqaf |> Ok
        | '\u05C0' -> Paseq.zero |> Paseq |> Ok
        | char -> char |> InvalidPunctuationMark |> Error

    static member unparse =
        function
        | SofPasuq p -> p |> SofPasuq.unparse
        | Maqaf p -> p |> Maqaf.unparse
        | Paseq p -> p |> Paseq.unparse

    static member tryParse = PunctuationMark.parse >> Result.toOption

and Maqaf =
    private
    | Maqaf of char

    static member zero = Maqaf '\u05BE'
    static member parse (IsExactly '\u05BE' Maqaf InvalidPunctuationMark res) = res
    static member unparse (Maqaf char) = char
    static member tryParse = Maqaf.parse >> Result.toOption

and SofPasuq =
    private
    | SofPasuq of char

    static member zero = SofPasuq '\u05C3'
    static member parse (IsExactly '\u05C3' SofPasuq InvalidPunctuationMark res) = res
    static member unparse (SofPasuq char) = char
    static member tryParse = SofPasuq.parse >> Result.toOption

and Paseq =
    private
    | Paseq of char

    static member zero = Paseq '\u05C0'
    static member parse (IsExactly '\u05C0' Paseq InvalidPunctuationMark res) = res
    static member unparse (Paseq char) = char
    static member tryParse = Paseq.parse >> Result.toOption


/// Parses marks used specifically for pronunciation. These are the things like the
/// Daghesh, Sin dot, or Shin dot. While they are related to pronunciation they are
/// each distinct from all other marks in function.
module PronunciationMarks =

    type DagheshOrMappiq =
        private
        | DagheshOrMappiq of char

        static member zero = '\u05BC' |> DagheshOrMappiq
        static member parse (IsExactly '\u05BC' DagheshOrMappiq InvalidDagheshOrMappiq res) = res
        static member unparse (DagheshOrMappiq char) = char
        static member tryParse = DagheshOrMappiq.parse >> Result.toOption

    type SinDot =
        private
        | SinDot of char

        static member zero = '\u05C1' |> SinDot
        static member parse (IsExactly '\u05C1' SinDot InvalidSinDot res) = res
        static member unparse (SinDot char) = char
        static member tryParse = SinDot.parse >> Result.toOption

    type ShinDot =
        private
        | ShinDot of char

        static member zero = '\u05C2' |> ShinDot
        static member parse (IsExactly '\u05C2' ShinDot InvalidShinDot res) = res
        static member unparse (ShinDot char) = char
        static member tryParse = ShinDot.parse >> Result.toOption

    type Meteg =
        private
        | Meteg of char

        static member zero = '\u05BD' |> Meteg
        static member parse (IsExactly '\u05BD' Meteg InvalidMeteg res) = res
        static member unparse (Meteg char) = char
        static member tryParse = Meteg.parse >> Result.toOption

    type Raphe =
        private
        | Raphe of char

        static member zero = '\u05BF' |> Raphe
        static member parse (IsExactly '\u05BF' Raphe InvalidRaphe res) = res
        static member unparse (Raphe char) = char
        static member tryParse = Raphe.parse >> Result.toOption
