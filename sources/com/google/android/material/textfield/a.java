package com.google.android.material.textfield;

import android.widget.EditText;
import defpackage.p22;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements TextInputLayout.OnEditTextAttachedListener {
    public final /* synthetic */ b a;

    public a(b bVar) {
        this.a = bVar;
    }

    @Override // com.google.android.material.textfield.TextInputLayout.OnEditTextAttachedListener
    public final void onEditTextAttached(TextInputLayout textInputLayout) {
        b bVar = this.a;
        p22 p22Var = bVar.v;
        if (bVar.s == textInputLayout.getEditText()) {
            return;
        }
        EditText editText = bVar.s;
        if (editText != null) {
            editText.removeTextChangedListener(p22Var);
            if (bVar.s.getOnFocusChangeListener() == bVar.c().e()) {
                bVar.s.setOnFocusChangeListener(null);
            }
        }
        EditText editText2 = textInputLayout.getEditText();
        bVar.s = editText2;
        if (editText2 != null) {
            editText2.addTextChangedListener(p22Var);
        }
        bVar.c().l(bVar.s);
        bVar.setOnFocusChangeListenersIfNeeded(bVar.c());
    }
}
