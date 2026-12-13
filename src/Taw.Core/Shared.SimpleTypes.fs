[<AutoOpen>]
module Taw.Core.Shared.SimpleTypes

let (|IsBetweenInclusive|) lb ub ctor err v =
    if lb <= v && v <= ub then
        v |> ctor |> Ok
    else
        v |> err |> Error

let (|IsOneOf|) values ctor err v =
    if values |> Array.contains v then
        v |> ctor |> Ok
    else
        v |> err |> Error

let (|IsExactly|) expected ctor err v =
    if v = expected then v |> ctor |> Ok else v |> err |> Error
