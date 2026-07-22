Zadání:

Motivace: předpokládejme službu, která poskytuje informace o identitách uživatelů a jejich vztazích k organizační struktuře univerzity, říkejme jí pro zjednodušení IDM.  
 
S IDM se dá komunikovat prostřednictvím WebAPI služby a poskytuje celou škálu metod, které mají jednoduché volání a podle zadaných parametrů vrací JSON string s daty. Data poskytovaná touto službou jsou nezbytná pro správné provedení schvalovacích procesů ve schvalovacím systému (dále ISS). Data nelze stáhnout blokově všechna naráz, vracejí se po jednom kusu ve vlastních voláních API metod. 

Problém služby IDM je, že občas nepravidelně vypadává (na několik minut), což zprostředkovaně způsobuje dočasnou nedostupnost navázaných systémů včetně ISS. Dále data neposkytuje příliš rychle (řekněme že co dotaz to 100ms), výrazně pomaleji než odpovídající databázový dotaz. 

Charakter dat je ze své podstaty spíše trvalý, a proto vhodný v systému ISS data cachovat, ale během dne se mohou měnit, proto by trvanlivost neměla cache být příliš dlouhá (např. cca 1 den po dobu běhu webové aplikace k následujícímu restartu), máme nastaveno na 1 hodinu.  

Problém: stává se, že po expiraci cachované položky nebo po pravidelném restartu aplikace přijde potřeba dotázat se IDM na data, která nejsou v cache a služba je momentálně nedostupná a tím není dostupné ani ISS. Zde lze uplatnit pravidlo, že lepší trochu stará data než žádná data. Je tedy potřeba přidat další vrstvu cache – L2, která by byla na rozdíl od L1 (in memory) perzistentní a posloužila jako zdroj dat v případě výpadku primární IDM webové služby po restartu aplikace nebo expiraci L1 cache. 

 

Úkol:  

navrhněte a implementujte dvouúrovňovou cache pomocí vzoru Dekorátor případně dalších potřebných návrhových vzorů tak, aby se data primárně získávala z IDM a vkládala do L1 a L2 cache, viz. seminář. Výsledkem bude několik  tříd řešících společně tento problém.  

L1 (in memory cache)  si buď implementujte vlastní in memory cache pomocí Dictionary ale s časovou expirací nebo použijte IMemoryCache v .NET nebo obdobnou ve vašem programovacím prostředí), viz. seminář.  

 

L2 cache úložiště je možné udělat v souborovém systému nebo v databázi, důležité je, aby tento typ byl perzistentní. 

 

Vytvořte testy, ve kterých demonstrujete funkčnost vašeho řešení oproti možným očekávaným situacím: (služba funguje, služba dočasně nefunguje, ale data jsou v cache, po naběhnutí systému není dostupná služba a nejsou data v L1atd.  Pokud to váš testovací framework neumožňuje ať testy měří i spotřebovaný čas. 
 

Pozn.   

Cílem není zpatlat libovolný funkční kód ale elegantní řešení pomocí návrhových vzorů. Z hlediska klienta vašeho řešení (což bude vývojář) je, aby ve svém kódu, který volá metodu  GetData(...) nemusel změnit ani řádek. 

V rámci cachování v tomto systému neřešíme počet prvků v cache nebo její paměťové nároky, objekty jsou dostatečně malé a jejich počet je řádově maximálně nižší desítky tisíc, takže nás to netrápí 

Rovněž neřešíme invalidaci cache, předpokládejme, že data jsou cachována na určitou dobu a do ISS nepřichází žádný signál, že by mělo k invalidaci dojít. Nucenou invalidaci bychom provedli restartem aplikace ISS. 
