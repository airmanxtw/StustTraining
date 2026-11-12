type data =
    | Int of int
    | String of string


let print d =
    match d with
    | Int i -> i.ToString()
    | String s -> s
   

printf "這是整數: %s" (print (Int 5))
printf "這是字串: %s" (print (String "Hello"))





