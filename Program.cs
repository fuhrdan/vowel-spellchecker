//*****************************************************************************
//** 966. Vowel Spellchecker                                        leetcode **
//*****************************************************************************
//** Words may wander, shift, or bend,                                       **
//** Yet rules of match will still defend.                                   **
//** Exact, then case, then vowels fall                                      **
//** Hashbrown finds the truth of all.                                       **
//*****************************************************************************

/**
 * Note: The returned array must be malloced, assume caller calls free().
 */
 
typedef struct Entry
{
    char* key;
    char* value;
    struct Entry* next; 
} Entry;

typedef struct Hashbrown
{
    Entry** table;
    int size;
} Hashbrown;

unsigned int hash_func(const char* str, int size)
{
    unsigned long hash = 5381;
    int c;
    while ((c = *str++))
        hash = ((hash << 5) + hash) + c;
    return (unsigned int)(hash % size);
}

Hashbrown* hashbrown_create(int size)
{
    Hashbrown* hb = (Hashbrown*)malloc(sizeof(Hashbrown));
    hb->size = size;
    hb->table = (Entry**)calloc(size, sizeof(Entry*));
    return hb;
}

void hashbrown_put(Hashbrown* hb, const char* key, const char* value, int overwrite)
{
    unsigned int h = hash_func(key, hb->size);
    Entry* e = hb->table[h];
    while (e)
    {
        if (strcmp(e->key, key) == 0)
        {
            if (overwrite)
            {
                free(e->value);
                e->value = strdup(value);
            }
            return;
        }
        e = e->next;
    }
    Entry* newEntry = (Entry*)malloc(sizeof(Entry));
    newEntry->key = strdup(key);
    newEntry->value = strdup(value);
    newEntry->next = hb->table[h];
    hb->table[h] = newEntry;
}

char* hashbrown_get(Hashbrown* hb, const char* key)
{
    unsigned int h = hash_func(key, hb->size);
    Entry* e = hb->table[h];
    while (e)
    {
        if (strcmp(e->key, key) == 0)
            return e->value;
        e = e->next;
    }
    return NULL;
}

void hashbrown_free(Hashbrown* hb)
{
    for (int i = 0; i < hb->size; i++)
    {
        Entry* e = hb->table[i];
        while (e)
        {
            Entry* tmp = e;
            e = e->next;
            free(tmp->key);
            free(tmp->value);
            free(tmp);
        }
    }
    free(hb->table);
    free(hb);
}

int isVowel(char c)
{
    c = tolower(c);
    return (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u');
}

char* toLowerStr(const char* s)
{
    int n = strlen(s);
    char* out = (char*)malloc(n + 1);
    for (int i = 0; i < n; i++)
        out[i] = tolower(s[i]);
    out[n] = '\0';
    return out;
}

char* devowel(const char* s)
{
    int n = strlen(s);
    char* out = (char*)malloc(n + 1);
    for (int i = 0; i < n; i++)
        out[i] = isVowel(s[i]) ? '*' : s[i];
    out[n] = '\0';
    return out;
}

Hashbrown* words_perfect;
Hashbrown* words_cap;
Hashbrown* words_vow;

char* solve(const char* query)
{
    char* ans = hashbrown_get(words_perfect, query);
    if (ans)
        return ans;

    char* queryL = toLowerStr(query);
    ans = hashbrown_get(words_cap, queryL);
    if (ans)
    {
        free(queryL);
        return ans;
    }

    char* queryLV = devowel(queryL);
    ans = hashbrown_get(words_vow, queryLV);
    free(queryL);
    free(queryLV);
    if (ans)
        return ans;

    return "";
}

char** spellchecker(char** wordlist, int wordlistSize,
                    char** queries, int queriesSize,
                    int* returnSize)
{
    *returnSize = queriesSize;
    char** result = (char**)malloc(sizeof(char*) * queriesSize);

    words_perfect = hashbrown_create(10007);
    words_cap = hashbrown_create(10007);
    words_vow = hashbrown_create(10007);

    for (int i = 0; i < wordlistSize; i++)
    {
        char* word = wordlist[i];
        hashbrown_put(words_perfect, word, word, 0);

        char* wordlow = toLowerStr(word);
        if (!hashbrown_get(words_cap, wordlow))
            hashbrown_put(words_cap, wordlow, word, 0);

        char* wordlowDV = devowel(wordlow);
        if (!hashbrown_get(words_vow, wordlowDV))
            hashbrown_put(words_vow, wordlowDV, word, 0);

        free(wordlow);
        free(wordlowDV);
    }

    for (int i = 0; i < queriesSize; i++)
    {
        char* corrected = solve(queries[i]);
        result[i] = strdup(corrected);
    }

    return result;
}
