"""
Convert the provided FDA recall spreadsheet into a cleaned JSON file that the
web app imports at start-up.

Usage:  python convert_dataset.py FDAdataset.xlsx recall-notices.json

Cleaning rules (document these in the report):
  1. Rows that are completely empty are skipped.
  2. Excel's escaped carriage returns ("_x000D_") are removed from text.
  3. Text is trimmed; empty text becomes null.
  4. Dates (text MM/DD/YYYY or real dates) become ISO yyyy-MM-dd; empty -> null.
  5. RECALL_CLASS 1/2/3 (text or number) becomes "Class I" / "Class II" / "Class III".
  6. FEI_NUMBER becomes a whole number, or null if missing.
  7. One output row per spreadsheet row. A recall number can appear twice when the
     recall covers two product codes, so (recall number + product code) is the key.
"""
import json
import sys
from datetime import datetime

import openpyxl

CLASS_MAP = {"1": "Class I", "2": "Class II", "3": "Class III"}


def text(value):
    if value is None:
        return None
    s = str(value).replace("_x000D_", "").strip()
    return s or None


def iso_date(value):
    if value is None or str(value).strip() == "":
        return None
    if isinstance(value, datetime):
        return value.strftime("%Y-%m-%d")
    return datetime.strptime(str(value).strip(), "%m/%d/%Y").strftime("%Y-%m-%d")


def main(src, dst):
    ws = openpyxl.load_workbook(src, data_only=True).active
    rows = list(ws.iter_rows(values_only=True))
    header = {name: i for i, name in enumerate(rows[0])}
    out, skipped = [], 0
    for r in rows[1:]:
        if all(c is None for c in r):
            skipped += 1
            continue
        g = lambda name: r[header[name]]
        fei = g("FEI_NUMBER")
        out.append({
            "recallNumber": text(g("RECALL_NUMBER")),
            "productCode": text(g("PRODUCT CODE")),
            "productCodeName": text(g("Product Code Name")),
            "regulationNumber": text(g("Regulation Number")),
            "productDescription": text(g("PRODUCT_DESCRIPTION")),
            "tradeName": text(g("TRADE_NAME")),
            "classification": CLASS_MAP.get(str(g("RECALL_CLASS")).strip()),
            "classificationDate": iso_date(g("CENTER_CLASSIFICATION_DT")),
            "postedDate": iso_date(g("POSTED_INTERNET_DT")),
            "terminationDate": iso_date(g("TERMINATION_DT")),
            "feiNumber": int(fei) if fei is not None else None,
            "recallingFirm": text(g("FIRM_NAME")),
            "reasonForRecall": text(g("MANUFACTURER_RECALL_REASON")),
        })
    keys = {(o["recallNumber"], o["productCode"]) for o in out}
    assert len(keys) == len(out), "recall number + product code is not unique"
    with open(dst, "w", encoding="utf-8") as f:
        json.dump(out, f, ensure_ascii=False, indent=1)
    print(f"Skipped {skipped} blank rows, wrote {len(out)} notices to {dst}")


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
