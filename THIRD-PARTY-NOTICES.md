# Third-party notices and technical references

## Save format reference

No third-party source code or item table data is copied into this project by the DSR save-reading foundation. The BND4 and DSR decryption layouts were independently implemented in C# using the following technical reference:

- [Save File Analyzer](https://github.com/darthdemono/save-file-analyzer), Copyright 2026 Jubair Hasan (DarthDemono), Apache-2.0. Relevant reference files are `games/fromsoftware/sl2/bnd4.py`, `games/fromsoftware/sl2/crypto.py`, and `games/fromsoftware/sl2/ds1.py`; they document the BND4 layout, DSR decryption and normalization, and DS1-family inventory anchor, record layout, category values, and terminator. The upstream repository includes a `LICENSE` and `NOTICE`. No upstream code or item tables were adapted here. If code is adapted later, preserve the applicable license and notice and mark modified files as Apache-2.0 requires.

## Item table provenance (not included)

The Save File Analyzer's `THIRD-PARTY-NOTICES.md` attributes its DSR/DS1 offsets and item tables to [alfizari/Dark-Souls-Remastered-Save-Editor](https://github.com/alfizari/Dark-Souls-Remastered-Save-Editor), and DS1 item IDs to [Paramdex](https://github.com/soulsmods/Paramdex) and the soulsmodding wiki. Those tables are not included in this project. Their source attribution is recorded here for traceability; the applicable license and data redistribution terms have not been independently verified, so the data must not be copied until they are.
