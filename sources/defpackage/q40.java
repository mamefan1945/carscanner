package defpackage;

import android.text.Editable;
import android.text.Selection;
import android.text.TextWatcher;
import android.widget.EditText;
import androidx.emoji2.text.EmojiCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q40 implements TextWatcher {
    public final EditText a;
    public final boolean b;
    public p40 c;
    public int d = Integer.MAX_VALUE;
    public int e = 0;
    public boolean f = true;
    public int g;
    public int h;

    public q40(EditText editText, boolean z) {
        this.a = editText;
        this.b = z;
    }

    public static void a(EditText editText, int i) {
        if (i == 1 && editText != null && editText.isAttachedToWindow()) {
            Editable editableText = editText.getEditableText();
            int selectionStart = Selection.getSelectionStart(editableText);
            int selectionEnd = Selection.getSelectionEnd(editableText);
            EmojiCompat.get().process(editableText);
            if (selectionStart >= 0 && selectionEnd >= 0) {
                Selection.setSelection(editableText, selectionStart, selectionEnd);
            } else if (selectionStart >= 0) {
                Selection.setSelection(editableText, selectionStart);
            } else if (selectionEnd >= 0) {
                Selection.setSelection(editableText, selectionEnd);
            }
        }
    }

    @Override // android.text.TextWatcher
    public final void afterTextChanged(Editable editable) throws Throwable {
        EditText editText = this.a;
        if (editText.isInEditMode() || !this.f) {
            return;
        }
        if (this.b || EmojiCompat.isConfigured()) {
            int i = this.g;
            int i2 = this.h;
            if (i2 > 0) {
                int loadState = EmojiCompat.get().getLoadState();
                if (loadState != 0) {
                    if (loadState == 1) {
                        EmojiCompat.get().process(editable, i, i + i2, this.d, this.e);
                        return;
                    } else if (loadState != 3) {
                        return;
                    }
                }
                EmojiCompat emojiCompat = EmojiCompat.get();
                p40 p40Var = this.c;
                if (p40Var == null) {
                    p40Var = new p40(editText);
                    this.c = p40Var;
                }
                emojiCompat.registerInitCallback(p40Var);
            }
        }
    }

    @Override // android.text.TextWatcher
    public final void onTextChanged(CharSequence charSequence, int i, int i2, int i3) {
        this.g = i;
        this.h = i3;
    }

    @Override // android.text.TextWatcher
    public final void beforeTextChanged(CharSequence charSequence, int i, int i2, int i3) {
    }
}
