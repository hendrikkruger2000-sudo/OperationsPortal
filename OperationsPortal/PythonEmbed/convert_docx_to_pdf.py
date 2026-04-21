# convert_docx_to_pdf_win32com.py
# DOCX → PDF using Microsoft Word COM automation

import sys, os
import win32com.client

def convert_docx_to_pdf(input_docx: str, output_pdf: str):
    try:
        word = win32com.client.Dispatch("Word.Application")
        word.Visible = False

        doc = word.Documents.Open(input_docx)
        doc.ExportAsFixedFormat(
            OutputFileName=output_pdf,
            ExportFormat=17,  # wdExportFormatPDF
            OpenAfterExport=False,
            OptimizeFor=0,    # wdExportOptimizeForPrint
            Range=0,          # wdExportAllDocument
            Item=0,           # wdExportDocumentContent
            IncludeDocProps=True,
            KeepIRM=True,
            CreateBookmarks=1,
            DocStructureTags=True,
            BitmapMissingFonts=True,
            UseISO19005_1=False
        )
        doc.Close(False)
        word.Quit()
        print(f"Converted {input_docx} → {output_pdf}")

    except Exception as e:
        print(f"[ERROR] Exception during conversion: {e}")

if __name__ == "__main__":
    if len(sys.argv) != 3:
        print("Usage: python convert_docx_to_pdf_win32com.py <input.docx> <output.pdf>")
        sys.exit(1)

    input_docx = os.path.abspath(sys.argv[1])
    output_pdf = os.path.abspath(sys.argv[2])
    convert_docx_to_pdf(input_docx, output_pdf)
